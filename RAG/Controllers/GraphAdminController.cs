using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RAG.Class;
using RAG.Class.Constants;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Controllers
{
    /// <summary>
    /// Đường quản trị và chẩn đoán đồ thị tri thức.
    /// <para>
    /// Controller cố ý KHÔNG biết đồ thị đang bật hay tắt: khi tắt, composition root đăng ký
    /// <c>DisabledGraphAdmin</c> và mọi action ở đây tự thành 404. Nhờ vậy không có một dòng
    /// <c>if (enabled)</c> nào nhân bản ra năm chỗ.
    /// </para>
    /// </summary>
    [Route("api/graph")]
    [ApiController]
    public class GraphAdminController : ControllerBase
    {
        private readonly IGraphLoader _loader;
        private readonly IGraphSchemaAdmin _schemaAdmin;
        private readonly IGraphSearch _graphSearch;
        private readonly IGraphStatistics _statistics;
        private readonly IGraphEntityCatalog _catalog;
        private readonly IGraphScopeResolver _scopeResolver;
        private readonly IEmbeddingProvider _embeddingProvider;
        private readonly IAskContextBuilder _contextBuilder;
        private readonly PromptConfig _prompts;
        private readonly RagConfig _rag;

        public GraphAdminController(IGraphLoader loader,
                                    IGraphSchemaAdmin schemaAdmin,
                                    IGraphSearch graphSearch,
                                    IGraphStatistics statistics,
                                    IGraphEntityCatalog catalog,
                                    IGraphScopeResolver scopeResolver,
                                    IEmbeddingProvider embeddingProvider,
                                    IAskContextBuilder contextBuilder,
                                    IOptions<PromptConfig> prompts,
                                    IOptions<RagConfig> rag)
        {
            _loader = loader;
            _schemaAdmin = schemaAdmin;
            _graphSearch = graphSearch;
            _statistics = statistics;
            _catalog = catalog;
            _scopeResolver = scopeResolver;
            _embeddingProvider = embeddingProvider;
            _contextBuilder = contextBuilder;
            _prompts = prompts.Value;
            _rag = rag.Value;
        }

        /// <summary>Tạo constraint và index. Idempotent, và PHẢI chạy trước lần nạp đầu tiên.</summary>
        [HttpPost("indexes")]
        public async Task<IActionResult> PostIndexes(CancellationToken cancellationToken = default)
        {
            await _schemaAdmin.EnsureIndexesAsync(cancellationToken);
            return Ok();
        }

        [HttpPost("load")]
        public async Task<IActionResult> PostLoad(CancellationToken cancellationToken = default) =>
            Ok(await _loader.LoadAsync(cancellationToken));

        [HttpGet("verify")]
        public async Task<IActionResult> GetVerify(CancellationToken cancellationToken = default) =>
            Ok(await _loader.VerifyAsync(cancellationToken));

        /// <summary>
        /// Chạy truy hồi đồ thị rồi trả về nguyên kết quả, kèm hạt giống mà bước trích đã chọn
        /// (<c>extraction</c>). Tốn MỘT lượt LLM trích thực thể, không tốn lượt sinh câu trả lời nào.
        /// <para>
        /// Đây là công cụ quan trọng nhất của cả tầng đồ thị, tương đương <c>route-debug</c> ở node
        /// định tuyến: nó cho nhìn thẳng vào tập cạnh mà một NPC được phép thấy, nên bài kiểm phân
        /// quyền không phải đoán qua câu trả lời của mô hình.
        /// </para>
        /// <para>
        /// Endpoint này đi vòng qua cache câu trả lời, và Gemini chạy với temperature khác 0, nên hai
        /// lần gọi cùng một câu có thể chọn hạt giống khác nhau.
        /// </para>
        /// </summary>
        [HttpPost("local-search-debug")]
        public async Task<IActionResult> PostLocalSearchDebug([FromBody] GraphDebugRequest request,
                                                              CancellationToken cancellationToken = default)
        {
            var context = await _graphSearch.SearchAsync(
                new GraphSearchQuery(request.NpcName, request.Question, request.Limit ?? 0,
                                     BuildReveal(request.Stage, request.UnlockedKeys)),
                cancellationToken);

            return Ok(context);
        }

        /// <summary>
        /// Dựng ĐÚNG ngữ cảnh và user prompt mà đường trả lời sẽ gửi cho LLM — rồi dừng trước bước
        /// sinh câu trả lời.
        /// <para>
        /// Tốn một lượt nhúng, một lượt LLM chấm khóa mở (chỉ với NPC có khóa) và, khi đồ thị bật, một
        /// lượt LLM trích thực thể. Câu hỏi đi thẳng vào, không qua bộ chuẩn hóa, bộ định tuyến hay cache:
        /// đây là chỗ nhìn phần truy hồi, không phải cả pipeline.
        /// </para>
        /// <para>
        /// Gửi kèm <c>history</c> để thử khóa mở qua nhiều lượt: <c>unlock</c> trong kết quả cho biết khóa nào
        /// đã mở, khóa nào mở nhờ chính câu này, và bước chấm có hỏng không.
        /// </para>
        /// </summary>
        [HttpPost("context-debug")]
        public async Task<IActionResult> PostContextDebug([FromBody] ContextDebugRequest request,
                                                          CancellationToken cancellationToken = default)
        {
            var embedding = await _embeddingProvider.GetEmbeddingsAsync(request.Question, cancellationToken);

            var context = await _contextBuilder.BuildAsync(
                request.NpcName, request.Question, embedding, request.TopK ?? _rag.TopK,
                StageCatalog.Resolve(request.Stage),
                ConversationDtoMapper.ToConversationHistory(request.NpcName, request.Summary, request.History),
                cancellationToken);

            return Ok(new
            {
                context.HitCount,
                context.ExtraTextCount,
                context.UnlockedTextCount,
                context.RelationCount,
                context.GraphDegraded,
                context.Unlock,
                TextChars = context.Text.Length,
                GraphChars = context.Graph.Length,
                UserPrompt = _prompts.BuildUserPrompt(request.NpcName, context.Text, context.Graph, request.Question)
            });
        }

        [HttpGet("stats")]
        public IActionResult GetStats() => Ok(_statistics.GetStats());

        /// <summary>
        /// Cổng hé lộ cho các endpoint chẩn đoán. <paramref name="unlockedKeys"/> là <c>null</c> thì KHÔNG lọc
        /// theo khóa (nhìn mọi thứ NPC biết); danh sách rỗng thì lọc như lúc chưa mở khóa nào.
        /// </summary>
        private static RevealState BuildReveal(int? stage, IReadOnlyCollection<string>? unlockedKeys) =>
            new(StageCatalog.Resolve(stage),
                unlockedKeys?.ToHashSet(StringComparer.Ordinal));

        /// <summary>
        /// Danh mục thực thể mà một NPC được biết — đúng "thực đơn" đưa cho LLM trích thực thể.
        /// <para>
        /// Dùng để kiểm phân quyền bằng mắt: danh mục của Jack không được có thực thể nào chỉ xuất
        /// thân từ hồ sơ pháp y. Không gọi LLM; đọc qua cache danh mục nên lần gọi thứ hai không chạm Neo4j.
        /// </para>
        /// <para>
        /// <paramref name="stage"/> tùy chọn: danh mục của Johny ở stage 1 không được có "Tấm ảnh có
        /// đồng hồ của Johny", ở stage 3 thì phải có.
        /// </para>
        /// <para>
        /// <paramref name="unlocked"/> tùy chọn, lặp lại tham số cho từng khóa
        /// (<c>?unlocked=jack-anh&amp;unlocked=jack-gio</c>). Bỏ hẳn tham số thì KHÔNG lọc theo khóa (thấy tất cả);
        /// gửi <paramref name="lockAll"/>=true mà không kèm khóa nào thì xem đúng danh mục lúc chưa mở khóa nào.
        /// </para>
        /// </summary>
        [HttpGet("catalog-debug")]
        public async Task<IActionResult> GetCatalogDebug([FromQuery] string npcName,
                                                         [FromQuery] int? stage = null,
                                                         [FromQuery] List<string>? unlocked = null,
                                                         [FromQuery] bool lockAll = false,
                                                         CancellationToken cancellationToken = default)
        {
            var keys = unlocked is { Count: > 0 } ? unlocked : lockAll ? new List<string>() : null;
            var scope = await _scopeResolver.ResolveAsync(npcName, BuildReveal(stage, keys), cancellationToken);

            var catalog = scope is null
                ? NpcEntityCatalog.Unavailable
                : await _catalog.GetAsync(scope, cancellationToken);

            return Ok(new
            {
                catalog.Failed,
                catalog.SelfName,
                Count = catalog.Entries.Count,
                catalog.AmbiguousKeys,
                catalog.Entries
            });
        }
    }

    /// <param name="Summary">Tùy chọn, như <c>RequestDto.Summary</c>: dùng khi chấm khóa mở.</param>
    /// <param name="History">Tùy chọn, như <c>RequestDto.History</c>: các lượt trước, dùng khi chấm khóa mở.</param>
    public sealed record ContextDebugRequest(string NpcName,
                                             string Question,
                                             int? TopK,
                                             int? Stage = null,
                                             string? Summary = null,
                                             List<ConversationTurnDto>? History = null);

    /// <param name="Question">
    /// Bắt buộc: hạt giống giờ là thực thể mà LLM trích từ câu hỏi, không còn đường nhập mã chunk.
    /// </param>
    /// <param name="Limit">Số cạnh tối đa; để trống thì dùng <c>Graph:Search:MaxRelations</c>.</param>
    /// <param name="Stage">Mã số stage như <c>RequestDto.Stage</c>; để trống thì không lọc theo stage.</param>
    /// <param name="UnlockedKeys">
    /// Các khóa mở coi như đã thỏa. Để trống (<c>null</c>) thì KHÔNG lọc theo khóa; gửi <c>[]</c> thì xem đúng
    /// những gì NPC thấy khi chưa mở khóa nào.
    /// </param>
    public sealed record GraphDebugRequest(string NpcName,
                                           string Question,
                                           int? Limit,
                                           int? Stage = null,
                                           List<string>? UnlockedKeys = null);
}
