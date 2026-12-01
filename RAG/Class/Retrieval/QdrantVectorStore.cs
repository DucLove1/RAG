using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Retrieval
{
    /// <summary>
    /// Cài đặt <see cref="IVectorStore"/> trên Qdrant.
    /// <para>
    /// Ngoài composition root (nơi phải dựng <c>QdrantClient</c>), đây là nơi DUY NHẤT import
    /// <c>Qdrant.Client.Grpc</c>. Muốn đổi sang kho vector khác thì chỉ phải viết một lớp song song
    /// với lớp này, không đụng tới pipeline.
    /// </para>
    /// </summary>
    public sealed class QdrantVectorStore : IVectorStore, IChunkTextLookup, IDisposable
    {
        private readonly QdrantClient _client;
        private readonly QDrantConfig _config;
        private readonly ILogger<QdrantVectorStore> _logger;

        /// <summary>Nối tiếp các lần kiểm tra collection để hai request đồng thời không cùng gọi ra mạng.</summary>
        private readonly SemaphoreSlim _ensureLock = new(1, 1);

        /// <summary>
        /// Đã xác nhận collection tồn tại hay chưa.
        /// <para>
        /// Bản trước gọi <c>ListCollectionsAsync</c> ở MỌI lần được gọi — một round-trip mạng thừa
        /// cho 100% traffic. Collection không tự biến mất giữa chừng nên một lần xác nhận là đủ.
        /// </para>
        /// Chỉ đặt <c>true</c> khi THÀNH CÔNG: nhớ lại một lần thất bại sẽ khiến mọi lần sau bỏ qua
        /// việc tạo collection.
        /// </summary>
        private volatile bool _ensured;

        /// <summary>
        /// Đã xác nhận các index lọc hé lộ (<c>stage</c>, <c>moKhoa</c>) tồn tại hay chưa — xem
        /// <see cref="EnsureRevealIndexesOnceAsync"/>. Chỉ đặt <c>true</c> khi THÀNH CÔNG.
        /// </summary>
        private volatile bool _revealIndexesEnsured;

        public QdrantVectorStore(QdrantClient client,
                                 IOptions<QDrantConfig> options,
                                 ILogger<QdrantVectorStore> logger)
        {
            _client = client;
            _config = options.Value;
            _logger = logger;
        }

        public void Dispose() => _ensureLock.Dispose();

        public async Task EnsureCollectionExistsAsync(ulong dimension, CancellationToken cancellationToken = default)
        {
            if (_ensured)
                return;

            await _ensureLock.WaitAsync(cancellationToken);
            try
            {
                // Kiểm tra lại sau khi giành được khóa: request khác có thể vừa làm xong việc này.
                if (_ensured)
                    return;

                var collections = await _client.ListCollectionsAsync(cancellationToken);

                if (!collections.Contains(_config.Collection))
                    await CreateCollectionAsync(dimension, cancellationToken);
                else
                    await EnsureRevealIndexesAsync(cancellationToken);

                _ensured = true;
                _revealIndexesEnsured = true;
            }
            finally
            {
                _ensureLock.Release();
            }
        }

        public async Task UpsertAsync(IEnumerable<VectorRecord> records, CancellationToken cancellationToken = default)
        {
            var points = new List<PointStruct>();

            foreach (var record in records)
            {
                var point = new PointStruct
                {
                    Id = record.Id,
                    Vectors = record.Vector
                };

                // Giữ nguyên kiểu gốc của payload (int, bool, string...) thay vì ép hết về chuỗi.
                foreach (var (key, value) in record.Payload)
                {
                    if (value is null)
                        continue;

                    point.Payload[key] = value switch
                    {
                        string s => s,
                        int i => i,
                        long l => l,
                        bool b => b,
                        double d => d,
                        _ => value.ToString() ?? string.Empty
                    };
                }

                points.Add(point);
            }

            // Danh sách rỗng thì không cần gọi ra mạng.
            if (points.Count == 0)
                return;

            await _client.UpsertAsync(_config.Collection, points, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<VectorHit>> SearchAsync(float[] queryVector,
                                                                VectorSearchFilter filter,
                                                                int topK,
                                                                CancellationToken cancellationToken = default)
        {
            if (filter.EmptyOrAnyConditions.Count > 0)
                await EnsureRevealIndexesOnceAsync(cancellationToken);

            var hits = await _client.SearchAsync(
                collectionName: _config.Collection,
                vector: queryVector,
                filter: Translate(filter),
                limit: (ulong)Math.Max(0, topK),
                cancellationToken: cancellationToken);

            var results = new List<VectorHit>(hits.Count);

            foreach (var hit in hits)
            {
                // Bản trước sinh Guid.NewGuid() khi không đọc được id — tức là BỊA ra dữ liệu để giấu
                // một điểm hỏng. Bỏ hẳn point đó và ghi log thì lỗi còn có cơ hội được nhìn thấy.
                if (!Guid.TryParse(hit.Id?.Uuid, out var id))
                {
                    _logger.LogWarning("Bỏ qua một kết quả Qdrant không có id dạng UUID hợp lệ.");
                    continue;
                }

                var payload = hit.Payload.ToDictionary(entry => entry.Key, entry => entry.Value.StringValue);

                results.Add(new VectorHit(id, hit.Score, payload));
            }

            return results;
        }

        /// <summary>
        /// Bổ sung index keyword cho các trường lọc hé lộ (<c>stage</c>, <c>moKhoa</c>) của collection ĐÃ CÓ.
        /// <para>
        /// Index chỉ được tạo cùng lúc tạo collection, nên một collection dựng trước khi có tính năng không bao
        /// giờ có nó — và Qdrant từ chối mọi truy vấn lọc theo trường chưa có index
        /// (<c>Index required but not found for "stage"</c>), tức là MỌI request bị lọc chết bằng 500 dù nạp lại
        /// corpus bao nhiêu lần. Chỉ kiểm đúng các index này: các index cũ đã tồn tại từ trước tính năng, và tạo
        /// lại một index Text với tham số khác có thể ghi đè cấu hình của nó.
        /// </para>
        /// </summary>
        private async Task EnsureRevealIndexesAsync(CancellationToken cancellationToken)
        {
            var info = await _client.GetCollectionInfoAsync(_config.Collection, cancellationToken);

            foreach (var field in PayloadFields.RevealFilterFields.Where(field => !info.PayloadSchema.ContainsKey(field)))
            {
                _logger.LogInformation("Collection {Collection} chưa có index '{Field}', đang tạo.",
                    _config.Collection, field);

                await CreateKeywordIndexAsync(field, cancellationToken);
            }
        }

        /// <summary>
        /// Bổ sung index lọc hé lộ còn thiếu, MỘT lần cho mỗi tiến trình, ngay trước truy vấn có lọc đầu tiên.
        /// <para>
        /// Ngoại lệ có chủ đích của luật "đường trả lời chỉ ĐỌC": khi corpus có khóa mở, bộ lọc <c>moKhoa</c> áp cho
        /// MỌI NPC, và Qdrant từ chối lọc theo trường chưa có index. Không có bước này thì deploy code mới trước khi
        /// nạp lại corpus là MỌI câu hỏi chết bằng 500 — đúng chuyện đã xảy ra khi chạy thử. Tạo index là thao tác
        /// cộng thêm và idempotent; collection chưa tồn tại thì bỏ qua (đường nạp sẽ tạo kèm index).
        /// </para>
        /// </summary>
        private async Task EnsureRevealIndexesOnceAsync(CancellationToken cancellationToken)
        {
            if (_revealIndexesEnsured)
                return;

            await _ensureLock.WaitAsync(cancellationToken);
            try
            {
                if (_revealIndexesEnsured)
                    return;

                var collections = await _client.ListCollectionsAsync(cancellationToken);

                if (!collections.Contains(_config.Collection))
                    return;

                await EnsureRevealIndexesAsync(cancellationToken);
                _revealIndexesEnsured = true;
            }
            finally
            {
                _ensureLock.Release();
            }
        }

        private Task CreateKeywordIndexAsync(string field, CancellationToken cancellationToken) =>
            _client.CreatePayloadIndexAsync(
                collectionName: _config.Collection,
                fieldName: field,
                schemaType: PayloadSchemaType.Keyword,
                cancellationToken: cancellationToken);

        public async Task CreateCollectionAsync(ulong dimension, CancellationToken cancellationToken = default)
        {
            await _client.CreateCollectionAsync(_config.Collection, new VectorParams
            {
                Size = dimension,
                Distance = Parse(_config.Distance, Distance.Cosine)
            }, cancellationToken: cancellationToken);

            // Index KEYWORD cho mã chunk và mã tài liệu, KHÔNG phải Text: index toàn văn tách
            // "25_phap-y#L8" thành token, nên "#L8" và "#L80" có thể chung token và tra theo mã sẽ
            // trả về nhầm dòng. Keyword khớp nguyên chuỗi, đúng thứ khóa ghép cần.
            await _client.CreatePayloadIndexAsync(
                collectionName: _config.Collection,
                fieldName: PayloadFields.ChunkCode,
                schemaType: PayloadSchemaType.Keyword,
                cancellationToken: cancellationToken);

            await _client.CreatePayloadIndexAsync(
                collectionName: _config.Collection,
                fieldName: PayloadFields.DocId,
                schemaType: PayloadSchemaType.Keyword,
                cancellationToken: cancellationToken);

            // Keyword, cùng lý do với ChunkCode/DocId: stage và khóa mở là định danh so khớp nguyên chuỗi,
            // không phải văn bản cần tách token.
            foreach (var field in PayloadFields.RevealFilterFields)
                await CreateKeywordIndexAsync(field, cancellationToken);

            await _client.CreatePayloadIndexAsync(
                collectionName: _config.Collection,
                fieldName: PayloadFields.NpcNames,
                schemaType: PayloadSchemaType.Text,
                indexParams: new PayloadIndexParams
                {
                    TextIndexParams = new TextIndexParams
                    {
                        Tokenizer = Parse(_config.NpcNameIndex.Tokenizer, TokenizerType.Word),
                        Lowercase = _config.NpcNameIndex.Lowercase,
                        PhraseMatching = _config.NpcNameIndex.PhraseMatching
                    }
                },
                cancellationToken: cancellationToken);

            _revealIndexesEnsured = true;

            _logger.LogInformation("Đã tạo collection {Collection} với {Dimension} chiều, độ đo {Distance}.",
                _config.Collection, dimension, _config.Distance);
        }

        /// <summary>
        /// Tra nguyên văn theo mã chunk, kèm bộ lọc NPC.
        /// <para>
        /// Lọc NPC ở đây là lọc LẦN HAI — đồ thị đã lọc bằng <c>duoc_biet</c> rồi. Có chủ đích: mã
        /// chunk quay về đây là dữ liệu do đồ thị chọn, và tin nó mà không lọc lại là mở một đường
        /// vòng qua bộ lọc NPC. Một mệnh đề AND rẻ hơn nhiều so với việc phải chứng minh đường vòng
        /// đó không tồn tại sau mỗi lần sửa Cypher.
        /// </para>
        /// <para>
        /// Dùng <c>ScrollAsync</c> chứ không <c>RetrieveAsync</c>: id của điểm dẫn xuất từ mã chunk
        /// nhưng đó là chi tiết của đường NẠP, và bắt đường đọc phải biết công thức băm đó là buộc
        /// hai nơi cùng giữ một bí mật. Lọc theo payload thì đường đọc chỉ cần biết mã chunk.
        /// </para>
        /// </summary>
        public async Task<IReadOnlyDictionary<string, ChunkText>> GetByCodesAsync(
            string npcName,
            IReadOnlyCollection<string> codes,
            RevealState? reveal = null,
            CancellationToken cancellationToken = default)
        {
            var found = new Dictionary<string, ChunkText>(StringComparer.Ordinal);

            if (codes.Count == 0)
                return found;

            var revealFilter = VectorSearchFilter.None.WithReveal(reveal);

            if (revealFilter.EmptyOrAnyConditions.Count > 0)
                await EnsureRevealIndexesOnceAsync(cancellationToken);

            var filter = new Filter();
            filter.Must.Add(Conditions.Match(PayloadFields.ChunkCode, codes.ToList()));
            filter.Must.Add(Translate(PayloadFields.NpcNames, npcName));

            // Cùng cổng hé lộ (stage + khóa mở) với truy hồi KNN: dựng qua cùng WithReveal và dịch qua cùng
            // AddEmptyOrAny, để hai đường không lệch nhau.
            AddEmptyOrAny(filter, revealFilter);

            var points = await _client.ScrollAsync(
                collectionName: _config.Collection,
                filter: filter,
                limit: (uint)codes.Count,
                vectorsSelector: false,
                cancellationToken: cancellationToken);

            foreach (var point in points.Result)
            {
                if (!point.Payload.TryGetValue(PayloadFields.ChunkCode, out var code))
                    continue;

                point.Payload.TryGetValue(PayloadFields.Text, out var text);
                point.Payload.TryGetValue(PayloadFields.Source, out var source);

                found[code.StringValue] = new ChunkText(
                    code.StringValue,
                    text?.StringValue ?? string.Empty,
                    source?.StringValue ?? string.Empty);
            }

            // Mã có trong đồ thị mà không có trong kho vector nghĩa là hai nhánh đã lệch nhau — hoặc
            // corpus đổi mà chưa nạp lại, hoặc luật cắt dòng đã chệch. Dòng log này là dấu hiệu duy
            // nhất của chuyện đó, nên nó phải tồn tại kể cả khi câu trả lời vẫn ra bình thường.
            if (found.Count < codes.Count)
            {
                _logger.LogDebug("Có {Missing}/{Total} mã chunk từ đồ thị không tra được văn bản cho {Npc}.",
                    codes.Count - found.Count, codes.Count, npcName);
            }

            return found;
        }

        /// <summary>
        /// Dịch bộ lọc trung lập của ứng dụng sang <see cref="Filter"/> của Qdrant.
        /// Kiểu khớp lấy từ cấu hình, nên đổi từ phrase sang keyword không phải sửa code.
        /// </summary>
        private Filter? Translate(VectorSearchFilter filter)
        {
            if (filter.IsEmpty)
                return null;

            var translated = new Filter();

            foreach (var condition in filter.Must)
                translated.Must.Add(Translate(condition.Field, condition.Value));

            AddEmptyOrAny(translated, filter);

            return translated;
        }

        /// <summary>
        /// Thêm từng điều kiện "rỗng HOẶC khớp một trong các giá trị" vào <paramref name="target"/>.
        /// <para>
        /// Mỗi điều kiện là MỘT bộ lọc con (<c>Condition.Filter</c>) đặt trong Must, bên trong là hai nhánh
        /// Should: "trường rỗng" và "trường khớp một trong các giá trị". Không đặt thẳng vào Should của bộ lọc
        /// ngoài như bản chỉ có stage: Should ở cùng một tầng là MỘT phép OR chung, nên hai cổng (stage và khóa
        /// mở) sẽ trộn thành "rỗng stage HOẶC rỗng khóa HOẶC ..." — một dòng gắn khóa chưa mở sẽ lọt qua chỉ vì
        /// nó không gắn stage. Lồng từng cổng vào bộ lọc con của riêng nó thì cổng nào cũng phải qua.
        /// </para>
        /// <para>
        /// Khớp theo DANH SÁCH (<c>MatchKeywords</c>) chứ không so sánh thứ tự: payload chỉ lưu tên, không lưu
        /// thứ tự, nên "≤ n" của stage phải được trải thành tập tên ở phía gọi. Danh sách rỗng thì bỏ nhánh khớp —
        /// một <c>MatchKeywords</c> rỗng không khớp gì cả, còn nhánh "rỗng" vẫn giữ các dòng không gắn thẻ.
        /// </para>
        /// <para>
        /// Keyword cố định, KHÔNG đi qua <c>_config.FilterMode</c>: stage và khóa mở là định danh, phải so khớp
        /// nguyên chuỗi. FilterMode là núm chỉnh riêng cho cách khớp tên NPC (phrase/text/keyword).
        /// </para>
        /// </summary>
        private static void AddEmptyOrAny(Filter target, VectorSearchFilter filter)
        {
            foreach (var condition in filter.EmptyOrAnyConditions)
            {
                var gate = new Filter();

                gate.Should.Add(new Condition { IsEmpty = new IsEmptyCondition { Key = condition.Field } });

                if (condition.Values.Count > 0)
                    gate.Should.Add(Conditions.Match(condition.Field, condition.Values.ToList()));

                target.Must.Add(new Condition { Filter = gate });
            }
        }

        /// <summary>Một điều kiện khớp, theo kiểu khớp đang chọn trong cấu hình.</summary>
        private Condition Translate(string field, string value) => _config.FilterMode switch
        {
            PayloadFilterMode.Keyword => Conditions.MatchKeyword(field, value),
            PayloadFilterMode.Text => Conditions.MatchText(field, value),
            _ => Conditions.MatchPhrase(field, value)
        };

        private static TEnum Parse<TEnum>(string value, TEnum fallback) where TEnum : struct, Enum =>
            Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed) ? parsed : fallback;
    }
}
