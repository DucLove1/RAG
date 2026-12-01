using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Class.Diagnostics.Tracing;
using RAG.Interface;

namespace RAG.Extension.DependencyInjection
{
    /// <summary>
    /// Đăng ký log truy vết request. Toàn bộ mối quan tâm nằm gọn trong file này và trong middleware
    /// <c>RequestTraceMiddleware</c>: không một dòng nào của pipeline hay của các module khác phải biết mình đang
    /// bị ghi log — cùng cách tầng đo độ trễ làm.
    /// </summary>
    public static class RequestTraceServiceCollectionExtensions
    {
        /// <summary>
        /// PHẢI gọi SAU mọi module sở hữu các interface bị bọc, và TRƯỚC <c>AddLatencyTracking</c> (dòng đó phải
        /// đứng cuối). Options luôn được đăng ký, kể cả khi tắt: middleware đọc nó để quyết định có gắn vào không.
        /// </summary>
        public static IServiceCollection AddRequestTracing(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddValidatedOptions<RequestTraceConfig>(configuration, RequestTraceConfig.SectionName);

            var config = configuration.GetSection(RequestTraceConfig.SectionName).Get<RequestTraceConfig>() ?? new RequestTraceConfig();

            if (!config.Enabled)
                return services;

            // Mã request vào MỌI ProblemDetails, kể cả lỗi 400 validate tự sinh của [ApiController]: header response
            // dễ bị client bỏ qua, còn thân lỗi thì Unity luôn đọc. Giữ lại cấu hình cũ nếu đã có ai đặt.
            services.Configure<ProblemDetailsOptions>(options =>
            {
                var previous = options.CustomizeProblemDetails;

                options.CustomizeProblemDetails = context =>
                {
                    previous?.Invoke(context);
                    context.ProblemDetails.Extensions[RequestTraceKeys.ProblemDetailsField] = context.HttpContext.TraceIdentifier;
                };
            });

            services.Decorate<IAskService>((inner, sp) => new TracedAskService(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedAskService>>()));

            services.Decorate<IAskStreamService>((inner, sp) => new TracedAskStreamService(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedAskStreamService>>()));

            services.Decorate<IQueryNormalizer>((inner, sp) => new TracedQueryNormalizer(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedQueryNormalizer>>()));

            services.Decorate<ISemanticRouter>((inner, sp) => new TracedSemanticRouter(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedSemanticRouter>>()));

            services.Decorate<IUnlockEvaluator>((inner, sp) => new TracedUnlockEvaluator(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedUnlockEvaluator>>()));

            services.Decorate<IAskContextBuilder>((inner, sp) => new TracedAskContextBuilder(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedAskContextBuilder>>()));

            services.Decorate<IGraphSearch>((inner, sp) => new TracedGraphSearch(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedGraphSearch>>()));

            services.Decorate<ILLMProvider>((inner, sp) => new TracedLlmProvider(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedLlmProvider>>()));

            services.Decorate<ILLMStreamProvider>((inner, sp) => new TracedLlmStreamProvider(
                inner, Options(sp), sp.GetRequiredService<ILogger<TracedLlmStreamProvider>>()));

            return services;
        }

        private static IOptions<RequestTraceConfig> Options(IServiceProvider provider) =>
            provider.GetRequiredService<IOptions<RequestTraceConfig>>();
    }
}
