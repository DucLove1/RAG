namespace RAG.Interface
{
    /// <summary>
    /// Corpus vi phạm luật của chính nó (hiện là luật khóa mở: dòng gắn khóa chưa khai, khóa khai mà không
    /// dòng nào dùng, phụ thuộc vòng...). Ném TRƯỚC khi nhúng hay ghi một điểm nào vào kho vector.
    /// <para>
    /// <see cref="Exception.Message"/> chứa luôn danh sách vi phạm, vì ProblemDetails chỉ mang Message: người
    /// bấm nạp phải đọc được ngay phải sửa dòng nào, không phải đi lục log.
    /// </para>
    /// </summary>
    public sealed class CorpusDataInvalidException : Exception
    {
        public CorpusDataInvalidException(string message, IReadOnlyList<string> violations) : base(message) =>
            Violations = violations;

        public IReadOnlyList<string> Violations { get; }
    }
}
