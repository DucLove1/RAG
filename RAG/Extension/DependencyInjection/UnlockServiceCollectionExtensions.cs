using RAG.Class.Config;
using RAG.Class.Unlocking;
using RAG.Interface;

namespace RAG.Extension.DependencyInjection
{
    /// <summary>Đăng ký khóa mở: "người chơi nhắc tới A thì NPC mới được nói B".</summary>
    public static class UnlockServiceCollectionExtensions
    {
        /// <summary>
        /// Bảng hé lộ của corpus luôn được đăng ký, kể cả khi tính năng tắt: phạm vi đồ thị đọc nó để giấu dòng
        /// của stage sau, và đó là việc không phụ thuộc khóa mở. Bộ chấm thì chọn theo cấu hình — Null Object khi
        /// tắt, nên tầng dựng ngữ cảnh không có một dòng <c>if (enabled)</c> nào.
        /// </summary>
        public static IServiceCollection AddUnlocking(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddValidatedOptions<UnlockConfig>(configuration, UnlockConfig.SectionName);

            services.AddSingleton<ICorpusRevealIndex, CorpusRevealIndex>();

            var config = configuration.GetSection(UnlockConfig.SectionName).Get<UnlockConfig>() ?? new UnlockConfig();

            if (config.Enabled)
                services.AddSingleton<IUnlockEvaluator, LlmUnlockEvaluator>();
            else
                services.AddSingleton<IUnlockEvaluator, NullUnlockEvaluator>();

            return services;
        }
    }
}
