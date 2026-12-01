using System.ComponentModel.DataAnnotations;
using RAG.Class.Constants;

namespace RAG.Class.Config
{
    /// <summary>
    /// Cấu hình khóa mở: điều kiện hội thoại "người chơi nhắc tới A thì NPC mới được nói B".
    /// <para>
    /// Từ vựng (khóa nào, điều kiện gì, dòng nào gắn khóa) KHÔNG nằm ở đây mà nằm trong corpus — front matter
    /// <c>mo_khoa.*</c> và thẻ <c>[mo:...]</c> ở đầu dòng. Ở đây chỉ có HÀNH VI: bật/tắt, model nào chấm, hạn
    /// chót, và prompt.
    /// </para>
    /// </summary>
    public class UnlockConfig : IValidatableObject
    {
        public const string SectionName = "Unlock";

        /// <summary>
        /// Bật/tắt. Tắt thì KHÔNG lọc theo khóa: mọi dòng gắn khóa đều truy hồi được như dòng thường — đúng hành
        /// vi trước khi có tính năng. Bật mà corpus không khai khóa nào thì cũng không lọc và không gọi LLM.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Provider riêng, độc lập với provider trả lời — giống bộ trích thực thể — để bước chấm không đốt hạn
        /// mức của pool sinh câu trả lời.
        /// </summary>
        public LlmProviderKey Provider { get; set; } = LlmProviderKey.Gemini;

        /// <summary>Để trống thì dùng model mặc định của provider.</summary>
        public string? Model { get; set; }

        /// <summary>Để trống thì không gửi, model chạy theo mức suy nghĩ mặc định của nhà cung cấp.</summary>
        public LlmThinkingLevel? ThinkingLevel { get; set; }

        /// <summary>
        /// Hạn chót riêng của lượt chấm. Bước này chạy TRƯỚC truy hồi (bộ lọc cần kết quả của nó), nên nó cộng
        /// thẳng vào độ trễ của các NPC có khóa. Hết hạn thì hủy hẳn lượt gọi HTTP và giấu mọi dòng gắn khóa.
        /// </summary>
        [Range(1, 600000)]
        public int TimeoutMs { get; set; } = 6000;

        /// <summary>Số lượt NGƯỜI CHƠI gần nhất (trong lịch sử client gửi) đưa cho bộ chấm. Lượt của NPC không tính.</summary>
        [Range(0, 200)]
        public int MaxPlayerTurns { get; set; } = 12;

        /// <summary>
        /// Giữ ảnh chụp "dòng nào gắn stage/khóa, khóa nào thuộc NPC nào" trong RAM bao nhiêu phút trước khi đọc
        /// lại corpus. Dùng chung cho bộ chấm, bộ lọc vector và phạm vi đồ thị — một bảng, nên ba chỗ không lệch
        /// nhau. Đây là độ trễ tối đa giữa lúc sửa corpus và lúc bộ lọc thấy thay đổi.
        /// </summary>
        [Range(1, 1440)]
        public int CorpusIndexCacheMinutes { get; set; } = 30;

        /// <summary>
        /// {0} = tên NPC, {1} = danh sách khóa, {2} = tên trường "đã mở trước", {3} = tên trường "mở ở câu này".
        /// Ngoặc nhọn literal (JSON mẫu) PHẢI viết <c>{{ }}</c>.
        /// </summary>
        public string SystemPromptTemplate { get; set; } = string.Empty;

        /// <summary>{0} = khối tóm tắt (có thể rỗng), {1} = các lượt cũ của người chơi, {2} = câu hiện tại.</summary>
        public string UserPromptTemplate { get; set; } = string.Empty;

        /// <summary>Một dòng của danh sách khóa: {0} = tên khóa, {1} = điều kiện, {2} = phần phụ thuộc (có thể rỗng).</summary>
        public string RuleLineTemplate { get; set; } = "- {0}: {1}{2}";

        /// <summary>Phần phụ thuộc gắn vào dòng khóa: {0} = các khóa phải mở trước.</summary>
        public string RequiresTemplate { get; set; } = " (chỉ có nghĩa sau khi đã mở: {0})";

        public string RequiresSeparator { get; set; } = ", ";

        /// <summary>Một lượt cũ của người chơi: {0} = nội dung.</summary>
        public string TurnLineTemplate { get; set; } = "- {0}";

        /// <summary>Khối tóm tắt: {0} = bản tóm tắt. Không có tóm tắt thì khối này rỗng hẳn.</summary>
        public string SummaryTemplate { get; set; } = "{0}";

        /// <summary>Thay cho danh sách lượt cũ khi người chơi chưa nói gì trước câu hiện tại.</summary>
        public string NoPreviousTurnsText { get; set; } = string.Empty;

        /// <summary>Ngăn giữa các dòng trong danh sách khóa và danh sách lượt.</summary>
        public string LineSeparator { get; set; } = "\n";

        public string BuildSystemPrompt(string npcName, string ruleCatalog) =>
            string.Format(SystemPromptTemplate, npcName, ruleCatalog, UnlockEvaluationFields.Previous, UnlockEvaluationFields.Current);

        public string BuildUserPrompt(string? summary, string previousTurns, string question) =>
            string.Format(UserPromptTemplate,
                          string.IsNullOrWhiteSpace(summary) ? string.Empty : string.Format(SummaryTemplate, summary),
                          previousTurns,
                          question);

        public string BuildRuleLine(string key, string condition, IReadOnlyList<string> requires) =>
            string.Format(RuleLineTemplate,
                          key,
                          condition,
                          requires.Count == 0 ? string.Empty : string.Format(RequiresTemplate, string.Join(RequiresSeparator, requires)));

        public string BuildTurnLine(string content) => string.Format(TurnLineTemplate, content);

        /// <summary>
        /// Chạy thử mọi template lúc khởi động. Một dấu <c>{</c> quên nhân đôi không làm app chết — nó làm MỌI
        /// lượt chấm ném <c>FormatException</c>, bị nuốt thành "chấm hỏng", và không khóa nào mở được nữa: người
        /// chơi kẹt mà log chỉ có cảnh báo. Chặn khởi động ở đây rẻ hơn nhiều.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enabled)
                yield break;

            if (string.IsNullOrWhiteSpace(SystemPromptTemplate) || !SystemPromptTemplate.Contains("{1}", StringComparison.Ordinal))
            {
                yield return new ValidationResult(
                    $"{SectionName}:SystemPromptTemplate phải chứa {{1}} (danh sách khóa); thiếu nó thì LLM không có gì để chấm.",
                    new[] { nameof(SystemPromptTemplate) });
            }

            if (string.IsNullOrWhiteSpace(UserPromptTemplate) || !UserPromptTemplate.Contains("{2}", StringComparison.Ordinal))
            {
                yield return new ValidationResult(
                    $"{SectionName}:UserPromptTemplate phải chứa {{2}} (câu hiện tại của người chơi).",
                    new[] { nameof(UserPromptTemplate) });
            }

            var broken = new List<string>();

            if (!TryFormat(() => BuildSystemPrompt(string.Empty, string.Empty)))
                broken.Add(nameof(SystemPromptTemplate));

            if (!TryFormat(() => BuildUserPrompt(nameof(SummaryTemplate), string.Empty, string.Empty)))
                broken.Add($"{nameof(UserPromptTemplate)}/{nameof(SummaryTemplate)}");

            if (!TryFormat(() => BuildRuleLine(string.Empty, string.Empty, new[] { string.Empty })))
                broken.Add($"{nameof(RuleLineTemplate)}/{nameof(RequiresTemplate)}");

            if (!TryFormat(() => BuildTurnLine(string.Empty)))
                broken.Add(nameof(TurnLineTemplate));

            if (broken.Count > 0)
            {
                yield return new ValidationResult(
                    $"{SectionName}: template sai cú pháp string.Format ({string.Join(", ", broken)}). " +
                    "Ngoặc nhọn literal phải viết {{ và }}, placeholder phải nằm trong số được mô tả.",
                    broken);
            }
        }

        private static bool TryFormat(Func<string> format)
        {
            try
            {
                format();
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
