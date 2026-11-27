# THẢI GHÉP / REJECTION — KỊCH BẢN ĐẦY ĐỦ

Kịch bản game kinh dị · Bản nháp 1 · 26/11/2026 · **sửa 27/11/2026 theo bản rà soát** (chỗ sửa ghi `[RS#nn]`)
Dựa trên `docs/STORY.md` (mục 2b là quy luật nghi lễ, đọc trước). Nội dung có giết người, trẻ em chết, cắt xẻo, an tử, phản bội, báng bổ tôn giáo.

---

## CÁCH ĐỌC KỊCH BẢN

| Ký hiệu | Nghĩa |
|---|---|
| `CẢNH 2.4 — NỘI. PHÒNG LỘC — NGÀY` | Số cảnh (chương.cảnh), trong/ngoài, địa điểm, thời gian |
| **TÊN** (giọng) | Người nói. Trong ngoặc là cách nói |
| *(nghiêng)* | Hành động, mô tả |
| `[CHƠI]` | Người chơi điều khiển. Mô tả việc cần làm |
| `[LỰA CHỌN]` | Lựa chọn thoại hoặc hành động. Mỗi nhánh ghi `→` kết quả và `flag` |
| `[NẾU flag]` | Đoạn chỉ chạy khi flag đúng |
| `[TRẬN BÀI]` | Chuyển sang Bàn Mộng |
| `[HỒI TƯỞNG Hn]` | Cảnh hồi tưởng, màu ấm, mép nhòe |
| `[VI PHẠM Rn]` | Chạy cảnh vi phạm nội quy số n (Phụ lục A) |
| `(V.O.)` | Lời nói không phát ra từ miệng: độc thoại, tiếng trong đầu |
| `🎙` | Câu nên lồng tiếng (ưu tiên credit ElevenLabs) |

---

## NHÂN VẬT

| Tên | Tuổi | Bộ phận | Giọng |
|---|---|---|---|
| **NHÂN** | 22 | (thân chính) | Nam, miền Bắc, ấm, nói ít. Nhân vật chính |
| **LỘC** | 22 | Tay | Nam, trầm, cộc. Trong mơ không nói được |
| **MY** | 22 | Lưỡi | Nữ, trong, hay hát, nói nhanh |
| **THIỆN** | 22 | Mắt | Nam, cười nhiều, giọng mũi |
| **VY** | 19 | (Chân, giả: chân thật là chân danh của Linh) | Nữ, nhỏ, hụt hơi |
| **ÂN** | 22 | Tim | Nam, điềm tĩnh, thủ lĩnh |
| **BÁC SĨ ĐỨC** | 58 | — | Nam, Bắc chậm, lịch sự lạnh, Công giáo |
| **BÀ DIỆP** | (đã chết) | — | Nữ già, giọng hát ru, Ma Lai |
| **LINH** | 12 (mãi mãi) | Chân (chân danh) | Bé gái. `[RS#11]` Hiện tại chỉ nói "Chưa tìm thấy à?". Ngoại lệ: hồi tưởng, Secret, E3 |
| **"LINH" (BẢN LUYỆN)** | — | — | `[RS#12]` Vong Thiên Linh Cái bà Diệp nuôi, mang mặt Linh: đối thủ trận 4, trận cuối, cảnh R4. Mắt đen, sợi chỉ đỏ ở khóe miệng. Mọi câu hù khác "Chưa tìm thấy à?" là của bản luyện, giọng méo |
| **NHÂN NHỎ, LỘC NHỎ, MY NHỎ...** | 11–12 | — | Các bạn hồi bé, trong hồi tưởng |

---

## BẢN ĐỒ NHÁNH

```
MỞ ĐẦU → CH1 (Lộc) ─┬─ thắng/thua ─→ CH2 (My) ─┬─ thắng/thua ─→ CH3 (Thiện) ─→ CH4 ("Vy"/Linh) ─→ CH5 (Ân → Linh)
                    │                           │                    │                    │                  │
                    │                    [gối Lộc]            [đốt phim]          [khai Vy]          ┌───┴────────┐
                    │                                         [luật 7]        [giấu thuốc?]         │ thắng hết  → GOOD
                    │                                      [giấu thuốc?]                          │ thắng, có thua → BAD: THẢI GHÉP
                    │                                                                             │ thua trận cuối → BAD
                    └──────────── gom mảnh áo vá suốt game ──→ đủ 7 mảnh + sau 5.6 và H8 ──→ SECRET (thay cho trận cuối)
```

### Flag dùng trong kịch bản

| Flag | Đặt ở | Ảnh hưởng |
|---|---|---|
| `won.ch1` … `won.ch5` | Kết quả trận | Biến thể ngày sau, ending |
| `ch2.mercy_loc` | Cảnh 2.6 | Lá "Ký ức: Cái gối", thoại Linh trận cuối, H2 |
| `ch3.answered_linh` | Luật 7 (cảnh 3.1) | Linh +1 lá Ký ức: Nhân ở trận 3 |
| `ch3.burned_film` | Cảnh 3.7 | Câu đố 4, H5 không chạy, thoại Linh |
| `ch3.hid_pill`, `ch4.hid_pill` | Tối ch3, ch4 | Đêm lén, mảnh áo 4 và 6 |
| `ch4.betrayed_vy` | Cảnh 4.7 | Không còn giấy nhắn ch5, Good ending không có Vy |
| `fragments` (0–7) | Khắp nơi | Secret ending |
| `ch5.malai_dead` | Cảnh 5.6 | `[RS#07]` Mở khóa Secret (cùng `ch5.saw_h8`) |
| `ch5.saw_h8` | Cảnh 5.8 | `[RS#08]` Sau H8 mới được cầu nguyện |
| `ch1.door_loc_open`, `ch1.asked_loc`, `ch1.loc_*` | Chương 1 | `[RS#03]` Tên cũ `lok` đã đổi thành `loc`, save cũ được chuyển đổi tự động |

`[RS#03]` **Quy tắc đặt tên:** chữ hiển thị dùng tên Việt có dấu. Flag, ID, enum dùng tên Việt không dấu, chữ thường (`loc`, `my`, `thien`, `vy`, `an`). ID lá bài cũ (`mem_lok_*`) giữ nguyên.

---

# MỞ ĐẦU

> `[MỞ ĐẦU 27/11]` Thay cảnh cửa hàng tiện lợi và cảnh leo núi bằng chuyến xe. Dựng thành **cutscene trong engine** (scene `Intro`, cùng look PS1 với game), không dùng chữ thuyết minh. Trong xe, camera là mắt Nhân và luôn nhìn thẳng về phía trước, không lia theo người nói; gương chiếu hậu là gương thật, đứa bé áo vá hiện trong gương lúc flash. Bấm giữ phím để bỏ qua.
>
> **Lồng tiếng thử nghiệm 27/11: tiếng Quan Thoại (ElevenLabs v4), phụ đề tiếng Việt.** Tên trên phụ đề dùng Hán-Việt đủ họ: Lâm Nhân 林仁, Tô Ân 苏恩, Hạ Lộc 夏禄, Bạch My 白眉, Trần Thiện 陈善, Liễu Vy 柳薇, Bác sĩ Đổng Đức 董德 (gọi nhau trong thoại: 阿恩, 阿仁, 阿善, 薇薇). Mới áp cho đoạn mở đầu; bản tiếng Việt cũ cất ở `Downloads_tmp/voice_vi`. Xe là SUV bảy chỗ (model Red Suv PSX, CC0).
>
> **Lồng tiếng (bản gốc: ElevenLabs v3, tiếng Việt giọng Bắc)**, file `Audio/Voice/intro_vo_01..27` theo đúng thứ tự câu thoại dưới đây. Giọng gắn với tính cách:
> - **Ân:** trầm, chậm, ít lời; đang giấu chuyện nên giọng phẳng.
> - **Thiện:** nhanh, lém lỉnh, hay đùa để lấp im lặng.
> - **My:** sắc, hay châm chọc; hát đồng dao thì nhỏ và lạc.
> - **Lộc:** ồm, quê, hiền.
> - **Vy:** mỏng, rụt rè, là người đầu tiên thấy có gì sai.
> - **Nhân:** trẻ, khàn.
> - **Ông Đức:** già, đều, lạnh như khám bệnh.

### CẢNH 0.1 — NỘI. XE BẢY CHỖ, ĐƯỜNG ĐÈO LÊN ĐỈNH PHÙ VÂN — CHẠNG VẠNG

*Màn đen. Tiếng động cơ, cần gạt nước. Radio rè rè một bài nhạc Tết cũ.*

*Góc nhìn từ ghế phụ (NHÂN). ÂN lái, một tay trên vô-lăng. Hàng hai: LỘC, MY. Hàng cuối: THIỆN, VY, và một ghế trống.*

**MY:** Ân, khai thật đi. Trúng bao nhiêu mà bao cả bọn lên resort thế?

**ÂN:** Đủ để mày khỏi than nghèo cả năm.

**THIỆN:** Độc đắc đấy. Thằng này mua đúng một dãy số suốt mười năm. Ai như tao, mua dãy nào trượt dãy đấy.

**MY:** Mày thì cái gì chả trượt.

**ÂN** (mắt vẫn nhìn đường): Ừ. Mười năm.

*Một nhịp im. Không ai hỏi vì sao lại là mười năm.*

**VY:** Mà sao chỗ đặt phòng lại bắt khai cả giờ sinh? Tớ thấy kỳ kỳ.

**ÂN:** Chủ khu nghỉ là người già, tin phong thủy. Kệ đi.

**MY:** Giờ sinh của Vy tao thuộc lòng nhé. Giờ Dậu, đúng lúc gà lên chuồng.

**LỘC** (giậm giậm đôi giày mới, nhoài lên ghế trước): Giày mày tặng êm phết, Nhân. Bà tao mà biết lại chửi cho.

**NHÂN:** Sao lại chửi?

**LỘC:** Bà bảo nhận giày của ai là người ta tiễn mình đi. *(nhún vai)* Mê tín ấy mà.

**THIỆN:** Thế còn cái ô đen nó tặng tao? Ai lại đi tặng ô đen bao giờ.

**MY:** Tặng mày cái ô để che nợ đấy.

**THIỆN** (giơ máy ảnh phim): Thôi thôi. Cả xe nhìn đây. Cười nào!

*Đèn flash nháy trắng mờ. Khung hình đóng băng một giây: sáu người cười; trong gương chiếu hậu, trên ghế trống cạnh Vy là một đứa bé mặc áo vá nhiều mảnh, đang nhìn thẳng vào ống kính. Qua kính lái, trên một mỏm đá của vách núi, một CON QUỶ gầy trắng ngồi chồm hỗm, tay dài thõng qua mép đá, mắt đỏ nhìn xuống chiếc xe. Khung hình tan. Ghế trống, vách núi trống.*

**NHÂN:** ...Thiện. Chụp lại cái nữa đi.

**THIỆN:** Sao thế? Phim đắt lắm đấy.

**NHÂN:** Không. Không có gì.

**THIỆN:** Ghế thứ bảy để phần cho ma mà. *(cười)*

*Không ai cười theo. ÂN liếc gương chiếu hậu, nhìn ghế trống lâu hơn cần thiết.*

**ÂN** (khẽ): Đừng đùa thế.

*Mưa nặng hạt dần. Sương núi trùm xuống, đèn pha chỉ còn soi được vài mét đường.*

**VY:** Mưa to quá. Ân, đi chậm thôi.

**ÂN** (liếc đồng hồ bỏ túi): Mười một giờ rồi. Sắp tới rồi.

**VY** (khẽ): ...Tới đâu cơ?

*Không ai trả lời. Chỉ có tiếng gạt mưa.*

*Khúc cua. Một con MÈO ĐEN lao ra giữa đường, hai mắt lóe xanh trong đèn pha.*

**VY:** ÂN!

*Ân đánh lái. Bánh xe trượt trên mặt đường ướt. Camera vẫn ở tầm mắt Nhân: lan can gãy văng qua kính lái, mũi xe chúc xuống, cả khoang xe lộn nhào. Tiếng kính vỡ.*

*Đen.*

### CẢNH 0.2 — NGOẠI. ĐÁY VỰC — ĐÊM

*Mắt NHÂN mở ra rồi sụp xuống, chập chờn; mọi thứ nhòe, chao nghiêng. NHÂN treo ngược trên dây an toàn. Mưa hắt vào qua kính vỡ. Máu nhỏ giọt lên trần xe.*

*Ghế lái: ÂN cũng treo ngược, mắt mở, nhìn NHÂN rất bình tĩnh.*

**ÂN** (thì thầm): Xin lỗi mày.

*Cả nhóm vẫn ở trong xe: LỘC, MY, THIỆN, VY treo ngược trên ghế, tay buông thõng, bất động. Máu nhỏ xuống trần xe.*

*Một ngọn đèn bão lắc lư tiến lại. Người đàn ông mặc áo choàng đen, đeo thánh giá, quỳ xuống bên cửa sổ vỡ. BÁC SĨ ĐỨC.*

**BÁC SĨ ĐỨC:** Còn sống. Tốt.

**BÁC SĨ ĐỨC:** Đừng sợ. Tôi là bác sĩ.

*Mũi kim cắm vào cổ. Mí mắt Nhân cố mở thêm hai lần, nặng dần, rồi khép hẳn. Màn hình nhòe, nghiêng.*

*Đen.*

**CHỮ TRÊN MÀN HÌNH:** THẢI GHÉP

---

# CHƯƠNG 1 — BÀN TAY

### CẢNH 1.1 — NỘI. PHÒNG KHÁM — ĐÊM

*Trần nhà gỗ. Đèn dầu. Nhân nằm trên giường sắt, người chằng chịt băng gạc. Một cây thánh giá nhỏ treo trên tường, thẳng.*

**NHÂN** 🎙 (yếu): Đau quá... đây là đâu?

*BÁC SĨ ĐỨC ngồi cạnh giường, đang lau một con dao mổ. Ông đặt dao xuống khi thấy Nhân mở mắt.*

**BÁC SĨ ĐỨC** 🎙: Tỉnh rồi à. Tôi là Đức, bác sĩ. Xe các cậu lao xuống vực, tôi kéo được cậu lên.

`[LỰA CHỌN]`
- "Các bạn tôi đâu?" → **BÁC SĨ ĐỨC:** Còn sống cả. Người ta đưa xuống bệnh xá dưới thị trấn rồi.
- "Tôi bị làm sao vậy?" → **BÁC SĨ ĐỨC:** Cậu bị thương nặng. Tôi đã khâu lại cho cậu. Khá nhiều chỗ.

**BÁC SĨ ĐỨC** 🎙: Cứ ở yên trong phòng. Đừng đi lung tung trong nhà. *(gõ ngón tay lên tờ giấy trên bàn)* Đọc cái này. Làm theo nó.

*Ông đi ra. Tiếng khóa cửa. Rồi tiếng mở khóa lại, như thể ông đổi ý.*

`[CHƠI]` Nhân đứng dậy được. Trên bàn: cốc nước, **tờ Nội quy**.

### TỜ NỘI QUY (bản chương 1)

> *Gửi bệnh nhân.*
> *Để cậu an toàn khi ở trong nhà tôi, xin tuân thủ:*
>
> *1. Không ăn bất cứ thứ gì trong bếp.*
> *2. Không nhìn vào gương quá lâu.*
> *3. Nghe ai gọi tên từ trong tường, đừng trả lời.*
> *4. Không mở bất cứ cái rương nào trong nhà.*
> *5. Không lên gác xép.*
> *6. Uống thuốc trước khi đồng hồ điểm 9 giờ.*
>
> *Tôi là bác sĩ. Hãy tin tôi.*
> *— Đ.*

**NHÂN** (V.O.): Nội quy... như nhà tù.

`[CHƠI]` Nếu Nhân xé gối (tương tác "Xé"): **mảnh áo vá 1** rơi ra, một mảnh vải hoa cũ.

`[HỒI TƯỞNG MẢNH 1]` *Một khung hình: bàn tay đàn bà khâu một mảnh vải nhỏ vào cái áo trẻ con. Tiếng hát ru rất khẽ.* **GIỌNG ĐÀN BÀ:** "Áo của con, cả làng che chở..."

### CẢNH 1.2 — NỘI. PHÒNG KHÁM — SÁNG HÔM SAU

**CHỮ TRÊN MÀN HÌNH:** Sáng hôm sau.

**NHÂN** 🎙: Đói quá... Bác sĩ không có ở đây. Phải tìm gì đó ăn.

`[CHƠI]` Khám phá dinh thự. Hành lang có 5 cửa khóa. Thử cửa:

**NHÂN** (V.O.): Khóa rồi.

`[CHƠI]` Phòng khách: biệt thự kiểu Pháp, tranh đạo, tranh quái đản (Mẹ bế con, nhưng đứa con không có mặt). Trên tường: **cây thánh giá treo ngược**. Bên dưới là một bàn thờ nhỏ kiểu đồng bóng, nến đỏ, gương bát quái.

**NHÂN** (V.O.): Thánh giá... treo ngược. Ai lại treo thế này?

`[NẾU Nhân đứng trước gương hành lang > 5 giây]` → `[VI PHẠM R2]`

### CẢNH 1.3 — NỘI. BẾP — NGÀY

*Bếp lạnh. Tủ lạnh rì rì. Bên trong chỉ có một quả táo đỏ và một chai nước.*

*Trên bàn ăn, một bộ bài úp, mặt sau in hình chiếc khay pháp y. Cạnh đó là vài trang giấy ố xé từ một cuốn sách da, chữ mực đỏ: **LỄ CANH XÁC**.*

`[CHƠI]` Đọc (không bắt buộc). Trang trái: *"Đêm canh xác, người sống ngồi với người chết. Ai thua thì để lại phần ấy trên bàn."* Trang phải là luật Bàn Mộng viết như lời khấn (giống chữ trong game). Không có tên Sách Khâu: người chơi chỉ thấy cuốn sách gốc ở cảnh 4.5.

**NHÂN** (V.O.): *(bụng sôi)* Đói quá... mình chết đói mất.

`[CHƠI]` Cầm quả táo. Cắn. **(vi phạm R1, bắt buộc)**

*Vị ngọt. Rồi vị tanh. Bàn tay run lên. Màn hình rung. Tiếng hát ru vọng từ trên trần.*

**GIỌNG ĐÀN BÀ** (V.O., rất gần tai): Ăn của người âm rồi nhé.

*Nhân ngã xuống sàn bếp.*

### [HỒI TƯỞNG H1] CẢNH 1.4 — NỘI. TIỆM GIÀY DƯỚI THỊ TRẤN — HAI NGÀY TRƯỚC

*Màu ấm, mép nhòe. Tiếng nhạc xập xình từ loa tiệm.*

*LỘC đứng giữa tiệm, chân đi tất, cầm một đôi giày xem giá.*

**LỘC:** Một triệu tám? Đôi dép tổ ong của tao đi mười năm chưa hỏng.

**NHÂN:** Đi núi mà dép tổ ong à? Chọn đi, tao trả.

**LỘC:** Mày trả cái gì. Lương mày còn thấp hơn tao.

`[CHƠI]` Nhân đi trong tiệm, nhìn các kệ giày. Bất kể người chơi đi về phía nào, tay Nhân tự đưa lên và cầm đúng một đôi: giày leo núi màu nâu. Camera khựng lại một nhịp, như chính Nhân cũng không hiểu.

**NHÂN** (V.O.): Mình... chọn đôi này từ lúc nào nhỉ?

*Lộc đi thử. Nhảy nhảy trên sàn như con nít.*

**LỘC** (cười to): Êm! Êm thật mày ạ!

**NHÂN:** Thế thì lấy.

**LỘC** (bỗng nghiêm): Cảm ơn. *(ngừng)* Mày tốt với tao quá. Từ bé đến giờ.

*Lộc vỗ vai Nhân. Tay Lộc to, ấm. Camera dừng ở bàn tay ấy trên vai Nhân. Nhòe dần.*

### CẢNH 1.5 — BÀN MỘNG (TRẬN 1)

*Một căn phòng không tường. Một chiếc bàn dài phủ khăn trắng, như bàn liệm. Trên bàn: khay pháp y in năm bộ phận. Bốn ô phủ vải trắng. Chỉ ô TAY mở.*

*Đối diện là LỘC. Không thấy rõ mặt, chỉ thấy dáng to và hai bàn tay đặt trên bàn. Miệng Lộc là một vệt chỉ đen.*

*Ở đầu bàn có một chiếc ghế trống. Ghế thứ bảy.*

*Dưới khăn trải bàn, trong một khoảnh khắc, một đôi tay nhỏ xíu thò ra, đẩy bộ bài về phía Lộc, rồi rút vào.*

`[LỰA CHỌN]` (vòng 1)
- "Lộc? Là mày phải không?" `ch1.lok_asked_name`
- "Chúng ta đang ở đâu vậy?" `ch1.lok_asked_where`

*(Lộc không trả lời. Lộc bắt đầu chia bài.)*

`[TRẬN BÀI]` Tutorial không lời theo GDD. Lộc úp một lá vào ô Tay, đẩy nhẹ về phía Nhân. Gõ bàn một cái. Lật.

`[LỰA CHỌN]` (vòng 3)
- "Mày bị sao vậy? Nói gì đi chứ!"
- "(Im lặng, đánh tiếp)"

*(Bàn tay Lộc khựng lại một nhịp, rồi tiếp tục.)*

**Lore khi Nhân đánh lá Ký ức:**
- *Cú đấm sân trường:* "Thằng Tú dồn Nhân vào nhà vệ sinh. Lộc đấm nó gãy mũi. Lộc bảo: tay tao là tay mày."
- *Đôi giày:* "Nhân tặng Lộc đôi giày leo núi. Bà ngoại Lộc từng dặn: đừng bao giờ nhận giày của ai, nhận giày là người ta tiễn mình đi."

**Hết trận:**
- `[NẾU thắng]` *Ô Tay khép lại về phía Nhân. Hai bàn tay Lộc rút khỏi bàn, run rẩy, rồi buông thõng. Một tiếng thở dài qua vệt chỉ.* `won.ch1`
- `[NẾU thua]` *Ô Tay khép lại về phía Lộc. Lộc đặt bàn tay lên mu bàn tay Nhân và giữ ở đó. Rất lâu. Ấm.*

### CẢNH 1.6 — NỘI. BẾP — NGÀY

**NHÂN** 🎙: Mình... ngủ thiếp đi ở bếp sao?

*Nhân giơ tay trái lên. Một chiếc đồng hồ đeo tay cũ, mặt kính nứt.*

**NHÂN** 🎙: Cái đồng hồ này... là của Lộc.

**NHÂN** (V.O.): Cổ tay có một đường khâu chạy vòng quanh.

*RẦM! Từ phía hành lang.*

**NHÂN:** Tiếng gì vậy... từ phía hành lang.

### CẢNH 1.7 — NỘI. HÀNH LANG 5 CỬA — NGÀY

*Một trong năm cánh cửa hé mở. Máu từ trong khe chảy ra, loang trên sàn gỗ. Không phải vũng. Là một vệt kéo dài, như có thứ gì bị lôi vào trong.*

**NHÂN** 🎙: Máu... chảy ra từ căn phòng này.

*Ngay ngưỡng cửa: một đôi giày leo núi màu nâu, dính máu.*

**NHÂN** 🎙 (run): Đôi giày này... mình tặng Lộc hai ngày trước.

*Tiếng bước chân. BÁC SĨ ĐỨC xuất hiện, đóng sập cửa.*

**BÁC SĨ ĐỨC** 🎙: Ai cho cậu ra khỏi phòng?

`[LỰA CHỌN]`
- "Trong đó là gì?!"
- "Lộc đâu? Trả lời tôi!"

**BÁC SĨ ĐỨC:** Về phòng. Đến giờ uống thuốc.

### CẢNH 1.8 — NỘI. PHÒNG KHÁM — TỐI

`[NẾU thua trận 1]` *Trên tường phòng khám có nét bút chì nguệch ngoạc, chữ to xiêu vẹo: TAY TAO LÀ TAY MÀY.*
**NHÂN** (V.O.): Chữ trên tường... là tay mình viết sao?

**BÁC SĨ ĐỨC** 🎙: Thuốc ở trên bàn. Uống đi. Tôi ở ngay ngoài cửa.

`[CHƠI]` Cầm cốc thuốc. `[NẾU thua trận 1]` Lần đầu bấm, tay giật ra, tiếng xương kêu. Phải bấm lại.

*Nếu Nhân đi ra cửa thay vì uống:*
**BÁC SĨ ĐỨC:** Thuốc. Uống. Ngay. / Uống đi. / Tôi không đi đâu cả.

*Nhân uống. Viên thuốc đắng, có vị cháo gạo.*

**BÁC SĨ ĐỨC** 🎙 (dịu): Ngoan. Ngủ đi.

*Ông ngồi xuống ghế cạnh giường. Khi Nhân sắp nhắm mắt, ông thì thầm điều gì đó bằng tiếng Latin. Một câu kinh. Ngực áo ông thấm một đốm máu nhỏ.*

**CHỮ TRÊN MÀN HÌNH:** Nhân lại chìm vào giấc mơ.

---

# CHƯƠNG 2 — CÁI LƯỠI

### CẢNH 2.1 — NỘI. PHÒNG KHÁM — SÁNG

*Nhân tỉnh dậy. Tay trái co duỗi. Ngón tay to hơn ngón tay phải một chút.*

`[NẾU thắng trận 1]`
**NHÂN** (V.O.): Tay mình... cử động được. Như của mình.

`[NẾU thua trận 1]`
**NHÂN** (V.O.): Nó không nghe lời. *(tay trái đang tự gõ lên thành giường, nhịp đều: cộc, cộc cộc, cộc)*

*Bác sĩ Đức không có ở nhà. Trên bàn có bát cháo đã nguội và một mảnh giấy:* "Ăn cái này. Không phải đồ trong bếp. — Đ."

*Cửa phòng Lộc khép hờ. Vệt máu đã được lau, nhưng còn mùi.*

### CẢNH 2.2 — NỘI. PHÒNG LỘC — NGÀY

*Căn phòng ngủ cũ, giấy dán tường hoa bong tróc. Giữa phòng, một chiếc ghế gỗ. Trên ghế là LỘC.*

*Lộc bị buộc vào ghế bằng dây da. Hai cổ tay cụt, quấn băng dày, thấm nâu. Miệng khâu kín bằng chỉ đen, mũi khâu đều tăm tắp. Mắt Lộc mở. Lộc còn sống.*

**NHÂN** 🎙 (lùi lại, va vào tường): Lộc... Lộc! Trời ơi... Lộc!

*Lộc nhìn Nhân. Rồi nhìn xuống cổ tay trái của Nhân, chỗ đồng hồ. Lộc phát ra một tiếng từ cổ họng, không thành chữ.*

`[LỰA CHỌN]`
- "Tao sẽ cởi trói cho mày." → *Dây da khóa bằng ổ khóa đồng. Không có chìa.* **NHÂN:** Chờ tao. Tao tìm cách.
- "Ai làm thế này với mày?" → *Lộc nhắm mắt, lắc đầu thật chậm.*
- "Tay mày... đang ở trên người tao à?" → *Lộc nhìn thẳng vào Nhân. Gật.*

*Lộc bắt đầu gõ cổ tay cụt xuống tay ghế. Cộc. Cộc cộc. Một nhịp có quy luật.*

### CẢNH 2.3 — CÂU ĐỐ: TIẾNG GÕ (câu đố ký hiệu 1/2)

*Trên bức tường cạnh ghế, ai đó đã cào một cái bảng bằng móng tay. 5 hàng, 5 cột chữ cái.*

`[RS#04]` Bảng chữ La-tinh **bỏ J**, không dấu (Lộc gõ không dấu, người chơi tự đọc ra chữ có dấu):
```
     1  2  3  4  5
  1  A  B  C  D  E
  2  F  G  H  I  K
  3  L  M  N  O  P
  4  Q  R  S  T  U
  5  V  W  X  Y  Z
```
Ví dụ: M = 3 gõ, nghỉ, 2 gõ. Y = 5, 4. Nghỉ ngắn giữa hai chữ, đập mạnh một cái giữa hai từ.

`[NẾU thắng trận 1]` *Bảng chữ cái tự hiện lên trong đầu Nhân như một ký ức của Lộc. Mỗi lần Lộc gõ, ô tương ứng sáng lên mờ mờ.*

`[NẾU thua trận 1]` *Tấm thảm che mất bảng. Phải lật thảm. Và tay trái của Nhân tự gõ theo, chen vào giữa nhịp của Lộc, làm sai.*
**NHÂN:** Thôi đi! *(nắm chặt tay trái bằng tay phải)*

`[CHƠI]` Đếm nhịp: số lần gõ đầu là hàng, số lần gõ sau là cột. Lộc gõ ba từ, lặp lại cho đến khi người chơi ghép xong.

> **MY. LUOC. KHOA.**  *(phụ đề khi ghép xong: MY. LƯỢC. KHÓA.)*

**NHÂN:** My... lược... *(nhớ ra)* Cái lược tao tặng My. Chìa khóa ở trong lược à?

*Lộc gật. Rồi Lộc gõ thêm một từ, chậm, rất mạnh, đến mức băng ở cổ tay rỉ máu.*

> **RUONG.**  *(phụ đề: RƯƠNG.)*

**NHÂN:** Rương? Rương gì?

*Lộc nhìn Nhân rất lâu. Rồi quay mặt đi.*

### CẢNH 2.4 — NỘI. PHÒNG KHÁCH — NGÀY

`[CHƠI]` Trên giá treo áo cạnh cửa: chiếc áo khoác của My, vạt áo còn dính bùn đã khô. Trong túi: chiếc **lược gỗ** khắc hoa đào. Một răng lược bằng kim loại, có răng cưa. Đó là chìa khóa.

**NHÂN** (V.O.): Tặng lược là chia lìa. Mẹ mình từng nói thế. Sao mình lại tặng nó...

`[CHƠI]` Lá bài 1 của ngày: dưới đệm ghế bành. Lá bài 2: trong hộp đàn piano.

### CẢNH 2.5 — NỘI. PHÒNG LỘC — CHIỀU

*Nhân quay lại. Lộc đã tháo được một nút dây bằng răng... không, không có răng. Lộc đã cố đến mức chiếc ghế đổ nghiêng.*

*Lộc gõ. Lần này Nhân không cần bảng nữa. Nhân hiểu.*

> **GIẾT TAO.**

**NHÂN** 🎙: Không. Không, Lộc. Tao sẽ đưa mày ra khỏi đây.

*Lộc gõ lại. GIẾT TAO. Lại. GIẾT TAO. Tiếng gõ to dần, tuyệt vọng.*

*Trên giường có một chiếc gối.*

### CẢNH 2.6 — LỰA CHỌN ĐẠO ĐỨC: CÁI GỐI

`[LỰA CHỌN]`
- **"(Cầm gối lên)"** → CẢNH 2.6A `ch2.mercy_loc`
- **"(Bỏ đi)"** → CẢNH 2.6B

**CẢNH 2.6A**

*Nhân cầm gối. Đứng trước Lộc. Lộc nhắm mắt, ngẩng mặt lên, như chờ.*

**NHÂN** 🎙 (khóc): Tao xin lỗi... tao xin lỗi...

`[CHƠI]` Giữ phím. Màn hình tối dần từ mép vào. Tiếng giãy. Tiếng ghế cót két. Tay trái của Nhân (tay Lộc) đè chặt hơn tay phải, như tự biết phải làm gì.

*Thả phím quá sớm: Lộc thở hắt, mắt mở trừng nhìn Nhân, rồi lại nhắm, chờ. Phải giữ lại.*

*Im lặng. Nhân buông gối. Mặt Lộc bình yên. Vệt chỉ trên miệng hơi cong lên.*

**NHÂN** (V.O.): Tay mình... nó giữ chặt hơn mình.

**CẢNH 2.6B**

*Nhân quay đi. Sau lưng, tiếng gõ chậm dần. Không dừng.*

*Tối đó, khi uống thuốc, Nhân nghe tiếng bác sĩ Đức đi vào phòng Lộc. Một lúc. Rồi im. Sáng hôm sau phòng Lộc trống trơn, chỉ còn chiếc ghế. Không ai nói gì.*

`[CHƠI]` Sau lựa chọn: dưới chân ghế có **mảnh áo vá 2** quấn quanh, dính máu khô.

`[HỒI TƯỞNG MẢNH 2]` *Khung hình: một bé gái tập đi trên sân đất, ngã, bò dậy. Tiếng đàn ông cười, giọng Bắc chậm:* "Giỏi lắm, Linh. Lại đây với bố."

### [HỒI TƯỞNG H2] CẢNH 2.7 — NỘI. NHÀ VỆ SINH TRƯỜNG CẤP HAI — 11 NĂM TRƯỚC

*Màu ấm. Tiếng nước nhỏ giọt. NHÂN NHỎ (11 tuổi) bị TÚ (lớp trên) dí đầu xuống bồn rửa.*

**TÚ:** Con trai gì mà khóc như con gái. Khóc nữa đi!

*Cửa bật tung. LỘC NHỎ, to gần bằng Tú, lao vào. Một cú đấm. Tiếng gãy mũi.*

`[CHƠI]` Nhân Nhỏ đi bộ ra bậc thềm sân trường. Lộc Nhỏ ngồi đó, đang quấn giấy vệ sinh quanh nắm tay rách da.

**NHÂN NHỎ:** Mày bị kỷ luật mất.

**LỘC NHỎ:** Kệ. *(giơ nắm tay)* Đau vãi. *(cười)* Từ giờ ai đụng mày, bảo tao.

**NHÂN NHỎ:** Sao mày tốt với tao thế?

**LỘC NHỎ:** Tay tao là tay mày. Thế thôi.

`[NẾU ch2.mercy_loc]` *Câu "Tay tao là tay mày" lặp lại một lần nữa, lần này giọng Lộc lớn, bị bóp nghẹt như nói qua một chiếc gối.*

### CẢNH 2.8 — NỘI. PHÒNG KHÁM — TỐI

*Bác sĩ Đức đặt thuốc. Ông nhìn bàn tay trái của Nhân, rồi nhìn đi chỗ khác.*

**BÁC SĨ ĐỨC:** Đêm nay sẽ khác. Người đêm nay nói nhiều.

**NHÂN:** Ông biết tôi mơ thấy gì?

**BÁC SĨ ĐỨC:** Tôi là bác sĩ. *(ngừng)* Uống đi.

`[NẾU ch2.mercy_loc]` **BÁC SĨ ĐỨC** (không quay lại): Cậu ấy đỡ đau rồi. Cảm ơn cậu. *(ngực áo ông thấm máu, ông ôm ngực bước ra)*

### CẢNH 2.9 — BÀN MỘNG (TRẬN 2)

*Ô TAY và ô LƯỠI mở. Ô Tay đã có sẵn một mũi khâu: về phía Nhân nếu thắng trận 1, về phía đối thủ nếu thua.*

*Đối diện là MY. Váy hát quán bar, tóc xõa che mặt. Miệng My có một vết khâu ngang, nhưng chỉ đã đứt, nên My nói được. Máu nhỏ giọt từ khóe môi xuống bàn mỗi khi My mở miệng.*

*Ghế thứ bảy vẫn trống.*

**MY** 🎙 (vui vẻ, nhanh): Nhân! Nhân ơi! Lâu lắm mới được nói chuyện với cậu. Cậu biết không, ở đây không ai nói chuyện với tớ cả. Lộc thì cậu biết rồi đấy, có bao giờ nói đâu, giờ lại càng không. *(cười)* Đánh bài nhé? Tớ kể chuyện cho mà nghe.

`[TRẬN BÀI]` **Luật riêng: My khai.** Trước mỗi vòng, My nói mình sẽ đánh ô nào.
- Thường là thật: **MY:** "Vòng này tớ đánh vào Lưỡi. Thật đấy, tin tớ đi."
- Khi My có lá **Lời nói dối**, lời khai là sai, nhưng My vẫn nói y như vậy.
- Khi Nhân giữ ô Lưỡi: Nhân nghe được ý định thật (tiếng thì thầm thứ hai, chồng lên lời My).

**Câu My nói ngẫu nhiên giữa các vòng:**
- "Cậu còn nhớ hồi lớp bảy không? À, cậu không nhớ. Cậu chẳng nhớ gì cả. Sướng thật."
- "Tớ giữ bí mật của cả bọn đấy. Ai cũng kể cho tớ. Tớ có kể lại cho ai đâu."
- *(hát)* "Rồng rắn lên mây, có cây lúc lắc, có nhà điểm binh..."
- *(khi thua mũi khâu)* "Ơ kìa. Cậu ác thế."

`[LỰA CHỌN]` (vòng 2)
- "My, đêm đó có chuyện gì?"
  → **MY:** Đêm nào? *(cười)* À, đêm ấy. Có chuyện gì đâu. Linh tự về mà. Tớ đã bảo mọi người thế. Ai cũng tin.
- "Mày bị khâu miệng. Mày có đau không?"
  → **MY:** Đau chứ. Nhưng tớ quen rồi. Tớ ngậm miệng mười năm rồi còn gì.

`[LỰA CHỌN]` (sau khi My nhắc tên Linh)
- **"Linh là ai?"**

*My ngừng hát. Lần đầu tiên trong trận, My im lặng. Ở đầu bàn, chiếc ghế thứ bảy khẽ dịch đi một chút, như có ai vừa ngồi xuống.*

**MY** 🎙 (rất khẽ): Cậu hỏi thật à? *(cười, nhưng run)* Đến cả cái tên mà cậu cũng quên được. Cậu giỏi thật đấy, Nhân.

*My quay lại đánh, hát to hơn, nhanh hơn.*

**Lore khi Nhân đánh lá Ký ức của My:**
- *Bài hát:* "Rồng rắn lên mây, có cây lúc lắc... Thầy thuốc có nhà không?"
- *Câu chuyện:* "Mình đã kể đi kể lại câu chuyện ấy đến mức mình tin là thật. Linh về một mình qua rừng."

**Hết trận:**
- `[NẾU thắng]` `won.ch2`
  **MY** 🎙 (bình tĩnh lạ thường): Được rồi. Cậu thắng. Thế thì cậu nghe cái này. *(nghiêng người qua bàn, thì thầm)* Tớ quay lại. Tớ nghe tiếng gõ. Một, hai, ba... Tớ đếm đến khi hết. Rồi tớ về ngủ.
  *(Mở lore "Sự thật" của My.)*
  *Ô Lưỡi khép lại. My đưa tay lên miệng, như cố giữ cho những câu còn lại không rơi ra.*
- `[NẾU thua]`
  **MY** (cười giòn): Thấy chưa. Lưỡi của tớ vẫn là của tớ. *(hát tiếp, không dừng, kể cả khi màn hình đã tối)* ...hỏi thăm thầy thuốc có nhà hay không...

---

# CHƯƠNG 3 — CON MẮT

### CẢNH 3.1 — NỘI. PHÒNG KHÁM — SÁNG

*Nhân tỉnh. Có vị kim loại trong miệng. Lưỡi nằm khác đi trong khoang miệng, dài hơn một chút.*

`[NẾU thắng trận 2]` **NHÂN** (V.O.): Mình nói được. Giọng vẫn là giọng mình.
`[NẾU thua trận 2]` **NHÂN** (V.O., nhưng âm cuối là giọng My): Mình nói được... *được...* *(Nhân giật mình đưa tay lên miệng.)*

`[CHƠI]` Đọc **tờ Nội quy**. Có một dòng mới ở cuối, bằng **mực đỏ, chữ tròn như chữ trẻ con**:

> *7. Linh hỏi gì thì phải trả lời.*

**NHÂN** (V.O.): Nét chữ này... không phải của ông ta.

> Ghi chú: người chơi không bị bắt làm theo. Nếu ở trận đêm nay Nhân trả lời câu hỏi của "ghế thứ bảy" (xem 3.9), đặt `ch3.answered_linh`.

*Một tiếng sột soạt ở cửa. Một chiếc **khăn tay trắng** được nhét qua khe cửa, gói một mẩu giấy.*

> *Đừng tin ông ta. Đừng tin Ân. Tớ ở trong tường.*
> *Nếu nghe tiếng gọi mà không có khăn trắng thì đừng trả lời.*

**NHÂN** (V.O.): Khăn tay trắng... mình tặng ai cái khăn này nhỉ?

> Ghi chú gameplay: từ hôm nay giấu được thuốc (có ô Lưỡi) — chỉ khi thắng trận 2. Nếu thua trận 2, ô Lưỡi thuộc My: vẫn giấu được, nhưng 50% lưỡi My tự nuốt viên thuốc.

### CẢNH 3.2 — NỘI. PHÒNG MY — NGÀY

*Mở bằng chìa trong lược. Căn phòng đầy đồ hát: micro cũ, váy kim sa treo trên móc, ảnh My trên sân khấu quán bar.*

*Trên bàn trang điểm: một **hộp nhạc** gỗ, nắp có chỗ trống hình con búp bê. Tay quay mất. Trục gai mất.*

*Từ phía hành lang, sau cánh cửa phòng Thiện, vọng ra tiếng My hát. Rõ ràng. Liên tục.*

**MY** (V.O., từ xa, hát): ...rồng rắn lên mây...

`[CHƠI]` Đến gần cửa phòng Thiện: tiếng hát to lên, cửa không nhích dù không khóa. Như có người giữ.

**NHÂN** (V.O.): Hai bài hát... Phải cho cái hộp này hát lại.

**Trong phòng My, một lá thư chưa gửi, đề tên Nhân:**

> *Nhân,*
> *Tớ xin lỗi vì câu tớ nói hồi đó. Tớ đã ghen. Cậu không nhớ cũng tốt. Có khi cậu không nhớ là phần thưởng duy nhất của cả bọn.*
> *My.*

`[HỒI TƯỞNG H4]` CẢNH 3.2B — NỘI. LỚP HỌC — 10 NĂM TRƯỚC
*My Nhỏ đứng ngoài cửa lớp, nhìn qua ô kính. Bên trong, Nhân Nhỏ chia kẹo, đưa cái đầu tiên cho một bé gái tóc ngắn (mặt nhòe). My Nhỏ cắn môi. Chạy vào, kéo tay Nhân Nhỏ ra hành lang, thì thầm vào tai. Âm thanh tắt, chỉ thấy môi:* "Linh bảo mày..." *Nhân Nhỏ quay lại nhìn vào lớp. Ánh mắt đổi khác.*

### CẢNH 3.3 — CÂU ĐỐ: HỘP NHẠC THIẾU ĐỒ

`[CHƠI]` Tìm 3 món:

1. **Tay quay** — trong túi áo blouse của bác sĩ Đức treo sau cửa phòng khám.
   *Trong túi còn có một tấm ảnh nhỏ: một bé gái mặc áo vá, đứng giữa một người đàn ông đeo thánh giá và một người đàn bà đội khăn đồng.*
2. **Trục gai** — rơi vào ống thoát nước dưới bồn rửa bếp. Tay không với tới.
   *Cần **dây kẽm** — trong phòng Lộc, chính sợi dây từng buộc Lộc vào ghế (đã được thay bằng dây da).*
   `[NẾU ch2.mercy_loc]` *Phòng Lộc vẫn còn xác Lộc phủ khăn trên giường. Phải đi ngang qua.*
3. **Con búp bê múa** — nằm trong lòng bàn tay của bức tượng Đức Mẹ ở phòng khách, ngay dưới thánh giá ngược. Đức Mẹ không có mặt.
   *Gỡ búp bê ra thì đầu bức tượng từ từ quay về phía Nhân. Không có gì xảy ra thêm. Lần này.*

`[NẾU thắng trận 2]` *Lưỡi My trong miệng Nhân tự ngân giai điệu khi đến gần món đồ.*
`[NẾU thua trận 2]` *Thỉnh thoảng Nhân tự hát to một câu đồng dao. Ở hành lang có tiếng gọi trong tường đáp lại:* **GIỌNG (giả My):** "Nhân ơi, Nhân ơi, hát tiếp đi..." *(không có khăn trắng → trả lời là `[VI PHẠM R3]`)*

`[CHƠI]` Lắp đủ. Quay. Hộp nhạc phát bài Rồng rắn lên mây, chậm, méo. Ngoài hành lang, tiếng hát trong phòng Thiện ngừng bặt.

*Dưới đáy hộp nhạc: **mảnh áo vá 3**.*

`[HỒI TƯỞNG MẢNH 3]` *Khung hình: một bé gái đứng ở cổng trường, ôm cặp, nhìn đám trẻ chơi. Không ai rủ. Tiếng cười xa.* **GIỌNG TRẺ CON:** "Con ma! Con của bà đồng! Đừng chơi với nó!"

### [HỒI TƯỞNG H3] CẢNH 3.4 — NGOẠI. SÂN TRƯỜNG — MÙA HÈ, 10 NĂM TRƯỚC

*Nắng. Ve kêu. Bảy đứa trẻ. MY NHỎ đang kéo tay một bé gái tóc ngắn, áo vá nhiều mảnh: LINH. Lần đầu thấy Linh. Mặt hơi nhòe, nhưng tiếng cười rất rõ.*

**MY NHỎ:** Mày chưa chơi bao giờ à? Dễ lắm. Mày bám vào áo tao, đứng cuối, làm khúc đuôi.

**LINH:** (gật, cười, ngượng)

**ÂN NHỎ:** Nhân làm thầy thuốc đi!

`[CHƠI]` Nhân Nhỏ đứng đối diện đoàn rồng rắn. Người chơi bấm để "hát" từng câu đối đáp.

**ĐOÀN RỒNG RẮN** (hát): Rồng rắn lên mây, có cây lúc lắc, hỏi thăm thầy thuốc có nhà hay không?
**NHÂN NHỎ:** Thầy thuốc đi chơi!
**ĐOÀN:** Rồng rắn lên mây...
**NHÂN NHỎ:** Thầy thuốc có nhà! Xin khúc đầu!
**ÂN NHỎ** (đứng đầu): Cùng xương cùng xẩu!
**NHÂN NHỎ:** Xin khúc giữa!
**MY NHỎ:** Cùng máu cùng me!
**NHÂN NHỎ:** Xin khúc đuôi!
**CẢ ĐOÀN:** Tha hồ mà đuổi!

`[CHƠI]` Chạy vòng quanh, bắt khúc đuôi. Đoàn lượn tránh. Chỉ có một hướng chạy được, và nó luôn dẫn tới Linh.

*Nhân Nhỏ chộp được vạt áo Linh. Linh ngã xuống cỏ, cười ngặt nghẽo, cười đến chảy nước mắt.*

**LINH:** Bắt được rồi! Bắt được rồi!

*Nhân Nhỏ cũng cười. Đưa tay kéo Linh dậy. Tay Linh nhỏ, nóng, dính cỏ.*

*Nhòe. Tiếng ve kéo dài thành tiếng ù.*

**NHÂN** (V.O., hiện tại, nghẹn): Linh... Mình biết Linh.

### CẢNH 3.5 — NỘI. PHÒNG THIỆN — NGÀY

*Cửa mở. Căn phòng tối, rèm đen. Ảnh treo kín dây phơi ngang phòng. Một phòng tối nhỏ phía trong, đèn đỏ đã tháo.*

*Trên bàn: một **cuộn phim cũ** trong hộp thiếc, nhãn viết tay "10 năm — ĐỪNG MỞ". Bên cạnh là **cuốn sổ nợ**.*

**Sổ nợ (đọc được):**
> *Nợ anh Khoa: 140 triệu. Hạn: tháng 3.*
> *Bên mua liên hệ qua bài đăng tìm người. Họ trả gấp ba nếu trong ảnh có đủ bảy đứa.*
> *Đủ bảy. Đã giao bản in. Giữ lại phim gốc.*

*Một giấy nhắn mới, gói khăn trắng, dán lên cửa phòng tối:*
> *Cuộn phim đó là lý do tất cả chúng ta ở đây. — V.*

`[CHƠI]` Lá bài ngày 3: trên nóc tủ ảnh, và trong hộp đựng ống kính.

### CẢNH 3.6 — LỰA CHỌN ĐẠO ĐỨC: CUỘN PHIM

`[LỰA CHỌN]`
- **"(Đốt cuộn phim trong lò sưởi)"** → `ch3.burned_film`
  *Lửa liếm hộp thiếc. Mùi nhựa cháy. Ảnh trên dây phơi khẽ rung như có gió.*
  **NHÂN** (V.O.): Mình không cần biết. Mình không muốn biết.
- **"(Cất cuộn phim vào túi)"**
  **NHÂN** (V.O.): Nếu mình đã làm gì... mình phải biết.

### CẢNH 3.7 — NỘI. PHÒNG KHÁM — TỐI

**BÁC SĨ ĐỨC** (đặt thuốc): Đêm nay cậu ấy sẽ cho cậu xem ảnh.

`[LỰA CHỌN]` (chỉ mở khi có ô Lưỡi)
- **"(Uống thuốc)"** → CẢNH 3.9
- **"(Giấu thuốc dưới lưỡi)"** → `ch3.hid_pill` → CẢNH 3.8

### CẢNH 3.8 — ĐÊM LÉN 1 — NỘI. DINH THỰ — ĐÊM

*Nhân nhổ viên thuốc vào lòng bàn tay. Đắng. Đầu ong ong. (−1 máu tối đa.)*

*Đèn hành lang đã tắt. Mọi thứ xanh lạnh dưới ánh trăng lọt qua mây mưa.*

`[CHƠI]` Khám phá ban đêm. Tiếng hát ru trên trần. Thỉnh thoảng có một **cái đầu đàn bà** bay qua cuối hành lang, tóc dài, ruột thòng lòng phía sau như đuôi diều, phát sáng mờ. Nó tuần theo đường cố định. Nghe tiếng hát gần thì trốn (gầm giường, tủ áo), giữ phím để nín thở.

*Bị bắt: `[VI PHẠM R5-ĐÊM]` (Phụ lục A).*

**Sự kiện đêm 1:**
- Phòng khách: **bác sĩ Đức** quỳ trước cây thánh giá treo ngược, khóc, cố với lên lật nó lại. Tay ông vừa chạm vào thì ngực áo ông tóe máu. Ông gập người, rút tay về.
  **BÁC SĨ ĐỨC** (thì thầm): Lạy Chúa... con không làm được... bà ấy không cho...
- Bức tượng Đức Mẹ không mặt **há miệng** ra. Trong miệng: **mảnh áo vá 4**.
  `[HỒI TƯỞNG MẢNH 4]` *Khung hình: một bé gái giấu một con mèo con trong vạt áo vá, thì thầm:* "Đừng kêu nhé. Mẹ biết là mẹ đem cúng mất."
- Trong tường hành lang: tiếng gõ nhẹ ba cái. Một chiếc khăn trắng thò ra khỏi khe ván.
  **VY** (thì thầm, từ trong tường): Nhân? Là cậu à? Đừng nói gì. Tớ ổn. Đi ngủ đi, nó sắp quay lại đấy.

*Sáng hôm sau, bác sĩ Đức nhìn Nhân rất lâu.*
**BÁC SĨ ĐỨC:** Cậu ngủ không ngon. *(ngừng)* Đêm nay tôi sẽ ngồi đây đến khi cậu nuốt.
*Ngày hôm sau ngắn: không có sự kiện mới. Tối đó uống thuốc bắt buộc → CẢNH 3.9.*

### CẢNH 3.9 — BÀN MỘNG (TRẬN 3)

*Ô TAY, LƯỠI, MẮT mở.*

*Đối diện là THIỆN. Áo khoác thợ ảnh. Hai hốc mắt trống, trong mỗi hốc là một ống kính máy ảnh, vòng xoay khẩu độ khẽ chuyển mỗi khi Thiện nhìn. Thiện đeo máy ảnh trước ngực.*

**THIỆN** 🎙 (cười, giọng mũi): Ô, Nhân. Mày trông khác quá. Để tao chụp cái. *(tách)* Đẹp. Mày lúc nào lên ảnh cũng đẹp.

`[TRẬN BÀI]` **Luật riêng:**
- Lá **Chụp**: đèn flash lóe trắng xóa. Vòng đó bài trên tay Nhân úp xuống, Nhân đánh mù.
- Thiện dùng năng lực Mắt: xem 3 lá trên đỉnh deck, **xếp lại thứ tự**. Mỗi lần làm thế có tiếng tua phim.
- Mỗi lần lật bài: tiếng màn trập.

**Câu Thiện nói giữa các vòng:**
- "Mày biết cái hay của ảnh không? Ảnh không nói dối. Người thì nói dối."
- "Tao chụp hết. Đám cưới, đám ma, đám đánh nhau. Có tiền là tao chụp."
- *(khi Nhân bị flash)* "Nhắm mắt cũng được. Mày giỏi nhắm mắt lắm mà."

`[LỰA CHỌN]` (vòng 2)
- "Thiện, mày chụp được gì trên núi?"
  → **THIỆN** 🎙: Chụp được bảy đứa. *(cười)* Đếm lại đi, Nhân. Mình đi sáu người cơ mà.
- "Mày bán cái gì cho ông ta?"
  → **THIỆN:** *(ống kính khựng lại)* Tao bán ảnh. Tao là thợ ảnh mà. *(cười, nhỏ hơn)* Nợ thì phải trả, đúng không? Mày hiểu chuyện đó hơn ai hết.

*Giữa trận, chiếc ghế thứ bảy cót két. Một giọng bé gái, rất nhỏ, từ phía ghế trống:*

**LINH** 🎙: Chưa tìm thấy à?

`[LỰA CHỌN]` (chỉ xuất hiện nếu đã đọc luật 7)
- **"(Trả lời) Tìm thấy gì?"** → `ch3.answered_linh`. *Ghế trống im. Một lá **Ký ức: Nhân** lặng lẽ được trộn vào deck của Thiện.*
- **"(Im lặng)"** → *Ghế trống thở dài. Thiện cười khẩy:* "Mày lại giả điếc."

**Lore lá Ký ức của Thiện:**
- *Ảnh trên núi:* "Sáu người đi giữa bão. Phía sau có một đứa bé mặc áo vá nhiều mảnh."
- *Sổ nợ:* "Bên mua trả gấp ba. Họ chỉ hỏi: trong ảnh có đủ bảy đứa không."

**Hết trận:**
- `[NẾU thắng]` `won.ch3`
  *Ống kính ở hai hốc mắt Thiện nứt vỡ. Thiện đưa tay lên mặt.*
  **THIỆN** 🎙 (không cười nữa): Tao bán. Tao biết họ là ai. Tao vẫn bán. *(ngừng)* Mày muốn biết tao chụp được gì đêm đó không? Tráng phim ra mà xem. Nếu mày còn giữ.
  *(Mở lore "Sự thật".)*
- `[NẾU thua]`
  **THIỆN:** *(giơ máy ảnh, chụp Nhân)* Tách. Cái này tao giữ. *(cười)* Lúc nào mày cũng đẹp nhất khi không biết mình đang bị chụp.

---

# CHƯƠNG 4 — ĐÔI CHÂN

### CẢNH 4.1 — NỘI. PHÒNG KHÁM — SÁNG

*Nhân mở mắt. Thế giới nét quá mức, như nhìn qua ống kính. Viền mọi vật hơi nhòe sắc. Có tiếng màn trập rất khẽ mỗi lần chớp mắt.*

`[NẾU thắng trận 3]` **NHÂN** (V.O.): Mắt... thấy rõ hơn bao giờ hết.
`[NẾU thua trận 3]` *Ở góc phòng có một **cái rương gỗ** cũ. Nhân nhìn thẳng vào thì nó biến mất. Liếc đi, nó lại ở đó.* **NHÂN** (V.O.): Không có gì. Không có gì ở đó cả.

`[CHƠI]` **Tờ Nội quy** đã bị sửa. Quy tắc 3 bị gạch một nửa, chữ của bác sĩ Đức viết thêm:

> *~~3. Nghe ai gọi tên từ trong tường, đừng trả lời~~ ...trừ khi có khăn tay trắng.*

**NHÂN** (V.O.): Ông ta biết. Ông ta biết có người trong tường.

### CẢNH 4.2 — CÂU ĐỐ: PHÒNG TỐI THIẾU ĐỒ

*Phòng tối trong phòng Thiện. Khay thuốc khô. Đèn đỏ không có bóng. Vòi nước khô.*

`[NẾU ch3.burned_film]` *Không có phim để tráng. Bỏ qua bước tráng, dùng 4 tấm ảnh cũ treo trên dây phơi (thay vì 6). Nhảy xuống "Đi theo ảnh".*

`[CHƠI]` Tìm 3 món:

1. **Bóng đèn đỏ** — trong cây đèn thờ trên bàn thờ nhỏ đầu hành lang. Tháo ra thì ngọn nến bên cạnh tắt phụt, một tiếng thở dài sau lưng.
2. **Thuốc tráng** — tủ thuốc trong phòng làm việc của bác sĩ Đức. Ba chai giống nhau, nhãn bị bóc. Bấm "Ngửi":
   - Chai 1: *Mùi giấm chua.* **NHÂN** (V.O.): Cái này... Thiện hay kêu là mùi phòng tối. *(đúng)*
   - Chai 2: *Mùi cồn.* (sai)
   - Chai 3: *Mùi formol.* **NHÂN** (V.O.): Mùi... nhà xác. *(sai, và có tiếng gì đó cựa quậy trong tủ)*
3. **Nước** — vòi bếp chỉ chảy ra nước đỏ. Phải hứng nước mưa ở máng xối bậu cửa sổ hành lang tầng hai vào chậu.

`[CHƠI]` Đủ đồ: tráng tự động. Đèn đỏ. Ảnh hiện dần trong khay.

**Đi theo ảnh:** Mỗi tấm ảnh là một góc trong dinh thự, có một món đồ không có ở hiện tại. Đứng đúng góc chụp → món đồ hiện ra.

| Ảnh | Góc | Món đồ hiện ra |
|---|---|---|
| 1 | Chân cầu thang | Một chiếc giày trẻ con. Nhặt được: lá bài ngày 4 |
| 2 | Bếp, nhìn về tủ lạnh | Một quả táo cắn dở trên sàn. (Không nhặt) |
| 3 | Phòng khách, dưới thánh giá | Một bé gái đứng quay lưng. Biến mất khi lại gần. Để lại: lá bài ngày 4 |
| 4 | Hành lang, đinh trên tường | **Chìa khóa phòng Vy** |
| 5–6 | (chỉ khi còn phim) | Ảnh đêm 10 năm trước, xem 4.3 |

`[NẾU thắng trận 3]` *Món đồ cần tìm lóe sáng nhẹ khi vào tầm nhìn.*
`[NẾU thua trận 3]` *Có một **ảnh giả** trong số đó: chỉ đến góc phòng khám, chỗ có cái rương ảo. Mở nó là `[VI PHẠM R4]`.*

### CẢNH 4.3 — HAI TẤM ẢNH CUỐI (chỉ khi còn phim)

*Ảnh 5 hiện dần trong khay: bảy đứa trẻ khoác vai nhau dưới gốc đa ở cổng nhà hoang, chụp hẹn giờ. Đủ bảy, có cả Ân và Linh.* `[RS#01]`

*Ảnh 6: bên trong nhà hoang, chụp từ trên cao, như ai đó đứng trên ghế. Một cái rương gỗ. Một cậu bé đang ngồi trên nắp rương, cười. Bên cạnh, một cậu bé to con đang cài chốt. Ở cửa, một bé gái tóc dài (My) đứng nhìn. Góc ảnh nhòe một cái lưng nhỏ đang chạy (Vy). **Không có Ân.***

**NHÂN** (V.O.): Ân đâu... *(nhớ tiếng đếm)* Ân đang đếm ngoài sân.

*Ảnh hiện rõ mặt cậu bé ngồi trên nắp.*

*Đó là NHÂN.*

### [HỒI TƯỞNG H5] CẢNH 4.3B — NỘI. NHÀ HOANG CUỐI LÀNG — ĐÊM, 10 NĂM TRƯỚC (qua ống ngắm)

*Khung hình tròn của ống ngắm. Mép đen. Tiếng thở của THIỆN NHỎ sát micro.*

*Qua ống ngắm: LỘC NHỎ cúi xuống, cài chốt sắt. NHÂN NHỎ ngồi trên nắp rương, đung đưa chân, cười. Từ trong rương: tiếng gõ.*

**THIỆN NHỎ** (thì thầm, cười khúc khích): Đứng yên... đứng yên...

`[CHƠI]` Nút duy nhất: **Chụp**. Không chụp thì cảnh không qua. Bấm. Tách.

*Cắt sang:*

*NỘI. QUÁN NƯỚC — MỘT NĂM TRƯỚC. THIỆN 21 tuổi, áp điện thoại vào tai, mắt đỏ.*

**THIỆN:** Đủ mặt cả bọn. Có tấm chụp chung ở cổng, có tấm trong nhà. Rõ mặt hết. *(ngừng)* Thằng Ân thì không có trong tấm trong nhà, nó đang đếm. *(ngừng)* Gấp ba nhé. Tôi cần tiền trước tháng ba. *(ngừng lâu)* ...Không, tôi không hỏi các ông mua để làm gì.

*Hết hồi tưởng.*

**NHÂN** 🎙 (lùi khỏi khay ảnh, đập lưng vào tường): Không... không phải. Đứa ngồi trên cái nắp đó... không phải mình. Mình không nhớ. Mình THỀ là mình không nhớ gì hết! Sao nó lại cười... sao mình lại cười... *(thì thầm)* Linh... cậu vẫn ở trong đó à?

### CẢNH 4.4 — NỘI. PHÒNG VY — NGÀY

*Mở bằng chìa. Căn phòng **trống trơn**. Giường phẳng, chưa ai nằm. Không có máu. Không có ghế. Không có ai.*

*Cửa sổ mở hé, mưa hắt vào. Trên gương có một tờ giấy dán bằng băng dính, gói khăn trắng:*

> *Tớ là Vy.*
> *Tớ chưa bị bắt. Hôm bão tớ cắt dây chạy được. Tớ xuống được nửa núi thì quay lại. Lần này tớ không chạy nữa.*
> *Cái họ ghép cho cậu đêm nay không phải chân tớ.*
> *Đừng nói với ông ta tớ ở đâu. Dù ông ta có hứa gì.*

**NHÂN** (V.O.): Vy... Vy còn sống.


### CẢNH 4.5 — NỘI. GÁC XÉP — CHIỀU

*Cửa gác xép, lần đầu tiên, không khóa. Thang gỗ kẽo kẹt. Mùi hương trầm và mùi thịt khô.*

*Gác xép là một điện thờ. Hàng trăm lá bùa vàng dán kín mái. Hình nộm giấy. Một bàn thờ có di ảnh bé gái mặc áo vá, nhưng mặt di ảnh bị khoét thủng.*

*Giữa gác, trên một chiếc ghế mây: **xác một người đàn bà**. Khô quắt, áo bà ba nâu, tay đặt trên gối. **Không có đầu.** Cổ là một vòng da khâu viền chỉ đỏ, miệng vết khâu để hở.*

*Dưới chân xác là một cuốn sách da: **Sách Khâu**.*

**Đọc Sách Khâu (vài trang, chữ viết tay):**
> *Đứa trẻ chết oan không đi được. Ta giữ nó lại. Ta nuôi nó bằng hương, bằng máu, bằng tên của nó.*
> *Nó cần một cái xác. Cái xác phải may từ thịt của chính những kẻ nợ nó. Kẻ nợ nhiều nhất cho cả thân mình.*
> *Thầy thuốc đòi khúc đầu, khúc giữa, khúc đuôi. Tay. Lưỡi. Mắt. Chân. Tim.*
> *Đêm đủ năm khúc, cho nó ăn cháo lú lần cuối. Kẻ kia quên mình là ai. Con ta mở mắt.*
> `[RS#06]` *Một: **Ghép xác.** Thầy thuốc khâu khúc nào vào thân kẻ kia trước đêm ấy.*
> *Hai: **Tranh quyền.** Đêm ấy chúng ngồi bàn canh xác. Ai thắng, khúc ấy nghe lời người ấy.*
> *Ba: **Nhập hồn.** Đêm thứ năm, ai giữ được tim thì giữ được thân.*
> `[RS#05]` *Khúc đuôi không cần thịt. Con ta là chủ cả cái xác. Lấy chân danh con ta, viết bằng máu lên chỉ, tẩm tro hương bàn thờ, khâu quanh gối nó. Một đêm là chân nó thành chân con.*

*Kẹp giữa hai trang: **mảnh áo vá 5**.*

`[HỒI TƯỞNG MẢNH 5]` *Khung hình: một bé gái và một cậu bé ngồi trên mái ngói nhìn sao. Cậu bé chỉ lên trời.* **ÂN NHỎ:** "Ngôi kia là của mày. Ngôi to nhất." **LINH:** "Sao lại của tao?" **ÂN NHỎ:** "Vì tao bảo thế."

### CẢNH 4.6 — NỘI. GÁC XÉP — CHIỀU (tiếp)

*Tiếng thang kẽo kẹt. BÁC SĨ ĐỨC đứng ở miệng gác. Ông không giận. Ông kiệt sức.*

**BÁC SĨ ĐỨC** 🎙: Cậu không nên lên đây.

**NHÂN:** Bà ta là ai?

**BÁC SĨ ĐỨC:** Vợ tôi. *(nhìn cái xác)* Diệp. Mẹ của Linh.

**NHÂN:** Linh là con ông.

**BÁC SĨ ĐỨC:** Là con tôi.

*Ngực áo ông bắt đầu thấm máu. Ông nói nhanh, như chạy đua với nó.*

**BÁC SĨ ĐỨC** 🎙: Nghe tôi. Tôi đã cố cho cậu uống ít thuốc nhất có thể. Mỗi đêm tôi bớt một chút. Bà ấy không biết. *(máu chảy xuống bụng áo)* Đêm nay... đêm nay không phải bạn cậu ngồi ở đó. Đừng để nó thắng.

**NHÂN:** "Nó" là ai?

*Bác sĩ Đức há miệng. Không nói được. Ông gập người ho ra máu.*

### CẢNH 4.7 — LỰA CHỌN ĐẠO ĐỨC: VY Ở ĐÂU

*Bác sĩ Đức ngồi bệt xuống sàn gác, lau máu ở mép.*

**BÁC SĨ ĐỨC:** Có người trong tường nhà tôi. Tôi biết. Bà ấy cũng sắp biết. *(nhìn Nhân)* Nói cho tôi chỗ cô bé ấy trốn. Tôi sẽ đưa cô bé ra trước khi bà ấy tìm thấy. Đổi lại... *(lấy ra một viên thuốc màu khác)* viên này là thuốc thật. Không có cháo lú. Đêm nay cậu sẽ tỉnh táo hơn bao giờ hết.

`[LỰA CHỌN]`
- **"Cô ấy ở trong tường hành lang tầng hai. Sau tấm ván có khăn trắng."** → `ch4.betrayed_vy`
  *Bác sĩ Đức nhắm mắt. Ông gật đầu. Ông không cảm ơn.*
  *Tối đó, từ trong tường vọng ra tiếng ván bị cạy, tiếng Vy hét, tiếng chân chạy. Rồi im.*
  *(Đêm nay Nhân bắt đầu trận với +1 mũi khâu ở ô Chân. Mọi lá Ký ức của Vy trong deck biến thành lá Đau.)*
- **"Tôi không biết."**
  **BÁC SĨ ĐỨC** (nhìn Nhân rất lâu, rồi mỉm cười, lần đầu tiên): Tốt. Cậu biết giữ mồm rồi đấy. *(cất viên thuốc đi)* Tôi cũng không biết.

### CẢNH 4.8 — NỘI. PHÒNG KHÁM — TỐI

`[LỰA CHỌN]` (nếu không ở ngày sau đêm lén)
- **"(Uống thuốc)"** → CẢNH 4.10
- **"(Giấu thuốc)"** → `ch4.hid_pill` → CẢNH 4.9

### CẢNH 4.9 — ĐÊM LÉN 2 — NỘI. DINH THỰ — ĐÊM

*(−1 máu tối đa.) Cái đầu bay nhanh hơn đêm trước. Nó hát to hơn. Thỉnh thoảng nó dừng lại trước cửa phòng khám, đánh hơi.*

**BÀ DIỆP** (cái đầu, hát ru): Ru hời ru hỡi là ru... con ơi về với mẹ...

**Sự kiện đêm 2:**
- `[NẾU KHÔNG ch4.betrayed_vy]` Tường hành lang tầng hai: ba tiếng gõ. Khăn trắng. Một bàn tay nhỏ, đầy vết xước, thò ra khỏi khe ván, mở ra: **mảnh áo vá 6**.
  **VY** (thì thầm): Tớ lấy được trên gác lúc bà ta ngủ... à không, lúc cái đầu đi vắng. Cậu giữ đi. Tớ không biết nó để làm gì, nhưng bà ta sợ nó.
  **NHÂN:** Vy, ra đây với tớ.
  **VY:** Chưa được. *(ngừng)* Nhân. Hồi đó tớ chạy về nhà. Tớ không bảo ai. Tớ chín tuổi, tớ sợ. *(khóc khẽ)* Tớ xin lỗi Linh mười năm rồi mà chẳng ai nghe.
  `[HỒI TƯỞNG MẢNH 6]` *Khung hình: một bé gái đứng trong sân nhà hoang, tay che mắt, đếm. Ở góc hình, một bé gái nhỏ hơn đang chạy ra cổng.* **LINH** (đếm): "...chín, mười! Ai chưa trốn thì..."
- `[NẾU ch4.betrayed_vy]` Tường im. Tấm ván bị cạy bung. Bên trong chỉ có một chiếc khăn trắng dính máu. (Mảnh 6 chuyển sang tay áo xác bà Diệp ở chương 5.)
- Phòng làm việc bác sĩ Đức: ông ngủ gục trên bàn, trước mặt là một bức thư viết dở: *"Gửi cha xứ Phêrô. Con đã phạm tội không thể kể ra. Xin cha đừng đến đây. Nếu sau lễ Giáng sinh không có tin con, xin cha báo cho..."* Câu bỏ dở.

*Sáng hôm sau như 3.8: ngày ngắn, tối uống thuốc bắt buộc → CẢNH 4.10.*

### CẢNH 4.10 — BÀN MỘNG (TRẬN 4)

*Ô TAY, LƯỠI, MẮT, CHÂN mở.*

*Đối diện là một người nhỏ thó. Tóc dài phủ kín mặt. Ngồi co hai chân lên ghế, như trẻ con. Không nói.*

**NHÂN:** Vy?

*Người kia nghiêng đầu.*

`[NẾU ch4.betrayed_vy]` *Nhân bắt đầu với +1 mũi khâu của đối thủ ở ô Chân.*

`[TRẬN BÀI]` **Luật riêng (giai đoạn 1): Đổi chỗ.** Đối thủ dùng năng lực Chân để dời **bài của chính Nhân** sang ô khác sau khi lật.

`[LỰA CHỌN]` (vòng 1)
- "Vy, cậu chạy thoát được rồi mà. Sao lại ở đây?" → *Người kia không trả lời. Đôi chân trên ghế đung đưa.*
- "Cậu không phải Vy." → *Người kia ngừng đung đưa chân.*

**TWIST (giai đoạn 2):** Khi một bên có mũi khâu thứ 2 ở bất kỳ ô nào:

*Đèn tắt phụt. Bóng tối hoàn toàn. Chỉ còn tiếng gõ. Cộc. Cộc. Cộc. Từ dưới bàn.*

### [HỒI TƯỞNG H6] CẢNH 4.10B — NỘI. TRONG RƯƠNG — ĐÊM, 10 NĂM TRƯỚC

*Màn hình gần như đen. Một khe sáng mảnh như sợi chỉ ở mép nắp. Tiếng thở của một bé gái, nhanh, nóng.*

*Bên ngoài, tiếng cười. Tiếng Thiện Nhỏ:* "Đứng yên... đứng yên..." *Tiếng chốt sắt cài. Trên nắp, sức nặng của ai đó ngồi xuống. Gỗ kêu.*

**LINH** (thì thầm, vẫn còn cười): Thôi... cho tớ ra đi... tớ thua rồi...

`[CHƠI]` Nút duy nhất: **GÕ**.

*Mỗi lần người chơi gõ:*
- *Lần 1–3: tiếng cười bên ngoài to lên.*
- *Lần 4–8: tiếng cười nhỏ dần. Sức nặng trên nắp đứng dậy. Tiếng chân đi xa.*
- *Lần 9+: im lặng. Rồi tiếng một bước chân quay lại. Đứng ngoài rương. Rất lâu. Có tiếng thở của một bé gái khác (My). `[RS#17]` Tiếng kim loại khẽ cạch: một bàn tay chạm vào chốt sắt, kéo được nửa chừng. Ngoài ngõ có tiếng người lớn gọi. Bàn tay buông ra. Người chơi gõ bao nhiêu cũng được. Bước chân kia không đi, cũng không mở lại.*

*Cảnh chỉ kết thúc khi người chơi **thôi không gõ nữa** trong 10 giây.*

*Khi đó, bước chân ngoài kia rời đi. Khe sáng ở mép nắp tắt.*

**LINH** (rất khẽ, thở yếu): ...chưa tìm thấy à...

*Đèn Bàn Mộng bật lại.*

### CẢNH 4.10C — BÀN MỘNG (tiếp)

*Người đối diện đã ngẩng mặt. Tóc vén sang hai bên. Đó là mặt một bé gái 12 tuổi. Da xanh tái, môi tím, móng tay bật hết. Áo vá trăm mảnh. **LINH.*** `[RS#12]` *Nhưng mắt đen kịt, và ở khóe miệng vướng một sợi chỉ đỏ, đúng loại chỉ khâu cổ cái xác trên gác. Đây là **bản luyện**, không phải Linh thật.*

*Dưới khăn trải bàn, một bàn tay nhỏ (Linh thật) kéo nhẹ ống quần Nhân một lần, rồi rụt vào.*

*Đôi chân đang đung đưa dưới ghế, nhỏ, đen sạm, khâu ở đầu gối.*

**NHÂN** 🎙 (lắp bắp): Linh...

*Linh không nói. Linh lấy từ dưới khăn trải bàn ra một xấp bài mới và trộn vào deck. Mặt sau mỗi lá là hình một chiếc rương.*

`[TRẬN BÀI]` **Luật riêng (giai đoạn 2):** Deck đối thủ có các lá **Ký ức: Nhân**. Mỗi lá Linh đánh ra mở một mảnh âm thanh của đêm đó, nghe từ trong rương:
- *"Tiếng gỗ."* — Tiếng nắp rương đóng.
- *"Tiếng cười."* — Thiện Nhỏ khúc khích.
- *"Tiếng chốt."* — Lộc Nhỏ: "Thế này được chưa, Nhân?"
- *"Sức nặng."* — Giọng Nhân Nhỏ: "Cho chết. Ai bảo nói xấu tao."
- *"Đếm."* — My Nhỏ đứng ngoài, thì thầm: "Một... hai... ba..."

`[NẾU ch3.answered_linh]` *Linh có thêm 1 lá Ký ức: Nhân từ đầu giai đoạn 2.*

**Hết trận:** (Linh không nói gì ngoài một câu)
- `[NẾU thắng]` `won.ch4`
  *Linh đặt lá bài cuối xuống, không lật. Nhìn Nhân.*
  **LINH** 🎙: Chưa tìm thấy à?
  *Linh trèo xuống ghế, chui vào dưới gầm bàn. Biến mất.*
- `[NẾU thua]`
  *Linh mỉm cười. Lần đầu. Linh đứng dậy trên đôi chân mới, đi một vòng quanh bàn, đi rất vững, rồi đứng sau lưng Nhân. Bàn tay lạnh đặt lên vai Nhân.*
  **LINH** 🎙 (sát tai): Chưa tìm thấy à?

---

# CHƯƠNG 5 — TRÁI TIM

### CẢNH 5.1 — NỘI. PHÒNG KHÁM — SÁNG

*Nhân đứng dậy. Đôi chân nhẹ bẫng, bước ngắn hơn. Nhìn xuống: hai bàn chân nhỏ như chân trẻ con, đen sạm, khâu ở đầu gối vào ống chân Nhân.*

`[NẾU thắng trận 4]` **NHÂN** (V.O.): Nó nghe lời mình. Nhưng nó... nhỏ quá.
`[NẾU thua trận 4]` *Nhân không tỉnh ở phòng khám. Nhân tỉnh ở chân cầu thang lên gác xép, đang đứng, tay đặt lên tay vịn.* **NHÂN** (V.O.): Mình... đi đến đây từ lúc nào?

*Trên ngực trái: một đường khâu mới, dài, cong theo xương sườn. Khâu dính bên ngoài da là chiếc **đồng hồ bỏ túi** bằng bạc, nắp mở. Kim giây nhảy theo nhịp tim. Thình. Tách. Thình. Tách.*

**NHÂN** 🎙: Đồng hồ của Ân... mình tặng Ân cái này.

`[CHƠI]` **Tờ Nội quy**: quy tắc 5 bị gạch bằng nét bút run:

> *~~5. Không lên gác xép.~~ Lên gác đi. Đêm nay.*

`[NẾU KHÔNG ch4.betrayed_vy]` *Một giấy nhắn gói khăn trắng dưới cửa:*
> *Phòng Ân không có cửa. Tớ nghe tiếng anh ấy đi lại sau tường phòng khách. Đi chân trần. Xà beng ở kho dưới gầm cầu thang. Cửa kho bé lắm, chắc tớ chui không lọt. — V.*

### CẢNH 5.2 — CÂU ĐỐ: RẮC TRO

`[CHƠI]` Mở Sách Khâu (đã chép lại ở menu nhật ký): *"Kẻ hiến tim đi lại không cần chân. Rắc tro mà theo."*

**1. Tro.** Bếp lò lạnh ngắt. Phải đốt một thứ. `[LỰA CHỌN]`
- **"(Đốt ảnh của Thiện)"** → *Ảnh cong lại trong lửa. Mặt bảy đứa trẻ cháy trước.*
- **"(Đốt thư của My)"** → *Chữ "Tớ xin lỗi" là chữ cháy sau cùng.*
- **"(Đốt một lá bài trong deck)"** → *Người chơi chọn lá. Lá đó mất vĩnh viễn.*
- `[NẾU ch2.mercy_loc]` **"(Đốt cái gối)"** → *Không có gì xảy ra. Chỉ có mùi lông vũ cháy.*

**2. Chổi lông** — trong phòng Lộc, dựng sau cửa.

**3. Rắc.** Rắc tro dọc hành lang tầng một và phòng khách. Đi một vòng quanh nhà (người chơi đi qua bếp, phòng khám, quay lại).

*Quay lại: trên lớp tro có **dấu chân trần**, của người lớn, đi thẳng qua phòng khách và biến mất vào chân bức tường dưới cây thánh giá ngược. Bức tường gõ vào nghe rỗng.*

**4. Xà beng** — trong kho dưới gầm cầu thang. Cửa kho cao chưa tới thắt lưng.
`[CHƠI]` Chỉ chui vào được nhờ đôi chân nhỏ. *Bên trong kho tối, chật. Cảm giác như đang ở trong rương. Tiếng gõ rất khẽ từ đâu đó.* Lấy xà beng, chui ra.

`[NẾU ch4.betrayed_vy]` *Không có giấy nhắn. Phải tự tìm xà beng, và tro chỉ đủ rắc một lần. Rắc sai chỗ thì phải đốt thêm một thứ khác.*

### CẢNH 5.3 — NỘI. PHÒNG ÂN (SAU BỨC TƯỜNG) — NGÀY

*Cạy tường. Bụi vữa. Sau lớp gạch là một căn phòng hẹp, không cửa sổ, không cửa ra vào.*

*Tường dán kín ảnh Linh. Linh 6 tuổi, 8 tuổi, 11 tuổi. Ảnh chụp lén, ảnh cắt từ ảnh lớp. Một chiếc giường đơn gọn gàng. Trên bàn: chồng thư cao gần bằng gang tay, buộc dây đỏ, đề "Gửi Linh".*

*Không có Ân. Chỉ có một vệt dấu chân trần trên sàn, đi từ giường tới bàn, từ bàn tới giường. Đi mãi.*

**Thư (đọc được vài lá):**
> *Năm thứ nhất. Hôm nay tao lại ra nhà hoang. Tao đếm đến một trăm. Mày vẫn không ra.*
> *Năm thứ tư. Bọn nó bảo mày về trước. Tao không tin. Nhưng tao vẫn chơi với bọn nó. Tao hèn.*
> *Năm thứ chín. Có người đến tìm tao. Ông ấy cho tao xem ảnh. Tấm trong nhà không có tao. Ông ấy bảo vì thế mới tin được tao. Tao nôn ba ngày.* `[RS#01]`
> *Năm thứ mười.*
> *Linh, mày không cần tha thứ cho bọn tao. Tao chỉ muốn mày được lớn lên. Tao đưa mày tim tao. Mày đi chậm thôi, đừng ngã.*
> ~~*Có khi mày chỉ muốn được tìm thấy thôi.*~~ `[RS#17]` *(dòng bị gạch mạnh, mực loang)*

*Kẹp giữa các lá thư: **mảnh áo vá 7** và một tấm ảnh: bảy đứa trẻ dưới gốc cây đa, khoác vai nhau.*

`[HỒI TƯỞNG MẢNH 7]` *Khung hình: sân nhà hoang, tối. Sáu đứa trẻ đứng thành vòng. Linh đứng ngoài, ôm cặp. Ân Nhỏ quay lại, vẫy tay.* **ÂN NHỎ:** "Linh! Chơi trốn tìm không? Mày trốn, tao tìm." **LINH** (sáng bừng mặt): "Thật á? Cho tao chơi á?"

### [HỒI TƯỞNG H7] CẢNH 5.4 — NGOẠI/NỘI. NHÀ HOANG CUỐI LÀNG — ĐÊM, 10 NĂM TRƯỚC (góc nhìn Ân)

*ÂN NHỎ úp mặt vào gốc cây trong sân, hai tay che mắt.*

**ÂN NHỎ** (đếm to): ...chín mươi tám, chín mươi chín, một trăm! Tao đi tìm đây!

`[CHƠI]` Đi trong nhà hoang. Tối. Đèn pin nhỏ. Gọi được (nút "Gọi").

**ÂN NHỎ:** Nhân ơi! My ơi! ...Linh ơi! Ra đi, tao thua rồi!

*Các phòng trống. Tiếng gió. Có một căn phòng có **cái rương gỗ**, chốt sắt cài. Đèn pin lướt qua. Người chơi không tương tác được với nó: không có nút. Có thể đứng trước nó bao lâu cũng được. Không có tiếng gõ. Đã quá muộn.*

**ÂN NHỎ** (giọng nhỏ dần, khản): Linh ơi... ra đi mà...

*Trời rạng. Cổng nhà hoang. Năm đứa trẻ đứng đó, mặt trắng bệch. Nhân Nhỏ đứng sau cùng, nhìn xuống đất.*

**MY NHỎ:** Linh về trước rồi. Nó bảo nó buồn ngủ.

**ÂN NHỎ:** Thật không?

**MY NHỎ:** Thật.

*Ân Nhỏ nhìn từng đứa. Không ai nhìn lại.*

### CẢNH 5.5 — NỘI. PHÒNG KHÁM — TỐI

*Bác sĩ Đức tự tay mang thuốc vào. Ông đặt nó vào lòng bàn tay Nhân, gập ngón tay Nhân lại.*

**BÁC SĨ ĐỨC** 🎙 (thì thầm): Viên này là đường. Uống đi, cho bà ấy thấy. Rồi lên gác. *(ngừng)* Tìm cái thân. Lật úp nó. Rắc tro vào cổ. Như trong sách.

**NHÂN:** Sao ông không tự làm?

**BÁC SĨ ĐỨC** (vạch cổ áo: dưới da ngực có một khối cộm hình chữ nhật, quanh đó là những vết khâu cũ chồng chất): Tôi chạm vào bà ấy là cái này giết tôi. Cậu thì không có bùa. Cậu chỉ có nợ.

### CẢNH 5.6 — ĐÊM LÉN CUỐI: DIỆT MA LAI (bắt buộc)

*Đồng hồ điểm 9 tiếng. Cái đầu bay ra khỏi gác xép, ruột thòng lòng, phát sáng xanh. Nó hát. Lần này nó gọi tên.*

**BÀ DIỆP** (cái đầu, hát): Nhân ơi... Nhân à... cháo lú mẹ nấu ngon không con...

`[CHƠI]` Màn lẻn. Cái đầu tuần qua tầng một rồi tầng hai theo vòng. Người chơi phải:
1. Lấy **tro** (phần còn lại từ 5.2, hoặc lò sưởi phòng khách, hoặc tro bàn thờ — lấy tro bàn thờ thì cái đầu nghe thấy, quay lại ngay).
2. Lên **gác xép** khi cái đầu ở tầng một.
3. **Lật úp** cái xác không đầu (giữ phím, xác nặng, kêu răng rắc).
   `[NẾU ch4.betrayed_vy]` *Trong tay áo bà ba của xác: **mảnh áo vá 6**, cuộn tròn, dính máu Vy.*
4. **Rắc tro** vào lỗ cổ.

*Nếu cái đầu bắt gặp: `[VI PHẠM R5-ĐÊM]`. Bị lôi về giường, −1 máu tối đa, cái đầu quay về gác chờ, thử lại.*

*Hoàn thành:*

*Ngoài hành lang, một tiếng thét dài không phải của người. Cái đầu lao về gác, đâm vào cái cổ đầy tro, không gắn được. Nó lăn trên sàn gỗ, miệng ngậm kim chỉ, mắt trợn ngược nhìn Nhân.*

**BÀ DIỆP** (cái đầu, khò khè): Con tao... mày lại nhốt con tao...

*Cái đầu khô lại như quả bầu phơi. Im.*

*Dưới nhà, tiếng bác sĩ Đức ngã quỵ. Rồi tiếng ông khóc. Lần này không có máu.*

Hết màn: đặt `ch5.malai_dead` `[RS#07]`.

### CẢNH 5.7 — NỘI. PHÒNG KHÁM — ĐÊM

*Bác sĩ Đức ngồi bên giường Nhân. Áo phanh ngực. Khối bùa dưới da đã đen lại như than. Ông dùng dao mổ rạch, rút ra một lá bùa vàng gấp tư, đặt lên bàn. Ông không băng vết thương.*

**BÁC SĨ ĐỨC** 🎙 (bình thản, lần đầu tiên): Mười năm trước con gái tôi đi chơi với các cậu. Nó vui lắm. Lần đầu có bạn rủ.

*Ông kể. (Đoạn này là văn bản chạy, có lồng tiếng câu đầu và câu cuối.)*

> *Một tháng sau Diệp tìm thấy con trong rương, ở căn nhà hoang. Trước cả công an. Bà không báo ai. Bà đem con về.*
> *Bà ướp con. Bà luyện con. Bà bảo tôi: hồn nó oan, nó không đi được, mình phải cho nó một cái xác.*
> *Rồi bà chết. Nhưng bà không đi.*
> *Một năm trước, có người đăng bán ảnh. Tôi mua. Trong ảnh có đủ mặt.*

**BÁC SĨ ĐỨC** 🎙: Tôi là bác sĩ. Tôi đã thề không làm hại ai. *(nhìn hai bàn tay mình)* Tôi đã cắt tay một đứa trẻ hai mươi hai tuổi và khâu vào một đứa khác.

`[LỰA CHỌN]`
- **"Tôi đã giết con ông?"**
  → **BÁC SĨ ĐỨC** 🎙: Cậu ngồi lên nắp. *(ngừng)* Những đứa khác để cậu ngồi.
- **"Ông đã giết bạn tôi."**
  → **BÁC SĨ ĐỨC:** Phải. *(đặt cây thánh giá nhỏ lên giường Nhân)* Tôi không xin Chúa tha cho tôi. Tôi cũng không xin Chúa tha cho cậu. Tôi không có quyền đó.

*Ông đứng dậy, đi ra cửa. Dừng lại.*

**BÁC SĨ ĐỨC:** Đêm nay không có thuốc. Không cần nữa. Cậu sẽ nhớ hết. *(cửa đóng)*

### [HỒI TƯỞNG H8] CẢNH 5.8 — NỘI. NHÀ HOANG CUỐI LÀNG — ĐÊM, 10 NĂM TRƯỚC (góc nhìn Nhân)

*Không có màu ấm. Màu xám lạnh. Không nhòe. Rõ đến đau mắt.*

`[RS#16]` *Góc màn hình, chữ mờ suốt cảnh:* **Bạn đang nhớ, không phải quyết định.** *Khung lựa chọn nứt như kính vỡ. Người chơi được chống lại hai lần (chọn "Gọi Ân", hoặc thả phím ngồi): mỗi lần màn hình giật, ký ức tua lại đúng như đã xảy ra.*

*Ngoài sân, tiếng Ân Nhỏ đếm:* "...mười hai, mười ba..."

*NHÂN NHỎ đứng trong một căn phòng tối. MY NHỎ chạy vào, kéo tay áo.*

**MY NHỎ** (thì thầm): Nhân. Linh bảo mày là đồ con hoang. Nó bảo bố mày bỏ mày vì mày xấu tính. Nó nói với cả lớp.

**NHÂN NHỎ:** ...Thật à?

**MY NHỎ:** Thật. Tao nghe tận tai.

*My Nhỏ chạy đi trốn. Nhân Nhỏ đứng một mình. Góc phòng có cái rương gỗ.*

`[CHƠI]` Nhân Nhỏ đi được. Mở rương (nút "Mở" — lần này có). Trong rương: LINH, co người, mặt sáng bừng vì được chơi. Linh đưa ngón tay lên môi.

**LINH** (thì thầm): Suỵt! Đừng nói với Ân nhé.

`[LỰA CHỌN]`
- **"Đóng nắp"**
- **"Gọi Ân"**

*Bất kể chọn gì: chữ "Gọi Ân" méo đi, từng chữ cái bị thay, thành "Đóng nắp". Có tiếng My hát rất khẽ. Nắp rương đóng.*

*LỘC NHỎ và THIỆN NHỎ bước vào.*

**LỘC NHỎ:** Mày làm gì đấy?

**NHÂN NHỎ** 🎙 (giọng của chính Nhân, nhưng con nít): Nhốt nó. Cho chừa. Mày cài chốt đi.

**LỘC NHỎ:** ...Thật à?

**NHÂN NHỎ:** Tay mày là tay tao mà.

*Lộc Nhỏ cài chốt. Thiện Nhỏ khúc khích, giơ máy ảnh, trèo lên ghế.*

`[LỰA CHỌN]`
- **"Ngồi lên"**
- **"Bỏ đi"**

*Bất kể chọn gì: Nhân Nhỏ ngồi lên nắp.*

`[CHƠI]` Giữ phím **NGỒI**. Dưới mông: tiếng gõ. Cộc. Cộc. Tiếng Linh: "Thôi, cho tớ ra đi, tớ thua rồi..."

*Thả phím ra: bàn tay to của Lộc Nhỏ đè lên vai Nhân Nhỏ, ấn xuống.*
**LỘC NHỎ:** Ngồi yên. Mày bảo thế mà.

*Thả lần nữa: Thiện Nhỏ:* "Đứng yên... đứng yên..." *Tách.*

*Thả lần ba: không có ai ấn nữa. Nhân Nhỏ tự ngồi xuống. Nhân Nhỏ cười. Không phải người chơi bắt cười. Nhân Nhỏ tự cười.*

*Tiếng gõ thưa dần. Bọn trẻ đứng dậy, bỏ về. Nhân Nhỏ đi sau cùng. Ở cửa, Nhân Nhỏ quay lại nhìn cái rương.*

**NHÂN NHỎ** (thì thầm): Mai tao thả.

*Cắt.*

*NỘI. NHÀ NHÂN — MỘT TUẦN SAU. Nhân Nhỏ nằm sốt, khăn trên trán. Mẹ ngồi cạnh, đút cháo.*

**MẸ NHÂN:** Ăn đi con. Gạo bà Diệp cho đấy, bà cúng rồi. Ăn rồi quên hết, khỏi. `[RS#13]`

*Ở cửa, một bóng đàn bà áo bà ba nâu đứng nhìn vào. Mép nồi cháo còn dính tro hương.*

*Nhân Nhỏ ăn. Mắt nhắm lại.*

*Đen.*

**NHÂN** 🎙 (hiện tại, V.O., rất bình tĩnh, như người đã chết): Mình không thả.

*Đặt `ch5.saw_h8`.* `[RS#08]` `[NẾU fragments == 7]` → sang **E4** thay cho 5.9.

### CẢNH 5.9 — BÀN MỘNG (TRẬN CUỐI)

*Đủ năm ô mở. Khay pháp y đầy đủ.*

*Lần này mọi chiếc ghế đều có người. LỘC ở ghế bên trái, tay cụt đặt trên đùi. MY bên phải, miệng khâu kín lại. THIỆN, hốc mắt trống. Ghế của VY trống `[NẾU KHÔNG ch4.betrayed_vy]` hoặc có một chiếc khăn trắng dính máu đặt trên đó `[NẾU ch4.betrayed_vy]`. Ghế thứ bảy vẫn trống.*

*Đối diện Nhân: **ÂN**. Thấy rõ mặt. Áo leo núi. Ngực trái áo thủng một lỗ tròn, sạch, không máu. Ân mỉm cười.*

**ÂN** 🎙: Mày nhớ ra rồi à.

**NHÂN:** ...Nhớ rồi.

**ÂN:** Tốt. Tao không muốn đánh với một thằng không biết mình nợ gì.

*Ân bắt đầu ô Tim với +1 mũi khâu cho mỗi trận Nhân đã thua.*

`[TRẬN BÀI]` **Luật riêng (giai đoạn 1):**
- Ân có +1 Nhịp tim mỗi vòng (ô Tim). Tiếng đồng hồ bỏ túi trên ngực Nhân đập theo nhịp **của Ân**.
- Lá **Hiến**: Ân hy sinh 1 mũi khâu của mình, chuyển nó sang ghế thứ bảy. Ghế thứ bảy giữ mũi đó cho giai đoạn 2.

**Câu Ân nói giữa các vòng:**
- "Tao rủ cả bọn lên đây. Tao biết hết. Tao vẫn rủ."
- "Mày biết tao ghét nhất cái gì không? Là tao không ghét được mày. Mười năm chơi với mày, tao thương mày thật."
- "Mỗi tháng tao lên nhà hoang một lần. Tao đếm đến một trăm. Mười năm. Một trăm hai mươi lần."

`[LỰA CHỌN]` (vòng 2)
- **"Mày hiến tim cho nó. Mày điên à?"**
  → **ÂN:** Tao làm "ma" mà. Ma tìm không thấy thì phải trả cái gì đó chứ.
- **"Tao xin lỗi."**
  → **ÂN** (ngừng, rồi cười buồn): Đừng xin tao. Tao có phải người ở trong rương đâu.

**TWIST (giai đoạn 2):** Khi Nhân chiếm được ô thứ hai:

*Ân đứng dậy. Kéo ghế lùi ra. Nhìn về chiếc ghế thứ bảy.*

**ÂN** 🎙: Đến lượt mày, Linh. *(quay sang Nhân)* Mày đấu với nó đi. Nợ của mày, không phải của tao.

*Ân đi ra đứng sau ghế thứ bảy, đặt tay lên lưng ghế như anh trai đứng sau em gái. LINH ngồi vào ghế của Ân. Lần này mặt Linh rõ, không nhòe. Một bé gái bình thường. Chỉ có đôi mắt là đen kịt.* `[RS#12]` *Sợi chỉ đỏ ở khóe miệng không còn (bà Diệp đã chết). Trước lá đầu tiên, nó do dự rất lâu.*

`[TRẬN BÀI]` **Giai đoạn 2:** Giữ nguyên bàn. Linh nhận mọi mũi khâu Ân đang có, cộng thêm các mũi đã "Hiến". Deck của Linh đầy lá **Ký ức: Nhân**.

**Thoại Linh theo flag** (Linh nói đúng câu duy nhất của mình, nhưng chữ phụ đề khác nhau):

| Flag | Linh (khi đánh lá đầu tiên) |
|---|---|
| `ch2.mercy_loc` | *(phụ đề)* "Mày lại giữ chặt một lần nữa." *(giọng Linh vẫn chỉ nói:)* "Chưa tìm thấy à?" |
| `ch3.burned_film` | "Mày lại giấu nó đi." / "Chưa tìm thấy à?" |
| `ch4.betrayed_vy` | "Mày lại bỏ một đứa lại." / "Chưa tìm thấy à?" |
| không có flag nào | "Chưa tìm thấy à?" |

*Giọng Linh luôn chỉ nói "Chưa tìm thấy à?". Phụ đề viết câu Linh đang nghĩ.*

→ Hết trận: sang **ENDING** (mục tiếp theo).

---

# ENDING

## E1 — GOOD: "SỐNG SÓT" `[RS#14]`

**Điều kiện:** thắng cả 5 trận, không thua trận nào.

### CẢNH E1.1 — BÀN MỘNG

*Mũi khâu thứ ba cuối cùng hiện lên. Linh nhìn xuống bàn rất lâu. Rồi Linh đặt toàn bộ bài trên tay xuống, úp.*

*Ân bước tới, đặt tay lên vai Linh.*

**ÂN** 🎙: Thôi. Đủ rồi.

*Linh nhìn Nhân.*

**LINH** 🎙: Chưa tìm thấy à?

**NHÂN** 🎙: ...Chưa. Tao xin lỗi. Tao chưa.

*Linh gật đầu, như đã quen với câu trả lời đó. Linh và Ân đứng dậy. Lộc, My, Thiện cũng đứng dậy. Từng người một bước ra khỏi vùng sáng của bàn, vào bóng tối. Không ai quay lại.*

*Đồng hồ bỏ túi trên ngực Nhân đổi nhịp. Bây giờ nó chạy theo nhịp của Nhân.*

### CẢNH E1.2 — NGOẠI. DINH THỰ — RẠNG SÁNG

*Nhân tỉnh dậy trên giường. Mùi khói. Qua cửa sổ: gác xép đang cháy. Bác sĩ Đức đứng dưới sân, dưới mưa, nhìn lửa, tay cầm cây thánh giá đã lật xuôi.*

**BÁC SĨ ĐỨC** (không quay lại): Đi đi. Xuống núi. Đừng ngoảnh lại.

`[NẾU KHÔNG ch4.betrayed_vy]`
*Một bóng nhỏ chạy ra từ cửa hông. VY. Gầy rộc, môi nứt, quấn chăn. Vy nắm tay Nhân. Nhìn xuống đôi chân nhỏ của Nhân. Không nói gì về nó.*
**VY** 🎙: Đường này. Tớ chạy hai lần rồi. Lần này mình đi cùng.
`[CHƠI]` Đi theo Vy xuống đường mòn ngập sương. Mặt trời lên.

`[NẾU ch4.betrayed_vy]`
*Không có ai. Nhân đi một mình. Đôi chân nhỏ tự rẽ đúng đường mòn, như đã đi lối này rất nhiều lần.*
`[CHƠI]` Đi xuống núi một mình. Mưa xóa dấu chân ngay sau lưng.

### CẢNH E1.3 — NỘI. ĐỒN CÔNG AN THỊ TRẤN — NGÀY

*Nhân ngồi trên ghế nhựa, mặc áo bệnh viện. Một chiến sĩ công an trẻ ghi chép.*

**CÔNG AN:** Anh nói... ở nhà hoang cuối làng có gì?

**NHÂN** 🎙: Có một cái rương. Mười năm trước. *(ngừng)* Tôi đóng nắp.

### CẢNH E1.4 — NGOẠI. CỬA HÀNG TIỆN LỢI — CHIỀU, MỘT THÁNG SAU

*Nhân đi qua một sạp vé số. Dãy số Ân mua suốt mười năm vẫn dán trên kính. Nhân bước tiếp.*

*Đôi chân dừng lại. Không chịu đi.*

*Nhân nhìn xuống chân mình. Rồi nhìn thùng phiếu. Rồi nhìn vào kính cửa hàng. Trong kính, phía sau lưng Nhân, không có ai.*

**CHỮ TRÊN MÀN HÌNH:** Không ai biết ván trốn tìm đã kết thúc chưa.

---

## E2 — BAD: "THẢI GHÉP"

**Điều kiện:** thắng trận cuối, nhưng từng thua ít nhất một trận ở chương 1–4.

### CẢNH E2.1 — NGOẠI. ĐƯỜNG MÒN — ĐÊM BÃO

*Như E1.2, nhưng không có ai. Không có Vy, không có bác sĩ Đức. Nhân chạy ra khỏi dinh thự, vào mưa bão.*

`[CHƠI]` Chạy xuống núi. Mỗi bộ phận đã thua bắt đầu chống lại:
- *(thua Tay)* Tay trái bám vào thân cây, không chịu buông.
- *(thua Lưỡi)* Nhân hét lên, nhưng tiếng hát của My bật ra: "...hỏi thăm thầy thuốc có nhà hay không..."
- *(thua Mắt)* Đường mòn rẽ hai ngả, cả hai đều có rương ở cuối.
- *(thua Chân)* Đôi chân nhỏ quay ngược. Bước lên dốc, không xuống.

*Bất kể người chơi đi đâu, cơ thể quay đầu. Dinh thự hiện ra qua màn sương.*

### CẢNH E2.2 — NGOẠI. CỬA DINH THỰ — ĐÊM

*Tay Nhân tự giơ lên gõ cửa.*

*Cộc. Cộc cộc. Cộc.* *(đúng nhịp tiếng gõ trong rương)*

*Cửa mở. Không phải bác sĩ Đức. Một bé gái mặc áo vá đứng đó, chân trần, cầm một viên thuốc trong lòng bàn tay.*

**LINH** 🎙: Chưa tìm thấy à?

*Nhân há miệng. Nhân nuốt viên thuốc.*

**CHỮ TRÊN MÀN HÌNH:** Thải Ghép.

---

## E3 — BAD: "MƯỢN XÁC"

**Điều kiện:** thua trận cuối.

### CẢNH E3.1 — NỘI. PHÒNG KHÁM — ?

*Màn đen. Rất lâu. Tiếng đồng hồ bỏ túi.*

*Mắt mở. Trần nhà gỗ phòng khám. Góc nhìn thứ nhất, nhưng thấp hơn, và chậm hơn, như đang học cách nhìn.*

*Phụ đề từ giờ là **chữ viết tay trẻ con**.*

*Bác sĩ Đức gục bên giường, nắm tay "Nhân", khóc.*

**BÁC SĨ ĐỨC** 🎙: Con về rồi. Con về rồi...

*"Nhân" mở miệng. Giọng là giọng Nhân. Câu là câu của Linh.*

**"NHÂN"** 🎙 (giọng Nhân, ngữ điệu bé gái): Tìm thấy con rồi à, bố?

*Ở góc phòng, trong gương, hình phản chiếu của Nhân đứng yên, đập tay vào mặt kính, không phát ra tiếng.*

**CHỮ TRÊN MÀN HÌNH (chữ trẻ con):** Đến lượt mày trốn.

---

## E4 — SECRET: "MỞ RƯƠNG"

**Điều kiện:** đủ **7 mảnh áo vá**. Không cần thắng trận nào. `[RS#07 #08]` Gom đủ lúc nào cũng được, nhưng chỉ kích hoạt **sau** cảnh 5.6 (`ch5.malai_dead`) và H8 (`ch5.saw_h8`), thay cho trận cuối 5.9. Đủ mảnh sớm hơn thì chiếc áo chỉ rung và ấm lên, tiếng hát ru dẫn về phòng khách, chưa có gì mở.

### CẢNH E4.1 — NỘI. PHÒNG KHÁM — ĐÊM (ngay sau H8)

*Bảy mảnh áo trong túi đồ tự rơi ra, xếp cạnh nhau trên giường. Chúng tự khâu lại, chỉ đỏ luồn qua như có kim vô hình. Thành một chiếc áo trẻ con vá trăm mảnh.*

**NHÂN** (V.O.): Áo của Linh.

`[CHƠI]` Mang chiếc áo tới phòng khách. Khoác nó lên cây thánh giá treo ngược.

### CẢNH E4.2 — NỘI. PHÒNG KHÁCH — ĐÊM

`[CHƠI]` Quỳ (tương tác "Cầu nguyện").

*Màn hình tối dần ở mép. Nhân chắp tay.*

*Nhân không biết mình phải sám hối điều gì. Chiếc áo nói thay. Giọng Nhân nói, nhưng từng câu bật ra như đọc thuộc lòng:*

**NHÂN** 🎙 (chậm, từng câu):
Con đã đóng nắp.
Con đã ngồi lên.
Con đã nói "mai tao thả".
Con đã không thả.
Con đã quên.
Con đã để cả bọn nhớ thay con.

*Cây thánh giá rung. Rồi từ từ, tự xoay, lật xuôi. Chiếc áo vá trượt xuống, phủ lên tượng Đức Mẹ không mặt.*

*Bức tường sau thánh giá mở ra. Một khe hẹp. Bên trong tối.*

### CẢNH E4.3 — NỘI. PHÒNG ẨN — ĐÊM

*Căn phòng hẹp như một cái tủ. Ở giữa: **cái rương gỗ năm xưa**. Gỗ đen. Chốt sắt vẫn cài. Bác sĩ Đức đã mang nó về.*

*Trên nắp rương: bảy dấu tay trẻ con in bằng mực đen, xếp thành vòng. Dưới mỗi dấu tay là một cái tên đã mờ, chỉ còn vài nét.*

`[CHƠI]` **Câu đố ký hiệu 2/2.** Đối chiếu tấm ảnh bảy đứa dưới gốc đa (kẹp cùng mảnh 7). Gán đúng 7 tên vào 7 dấu tay theo vị trí đứng trong ảnh và cỡ bàn tay.
- Dấu tay đầu tiên, to nhất, đè lệch lên mép nắp: **NHÂN**.
- Đặt sai: dấu tay đó rỉ ra một giọt nước, như mồ hôi. Không phạt.

*Đặt đủ: chốt sắt tự bật.*

*Đây là vi phạm quy tắc 4. Lần duy nhất không có jumpscare.*

### [HỒI TƯỞNG H9] CẢNH E4.4 — NỘI. NHÀ ÔNG ĐỨC — SINH NHẬT LINH 7 TUỔI

*Màu ấm nhất trong cả game. Bánh gato nhỏ, bảy ngọn nến.*

*BÁC SĨ ĐỨC trẻ hơn mười lăm tuổi, cầm tay LINH 7 tuổi làm dấu thánh.*

**ĐỨC:** Nhân danh Cha, và Con... *(chạm trán, ngực)*

*Linh làm theo, nhưng làm ngược: ngực trước, trán sau. Cả nhà phá lên cười.*

**LINH:** Thế này cũng được mà bố!

**ĐỨC** (cười): Được. Chúa không chấp đâu.

*Ở góc bàn, BÀ DIỆP trẻ, hiền, đang khâu nốt mảnh vải cuối vào chiếc áo vá. Bà cắn chỉ. Giũ áo ra, khoác lên vai Linh.*

**BÀ DIỆP:** Áo này mẹ xin vải cả làng. Có bao nhiêu nhà che chở cho con.

*Linh xoay một vòng trong chiếc áo. Cười.*

*Hết hồi tưởng.*

### CẢNH E4.5 — NỘI. PHÒNG ẨN — ĐÊM

*Nhân mở nắp rương.*

*Bên trong: một xác bé gái nhỏ xíu, khô như lá, nguyên vẹn `[RS#05]`. Cuộn tròn, đầu gối co lên ngực. Hai bàn tay vẫn đặt ở chỗ nắp, móng tay đã mòn. Không có áo, chỉ có áo lót trắng. Mặt quay vào trong.*

*Vẫn đang trốn.*

*Nhân quỳ xuống bên rương. Đưa tay vào. Chạm lên tóc.*

**NHÂN** 🎙 (rất khẽ, run): Tìm thấy Linh rồi.

*Im lặng.*

*Rồi, khắp người Nhân, các đường chỉ khâu bắt đầu tự bung ra. Từng mũi một. Không đau. Không máu. Bàn tay của Lộc, lưỡi của My, mắt của Thiện, đôi chân của Linh, trái tim của Ân: những đường chỉ quanh chúng nới lỏng, như những sợi dây cuối cùng được tháo khỏi một con rồng rắn.*

`[RS#15]` *Bung chỉ là tháo dây giật, không phải tháo rời: không bộ phận nào rơi ra. Bàn tay vẫn ở đó, nhưng nó nắm lại khi Nhân muốn nắm. Đôi chân nhỏ dài ra, thành chân Nhân. Chỗ chỉ cũ còn lại như sẹo.*

**GIỌNG LINH** (V.O., không phải câu cũ nữa): Bắt được rồi.

### CẢNH E4.6 — NGOẠI. DINH THỰ — NGÀY

*Nhân bước ra cửa chính. Mưa tạnh. Trời trong vắt. Sương tan trên dãy núi.*

*Không có cảnh sau đó.*

**CHỮ TRÊN MÀN HÌNH:** Ván trốn tìm đã kết thúc.

---

## CREDITS — DÒNG CUỐI THEO LỰA CHỌN

Sau credits, một dòng chữ trắng trên nền đen. Chọn dòng theo thứ tự ưu tiên:

| Điều kiện | Dòng chữ |
|---|---|
| `ch4.betrayed_vy` | *Vy không bao giờ được tìm thấy.* |
| `ch2.mercy_loc` | *Lộc được chôn với đôi giày.* |
| `ch3.burned_film` | *Không còn tấm ảnh nào của đêm đó.* |
| Không có flag nào | *Năm nay, Ân không lên nhà hoang đếm đến một trăm nữa.* |

---

# PHỤ LỤC A — CẢNH VI PHẠM NỘI QUY

Dùng chung cho mọi chương. Mỗi cảnh: jumpscare dưới 2 giây, rồi mất mát, rồi một câu của Nhân.

### R1 — ĂN ĐỒ TRONG BẾP (từ chương 2)
*Từ ch2, trong bếp có đồ ăn mới: bát xôi, quả trứng luộc, ly sữa. Như mâm cúng.*
*Ăn: miệng đầy vị tro. Nhìn xuống bát: không phải xôi, là gạo cúng trộn tóc. Ngẩng lên: cái đầu bà Diệp ngay trước mặt, há miệng.*
**BÀ DIỆP:** Ăn của người âm thì ở lại với người âm.
**Mất:** −1 máu tối đa.
**NHÂN** (nôn khan): Luật số một... mình biết mà.

### R2 — NHÌN GƯƠNG QUÁ LÂU
*Đứng trước bất kỳ gương nào quá 5 giây. Hình phản chiếu chậm hơn một nhịp. Nhân chớp mắt, hình kia không chớp. Rồi hình kia cúi đầu. Ngẩng lên: mặt một bé gái, mắt đen, sát mặt kính.*
**LINH:** Chưa tìm thấy à?
*Gương nứt.*
**Mất:** đêm đó đối thủ bắt đầu với 1 mũi khâu ở ô Mắt (trước chương 3: ô Tay).
**NHÂN:** Đừng nhìn. Đừng nhìn nữa.

### R3 — TRẢ LỜI TIẾNG GỌI GIẢ
*Đi ngang tường, nghe tiếng gọi. Giọng giống một người bạn (My, Lộc, mẹ Nhân). Không có khăn trắng. Người chơi bấm "Trả lời".*
**GIỌNG GIẢ:** Nhân ơi... lại gần đây... tớ ở trong này...
*Tay tóc dài thò ra khỏi khe ván, chộp lấy cổ tay, kéo mạnh. Nhân giằng ra được.*
**Mất:** lá bài mạnh nhất vừa nhặt trong ngày bị kéo vào tường. Nó xuất hiện lại ở chương sau dưới dạng **lá nhiễm**.
**NHÂN** (thở dốc): Không có khăn... không phải Vy.

### R4 — MỞ RƯƠNG
*Rương ảo (khi thua ô Mắt) hoặc rương bẫy (ảnh giả ch4). Mở nắp: tối. Một bàn tay trẻ con, móng bật, chộp ra.*
**"LINH" – BẢN LUYỆN** (từ trong rương, giọng méo): Đến lượt mày trốn! `[RS#11 #12]`
*Nắp sập.*
**Mất:** 1 mảnh áo vá đã nhặt biến mất. `[RS#09]` Sáng hôm sau nó nằm ở một trong ba "chỗ hát ru" đã mở (gầm giường phòng khám, hốc tường cạnh bàn thờ nhỏ ở hành lang, ngăn kéo tủ bếp), tiếng hát ru vọng ra từ đó suốt ngày, Tờ Nội quy có vệt mực đỏ chỉ hướng. Mất vào đêm trước trận cuối thì mảnh hiện lại ngay trong phòng khám trước H8. Không bao giờ mất hẳn.
**NHÂN:** Không phải cái rương đó. Chưa phải.

### R5 — CỐ LÊN GÁC XÉP (chương 1–3)
*Kéo cửa gác. Khe cửa hé. Một cái đầu đàn bà lộn ngược thò xuống, tóc rủ đến tận mặt Nhân.*
**BÀ DIỆP:** Chưa đến lúc.
*Cửa sập.*
**Mất:** −1 máu tối đa.

### R5-ĐÊM — BỊ CÁI ĐẦU BẮT KHI ĐI LÉN
*Tiếng hát ngay sau gáy. Quay lại: cái đầu lơ lửng, ruột quấn lấy cổ Nhân như dây thừng. Màn hình đỏ.*
**BÀ DIỆP:** Ngủ đi con. Ngủ đi rồi quên.
*Tỉnh dậy trên giường.*
**Mất:** −1 máu tối đa. Ở ch5: thử lại màn Diệt Ma Lai.

### R6 — QUÁ 9 GIỜ CHƯA UỐNG THUỐC
*Đồng hồ điểm tiếng thứ chín. Nhân quay lại. Bác sĩ Đức đứng ngay sau lưng, sát đến mức thấy được vết máu trên ngực áo.*
**BÁC SĨ ĐỨC:** Thuốc. Uống. Ngay.
**Mất:** bị ép uống. Đêm sau không giấu được thuốc.

---

# PHỤ LỤC B — DANH SÁCH LÁ KÝ ỨC (LORE)

| Lá | Của | Lore |
|---|---|---|
| Cú đấm sân trường | Lộc | Thằng Tú dồn Nhân vào nhà vệ sinh. Lộc đấm nó gãy mũi. Lộc bảo: tay tao là tay mày. |
| Đôi giày | Lộc | Nhân tặng Lộc đôi giày leo núi. Bà ngoại Lộc dặn: nhận giày là người ta tiễn mình đi. |
| Cái gối | Lộc | *(chỉ khi `ch2.mercy_loc`, thay "Đôi giày")* Lộc nhắm mắt chờ. Tay Nhân giữ chặt hơn Nhân muốn. |
| Bài hát | My | Rồng rắn lên mây, có cây lúc lắc... Thầy thuốc có nhà không? |
| Câu chuyện | My | Mình kể đi kể lại câu chuyện ấy đến mức tin là thật. Linh về một mình qua rừng. |
| Sự thật | My | *(thắng trận 2)* Mình quay lại. Mình nghe tiếng gõ. Một, hai, ba... Mình đếm đến khi hết. Rồi mình về ngủ. |
| Ảnh trên núi | Thiện | Sáu người đi giữa bão. Phía sau có một đứa bé mặc áo vá. |
| Sổ nợ | Thiện | Bên mua trả gấp ba. Họ chỉ hỏi: trong ảnh có đủ bảy đứa không. |
| Sự thật | Thiện | *(thắng trận 3)* Tao bán. Tao biết họ là ai. Tao vẫn bán. |
| Khăn tay | Vy | Nhân tặng Vy chiếc khăn tay trắng. Mẹ Vy bảo tặng khăn là chia tay. Vy vẫn giữ. |
| Cổng nhà hoang | Vy | Năm chín tuổi, Vy chạy ra cổng và không quay lại. Mười năm, Vy chạy bộ mỗi sáng, chưa bao giờ chạy về phía đó. |
| Đồng hồ bỏ túi | Ân | Nhân tặng Ân chiếc đồng hồ bỏ túi. Ân bảo: "Để tao đếm cho đúng." |
| Một trăm | Ân | Mỗi tháng một lần, mười năm. Một trăm hai mươi lần đếm đến một trăm. |
| Ký ức: Nhân (×5) | Linh | Tiếng gỗ · Tiếng cười · Tiếng chốt · Sức nặng · Đếm (xem 4.10C) |

---

# PHỤ LỤC C — LỒNG TIẾNG ƯU TIÊN

Câu đánh dấu 🎙 trong kịch bản. Thứ tự ưu tiên khi thiếu credit ElevenLabs:

1. Mọi câu của **Linh** ("Chưa tìm thấy à?", "Tìm thấy con rồi à, bố?", "Bắt được rồi").
2. Câu kết trận của 5 người bạn.
3. Nhân: 1.6, 1.7, 4.3B (cuối), 5.8 ("Mình không thả"), E4.5 ("Tìm thấy Linh rồi"), lời sám hối E4.2.
4. Bác sĩ Đức: 1.1, 4.6, 5.7.
5. Bà Diệp: chỉ tiếng hát ru (một clip dùng lặp lại).
6. Còn lại để phụ đề.

---

# PHỤ LỤC D — SAU RÀ SOÁT 27/11

**D1. Lịch ngày–đêm** `[RS#10]` (chi tiết ở STORY.md mục 4e): ngày điều tra → tối uống/giấu → đêm trận hoặc đi lén → nếu đi lén: ngày "trả nợ" (không chạy lại câu đố, lựa chọn, hồi tưởng đã xong) → tối bắt buộc uống → trận hoãn → chương mới. Chỉ chuyển chương khi đã đánh trận. Checkpoint: sáng, trước khi chọn uống/giấu, sáng sau trận.

**D2. Phân loại hồi tưởng** `[RS#19]`: điều khiển H1, H2, H3, H6, H7, H8 · tối thiểu H5 · cinematic H4, H9 · 7 khung hình mảnh áo.

**D3. Còn mở:** `[RS#18]` mỗi chương thêm một bước suy luận có bằng chứng (STORY.md mục 11c). `[RS#20]` storyboard intro, H6, H8, E4 trước khi tạo giọng. Tùy chọn giảm hình ảnh gây sốc.

---

*Hết kịch bản.*
