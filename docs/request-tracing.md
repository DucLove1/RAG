# Truy vết request

Mỗi request lên server có **một mã**. Mọi dòng log sinh ra trong request đó mang mã này, kể cả cảnh báo của các thành phần khác và dòng lỗi 500, cùng tên NPC trên đường trả lời.

## Mã request

- Client gửi header `X-Request-Id` thì server dùng lại đúng mã đó. Mã chỉ được chứa chữ, số và `- _ . :`, dài tối đa 64 ký tự. Không gửi, hoặc gửi mã không hợp lệ, thì server tự sinh.
- Response luôn trả lại header `X-Request-Id`. Mọi ProblemDetails, kể cả lỗi 400 validate, có thêm trường `"requestId"`.
- Trong log console, mã xuất hiện dưới dạng scope `Req:<mã>`. Tên NPC xuất hiện dưới dạng `Npc:<tên>`.

Gợi ý cho client (Unity): sinh một mã cho mỗi lượt hỏi, gửi qua `X-Request-Id` và ghi vào log của game. Khi người chơi báo lỗi, tìm `Req:<mã>` trong log server là thấy toàn bộ lượt đó.

## Một lượt hỏi để lại những dòng nào

| Dòng | Nội dung |
|---|---|
| `Bắt đầu POST /api/query/ask` / `Kết thúc ... -> 200 sau Nms` | Middleware, đầu và cuối request |
| `Câu hỏi tới <NPC>: stage, topK, lịch sử, có tóm tắt \| <câu hỏi>` | Câu hỏi vào |
| `Chuẩn hóa: <gốc> => <đã chuẩn hóa>` | Câu thật sự đi vào truy hồi |
| `Định tuyến: ...` | Khớp route nào, hay đi đường truy hồi |
| `Khóa mở: đã mở x/y [...], mở nhờ câu này [...], đưa thẳng n dòng [...]` | Kết quả chấm khóa. Đầu ra thô của LLM nằm ở dòng Debug của `LlmUnlockEvaluator` |
| `Đồ thị: hạt giống [...], quan hệ quan tâm [...], n cạnh` | Nhánh graph. Mức Debug liệt kê thêm từng cạnh |
| `Ngữ cảnh: vector n [mã chunk] \| mở khóa n [mã] \| đồ thị n dòng [mã] + n cạnh` | **Đúng những dòng corpus đã vào prompt.** Đối chiếu mã `<doc_id>#L<n>` với file trong `corpus/` |
| `Trả lời <NPC> sau Nms: <câu trả lời>` | Câu trả lời. Đường stream ghi khi luồng kết thúc, hoặc ghi cảnh báo nếu luồng dừng giữa chừng |
| `Độ trễ [ask] ...` | Dòng số liệu sẵn có của tầng đo độ trễ |

## Cấu hình (`RAG/Config/trace.json`)

- `Enabled`: tắt thì không gắn middleware và decorator nào.
- `LogContent`: `false` thì không ghi nguyên văn câu hỏi, câu đã chuẩn hóa và câu trả lời, chỉ ghi độ dài. Mã chunk, tên khóa và tên thực thể vẫn được ghi.
- `MaxTextLength`: độ dài tối đa của mỗi đoạn văn bản trong log.
- `LogPrompts`: `true` thì ghi nguyên system prompt và user prompt gửi cho LLM sinh câu trả lời, ở mức Debug. Dòng này dài (cả khối ngữ cảnh), nên chỉ bật khi cần xem mô hình đã nhận được gì.
- `ExcludedPaths`: đường dẫn không ghi dòng bắt đầu/kết thúc (mặc định là health check).

Các dòng Debug (cạnh graph, đầu ra thô của bộ chấm khóa, prompt) chỉ hiện khi mức log của `RAG` là `Debug`. `appsettings.Development.json` đang đặt sẵn như vậy.
