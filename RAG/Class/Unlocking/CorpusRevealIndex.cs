using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Ingestion;
using RAG.Interface;

namespace RAG.Class.Unlocking
{
    /// <summary>
    /// Giữ <see cref="CorpusRevealSnapshot"/> trong RAM và đọc lại corpus theo chu kỳ.
    /// <para>
    /// MỘT bảng cho cả ba người đọc — bộ chấm khóa (khóa nào thuộc NPC nào), bộ lọc vector (có lọc theo khóa
    /// hay không) và phạm vi đồ thị (mã nào bị giấu) — nên ba chỗ không thể thấy hai phiên bản corpus khác nhau.
    /// </para>
    /// <para>
    /// Không cache lần đọc hỏng: corpus vắng một lần mà bị đóng băng thì hết thời hạn cache vẫn suy biến dù file
    /// đã trở lại. Đọc hỏng mà còn bảng cũ thì dùng tạm bảng cũ — nó đúng tới lần sửa corpus gần nhất.
    /// </para>
    /// </summary>
    public sealed class CorpusRevealIndex : ICorpusRevealIndex
    {
        private readonly ICorpusIngestionService _corpus;
        private readonly ILogger<CorpusRevealIndex> _logger;
        private readonly long _ttlMilliseconds;

        /// <summary>Thay nguyên khối, không sửa tại chỗ: request đang đọc bảng cũ không bao giờ thấy bảng dở dang.</summary>
        private volatile Entry? _entry;

        public CorpusRevealIndex(ICorpusIngestionService corpus,
                                 IOptions<UnlockConfig> options,
                                 ILogger<CorpusRevealIndex> logger)
        {
            _corpus = corpus;
            _logger = logger;
            _ttlMilliseconds = (long)TimeSpan.FromMinutes(options.Value.CorpusIndexCacheMinutes).TotalMilliseconds;
        }

        public async Task<CorpusRevealSnapshot?> GetAsync(CancellationToken cancellationToken = default)
        {
            // TickCount64: đơn điệu, chỉnh đồng hồ máy không làm bảng hết hạn sớm hay sống mãi.
            var now = Environment.TickCount64;
            var current = _entry;

            if (current is not null && current.ExpiresAt > now)
                return current.Snapshot;

            try
            {
                var preview = await _corpus.PreviewAsync(cancellationToken: cancellationToken);

                // Luật khóa hỏng không chặn ở đây (đường nạp đã chặn rồi), nhưng phải hiện ra trong log: một dòng
                // gắn khóa không ai khai sẽ bị giấu vĩnh viễn — đúng chiều an toàn, nhưng người chơi sẽ kẹt.
                foreach (var violation in UnlockRuleValidator.Validate(preview))
                    _logger.LogWarning("Luật khóa mở trong corpus không hợp lệ: {Violation}", violation);

                var fresh = new Entry(new CorpusRevealSnapshot(preview), now + _ttlMilliseconds);
                _entry = fresh;

                return fresh.Snapshot;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                if (current is not null)
                {
                    _logger.LogWarning(exception, "Đọc lại corpus cho bộ lọc hé lộ thất bại; dùng tạm bảng cũ.");
                    return current.Snapshot;
                }

                _logger.LogWarning(exception,
                    "Không đọc được corpus cho bộ lọc hé lộ; mọi dòng gắn khóa bị giấu và nhánh đồ thị suy biến cho request có cổng hé lộ.");
                return null;
            }
        }

        private sealed record Entry(CorpusRevealSnapshot Snapshot, long ExpiresAt);
    }
}
