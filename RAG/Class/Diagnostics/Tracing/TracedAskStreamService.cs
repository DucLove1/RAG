using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Bản streaming của <see cref="TracedAskService"/>: gom các mảnh để ghi MỘT dòng câu trả lời khi luồng kết thúc,
    /// kể cả khi luồng dừng giữa chừng.
    /// <para>
    /// PHẢI là iterator, cùng lý do với <c>TimedAskStreamService</c>: method thường sẽ trả về trước khi có mảnh nào
    /// và dòng log chốt ngay lúc chưa có gì xảy ra. Scope <c>Npc</c> phủ lần <c>MoveNextAsync</c> đầu — chính là lúc
    /// cả pipeline (chuẩn hóa, chấm khóa, truy hồi) chạy; scope <c>RequestId</c> của middleware thì phủ cả luồng.
    /// </para>
    /// </summary>
    public sealed class TracedAskStreamService : IAskStreamService
    {
        private readonly IAskStreamService _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedAskStreamService> _logger;

        public TracedAskStreamService(IAskStreamService inner,
                                      IOptions<RequestTraceConfig> options,
                                      ILogger<TracedAskStreamService> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async IAsyncEnumerable<AskStreamEvent> AskStreamAsync(
            string npcName,
            string npcSystem,
            string question,
            ConversationHistory history,
            int topK,
            string? stage = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            using var scope = _logger.BeginScope(RequestTraceKeys.NpcScope, npcName);

            AskTraceLog.LogQuestion(_logger, _config, npcName, question, history, topK, stage);

            var startedAt = Stopwatch.GetTimestamp();
            var answer = new StringBuilder();
            var tokens = 0;
            var completed = false;

            try
            {
                await foreach (var streamEvent in _inner
                    .AskStreamAsync(npcName, npcSystem, question, history, topK, stage, cancellationToken)
                    .WithCancellation(cancellationToken))
                {
                    if (streamEvent is AskStreamTokenEvent token)
                    {
                        tokens++;
                        answer.Append(token.Text);
                    }

                    yield return streamEvent;
                }

                completed = true;
            }
            finally
            {
                var text = answer.ToString();

                // C# cấm yield trong try có catch, nên không bắt được exception ở đây; cờ completed phân biệt "xong"
                // với "dừng giữa chừng" (lỗi, hoặc người chơi ngắt). Lỗi thì exception handler / tầng SSE ghi chi tiết.
                if (completed)
                {
                    _logger.LogInformation("Trả lời {Npc} (stream) sau {ElapsedMs}ms ({Tokens} mảnh, {AnswerChars} ký tự): {Answer}",
                        npcName, AskTraceLog.ElapsedMs(startedAt), tokens, text.Length, _config.Describe(text));
                }
                else
                {
                    _logger.LogWarning("Luồng trả lời {Npc} dừng giữa chừng sau {ElapsedMs}ms ({Tokens} mảnh, {AnswerChars} ký tự đã phát): {Answer}",
                        npcName, AskTraceLog.ElapsedMs(startedAt), tokens, text.Length, _config.Describe(text));
                }
            }
        }
    }
}
