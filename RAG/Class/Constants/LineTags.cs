namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên các thẻ tiền tố <c>[tên:giá_trị]</c> ở ĐẦU một dòng corpus, tách khỏi nội dung trước khi nhúng.
    /// <para>
    /// Là hằng GIAO THỨC với file nguồn, cùng loại với <see cref="ChunkCodes"/> và
    /// <see cref="FrontMatterFields"/>: đổi tên một thẻ ở đây là đổi định dạng của corpus, nên chúng không nằm trong
    /// <c>appsettings.json</c>.
    /// </para>
    /// </summary>
    public static class LineTags
    {
        /// <summary>Giai đoạn mạch chuyện mà dòng này được hé lộ. Xem <see cref="StageCatalog"/>.</summary>
        public const string Stage = "stage";

        /// <summary>
        /// Mã sự thật (ví dụ <c>F-T-13</c>) của dòng, để truy vết một chunk về đúng mục trong bảng sự thật của kịch bản.
        /// </summary>
        public const string Fact = "fact";

        /// <summary>
        /// Mã lời đồn hoặc nhận định (ví dụ <c>C-03</c>) mà NPC đang tin. Tách khỏi <see cref="Fact"/> vì đây KHÔNG
        /// phải sự thật, và hai loại mã không được lẫn vào nhau khi truy vết.
        /// </summary>
        public const string Claim = "claim";

        /// <summary>
        /// Khóa mở (ví dụ <c>jack-gio</c>): dòng này chỉ được hé lộ khi người chơi đã thỏa điều kiện của khóa, khai
        /// trong front matter của CHÍNH tài liệu đó (<see cref="FrontMatterFields.UnlockConditionPrefix"/>). Đây là
        /// cổng "nhắc A thì mới được nói B" — khác <see cref="Stage"/> (tiến độ game do client gửi), khóa do server tự
        /// chấm từ lời người chơi.
        /// </summary>
        public const string Unlock = "mo";

        /// <summary>Mọi tên thẻ mà bộ đọc tiền tố nhận ra. Tên lạ được giữ nguyên trong nội dung dòng.</summary>
        public static readonly IReadOnlyList<string> All = new[] { Stage, Fact, Claim, Unlock };
    }
}
