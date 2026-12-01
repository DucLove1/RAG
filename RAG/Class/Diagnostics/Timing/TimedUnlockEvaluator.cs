using System.Globalization;
using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Timing
{
    /// <summary>
    /// Đo lượt chấm khóa mở. Cần decorator riêng vì cùng lý do với <see cref="TimedGraphEntityExtractor"/>: provider
    /// mà bộ chấm dùng là bản KEYED, tầng đo không bọc provider keyed, và bước này lại nằm TRƯỚC truy hồi — không đo
    /// thì độ trễ cộng thêm cho các NPC có khóa không ai thấy.
    /// </summary>
    public sealed class TimedUnlockEvaluator : IUnlockEvaluator
    {
        private readonly IUnlockEvaluator _inner;
        private readonly ILatencyTracker _latency;

        public TimedUnlockEvaluator(IUnlockEvaluator inner, ILatencyTracker latency)
        {
            _inner = inner;
            _latency = latency;
        }

        public async Task<UnlockEvaluation> EvaluateAsync(string npcName,
                                                          string question,
                                                          ConversationHistory history,
                                                          CancellationToken cancellationToken = default)
        {
            var evaluation = await _latency.TrackAsync(
                LatencyStages.UnlockEvaluate, () => _inner.EvaluateAsync(npcName, question, history, cancellationToken));

            // Chỉ ghi SỐ LƯỢNG, không ghi tên khóa: tên khóa là nội dung vụ án.
            if (evaluation.UnlockedKeys is { } unlocked)
            {
                _latency.Tag(LatencyTags.Unlocked, unlocked.Count.ToString(CultureInfo.InvariantCulture));
                _latency.Tag(LatencyTags.NewlyUnlocked, evaluation.NewlyUnlockedKeys.Count.ToString(CultureInfo.InvariantCulture));
            }

            return evaluation;
        }
    }
}
