namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên các nhãn gắn kèm một phiên đo. Nhãn trả lời câu "vì sao phiên này lại có đúng những stage
    /// đó" — thiếu chúng thì một phiên chỉ có ba stage trông giống hệt một phiên bị lỗi giữa chừng.
    /// </summary>
    public static class LatencyTags
    {
        /// <summary>Nhánh nào của AskPipeline đã chạy. Suy ra từ các nhãn dưới đây.</summary>
        public const string Branch = "branch";

        public const string Npc = "npc";

        /// <summary>Tên route đã khớp, hoặc <see cref="None"/>.</summary>
        public const string Route = "route";

        /// <summary>Số kết quả Qdrant trả về. Truy hồi 0 kết quả là nguyên nhân số một của câu trả lời "tôi không biết".</summary>
        public const string Hits = "hits";

        /// <summary>Số thực thể hạt giống mà bước trích chọn được. 0 nghĩa là đồ thị không chạm Neo4j.</summary>
        public const string Entities = "entities";

        /// <summary>Số loại quan hệ mà bước trích đoán người hỏi quan tâm.</summary>
        public const string Intents = "intents";

        /// <summary>Số cạnh đồ thị trả về (trước khi cắt theo ngân sách ký tự của prompt).</summary>
        public const string Edges = "edges";

        /// <summary>Số khóa mở đã thỏa ở lượt này. Chỉ ghi khi có lọc theo khóa.</summary>
        public const string Unlocked = "unlocked";

        /// <summary>Số khóa mở NHỜ CHÍNH câu này — những dòng của chúng được đưa thẳng vào prompt.</summary>
        public const string NewlyUnlocked = "newlyUnlocked";
    }

    /// <summary>
    /// Giá trị của nhãn. Là hằng chứ không phải chuỗi trần vì chúng vừa được GHI ở decorator này vừa
    /// được SO SÁNH ở decorator khác (<c>TimedAskService</c> đọc nhãn route để suy ra
    /// nhánh) — hai chỗ lệch nhau một chữ thì nhánh luôn bị đoán sai mà không có gì báo.
    /// </summary>
    public static class LatencyTagValues
    {
        public const string None = "none";

        // Hai nhánh của AskPipeline.
        public const string BranchRouted = "routed";
        public const string BranchRetrieval = "retrieval";
    }
}
