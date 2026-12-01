using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi câu hỏi trước và sau khi chuẩn hóa. Câu đã chuẩn hóa mới là thứ đi vào định tuyến, nhúng và chấm khóa —
    /// một lần viết lại sai ("thế còn hắn?" thành nhầm người) giải thích được cả chuỗi phía sau.
    /// <para>Bọc NGOÀI cache chuẩn hóa, nên lần trúng cache vẫn hiện ra trên log.</para>
    /// </summary>
    public sealed class TracedQueryNormalizer : IQueryNormalizer
    {
        private readonly IQueryNormalizer _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedQueryNormalizer> _logger;

        public TracedQueryNormalizer(IQueryNormalizer inner, IOptions<RequestTraceConfig> options, ILogger<TracedQueryNormalizer> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<string> NormalizeAsync(string question,
                                                 ConversationHistory history,
                                                 CancellationToken cancellationToken = default)
        {
            var normalized = await _inner.NormalizeAsync(question, history, cancellationToken);

            if (string.Equals(question, normalized, StringComparison.Ordinal))
                _logger.LogInformation("Chuẩn hóa: giữ nguyên câu hỏi");
            else
                _logger.LogInformation("Chuẩn hóa: {Original} => {Normalized}", _config.Describe(question), _config.Describe(normalized));

            return normalized;
        }
    }
}
