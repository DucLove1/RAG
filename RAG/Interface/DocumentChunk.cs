namespace RAG.Interface
{
    /// <summary>
    /// Một đoạn văn bản đã cắt, sẵn sàng để nhúng và ghi vào kho vector.
    /// <para>
    /// Thay cho tuple <c>(string npcNames, string text, string? source)</c> dùng trước đây: tuple
    /// không đặt được tên trong chữ ký interface, nên người đọc phải mở implementation mới biết
    /// thứ tự ba chuỗi. Ba chuỗi cùng kiểu cạnh nhau là chỗ rất dễ hoán vị nhầm mà compiler im lặng.
    /// </para>
    /// </summary>
    /// <param name="NpcNames">NPC được biết đoạn này; đồng thời là khóa lọc khi truy hồi.</param>
    /// <param name="Text">Nội dung đoạn.</param>
    /// <param name="Source">Tên file gốc, chỉ để truy vết.</param>
    /// <param name="ChunkCode">
    /// Mã chunk <c>&lt;doc_id&gt;#L&lt;n&gt;</c>, hoặc <c>null</c> khi chiến lược cắt không sinh ra
    /// được. Đây là khóa ghép với đồ thị tri thức.
    /// </param>
    /// <param name="Metadata">Siêu dữ liệu của tài liệu chứa đoạn này, đi thẳng vào payload.</param>
    /// <param name="Stage">
    /// Giai đoạn mạch chuyện riêng của ĐOẠN này (từ <see cref="TextSegment.Stage"/>), KHÔNG lấy
    /// từ <paramref name="Metadata"/> của cả file — đây là lý do nó là tham số riêng chứ không
    /// nằm trong front matter. <c>null</c> nghĩa là đoạn luôn hiển thị.
    /// </param>
    /// <param name="FactId">Mã sự thật của riêng ĐOẠN này (từ <see cref="TextSegment.FactId"/>); <c>null</c> khi không gắn.</param>
    /// <param name="ClaimId">Mã lời đồn hoặc nhận định của riêng ĐOẠN này (từ <see cref="TextSegment.ClaimId"/>); <c>null</c> khi không gắn.</param>
    /// <param name="UnlockKey">Khóa mở của riêng ĐOẠN này (từ <see cref="TextSegment.UnlockKey"/>); <c>null</c> khi không gắn.</param>
    public sealed record DocumentChunk(string NpcNames,
                                       string Text,
                                       string? Source,
                                       string? ChunkCode,
                                       IReadOnlyDictionary<string, string> Metadata,
                                       string? Stage = null,
                                       string? FactId = null,
                                       string? ClaimId = null,
                                       string? UnlockKey = null);
}
