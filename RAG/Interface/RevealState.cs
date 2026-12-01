using RAG.Class.Constants;

namespace RAG.Interface
{
    /// <summary>
    /// Những gì MỘT NPC được phép hé lộ ở MỘT lượt hỏi: stage hiện tại và tập khóa mở đã thỏa.
    /// <para>
    /// Hai trục lọc độc lập, cùng áp lên mỗi dòng corpus:
    /// stage là TIẾN ĐỘ GAME do client gửi (tích lũy: biết mọi dòng có stage ≤ hiện tại), còn khóa mở là
    /// ĐIỀU KIỆN HỘI THOẠI do server tự chấm ("người chơi đã nhắc tới A thì mới được nói B"). Một dòng được
    /// hé lộ khi qua CẢ HAI. Gói chung một kiểu để ba chỗ lọc (Qdrant KNN, đồ thị, tra nguyên văn) nhận
    /// đúng một giá trị — truyền rời từng phần thì chỉ cần một chỗ quên trục thứ hai là tri thức rò ra.
    /// </para>
    /// </summary>
    /// <param name="Stage">Tên stage (đã qua <see cref="StageCatalog.Resolve"/>); <c>null</c> thì không lọc theo stage.</param>
    /// <param name="UnlockedKeys">
    /// Các khóa mở đã thỏa. <c>null</c> nghĩa là KHÔNG lọc theo khóa (tính năng tắt, corpus không khai khóa
    /// nào, hoặc đường chẩn đoán muốn nhìn tất cả). Tập RỖNG thì khác hẳn: mọi dòng gắn khóa đều bị giấu.
    /// </param>
    public sealed record RevealState(string? Stage, IReadOnlySet<string>? UnlockedKeys)
    {
        /// <summary>Không lọc gì cả — hành vi y hệt trước khi có stage và khóa mở.</summary>
        public static RevealState None { get; } = new(null, null);

        /// <summary>Chỉ lọc theo stage, không lọc theo khóa. Stage trống thì như <see cref="None"/>.</summary>
        public static RevealState ForStage(string? stage) =>
            string.IsNullOrWhiteSpace(stage) ? None : new RevealState(stage, null);

        public bool IsUnrestricted => Stage is null && UnlockedKeys is null;

        /// <summary>
        /// Một dòng mang <paramref name="lineStage"/> và <paramref name="lineUnlockKey"/> đã được hé lộ chưa.
        /// Dòng không gắn gì luôn được hé lộ.
        /// </summary>
        public bool IsRevealed(string? lineStage, string? lineUnlockKey) =>
            (Stage is null || StageCatalog.IsRevealedAt(lineStage, Stage)) &&
            (UnlockedKeys is null || lineUnlockKey is null || UnlockedKeys.Contains(lineUnlockKey));

        /// <summary>
        /// Khóa ổn định cho cache theo phạm vi (vd. danh mục thực thể). Số giá trị bị chặn: stage lấy từ bảng
        /// cố định của API, còn khóa mở chỉ gồm những khóa có thật trong corpus (bộ chấm đã lọc tên lạ).
        /// </summary>
        public string CacheKey =>
            string.Join(RevealCacheKey.PartSeparator,
                        Stage ?? string.Empty,
                        UnlockedKeys is null
                            ? RevealCacheKey.NoUnlockGate
                            : string.Join(RevealCacheKey.KeySeparator, UnlockedKeys.Order(StringComparer.Ordinal)));
    }
}
