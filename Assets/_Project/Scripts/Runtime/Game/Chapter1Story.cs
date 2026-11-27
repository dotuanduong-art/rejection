using System.Collections;

namespace Rejection
{
    /// Toàn bộ chữ của chương 1 (câu giữ chỗ, Q19): sửa chữ ở đây, không cần đụng logic.
    /// shortcut: thoại viết bằng code thay vì DialogueData SO; chuyển sang SO khi có lồng tiếng hoặc nhiều chương.
    public static class Chapter1Story
    {
        public const string Hans = "Nhân", Desmond = "Bác sĩ Đức";

        public static readonly string[] Ending =
        {
            "Nhân lại chìm vào giấc mơ.",
            "Bên kia bàn, chiếc ghế của Lộc trống trơn. Ghế bên cạnh đã có người ngồi.",
            "HẾT CHƯƠNG 1",
        };
        public const string Latin = "<i>(thì thầm)</i> Requiem aeternam dona eis, Domine...";
        public const string LatinThought = "Ông ta đang đọc kinh... cho ai?";

        // ───── Tờ nội quy (đặt trên bàn phòng khám) ─────
        public const string Rules =
            "<i>Gửi bệnh nhân.\nĐể cậu an toàn khi ở trong nhà tôi, xin tuân thủ:</i>\n\n" +
            "1. Không ăn bất cứ thứ gì trong bếp.\n" +
            "2. Không nhìn vào gương quá lâu.\n" +
            "3. Nghe ai gọi tên từ trong tường, đừng trả lời.\n" +
            "4. Không mở bất cứ cái rương nào trong nhà.\n" +
            "5. Không lên gác xép.\n" +
            "6. Uống thuốc trước khi đồng hồ điểm 9 giờ.\n\n" +
            "<i>Tôi là bác sĩ. Hãy tin tôi.\n— Đ.</i>";
        public const string RulesThought = "Nội quy... như nhà tù.";
        public static readonly string[] RuleNames =
        {
            "Không ăn bất cứ thứ gì trong bếp.", "Không nhìn vào gương quá lâu.", "Nghe ai gọi tên từ trong tường, đừng trả lời.",
            "Không mở bất cứ cái rương nào trong nhà.", "Không lên gác xép.", "Uống thuốc trước khi đồng hồ điểm 9 giờ.",
        };

        // ───── Cái gối: mảnh áo vá 1 ─────
        public const string PillowFeel = "Gối cộm cộm. Có gì bên trong.";
        public const string Fragment1 = "Một mảnh vải hoa cũ, mép còn vết chỉ. Như cắt ra từ áo trẻ con.";
        public static readonly string[] Memory1 = { "<i>Tiếng hát ru rất khẽ.</i>", "<color=#9E1A1A>Giọng đàn bà</color>   Áo của con, cả làng che chở..." };

        // ───── Quả táo (vi phạm luật 1, bắt buộc) ─────
        public const string FridgeRule = "<i>(bụng sôi)</i> Đói quá... mình chết đói mất.";
        public const string AppleSweet = "Ngọt...";
        public const string AppleBlood = "...tanh. Sao lại tanh thế này...";
        public const string Woman = "Giọng đàn bà";
        public const string AppleWhisper = "Ăn của người âm rồi nhé.";

        // ───── Gương hành lang (luật 2) ─────
        public const string MirrorStare = "Mặt mình... trong gương...";
        public const string MirrorBroke = "Cái gì... vừa nhìn mình?";
        public const string MirrorAfter = "Không. Không có gì cả. Chỉ là mặt mình thôi.";

        // ───── H1: tiệm giày dưới thị trấn, hai ngày trước ─────
        public const string Loc = "Lộc";
        public const string H1Title = "Hai ngày trước.";
        public const string H1Price = "Một triệu tám? Đôi dép tổ ong của tao đi mười năm chưa hỏng.";
        public const string H1Pay = "Đi núi mà dép tổ ong à? Chọn đi, tao trả.";
        public const string H1Salary = "Mày trả cái gì. Lương mày còn thấp hơn tao.";
        public const string H1Picked = "Mình... chọn đôi này từ lúc nào nhỉ?";
        public const string H1Soft = "Êm! Êm thật mày ạ!";
        public const string H1Take = "Thế thì lấy.";
        public const string H1Thanks = "Cảm ơn. <i>(ngừng)</i> Mày tốt với tao quá. Từ bé đến giờ.";

        // ───── Hết trận 1 ─────
        public const string MatchWon = "(Ô Tay khép lại về phía Nhân. Hai bàn tay Lộc rút khỏi bàn, run rẩy, rồi buông thõng. Một tiếng thở dài qua vệt chỉ.)";
        public const string MatchLost = "(Ô Tay khép lại về phía Lộc. Lộc đặt bàn tay lên mu bàn tay Nhân, và giữ ở đó. Rất lâu. Ấm.)";

        // ───── Tỉnh dậy, gặp Desmond ─────
        public const string WakeHurt = "Ư... đau quá. Đây là đâu thế này...";
        public const string DesmondHello = "Tỉnh rồi à. Tôi là Đức, bác sĩ. Xe các cậu lao xuống vực, tôi kéo được cậu lên.";
        public static readonly string[] IntroChoices = { "Bạn tôi đâu? Mọi người sao rồi?", "Người tôi... bị làm sao thế này?" };
        public static readonly string[] IntroAnswers =
        {
            "Còn sống cả. Người ta đưa xuống bệnh xá dưới thị trấn rồi.",
            "Gãy, rách, dập đủ cả. Tôi khâu lại cho cậu rồi. Hơi nhiều mũi.",
        };
        public const string DesmondStay = "Bão chưa tan, đường xuống núi bị lấp. Cậu cứ nằm yên trong phòng, đừng đi lung tung.";
        public const string NextMorning = "Sáng hôm sau.";
        public const string Hungry = "Đói cồn cào. Cả đêm ông ta không quay lại... Xuống bếp xem có gì ăn không.";

        // ───── Tỉnh dậy sau trận ─────
        public const string WokeKitchen = "Mình ngủ gục ở bếp từ lúc nào thế này?";
        public const string Watch = "Đồng hồ này... của Lộc mà. Sao lại ở trên tay mình?";
        public const string WristStitches = "Cổ tay có một đường khâu vòng quanh. Chỉ còn mới tinh.";
        public const string Bang = "RẦM!";
        public const string WhatNoise = "Tiếng gì thế... trên tầng hai?";

        // ───── Cửa phòng Lok ─────
        public const string Blood = "Máu. Rỉ ra từ khe cửa.";
        public const string Shoes = "Đôi giày này... mình mua tặng Lộc mà.";
        public const string DesmondCaught = "Ai cho cậu lên đây?";
        public static readonly string[] DoorChoices = { "Trong đó có cái gì?!", "Lộc đâu? Ông làm gì Lộc rồi?!" };
        public const string DesmondIgnores = "Đến giờ uống thuốc rồi. Về phòng.";
        public const string Scrawl = "Chữ trên tường... sao giống chữ mình thế?";

        // ───── Uống thuốc ─────
        public const string DesmondWatch = "Thuốc để trên bàn. Uống đi. Tôi đứng ngay ngoài cửa.";
        public const string DesmondBlock = "Tôi bảo rồi. Uống. Thuốc.";
        public static readonly string[] DesmondGuardLines = { "Uống đi rồi ngủ.", "Tôi đứng đây tới khi cậu uống." };

        // ───── Lễ Canh Xác: vài trang xé từ Sách Khâu (tên sách chỉ lộ ở chương 4) ─────
        /// Hai trang của cuốn sách mở trên bàn bếp: trái là lời tụng, phải là luật.
        public static readonly string[] CultBook =
        {
            "<size=130%><b>LỄ CANH XÁC</b></size>\n\n<i>Đêm canh xác, người sống ngồi với người chết.</i>\n\nMỗi mảnh thịt khâu vào ngươi đều có chủ.\nĐêm đến, chủ nó ngồi đối diện ngươi, và đòi lại.\n\nAi thua thì để lại phần ấy trên bàn.",
            "Dâng <b>ba nhịp tim</b> mỗi vòng.\nGiọt đỏ là giá. Vòng đen là Sức.\n\nÚp hai lá vào ô. Gõ búa.\n\nSức lớn hơn, được một mũi khâu.\nBa mũi, ô ấy thuộc về ngươi.\n\nChiếm đủ ô, hay chiếm Tim, là thắng.\nCạn máu là thua.",
        };
        public const string DesmondSleep = "Ngoan. Ngủ đi. Mai sẽ đỡ đau hơn.";

        // ───── Trong trận với Lok ─────
        public static readonly string[] LokChoices1 = { "Lộc? Mày đấy à?", "Đây là đâu? Sao bọn mình lại ở đây?" };
        public const string LokSilent = "(Lộc không trả lời. Chỉ có hai bàn tay trắng bệch thò ra khỏi tay áo, chia bài.)";
        public static readonly string[] LokChoices2 = { "Nói gì đi chứ! Mày bị làm sao thế?", "(Im lặng, đánh tiếp)" };
        public const string LokPause = "(Tay Lộc khựng lại. Một nhịp thôi. Rồi chia tiếp, như chưa nghe thấy gì.)";

        /// Gọi đầu mỗi vòng của trận Lok. Flag chỉ được lưu ở checkpoint sau trận.
        public static IEnumerator MatchBeat(GameManager gm, int round)
        {
            var s = gm.Save;
            var ui = GameUI.I;
            if (round == 1 && !s.HasFlag("ch1.loc_talk1"))
            {
                s.SetFlag("ch1.loc_talk1");
                yield return ui.Choose(LokChoices1, i => s.SetFlag(i == 0 ? "ch1.loc_asked_name" : "ch1.loc_asked_where"));
                yield return ui.Line(null, LokSilent);
            }
            else if (round == 3 && !s.HasFlag("ch1.loc_talk2"))
            {
                s.SetFlag("ch1.loc_talk2");
                yield return ui.Choose(LokChoices2, i => s.SetFlag(i == 0 ? "ch1.loc_pressed" : "ch1.loc_silent"));
                yield return ui.Line(null, LokPause);
            }
        }
    }
}
