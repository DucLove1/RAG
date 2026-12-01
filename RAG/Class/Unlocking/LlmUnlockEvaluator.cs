using System.Text.Json;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Class.Constants;
using RAG.Class.Dto;
using RAG.Extension;
using RAG.Interface;

namespace RAG.Class.Unlocking
{
    /// <summary>
    /// Chấm khóa mở bằng LLM: đưa danh sách điều kiện của NPC và lời của người chơi, nhận lại tên các khóa đã
    /// thỏa.
    /// <para>
    /// KHÔNG TIN LLM. Mọi tên nó trả về đều phải là khóa có thật của ĐÚNG NPC này, và một khóa chỉ được nhận khi
    /// mọi khóa phụ thuộc của nó cũng đã được nhận. Mô hình chỉ đưa ý kiến; bộ lọc phía sau (code) mới quyết định
    /// dòng nào vào prompt — nếu để mô hình tự chọn thông tin được nói thì cổng lại mềm như không có.
    /// </para>
    /// <para>
    /// Mọi sự cố (LLM lỗi, hết hạn, JSON hỏng, không đọc được corpus) đều suy biến về <see cref="UnlockEvaluation.FailedClosed"/>:
    /// mọi dòng gắn khóa bị giấu ở lượt đó. Sai theo chiều đóng chỉ là NPC tạm chưa nói; sai theo chiều mở là lộ
    /// manh mối trước khi người chơi xứng đáng có nó.
    /// </para>
    /// </summary>
    public sealed class LlmUnlockEvaluator : IUnlockEvaluator
    {
        private readonly ILLMProvider _llmProvider;
        private readonly LlmRequestOptions _requestOptions;
        private readonly ICorpusRevealIndex _index;
        private readonly UnlockConfig _config;
        private readonly ILogger<LlmUnlockEvaluator> _logger;

        public LlmUnlockEvaluator(ILlmProviderResolver llmProviderResolver,
                                  ICorpusRevealIndex index,
                                  IOptions<UnlockConfig> options,
                                  ILogger<LlmUnlockEvaluator> logger)
        {
            _config = options.Value;
            _llmProvider = llmProviderResolver.Resolve(_config.Provider);
            _requestOptions = new LlmRequestOptions(_config.Model, _config.ThinkingLevel);
            _index = index;
            _logger = logger;
        }

        public async Task<UnlockEvaluation> EvaluateAsync(string npcName,
                                                          string question,
                                                          ConversationHistory history,
                                                          CancellationToken cancellationToken = default)
        {
            var snapshot = await _index.GetAsync(cancellationToken);

            if (snapshot is null)
                return UnlockEvaluation.FailedClosed;

            // Corpus không khai khóa nào: không có gì để lọc, và giữ nguyên bộ lọc cũ từng byte.
            if (!snapshot.HasUnlockRules)
                return UnlockEvaluation.NotGated;

            var rules = snapshot.RulesFor(npcName);

            // NPC này không có khóa nào: vẫn LỌC (với tập rỗng) chứ không bỏ lọc. Tên NPC do client gửi; một cách
            // viết mà bảng khóa không nhận ra nhưng bộ lọc NPC của Qdrant vẫn nhận ra thì bỏ lọc ở đây là để lọt
            // dòng gắn khóa. Không gọi LLM: không có điều kiện nào để chấm.
            if (rules.Count == 0)
                return UnlockEvaluation.NoneUnlocked;

            var output = await AskAsync(npcName, question, history, rules, cancellationToken);
            var failed = UnlockEvaluation.FailedClosed with { NpcKeyCount = rules.Count };

            if (output is null)
                return failed;

            // Hợp đồng "không ném": một lỗi ngoài dự kiến khi diễn giải không được biến thành 500 cho mọi câu
            // hỏi tới NPC này — giữ kín ở lượt đó và để log nói phần còn lại.
            try
            {
                return Interpret(npcName, output, rules, snapshot);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Diễn giải kết quả chấm khóa mở cho {Npc} thất bại; giấu mọi dòng gắn khóa ở lượt này.", npcName);
                return failed;
            }
        }

        private async Task<string?> AskAsync(string npcName,
                                             string question,
                                             ConversationHistory history,
                                             IReadOnlyList<UnlockRule> rules,
                                             CancellationToken cancellationToken)
        {
            var systemPrompt = _config.BuildSystemPrompt(
                npcName,
                string.Join(_config.LineSeparator, rules.Select(rule => _config.BuildRuleLine(rule.Key, rule.Condition, rule.Requires))));

            // Chỉ lượt của NGƯỜI CHƠI: "nhắc tới A" là việc người chơi làm. Đưa cả lời NPC vào thì một NPC tự lỡ
            // miệng nhắc A sẽ tự mở khóa cho chính nó.
            var playerTurns = history.Turns
                .Where(turn => turn.Role == ConversationRole.Player && !string.IsNullOrWhiteSpace(turn.Content))
                .TakeLast(_config.MaxPlayerTurns)
                .Select(turn => _config.BuildTurnLine(turn.Content.Trim()))
                .ToList();

            var userPrompt = _config.BuildUserPrompt(
                history.Summary,
                playerTurns.Count == 0 ? _config.NoPreviousTurnsText : string.Join(_config.LineSeparator, playerTurns),
                question);

            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(TimeSpan.FromMilliseconds(_config.TimeoutMs));

            try
            {
                return await _llmProvider.AskAsync(systemPrompt, userPrompt, _requestOptions, deadline.Token);
            }
            // Thứ tự hai filter là thứ tự ưu tiên: caller hủy thật thì ném tiếp để cả pipeline dừng; chỉ hạn chót
            // của RIÊNG bước này mới được biến thành suy biến.
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException) when (deadline.IsCancellationRequested)
            {
                _logger.LogWarning("Chấm khóa mở cho {Npc} quá {Timeout}ms; giấu mọi dòng gắn khóa ở lượt này.",
                    npcName, _config.TimeoutMs);
                return null;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Chấm khóa mở cho {Npc} thất bại; giấu mọi dòng gắn khóa ở lượt này.", npcName);
                return null;
            }
        }

        /// <summary>Đọc JSON rồi hậu kiểm: tên phải có thật, phụ thuộc phải đủ.</summary>
        private UnlockEvaluation Interpret(string npcName,
                                           string output,
                                           IReadOnlyList<UnlockRule> rules,
                                           CorpusRevealSnapshot snapshot)
        {
            var json = LlmOutputText.ExtractJsonObject(output);

            if (json is null)
            {
                _logger.LogWarning("Đầu ra chấm khóa mở cho {Npc} không chứa đối tượng JSON: \"{Output}\".", npcName, output);
                return UnlockEvaluation.FailedClosed with { NpcKeyCount = rules.Count };
            }

            List<string> previous;
            List<string> current;

            try
            {
                using var document = JsonDocument.Parse(json);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    _logger.LogWarning("Đầu ra chấm khóa mở cho {Npc} không phải đối tượng JSON: \"{Output}\".", npcName, output);
                    return UnlockEvaluation.FailedClosed with { NpcKeyCount = rules.Count };
                }

                previous = ReadStrings(document.RootElement, UnlockEvaluationFields.Previous);
                current = ReadStrings(document.RootElement, UnlockEvaluationFields.Current);
            }
            catch (JsonException exception)
            {
                _logger.LogWarning(exception, "Đầu ra chấm khóa mở cho {Npc} là JSON hỏng: \"{Output}\".", npcName, output);
                return UnlockEvaluation.FailedClosed with { NpcKeyCount = rules.Count };
            }

            var byKey = rules.DistinctBy(rule => rule.Key, StringComparer.Ordinal)
                             .ToDictionary(rule => rule.Key, StringComparer.Ordinal);

            // "Đã mở trước" tính riêng, để biết khóa nào mở NHỜ câu này — chỉ những dòng đó mới được đưa thẳng vào
            // prompt. Đưa lại mọi dòng đã mở ở MỌI lượt thì NPC cứ nhắc lại manh mối cũ dù câu hỏi chẳng liên quan.
            var unlockedBefore = Close(previous, byKey);
            var unlocked = Close(previous.Concat(current), byKey);

            var newlyUnlocked = unlocked
                .Where(key => !unlockedBefore.Contains(key))
                .Order(StringComparer.Ordinal)
                .ToList();

            _logger.LogDebug("Chấm khóa mở {Npc}: đã mở {Unlocked} | mới mở {Newly} (đầu ra thô: \"{Output}\").",
                npcName, string.Join(", ", unlocked.Order(StringComparer.Ordinal)), string.Join(", ", newlyUnlocked), output);

            return new UnlockEvaluation(unlocked, newlyUnlocked, snapshot.CodesFor(newlyUnlocked), Failed: false, rules.Count);
        }

        /// <summary>
        /// Nhận các khóa có thật của NPC, rồi chỉ giữ những khóa mà mọi khóa phụ thuộc cũng được nhận — lặp tới
        /// khi không đổi, vì một khóa có thể mở nhờ khóa khác vừa được nhận trong CÙNG lượt.
        /// </summary>
        private static IReadOnlySet<string> Close(IEnumerable<string> claimed, IReadOnlyDictionary<string, UnlockRule> rules)
        {
            var candidates = claimed
                .Select(key => key.Trim())
                .Where(rules.ContainsKey)
                .ToHashSet(StringComparer.Ordinal);

            var accepted = new HashSet<string>(StringComparer.Ordinal);
            bool progressed;

            do
            {
                progressed = false;

                foreach (var key in candidates.Where(key => !accepted.Contains(key)))
                {
                    if (rules[key].Requires.All(accepted.Contains))
                        progressed |= accepted.Add(key);
                }
            }
            while (progressed);

            return accepted;
        }

        /// <summary>Trường thiếu hoặc không phải mảng thì coi như rỗng; phần tử không phải chuỗi thì bỏ.</summary>
        private static List<string> ReadStrings(JsonElement root, string field)
        {
            if (!root.TryGetProperty(field, out var array) || array.ValueKind != JsonValueKind.Array)
                return new List<string>();

            return array.EnumerateArray()
                .Where(item => item.ValueKind == JsonValueKind.String)
                .Select(item => item.GetString())
                .OfType<string>()
                .ToList();
        }
    }
}
