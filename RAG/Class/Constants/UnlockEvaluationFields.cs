namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên trường trong đối tượng JSON mà LLM chấm khóa mở trả về.
    /// <para>
    /// Chỉ khai báo ở ĐÂY: prompt nhận hai tên này qua placeholder chứ không gõ tay trong cấu hình — cùng lý do
    /// với <see cref="GraphExtractionFields"/>: hai nơi gõ tay thì sớm muộn lệch một chữ, và bộ đọc lặng lẽ thấy
    /// đối tượng rỗng ở mọi câu hỏi, tức là không khóa nào mở được nữa.
    /// </para>
    /// </summary>
    public static class UnlockEvaluationFields
    {
        /// <summary>Các khóa thỏa nhờ những câu người chơi nói TRƯỚC câu hiện tại (hoặc trong phần tóm tắt).</summary>
        public const string Previous = "da_mo_truoc";

        /// <summary>Các khóa thỏa nhờ CHÍNH câu hiện tại của người chơi.</summary>
        public const string Current = "mo_o_cau_nay";
    }
}
