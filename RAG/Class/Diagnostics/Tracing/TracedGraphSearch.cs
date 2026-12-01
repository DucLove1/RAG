using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi nhánh đồ thị: hạt giống mà LLM trích được, số cạnh, và (mức Debug) từng cạnh đã vào prompt.
    /// </summary>
    public sealed class TracedGraphSearch : IGraphSearch
    {
        private readonly IGraphSearch _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedGraphSearch> _logger;

        public TracedGraphSearch(IGraphSearch inner, IOptions<RequestTraceConfig> options, ILogger<TracedGraphSearch> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<GraphContext> SearchAsync(GraphSearchQuery query, CancellationToken cancellationToken = default)
        {
            var context = await _inner.SearchAsync(query, cancellationToken);
            var extraction = context.Extraction;

            // Không có bước trích nào chạy: đồ thị đang tắt (Null Object).
            if (extraction is null && !context.Degraded)
            {
                _logger.LogDebug("Đồ thị: không chạy (đang tắt)");
                return context;
            }

            _logger.Log(context.Degraded ? LogLevel.Warning : LogLevel.Information,
                "Đồ thị: hạt giống [{Entities}], quan hệ quan tâm [{Intents}], {Edges} cạnh, {Lines} dòng dẫn chứng, suy biến={Degraded}",
                _config.Join(extraction?.Entities), _config.Join(extraction?.RelationTypes),
                context.Relations.Count, context.SupportingChunkCodes.Count, context.Degraded);

            if (context.Relations.Count > 0 && _logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("Đồ thị: các cạnh [{Relations}]",
                    _config.Join(context.Relations.Select(relation =>
                        $"{relation.Source} -{relation.Relation}{(relation.Negated ? "(phủ định)" : string.Empty)}-> {relation.Target} ({relation.Status}; {string.Join(" ", relation.ChunkCodes)})")));
            }

            return context;
        }
    }
}
