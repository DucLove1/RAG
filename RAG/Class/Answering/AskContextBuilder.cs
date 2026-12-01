using System.Text;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Class.Retrieval;
using RAG.Interface;

namespace RAG.Class.Answering
{
    /// <summary>
    /// Chấm khóa mở, rồi dựng ngữ cảnh truy hồi từ HAI NHÁNH CHẠY CONCURRENCY, gộp ở cuối:
    /// <para>
    /// [A] Qdrant KNN bằng vector câu hỏi đã có sẵn.
    /// [B] Đồ thị: LLM trích thực thể trong danh mục NPC được biết → Neo4j mở rộng quanh chúng → tra
    /// nguyên văn các dòng mà cạnh trỏ tới.
    /// </para>
    /// <para>
    /// Hai nhánh không phụ thuộc nhau: đồ thị không lấy hạt giống từ kết quả vector, nên khi vector
    /// trượt dòng đúng thì đồ thị không trượt theo. Thời gian dựng ngữ cảnh vì vậy xấp xỉ nhánh CHẬM
    /// HƠN chứ không phải tổng hai nhánh.
    /// </para>
    /// <para>
    /// Hai lời hứa mà lớp này giữ:
    /// </para>
    /// <para>
    /// 1. KHÔNG ĐỔI PROMPT CŨ. Các đoạn khớp vector luôn vào nguyên vẹn, nối y như bản trước, và
    /// ngân sách chỉ áp lên phần BỔ SUNG mà đồ thị mang tới. Đồ thị tắt hoặc không ra cạnh nào thì
    /// khối văn bản giống bản trước từng byte, nên mọi bài trong RAG.http và mọi entry cache cũ vẫn
    /// còn nghĩa.
    /// </para>
    /// <para>
    /// 2. CHIA NGÂN SÁCH CỐ ĐỊNH (<c>Graph:Search:GraphShareRatio</c>). Không chia thì một vùng lân
    /// cận dày đặc đẩy hết nguyên văn ra khỏi prompt, và mô hình còn lại một danh sách quan hệ mà nó
    /// không trích dẫn được. Đo bằng KÝ TỰ vì dự án không có tokenizer.
    /// </para>
    /// </summary>
    public sealed class AskContextBuilder : IAskContextBuilder
    {
        private static readonly IReadOnlyDictionary<string, ChunkText> NoTexts =
            new Dictionary<string, ChunkText>(StringComparer.Ordinal);

        private readonly IVectorStore _vectorStore;
        private readonly IGraphSearch _graphSearch;
        private readonly IChunkTextLookup _chunkTextLookup;
        private readonly IGraphContextRenderer _renderer;
        private readonly IUnlockEvaluator _unlockEvaluator;
        private readonly PromptConfig _prompts;
        private readonly GraphSearchConfig _budget;
        private readonly ILogger<AskContextBuilder> _logger;

        public AskContextBuilder(IVectorStore vectorStore,
                                 IGraphSearch graphSearch,
                                 IChunkTextLookup chunkTextLookup,
                                 IGraphContextRenderer renderer,
                                 IUnlockEvaluator unlockEvaluator,
                                 IOptions<PromptConfig> prompts,
                                 IOptions<GraphSearchConfig> budget,
                                 ILogger<AskContextBuilder> logger)
        {
            _vectorStore = vectorStore;
            _graphSearch = graphSearch;
            _chunkTextLookup = chunkTextLookup;
            _renderer = renderer;
            _unlockEvaluator = unlockEvaluator;
            _prompts = prompts.Value;
            _budget = budget.Value;
            _logger = logger;
        }

        public async Task<AskContext> BuildAsync(string npcName,
                                                 string question,
                                                 float[] questionEmbedding,
                                                 int topK,
                                                 string? stage = null,
                                                 ConversationHistory? history = null,
                                                 CancellationToken cancellationToken = default)
        {
            // ===== CHẤM KHÓA MỞ — TRƯỚC HAI NHÁNH =====
            // Tuần tự có chủ đích: bộ lọc của CẢ HAI nhánh cần biết khóa nào đã mở. Chạy song song rồi lọc sau
            // thì nhánh vector phải lấy cả dòng còn khóa rồi bỏ đi, và top-K bị hụt đúng ở câu hỏi chạm manh mối.
            // NPC không có khóa nào thì bước này không gọi LLM, nên chi phí chỉ rơi vào các NPC có điều kiện.
            var unlock = await _unlockEvaluator.EvaluateAsync(
                npcName, question, history ?? ConversationHistory.Empty, cancellationToken);

            // Một giá trị cho cả ba chỗ lọc (KNN, đồ thị, tra nguyên văn): stage tích lũy + khóa đã mở.
            var reveal = new RevealState(string.IsNullOrWhiteSpace(stage) ? null : stage, unlock.UnlockedKeys);

            // Không gọi EnsureCollectionExistsAsync ở đây: đường trả lời chỉ ĐỌC, và collection đã
            // được đảm bảo ở đường nạp dữ liệu. Không có cổng hé lộ nào thì bộ lọc y hệt bản trước.
            var filter = VectorSearchFilter.Match(PayloadFields.NpcNames, npcName).WithReveal(reveal);

            // Token riêng cho các nhánh phụ để hủy được chúng khi nhánh vector hỏng.
            using var sideCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            // ===== KHỞI ĐỘNG CẢ BA VIỆC — CHƯA await CÁI NÀO =====
            // Gọi một hàm async mà không await thì hàm đó chạy ngay tới lượt I/O đầu tiên (gửi request
            // đi) rồi trả về một Task đang chạy dở. Các dòng dưới vì vậy gửi request tới Neo4j/Gemini
            // và tới Qdrant gần như cùng lúc; từ đây các nhánh cùng chờ mạng song song. Không cần
            // Task.Run: đây là việc chờ I/O, không phải việc nặng CPU. Nhánh đồ thị khởi động trước vì
            // nó là nhánh chậm (một lượt LLM, rồi Neo4j, rồi Qdrant).
            var graphTask = SearchGraphBranchAsync(npcName, question, reveal, sideCancellation.Token);
            var unlockedTask = LookupUnlockedAsync(npcName, unlock.NewlyUnlockedCodes, reveal, sideCancellation.Token);
            var vectorTask = _vectorStore.SearchAsync(questionEmbedding, filter, topK, cancellationToken);

            // ===== NHẬN KẾT QUẢ =====
            // KHÔNG dùng Task.WhenAll: nó chỉ ném sau khi MỌI task xong, nên Qdrant hỏng ở 50ms
            // vẫn bắt request chờ hết lượt LLM trích thực thể rồi mới báo lỗi. Nhận riêng nhánh vector
            // thì hủy được các nhánh phụ ngay lúc đó.
            IReadOnlyList<VectorHit> hits;

            try
            {
                hits = await vectorTask;
            }
            catch
            {
                sideCancellation.Cancel();

                // Chờ các nhánh phụ dừng hẳn (bỏ qua lỗi của chúng) trước khi ném: không có việc gì của
                // request này được sống lâu hơn request, và token nguồn sắp bị dispose.
                await ((Task)graphTask).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                await ((Task)unlockedTask).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                throw;
            }

            // Các nhánh phụ đã chạy song song từ nãy; đây chỉ là chỗ nhận kết quả. Theo hợp đồng của
            // chúng: chỉ ném khi chính caller hủy — nhưng nếu một nhánh ném thì nhánh kia vẫn phải dừng hẳn
            // trước khi token của chúng bị dispose, cùng lý do với nhánh catch ở trên.
            GraphBranch branch;
            IReadOnlyDictionary<string, ChunkText> unlockedTexts;

            try
            {
                branch = await graphTask;
                unlockedTexts = await unlockedTask;
            }
            catch
            {
                sideCancellation.Cancel();
                await ((Task)graphTask).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                await ((Task)unlockedTask).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                throw;
            }

            var graph = branch.Graph;

            var graphBudget = (int)(_budget.ContextBudgetChars * _budget.GraphShareRatio);
            var (graphBlock, relationCount) = _renderer.Render(graph.Relations, graphBudget);

            var textBudget = _budget.ContextBudgetChars - graphBudget;
            if (_budget.AllowShareSpillover)
                textBudget += graphBudget - graphBlock.Length;

            var text = new StringBuilder(string.Join(
                _prompts.ContextSeparator,
                hits.Select(hit => hit.Payload[PayloadFields.Text])));

            // TryGetValue chứ không indexer: điểm nạp trước khi có mã chunk không mang trường này,
            // và chúng vẫn phải trả lời được — chỉ là không loại trùng được với nhánh đồ thị.
            var vectorCodes = hits
                .Select(hit => hit.Payload.TryGetValue(PayloadFields.ChunkCode, out var code) ? code : null)
                .OfType<string>()
                .Where(code => code.Length > 0)
                .ToList();

            var included = vectorCodes.ToHashSet(StringComparer.Ordinal);
            var unlockedCodes = new List<string>();
            var graphCodes = new List<string>();

            // Dòng của khóa vừa mở đứng NGAY SAU kết quả vector và TRƯỚC phần đồ thị bổ sung: người chơi vừa
            // nhắc A, thì B là thứ câu trả lời này phải dựa vào — kể cả khi B không gần câu hỏi về mặt vector.
            var unlockedCount = AppendSupportingText(text, unlock.NewlyUnlockedCodes, unlockedTexts, included, unlockedCodes, textBudget);
            var extraCount = AppendSupportingText(text, graph.SupportingChunkCodes, branch.Texts, included, graphCodes, textBudget);

            return new AskContext(text.ToString(), graphBlock, hits.Count, extraCount, relationCount, graph.Degraded,
                                  unlock, unlockedCount, new AskContextSources(vectorCodes, unlockedCodes, graphCodes));
        }

        /// <summary>
        /// Nhánh B: truy hồi đồ thị rồi tra luôn nguyên văn các dòng mà cạnh trỏ tới. Tra nguyên văn
        /// nằm TRONG nhánh này để nó cũng chạy song song với Qdrant, dù vì thế nó không biết trước
        /// dòng nào nhánh vector đã mang về — phần loại trùng làm ở bước gộp.
        /// <para>
        /// Không bao giờ ném, trừ khi caller hủy: nhánh đồ thị không được phép làm hỏng request. Tra
        /// nguyên văn lỗi thì vẫn giữ các quan hệ nhưng đánh dấu suy biến, để câu trả lời thiếu phần
        /// dẫn chứng không bị đóng băng vào cache.
        /// </para>
        /// <para>
        /// Cổng hé lộ giống hệt nhánh vector: cùng một <see cref="RevealState"/>.
        /// </para>
        /// </summary>
        private async Task<GraphBranch> SearchGraphBranchAsync(string npcName,
                                                               string question,
                                                               RevealState reveal,
                                                               CancellationToken cancellationToken)
        {
            var graph = await _graphSearch.SearchAsync(
                new GraphSearchQuery(npcName, question, RelationBudget: 0, reveal), cancellationToken);

            if (graph.SupportingChunkCodes.Count == 0)
                return new GraphBranch(graph, NoTexts);

            try
            {
                // Tra qua IChunkTextLookup nghĩa là lọc quyền NPC lần nữa — mã do đồ thị chọn không
                // được tin mà không lọc lại.
                var texts = await _chunkTextLookup.GetByCodesAsync(
                    npcName, graph.SupportingChunkCodes, reveal, cancellationToken);
                return new GraphBranch(graph, texts);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception,
                    "Tra nguyên văn cho {Count} mã chunk của đồ thị ({Npc}) thất bại; giữ quan hệ, bỏ phần dẫn chứng.",
                    graph.SupportingChunkCodes.Count, npcName);

                return new GraphBranch(graph with { Degraded = true }, NoTexts);
            }
        }

        /// <summary>
        /// Nguyên văn các dòng của những khóa vừa mở nhờ CHÍNH câu này.
        /// <para>
        /// Tra qua <see cref="IChunkTextLookup"/> với cùng cổng hé lộ, nên vẫn lọc quyền NPC và stage lần nữa:
        /// mã đến từ bảng khóa của corpus, và một dòng gắn khóa của stage sau vẫn phải chờ stage của nó.
        /// Không bao giờ ném, trừ khi caller hủy: thiếu phần này thì câu trả lời vẫn còn nhánh vector.
        /// </para>
        /// </summary>
        private async Task<IReadOnlyDictionary<string, ChunkText>> LookupUnlockedAsync(string npcName,
                                                                                    IReadOnlyList<string> codes,
                                                                                    RevealState reveal,
                                                                                    CancellationToken cancellationToken)
        {
            if (codes.Count == 0)
                return NoTexts;

            try
            {
                return await _chunkTextLookup.GetByCodesAsync(npcName, codes, reveal, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception,
                    "Tra nguyên văn {Count} dòng vừa mở khóa ({Npc}) thất bại; câu trả lời chỉ dựa vào truy hồi thường.",
                    codes.Count, npcName);

                return NoTexts;
            }
        }

        /// <summary>
        /// Nối nguyên văn các dòng theo đúng thứ tự <paramref name="codes"/>, bỏ những dòng đã có trong
        /// <paramref name="included"/> và ghi thêm vào đó những dòng vừa nối — nên gọi lần lượt cho dòng vừa mở
        /// khóa rồi cho dòng của đồ thị thì không dòng nào vào prompt hai lần.
        /// <para>
        /// Mỗi dòng vào trọn vẹn hoặc không vào: cắt giữa câu cho mô hình một mệnh đề cụt mà nó sẽ
        /// tự điền nốt.
        /// </para>
        /// </summary>
        private int AppendSupportingText(StringBuilder text,
                                         IReadOnlyList<string> codes,
                                         IReadOnlyDictionary<string, ChunkText> found,
                                         ISet<string> included,
                                         List<string> appended,
                                         int textBudget)
        {
            var count = 0;

            foreach (var code in codes)
            {
                if (included.Contains(code) || !found.TryGetValue(code, out var chunk))
                    continue;

                var separator = text.Length > 0 ? _prompts.ContextSeparator : string.Empty;

                // Dừng hẳn chứ không nhảy cóc, cùng lý do với bộ render đồ thị: thứ tự đã là độ
                // liên quan, và một dòng ngắn kém liên quan không được chen vào chỗ dòng dài hơn.
                if (text.Length + separator.Length + chunk.Text.Length > textBudget)
                    break;

                text.Append(separator).Append(chunk.Text);
                included.Add(code);
                appended.Add(code);
                count++;
            }

            return count;
        }

        private sealed record GraphBranch(GraphContext Graph, IReadOnlyDictionary<string, ChunkText> Texts);
    }
}
