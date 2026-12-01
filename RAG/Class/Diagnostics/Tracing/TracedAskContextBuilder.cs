using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi ĐÚNG những dòng tri thức đã vào prompt, theo nguồn: vector, mở khóa, đồ thị. Đối chiếu mã chunk ở đây
    /// với file corpus là biết câu trả lời dựa vào câu nào — dòng quan trọng nhất của cả log truy vết.
    /// </summary>
    public sealed class TracedAskContextBuilder : IAskContextBuilder
    {
        private readonly IAskContextBuilder _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedAskContextBuilder> _logger;

        public TracedAskContextBuilder(IAskContextBuilder inner, IOptions<RequestTraceConfig> options, ILogger<TracedAskContextBuilder> logger)
        {
            _inner = inner;
            _config = options.Value;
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
            var context = await _inner.BuildAsync(npcName, question, questionEmbedding, topK, stage, history, cancellationToken);
            var sources = context.Sources;

            _logger.LogInformation(
                "Ngữ cảnh: vector {Hits} [{VectorCodes}] | mở khóa {UnlockedLines} [{UnlockedCodes}] | đồ thị {GraphLines} dòng [{GraphCodes}] + {Relations} cạnh | {TextChars}+{GraphChars} ký tự, đồ thị suy biến={Degraded}",
                context.HitCount, _config.Join(sources.Vector),
                context.UnlockedTextCount, _config.Join(sources.Unlocked),
                context.ExtraTextCount, _config.Join(sources.Graph),
                context.RelationCount, context.Text.Length, context.Graph.Length, context.GraphDegraded);

            if (!context.HasContext)
                _logger.LogWarning("Ngữ cảnh rỗng cho {Npc}: không dòng tri thức nào khớp, NPC sẽ trả lời không có căn cứ", npcName);

            return context;
        }
    }
}
