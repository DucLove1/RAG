using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Interface;

namespace RAG.Class.Graph
{
    /// <summary>
    /// Danh mục thực thể theo NPC, đọc từ Neo4j và giữ trong RAM.
    /// <para>
    /// Lấy từ Neo4j chứ không đọc <c>entities.json</c>: <c>duoc_biet</c> chỉ sống trong đồ thị, và file
    /// dữ liệu chỉ được nạp ở nhánh quản trị. Danh mục chỉ đổi khi nạp lại đồ thị, nhưng được đọc ở
    /// mọi câu hỏi trượt cache câu trả lời — không cache là thêm một round-trip Neo4j cho mỗi câu.
    /// </para>
    /// <para>
    /// Cache là một từ điển nhỏ chứ không phải <c>MemoryCache</c>: chỉ có cỡ chục khóa. Ba luật:
    /// </para>
    /// <para>
    /// 1. KHÓA PHÂN BIỆT HOA THƯỜNG. Cypher so <c>npc.ten = $npc</c> có phân biệt, nên "edward" ra
    /// danh mục rỗng còn "Edward" ra đủ; gộp hai khóa là để một request gõ sai làm hỏng request đúng.
    /// </para>
    /// <para>
    /// 2. KHÔNG CACHE LỖI. Neo4j chập chờn một lần mà bị đóng băng lại thì hết thời hạn cache vẫn trả
    /// lỗi dù Neo4j đã sống lại.
    /// </para>
    /// <para>
    /// 3. KHÔNG CACHE DANH MỤC RỖNG. Tên NPC do client gửi lên; cache cả tên lạ thì từ điển phình không
    /// giới hạn. Chỉ cache danh mục có nội dung thì số khóa bị chặn bởi số NPC thật và bí danh của họ.
    /// </para>
    /// <para>
    /// 4. KHÓA GỒM CẢ CỔNG HÉ LỘ (stage + khóa mở đã thỏa). Cùng một NPC ở hai stage, hay trước và sau khi
    /// người chơi nhắc tới tấm ảnh, là hai danh mục khác nhau; khóa chỉ theo tên thì danh mục dựng ở stage 3
    /// sẽ được phục vụ cho stage 1. Stage lấy từ bảng cố định của API, khóa mở chỉ gồm khóa có thật trong
    /// corpus, nên số khóa cache vẫn bị chặn.
    /// </para>
    /// </summary>
    public sealed class CachedGraphEntityCatalog : IGraphEntityCatalog
    {
        private readonly IGraphStore _store;
        private readonly ILogger<CachedGraphEntityCatalog> _logger;
        private readonly long _ttlMilliseconds;

        /// <summary>Record so chuỗi bằng <c>EqualityComparer&lt;string&gt;.Default</c>, tức là phân biệt hoa thường.</summary>
        private readonly ConcurrentDictionary<CacheKey, CacheEntry> _entries = new();

        public CachedGraphEntityCatalog(IGraphStore store,
                                        IOptions<GraphExtractionConfig> options,
                                        ILogger<CachedGraphEntityCatalog> logger)
        {
            _store = store;
            _logger = logger;
            _ttlMilliseconds = (long)TimeSpan.FromMinutes(options.Value.CatalogCacheMinutes).TotalMilliseconds;
        }

        public async Task<NpcEntityCatalog> GetAsync(GraphScope scope, CancellationToken cancellationToken = default)
        {
            var npcName = scope.NpcName;

            if (string.IsNullOrWhiteSpace(npcName))
                return NpcEntityCatalog.Empty;

            // TickCount64 chứ không phải giờ hệ thống: đơn điệu, nên chỉnh đồng hồ máy không làm cả
            // loạt entry hết hạn cùng lúc hay sống mãi.
            var now = Environment.TickCount64;
            var key = new CacheKey(npcName, scope.Reveal.CacheKey);

            if (_entries.TryGetValue(key, out var cached) && cached.ExpiresAt > now)
                return cached.Catalog;

            var result = await _store.ListKnownEntitiesAsync(scope, cancellationToken);

            if (result.Failed)
                return NpcEntityCatalog.Unavailable;

            var catalog = NpcEntityCatalog.From(result.Items);

            if (catalog.IsEmpty)
            {
                _logger.LogDebug("Không có danh mục thực thể nào cho NPC {Npc}: tên không khớp node NPC nào.", npcName);
                return catalog;
            }

            if (catalog.AmbiguousKeys.Count > 0)
            {
                _logger.LogWarning(
                    "Danh mục của {Npc} có {Count} cách gọi trỏ tới hơn một thực thể nên đã bị bỏ: {Keys}.",
                    npcName, catalog.AmbiguousKeys.Count, string.Join(", ", catalog.AmbiguousKeys));
            }

            _entries[key] = new CacheEntry(catalog, now + _ttlMilliseconds);

            return catalog;
        }

        private readonly record struct CacheKey(string NpcName, string Reveal);

        private sealed record CacheEntry(NpcEntityCatalog Catalog, long ExpiresAt);
    }
}
