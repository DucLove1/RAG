using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RAG.Class.Config
{
    /// <summary>
    /// Cấu hình truy vết request: mỗi request một mã, mọi dòng log của request đó mang mã ấy, và từng chặng của
    /// đường trả lời (câu hỏi → chuẩn hóa → định tuyến → khóa mở → đồ thị → ngữ cảnh → câu trả lời) để lại một dòng.
    /// <para>
    /// Khác tầng đo độ trễ: tầng đó gói cả request vào MỘT dòng số liệu; tầng này kể lại request đã ĐI QUA những gì
    /// — để khi người chơi báo "NPC nói sai" thì lần được câu hỏi đó đã lấy những dòng tri thức nào.
    /// </para>
    /// </summary>
    public class RequestTraceConfig
    {
        public const string SectionName = "RequestTrace";

        /// <summary>Tắt thì không đăng ký middleware lẫn decorator nào: chi phí đúng bằng không.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Header mang mã request. Client gửi kèm thì server dùng lại đúng mã đó (nối được log Unity với log server);
        /// không gửi thì server tự sinh. Response luôn trả lại header này.
        /// </summary>
        [Required(AllowEmptyStrings = false)]
        public string RequestIdHeader { get; set; } = "X-Request-Id";

        /// <summary>Mã client gửi dài hơn thì bỏ, server tự sinh mã mới.</summary>
        [Range(1, 256)]
        public int MaxRequestIdLength { get; set; } = 64;

        /// <summary>Đường dẫn không ghi dòng bắt đầu/kết thúc (vd. health check bị gọi liên tục). So khớp không phân biệt hoa thường.</summary>
        public List<string> ExcludedPaths { get; set; } = new() { "/api/query/check-health" };

        /// <summary>
        /// Ghi NGUYÊN VĂN câu hỏi, câu đã chuẩn hóa và câu trả lời. Tắt thì chỉ ghi độ dài — dùng khi không muốn log
        /// lưu lời người chơi. Mã chunk, tên khóa mở, tên thực thể vẫn được ghi: đó là dữ liệu của game, không phải
        /// của người chơi.
        /// </summary>
        public bool LogContent { get; set; } = true;

        /// <summary>Văn bản dài hơn thì cắt, để một câu trả lời dài không chiếm cả màn hình log.</summary>
        [Range(1, 1000000)]
        public int MaxTextLength { get; set; } = 400;

        /// <summary>
        /// Ghi cả system prompt và user prompt gửi cho LLM SINH CÂU TRẢ LỜI (mức Debug). Mặc định tắt: mỗi prompt
        /// mang cả khối ngữ cảnh vài nghìn ký tự. Bật khi cần xem mô hình đã thật sự nhận được gì.
        /// </summary>
        public bool LogPrompts { get; set; } = false;

        [Range(1, 1000000)]
        public int MaxPromptLength { get; set; } = 12000;

        /// <summary>Gắn vào cuối văn bản bị cắt.</summary>
        public string TruncationSuffix { get; set; } = "…";

        /// <summary>Thay cho văn bản khi <see cref="LogContent"/> tắt: {0} = số ký tự.</summary>
        public string HiddenContentFormat { get; set; } = "<{0} ký tự>";

        /// <summary>Thay cho giá trị vắng mặt (stage không gửi, danh sách rỗng).</summary>
        public string NoneText { get; set; } = "-";

        public string ListSeparator { get; set; } = ", ";

        /// <summary>Format điểm route.</summary>
        public string ScoreFormat { get; set; } = "F3";

        /// <summary>Văn bản người chơi hoặc mô hình viết: nguyên văn (đã cắt) khi được phép, không thì chỉ độ dài.</summary>
        public string Describe(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return NoneText;

            return LogContent
                ? Clip(text, MaxTextLength)
                : string.Format(CultureInfo.InvariantCulture, HiddenContentFormat, text.Length);
        }

        public string DescribePrompt(string text) => Clip(text, MaxPromptLength);

        public string Join(IEnumerable<string>? items)
        {
            var list = items?.ToList();
            return list is null || list.Count == 0 ? NoneText : string.Join(ListSeparator, list);
        }

        public string OrNone(string? value) => string.IsNullOrWhiteSpace(value) ? NoneText : value;

        public string FormatScore(double? score) =>
            score?.ToString(ScoreFormat, CultureInfo.InvariantCulture) ?? NoneText;

        public bool IsExcluded(string? path) =>
            path is not null && ExcludedPaths.Any(excluded => string.Equals(excluded, path, StringComparison.OrdinalIgnoreCase));

        private string Clip(string text, int max) =>
            text.Length <= max ? text : text[..max] + TruncationSuffix;
    }
}
