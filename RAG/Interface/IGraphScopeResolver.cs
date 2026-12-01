namespace RAG.Interface
{
    /// <summary>
    /// Phạm vi tri thức của MỘT lượt tra đồ thị: NPC nào, được hé lộ tới đâu (stage + khóa mở), và vì thế
    /// những dòng corpus nào CHƯA được hé lộ.
    /// <para>
    /// Đồ thị chỉ lưu mã chunk, không lưu stage hay khóa mở. Nên "chưa hé lộ" phải đi vào Cypher dưới dạng
    /// một TẬP MÃ CHUNK, và tập đó phải là MỘT giá trị dùng chung cho cả ba chỗ lọc: danh mục thực thể đưa
    /// cho LLM, truy vấn mở rộng, và bước tra nguyên văn. Tính lại ở từng chỗ thì chỉ cần một chỗ đọc corpus
    /// ở thời điểm khác là ba chỗ lọc theo ba luật khác nhau.
    /// </para>
    /// <para>
    /// Khóa mở đi vào CÙNG tập đó chứ không thành mệnh đề Cypher mới: dòng gắn khóa chưa mở là một dòng
    /// "chưa hé lộ" y hệt dòng của stage sau, nên mọi luật đã có (lọc quyền ba lần, <c>all</c> cho cạnh lập
    /// luận, bỏ mã khỏi <c>ma_chunk</c>) tự áp cho khóa mở mà không phải sửa câu Cypher nào.
    /// </para>
    /// </summary>
    /// <param name="Reveal">
    /// Cổng hé lộ của request. <see cref="RevealState.None"/> thì không lọc gì, y hệt trước khi có stage và
    /// khóa mở. Đồng thời là một phần khóa cache danh mục.
    /// </param>
    /// <param name="HiddenChunkCodes">Mã của những dòng CHƯA được hé lộ (stage sau, hoặc khóa chưa mở).</param>
    public sealed record GraphScope(string NpcName, RevealState Reveal, IReadOnlySet<string> HiddenChunkCodes)
    {
        private static readonly IReadOnlySet<string> Nothing = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Không lọc gì: request không có cổng hé lộ nào, hoặc đồ thị đang tắt.</summary>
        public static GraphScope Unrestricted(string npcName) => new(npcName, RevealState.None, Nothing);

        public bool IsHidden(string chunkCode) => HiddenChunkCodes.Contains(chunkCode);
    }

    /// <summary>
    /// Dựng <see cref="GraphScope"/> cho một request.
    /// <para>
    /// KHÔNG ném, trừ khi token của caller bị hủy. Trả <c>null</c> khi request CÓ cổng hé lộ mà không xác
    /// định được dòng nào đã hé lộ (vd. không đọc được corpus). Caller phải coi đó là suy biến chứ không được
    /// tra tiếp không lọc: tra tiếp là để lộ tri thức của màn sau, hay tri thức còn khóa, đúng lúc hệ thống
    /// đang trục trặc — lúc ít người nhìn nhất.
    /// </para>
    /// </summary>
    public interface IGraphScopeResolver
    {
        Task<GraphScope?> ResolveAsync(string npcName, RevealState reveal, CancellationToken cancellationToken = default);
    }
}
