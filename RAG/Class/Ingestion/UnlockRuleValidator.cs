using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Ingestion
{
    /// <summary>
    /// Kiểm luật khóa mở trên TOÀN corpus.
    /// <para>
    /// Mọi lỗi ở đây đều hỏng theo một kiểu: không gì ném, chỉ có một dòng tri thức bị khóa VĨNH VIỄN (khóa
    /// không ai mở được) hoặc một điều kiện không bao giờ có tác dụng. Người chơi kẹt giữa vụ án mà log sạch
    /// trơn — vì vậy đường nạp Qdrant, đường nạp đồ thị và công cụ kiểm offline đều chạy bộ kiểm này.
    /// </para>
    /// <para>
    /// Báo TOÀN BỘ vi phạm một lần, cùng lý do với bộ kiểm dữ liệu đồ thị.
    /// </para>
    /// </summary>
    public static class UnlockRuleValidator
    {
        public static IReadOnlyList<string> Validate(IReadOnlyList<CorpusDocumentPreview> documents)
        {
            var violations = new List<string>();
            var ownerByKey = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var document in documents)
            {
                var declared = document.UnlockRules.ToDictionary(rule => rule.Key, StringComparer.Ordinal);

                // 1. Tên khóa duy nhất trong toàn corpus: khóa là tên chung giữa thẻ dòng, front matter và đầu ra
                // của bộ chấm, và hai tài liệu cùng một tên thì không biết mở cái nào.
                foreach (var rule in document.UnlockRules)
                {
                    if (!ownerByKey.TryAdd(rule.Key, document.DocId))
                        violations.Add($"Khóa mở '{rule.Key}' khai ở cả '{ownerByKey[rule.Key]}' và '{document.DocId}'.");

                    // 2. Điều kiện rỗng thì bộ chấm không có gì để chấm: khóa không bao giờ mở.
                    if (string.IsNullOrWhiteSpace(rule.Condition))
                        violations.Add($"{document.DocId}: khóa mở '{rule.Key}' có điều kiện rỗng.");

                    // 3. Khóa phụ thuộc phải khai trong CÙNG tài liệu: NPC đọc tài liệu này chưa chắc đọc tài liệu kia.
                    foreach (var required in rule.Requires.Where(required => !declared.ContainsKey(required)))
                        violations.Add($"{document.DocId}: khóa mở '{rule.Key}' cần '{required}' nhưng tài liệu này không khai khóa đó.");

                    if (rule.Requires.Contains(rule.Key, StringComparer.Ordinal))
                        violations.Add($"{document.DocId}: khóa mở '{rule.Key}' phụ thuộc vào chính nó.");
                }

                // 4. Khai phụ thuộc cho một khóa không có dòng điều kiện — gần như chắc chắn là gõ sai tên.
                foreach (var key in UnlockRuleParser.ReadRequirements(document.Metadata).Keys.Where(key => !declared.ContainsKey(key)))
                    violations.Add($"{document.DocId}: có khai phụ thuộc cho '{key}' nhưng không khai điều kiện của khóa đó.");

                // 5. Dòng gắn khóa mà tài liệu không khai: dòng đó bị khóa vĩnh viễn.
                foreach (var chunk in document.Chunks.Where(chunk => chunk.UnlockKey is not null && !declared.ContainsKey(chunk.UnlockKey)))
                    violations.Add($"{chunk.ChunkCode}: dòng gắn khóa mở '{chunk.UnlockKey}' nhưng front matter của '{document.DocId}' không khai khóa đó.");

                // 6. Khóa khai mà không dòng nào dùng: điều kiện không có tác dụng gì.
                var used = document.Chunks.Select(chunk => chunk.UnlockKey).OfType<string>().ToHashSet(StringComparer.Ordinal);

                foreach (var rule in document.UnlockRules.Where(rule => !used.Contains(rule.Key)))
                    violations.Add($"{document.DocId}: khai khóa mở '{rule.Key}' nhưng không dòng nào gắn khóa đó.");

                // 7. Phụ thuộc vòng: không khóa nào trong vòng mở được.
                violations.AddRange(FindCycles(document.DocId, declared));

                // 8. Thẻ khóa còn sót trong NỘI DUNG: bộ đọc thẻ chỉ bóc thẻ đứng liền nhau ở ĐẦU dòng, với giá trị
                // chỉ gồm chữ không dấu, số, "-" và "_". Viết lệch (sau gạch đầu dòng, trong in đậm, sau một thẻ lạ,
                // tên khóa có dấu) thì thẻ nằm lại trong văn bản và dòng đó KHÔNG bị khóa — sai theo chiều mở, và
                // không phép kiểm nào khác thấy được nếu khóa vẫn còn dòng khác dùng đúng cú pháp.
                foreach (var chunk in document.Chunks.Where(chunk => chunk.Text.Contains(LeftoverUnlockTag, StringComparison.Ordinal)))
                    violations.Add($"{chunk.ChunkCode}: thẻ khóa mở không được bóc (sai vị trí hoặc sai cú pháp), nên dòng này đang KHÔNG bị khóa: {chunk.Text}");
            }

            return violations;
        }

        private static readonly string LeftoverUnlockTag = "[" + LineTags.Unlock + ":";

        private static IEnumerable<string> FindCycles(string docId, IReadOnlyDictionary<string, UnlockRule> rules)
        {
            // Mở dần như bộ chấm: một khóa "mở được" khi mọi khóa phụ thuộc đã mở được. Khóa nào còn lại sau
            // khi hết đường mở là nằm trong (hoặc treo sau) một vòng.
            var reachable = new HashSet<string>(StringComparer.Ordinal);
            bool progressed;

            do
            {
                progressed = false;

                foreach (var rule in rules.Values.Where(rule => !reachable.Contains(rule.Key)))
                {
                    if (rule.Requires.All(required => reachable.Contains(required) || !rules.ContainsKey(required)))
                        progressed |= reachable.Add(rule.Key);
                }
            }
            while (progressed);

            return rules.Keys
                .Where(key => !reachable.Contains(key))
                .Order(StringComparer.Ordinal)
                .Select(key => $"{docId}: khóa mở '{key}' nằm trong một vòng phụ thuộc nên không bao giờ mở được.");
        }
    }
}
