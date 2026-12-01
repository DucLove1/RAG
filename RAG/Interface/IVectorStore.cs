namespace RAG.Interface
{
    /// <summary>Một điểm dữ liệu chuẩn bị ghi vào kho vector.</summary>
    public sealed record VectorRecord(Guid Id, float[] Vector, IReadOnlyDictionary<string, object> Payload);

    /// <summary>Một kết quả truy hồi, kèm điểm tương đồng.</summary>
    public sealed record VectorHit(Guid Id, float Score, IReadOnlyDictionary<string, string> Payload);

    /// <summary>
    /// Một điều kiện lọc: trường <paramref name="Field"/> phải khớp <paramref name="Value"/>.
    /// <para>
    /// Cố tình KHÔNG nói khớp theo kiểu gì (phrase, keyword, full-text). Đó là chi tiết của từng
    /// kho vector và được chọn qua cấu hình, chứ không phải điều mà tầng nghiệp vụ cần biết.
    /// </para>
    /// </summary>
    public sealed record PayloadMatchCondition(string Field, string Value);

    /// <summary>
    /// Một điều kiện "trường <paramref name="Field"/> RỖNG (payload không có khóa đó) HOẶC khớp MỘT TRONG
    /// <paramref name="Values"/>".
    /// <para>
    /// Đây là hình dạng chung của mọi cổng hé lộ theo dòng: dòng không gắn thẻ thì luôn qua (nhánh "rỗng"),
    /// dòng có gắn thì phải nằm trong tập được phép. Stage truyền tập tích lũy (<c>["1","2","3"]</c> ở stage 3),
    /// khóa mở truyền tập khóa đã thỏa. Danh sách rỗng là hợp lệ và nghĩa là chỉ còn các dòng không gắn thẻ.
    /// </para>
    /// </summary>
    public sealed record PayloadEmptyOrAnyCondition(string Field, IReadOnlyList<string> Values);

    /// <summary>
    /// Bộ lọc payload đi kèm truy vấn. Mọi điều kiện trong <see cref="Must"/> phải cùng đúng (AND), và
    /// MỌI điều kiện trong <see cref="EmptyOrAny"/> cũng phải cùng đúng — mỗi cái tự là một phép OR
    /// "rỗng hoặc khớp" của riêng nó.
    /// </summary>
    public sealed record VectorSearchFilter(IReadOnlyList<PayloadMatchCondition> Must,
                                            IReadOnlyList<PayloadEmptyOrAnyCondition>? EmptyOrAny = null)
    {
        public static VectorSearchFilter None { get; } = new(Array.Empty<PayloadMatchCondition>());

        public static VectorSearchFilter Match(string field, string value) =>
            new(new[] { new PayloadMatchCondition(field, value) });

        /// <summary>Điều kiện "rỗng hoặc khớp" đã thêm; không bao giờ null.</summary>
        public IReadOnlyList<PayloadEmptyOrAnyCondition> EmptyOrAnyConditions =>
            EmptyOrAny ?? Array.Empty<PayloadEmptyOrAnyCondition>();

        public bool IsEmpty => Must.Count == 0 && EmptyOrAnyConditions.Count == 0;

        /// <summary>
        /// Thêm điều kiện "trường <paramref name="field"/> rỗng HOẶC khớp một trong
        /// <paramref name="values"/>", giữ nguyên mọi điều kiện đã có.
        /// <para>
        /// "Rỗng" nghĩa là payload không có khóa đó — đúng hệt những chunk không bao giờ gắn thẻ tương ứng.
        /// Nhờ vậy một NPC không dùng tính năng không bị ảnh hưởng gì khi filter này được áp lên: toàn bộ
        /// chunk của NPC đó rỗng trường ấy, nên nhánh "rỗng" của OR luôn đúng.
        /// </para>
        /// </summary>
        public VectorSearchFilter WithEmptyOrAny(string field, IReadOnlyList<string> values) =>
            this with { EmptyOrAny = EmptyOrAnyConditions.Append(new PayloadEmptyOrAnyCondition(field, values)).ToList() };
    }

    /// <summary>
    /// Kho vector của ứng dụng.
    /// <para>
    /// Tên interface cố tình KHÔNG mang tên nhà cung cấp, và toàn bộ chữ ký chỉ dùng kiểu của
    /// ứng dụng. Bản trước (<c>IQdrantProvider</c>) nhận thẳng <c>Qdrant.Client.Grpc.Filter</c>
    /// và <c>using static RAG.Class.QdrantProvider</c> — tức là interface phụ thuộc vào
    /// implementation, đúng chiều ngược lại của DIP; hệ quả là pipeline phải tự dựng <c>Filter</c>
    /// của gRPC mới gọi được truy hồi.
    /// </para>
    /// </summary>
    public interface IVectorStore
    {
        /// <param name="dimension">Số chiều vector, lấy từ nhà cung cấp embedding.</param>
        Task CreateCollectionAsync(ulong dimension, CancellationToken cancellationToken = default);

        /// <summary>Đảm bảo collection tồn tại. Cài đặt nên chỉ chạm mạng đúng một lần.</summary>
        Task EnsureCollectionExistsAsync(ulong dimension, CancellationToken cancellationToken = default);

        Task UpsertAsync(IEnumerable<VectorRecord> records, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<VectorHit>> SearchAsync(float[] queryVector,
                                                   VectorSearchFilter filter,
                                                   int topK,
                                                   CancellationToken cancellationToken = default);
    }
}
