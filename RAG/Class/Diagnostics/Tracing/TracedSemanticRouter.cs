using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi quyết định định tuyến: khớp route thì cả phần truy hồi (khóa mở, vector, đồ thị) KHÔNG chạy, và không có
    /// dòng này thì một request thiếu hẳn các dòng đó trông như request chết giữa chừng.
    /// </summary>
    public sealed class TracedSemanticRouter : ISemanticRouter
    {
        private readonly ISemanticRouter _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedSemanticRouter> _logger;

        public TracedSemanticRouter(ISemanticRouter inner, IOptions<RequestTraceConfig> options, ILogger<TracedSemanticRouter> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<RouteMatch?> RouteAsync(string question, CancellationToken cancellationToken = default)
        {
            var route = await _inner.RouteAsync(question, cancellationToken);

            if (route is null)
            {
                _logger.LogInformation("Định tuyến: không khớp route nào, đi đường truy hồi");
            }
            else
            {
                _logger.LogInformation("Định tuyến: khớp route {Route} (điểm {Score}, lời đáp cố định={FixedReply}), trả lời không truy hồi",
                    route.Name, _config.FormatScore(route.Score), route.FixedReply is not null);
            }

            return route;
        }
    }
}
