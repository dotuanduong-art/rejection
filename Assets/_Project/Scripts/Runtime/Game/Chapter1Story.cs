using System.Collections;

namespace Rejection
{
    /// Toàn bộ chữ của chương 1 theo Cốt truyện V4.1 (bản chốt 28/11): sửa chữ ở đây, không cần đụng logic.
    /// Câu nào đổi chữ thì phải tạo lại giọng (Audio/Voice/ch1/manifest.tsv), vì VoiceBank tra theo đúng câu.
    /// shortcut: thoại viết bằng code thay vì DialogueData SO; chuyển sang SO khi nhiều chương.
    public static class Chapter1Story
    {
        public const string Hans = "Nhân", Desmond = "Bác sĩ Đức", Loc = "Lộc";

        public static readonly string[] Ending =
        {
            "Đêm ấy, Nhân lại ngồi xuống bên cái bàn.",
            "Ghế bên kia, Lộc vẫn ngồi đó. Lặng im, như đang đợi.",
            "HẾT CHƯƠNG 1",
        };
        /// Kết chương khi thua trận 1 (Lộc giữ lại "bàn tay").
        public static readonly string[] EndingLost =
        {
            "Đêm ấy, Nhân lại ngồi xuống bên cái bàn.",
            "Ghế bên kia, Lộc vẫn ngồi đó, một bàn tay đặt sẵn trên mặt bàn, như đang đợi.",
            "HẾT CHƯƠNG 1",
        };

        public static string[] EndingFor(Rejection.Core.SaveData s) => s.HasFlag("ch1.lost_hand") ? EndingLost : Ending;

        // ───── Tờ nội quy (đặt trên bàn phòng khám; ông Đức không nhắc tới) ─────
        public static readonly string[] RuleNames =
        {
            "Nghe ai gọi tên mình từ trong tường, đừng trả lời. Trừ khi nhận ra tín hiệu của người quen.",
            "Không mở cái tiểu sành nào hiện ra trong gương, hay ở những hành lang không có thật.",
            "Khi đèn tắt, đừng đi theo tiếng hát ru trên gác xép.",
        };
        public static readonly string Rules =
            "<i>Gửi bệnh nhân.\nĐể cậu an toàn khi ở trong nhà tôi:</i>\n\n" +
            "1. " + RuleNames[0] + "\n\n2. " + RuleNames[1] + "\n\n3. " + RuleNames[2] + "\n\n<i>— Đ.</i>";
        // ───── Nhịp sợ ban ngày (docs/PACING.md) ─────
        public const string SightHall = "Vừa nãy... có người đứng ở đó.";
        public const string EchoSteps = "Có ai đi sau mình à?";
        public const string WetPrints = "Dấu chân trần... còn ướt.";
        public const string FlashlightFound = "Đèn pin... vẫn còn sáng.";
        public const string RulesThought = "Viết cái gì thế này... nhà này có ma à?";

        // ───── Đồng hồ phòng khám ─────
        public static readonly string[] Clock = { "Đồng hồ dừng ở chín giờ mười bảy.", "Kim giây không nhúc nhích. Như ai đó giữ nó lại." };

        // ───── Tỉnh dậy, gặp ông Đức ─────
        public const string WakeHurt = "Ư... đau quá. Đây là đâu thế này...";
        public const string DesmondHello = "Tỉnh rồi à. Tôi là Đức, bác sĩ. Xe các cậu lao xuống vực, tôi kéo được cậu lên.";
        public static readonly string[] IntroChoices = { "Bạn tôi đâu? Mọi người sao rồi?", "Người tôi... bị làm sao thế này?" };
        public static readonly string[] IntroAnswers =
        {
            "Các cậu ấy đang nghỉ ở mấy phòng khác. Đừng lo.",
            "Gãy, rách, dập đủ cả. Nằm yên vài hôm là đỡ.",
        };
        public const string DesmondStay = "Bão chưa tan, đường xuống núi bị lấp. Cậu cứ nằm nghỉ đi.";
        public const string NextMorning = "Sáng hôm sau.";
        public const string Morning = "Cả đêm không ai quay lại. Mấy đứa kia... đang nằm ở đâu trong cái nhà này?";

        // ───── Luật 1: giọng gọi tên trong tường (phòng khách) ─────
        public const string WallCall = "Nhân ơi...";
        public const string WallVoice = "Giọng trong tường";
        public static readonly string[] WallChoices = { "Ai đấy? Ai gọi tôi?", "(Im lặng)" };
        public const string WallSilent = "...Chắc mình nghe nhầm.";
        public const string HallLong = "Hành lang này... dài thế này từ bao giờ?";
        public const string HallKnock = "Tiếng gõ. Ba tiếng. Ở đâu đó phía trước.";
        public const string HallBack = "Hết rồi. Mọi thứ lại như cũ.";

        // ───── Luật 2: cái tiểu sành trong gương (phòng tắm tầng 2) ─────
        public const string MirrorStare = "Mặt mình... trong gương...";
        public const string MirrorChest = "Trong gương, sau lưng mình... có một cái tiểu sành.";
        public const string ChestWake = "Phòng khám...? Mình vừa ở trên lầu cơ mà.";

        // ───── Luật 3: tiếng hát ru trên gác xép khi đèn tắt ─────
        public const string Lullaby = "Ai đang hát... trên gác xép?";
        public static readonly string[] AtticMemory =
        {
            "<i>Một căn phòng nhỏ dưới mái. Ánh đèn dầu. Tiếng máy khâu đạp chân.</i>",
            "<color=#9E1A1A>Giọng đàn bà</color>   Ngủ đi con. Áo của con, mẹ khâu xong rồi.",
            "<i>Một bàn tay nhỏ thò ra từ dưới chăn. Rồi tất cả tối sầm.</i>",
        };
        public const string AtticAfter = "Cái gì vừa rồi... không phải ký ức của mình.";

        // ───── Lộc gọi từ phòng khóa (tầng 2) ─────
        public static readonly string[] LocCall =
        {
            "Nhân! Nhân ơi! Mày đấy à?",
            "Lộc?! Mày ở trong đó à?",
            "Tao tỉnh dậy đã ở đây rồi. Cửa không mở được. Tối lắm.",
            "Ông bác sĩ bảo mọi người đang nghỉ ở phòng khác...",
            "Tao chỉ nhớ đôi giày mày mua cho tao. Tao đi nó lên núi mà. Giờ chân trần, lạnh lắm.",
        };
        public const string LocDoorLocked = "Kẹt cứng. Lộc ơi, mày còn đấy không?";
        public const string LocDoorWait = "Tao vẫn đây. Đừng bỏ tao lại nhé.";

        // ───── Hộp giày (sảnh, cạnh cửa chính) ─────
        public const string Shoebox = "Hộp giày... đôi mình mua cho Lộc. Sao lại nằm ở đây?";
        // Tủ giày khóa số (đáp án 917: đồng hồ phòng khám dừng ở chín giờ mười bảy).
        public const string LockLook = "Cái khóa ba số. Bên dưới khắc hai chữ: \"Giờ ấy\".";
        public const string LockWonder = "Giờ ấy... giờ nào?";
        public const string LockWrong = "Không phải.";
        public const string LockOpen = "Cạch. Mở rồi.";
        public const string LockHint1 = "Giờ ấy... cái đêm đó là mấy giờ nhỉ.";
        public const string LockHint2 = "Hình như có cái đồng hồ nào đứng im...";

        // ───── Mất điện: ông Đức đi tuần hành lang tầng 2 ─────
        public const string PatrolWho = "<color=#9E1A1A>Bác sĩ Đức</color>   ...Ai đấy?";
        public const string PatrolCatch = "Tôi là bác sĩ. Bệnh nhân không ra khỏi phòng sau khi tắt đèn.";
        public static readonly string[] PatrolWake = { "Ông ta... đưa mình về tận giường à?", "Trên tủ có viên pin. Ai để đây vậy?" };
        public const string PatrolNear = "Tiếng giày... ông ta còn ở ngoài hành lang.";
        public const string KnockStop = "Suỵt... có người đang tới.";

        // ───── H1: tiệm giày dưới thị trấn, hai ngày trước ─────
        public const string H1Title = "Hai ngày trước.";
        public const string H1Price = "Một triệu tám? Đôi dép tổ ong của tao đi mười năm chưa hỏng.";
        public const string H1Pay = "Đi núi mà dép tổ ong à? Chọn đi, tao trả.";
        public const string H1Salary = "Mày trả cái gì. Lương mày còn thấp hơn tao.";
        public const string H1Picked = "Mình... chọn đôi này từ lúc nào nhỉ?";
        public const string H1Soft = "Êm! Êm thật mày ạ!";
        public const string H1Take = "Thế thì lấy.";
        public const string H1Thanks = "Cảm ơn. Mày tốt với tao quá. Từ bé đến giờ.";

        // ───── Ký ức bậc thềm (sau H1) ─────
        public static readonly string[] Porch =
        {
            "<i>Năm lớp ba. Bậc thềm sau trường. Đầu gối Nhân rớm máu.</i>",
            "<color=#9E1A1A>Lộc</color>   Đứa nào? Mai tao xử nó.",
            "<color=#9E1A1A>Lộc</color>   Sau này có chuyện gì, cứ gọi tao.",
            "<color=#9E1A1A>Lộc</color>   Gõ cửa ba cái. Ba cái là tao biết mày.",
        };

        // ───── Gõ cửa, gặp Lộc ─────
        public const string Knock = "Lộc. Tao đây.";
        public const string KnockBack = "<i>Ba tiếng gõ đáp lại. Rồi cái khóa tự bật.</i>";
        public const string LocAlive = "Lộc! Mày còn sống... Tao cứ tưởng...";
        public const string LocWhat = "Tưởng gì? Tao vẫn đây mà.";
        public const string LocShoes = "Giày của mày này. Đi vào rồi ra khỏi đây.";
        public const string LocDrive = "Tao nhớ tao đang lái. Mưa to lắm. Có cái gì lao ra giữa đường, tao đạp phanh...";
        public const string LocForget = "Rồi không nhớ gì nữa.";
        public static readonly string[] LocChoices = { "Không sao. Có tao đây rồi.", "Mày lạnh thế... Mày bị làm sao?" };
        public const string LocCold = "Lạnh lắm, Nhân ạ. Ngồi với tao một lúc đi.";

        // ───── Hết trận 1 (liên kết Bàn tay) ─────
        public const string MatchWon = "<i>Hai bàn tay Lộc rút khỏi mặt bàn. Một sợi chỉ đỏ căng ra giữa hai người, rồi chùng xuống.</i>";
        public const string MatchLost = "<i>Lộc đặt bàn tay lên mu bàn tay Nhân, và giữ ở đó. Rất lâu. Ấm. Sợi chỉ đỏ vẫn nối hai người.</i>";

        // ───── Tỉnh dậy trong phòng Lộc ─────
        public const string WokeLocRoom = "Mình ngủ thiếp đi ở đây à... Lộc?";
        public const string RedThread = "Sợi chỉ đỏ quấn quanh cổ tay. Thắt nút từ lúc nào?";
        public const string LocGone = "Đôi giày để lại ngay ngắn. Lộc đi đâu rồi?";
        public const string HandWarm = "Tay mình... vẫn còn ấm.";
        public const string HandCold = "Tay mình lạnh ngắt... như không còn là tay mình.";
        public static readonly string[] HandMemory =
        {
            "<i>Bậc thềm sau trường. Lộc chìa tay ra.</i>",
            "<color=#9E1A1A>Lộc</color>   Đứng dậy. Có tao kéo.",
        };

        // ───── Phòng Lộc ─────
        public static readonly string[] TornShirt = { "Mảnh vải áo, rách toạc. Áo Lộc mặc hôm đi núi.", "Mép rách còn ướt. Mùi mưa." };
        public static readonly string[] SeaShadow = { "Chỗ này từng treo một bức tranh. Vệt bạc màu còn in hình sóng biển.", "Lộc hay bảo lớn lên sẽ ra biển ở." };
        public static readonly string[] GroupPhoto = { "Ảnh chụp hồi bé. Cả bọn sáu đứa... không, bảy.", "Đứa thứ bảy mờ hết mặt. Một đứa con gái. Ai đây?" };

        // ───── Cái gối phòng khám: mảnh khăn cũ của Nhân ─────
        public const string PillowFeel = "Gối cộm cộm. Có gì bên trong.";
        public const string Fragment1 = "Một mảnh khăn len cũ, mép còn vết chỉ. Khăn của mình... hồi bé mình quàng nó suốt.";
        public const string Fragment1After = "Sao nó lại nằm trong gối nhà này?";

        // ───── Trong trận với Lộc ─────
        public static readonly string[] LokChoices1 = { "Lộc? Mày đấy à?", "Đây là đâu? Sao bọn mình lại ở đây?" };
        public const string LokSilent = "<i>Lộc không trả lời. Chỉ có hai bàn tay trắng bệch thò ra khỏi tay áo, chia bài.</i>";
        public static readonly string[] LokChoices2 = { "Nói gì đi chứ! Mày bị làm sao thế?", "(Im lặng, đánh tiếp)" };
        public const string LokPause = "<i>Tay Lộc khựng lại. Một nhịp thôi. Rồi chia tiếp, như chưa nghe thấy gì.</i>";

        /// Gọi đầu mỗi vòng của trận Lộc. Flag chỉ được lưu ở checkpoint sau trận.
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
