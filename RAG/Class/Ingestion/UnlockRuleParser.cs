using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Ingestion
{
    /// <summary>
    /// Đọc các khóa mở khai trong front matter của MỘT tài liệu:
    /// <code>
    /// mo_khoa.jack-anh: "Người chơi nhắc tới tấm ảnh chụp chiếc xe..."
    /// mo_khoa.jack-gio: "Người chơi hỏi về giờ giấc..."
    /// mo_khoa_can.jack-gio: [jack-anh]
    /// </code>
    /// <para>
    /// Không kiểm gì ở đây — kiểm là việc của <see cref="UnlockRuleValidator"/>, nơi nhìn được cả corpus cùng
    /// lúc (khóa trùng giữa hai tài liệu chỉ thấy được ở tầm đó).
    /// </para>
    /// </summary>
    public static class UnlockRuleParser
    {
        /// <returns>Các khóa, sắp theo tên khóa để prompt của bộ chấm giống hệt nhau giữa các lần đọc.</returns>
        public static IReadOnlyList<UnlockRule> Parse(string docId, IReadOnlyDictionary<string, string> metadata)
        {
            var requires = ReadRequirements(metadata);

            return metadata
                .Where(entry => entry.Key.StartsWith(FrontMatterFields.UnlockConditionPrefix, StringComparison.Ordinal))
                .Select(entry => (Key: KeyOf(entry.Key, FrontMatterFields.UnlockConditionPrefix), Condition: entry.Value.Trim()))
                .Where(entry => entry.Key.Length > 0)
                .OrderBy(entry => entry.Key, StringComparer.Ordinal)
                .Select(entry => new UnlockRule(entry.Key,
                                                docId,
                                                entry.Condition,
                                                requires.GetValueOrDefault(entry.Key) ?? Array.Empty<string>()))
                .ToList();
        }

        /// <summary>
        /// Khóa phụ thuộc theo tên khóa, kể cả khi khóa đó KHÔNG có dòng điều kiện — bộ kiểm cần thấy cả
        /// trường hợp ấy (khai phụ thuộc cho một khóa gõ sai tên).
        /// </summary>
        public static IReadOnlyDictionary<string, IReadOnlyList<string>> ReadRequirements(IReadOnlyDictionary<string, string> metadata) =>
            metadata
                .Where(entry => entry.Key.StartsWith(FrontMatterFields.UnlockRequiresPrefix, StringComparison.Ordinal))
                .Select(entry => (Key: KeyOf(entry.Key, FrontMatterFields.UnlockRequiresPrefix), entry.Value))
                .Where(entry => entry.Key.Length > 0)
                .ToDictionary(entry => entry.Key,
                              entry => (IReadOnlyList<string>)entry.Value
                                  .Split(FrontMatterFields.ListItemSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                  .ToList(),
                              StringComparer.Ordinal);

        private static string KeyOf(string metadataKey, string prefix) => metadataKey[prefix.Length..].Trim();
    }
}
