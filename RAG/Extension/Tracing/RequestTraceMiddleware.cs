using System.Diagnostics;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;

namespace RAG.Extension.Tracing
{
    /// <summary>
    /// Gắn MỘT mã cho mỗi request và đặt nó vào scope log, nên mọi dòng log sinh ra trong request — của bất kỳ lớp
    /// nào, kể cả cảnh báo của bộ trích thực thể hay lỗi 500 của exception handler — đều mang <c>RequestId</c>.
    /// <para>
    /// Phải là middleware NGOÀI CÙNG, đứng trước <c>UseExceptionHandler</c>: đứng sau thì dòng log lỗi của chính
    /// exception handler nằm ngoài scope, đúng dòng cần truy nhất lại không có mã.
    /// </para>
    /// <para>
    /// Mã cũng được gán vào <see cref="HttpContext.TraceIdentifier"/> và trả lại trong header response; mọi
    /// ProblemDetails mang thêm trường <c>requestId</c> (xem <c>AddRequestTracing</c>) — người chơi gửi ảnh chụp lỗi
    /// là tra được log.
    /// </para>
    /// </summary>
    public sealed class RequestTraceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<RequestTraceMiddleware> _logger;

        public RequestTraceMiddleware(RequestDelegate next,
                                      IOptions<RequestTraceConfig> options,
                                      ILogger<RequestTraceMiddleware> logger)
        {
            _next = next;
            _config = options.Value;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestId = ResolveRequestId(context);
            context.TraceIdentifier = requestId;

            // OnStarting chứ không ghi ngay: SSE và ProblemDetails đều tự đặt header, và header chỉ còn sửa được
            // trước khi byte đầu tiên đi ra.
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[_config.RequestIdHeader] = requestId;
                return Task.CompletedTask;
            });

            using var scope = _logger.BeginScope(RequestTraceKeys.RequestIdScope, requestId);

            var request = context.Request;
            var quiet = _config.IsExcluded(request.Path.Value);
            var startedAt = Stopwatch.GetTimestamp();

            if (!quiet)
                _logger.LogInformation("Bắt đầu {Method} {Path}", request.Method, request.Path.Value);

            try
            {
                await _next(context);
            }
            catch (Exception exception) when (!quiet)
            {
                // Bình thường exception handler bên trong đã bắt hết; tới được đây là lỗi lọt cả lớp đó.
                _logger.LogError(exception, "Kết thúc {Method} {Path} bằng lỗi chưa xử lý sau {ElapsedMs}ms",
                    request.Method, request.Path.Value, ElapsedMs(startedAt));
                throw;
            }

            if (quiet)
                return;

            var status = context.Response.StatusCode;

            _logger.Log(status >= StatusCodes.Status500InternalServerError ? LogLevel.Warning : LogLevel.Information,
                "Kết thúc {Method} {Path} -> {Status} sau {ElapsedMs}ms",
                request.Method, request.Path.Value, status, ElapsedMs(startedAt));
        }

        /// <summary>Dùng lại mã client gửi nếu hợp lệ, không thì lấy mã sẵn có của ASP.NET cho request này.</summary>
        private string ResolveRequestId(HttpContext context)
        {
            var incoming = context.Request.Headers[_config.RequestIdHeader].ToString().Trim();

            var valid = incoming.Length > 0
                        && incoming.Length <= _config.MaxRequestIdLength
                        && incoming.All(c => char.IsAsciiLetterOrDigit(c) || RequestTraceKeys.AllowedRequestIdPunctuation.Contains(c));

            return valid ? incoming : context.TraceIdentifier;
        }

        private static long ElapsedMs(long startedAt) => (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
    }

    public static class RequestTraceApplicationBuilderExtensions
    {
        /// <summary>Gọi ĐẦU TIÊN trong pipeline, trước <c>UseExceptionHandler</c>. Tính năng tắt thì không làm gì.</summary>
        public static IApplicationBuilder UseRequestTracing(this IApplicationBuilder app)
        {
            var config = app.ApplicationServices.GetRequiredService<IOptions<RequestTraceConfig>>().Value;

            return config.Enabled ? app.UseMiddleware<RequestTraceMiddleware>() : app;
        }
    }
}
