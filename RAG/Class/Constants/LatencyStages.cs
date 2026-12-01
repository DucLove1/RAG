namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên các stage được đo. Hằng chứ không phải chuỗi rải rác: tên stage xuất hiện ở hai nơi cách
    /// xa nhau — decorator ghi vào, và cấu hình <c>Latency:DisabledStages</c> lọc ra. Gõ lệch một
    /// chữ ở chỗ thứ hai thì cấu hình lặng lẽ không có tác dụng gì.
    /// </summary>
    public static class LatencyStages
    {
        // Đường trả lời, theo đúng thứ tự AskPipeline chạy.
        public const string Normalize = "normalize";
        public const string Route = "route";

        /// <summary>
        /// Router Jev: từ lúc gửi câu hỏi tới lúc chọn xong route. LỒNG trong <see cref="Route"/>;
        /// vắng mặt nghĩa là cache quyết định đã trúng. Cùng cửa sổ đo với <see cref="RouteLlm"/>.
        /// </summary>
        public const string RouteJev = "routeJev";

        /// <summary>Router LLM: từ lúc gửi câu hỏi tới lúc parse xong nhãn route. Cùng cửa sổ với <see cref="RouteJev"/>.</summary>
        public const string RouteLlm = "routeLlm";

        public const string Embedding = "embedding";

        /// <summary>
        /// Lượt LLM chấm khóa mở (gồm cả đọc bảng khóa). Chạy TRƯỚC hai nhánh truy hồi, bên trong
        /// <see cref="ContextBuild"/>, vì bộ lọc của cả hai nhánh cần kết quả của nó. Vắng mặt hoặc gần bằng 0
        /// với NPC không có khóa nào — không có điều kiện thì không gọi LLM.
        /// </summary>
        public const string UnlockEvaluate = "unlockEvaluate";

        public const string VectorSearch = "vectorSearch";

        /// <summary>
        /// Toàn bộ bước dựng ngữ cảnh: nhánh vector và nhánh đồ thị chạy SONG SONG bên trong nó.
        /// <para>
        /// Đây là con số chứng minh hai nhánh có chạy song song thật: báo cáo chỉ ghi tổng thời gian
        /// của từng stage chứ không ghi mốc bắt đầu, nên không nhìn trực tiếp được hai stage chồng
        /// nhau. Song song thì stage này xấp xỉ <c>max(vectorSearch, graphSearch + chunkResolve)</c>;
        /// tuần tự thì nó xấp xỉ TỔNG của chúng.
        /// </para>
        /// </summary>
        public const string ContextBuild = "contextBuild";

        /// <summary>
        /// Nhánh đồ thị trừ phần tra nguyên văn: danh mục + LLM trích thực thể + Neo4j mở rộng. LỒNG
        /// NHAU với <see cref="GraphExtract"/> — cộng hai con số là đếm phần trích hai lần.
        /// </summary>
        public const string GraphSearch = "graphSearch";

        /// <summary>Lượt LLM trích thực thể (gồm cả đọc danh mục). Nằm TRONG <see cref="GraphSearch"/>.</summary>
        public const string GraphExtract = "graphExtract";

        /// <summary>Tra nguyên văn các dòng mà cạnh đồ thị trỏ tới.</summary>
        public const string ChunkResolve = "chunkResolve";
        public const string LlmAnswer = "llmAnswer";
        /// <summary>
        /// Thời gian tới TOKEN ĐẦU TIÊN, chỉ tồn tại ở đường streaming.
        /// <para>
        /// Đây là con số DUY NHẤT chứng minh streaming có tác dụng: tổng thời gian sinh chữ không
        /// đổi, thứ đổi là khoảng người chơi ngồi nhìn màn hình trống. Không đo thì không có cách
        /// nào cãi lại câu "tính năng này chẳng nhanh hơn gì".
        /// </para>
        /// <para>
        /// Tổng thời gian bơm token thì CỐ Ý dùng lại <see cref="LlmAnswer"/> chứ không đẻ tên mới,
        /// nhờ vậy dòng log của ask và của askStream so được thẳng cột với nhau cho cùng một câu
        /// hỏi, và stage này là phần cộng thêm thuần tuý.
        /// </para>
        /// </summary>
        public const string LlmFirstToken = "llmFirstToken";

        // Đường nạp dữ liệu.
        public const string EmbeddingBatch = "embeddingBatch";
        public const string VectorUpsert = "vectorUpsert";
        public const string CollectionEnsure = "collectionEnsure";
        public const string CollectionCreate = "collectionCreate";

        // Endpoint gộp lịch sử hội thoại.
        public const string Compaction = "compaction";
    }

    /// <summary>Tên các phiên đo, tức giá trị <c>Operation</c> của báo cáo.</summary>
    public static class LatencyOperations
    {
        public const string Ask = "ask";

            /// <summary>
            /// Tách khỏi <see cref="Ask"/> chứ không gộp chung. Hai phiên có tập stage khác nhau
            /// (llmFirstToken chỉ tồn tại ở đây) và tổng thời gian của phiên streaming còn bao gồm
            /// cả tốc độ ĐỌC của client. Gộp một tên thì mọi phép lọc "ask chậm" sẽ trộn hai phân
            /// bố khác hẳn nhau, và ngưỡng cảnh báo sẽ kêu ở gần như mọi request streaming.
            /// </summary>
            public const string AskStream = "askStream";
        public const string Ingest = "ingest";
        public const string CompactHistory = "compactHistory";
    }
}
