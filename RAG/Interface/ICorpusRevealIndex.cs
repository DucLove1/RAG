namespace RAG.Interface
{
    /// <summary>
    /// Ảnh chụp những gì corpus khai về việc HÉ LỘ: dòng nào gắn stage, dòng nào gắn khóa mở, và khóa nào
    /// thuộc NPC nào.
    /// <para>
    /// Dựng từ <see cref="ICorpusIngestionService.PreviewAsync"/> — ĐÚNG đường cắt dòng mà Qdrant được nạp
    /// theo — nên mã chunk ở đây và mã chunk trong kho vector, trong đồ thị không thể là ba ý kiến khác nhau.
    /// Bất biến sau khi dựng; thay nguyên khối khi đọc lại.
    /// </para>
    /// </summary>
    public sealed class CorpusRevealSnapshot
    {
        private readonly IReadOnlyDictionary<string, IReadOnlyList<UnlockRule>> _rulesByNpc;
        private readonly IReadOnlyDictionary<string, IReadOnlyList<string>> _codesByKey;

        public CorpusRevealSnapshot(IReadOnlyList<CorpusDocumentPreview> documents)
        {
            var chunks = documents.SelectMany(document => document.Chunks)
                                  .Where(chunk => chunk.ChunkCode.Length > 0)
                                  .ToList();

            StageByCode = chunks.Where(chunk => chunk.Stage is not null)
                                .ToDictionary(chunk => chunk.ChunkCode, chunk => chunk.Stage!, StringComparer.Ordinal);

            UnlockKeyByCode = chunks.Where(chunk => chunk.UnlockKey is not null)
                                    .ToDictionary(chunk => chunk.ChunkCode, chunk => chunk.UnlockKey!, StringComparer.Ordinal);

            Rules = documents.SelectMany(document => document.UnlockRules).ToList();

            // Không phân biệt hoa thường: bộ lọc NPC của Qdrant khớp tên đã hạ chữ thường, nên "jack" vẫn ra
            // tri thức của Jack. Tra khóa mở mà phân biệt hoa thường thì đúng request đó thoát khỏi bộ lọc khóa.
            var rulesByNpc = new Dictionary<string, List<UnlockRule>>(StringComparer.OrdinalIgnoreCase);

            foreach (var document in documents)
            {
                // Distinct: hai cách gọi trong "nguon" có thể giải về cùng một NPC, và cộng luật hai lần là đẻ
                // khóa trùng ở phía bộ chấm.
                foreach (var npc in document.NpcNames.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (!rulesByNpc.TryGetValue(npc, out var rules))
                        rulesByNpc[npc] = rules = new List<UnlockRule>();

                    rules.AddRange(document.UnlockRules);
                }
            }

            // Mỗi khóa MỘT luật cho mỗi NPC. Corpus có khóa trùng giữa hai tài liệu là vi phạm (đường nạp đã chặn),
            // nhưng corpus trên đĩa vẫn có thể hỏng trong lúc app chạy; giữ luật đầu tiên thay vì để bộ chấm ném
            // và làm hỏng mọi câu hỏi tới NPC đó.
            _rulesByNpc = rulesByNpc.ToDictionary(entry => entry.Key,
                                                  entry => (IReadOnlyList<UnlockRule>)entry.Value
                                                      .DistinctBy(rule => rule.Key, StringComparer.Ordinal)
                                                      .ToList(),
                                                  StringComparer.OrdinalIgnoreCase);

            _codesByKey = chunks.Where(chunk => chunk.UnlockKey is not null)
                                .GroupBy(chunk => chunk.UnlockKey!, StringComparer.Ordinal)
                                .ToDictionary(group => group.Key,
                                              group => (IReadOnlyList<string>)group.Select(chunk => chunk.ChunkCode).ToList(),
                                              StringComparer.Ordinal);
        }

        /// <summary>Mã chunk → tên stage, chỉ gồm những dòng CÓ gắn stage.</summary>
        public IReadOnlyDictionary<string, string> StageByCode { get; }

        /// <summary>Mã chunk → khóa mở, chỉ gồm những dòng CÓ gắn khóa.</summary>
        public IReadOnlyDictionary<string, string> UnlockKeyByCode { get; }

        /// <summary>Mọi khóa khai trong corpus.</summary>
        public IReadOnlyList<UnlockRule> Rules { get; }

        /// <summary>Corpus có khai khóa mở nào không. Không có thì không có gì để lọc theo khóa.</summary>
        public bool HasUnlockRules => Rules.Count > 0;

        /// <summary>Các khóa thuộc những tài liệu mà NPC này đọc được.</summary>
        public IReadOnlyList<UnlockRule> RulesFor(string npcName) =>
            _rulesByNpc.TryGetValue(npcName, out var rules) ? rules : Array.Empty<UnlockRule>();

        /// <summary>Mã chunk của các dòng gắn một trong <paramref name="keys"/>, theo thứ tự khóa rồi thứ tự corpus.</summary>
        public IReadOnlyList<string> CodesFor(IEnumerable<string> keys) =>
            keys.SelectMany(key => _codesByKey.TryGetValue(key, out var codes) ? codes : Array.Empty<string>())
                .Distinct(StringComparer.Ordinal)
                .ToList();

        /// <summary>Mã của mọi dòng CHƯA được hé lộ ở <paramref name="reveal"/>.</summary>
        public IReadOnlySet<string> HiddenCodes(RevealState reveal) =>
            StageByCode.Keys
                .Concat(UnlockKeyByCode.Keys)
                .Distinct(StringComparer.Ordinal)
                .Where(code => !reveal.IsRevealed(StageByCode.GetValueOrDefault(code), UnlockKeyByCode.GetValueOrDefault(code)))
                .ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Nguồn <see cref="CorpusRevealSnapshot"/>, có cache.
    /// <para>
    /// KHÔNG ném, trừ khi token của caller bị hủy. Trả <c>null</c> khi không đọc được corpus và cũng không có
    /// bản cũ nào để dùng tạm; caller phải coi đó là suy biến theo chiều GIỮ KÍN.
    /// </para>
    /// </summary>
    public interface ICorpusRevealIndex
    {
        Task<CorpusRevealSnapshot?> GetAsync(CancellationToken cancellationToken = default);
    }
}
