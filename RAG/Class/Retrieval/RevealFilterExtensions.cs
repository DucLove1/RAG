using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Retrieval
{
    /// <summary>
    /// Dịch một <see cref="RevealState"/> sang điều kiện lọc payload — MỘT chỗ dùng chung cho truy hồi KNN và
    /// tra nguyên văn theo mã, để hai đường không thể lọc theo hai luật khác nhau.
    /// </summary>
    public static class RevealFilterExtensions
    {
        /// <summary>
        /// Thêm cổng stage (tích lũy, xem <see cref="StageCatalog.RevealedAt"/>) và cổng khóa mở. Trục nào của
        /// <paramref name="reveal"/> là <c>null</c> thì không thêm điều kiện nào cho trục đó.
        /// </summary>
        public static VectorSearchFilter WithReveal(this VectorSearchFilter filter, RevealState? reveal)
        {
            if (reveal is null)
                return filter;

            if (!string.IsNullOrWhiteSpace(reveal.Stage))
                filter = filter.WithEmptyOrAny(PayloadFields.Stage, StageCatalog.RevealedAt(reveal.Stage));

            // Sắp theo ordinal: bộ lọc giống hệt nhau cho cùng một tập khóa, nên số liệu và log so được.
            if (reveal.UnlockedKeys is not null)
                filter = filter.WithEmptyOrAny(PayloadFields.UnlockKey, reveal.UnlockedKeys.Order(StringComparer.Ordinal).ToList());

            return filter;
        }
    }
}
