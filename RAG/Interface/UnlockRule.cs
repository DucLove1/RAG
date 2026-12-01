namespace RAG.Interface
{
    /// <summary>
    /// Một khóa mở khai trong front matter của tài liệu corpus: điều kiện hội thoại để NPC được phép nói
    /// những dòng gắn <c>[mo:&lt;khóa&gt;]</c>.
    /// </summary>
    /// <param name="Key">Tên khóa, duy nhất trong toàn corpus.</param>
    /// <param name="DocId">Tài liệu khai khóa. Chỉ NPC đọc được tài liệu này mới có khóa này.</param>
    /// <param name="Condition">Điều kiện viết bằng ngôn ngữ tự nhiên, đưa nguyên văn cho bộ chấm.</param>
    /// <param name="Requires">Các khóa phải mở trước (AND). Rỗng khi không phụ thuộc gì.</param>
    public sealed record UnlockRule(string Key, string DocId, string Condition, IReadOnlyList<string> Requires);
}
