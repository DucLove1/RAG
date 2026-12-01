namespace RAG.Class.Constants
{
    /// <summary>
    /// Ký hiệu dựng khóa cache từ một <c>RevealState</c> (stage + tập khóa mở đã thỏa).
    /// <para>
    /// Là hằng cơ chế chứ không phải chính sách vận hành, cùng loại với <see cref="JsonSyntax"/>: đổi chúng
    /// không làm gì khác ngoài làm mọi entry cache cũ hết khớp. Không ký tự nào ở đây được phép xuất hiện trong
    /// tên stage hay tên khóa — cả hai đi qua <see cref="LineTags"/> nên chỉ gồm chữ, số, gạch dưới và gạch ngang.
    /// </para>
    /// </summary>
    public static class RevealCacheKey
    {
        /// <summary>Ngăn giữa phần stage và phần khóa mở.</summary>
        public const string PartSeparator = "|";

        /// <summary>Ngăn giữa các khóa mở (đã sắp theo thứ tự ordinal).</summary>
        public const string KeySeparator = ",";

        /// <summary>Phần khóa mở khi request KHÔNG lọc theo khóa — khác hẳn "lọc theo một tập rỗng".</summary>
        public const string NoUnlockGate = "*";
    }
}
