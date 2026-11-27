# Asset plan – Thải Ghép / REJECTION

Trạng thái: **bản đề xuất, chờ bạn duyệt**. Chương 1 ghi chi tiết đến từng file. Chương 2–5 mới ở mức khung, vì GDD chưa viết cốt truyện các chương này.
Phong cách xem `ART_STYLE.md`. Ảnh tham chiếu nằm trong `docs/art/refs/`.

## 0. Quy tắc nguồn (đã chốt với bạn)

| Loại | Nguồn | Cần bạn duyệt trước khi lấy? |
|---|---|---|
| Ảnh 2D: mặt bài, texture, tranh tường, decal máu, UI | ElevenLabs | Không. Mình tạo rồi gửi bạn xem |
| Giọng: Hans, Desmond, tiếng thở Lok… | ElevenLabs (voice design + TTS) | Không |
| Nhạc nền, ambience dài | ElevenLabs (music, sound effects) | Không |
| SFX | Nguồn ngoài free trước. Không có thì dùng ElevenLabs SFX | **Có.** Mình liệt kê link và license, bạn duyệt từng file rồi mới tải |
| Model 3D | **Nguồn ngoài** (ElevenLabs không làm 3D), hoặc dựng trong Unity bằng ProBuilder | **Có.** Như SFX |

### Trả lời câu "3D kiếm ngoài ổn không?"
**Ổn, và đây là cách hợp lý nhất cho solo dev.** ElevenLabs không có công cụ tạo 3D nào.

Lý do ổn: PS1 vốn rất ít polygon và texture rất nhỏ. Thứ làm nên "chất" của game là shader PS1 (rung đỉnh, dither, point filter, sương đen) và texture tự tạo, không phải bản thân mesh. Mesh lấy từ nhiều nguồn khác nhau sẽ trông thống nhất khi:
1. **Bỏ hết texture gốc** của gói, dán texture tạo bằng ElevenLabs (đã hạ xuống 64–128 px).
2. Tất cả dùng chung một material PS1.
3. Giới hạn tam giác như `ART_STYLE.md` (đồ vật ≤ 800, nhân vật ≤ 1.500). Mesh nhiều tam giác quá thì decimate.

Cách chia:
- **Kiến trúc** (tường, sàn, cửa, cầu thang, phòng): dựng trong Unity bằng **ProBuilder** (package chính chủ của Unity, miễn phí). Không cần nguồn ngoài, dễ sửa layout.
- **Đồ vật** (bàn, ghế, tủ lạnh, giường, khay pháp y…): gói **CC0** như Kenney (Furniture Kit), Quaternius, các gói "PSX/PS1 style" trên itch.io. Gói nào cũng phải kiểm tra license riêng, chỉ lấy CC0 hoặc cho phép dùng thương mại không cần ghi công.
- **Nhân vật** (Lok, Desmond, sau này 4 người bạn còn lại): một base người low-poly CC0 (Quaternius có sẵn bộ có rig). Biến thể bằng cách thêm mũ trùm, áo blouse, đổi texture. Mặt không bao giờ lộ rõ, nên một base dùng được cho tất cả.
- **Animation**: Quaternius có animation CC0 đi kèm. Mixamo cũng miễn phí và dùng được trong game thương mại, nhưng **không phải CC0** (license của Adobe). Bạn quyết có dùng không.

Rủi ro: mô hình máu me (xác, nội tạng) hầu như không có bản CC0 chất lượng. Hướng giải quyết: **thể hiện máu me bằng decal và texture** (vũng máu, vệt kéo, dấu tay, vải thấm đỏ) dán lên mesh thường. Cách này rẻ, đúng chất PS1 và tạo được bằng ElevenLabs.

## 1. Hướng máu me (gore)

Mục tiêu: **khó chịu và rõ ràng, nhưng có chủ đích**. Máu xuất hiện ở các nhịp truyện, không rải đều khắp nơi, để mỗi lần thấy máu đều có sức nặng.

| Chỗ | Mức độ | Ví dụ |
|---|---|---|
| Dinh thự ban ngày | Nhẹ, gợi ý | Vệt đỏ khô trên khăn bếp, dấu tay mờ trên cửa phòng Lok, chỉ khâu dính máu trong thùng rác |
| Cảnh cửa phòng Lok mở | **Đỉnh của chương 1** | Máu tràn ra hành lang thành vũng lớn, đôi giày trắng giữa vũng máu (ref `hallway_blood_sneakers.jpg`) |
| Bàn bài trong mơ | Liên tục, lạnh lẽo | Khay pháp y có vải phủ thấm đỏ, kim khâu, chỉ dính máu (ref `dream_table.jpg`). Ô bị chiếm phủ lớp da khâu kín |
| Lá bài | Kiểu sách giải phẫu | Gân, xương lộ ra, vết khâu rỉ máu. Bài Đau là vết thương hở. Bài nhiễm có mặt sau đỏ dần |
| Cơ thể Hans | Gần, cá nhân | Cổ tay khâu vòng, máu rỉ khi thua ô Tay. Tay của Hans là thứ duy nhất luôn thấy trong khung hình |
| Ending xấu | Mạnh nhất game | Để dành cho chương 5 |

**Lưu ý khi tạo bằng ElevenLabs:** prompt dùng từ quá mạnh ("blood-soaked", "pours") bị chặn. Cách đã thử thành công: "stained dark red", "pool of dark red liquid", "red stains". Mình sẽ giữ cách viết này. Ảnh ra chưa đủ đỏ thì chỉnh màu ở bước hạ texture xuống PS1.

## 2. Ngân sách credit ElevenLabs

Tài khoản Starter: **40.000 credit/tháng**, reset khoảng ngày 25 hàng tháng.

| Model | Giá đo được | Dùng cho |
|---|---|---|
| `recraft-v4.1-flash` (ảnh) | khoảng 48 / ảnh | Gần như toàn bộ ảnh |
| `recraft-v4.1` / gpt-image / gemini | 190–240 / ảnh | Chỉ khi flash không đạt (mặt bài quan trọng) |
| Sound effects v3 | khoảng 50 / lần | Ambience loop, SFX không tìm được ngoài |
| Music v2.5 | khoảng 1.500 / bài (độ dài mặc định) | Nhạc nền |
| TTS | khoảng 1 / ký tự (chưa đo thực tế) | Thoại |
| Voice design | chưa đo, ước khoảng 100–300 / lần | Tạo giọng Hans, Desmond |

Công thức ước tính: **số lần tạo = số asset × 2,5** (trung bình phải làm lại 1–2 lần mới đạt).

### Ngân sách chương 1 (tháng này)
| Nhóm | Số asset | Ước tính credit |
|---|---|---|
| Mặt bài + mặt sau + mặt sau nhiễm | 12 | khoảng 1.500 |
| Texture 3D + decal máu | khoảng 45 | khoảng 5.500 |
| Tranh tường, poster, tờ ghi chú | 8 | khoảng 1.000 |
| Màn hình tiêu đề, logo, UI | 4 | khoảng 500 |
| Voice design (Hans, Desmond) | 2 giọng | khoảng 1.000 |
| Thoại Hans + Desmond | khoảng 2.500 ký tự | khoảng 6.000 (tính cả làm lại) |
| Nhạc | 4 bài | khoảng 9.000 |
| Ambience loop | 6 | khoảng 750 |
| SFX dự phòng (khi nguồn ngoài thiếu) | khoảng 20 | khoảng 2.500 |
| **Tổng** | | **khoảng 27.750** |
| Dự phòng | | khoảng 12.000 |

Đã dùng ở tháng này cho ảnh tham chiếu: khoảng 600 credit.

### Chương 2–5 (mỗi chương một tháng)
Mỗi chương ước khoảng **15.000–20.000 credit**. Phần lớn tốn ở thoại và nhạc mới: 1 nhạc theme cho người bạn, khoảng 1 nhạc cho phòng mới, khoảng 6–10 lá bài mới, khoảng 15 texture cho phòng mới và thoại. Nằm gọn trong 40.000/tháng. Chương 5 có cả 4 ending nên có thể cần **2 tháng** hoặc phải nâng gói.

## 3. Danh sách asset chương 1

Thứ tự ưu tiên: **P1** = cần cho bản chơi được của M3–M5, **P2** = làm đẹp, **P3** = làm sau cũng được.

### 3.1 Lá bài (ElevenLabs, ảnh 2:3, cắt về 11:16)
Tên file trùng id trong `CardData`: `Assets/_Project/Art/Cards/card_<id>.png`.

| File | Nội dung hình | Gore | Ưu tiên |
|---|---|---|---|
| card_will_grip | Nắm tay giải phẫu, cổ tay khâu vòng (**đã có ref đạt**) | Nhẹ | P1 |
| card_will_try | Bàn tay xòe cố với, gân căng, móng tróc | Vừa | P1 |
| card_will_brace | Cánh tay gồng, cơ lộ, chỉ khâu dọc bắp tay | Vừa | P1 |
| card_will_instinct | Con mắt mở trừng trong hộp sọ cắt ngang | Vừa | P1 |
| card_med_morphine | Ống tiêm cổ, giọt đỏ ở đầu kim | Nhẹ | P1 |
| card_med_coldpack | Túi chườm đá trên vết khâu sưng | Nhẹ | P1 |
| card_med_stethoscope | Ống nghe đặt trên lồng ngực bị mở | Mạnh | P1 |
| card_mem_lok_punch | Hai đứa trẻ sân trường, nét khắc, nắm tay có vệt đỏ | Nhẹ | P1 |
| card_mem_lok_shoes | Đôi giày trắng trên giấy gói quà, dây giày là chỉ khâu | Nhẹ (đỏ ở mũi giày) | P1 |
| card_pain_torn | Vết thương hở bị kéo căng, mũi khâu đứt | **Mạnh** | P1 |
| card_back | Da 5 mảnh khâu, huy hiệu tim (**đã có ref**, cần tạo lại đúng tỉ lệ dọc) | Vừa | P1 |
| card_back_infected_lok | Mặt sau đỏ thẫm, dây đồng hồ quấn quanh | Vừa | P2 |

Import: Sprite/Texture, Bilinear (lá bài được phép sắc nét), max 512, nén chất lượng cao.

### 3.2 Texture 3D và decal (ElevenLabs → hạ xuống 64–128 px)
Quy trình: tạo ảnh vuông ở ElevenLabs với prompt "seamless tileable texture, flat lighting, top-down" → script Editor hạ kích thước, giảm màu, đặt import setting PS1. **Rủi ro:** ảnh AI thường không lặp liền mạch. Script sẽ có bước làm mềm mép (offset + blend) và mình sẽ kiểm tra từng texture.

`Assets/_Project/Art/Textures/<khu>/tex_<khu>_<tên>.png`

| Khu | Texture | Ưu tiên |
|---|---|---|
| Chung | gỗ sàn, gỗ sàn tối, giấy dán tường xanh rêu, giấy dán tường bong tróc, trần thạch cao ố, gỗ cửa, nắm cửa đồng, ổ khóa | P1 |
| Phòng Hans | ga giường bệnh viện ố, khung giường sắt, rèm, bàn đầu giường, cốc nước + vỉ thuốc | P1 |
| Hành lang | thảm dài, 5 cửa (mỗi cửa một biểu tượng: tay, lưỡi, mắt, chân, tim), đèn tường | P1 |
| Bếp | gạch lát, tủ gỗ, mặt bàn, tủ lạnh cũ, bồn rửa, quả táo, chai nước, hộp bài | P1 |
| Phòng khách | thánh giá treo ngược, tranh quái đản ×3, sofa da, lò sưởi, thảm | P1 |
| Giấc mơ | thép khay pháp y, vải phủ thấm đỏ, mặt bàn, da khâu (ô bị chiếm), kim + chỉ | P1 |
| Nhân vật | Lok: hoodie, quần jean, giày trắng. Desmond: blouse ố, kính lóa. Hans: cẳng tay có vết khâu | P1 |
| Decal máu | vũng máu lớn (cảnh cửa), vệt kéo, dấu tay, giọt bắn, vệt khô trên khăn, chỉ khâu dính máu | P1 |
| Ngoài cửa sổ | trời mưa bão, sương núi (skybox thấp) | P2 |

Import: Point filter, không mipmap, max 128 (đồ chính 256), không nén hoặc nén chất lượng cao để không lem màu.

### 3.3 Ảnh khác (ElevenLabs)
| Asset | Ưu tiên |
|---|---|
| 3 bức tranh quái đản ở phòng khách (chân dung khuôn mặt bị khâu, phong cảnh núi sương có 6 bóng người, thánh tử đạo) | P1 |
| Vé khu nghỉ dưỡng (vật phẩm nhặt được) | P2 |
| Tờ ghi chú / chữ viết tay trên tường (khi tay Lok tự viết) | P2 |
| Màn hình tiêu đề + logo "THẢI GHÉP / REJECTION" | P2 |
| Splash, icon game | P3 |

### 3.4 Model 3D (nguồn ngoài, **chờ bạn duyệt từng gói**)
| Nhóm | Gợi ý nguồn | Ghi chú |
|---|---|---|
| Phòng, tường, cửa, hành lang | ProBuilder (dựng trong Unity) | Không cần tải |
| Đồ nội thất (giường, bàn, ghế, tủ, sofa, lò sưởi, tủ lạnh, bồn rửa) | Kenney Furniture Kit (CC0), Quaternius (CC0), gói PSX trên itch.io | Mình sẽ gửi danh sách link + license để bạn duyệt |
| Đồ nhỏ (táo, chai, cốc, vỉ thuốc, giày, đồng hồ, ống tiêm, kim) | Gói CC0, hoặc dựng bằng primitive | Đồ nhỏ đơn giản thì tự dựng nhanh hơn |
| Khay pháp y 5 ô | Tự dựng (hình hộp) | Đã có placeholder |
| Nhân vật (Lok, Desmond, tay Hans) | Base người low-poly có rig của Quaternius (CC0) | Mũ trùm, áo blouse dựng thêm |
| Animation (ngồi, chia bài, gõ bàn, đi, mở cửa) | Quaternius (CC0) hoặc Mixamo (không phải CC0) | Bạn chọn |

### 3.5 Giọng (ElevenLabs)
Tạo giọng riêng bằng **voice design** để giữ nhất quán qua 5 chương. Ngôn ngữ: tiếng Việt (Q17). **Rủi ro:** chất lượng tiếng Việt của model cần nghe thử trước khi lồng nhiều. Mình sẽ tạo 2–3 câu mẫu cho mỗi giọng để bạn nghe.

| Giọng | Mô tả | Khối lượng chương 1 |
|---|---|---|
| Hans | Nam khoảng 20 tuổi, giọng mệt, khàn, thì thầm nhiều, đôi lúc hoảng | Độc thoại + lựa chọn thoại, khoảng 1.500 ký tự |
| Desmond | Nam trung niên, trầm, chậm, lịch sự đến rợn | Khoảng 800 ký tự |
| Lok | Không nói. Chỉ có tiếng thở, tiếng cười khẽ, tiếng nuốt | Tạo bằng SFX ElevenLabs (khoảng 6 clip) |

`Assets/_Project/Audio/Voice/vo_<nhânvật>_c1_<lineId>.wav`. Import: Compressed in memory, mono.
Kịch bản thoại cụ thể sẽ viết ở M4 (dialogue). Thoại phụ để dạng chữ.

### 3.6 Nhạc và ambience (ElevenLabs)
| File | Mô tả | Ưu tiên |
|---|---|---|
| mus_title | Hộp nhạc lệch tông, chậm, vang | P2 |
| mus_mansion_day | Gần như không có nhạc: drone thấp, đôi khi tiếng piano lạc nốt | P1 |
| mus_dream_table | Nhịp tim làm nhịp, dây kéo rít, tăng dần theo vòng | P1 |
| mus_sting_door | Đoạn ngắn khi cửa phòng Lok mở và lộ đôi giày | P1 |
| amb_house_hum | Tiếng ù của ngôi nhà cũ, gỗ co giãn | P1 |
| amb_storm_outside | Mưa bão nghe qua cửa sổ | P1 |
| amb_dream_void | Khoảng không: tiếng vang xa, tiếng thở rất nhỏ | P1 |
| amb_kitchen_fridge | Tủ lạnh rì rì, đèn sợi đốt rè | P2 |
| amb_hallway_drip | Tiếng nhỏ giọt sau cửa phòng Lok | P1 |
| amb_room_clock | Đồng hồ tích tắc trong phòng Hans | P2 |

Nhạc: `Audio/Music/mus_*.ogg`, Streaming, Vorbis khoảng 70%. Ambience: loop, Compressed in memory.

### 3.7 SFX (nguồn ngoài trước, **chờ bạn duyệt**)
Nguồn đề xuất: **freesound.org** (chỉ lọc CC0), **Kenney audio packs** (CC0), **Sonniss GDC bundle** (miễn phí, dùng thương mại được, không cần ghi công). Bước tiếp theo mình sẽ gửi bảng: tên SFX, link, license, độ dài, để bạn tick.

| Nhóm | SFX cần | Ưu tiên |
|---|---|---|
| Bước chân | gỗ ×4 biến thể, thảm ×3, gạch ×3 | P1 |
| Cửa | mở cửa gỗ, đóng sầm, khóa lạch cạch, tay nắm bị khóa, cửa kẹt | P1 |
| Bàn bài | lật bài, rút bài, xáo bài, đặt bài lên thép, gõ bàn ×3, kim đâm, kéo chỉ, khép nắp ô | P1 |
| Cơ thể | tim đập (thường / nhanh), nhịp đập ô, nuốt thuốc, cắn táo, thở dốc khi tỉnh | P1 |
| Máu | nhỏ giọt, tràn chảy, bước lên vũng máu | P1 |
| Môi trường | gió rít qua khe, gỗ kêu, đèn rè, nước nhỏ giọt | P2 |
| Tương tác | nhặt đồ, mở ngăn kéo, cầm chai, đặt cốc | P2 |
| Tạo bằng ElevenLabs nếu thiếu | tiếng khâu da, xương kêu răng rắc, lá bài "thở" | — |

`Audio/SFX/sfx_<nhóm>_<tên>_<nn>.wav`. Import: Decompress on load, mono (trừ ambience).

## 4. Khung cho chương 2–5

| Chương | Người bạn / ô | Phòng mới | Bài mới (gợi ý) | Âm thanh riêng | Gore nổi bật |
|---|---|---|---|---|---|
| 2 | Mira / Lưỡi | Phòng Mira (nhạc cụ, bản nhạc) | Ký ức Mira ×2, Thuốc mới, Đau | Giọng Mira (hát, vì Hans nói bằng giọng Mira khi thua), theme hát ngân | Lưỡi được khâu, bản nhạc viết bằng máu |
| 3 | Theo / Mắt | Phòng Theo (phòng tối rửa ảnh) | Ký ức Theo (ảnh chụp), lá Mắt | Tiếng máy ảnh, theme màn trập | Mắt khâu kín, ảnh tráng ra hình không có thật |
| 4 | Ivy / Chân | Phòng Ivy + lối ra ngoài trời mưa | Ký ức Ivy, lá Chân | Bước chạy, mưa bão lớn | Chân kéo lê, vệt máu trên bùn |
| 5 | Ezra / Tim | Phòng ẩn sau thánh giá, phòng mổ của Desmond | Ký ức Ezra, lá Tim | Theme cuối, 4 nhạc ending | Phòng mổ, ending xấu |

Mỗi chương cũng cần: 1 skin mặt sau bài nhiễm của người bạn đó (Mira: nốt nhạc, Theo: phim âm bản, Ivy: dây giày, Ezra: tấm vé), 1 nhân vật biến thể từ base chung, 1–2 nhạc mới, thoại Hans + Desmond.

## 5. Quy trình làm

1. **Chốt art style và plan này** (bước hiện tại).
2. Mình tạo **bộ mặt bài chương 1** (12 ảnh). Gửi bạn xem theo đợt.
3. Mình gửi **danh sách SFX và gói 3D ứng viên** (link + license). Bạn duyệt rồi mình mới tải.
4. Tạo **giọng mẫu** Hans và Desmond để bạn nghe.
5. Texture, nhạc, ambience làm song song với M3 (dinh thự) và M4 (thoại, cutscene).

Mọi file gốc tạo bằng ElevenLabs lưu bản lớn ở `docs/art/source/` (không vào build). Bản đã hạ PS1 nằm trong `Assets/_Project/Art/`.
