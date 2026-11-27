# LEVEL DESIGN · Dinh thự 2 tầng · Thải Ghép / REJECTION

Bản 27/11/2026, **chờ duyệt**. Thay cho layout một tầng hiện tại trong `MansionGreybox`.
Dựa trên STORY.md (mọi vị trí câu đố, chỗ trốn, chỗ hát ru), KICH_BAN.md và kế hoạch toàn game (PLAN.md, mục A1–A2).

## 0. Mục tiêu thiết kế
1. **Một biệt thự Pháp cổ đọc được ngay.** Sảnh hai tầng ở giữa, cầu thang lớn là mốc định hướng. Từ bất kỳ đâu, người chơi biết mình đang ở cánh Tây hay cánh Đông, tầng 1 hay tầng 2.
2. **Mở dần theo chương.** Ngày đầu chỉ có vài phòng mở. Mỗi chương mở thêm 1–2 khu. Không chương nào bắt đi lại toàn bộ nhà.
3. **Có vòng, không có ngõ cụt trên đường tuần tra.** Mỗi tầng có một vòng đi, cộng thêm cầu thang chính và cầu thang hậu nối hai tầng. Nhờ vậy ban đêm (ch3–5) luôn có đường vòng để né cái đầu.
4. **Gieo trước, trả sau.** Những thứ người chơi thấy từ chương 1 chỉ được giải ở chương cuối:
   - cửa thứ năm xây bít gạch: lời giải ở ch5, đó chính là phòng Ân;
   - dây kéo gác xép trên trần: lời giải ở ch4;
   - thánh giá ngược: lời giải ở E4, phòng ẩn phía sau.
5. **Mỗi phòng một nguồn sáng chính,** đặt ở chỗ cần đến (ART_STYLE). Cửa cần mở luôn có vệt sáng hắt ra.

Toạ độ: x hướng Đông, z hướng Bắc, 1 đơn vị = 1 m. Mặt bằng nhà 26 × 18 m (x −13…13, z −9…9). Cửa chính ở mặt Nam.
| Tầng | Sàn | Trần |
|---|---|---|
| Tầng 1 | y = 0 | 3.2 m |
| Tầng 2 | y = 3.4 | 3.0 m |
| Gác xép | y = 6.6 | trần dốc |

---

## 1. Tầng 1

```
 z=9 ┌────────────┬──────────────────┬──────────────┬───────────┬──────────────┐
     │ NHÀ NGUYỆN │   PHÒNG KHÁM     │  PHÒNG MỔ    │ CẦU THANG │    BẾP       │
     │ KÍN  (E4)  │  (phòng Nhân)    │ ông Đức      │   HẬU     │ lò, bồn rửa, │
     │ rương gỗ   │ giường sắt ●hr1  │ tủ thuốc     │  ↑ T2     │ tủ ●hr3,     │
     │ (sau tường)│ cửa nối khóa ═══ │ bàn mổ       │           │ bàn+bộ bài   │
 z=3 │            ├──[cửa]───────────┴──[cửa]───────┴──[mở]──────┴──[cửa]───────┤
     │            │  HÀNH LANG SAU  ·  bàn thờ nhỏ ●hr2 (hốc giữa)   ·  KHO gầm  │
 z=1 │ ═tường═    ├──[vòm]───┐  ┌─────── cầu thang lớn chữ U ───────┐  ┌[vòm]──┤
     ├─ ✝ ────────┤          │  │   chiếu nghỉ, chân dung gia đình  │  │       │
     │            │          │  │   (mặt bà Diệp bị cạo)            │  │       │
     │ PHÒNG      │  [cửa]   │  SẢNH CHÍNH (cao 2 tầng, đèn chùm)   │  [cửa]  │ PHÒNG ĂN     │
     │ KHÁCH      │──────────│                                      │─────────│ bàn dài 7 ghế│
     │ thánh giá  │          │                                      │         │ (ghế 7 trống)│
     │ ngược, tượng          │                                      │         │ bát cháo ch2 │
     │ Đức Mẹ không mặt      │        CỬA CHÍNH (bão chặn)          │         │              │
 z=-9└────────────┴──────────┴──────────────────────────────────────┴─────────┴──────────────┘
    x=-13       x=-9       x=-4                                    x=4       x=7           x=13
```

| Phòng | Kích thước | Mở từ | Vai trò |
|---|---|---|---|
| **Phòng khám** (Nhân ở) | 6×6 | Ch1 | Nơi tỉnh dậy và uống thuốc mỗi đêm. Tờ Nội quy, gối (mảnh 1), túi áo blouse (tay quay ch3). **Chỗ hát ru 1:** gầm giường. **Chỗ trốn:** gầm giường. Cửa nối sang phòng mổ khóa: ban đêm nghe tiếng cưa và tiếng nước |
| **Phòng mổ** ông Đức | 7×6 | Ch3 (đêm), Ch4 (ngày) | Nơi ghép xác (bước 1 nghi lễ). Tủ thuốc (thuốc tráng ch4), bàn mổ, khay dụng cụ, vết máu mới mỗi sáng sau trận. Gore đỉnh ở tầng 1 |
| **Hành lang sau** | 2 m rộng | Ch1 | Trục Đông–Tây của tầng 1, nối mọi phòng phía Bắc. **Bàn thờ nhỏ** ở hốc giữa (bóng đèn đỏ ch4). **Chỗ hát ru 2:** hốc tường cạnh bàn thờ |
| **Kho gầm cầu thang** | 2×3, cửa cao 0.9 m | Ch5 | Xà beng. Chỉ chui vừa khi đã có đôi chân Linh. Từ ch1 đã thấy cửa nhỏ, khóa, có tiếng gõ khẽ |
| **Sảnh chính** | 8×10, cao 2 tầng | Ch1 | Mốc định hướng. Cầu thang chữ U lên ban công tầng 2. Chân dung gia đình ở chiếu nghỉ. Cửa chính bị bão chặn, chỉ mở ở ending Sống Sót. Cái đầu bay xuyên khoảng thông tầng này |
| **Phòng khách** | 9×9 | Ch1 | Thánh giá ngược trên tường Bắc, tượng Đức Mẹ không mặt (búp bê ch3, mảnh 4 đêm ch3), tranh quái đản. Ban đêm ông Đức khóc ở đây |
| **Nhà nguyện kín** | 4×9 | E4 | Sau tường có thánh giá. Rương gỗ năm xưa. Không có cửa cho tới lời sám hối |
| **Phòng ăn** | 9×9 | Ch1 | Bàn dài 7 ghế, ghế thứ 7 luôn kéo ra. Bát cháo ch2. **Chỗ trốn:** gầm bàn, khăn trải dài chạm đất. Nối sảnh và bếp |
| **Bếp** | 6×8 | Ch1 | Táo, bộ bài, trang Lễ Canh Xác, tủ lạnh. Bồn rửa (trục gai ch3, nước đỏ ch4). Lò củi (tro ch5). **Chỗ hát ru 3:** ngăn kéo tủ. **Chỗ trốn:** tủ bếp dưới |
| **Cầu thang hậu** | 3×6 | Ch1 | Cầu thang gia nhân, hẹp, tối, nối bếp với tầng 2. Đường tắt, và là nửa vòng đi lén |

---

## 2. Tầng 2

```
 z=9 ┌────────────┬────────────┬────────────┬────────────┬────────────┬──────────────┐
     │ PHÒNG LỘC  │  PHÒNG MY  │ PHÒNG THIỆN│ PHÒNG VY   │ (cầu thang │ PHÒNG ÂN     │
     │ ghế, bảng  │ hộp nhạc,  │ ảnh, ┌────┐│ trống, cửa │  hậu ↓)    │ (kín, sau    │
     │ chữ cào,   │ thư chưa   │ máy  │PHÒNG││ sổ hứng mưa│            │ tường gạch)  │
     │ dây kẽm,   │ gửi, lược  │ ảnh  │ TỐI ││ gương      │            │ ảnh Linh,    │
     │ chổi       │            │      └────┘│            │            │ thư, mảnh 7  │
 z=3 ├──[cửa 1]───┴──[cửa 2]───┴──[cửa 3]───┴──[cửa 4]───┴──[mở]──────┴─[cửa 5: GẠCH]┤
     │ ▣dây kéo gác xép    HÀNH LANG 5 CỬA  ·  khe tường của Vy dọc tường Bắc       │
 z=1 ├──[cửa]─────────┬──┐  ┌──────────── BAN CÔNG vòng quanh ────────┐  ┌──[cửa]─────┤
     │                │  │  │                                         │  │            │
     │ PHÒNG NGỦ CHÍNH│  │  │     KHOẢNG THÔNG TẦNG xuống sảnh         │  │ PHÒNG TẮM  │
     │ ông Đức–bà Diệp│ban  │      (đèn chùm treo giữa)               │ ban│ gương lớn  │
     │ bàn trang điểm │công │                                         │ công│ (R2), bồn │
     │ gương, tủ áo   │  │  │                                         │  │ có rèm     │
     │                │  │  └─────────────────────────────────────────┘  ├──[cửa]─────┤
     │                │  │                                               │ PHÒNG MAY  │
     │                │  └────── ban công phía Nam, cửa sổ nhìn bão ─────┘ bà Diệp     │
 z=-9└────────────────┴──────────────────────────────────────────────────┴────────────┘
    x=-13          x=-4                                               x=4  x=8      x=13
```

| Phòng | Mở từ | Vai trò |
|---|---|---|
| **Hành lang 5 cửa** | Ch1 | Bốn cửa phòng bạn + **cửa thứ năm xây bít gạch** (bí ẩn từ ch1, chính là tường giả phòng Ân ở ch5). Dây kéo gác xép trên trần đầu Tây: kéo ở ch1–3 là vi phạm R5. Vy gõ trong khe tường Bắc. Chìa phòng Vy treo trên đinh ở đây (ch4) |
| **Phòng Lộc** | Ch1 (cảnh RẦM), Ch2 | Máu tràn ra cửa, chảy xuống mép cầu thang lớn (cảnh đỉnh ch1). Ch2: Lộc trên ghế, bảng chữ, dây kẽm, chổi lông |
| **Phòng My** | Ch3 | Hộp nhạc, thư chưa gửi |
| **Phòng Thiện + phòng tối** | Ch3 (cửa bị tiếng hát chặn), Ch4 | Máy ảnh, ảnh trên tường. Phòng tối nhỏ trong góc dùng đèn đỏ |
| **Phòng Vy** | Ch4 | Trống. Cửa sổ hứng nước mưa (nước tráng ảnh). Giấy nhắn trên gương |
| **Phòng Ân** | Ch5 | Kín. Vào bằng xà beng qua cửa thứ năm xây gạch |
| **Ban công vòng** | Ch1 | Vòng quanh khoảng thông tầng, nhìn xuống sảnh. Đường tuần tra chính của cái đầu |
| **Phòng ngủ chính** | Ch3 (đêm), Ch4 | Gương bàn trang điểm của bà Diệp, áo bà ba treo. **Chỗ trốn:** tủ áo. Đêm ch3 thấy ông Đức ngủ ngồi, ngực áo thấm máu |
| **Phòng tắm** | Ch1 | Gương lớn để vi phạm R2 (nhìn lâu). **Chỗ trốn:** bồn tắm có rèm. Mở sớm để có cú hù nhỏ ở ch1 |
| **Phòng may** bà Diệp | Ch3 (đêm) | Ma-nơ-canh khoác áo trẻ con dở dang, kim chỉ đỏ, mẫu áo vá trăm mảnh. Đêm ch3 có mảnh áo; ban ngày khóa |

## 3. Gác xép (y = 6.6, trên cánh Tây)
- Lên bằng thang kéo từ trần hành lang 5 cửa (đầu Tây).
- Mái dốc, chỉ đứng thẳng được ở giữa. Bùa vàng dán kín mái, hình nộm giấy, bàn thờ có di ảnh bị khoét mặt.
- Xác không đầu ngồi ghế mây, Sách Khâu dưới chân (mảnh 5).
- Ch1–3: kéo dây là vi phạm R5. Ch4: mở buổi chiều. Ch5: màn Diệt Ma Lai.
- Một cửa sổ mái nhìn ra bão: cái đầu bay vào và ra qua đây.

---

## 4. Lộ trình chính từng chương (critical path)

| Chương | Đường đi | Phòng mới mở |
|---|---|---|
| **Ch1** | Phòng khám → hành lang sau → bếp (táo, trận) → tỉnh ở bếp → RẦM trên lầu → cầu thang lớn (máu chảy xuống bậc) → hành lang 5 cửa, cửa phòng Lộc → ông Đức chặn → về phòng khám uống thuốc. Đường phụ: phòng khách, phòng ăn, phòng tắm (gương), cửa gạch, dây gác xép | Tầng 1 trừ phòng mổ và kho; tầng 2: hành lang, ban công, phòng tắm |
| **Ch2** | Phòng ăn (bát cháo) → phòng Lộc (tiếng gõ) → phòng khách → phòng Lộc (cái gối) → phòng khám | Phòng Lộc |
| **Ch3** | Khe cửa phòng khám (giấy Vy) → phòng My (hộp nhạc) → ba món ở phòng khám, bếp (dây kẽm từ phòng Lộc), phòng khách → phòng Thiện. **Đêm lén:** phòng may, phòng ngủ chính, phòng mổ, mảnh 4 ở tượng phòng khách | Phòng My, Thiện; ban đêm thêm phòng mổ, phòng ngủ chính, phòng may |
| **Ch4** | Phòng tối: bóng đèn đỏ ở bàn thờ hành lang sau, thuốc tráng ở phòng mổ, nước mưa ở phòng Vy (sau khi có chìa) → ảnh dẫn đi khắp nhà → chìa phòng Vy → phòng Vy → chiều: gác xép. **Đêm lén 2:** khe tường hành lang 5 cửa (mảnh 6) | Phòng mổ (ngày), phòng Vy, gác xép |
| **Ch5** | Bếp (đốt lấy tro) → phòng Lộc (chổi) → rắc tro vòng ban công + hành lang → dấu chân dẫn tới cửa gạch → kho gầm cầu thang (xà beng) → phòng Ân. **Đêm:** Diệt Ma Lai trên gác xép | Kho, phòng Ân |
| **E4** | Phòng khách: thánh giá → nhà nguyện kín | Nhà nguyện |

## 5. Đi lén ban đêm (ch3–5)
- **Đường tuần tra của cái đầu:** ban công vòng tầng 2 → bay xuống qua khoảng thông tầng → sảnh → hành lang sau → cầu thang hậu lên → hành lang 5 cửa → lại ban công. Bay xuyên tầng là điều chỉ nó làm được, người chơi phải đi cầu thang. Đó là cái giá của "có đường vòng".
- **Báo hiệu trước** (dẫn dắt bằng âm thanh): tiếng hát ru 3D to dần, ruột kéo lê sột soạt, đèn hành lang chập chờn khi nó tới gần (`hallLamps` đã có).
- **Chỗ trốn** (mỗi vùng tuần tra luôn có một chỗ trong tầm 8 m):
  - Tầng 1: gầm giường phòng khám, gầm bàn ăn, tủ bếp.
  - Tầng 2: tủ áo phòng ngủ chính, bồn tắm có rèm.
  - Ch5: thêm kho gầm cầu thang.
- **Vùng an toàn:** cầu thang hậu tối và hẹp, cái đầu không vào được giữa hai chiếu nghỉ. Người chơi biết điều này sau lần đầu bị đuổi.
- Đêm cho thấy những thứ ban ngày không có: ông Đức khóc trước thánh giá, tiếng cưa trong phòng mổ, ma-nơ-canh phòng may đổi hướng.

## 6. Mốc định hướng, ánh sáng, nhịp sợ theo vị trí

**Mốc định hướng:**
- Đèn chùm sảnh (thấy từ cả hai tầng).
- Chân dung gia đình ở chiếu nghỉ.
- Thánh giá ngược thấy qua cửa phòng khách từ sảnh.
- Cửa gạch đỏ cuối hành lang 5 cửa.

**Nguồn sáng chính:**
| Chỗ | Đèn |
|---|---|
| Phòng khám | đèn dầu bàn đầu giường |
| Hành lang sau | nến bàn thờ đỏ |
| Bếp | một bóng sợi đốt trên bàn bài |
| Phòng khách | nến dưới thánh giá |
| Sảnh | đèn chùm mờ, một nửa bóng hỏng |
| Hành lang 5 cửa | hai đèn tường nhấp nháy |
| Phòng tắm | ánh trắng xanh từ cửa sổ |

**Cú hù gắn với không gian** (scare map chi tiết sẽ nằm ở `PACING.md`). Ch1:
- Gương phòng tắm, nếu nhìn lâu.
- Bóng người cuối ban công.
- Đèn tắt ở hành lang 5 cửa.
- Cú lớn: ông Đức ở cửa phòng khám (đã có).

Cầu thang lớn là nơi đặt cảnh đỉnh: máu chảy xuống bậc ở ch1, cái đầu bay lên từ khoảng thông tầng ở ch3.

## 7. Toạ độ chốt (m, theo sơ đồ đã gửi)

Hai cầu thang thẳng hàng giữa hai tầng: cầu thang lớn ở phía Bắc sảnh, cầu thang hậu ở x 4…7.

**Tầng 1**
| Phòng | x | z |
|---|---|---|
| Nhà nguyện | −13…−9 | 1…9 |
| Phòng khám | −9…−3 | 3…9 |
| Phòng mổ | −3…4 | 3…9 |
| Cầu thang hậu | 4…7 | 3…9 |
| Bếp | 7…13 | 1…9 |
| Hành lang sau | −9…7 | 1…3 |
| Phòng khách | −13…−4 | −9…1 |
| Sảnh | −4…4 | −9…1 |
| Kho gầm cầu thang (trong sảnh) | −2…2 | −1…1 |
| Phòng ăn | 4…13 | −9…1 |

**Tầng 2**
| Phòng | x | z |
|---|---|---|
| Lộc | −13…−9 | 3…9 |
| My | −9…−5 | 3…9 |
| Thiện | −5…0 | 3…9 (phòng tối ở góc) |
| Vy | 0…4 | 3…9 |
| Cầu thang hậu | 4…7 | 3…9 |
| Ân | 7…13 | 3…9 |
| Hành lang 5 cửa | −13…13 | 1…3 |
| Phòng ngủ chính | −13…−4 | −9…1 |
| Ban công chữ U quanh khoảng thông tầng | −4…4 | −9…1 (lỗ thông tầng −2.5…2.5 / −7.5…1; phía Bắc là chiếu nghỉ, có lan can) |
| Phòng tắm | 4…13 | −3…1 |
| Phòng may | 4…13 | −9…−3 |

**Gác xép:** x −13…−4, z −9…3, trên cánh Tây.

**Đã dựng (27/11):**
- Cầu thang lớn:
  - Vế Đông x 0.6…2.5, z −7 → −1.5, lên chiếu nghỉ 1.7 m. Chiếu nghỉ x −2.5…2.5, z −1.5…1, có chân dung gia đình.
  - Vế Tây x −2.5…−0.6, z −1.5 → −7.5, lên ban công Nam.
  - Dốc khoảng 17°.
  - Kho nằm dưới chiếu nghỉ, cửa ở mặt Nam giữa hai vế.
- Cầu thang hậu:
  - Vế x 5.5…7 đi lên phía Bắc, chiếu nghỉ z 7.6…9.
  - Vế x 4…5.5 quay về phía Nam, lên bục z 3…3.6, có cửa ra hành lang 5 cửa.
  - Dốc khoảng 23°.
- Nhà nguyện và phòng khách: dịch tường chung lên z = 1 cho liền với hành lang sau.
- Đi bộ thật lên và xuống cả hai cầu thang có test PlayMode (`Stairs_MainUpToBalcony_BackStairDownToHall`).

## 8. Kỹ thuật dựng
- `MansionGreybox` tách thành:
  - `MansionGreybox.Floor1.cs`, `Floor2.cs`, `Attic.cs` (partial class);
  - một hàm `Room(rect, floorY, doors…)` dựng sàn, trần, tường có lỗ cửa.
- Cầu thang: dốc bậc thật (collider bậc + ramp ẩn để `FirstPersonController` đi mượt). Cần kiểm tra controller leo dốc 35°.
- Khoảng thông tầng: tường lan can 1 m ở tầng 2, collider chặn.
- Gating theo chương dùng `Door.unlockFlag` và `FlagGatedObject` (đã có). Phòng chưa mở thì cửa khóa, không tắt hình học. Nhờ vậy nhà luôn liền mạch.
- Hiệu năng: ba khu (T1, T2, gác) bật/tắt renderer theo tầng người chơi đứng (occlusion thủ công đơn giản). Không bake lightmap.
- Spawn point hiện có (`room`, `kitchen`, `living`, `morning`, `after_match`, `pill`) dời theo toạ độ mới. `MansionPlayTests` cập nhật toạ độ theo.

## 9. Thay đổi so với tài liệu hiện có
- STORY/KICH_BAN dùng chung "hành lang 5 cửa": giờ nằm ở tầng 2. Cảnh 1.7 thêm chi tiết máu chảy xuống cầu thang. Nội dung thoại không đổi.
- Thêm hai phòng không có trong cốt truyện, chỉ để làm không khí và đi lén:
  - **Phòng mổ:** cụ thể hoá bước Ghép xác.
  - **Phòng may** của bà Diệp: chỗ cho mảnh áo đêm.
  Không thêm tình tiết mới.
- "Cửa thứ năm" của hành lang là cửa bít gạch thay cho cửa phòng Ân bình thường. Nó khớp với STORY mục 9: "phòng Ân không có cửa".
