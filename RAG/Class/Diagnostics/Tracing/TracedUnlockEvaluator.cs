using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Ghi kết quả chấm khóa mở: khóa nào đã mở, khóa nào mở nhờ chính câu này, những dòng nào được đưa thẳng vào
    /// prompt. Đây là dòng trả lời câu "vì sao NPC chưa chịu nói" / "vì sao NPC nói sớm".
    /// <para>Đầu ra thô của LLM nằm ở dòng Debug của chính bộ chấm, cùng scope.</para>
    /// </summary>
    public sealed class TracedUnlockEvaluator : IUnlockEvaluator
    {
        private readonly IUnlockEvaluator _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedUnlockEvaluator> _logger;

        public TracedUnlockEvaluator(IUnlockEvaluator inner, IOptions<RequestTraceConfig> options, ILogger<TracedUnlockEvaluator> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<UnlockEvaluation> EvaluateAsync(string npcName,
                                                          string question,
                                                          ConversationHistory history,
                                                          CancellationToken cancellationToken = default)
        {
            var evaluation = await _inner.EvaluateAsync(npcName, question, history, cancellationToken);

            if (evaluation.UnlockedKeys is null)
            {
                _logger.LogDebug("Khóa mở: không lọc theo khóa (tính năng tắt hoặc corpus không khai khóa nào)");
            }
            else if (evaluation.Failed)
            {
                _logger.LogWarning("Khóa mở: bước chấm hỏng, giấu cả {Keys} khóa của {Npc} ở lượt này", evaluation.NpcKeyCount, npcName);
            }
            else if (evaluation.NpcKeyCount == 0)
            {
                _logger.LogDebug("Khóa mở: {Npc} không có khóa nào, không gọi LLM", npcName);
            }
            else
            {
                _logger.LogInformation(
                    "Khóa mở: đã mở {Unlocked}/{Keys} [{UnlockedKeys}], mở nhờ câu này [{NewlyKeys}], đưa thẳng {NewlyLines} dòng [{NewlyCodes}]",
                    evaluation.UnlockedKeys.Count, evaluation.NpcKeyCount,
                    _config.Join(evaluation.UnlockedKeys.Order(StringComparer.Ordinal)),
                    _config.Join(evaluation.NewlyUnlockedKeys),
                    evaluation.NewlyUnlockedCodes.Count,
                    _config.Join(evaluation.NewlyUnlockedCodes));
            }

            return evaluation;
        }
    }
}
