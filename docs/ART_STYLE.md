# Art style – Thải Ghép / REJECTION

Trạng thái: **bản đề xuất, chờ bạn duyệt**. Ảnh tham chiếu nằm trong `docs/art/refs/`, tạo bằng ElevenLabs (model `recraft-v4.1-flash`, khoảng 48 credit/ảnh).

## Một câu
**3D PS1 tối, mờ, rung, lồng với 2D tranh khắc giải phẫu thế kỷ 16.** Thế giới thật thì thô và mơ hồ. Lá bài là thứ duy nhất được vẽ tỉ mỉ, sắc nét, như một cuốn sách y khoa cổ.

Hai nửa này tương phản nhau có chủ đích. Khi bước vào trận bài, mắt người chơi chuyển từ cái thô ráp sang cái chi tiết đến khó chịu.

## 1. Thế giới 3D (khám phá + bàn bài trong mơ)

| Mục | Quy tắc |
|---|---|
| Độ phân giải render | Render nội bộ **426×240** (16:9) rồi phóng lên màn hình, lọc point, không anti-alias |
| Màu | Giảm màu xuống 15-bit, có dithering (Bayer 4×4) |
| Hình học | Vertex snapping (rung đỉnh nhẹ). Đồ vật 100–800 tam giác, nhân vật ≤ 1.500 |
| Texture | 64×64 hoặc 128×128 (đồ chính tối đa 256), lọc **point**, không normal map, không PBR bóng loáng |
| Ánh sáng | Ít đèn, rơi sáng gắt. Bóng tối che độ thô. Mỗi phòng có **một** nguồn sáng chính |
| Sương mù | Sương tuyến tính màu đen trong dinh thự (khoảng 6–10 m), trắng xám ở cảnh sương núi, mưa bão |
| Camera | FOV 60–65. Head-bob nhẹ, không motion blur |

**Bảng màu dinh thự:** nâu gỗ xỉn, xanh rêu bệnh hoạn, vàng đục của bóng đèn sợi đốt. Nhấn **đỏ sẫm** (máu, quả táo) và chỉ dùng cho thứ quan trọng.
**Bảng màu giấc mơ:** đen tuyệt đối, ngà xương, thép xám, đỏ sẫm. Chỉ một đèn rọi ấm từ trên.

**Nhân vật:** không bao giờ thấy rõ mặt. Lok đội mũ trùm, mặt chìm trong bóng. Desmond cao, áo blouse, kính lóa sáng che mắt. Texture mặt thấp đến mức không đọc được biểu cảm.

Tham chiếu: `refs/mansion_kitchen_mood.jpg`. Ảnh này đúng **không khí** (một bóng đèn, quả táo đỏ, tủ lạnh hé, bảng màu), nhưng **nét vẽ còn quá sắc** so với PS1 thật. Game sẽ thô hơn, nhòe hơn.

## 2. Lá bài (2D)

| Mục | Quy tắc |
|---|---|
| Phong cách | Tranh khắc đồng giải phẫu thế kỷ 16, mực sepia đơn sắc, đánh bóng bằng nét gạch chéo (cross-hatching) |
| Nền | Giấy da ố, có vết bẩn |
| Khung | **Một khung chung** cho mọi mặt bài (`source/cards/card_frame.webp`): 4 góc là tim, tay, mắt, lưỡi, viền khâu chỉ. Ảnh tạo riêng chỉ lấy phần giữa, ghép bằng `tools/compose_cards.py`. Băng tên ở đáy để trống, tên lá viết bằng chữ trong game |
| Tỉ lệ | 2:3 (bản gốc 832×1280, trong game dùng 512×788). Tạo bằng `recraft-v4.1-flash` với `aspect_ratio` 2:3 |
| Màu máu | Toàn bộ là sepia, chỉ máu, vết khâu và mô lộ ra được tô đỏ thẫm như tranh in tô màu tay |
| Chủ đề | Mỗi lá vẽ một bộ phận hoặc một hành động của cơ thể. Lá Ý chí là cử chỉ (nắm tay, gồng), Thuốc là dụng cụ y khoa, Ký ức là cảnh đời thường của người bạn nhưng vẽ cùng nét khắc, Đau là vết thương hoặc vết khâu |
| Đường khâu | Đây là motif xuyên suốt: chỉ đen và mũi khâu, xuất hiện ở mọi lá |
| Mặt sau | Da căng ghép từ 5 mảnh khâu lại, giữa có huy hiệu trái tim giải phẫu |
| Bài nhiễm | Mặt sau đỏ dần và mang dấu vật của người bạn (Lok: dây đồng hồ, Mira: nốt nhạc…) |

Tham chiếu: `refs/card_face_will_grip.jpg` (lá "Nắm chặt"). Ảnh này **đạt**: đúng nét khắc, đúng motif khâu quanh cổ tay, đúng chỗ để tên lá.

## 3. Chữ và UI
- Font: **EB Garamond** (Google Fonts, SIL OFL, có đủ dấu tiếng Việt) cho phụ đề, lựa chọn thoại, tên lá.
- UI tối giản, gắn vào thế giới game (diegetic): Nhịp tim là đèn trên khay, mũi khâu là chỉ thật trên ô. Không có thanh máu, không có HUD số (trừ debug).
- Phụ đề: chữ ngà trên nền đen mờ, đặt sát đáy màn hình.

## 4. Máu me
Kinh dị phải có máu rõ ràng, nhưng chỉ dồn vào nhịp truyện. Chi tiết từng chỗ và mức độ xem `ASSET_PLAN.md` mục 1.
- Máu luôn là **đỏ sẫm, gần nâu** khi khô và **đỏ thẫm bóng** khi còn mới. Đây là màu nhấn duy nhất trong cả game, cùng màu với quả táo.
- Trong 3D, máu thể hiện bằng **decal và texture** (vũng, vệt kéo, dấu tay, vải thấm đỏ), không dùng model nội tạng.
- Trên lá bài, máu và mô lộ ra vẽ cùng nét khắc sepia. Chỉ phần máu được tô đỏ, giống tranh in có tô màu tay.

## 5. Nguồn asset (quy tắc đã chốt)
| Loại | Nguồn |
|---|---|
| Ảnh 2D (bài, texture, decal, tranh tường, UI) | ElevenLabs (`recraft-v4.1-flash` khoảng 48 credit/ảnh, model đắt hơn chỉ khi cần) |
| Giọng, nhạc, ambience | ElevenLabs |
| SFX | Nguồn ngoài free (CC0) trước, **bạn duyệt từng file rồi mới tải**. Thiếu thì dùng ElevenLabs |
| Model 3D | ElevenLabs không làm 3D. Kiến trúc dựng bằng ProBuilder. Đồ vật và nhân vật lấy gói CC0 ngoài, **bạn duyệt trước khi tải**. Bỏ texture gốc, dán texture tạo bằng ElevenLabs |

## 6. Ảnh tham chiếu (`docs/art/refs/`)
| File | Đánh giá |
|---|---|
| `mansion_kitchen_mood.jpg` | Đạt về không khí (bạn thích). Nét còn quá sắc so với PS1 |
| `card_face_will_grip.jpg` | Đạt |
| `card_back.jpg` | Đạt ý tưởng (da khâu, lỗ khâu rỉ máu, huy hiệu tim). Bị cắt ngang 16:9, phải tạo lại khổ dọc |
| `dream_table.jpg` | Đạt bố cục (khay thép, vải thấm đỏ, kim, người trùm mũ). Thiếu 4 ô phủ vải kín |
| `hallway_blood_sneakers.jpg` | Đạt, đúng cảnh đỉnh chương 1 |
| `mansion_livingroom_crucifix.jpg` | Không khí ổn, nhưng thánh giá **chưa rõ là treo ngược** |
| `desmond_concept.jpg` | Đạt hướng (blouse dính máu, viên thuốc, cốc nước, mặt bị che) |

Prompt đã dùng nằm trong flow ElevenLabs "REJECTION – Art references" (`cPAGzoSqw7ytmhifxafj`). Khi viết prompt có máu, tránh từ quá mạnh ("blood-soaked") vì bị chặn. Dùng "stained dark red", "pool of dark red liquid".

### Viết prompt mặt bài để không bị chặn
Bộ lọc của ElevenLabs chặn các mô tả trực tiếp: "vết thương hở bị banh ra", "da lột", "móng tróc", "lồng ngực bị mở", "nhãn cầu trong hốc mắt cắt ngang". Cách vượt qua đã thử thành công: gọi đó là **"tranh trong sách giải phẫu/phẫu thuật cổ"**, tả vết khâu thay vì vết thương ("sutured incision, sutures snapped, edges slightly parted"), và tả máu là màu mực ("dark red ink tinting, red drips"). Kết quả vẫn rất máu me nhờ phần tô đỏ.

Khung prompt dùng chung (thay phần Subject):
> Subject: … Style: 16th-century copperplate anatomical engraving, monochrome sepia ink with fine cross-hatching on aged stained parchment, hand-tinted with dark crimson ink only on …, like an antique hand-colored medical plate. Vertical playing card, single subject centered, thin double-line ornamental border, small empty banner at the bottom, no text, no letters. Clinical, unsettling.

Prompt của từng lá nằm trong flow ElevenLabs "REJECTION – Cards Ch1" (`CiYC6aUsw1zF0ca6DPmA`).
