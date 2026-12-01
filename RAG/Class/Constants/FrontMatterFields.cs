namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên các khóa trong khối YAML front matter của corpus, và các giá trị có ý nghĩa với ứng dụng.
    /// <para>
    /// Là hằng GIAO THỨC với file nguồn, cùng loại với <see cref="ChunkCodes"/>: đổi một khóa ở đây
    /// là đổi định dạng của corpus, không phải tinh chỉnh một tham số. Vì vậy chúng không nằm trong
    /// <c>appsettings.json</c>.
    /// </para>
    /// </summary>
    public static class FrontMatterFields
    {
        /// <summary>Mã tài liệu. Là NGUỒN SỰ THẬT của phần trước dấu <c>#</c> trong mã chunk — tên file chỉ là phương án dự phòng.</summary>
        public const string DocId = "doc_id";

        public const string Title = "tieu_de";

        /// <summary>
        /// Ai nói ra tri thức trong tài liệu này. Đây cũng chính là danh sách NPC được biết nó, tức
        /// chính là bảng "Nhân vật dùng file nào" trong HUONG_DAN.md.
        /// </summary>
        public const string Source = "nguon";

        /// <summary>Loại tài liệu. Xem <see cref="DocumentKinds"/>.</summary>
        public const string Kind = "loai";

        /// <summary>Các màn chơi mà tài liệu này thuộc về.</summary>
        public const string Scene = "scene";

        public const string Confidence = "do_tin_cay";

        public const string Summary = "tom_tat";

        /// <summary>Dấu ngăn khối front matter, theo đúng quy ước YAML.</summary>
        public const string Delimiter = "---";

        /// <summary>Dấu ngăn giữa các tên trong <see cref="Source"/> và khi ghép lại vào payload.</summary>
        public const string SourceSeparator = ", ";

        /// <summary>
        /// Tiền tố khóa khai MỘT khóa mở: <c>mo_khoa.jack-gio: "Người chơi hỏi về giờ giấc..."</c>. Phần sau dấu
        /// chấm là tên khóa (đúng tên dùng trong thẻ <c>[mo:jack-gio]</c> ở đầu dòng), giá trị là điều kiện viết
        /// bằng ngôn ngữ tự nhiên cho bộ chấm.
        /// <para>
        /// Một khóa front matter cho mỗi khóa mở, thay vì một khối lồng nhau, vì bộ đọc front matter chỉ nhận
        /// cặp khóa-giá trị PHẲNG (xem <c>MarkdownFrontMatterExtractor</c>) — giữ định dạng đó còn rẻ hơn kéo
        /// thêm một thư viện YAML chỉ cho tính năng này.
        /// </para>
        /// </summary>
        public const string UnlockConditionPrefix = "mo_khoa.";

        /// <summary>
        /// Tiền tố khóa khai các khóa phải mở TRƯỚC: <c>mo_khoa_can.jack-gio: [jack-anh]</c>. Nhiều khóa thì là
        /// AND. Khóa phụ thuộc phải khai trong cùng tài liệu.
        /// </summary>
        public const string UnlockRequiresPrefix = "mo_khoa_can.";

        /// <summary>Dấu ngăn các phần tử của một giá trị danh sách (<c>[a, b]</c>) sau khi bộ đọc đã gỡ ngoặc vuông.</summary>
        public const char ListItemSeparator = ',';
    }

    /// <summary>
    /// Các giá trị của <see cref="FrontMatterFields.Kind"/> mà ứng dụng thật sự phân biệt.
    /// <para>
    /// CHỈ <see cref="Background"/> có ý nghĩa với code: nó là tài liệu mọi NPC đều biết, nên nó là
    /// một nhánh trong luật phân quyền. Các giá trị còn lại (<c>loi_khai_npc</c>,
    /// <c>ket_luan_chuyen_mon</c>, <c>tin_don</c>) chỉ đi vào payload để truy vết — chúng KHÔNG được
    /// ánh xạ máy móc sang <c>trang_thai</c> của cạnh trong đồ thị. Lý do nằm ở
    /// <c>10_chung_canh-sat</c>: nó mang <c>ket_luan_chuyen_mon</c> nhưng nội dung lại là kết luận
    /// SAI mà cả vụ án xoay quanh, nên ánh xạ máy móc sẽ đóng dấu "đã xác nhận" lên một đáp án giả.
    /// Trạng thái của từng cạnh do người soạn ghi tường minh trong dữ liệu đồ thị.
    /// </para>
    /// </summary>
    public static class DocumentKinds
    {
        public const string Background = "boi_canh";
    }
}
