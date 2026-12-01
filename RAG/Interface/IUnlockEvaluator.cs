namespace RAG.Interface
{
    /// <summary>
    /// Kết quả chấm khóa mở cho một lượt hỏi.
    /// </summary>
    /// <param name="UnlockedKeys">
    /// Mọi khóa đã thỏa tính tới câu hiện tại, ĐÃ hậu kiểm (tên có thật, đủ khóa phụ thuộc). <c>null</c> khi
    /// không lọc theo khóa (tính năng tắt hoặc corpus không khai khóa nào) — xem <see cref="RevealState.UnlockedKeys"/>.
    /// </param>
    /// <param name="NewlyUnlockedKeys">Các khóa mở NHỜ CHÍNH câu hiện tại, theo thứ tự tên khóa.</param>
    /// <param name="NewlyUnlockedCodes">
    /// Mã chunk của các dòng thuộc <paramref name="NewlyUnlockedKeys"/>, theo thứ tự trong corpus. Tầng dựng
    /// ngữ cảnh đưa thẳng những dòng này vào prompt: người chơi vừa nhắc A thì B phải lên ngay, không chờ B
    /// tình cờ gần câu hỏi về mặt vector.
    /// </param>
    /// <param name="NpcKeyCount">Số khóa mà NPC này có (0 khi không lọc, hoặc NPC không có khóa nào) — để truy vết "đã mở 1/2".</param>
    /// <param name="Failed">
    /// Bước chấm hỏng (LLM lỗi, hết hạn, JSON hỏng, không đọc được corpus). Khi đó mọi dòng gắn khóa bị giấu
    /// — sai theo chiều giữ kín.
    /// </param>
    public sealed record UnlockEvaluation(IReadOnlySet<string>? UnlockedKeys,
                                          IReadOnlyList<string> NewlyUnlockedKeys,
                                          IReadOnlyList<string> NewlyUnlockedCodes,
                                          bool Failed,
                                          int NpcKeyCount = 0)
    {
        private static readonly IReadOnlySet<string> NoKeys = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Không lọc theo khóa: tính năng tắt, hoặc corpus không có khóa nào.</summary>
        public static UnlockEvaluation NotGated { get; } =
            new(null, Array.Empty<string>(), Array.Empty<string>(), Failed: false);

        /// <summary>Có lọc, nhưng chưa khóa nào mở (vd. NPC này không có khóa nào để mở).</summary>
        public static UnlockEvaluation NoneUnlocked { get; } =
            new(NoKeys, Array.Empty<string>(), Array.Empty<string>(), Failed: false);

        /// <summary>Bước chấm hỏng: lọc với tập rỗng.</summary>
        public static UnlockEvaluation FailedClosed { get; } =
            new(NoKeys, Array.Empty<string>(), Array.Empty<string>(), Failed: true);
    }

    /// <summary>
    /// Chấm xem người chơi đã thỏa những điều kiện "nhắc A thì mới được nói B" nào của NPC đang được hỏi.
    /// <para>
    /// Server không lưu phiên, nên mỗi lượt chấm lại từ lịch sử client gửi kèm. Kết quả chỉ là ĐẦU VÀO của
    /// bộ lọc: chính bộ lọc (code) quyết định dòng nào vào prompt, không phải mô hình.
    /// </para>
    /// <para>
    /// KHÔNG ném, trừ khi token của caller bị hủy. Sự cố trả <see cref="UnlockEvaluation.FailedClosed"/>.
    /// </para>
    /// </summary>
    public interface IUnlockEvaluator
    {
        /// <param name="question">Câu hiện tại của người chơi, đã chuẩn hóa.</param>
        /// <param name="history">Lịch sử client gửi kèm; chỉ các lượt của NGƯỜI CHƠI được tính.</param>
        Task<UnlockEvaluation> EvaluateAsync(string npcName,
                                             string question,
                                             ConversationHistory history,
                                             CancellationToken cancellationToken = default);
    }
}
