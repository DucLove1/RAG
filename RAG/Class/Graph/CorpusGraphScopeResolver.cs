using RAG.Interface;

namespace RAG.Class.Graph
{
    /// <summary>
    /// Dựng <see cref="GraphScope"/> từ các thẻ <c>[stage:...]</c> và <c>[mo:...]</c> trong corpus: một dòng
    /// bị giấu khi <see cref="RevealState.IsRevealed"/> nói nó chưa được hé lộ.
    /// <para>
    /// Đọc thẻ qua <see cref="ICorpusRevealIndex"/> — dựng từ ĐÚNG đường cắt dòng mà Qdrant được nạp theo —
    /// chứ không tự phân tích lại file. Hai bộ đếm dòng là hai ý kiến về việc <c>22_jack#L4</c> là dòng nào,
    /// và khi chúng lệch nhau thì đồ thị giấu nhầm dòng mà không ai biết. Chỉ chạm corpus khi request thật sự
    /// có cổng hé lộ.
    /// </para>
    /// </summary>
    public sealed class CorpusGraphScopeResolver : IGraphScopeResolver
    {
        private readonly ICorpusRevealIndex _index;

        public CorpusGraphScopeResolver(ICorpusRevealIndex index) => _index = index;

        public async Task<GraphScope?> ResolveAsync(string npcName,
                                                    RevealState reveal,
                                                    CancellationToken cancellationToken = default)
        {
            if (reveal.IsUnrestricted)
                return GraphScope.Unrestricted(npcName);

            var snapshot = await _index.GetAsync(cancellationToken);

            return snapshot is null
                ? null
                : new GraphScope(npcName, reveal, snapshot.HiddenCodes(reveal));
        }
    }
}
