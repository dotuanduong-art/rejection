using TMPro;
using UnityEngine;

namespace Rejection
{
    /// Tầng 1 (y = 0, trần 3.2) theo docs/LEVEL_DESIGN.md mục 1 và 7. x Đông, z Bắc, cửa chính ở tường Nam.
    public partial class MansionGreybox
    {
        const float H1 = 3.2f, F2 = 3.4f, H2 = 3.0f, Roof = 6.4f;

        void Floor1()
        {
            SetFloor(0, H1);
            Area("Clinic", -9, -3, 3, 9);
            Area("Surgery", -3, 4, 3, 9);
            Area("Kitchen", 7, 13, 1, 9);
            Area("BackHall", -9, 7, 1, 3);
            Area("Living", -13, -4, -9, 1);
            Area("Dining", 4, 13, -9, 1);
            Area("Chapel", -13, -9, 1, 9);
            Area("Foyer", -4, 4, -9, 1, ceiling: false);        // sảnh cao 2 tầng
            Area("BackStairWell", 4, 7, 3, 9, ceiling: false);  // giếng cầu thang hậu thông lên tầng 2

            WallX(3, -9, 4, (-7, DoorW), (0.5f, DoorW));   // x 4…7 để trống: lối vào cầu thang hậu
            WallZ(-9, 1, 9);                               // nhà nguyện kín: không cửa
            WallZ(-3, 3, 9, (6, DoorW));
            WallZ(7, 1, 3, (2, DoorW));
            WallX(1, -13, 13, (-6.5f, 1.2f), (-3.25f, 1.2f), (3.25f, 1.2f), (5.5f, DoorW), (10, DoorW));
            WallZ(-4, -9, 1, (-4, 1.2f));
            WallZ(4, -9, 1, (-4, 1.2f));

            LockedDoor("Door_Surgery", 0.5f, 0, 3, null);
            LockedDoor("Door_ClinicSurgery", -3, 0, 6, null, 90);   // cửa nối khóa, đêm nghe tiếng cưa
            LockedDoor("Door_Main", 0, 0, -9, null, 180);           // bão chặn, chỉ mở ở ending Sống Sót

            Clinic();
            BackHall();
            Kitchen();
            Living();
            Dining();
            Foyer();

            Spawn("room", new Vector3(-7, 0, 6.0f), 0);   // vừa tỉnh: nhìn về phía giường, ông Đức bước tới
            Spawn("morning", new Vector3(-7, 0, 6.0f), 180);
            Spawn("pill", new Vector3(-7.6f, 0, 6.2f), 240);
            Spawn("living", new Vector3(-5, 0, -4), -60);
            Spawn("kitchen", new Vector3(9.5f, 0, 6.4f), 180);
            Spawn("after_match", new Vector3(9.2f, 0, 6.0f), 160);
        }

        /// Hai cầu thang. Chạy sau khi dựng tường ngoài để tường giếng thang đủ cao 2 tầng.
        void Stairs()
        {
            // Cầu thang lớn chữ U trong khoảng thông tầng: vế Đông lên phía Bắc, chiếu nghỉ áp tường Bắc sảnh,
            // vế Tây quay về Nam lên ban công. Gầm chiếu nghỉ là kho (cửa cao 0.9 m).
            Flight("MainStair_A", 0.6f, 2.5f, -7, 0, -1.5f, 1.7f);
            Block("MainLanding", -2.5f, 2.5f, -1.5f, 1, 1.7f);
            Flight("MainStair_B", -2.5f, -0.6f, -1.5f, 1.7f, -7.5f, F2);
            Rail(-0.6f, -1.5f, 0.6f, -1.5f, 1.7f);
            // Cầu thang hậu: hẹp, tối, hai vế ngăn bằng vách.
            Flight("BackStair_A", 5.5f, 7, 3.6f, 0, 7.6f, 1.7f);
            Block("BackLanding", 4, 7, 7.6f, 9, 1.7f);
            Flight("BackStair_B", 4, 5.5f, 7.6f, 1.7f, 3.6f, F2);
            Lamp(new Vector3(5.5f, 4.2f, 8.4f), 0.5f, new Color(1f, 0.7f, 0.45f));
            Lamp(new Vector3(6.2f, 2.6f, 3.4f), 0.5f, new Color(1f, 0.7f, 0.45f));   // chân cầu thang hậu
        }

        // ───────────── Phòng ─────────────

        void Clinic()
        {
            var r = Group("ClinicProps");
            // Giường bệnh: khung sắt thấp, nệm ố máu (Nhân vừa được khâu trên đó).
            var steel = new Color(0.32f, 0.32f, 0.33f);
            Placeholder.Box("BedFrame", r, new Vector3(-8.2f, 0.2f, 7.2f), new Vector3(1.05f, 0.08f, 2.05f), steel, collider: true);
            foreach (var (x, z) in new[] { (-8.68f, 6.22f), (-7.72f, 6.22f), (-8.68f, 8.18f), (-7.72f, 8.18f) })
                Placeholder.Box("BedLeg", r, new Vector3(x, 0.1f, z), new Vector3(0.05f, 0.2f, 0.05f), steel);
            Placeholder.Box("Headboard", r, new Vector3(-8.2f, 0.55f, 8.22f), new Vector3(1.05f, 0.7f, 0.04f), steel);
            if (Model(M?.mattress, M?.mattressTex, "Mattress", r, new Vector3(-8.2f, 0.24f, 7.2f), 0, 0.22f, fitZ: 1.95f) == null)
                Placeholder.Box("Mattress", r, new Vector3(-8.2f, 0.32f, 7.2f), new Vector3(1f, 0.16f, 1.95f), new Color(0.55f, 0.52f, 0.48f));
            Splat(r, new Vector3(-8.1f, 0.47f, 6.9f), 0.9f, 20, true);
            Splat(r, new Vector3(-7.6f, 0.005f, 6.6f), 0.7f, 110, false);
            Model(M?.chair, M?.chairTex, "Chair", r, new Vector3(-3.7f, 0, 8.1f), 220, 0.9f);
            Model(M?.shelf, M?.shelfTex, "Shelf", r, new Vector3(-3.3f, 0, 6.6f), -90, 1.8f);
            if (Prop("sideTableDrawers", "Nightstand", r, new Vector3(-8.5f, 0, 5.7f), 90, 0.6f) == null)
                Placeholder.Box("Nightstand", r, new Vector3(-8.5f, 0.3f, 5.7f), new Vector3(0.5f, 0.6f, 0.45f), WoodC, collider: true);
            // Cốc thuốc ông Đức để sẵn sau cảnh đôi giày.
            pillCup = Story("PillCup", r, new Vector3(-8.4f, 0.67f, 5.6f), new Vector3(0.07f, 0.07f, 0.07f), new Color(0.85f, 0.85f, 0.8f), "Uống",
                "Đắng ngắt, đắng tới tận cuống lưỡi.", PrimitiveType.Cylinder);
            Dress(pillCup, "glass", 0.08f);
            pillCup.setFlag = "ch1.took_pill";
            pillCup.usesHand = true;
            pillCup.hideAfter = true;
            Gate(pillCup.gameObject, "ch1.saw_shoes", "ch1.took_pill");
            // Thua ô Tay: tay tự viết lên tường lúc Nhân ngủ (Q12).
            var scrawl = Placeholder.FlatText("Scrawl", r, new Vector3(-6.5f, 1.5f, 8.93f), "TAY TAO LA\nTAY MAY", 0.4f, new Color(0.45f, 0.02f, 0.02f), font: Placeholder.ScrawlFont);
            scrawl.transform.localRotation = Quaternion.identity;
            Gate(scrawl.gameObject, "ch1.lost_hand", null);

            // Bàn viết sát tường Bắc: tờ nội quy ông Đức để lại (đọc từ phía Nam, cúi sát như sách).
            if (Prop("desk", "Desk", r, new Vector3(-4.7f, 0, 8.55f), 180, 0.745f, fitZ: 1.0f) == null)
            {
                Placeholder.Box("Desk", r, new Vector3(-4.7f, 0.72f, 8.55f), new Vector3(1.0f, 0.05f, 0.6f), WoodC, collider: true);
                foreach (var (x, z) in new[] { (-5.15f, 8.3f), (-4.25f, 8.3f), (-5.15f, 8.8f), (-4.25f, 8.8f) })
                    Placeholder.Box("DeskLeg", r, new Vector3(x, 0.35f, z), new Vector3(0.05f, 0.7f, 0.05f), WoodC);
            }
            Prop("books", "Books", r, new Vector3(-5.05f, 0.745f, 8.7f), 15, 0.12f, false);
            Placeholder.Shape(PrimitiveType.Cylinder, "WaterCup", r, new Vector3(-4.35f, 0.8f, 8.6f), new Vector3(0.07f, 0.05f, 0.07f), new Color(0.7f, 0.75f, 0.78f));
            var sheet = new GameObject("Rules").transform;
            sheet.SetParent(r, false);
            sheet.localPosition = new Vector3(-4.8f, 0.746f, 8.5f);
            sheet.localRotation = Quaternion.Euler(0, 4, 0);
            var paper = Placeholder.FlatQuad("Paper", sheet, Vector3.zero, new Vector2(0.21f, 0.29f));
            paper.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Placeholder.SetColor(paper, new Color(0.8f, 0.74f, 0.6f));
            var rulesText = Placeholder.FlatText("Text", sheet, new Vector3(0, 0.002f, -0.005f), Chapter1Story.Rules, 0.0085f, new Color(0.18f, 0.08f, 0.05f));
            rulesText.textWrappingMode = TextWrappingModes.Normal;
            rulesText.alignment = TextAlignmentOptions.Left;
            rulesText.rectTransform.sizeDelta = new Vector2(0.18f, 0.26f);
            var sheetHit = sheet.gameObject.AddComponent<BoxCollider>();
            sheetHit.center = new Vector3(0, 0.03f, 0);
            sheetHit.size = new Vector3(0.3f, 0.08f, 0.36f);
            var sheetView = new GameObject("ReadView").transform;
            sheetView.SetParent(sheet, false);
            sheetView.localPosition = new Vector3(0, 0.33f, -0.05f);
            sheetView.localRotation = Quaternion.LookRotation(new Vector3(0, -0.33f, 0.05f), Vector3.forward);
            var rules = sheet.gameObject.AddComponent<Readable>();
            rules.sound = M?.paperRustle;
            rules.prompt = "Đọc";
            rules.view = sheetView;
            rules.readFlag = "ch1.read_rules";
            rules.afterLine = Chapter1Story.RulesThought;

            // Gối trên giường: cộm cộm, xé ra có mảnh áo vá 1.
            pillow = Story("Pillow", r, new Vector3(-8.2f, 0.47f, 7.9f), new Vector3(0.55f, 0.12f, 0.32f), new Color(0.7f, 0.66f, 0.58f), "Xé");
            Dress(pillow, "pillow", 0.12f);
            pillow.usesHand = true;

            var tray = Story("SurgeryTray", r, new Vector3(-8.5f, 0.62f, 5.7f), new Vector3(0.4f, 0.03f, 0.28f), new Color(0.55f, 0.57f, 0.6f), "Xem",
                "Kéo, kim, cuộn chỉ. Máu khô bám đen ở mũi kim.", "...Máu của mình à?");
            tray.usesHand = false;

            Lamp(new Vector3(-7, H1 - 0.3f, 6.7f), 1.6f, new Color(1f, 0.78f, 0.55f));
            Lamp(new Vector3(-7.4f, 1.7f, 7.4f), 0.6f, new Color(1f, 0.7f, 0.5f));   // đèn dầu đầu giường
        }

        void BackHall()
        {
            var r = Group("BackHallProps");
            // Bàn thờ nhỏ ở hốc giữa hành lang: nến đỏ là nguồn sáng chính.
            var altar = Placeholder.Box("Altar", r, new Vector3(-1.5f, 0.45f, 2.75f), new Vector3(0.9f, 0.9f, 0.4f), new Color(0.18f, 0.08f, 0.05f), collider: true);
            AddStory(altar.transform, null, "Xem", "Bát cơm cúng, đôi đũa cắm thẳng đứng giữa bát.", "Nén nhang vừa tàn. Trong nhà này còn ai nữa à?");
            Placeholder.Shape(PrimitiveType.Cylinder, "Bowl", r, new Vector3(-1.5f, 0.95f, 2.75f), new Vector3(0.14f, 0.04f, 0.14f), new Color(0.8f, 0.78f, 0.72f));
            Lamp(new Vector3(-1.5f, 1.2f, 2.5f), 0.5f, new Color(1f, 0.35f, 0.25f), flicker: true);
            hallLamps.Add(Lamp(new Vector3(-6, H1 - 0.3f, 2), 1.0f, new Color(1f, 0.75f, 0.5f), flicker: true));
            hallLamps.Add(Lamp(new Vector3(4, H1 - 0.3f, 2), 0.9f, new Color(1f, 0.75f, 0.5f), flicker: true));
        }

        void Kitchen()
        {
            var r = Group("KitchenProps");
            // Tủ bếp: 4 khối Kenney nối dọc tường Tây (cao 0.9 m như khối cũ, mặt trên vẫn đặt được sổ).
            bool counter = true;
            for (int i = 0; i < 4 && counter; i++) counter = Prop("kitchenCabinet", "Counter", r, new Vector3(7.35f, 0, 3.0f + i * 0.8f), 90, 0.9f) != null;
            if (!counter) Placeholder.Box("Counter", r, new Vector3(7.35f, 0.45f, 4.4f), new Vector3(0.6f, 0.9f, 3.2f), new Color(0.35f, 0.33f, 0.3f), collider: true);
            if (Prop("kitchenSink", "Sink", r, new Vector3(9, 0, 8.65f), 180, 0.9f) == null)
                Placeholder.Box("Sink", r, new Vector3(9, 0.45f, 8.65f), new Vector3(1.4f, 0.9f, 0.6f), new Color(0.4f, 0.4f, 0.38f), collider: true);
            if (Prop("kitchenStove", "Stove", r, new Vector3(12.3f, 0, 8.5f), 180, 0.9f) == null)
                Placeholder.Box("Stove", r, new Vector3(12.3f, 0.45f, 8.5f), new Vector3(1.2f, 0.9f, 0.7f), new Color(0.12f, 0.11f, 0.1f), collider: true);
            var fridgeModel = Model(M?.fridge, M?.fridgeTex, "Fridge", r, new Vector3(12.4f, 0, 2.95f), 0, 1.8f);
            StoryInteractable fridge;
            if (fridgeModel != null) fridge = AddStory(fridgeModel.transform, null, "Mở", "Tủ lạnh trống trơn. Chỉ có một quả táo với chai nước.", Chapter1Story.FridgeRule);
            else
            {
                fridge = Story("Fridge", r, new Vector3(12.5f, 0.9f, 3.0f), new Vector3(0.8f, 1.8f, 0.7f), new Color(0.7f, 0.72f, 0.7f), "Mở",
                    "Tủ lạnh trống trơn. Chỉ có một quả táo với chai nước.", Chapter1Story.FridgeRule);
                Placeholder.Box("Handle", fridge.transform, new Vector3(-0.42f, 0.1f, 0.3f), new Vector3(0.05f, 0.2f, 0.05f), new Color(0.3f, 0.3f, 0.3f));
            }
            fridge.setFlag = "ch1.fridge_open";
            fridge.usesHand = true;
            fridge.sound = M?.fridgeOpen;
            Splat(r, new Vector3(11.2f, 0.005f, 3.7f), 1.3f, 70, false);

            if (Prop("table", "Table", r, new Vector3(10, 0, 4.8f), 0, 0.75f) == null)
            {
                Placeholder.Box("Table", r, new Vector3(10, 0.72f, 4.8f), new Vector3(1.6f, 0.06f, 0.9f), WoodC, collider: true);
                foreach (var (x, z) in new[] { (9.3f, 5.15f), (10.7f, 5.15f), (9.3f, 4.45f), (10.7f, 4.45f) })
                    Placeholder.Box("Leg", r, new Vector3(x, 0.35f, z), new Vector3(0.06f, 0.7f, 0.06f), WoodC);
            }
            if (Model(M?.chair, M?.chairTex, "Chair", r, new Vector3(10, 0, 5.75f), 180, 0.9f) == null)
                Placeholder.Box("Chair", r, new Vector3(10, 0.45f, 5.65f), new Vector3(0.45f, 0.06f, 0.45f), WoodC, collider: true);
            Model(M?.shelf, M?.shelfTex, "Shelf", r, new Vector3(12.75f, 0, 6.2f), -90, 1.7f);
            // Nồi trên nóc kệ: lần đầu vào bếp nó rơi (cú hù nhỏ trong ScareDirector).
            pot = (Prop("pot", "Pot", r, new Vector3(12.7f, 1.69f, 6.2f), 0, 0.2f, false)
                   ?? Placeholder.Shape(PrimitiveType.Cylinder, "Pot", r, new Vector3(12.7f, 1.78f, 6.2f), new Vector3(0.28f, 0.09f, 0.28f), new Color(0.22f, 0.22f, 0.22f))).transform;
            kitchenCeiling = Spawn("kitchen_ceiling", new Vector3(10, H1, 5), 0);

            // Bộ bài in hình bộ phận cơ thể.
            var deck = Story("CardDeck", r, new Vector3(10.4f, 0.765f, 4.7f), new Vector3(0.07f, 0.03f, 0.1f), new Color(0.22f, 0.12f, 0.1f), "Xem",
                "Bộ bài gì lạ thế... không có số, chỉ in tay, mắt, lưỡi.", "Mép lá nào cũng khâu chỉ đỏ.");
            if (cardBack != null) { Placeholder.SetColor(deck.gameObject, Color.white); Placeholder.SetTexture(deck.gameObject, cardBack); }
            deck.GetComponent<BoxCollider>().size = new Vector3(2, 4, 2);

            // Sách Khâu: cuốn kinh mở sẵn trên bàn, chữ viết thẳng lên hai trang (đọc từ phía ghế, +z).
            var book = new GameObject("CultBook").transform;
            book.SetParent(r, false);
            book.localPosition = new Vector3(9.95f, 0.75f, 4.74f);
            book.localRotation = Quaternion.Euler(0, 186, 0);   // quay mặt về phía người chơi, lệch nhẹ cho tự nhiên
            var leather = Placeholder.Box("Cover", book, new Vector3(0, 0.012f, 0), new Vector3(0.52f, 0.024f, 0.36f), new Color(0.3f, 0.06f, 0.05f));
            if (M != null) Placeholder.SetTexture(leather, M.bookCover, 0.25f);
            var ink = new Color(0.24f, 0.05f, 0.03f);
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -0.126f : 0.126f;   // trái/phải theo góc nhìn người chơi
                Placeholder.Box("Leaves", book, new Vector3(x, 0.033f, 0), new Vector3(0.245f, 0.018f, 0.34f), new Color(0.78f, 0.7f, 0.56f));
                var page = Placeholder.FlatQuad("Page", book, new Vector3(x, 0.0425f, 0), new Vector2(0.244f, 0.338f));
                page.transform.localRotation = Quaternion.Euler(90, 0, i == 0 ? 3 : -3);   // trang hơi võng về gáy
                if (M != null) Placeholder.SetTexture(page, M.bookPage, 0.05f);
                var text = Placeholder.FlatText("Text", book, new Vector3(x, 0.046f, -0.012f), Chapter1Story.CultBook[i], 0.0135f, ink);
                text.textWrappingMode = TextWrappingModes.Normal;
                text.alignment = i == 0 ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;   // giữa trang, tránh mép cháy
                text.rectTransform.sizeDelta = new Vector2(0.18f, 0.27f);
            }
            Placeholder.Box("Spine", book, new Vector3(0, 0.043f, 0), new Vector3(0.008f, 0.004f, 0.34f), new Color(0.12f, 0.03f, 0.02f));
            var hit = book.gameObject.AddComponent<BoxCollider>();
            hit.center = new Vector3(0, 0.06f, 0);
            hit.size = new Vector3(0.6f, 0.15f, 0.42f);
            var view = new GameObject("ReadView").transform;
            view.SetParent(book, false);
            view.localPosition = new Vector3(0, 0.36f, -0.06f);
            view.localRotation = Quaternion.LookRotation(new Vector3(0, -0.36f, 0.06f), Vector3.forward);
            var readable = book.gameObject.AddComponent<Readable>();
            readable.sound = M?.paperRustle;
            readable.prompt = "Đọc";
            readable.view = view;
            readable.readFlag = "ch1.read_cult_book";

            // Táo và chai nước chỉ xuất hiện trên bàn sau khi mở tủ lạnh.
            apple = Story("Apple", r, new Vector3(9.6f, 0.79f, 4.9f), new Vector3(0.09f, 0.09f, 0.09f), new Color(0.5f, 0.04f, 0.05f), "Cắn",
                new string[0], PrimitiveType.Sphere);
            apple.setFlag = "ch1.ate_apple";   // Chapter1Director chạy cảnh ngã gục → H1 → trận
            apple.usesHand = true;
            apple.GetComponent<SphereCollider>().radius = 1.2f;
            Dress(apple, "apple", 0.09f);
            Gate(apple.gameObject, "ch1.fridge_open", "ch1.ate_apple");

            var bottle = Story("WaterBottle", r, new Vector3(9.9f, 0.87f, 5.0f), new Vector3(0.07f, 0.11f, 0.07f), new Color(0.55f, 0.7f, 0.75f), "Uống",
                "Lạnh buốt. Cổ họng dịu đi một chút.", PrimitiveType.Cylinder);
            Dress(bottle, "soda-bottle", 0.24f);
            bottle.setFlag = "ch1.drank_water";
            bottle.usesHand = true;
            bottle.hideAfter = true;
            Gate(bottle.gameObject, "ch1.fridge_open", "ch1.drank_water");

            // Một bóng sợi đốt trên bàn bài.
            Lamp(new Vector3(10, H1 - 0.3f, 5.0f), 1.4f, new Color(0.8f, 0.88f, 1f), flicker: true);
            Lamp(new Vector3(12, 1.9f, 4.0f), 0.7f, new Color(0.7f, 0.85f, 1f));
        }

        void Living()
        {
            var r = Group("LivingProps");
            // Thánh giá treo ngược trên tường Bắc, ngay trước nhà nguyện kín: thanh ngang nằm thấp.
            var cross = new GameObject("InvertedCross").transform;
            cross.SetParent(r, false);
            cross.localPosition = new Vector3(-11, 1.7f, 0.9f);
            Placeholder.Box("Vertical", cross, Vector3.zero, new Vector3(0.09f, 1.1f, 0.06f), new Color(0.2f, 0.12f, 0.07f));
            Placeholder.Box("Bar", cross, new Vector3(0, -0.28f, 0), new Vector3(0.55f, 0.09f, 0.06f), new Color(0.2f, 0.12f, 0.07f));
            AddStory(cross, new Vector3(0.6f, 1.2f, 0.2f), "Xem", "Cây thánh giá treo ngược.", "Treo thế này đâu phải để cầu bình an.");
            Lamp(new Vector3(-11, 0.9f, 0.5f), 0.6f, new Color(1f, 0.65f, 0.4f), flicker: true);   // nến dưới thánh giá

            // Tranh quái đản trên tường Tây: người khâu từ nhiều mảnh.
            var frame = Placeholder.Box("Painting", r, new Vector3(-12.91f, 1.55f, -4), new Vector3(0.06f, 1.3f, 1.0f), new Color(0.22f, 0.15f, 0.06f), collider: true).transform;
            var canvas = Placeholder.Box("Canvas", r, new Vector3(-12.875f, 1.55f, -4), new Vector3(0.01f, 1.12f, 0.84f), new Color(0.32f, 0.08f, 0.06f));
            if (M != null && M.painting != null) { Placeholder.SetColor(canvas, new Color(0.85f, 0.8f, 0.78f)); Placeholder.SetTexture(canvas, M.painting, 0.35f); }
            AddStory(frame, Vector3.one, "Xem", "Tranh vẽ một người ghép từ nhiều mảnh, đường khâu chằng chịt.", "Mình đứng chỗ nào, mắt nó cũng nhìn theo.");

            if (Model(M?.couch, M?.couchTex, "Couch", r, new Vector3(-11, 0, -3.2f), 0, 0.85f) == null)
            {
                Placeholder.Box("Sofa", r, new Vector3(-11, 0.25f, -3.15f), new Vector3(2.2f, 0.5f, 0.8f), new Color(0.28f, 0.08f, 0.08f), collider: true);
                Placeholder.Box("SofaBack", r, new Vector3(-11, 0.7f, -3.5f), new Vector3(2.2f, 0.5f, 0.15f), new Color(0.28f, 0.08f, 0.08f), collider: true);
            }
            Model(M?.chair, M?.chairTex, "Armchair", r, new Vector3(-8.9f, 0, -2.2f), -120, 0.9f);
            Model(M?.shelf, M?.shelfTex, "Bookshelf", r, new Vector3(-12.6f, 0, -7), 90, 1.9f);
            Model(M?.vase, M?.vaseTex, "Vase", r, new Vector3(-12.5f, 0, 0.4f), 0, 0.55f);
            Splat(r, new Vector3(-9.8f, 0.005f, -0.2f), 1.1f, 40, false);
            if (Prop("tableCoffee", "CoffeeTable", r, new Vector3(-11, 0, -1.65f), 0, 0.445f, fitZ: 1.2f) == null)
                Placeholder.Box("CoffeeTable", r, new Vector3(-11, 0.22f, -1.65f), new Vector3(1.2f, 0.44f, 0.6f), WoodC, collider: true);
            Prop("rugRectangle", "Rug", r, new Vector3(-10.6f, 0.002f, -2), 0, 0.02f, false, fitZ: 3.0f);

            // Lá bài test trên bàn nước.
            var card = Placeholder.Box("TestCard", r, new Vector3(-11.2f, 0.447f, -1.65f), new Vector3(0.07f, 0.003f, 0.1f), new Color(0.22f, 0.12f, 0.1f), collider: true);
            card.transform.localRotation = Quaternion.Euler(0, 23, 0);
            if (cardBack != null) { Placeholder.SetColor(card, Color.white); Placeholder.SetTexture(card, cardBack); }
            card.GetComponent<BoxCollider>().size = new Vector3(2, 30, 2);   // dễ nhắm hơn lá mỏng
            var pick = card.AddComponent<CardPickup>();
            pick.prompt = "Nhặt";
            pick.usesHand = true;
            pick.pickupId = "ch1.test_card";
            pick.cardId = testCardId;
            pick.checkpoint = "living";

            Lamp(new Vector3(-9, H1 - 0.3f, -3), 1.3f, new Color(0.95f, 0.7f, 0.5f));
            Lamp(new Vector3(-12, 1.8f, -2), 0.6f, new Color(1f, 0.6f, 0.4f), flicker: true);
        }

        void Dining()
        {
            var r = Group("DiningProps");
            // Bàn dài bảy ghế. Ghế thứ bảy ở đầu bàn luôn kéo ra.
            Placeholder.Box("LongTable", r, new Vector3(8.5f, 0.75f, -4), new Vector3(4.4f, 0.06f, 1.2f), WoodC, collider: true);
            foreach (var (x, z) in new[] { (6.45f, -4.5f), (10.55f, -4.5f), (6.45f, -3.5f), (10.55f, -3.5f) })
                Placeholder.Box("Leg", r, new Vector3(x, 0.36f, z), new Vector3(0.07f, 0.72f, 0.07f), WoodC);
            var seats = new[] { (7f, -4.85f, 0f), (8.5f, -4.85f, 0f), (10f, -4.85f, 0f), (7f, -3.15f, 180f), (8.5f, -3.15f, 180f), (10f, -3.15f, 180f), (11.6f, -3.7f, -70f) };
            foreach (var (x, z, yaw) in seats)
                if (Model(M?.chair, M?.chairTex, "DiningChair", r, new Vector3(x, 0, z), yaw, 0.95f) == null)
                    Placeholder.Box("DiningChair", r, new Vector3(x, 0.45f, z), new Vector3(0.45f, 0.06f, 0.45f), WoodC, collider: true);
            AddStory(r.GetChild(0), null, "Xem", "Bàn bảy ghế. Bọn mình đi có sáu người.", "Ghế đầu bàn bị kéo lệch ra, như vừa có ai đứng dậy.");
            Lamp(new Vector3(8.5f, H1 - 0.3f, -4), 1.0f, new Color(1f, 0.72f, 0.48f));
        }

        void Foyer()
        {
            var r = Group("FoyerProps");
            // Đèn chùm treo giữa khoảng thông tầng: mốc định hướng thấy từ cả hai tầng, một nửa bóng hỏng.
            var metal = new Color(0.16f, 0.14f, 0.12f);
            Placeholder.Box("ChandelierChain", r, new Vector3(0, 5.35f, -4.5f), new Vector3(0.03f, 2.1f, 0.03f), metal);
            Placeholder.Box("Chandelier", r, new Vector3(0, 4.3f, -4.5f), new Vector3(0.9f, 0.08f, 0.9f), metal);
            Lamp(new Vector3(0, 4.1f, -4.5f), 2.6f, new Color(1f, 0.75f, 0.5f), flicker: true, range: 9);
            // Đèn tường thấp hai bên sảnh và đèn rọi chân dung ở chiếu nghỉ (kéo mắt lên cầu thang).
            Lamp(new Vector3(-3.8f, 2.3f, -6), 1.2f, new Color(1f, 0.72f, 0.48f));
            Lamp(new Vector3(3.8f, 2.3f, -6), 1.2f, new Color(1f, 0.72f, 0.48f));
            Lamp(new Vector3(0, 2.6f, 0.3f), 0.9f, new Color(1f, 0.7f, 0.45f));
            Lamp(new Vector3(-3.8f, F2 + 2, -4), 0.5f, new Color(1f, 0.72f, 0.48f));
            Lamp(new Vector3(3.8f, F2 + 2, -4), 0.5f, new Color(1f, 0.72f, 0.48f));

            // Chân dung gia đình trên tường chiếu nghỉ.
            var portrait = Placeholder.Box("Portrait", r, new Vector3(0, 2.9f, 0.93f), new Vector3(1.2f, 1.0f, 0.06f), new Color(0.22f, 0.15f, 0.06f), collider: true);
            Placeholder.Box("PortraitCanvas", r, new Vector3(0, 2.9f, 0.895f), new Vector3(1.05f, 0.85f, 0.01f), new Color(0.42f, 0.34f, 0.24f));
            AddStory(portrait.transform, null, "Xem", "Ảnh gia đình. Ông Đức, một người đàn bà, một thằng bé.", "Mặt người đàn bà bị cạo nát, cạo sâu tới lớp giấy.");

            // Cửa kho gầm cầu thang: thấp, khóa (ch5).
            var store = Story("StoreDoor", r, new Vector3(0, 0.45f, -1.53f), new Vector3(0.7f, 0.9f, 0.04f), new Color(0.2f, 0.11f, 0.07f), "Mở",
                "Cửa kho dưới gầm cầu thang. Khóa.", "Cốc... cốc... Có gì đó đang gõ ở bên trong.");
            store.usesHand = true;
        }
    }
}
