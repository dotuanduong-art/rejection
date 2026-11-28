# PACING: scare map

Code: `Assets/_Project/Scripts/Runtime/Exploration/ScareDirector.cs` (riêng S5 nằm ở `Chapter1Director.WatchMirror`).

## Quy tắc chung
- **Ba bậc nhịp:**
  - **Hù:** cú hù nhỏ. Hai cú Hù cách nhau ít nhất 45 giây.
  - **Không khí:** bất an nhẹ. Hai nhịp cách nhau ít nhất 8 giây.
  - **Lớn:** cú hù lớn của chương. Cách cú trước ít nhất 20 giây, kèm 6 giây âm nền tắt dần về im lặng ngay trước.
- **Chưa đủ giãn cách thì nhịp chờ, không bỏ.** Mỗi nhịp có điều kiện "bảo đảm" để người chơi không thể lỡ cú lớn.
- **Lưu trạng thái:** mỗi nhịp đặt flag `ch1.sc_<id>` vào save, nên load lại không hù lại.
- **Test:** khi `GameUI.AutoAdvance` bật, mọi giãn cách bằng 0 và bỏ pha im lặng.
- **Chặn nhịp mới:** khi đang chạy cảnh hành lang kéo dài, `ScareDirector.Hold` bật và không đặt nhịp nào.

## Chương 1
| # | Nhịp | Bậc | Cửa sổ | Điều kiện kích | Bảo đảm |
|---|---|---|---|---|---|
| S1 | Ông Đức đứng cuối hành lang sau. Sau đó Nhân nói: "Vừa nãy... có người đứng ở đó." | Hù | Sáng, trước khi nghe Lộc gọi | Vào hành lang sau. Ông đứng ở đầu xa phía người chơi. | Ông đứng chờ tới khi được nhìn thấy ≥ 0.8 giây. Lại gần dưới 4 m hoặc nhìn quá 2.5 giây thì đèn chớp và ông mất. Rời hành lang khi chưa thấy thì lần sau đặt lại. |
| S2 | Giọng gọi tên trong tường (luật 1). Không khóa người chơi: chữ hiện lên, bấm vào tường mới là đáp lại (10 giây hoặc rời xa 6 m thì thôi). | Hù | Sáng | Vào phòng khách | Phòng khách nằm trên đường chính |
| S3 | Ông Đức đứng sau ô cửa phòng khách → hành lang (−6.5, 1.7) | Hù | Sau S2, trước khi nghe Lộc gọi | Ở sâu trong phòng khách (z < −1.5) | Kiểu "quay lại thì mất": thấy rồi quay đi là ông mất |
| S4 | Nồi rơi trong bếp | Hù | Sáng | Vào bếp, x > 8.5 | Nhịp phụ |
| S5 | Gương: mặt con bé, rồi tiểu sành (luật 2). Sắp có cảnh gương mới thay thế. | Hù | Sáng | Nhìn gương ≥ 5 giây, khi đã đủ giãn cách | Nhịp phụ |
| U1 | Tiếng bước thứ hai dội sau lưng, chậm nửa nhịp. Mình dừng thì nó bước thêm một bước rồi im. Nhân: "Có ai đi sau mình à?" | Không khí | Đã nghe Lộc gọi, chưa có hộp giày | Đang đi ở tầng 1 hoặc trên cầu thang | Mọi đường xuống sảnh đều qua tầng 1 |
| U2 | Cửa chính rung mạnh một lần; đèn sảnh chập chờn rồi tối hẳn đi | Không khí | Sau U1 | Vào sảnh | Hộp giày nằm ở sảnh |
| U3 | Dấu chân trần ướt hiện dần, từ cửa chính vòng vào sảnh tới kệ giày. Nhân: "Dấu chân trần... còn ướt." | Không khí | Sau U2 | Cách kệ giày dưới 4.5 m | Hộp giày ở ngay đó |
| S6 | Ông Đức đứng trên chiếu nghỉ cầu thang chính | Hù | Ngay sau cảnh hộp giày | Sau cảnh, Nhân đang quay mặt vào kệ giày; ông đứng sau lưng, trên chiếu nghỉ | Phải quay lại để lên lầu. Thấy rồi quay đi thì ông mất; nhìn quá 4 giây thì đèn chớp và ông mất. |
| B1 | Tắt đèn tầng 2: bóng người, tiếng hát ru từ gác xép (luật 3) | Lớn | Có hộp giày, cửa phòng Lộc chưa mở | Lên hành lang tầng 2, kèm 6 giây im lặng trước | Bấm cửa phòng Lộc trước khi B1 chạy thì B1 chạy ngay; sau đó phải tự bấm gõ cửa lại |
| P1 | Mất điện: ông Đức cầm đèn dầu đi tuần hành lang tầng 2 (`Patrol.cs`) | Lớn kéo dài | Sau B1 tới khi cửa phòng Lộc mở | Tự bắt đầu khi B1 xong | Bị bắt không mất tiến trình: tỉnh ở giường phòng khám, pin ≥ 0.35, thêm 1 viên pin trên tủ. Cửa mở thì ông rút, đèn sáng lại. |

Luật 3 chỉ tính là phạm khi đèn đang tắt mà người chơi đứng ngay dưới dây kéo gác xép (cách < 0.8 m). Đứng trước cửa phòng Lộc (cách dây 1.2 m) không tính.

## P1: luật đi tuần
- **Tầm nhìn:** nón 70°, cần đường nhìn thẳng. 3 m khi đèn pin tắt, 5 m khi đang chạy, 9 m khi đèn pin bật. Sát dưới 1.2 m thì thấy bất kể hướng.
- **Nghi ngờ:** ông khựng lại, giơ đèn, hỏi "Ai đấy?". Bị thấy đủ 0.6 giây thì bắt; ra khỏi tầm nhìn thì ông đi tiếp.
- **Chỗ trốn:** hốc cửa sâu 0.5 m ở các cửa My, Thiên, Vy. Đứng trong hốc và tắt đèn pin thì không bị thấy.
- **Gõ cửa phòng Lộc:** chỉ gõ được khi ông cách xa hơn 6 m. Đang gõ mà ông lại gần thì dừng.
- **Đèn hành lang:** tắt từ B1 tới khi cửa phòng Lộc mở. Luật 3 chỉ tính khi tiếng hát ru còn vang (14 giây đầu).

## Khóa số 917 (trên đường chính)
Tủ giày ở sảnh khóa 3 số, khắc "Giờ ấy". Đáp án lấy từ đồng hồ phòng khám dừng ở 9:17. Gợi ý: 90 giây, 180 giây, rồi tiếng tích tắc phát từ đồng hồ (300 giây).

## Ngân sách chương 1
- 1 cú lớn (B1), nối thẳng vào đoạn đi tuần P1.
- 6 cú hù nhỏ (S1–S6). Trong đó S4 và S5 nằm ở đường phụ.
- 3 nhịp không khí trên đường tìm hộp giày (U1–U3).
- Ông Đức hiện ban ngày 3 lần (S1, S3, S6). Ông không nói gì, chỉ đứng nhìn; quay đi hoặc lại gần là ông mất.
