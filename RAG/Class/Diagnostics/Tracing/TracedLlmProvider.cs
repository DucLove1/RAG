using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Dto;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi nguyên prompt gửi cho LLM SINH CÂU TRẢ LỜI khi <see cref="RequestTraceConfig.LogPrompts"/> bật (mức Debug).
    /// <para>
    /// Chỉ bọc đăng ký KHÔNG KHÓA — cùng phạm vi với <c>TimedLlmProvider</c>. Provider keyed của bộ chuẩn hóa, bộ
    /// định tuyến, bộ trích thực thể và bộ chấm khóa không đi qua đây; kết quả của chúng đã có dòng log riêng.
    /// </para>
    /// </summary>
    public sealed class TracedLlmProvider : ILLMProvider
    {
        private readonly ILLMProvider _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedLlmProvider> _logger;

        public TracedLlmProvider(ILLMProvider inner, IOptions<RequestTraceConfig> options, ILogger<TracedLlmProvider> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public int MaxOutputTokens => _inner.MaxOutputTokens;

        public Task<string> AskAsync(string system, string user, LlmRequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            PromptTraceLog.Log(_logger, _config, system, user);
            return _inner.AskAsync(system, user, options, cancellationToken);
        }
    }

    /// <summary>Bản streaming của <see cref="TracedLlmProvider"/>.</summary>
    public sealed class TracedLlmStreamProvider : ILLMStreamProvider
    {
        private readonly ILLMStreamProvider _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedLlmStreamProvider> _logger;

        public TracedLlmStreamProvider(ILLMStreamProvider inner, IOptions<RequestTraceConfig> options, ILogger<TracedLlmStreamProvider> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public IAsyncEnumerable<string> AskStreamAsync(string system, string user, LlmRequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            PromptTraceLog.Log(_logger, _config, system, user);
            return _inner.AskStreamAsync(system, user, options, cancellationToken);
        }
    }

    internal static class PromptTraceLog
    {
        public static void Log(ILogger logger, RequestTraceConfig config, string system, string user)
        {
            if (!config.LogPrompts || !logger.IsEnabled(LogLevel.Debug))
                return;

            logger.LogDebug("Prompt LLM trả lời\n[system]\n{System}\n[user]\n{User}",
                config.DescribePrompt(system), config.DescribePrompt(user));
        }
    }
}
