using RAG.Class.Constants;
using RAG.Class.Dto;

namespace RAG.Interface
{
    /// <summary>
    /// Kết quả khi một route "trả lời thẳng" được chọn.
    /// Chỉ mang template chứ không mang chuỗi đã render, để pipeline giữ đúng vai trò dựng prompt
    /// và bản thân đường trả lời không bao giờ phải nhìn thấy "{0}".
    /// </summary>
    /// <param name="Name">Tên route, dùng cho log và chẩn đoán.</param>
    /// <param name="Score">
    /// Điểm cosine cao nhất của route này, hoặc <c>null</c> khi quyết định KHÔNG dựa trên điểm số
    /// (chiến lược LLM chọn nhãn, không chấm điểm).
    /// <para>
    /// Cố tình để <c>null</c> chứ không nhét một giá trị canh sẵn kiểu 1.0: một điểm số bịa ra sẽ
    /// lặng lẽ vượt qua mọi phép so ngưỡng mà ai đó viết về sau, còn một điểm số vắng mặt thì không.
    /// </para>
    /// </param>
    /// <param name="SystemPromptTemplate">{0} = tên NPC, {1} = tính cách NPC.</param>
    /// <param name="UserPromptTemplate">{0} = câu hỏi đã chuẩn hóa.</param>
    /// <param name="FixedReply">
    /// Lời đáp cố định của route; khác <c>null</c> thì pipeline trả nguyên văn và KHÔNG gọi LLM.
    /// </param>
    /// <param name="Provider">
    /// Provider riêng cho câu trả lời không truy hồi của route này; <c>null</c> thì pipeline dùng
    /// provider mặc định của nó (<c>LLM:Provider</c>).
    /// </param>
    /// <param name="Model">
    /// Model riêng cho câu trả lời không truy hồi của route này; <c>null</c> thì dùng model mặc
    /// định của <see cref="Provider"/> đã chọn (hoặc của provider mặc định nếu cả hai đều bỏ trống).
    /// </param>
    /// <param name="ThinkingLevel">
    /// Mức suy nghĩ riêng cho câu trả lời không truy hồi của route này; <c>null</c> thì không gửi.
    /// </param>
    public sealed record RouteMatch(
        string Name,
        double? Score,
        string SystemPromptTemplate,
        string UserPromptTemplate,
        string? FixedReply = null,
        LlmProviderKey? Provider = null,
        string? Model = null,
        LlmThinkingLevel? ThinkingLevel = null)
    {
        /// <summary>
        /// Tuỳ chọn gọi LLM của route; <c>null</c> khi route không khai gì, để provider dùng cấu hình
        /// mặc định của nó. Gom một chỗ để đường thường và đường stream không lệch nhau.
        /// </summary>
        public LlmRequestOptions? BuildRequestOptions() =>
            Model is null && ThinkingLevel is null ? null : new LlmRequestOptions(Model, ThinkingLevel);

        /// <param name="lengthInstruction">
        /// Chỉ thị độ dài đã render sẵn, nối vào cuối system prompt. Nhận chuỗi đã render để tầng
        /// định tuyến không phải biết tới LLM provider hay ngân sách token của nó.
        /// </param>
        public string BuildSystemPrompt(string npcName, string npcPersonality, string lengthInstruction) =>
            string.Format(SystemPromptTemplate, npcName, npcPersonality) + lengthInstruction;

        public string BuildUserPrompt(string question) =>
            string.Format(UserPromptTemplate, question);
    }

    /// <summary>
    /// Đánh giá của một route đối với một câu hỏi. Chỉ phục vụ endpoint chẩn đoán, không tham gia
    /// vào luồng trả lời.
    /// </summary>
    /// <param name="Score">Điểm cosine, hoặc <c>null</c> với chiến lược không chấm điểm.</param>
    /// <param name="Threshold">Ngưỡng của route, hoặc <c>null</c> với chiến lược không có ngưỡng.</param>
    public sealed record RouteScore(string Name, double? Score, double? Threshold, bool Matched);
}
