using System.Diagnostics;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Class.Dto;
using RAG.Interface;

namespace RAG.Class.Diagnostics.Tracing
{
    /// <summary>
    /// Đầu và cuối của một lượt hỏi trên log truy vết: câu hỏi vào với ngữ cảnh gì, câu trả lời ra sau bao lâu.
    /// <para>
    /// Mở scope <c>Npc</c> quanh cả lượt, nên mọi dòng log bên trong — của bộ chuẩn hóa, bộ chấm khóa, bộ trích
    /// thực thể, kể cả cảnh báo — đều mang tên NPC cạnh <c>RequestId</c> mà middleware đã gắn.
    /// </para>
    /// </summary>
    public sealed class TracedAskService : IAskService
    {
        private readonly IAskService _inner;
        private readonly RequestTraceConfig _config;
        private readonly ILogger<TracedAskService> _logger;

        public TracedAskService(IAskService inner, IOptions<RequestTraceConfig> options, ILogger<TracedAskService> logger)
        {
            _inner = inner;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<AskResult> AskAsync(string npcName,
                                              string npcSystem,
                                              string question,
                                              ConversationHistory history,
                                              int topK,
                                              string? stage = null,
                                              CancellationToken cancellationToken = default)
        {
            using var scope = _logger.BeginScope(RequestTraceKeys.NpcScope, npcName);

            AskTraceLog.LogQuestion(_logger, _config, npcName, question, history, topK, stage);
            var startedAt = Stopwatch.GetTimestamp();

            try
            {
                var result = await _inner.AskAsync(npcName, npcSystem, question, history, topK, stage, cancellationToken);

                _logger.LogInformation("Trả lời {Npc} sau {ElapsedMs}ms ({AnswerChars} ký tự): {Answer}",
                    npcName, AskTraceLog.ElapsedMs(startedAt), result.Answer.Length, _config.Describe(result.Answer));

                return result;
            }
            catch (Exception exception)
            {
                // Chỉ tên lỗi: exception handler sẽ ghi đủ stack trace, trong cùng scope RequestId.
                _logger.LogWarning("Lượt hỏi {Npc} dừng sau {ElapsedMs}ms vì {Error}",
                    npcName, AskTraceLog.ElapsedMs(startedAt), exception.GetType().Name);
                throw;
            }
        }
    }

    /// <summary>Dòng "câu hỏi vào", dùng chung cho đường thường và đường streaming để hai bên ghi giống hệt nhau.</summary>
    internal static class AskTraceLog
    {
        public static void LogQuestion(ILogger logger,
                                       RequestTraceConfig config,
                                       string npcName,
                                       string question,
                                       ConversationHistory history,
                                       int topK,
                                       string? stage)
        {
            var playerTurns = history.Turns.Count(turn => turn.Role == ConversationRole.Player);

            logger.LogInformation(
                "Câu hỏi tới {Npc}: stage={Stage}, topK={TopK}, lịch sử={Turns} lượt ({PlayerTurns} của người chơi), có tóm tắt={HasSummary} | {Question}",
                npcName, config.OrNone(stage), topK, history.Turns.Count, playerTurns,
                !string.IsNullOrWhiteSpace(history.Summary), config.Describe(question));
        }

        public static long ElapsedMs(long startedAt) => (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
    }
}
