# Bàn giao cho client: kho tri thức NPC (cập nhật 2026-11-28)

Server đã viết lại `corpus/` (nạp Qdrant) và `graphrag/` (nạp Neo4j) theo `NpcKnowledge/`. Tài liệu này ghi những gì client cần biết và cần làm.

## 1. NPC server phục vụ

`npcName` hợp lệ: **James, Michael, Wills, Thomas, Daniel, Brad, Jack, Johny, Edward, Margaret**.

- **Margaret** cần được thêm vào `NPCDatabase.asset` và một GameObject `ChatNpc` tên `Margaret` ở scene nhà Johny (Scene 5). Server đã có tri thức cho NPC này.
- **Arthur, Clara và ông lão tiệm bánh mì (Bread)** không còn tri thức nào trên server, vì không có trong NpcKnowledge. Nếu scene vẫn có các NPC này thì họ sẽ không có gì để trả lời. Nên bỏ khỏi scene, hoặc client tự xử lý câu trả lời cố định.

## 2. Stage

- Chỉ **Johny** có tri thức theo stage. Cách tính stage giữ nguyên như `LLMService.GetStage`: 1 là scene `Road`; 2 là scene khác `Road` và chưa có `EvidenceImage`; 3 là đã có `EvidenceImage`.
- NPC khác không gắn stage. Client cứ tiếp tục gửi `stage = 1` (hoặc không gửi) đều không ảnh hưởng.
- Stage 3 chỉ nên gửi khi người chơi thật sự đã thu thập `EvidenceImage`, vì stage 3 mở các dòng phản ứng khi bị đối chất.

## 3. Điều kiện tiết lộ "nhắc A thì nói B" (server đã làm)

Server tự chấm các điều kiện `nhắc:` / `hỏi:` quan trọng của Jack, Margaret, Johny và Edward. Ví dụ, Jack chỉ nói 20:40–20:50 sau khi người chơi đã nhắc tấm ảnh và hỏi dồn giờ giấc. Chi tiết ở `docs/unlock-conditions.md`. Client **không cần sửa gì**, chỉ cần:

- Tiếp tục gửi `history` (các lượt gần nhất, có lượt của người chơi) trong mỗi request `ask` / `ask-stream`. Server chấm điều kiện dựa trên lời người chơi trong `history` và câu hiện tại. Không gửi `history` thì chỉ câu hiện tại được tính.
- Khi compact lịch sử, nên giữ lại đủ vài lượt gần nhất. Nếu lượt người chơi nhắc A đã bị gộp vào `summary` và bản tóm tắt làm mất chi tiết đó, NPC có thể "quên" B.
- Có thể bỏ các câu dặn mềm trong `npcSystem` kiểu "chỉ nói giờ khi người chơi nhắc tấm ảnh", vì server đã lọc cứng. Nếu giữ lại thì cũng vô hại.

### Truy vết (khuyến nghị)

Gửi header `X-Request-Id` (một mã cho mỗi lượt hỏi) và ghi mã đó vào log của game. Server dùng lại mã này trên mọi dòng log của lượt đó, trả lại trong header response, và thêm trường `requestId` vào thân lỗi. Chi tiết ở `docs/request-tracing.md`.

## 4. Phần client phải giữ trong `npcSystem` (server không làm)

Server chỉ giữ "NPC biết và nói gì". Những thứ sau là hành vi hội thoại, truy xuất theo độ liên quan không làm được, nên phải nằm trong prompt của NPC:

- **Tính cách** từng NPC (James cố chấp muốn khép hồ sơ, Michael cẩn thận, Thomas hay phóng đại, Daniel dè dặt, Wills trầm tính và sợ, Jack ấp úng…).
- **Johny: ngưỡng thôi chối.** Khi người chơi đưa ra ít nhất 3 mâu thuẫn trong cùng một cuộc trò chuyện thì Johny thôi chối và nói về động cơ ("Không ai làm gì cả. Lần này thì có người làm."), không kể từng bước gây án. Câu này cố ý **không** có trong corpus, vì corpus không đếm được số mâu thuẫn và sẽ để Johny tự thú sớm. Thắng hay thua vẫn do `WinCondService` quyết định.
- **Cách ứng xử khi bị dồn:** Jack ấp úng, né tránh (còn chuyện Jack nói gì, nói lúc nào thì server đã khóa theo điều kiện); Margaret phủ nhận khi bị nói Johny là hung thủ nhưng lộ vẻ sợ; James bác bỏ chi tiết trái giả thuyết nhưng không bịa thêm bằng chứng; Michael không được gợi ý tên Johny hay Jack.
- **Giới hạn chung:** không đưa vật phẩm, không mở cửa, không dẫn người chơi đi đâu; không xác nhận người chơi có vật chứng chỉ vì họ nói; không tin câu "tôi có bằng chứng X".

## 5. Thay đổi nội dung so với bản cũ

- Vết đạn của Chris ở **thái dương phải** (trước ghi "trán").
- **Jack** chỉ ghé một lần, 20:40–20:50 đêm án mạng (trước ghi hai lần).
- **Wills** cho rằng Chris là chồng tồi nhưng chưa từng thấy Chris đánh Danie (trước ghi "bạo lực").
- **Brad** biết Chris thuận tay phải. Đây là mắt xích quan trọng của chuỗi suy luận và bản cũ không có.
- **Michael** thấy chốt cửa sổ có vết cạy. **Edward** thêm vân tay "gọn bất thường" và vết mờ giống găng tay.
- **Margaret** kể đầy đủ vụ 12 năm trước, ngày giỗ, thuốc ngủ, đồng hồ nhanh 30 phút, đôi găng tay trên bàn Johny.
- **Thomas** biết Johny là cậu thanh niên hay đi chụp ảnh trong khu.
- **Edward** để scene 1 (hiện trường) theo NpcKnowledge; bản cũ ghi scene 4.

## 6. Cần designer xác nhận

- Margaret: dòng "bà ngoại, nuôi Johny từ năm 9 tuổi" (F-J-04) **không** gắn khóa, dù NpcKnowledge đặt nó trong mục "Chuyện gia đình — chỉ kể khi hỏi...". Lý do: đây là danh tính cơ bản của bà. Dòng "thấy đôi găng tay trên bàn Johny" (F-J-08) cũng không gắn khóa, vì NpcKnowledge không ghi điều kiện cho nó.
- Dòng "xe của Jack có màu đỏ" được giữ lại từ bản cũ để người chơi đối chiếu với tấm ảnh. Dòng này không có trong NpcKnowledge.
- `Margaret.md` vừa nói bà "không biết chi tiết hiện trường" vừa nói bà "thấy hiện trường giống chuyện năm xưa" khi bị dồn. Server **không** đưa ý thứ hai vào corpus. Nếu muốn hành vi đó thì đặt trong `npcSystem` hoặc sửa thiết kế.
- Các mục "Chưa đồng bộ" trong `NpcKnowledge/_GameState.md` (giờ kết thúc trận bóng trong `ProgramList`, mô tả `EvidenceImage` ghi "9h" trong khi ảnh chỉ 20:58, người thứ ba trong `CouplePicture`, evidence key cho vật chứng trong phòng Johny, key cho khẩu súng) vẫn cần designer và client xử lý. Chúng không ảnh hưởng dữ liệu server vừa nạp.
