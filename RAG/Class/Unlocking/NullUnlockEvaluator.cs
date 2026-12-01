using RAG.Interface;

namespace RAG.Class.Unlocking
{
    /// <summary>
    /// Null Object khi <c>Unlock:Enabled = false</c>: không lọc theo khóa, nên mọi dòng gắn khóa truy hồi được
    /// như dòng thường — đúng hành vi trước khi có tính năng. Không gọi LLM, không đọc corpus.
    /// </summary>
    public sealed class NullUnlockEvaluator : IUnlockEvaluator
    {
        public Task<UnlockEvaluation> EvaluateAsync(string npcName,
                                                    string question,
                                                    ConversationHistory history,
                                                    CancellationToken cancellationToken = default) =>
            Task.FromResult(UnlockEvaluation.NotGated);
    }
}
