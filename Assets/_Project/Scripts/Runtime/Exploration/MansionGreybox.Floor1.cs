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
            Spawn("living", new Vector3(-5, 0, -4), -60);
            Spawn("shoebox", new Vector3(1.6f, 0, -7.4f), 0);
            Spawn("lokdoor", new Vector3(-11, F2, 2), 0);
            Spawn("after_match", new Vector3(-11.6f, F2, 5.2f), 30);   // tỉnh trên sàn phòng Lộc
        }

        /// Hai cầu thang. Chạy sau khi dựng tường ngoài để tường giếng thang đủ cao 2 tầng.
        void Stairs()
        {
            // Cầu thang lớn chữ U trong khoảng thông tầng: vế Đông lên phía Bắc, chiếu nghỉ áp tường Bắc sảnh,
            // vế Tây quay về Nam lên ban công. Gầm chiếu nghỉ là kho (cửa cao 0.9 m).
            Flight("MainStair_A", 0.6f, 2.5f, -7, 0, -1.5f, 1.7f);
            Block("MainLanding", -2.5f, 2.5f, -1.5f, 1, 1.7f);
            Flight("MainStair_B", -2.5f, -0.6f, -1.5f, 1.7f, -7.5f, F2);
            // Lan can chấn song: hai mép vế A, mép trong vế B, mép Đông và Tây chiếu nghỉ, khe giữa hai vế. Mép Tây vế B đã có lan can ban công tầng 2 phía trên.
            Rail(-0.65f, -1.5f, 0.65f, -1.5f, 1.7f);
            SlopeRail(0.65f, -7, 0, -1.5f, 1.7f);
            SlopeRail(2.45f, -7, 0, -1.5f, 1.7f);
            SlopeRail(-0.65f, -1.5f, 1.7f, -7.5f, F2);
            Rail(2.45f, -1.5f, 2.45f, 1, 1.7f);
            Rail(-2.45f, -1.5f, -2.45f, 1, 1.7f);
            // Vách chặn vô hình bên Tây vế B: chỉ để người chơi không bước hụt xuống gầm ban công, không dựng mặt tường lơ lửng.
            var side = Placeholder.Box("StairSide", root, new Vector3(-2.5f, 2.55f, -3.25f), new Vector3(0.1f, 1.7f, 8.5f), Color.clear, collider: true);
            side.GetComponent<Renderer>().enabled = false;
            // Dầm mép ban công và dải đai quanh khoảng thông tầng: che khe 10 cm giữa tường tầng 1 (đỉnh 3.2) và sàn tầng 2 (đáy 3.3).
            Wood(Placeholder.Box("BalconyBeam", root, new Vector3(2.5f, 3.1f, -3.25f), new Vector3(0.12f, 0.4f, 8.5f), Color.white));
            Wood(Placeholder.Box("BalconyBeam", root, new Vector3(0.95f, 3.1f, -7.5f), new Vector3(3.1f, 0.4f, 0.12f), Color.white));
            Wood(Placeholder.Box("GalleryBand", root, new Vector3(0, 3.2f, 1), new Vector3(8, 0.2f, 0.16f), Color.white));
            Wood(Placeholder.Box("GalleryBand", root, new Vector3(-4, 3.2f, -4), new Vector3(0.16f, 0.2f, 10), Color.white));
            Wood(Placeholder.Box("GalleryBand", root, new Vector3(4, 3.2f, -4), new Vector3(0.16f, 0.2f, 10), Color.white));
            // Cầu thang hậu: hẹp, tối, hai vế ngăn bằng vách.
            Flight("BackStair_A", 5.5f, 7, 3.6f, 0, 7.6f, 1.7f);
            Block("BackLanding", 4, 7, 7.6f, 9, 1.7f);
            Flight("BackStair_B", 4, 5.5f, 7.6f, 1.7f, 3.6f, F2);
            // Hai bóng ở giếng cầu thang hậu đã cháy: chỗ này chỉ đi được bằng đèn pin.
            DeadLamp(new Vector3(5.5f, 4.2f, 8.4f), LampKind.Bare);
            DeadLamp(new Vector3(6.2f, 2.6f, 3.4f), LampKind.Bare);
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
            var mattress = Model(M?.mattress, M?.mattressTex, "Mattress", r, new Vector3(-8.2f, 0.24f, 7.2f), 0, 0.22f, fitZ: 1.95f);
            if (mattress != null)
            {
                // Model nệm nằm ngang theo trục X: xoay cho chiều dài trùng khung giường (trục Z).
                var mb = WorldBounds(mattress);
                if (mb.size.x > mb.size.z) mattress.transform.RotateAround(mb.center, Vector3.up, 90);
            }
            else
                Placeholder.Box("Mattress", r, new Vector3(-8.2f, 0.32f, 7.2f), new Vector3(1f, 0.16f, 1.95f), new Color(0.55f, 0.52f, 0.48f));
            Splat(r, new Vector3(-8.1f, 0.47f, 6.9f), 0.9f, 20, true);
            Splat(r, new Vector3(-7.6f, 0.012f, 6.6f), 0.7f, 110, false);
            Model(M?.chair, M?.chairTex, "Chair", r, new Vector3(-3.7f, 0, 8.1f), 220, 0.9f);
            Model(M?.shelf, M?.shelfTex, "Shelf", r, new Vector3(-3.3f, 0, 6.6f), -90, 1.8f);
            if (Prop("sideTableDrawers", "Nightstand", r, new Vector3(-8.5f, 0, 5.7f), 90, 0.6f) == null)
                Placeholder.Box("Nightstand", r, new Vector3(-8.5f, 0.3f, 5.7f), new Vector3(0.5f, 0.6f, 0.45f), WoodC, collider: true);
            // Bàn viết sát tường Bắc: tờ nội quy ông Đức để lại (đọc từ phía Nam, cúi sát như sách).
            var desk = Prop("desk", "Desk", r, new Vector3(-4.7f, 0, 8.55f), 180, 0.745f, fitZ: 1.0f);
            // fitZ co model theo chiều dài nên mặt bàn thật thấp hơn 0.745: đặt đồ theo đỉnh bounds.
            float top = desk != null ? WorldBounds(desk).max.y - r.position.y : 0.745f;
            if (desk == null)
            {
                Placeholder.Box("Desk", r, new Vector3(-4.7f, 0.72f, 8.55f), new Vector3(1.0f, 0.05f, 0.6f), WoodC, collider: true);
                foreach (var (x, z) in new[] { (-5.15f, 8.3f), (-4.25f, 8.3f), (-5.15f, 8.8f), (-4.25f, 8.8f) })
                    Placeholder.Box("DeskLeg", r, new Vector3(x, 0.35f, z), new Vector3(0.05f, 0.7f, 0.05f), WoodC);
            }
            Prop("books", "Books", r, new Vector3(-5.05f, top, 8.7f), 15, 0.12f, false);
            Placeholder.Shape(PrimitiveType.Cylinder, "WaterCup", r, new Vector3(-4.35f, top + 0.05f, 8.6f), new Vector3(0.07f, 0.05f, 0.07f), new Color(0.7f, 0.75f, 0.78f));
            var sheet = new GameObject("Rules").transform;
            sheet.SetParent(r, false);
            sheet.localPosition = new Vector3(-4.8f, top + 0.012f, 8.5f);   // nhấc khỏi mặt bàn: sát quá thì z-fighting, rung đỉnh PS1 làm từng tam giác đen lóe
            sheet.localRotation = Quaternion.Euler(0, 4, 0);
            var paper = Placeholder.FlatQuad("Paper", sheet, Vector3.zero, new Vector2(0.21f, 0.29f));
            paper.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Placeholder.SetColor(paper, new Color(0.8f, 0.74f, 0.6f));
            var rulesText = Placeholder.FlatText("Text", sheet, new Vector3(0, 0.005f, -0.005f), Chapter1Story.Rules, 0.0085f, new Color(0.18f, 0.08f, 0.05f));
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

            // Đèn pin nằm cạnh tờ nội quy: nhặt là có đèn (F bật/tắt, pin có hạn).
            var torch = Story("FlashlightPickup", r, new Vector3(-4.4f, top + 0.024f, 8.38f), new Vector3(0.045f, 0.09f, 0.045f), new Color(0.15f, 0.15f, 0.16f), "Nhặt",
                new[] { Chapter1Story.FlashlightFound }, PrimitiveType.Cylinder);
            torch.transform.localRotation = Quaternion.Euler(90, 70, 0);
            Placeholder.Shape(PrimitiveType.Cylinder, "Head", torch.transform, new Vector3(0, 1.05f, 0), new Vector3(1.4f, 0.12f, 1.4f), new Color(0.3f, 0.3f, 0.3f));
            torch.setFlag = Flashlight.Flag;
            torch.hideAfter = true;
            torch.used += () => Flashlight.I?.Equip();
            // Model đèn pin (Quaternius, CC0) nằm ngang trên bàn; khối cũ chỉ còn làm collider.
            var torchModel = Prop("Torch_Quaternius", "TorchModel", r, new Vector3(-4.4f, top, 8.38f), 70, 0.17f, collider: false);   // dựng đứng, cao như đèn pin thật
            if (torchModel != null)
            {
                foreach (var tr in torch.GetComponentsInChildren<Renderer>()) tr.enabled = false;
                Gate(torchModel, null, Flashlight.Flag);
            }
            Gate(torch.gameObject, null, Flashlight.Flag);

            // Gối trên giường: cộm cộm; sau khi gặp Lộc thì xé ra có mảnh khăn cũ của Nhân (mảnh 1).
            pillow = Story("Pillow", r, new Vector3(-8.2f, 0.47f, 7.9f), new Vector3(0.55f, 0.12f, 0.32f), new Color(0.7f, 0.66f, 0.58f), "Xem");

            // Đồng hồ treo tường Tây, dừng ở 21:17 (giờ chiếc xe lao xuống vực).
            var clock = new GameObject("WallClock").transform;
            clock.SetParent(r, false);
            clock.localPosition = new Vector3(-8.92f, 2.1f, 5.2f);
            clock.localRotation = Quaternion.Euler(0, 90, 0);   // mặt quay vào phòng (+x)
            var dial = Placeholder.Shape(PrimitiveType.Cylinder, "Dial", clock, Vector3.zero, new Vector3(0.36f, 0.015f, 0.36f), new Color(0.78f, 0.72f, 0.6f));
            dial.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Placeholder.Shape(PrimitiveType.Cylinder, "Rim", clock, new Vector3(0, 0, 0.012f), new Vector3(0.4f, 0.012f, 0.4f), new Color(0.2f, 0.13f, 0.07f))
                .transform.localRotation = Quaternion.Euler(90, 0, 0);
            // Kim giờ gần số 9 (9:17 → 278.5° tính từ 12 giờ theo chiều kim), kim phút ở phút 17 (102°).
            foreach (var (deg, len) in new[] { (278.5f, 0.09f), (102f, 0.14f) })
            {
                var pivot = new GameObject("HandPivot").transform;
                pivot.SetParent(clock, false);
                pivot.localPosition = new Vector3(0, 0, -0.022f);
                pivot.localRotation = Quaternion.Euler(0, 0, -deg);
                Placeholder.Box("Hand", pivot, new Vector3(0, len / 2, 0), new Vector3(0.012f, len, 0.004f), new Color(0.08f, 0.06f, 0.05f));
            }
            AddStory(clock, new Vector3(0.4f, 0.4f, 0.1f), "Xem", Chapter1Story.Clock);
            pillow.usesHand = true;
            Dress(pillow, "pillow", 0.12f, fitZ: 0.55f);

            var tray = Story("SurgeryTray", r, new Vector3(-8.5f, 0.62f, 5.7f), new Vector3(0.4f, 0.03f, 0.28f), new Color(0.55f, 0.57f, 0.6f), "Xem",
                "Kéo, kim, cuộn chỉ. Máu khô bám đen ở mũi kim.", "...Máu của mình à?");
            tray.usesHand = false;

            Lamp(new Vector3(-7, H1 - 0.3f, 6.7f), 1.8f, new Color(1f, 0.78f, 0.55f), kind: LampKind.Pendant);
            Lamp(new Vector3(-7.4f, 1.7f, 7.4f), 0.6f, new Color(1f, 0.7f, 0.5f));   // đèn dầu đầu giường
        }

        void BackHall()
        {
            var r = Group("BackHallProps");
            // Bàn thờ nhỏ ở hốc giữa hành lang: nến đỏ là nguồn sáng chính.
            var altar = Placeholder.Box("Altar", r, new Vector3(-1.5f, 0.45f, 2.75f), new Vector3(0.9f, 0.9f, 0.4f), new Color(0.18f, 0.08f, 0.05f), collider: true);
            AddStory(altar.transform, null, "Xem", "Bát cơm cúng, đôi đũa cắm thẳng đứng giữa bát.", "Nén nhang vừa tàn. Trong nhà này còn ai nữa à?");
            if (Prop("detail-bowl", "Bowl", r, new Vector3(-1.5f, 0.9f, 2.75f), 0, 0.07f, collider: false, fitZ: 0.15f) == null)
                Placeholder.Shape(PrimitiveType.Cylinder, "Bowl", r, new Vector3(-1.5f, 0.95f, 2.75f), new Vector3(0.14f, 0.04f, 0.14f), new Color(0.8f, 0.78f, 0.72f));
            // Ngọn cơm vun và đôi đũa cắm thẳng đứng giữa bát (cơm cúng người chết).
            Placeholder.Shape(PrimitiveType.Sphere, "Rice", r, new Vector3(-1.5f, 0.99f, 2.75f), new Vector3(0.12f, 0.06f, 0.12f), new Color(0.92f, 0.9f, 0.84f));
            foreach (var dx in new[] { -0.008f, 0.008f })
            {
                var stick = Placeholder.Box("Chopstick", r, new Vector3(-1.5f + dx, 1.1f, 2.75f), new Vector3(0.007f, 0.24f, 0.007f), new Color(0.35f, 0.08f, 0.05f));
                stick.transform.localRotation = Quaternion.Euler(0, 0, dx * 250);   // hơi chụm đầu
            }
            // Hai ngọn nến đỏ hai bên bát cơm.
            Lamp(new Vector3(-1.82f, 1.05f, 2.8f), 0.3f, new Color(1f, 0.35f, 0.25f), flicker: true, kind: LampKind.Candle);
            Lamp(new Vector3(-1.18f, 1.05f, 2.8f), 0.3f, new Color(1f, 0.35f, 0.25f), flicker: true, kind: LampKind.Candle);
            hallLamps.Add(Lamp(new Vector3(-6, H1 - 0.3f, 2), 1.15f, new Color(1f, 0.75f, 0.5f), flicker: true, kind: LampKind.Bare));
            hallLamps.Add(Lamp(new Vector3(4, H1 - 0.3f, 2), 1.05f, new Color(1f, 0.75f, 0.5f), flicker: true, kind: LampKind.Bare));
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
            if (fridgeModel != null) fridge = AddStory(fridgeModel.transform, null, "Mở", "Tủ lạnh trống trơn. Chỉ có một chai nước.", "Mùi gì lạ thế... như thịt để lâu.");
            else
            {
                fridge = Story("Fridge", r, new Vector3(12.5f, 0.9f, 3.0f), new Vector3(0.8f, 1.8f, 0.7f), new Color(0.7f, 0.72f, 0.7f), "Mở",
                    "Tủ lạnh trống trơn. Chỉ có một chai nước.", "Mùi gì lạ thế... như thịt để lâu.");
                Placeholder.Box("Handle", fridge.transform, new Vector3(-0.42f, 0.1f, 0.3f), new Vector3(0.05f, 0.2f, 0.05f), new Color(0.3f, 0.3f, 0.3f));
            }
            fridge.setFlag = "ch1.fridge_open";
            fridge.usesHand = true;
            fridge.sound = M?.fridgeOpen;
            Splat(r, new Vector3(11.2f, 0.012f, 3.7f), 1.3f, 70, false);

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

            // Bộ bài in hình bộ phận cơ thể.
            var deck = Story("CardDeck", r, new Vector3(10.4f, 0.765f, 4.7f), new Vector3(0.07f, 0.03f, 0.1f), new Color(0.22f, 0.12f, 0.1f), "Xem",
                "Bộ bài gì lạ thế... không có số, chỉ in tay, mắt, lưỡi.", "Mép lá nào cũng khâu chỉ đỏ.");
            if (cardBack != null) { Placeholder.SetColor(deck.gameObject, Color.white); Placeholder.SetTexture(deck.gameObject, cardBack); }
            deck.GetComponent<BoxCollider>().size = new Vector3(2, 4, 2);

            var bottle = Story("WaterBottle", r, new Vector3(9.9f, 0.87f, 5.0f), new Vector3(0.07f, 0.11f, 0.07f), new Color(0.55f, 0.7f, 0.75f), "Uống",
                "Lạnh buốt. Cổ họng dịu đi một chút.", PrimitiveType.Cylinder);
            Dress(bottle, "soda-bottle", 0.24f);
            bottle.setFlag = "ch1.drank_water";
            bottle.usesHand = true;
            bottle.hideAfter = true;
            Gate(bottle.gameObject, "ch1.fridge_open", "ch1.drank_water");

            // Một bóng sợi đốt trên bàn bài.
            Lamp(new Vector3(10, H1 - 0.3f, 5.0f), 1.5f, new Color(0.8f, 0.88f, 1f), flicker: true, kind: LampKind.Bare);
            Lamp(new Vector3(12, 1.9f, 4.0f), 0.7f, new Color(0.7f, 0.85f, 1f));
        }

        void Living()
        {
            var r = Group("LivingProps");
            // Thánh giá treo ngược trên tường Bắc, ngay trước nhà nguyện kín: thanh ngang nằm thấp.
            var cross = new GameObject("InvertedCross").transform;
            cross.SetParent(r, false);
            cross.localPosition = new Vector3(-11, 1.7f, 0.9f);
            var crossModel = Prop("cross-wood", "Look", cross, new Vector3(0, -0.55f, 0), 180, 1.1f, collider: false);
            if (crossModel != null) crossModel.transform.RotateAround(cross.position, cross.forward, 180);   // treo ngược
            else
            {
                Placeholder.Box("Vertical", cross, Vector3.zero, new Vector3(0.09f, 1.1f, 0.06f), new Color(0.2f, 0.12f, 0.07f));
                Placeholder.Box("Bar", cross, new Vector3(0, -0.28f, 0), new Vector3(0.55f, 0.09f, 0.06f), new Color(0.2f, 0.12f, 0.07f));
            }
            AddStory(cross, new Vector3(0.6f, 1.2f, 0.2f), "Xem", "Cây thánh giá treo ngược.", "Treo thế này đâu phải để cầu bình an.");
            Placeholder.Box("CandleShelf", r, new Vector3(-11, 0.86f, 0.78f), new Vector3(0.5f, 0.04f, 0.24f), new Color(0.2f, 0.12f, 0.07f));
            Lamp(new Vector3(-11, 1.03f, 0.75f), 0.6f, new Color(1f, 0.65f, 0.4f), flicker: true, kind: LampKind.Candle);   // nến dưới thánh giá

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
            // Đồng hồ quả lắc đứng cạnh tranh (tiếng tích tắc phòng khách phát từ đây) và rèm kéo kín cửa sổ.
            Prop("Grandfathers_Clock_CreativeTrio", "GrandfatherClock", r, new Vector3(-12.6f, 0, -5.4f), 90, 2.0f);
            Prop("Curtains_Double_Quaternius", "Curtains", r, new Vector3(-8, 0, -8.85f), 0, 2.5f, collider: false);
            Splat(r, new Vector3(-9.8f, 0.012f, -0.2f), 1.1f, 40, false);
            var coffeeTable = Prop("tableCoffee", "CoffeeTable", r, new Vector3(-11, 0, -1.65f), 0, 0.445f, fitZ: 1.2f);
            if (coffeeTable == null)
                Placeholder.Box("CoffeeTable", r, new Vector3(-11, 0.22f, -1.65f), new Vector3(1.2f, 0.44f, 0.6f), WoodC, collider: true);

            // Lá bài test trên bàn nước (nhấc theo đỉnh bàn thật, sát quá thì z-fighting).
            float tableTop = coffeeTable != null ? WorldBounds(coffeeTable).max.y - r.position.y : 0.44f;
            var card = Placeholder.Box("TestCard", r, new Vector3(-11.2f, tableTop + 0.008f, -1.65f), new Vector3(0.07f, 0.003f, 0.1f), new Color(0.22f, 0.12f, 0.1f), collider: true);
            card.transform.localRotation = Quaternion.Euler(0, 23, 0);
            if (cardBack != null) { Placeholder.SetColor(card, Color.white); Placeholder.SetTexture(card, cardBack); }
            card.GetComponent<BoxCollider>().size = new Vector3(2, 30, 2);   // dễ nhắm hơn lá mỏng
            var pick = card.AddComponent<CardPickup>();
            pick.prompt = "Nhặt";
            pick.usesHand = true;
            pick.pickupId = "ch1.test_card";
            pick.cardId = testCardId;
            pick.checkpoint = "living";

            Lamp(new Vector3(-9, H1 - 0.3f, -3), 1.5f, new Color(0.95f, 0.7f, 0.5f), kind: LampKind.Pendant);
            Lamp(new Vector3(-12.75f, 1.9f, -2), 0.7f, new Color(1f, 0.6f, 0.4f), flicker: true, kind: LampKind.Sconce, yaw: 90);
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
            // Bóng đèn trần vỡ tung: phòng tối hẳn, kính văng khắp bàn và sàn.
            DeadLamp(new Vector3(8.5f, H1 - 0.3f, -4), LampKind.Pendant);
            var rnd = new System.Random(7);
            for (int i = 0; i < 12; i++)
            {
                float a = (float)rnd.NextDouble() * 6.28f, d = 0.2f + (float)rnd.NextDouble() * 1.6f;
                var at = new Vector3(8.5f + Mathf.Cos(a) * d, 0, -4 + Mathf.Sin(a) * d * 0.7f);
                bool onTable = Mathf.Abs(at.x - 8.5f) < 2.15f && Mathf.Abs(at.z + 4) < 0.58f;
                at.y = onTable ? 0.79f : 0.01f;
                var sh = Placeholder.Box("Glass", r, at, new Vector3(0.02f + (float)rnd.NextDouble() * 0.05f, 0.003f, 0.015f + (float)rnd.NextDouble() * 0.04f), new Color(0.55f, 0.6f, 0.58f));
                sh.transform.localRotation = Quaternion.Euler(0, (float)rnd.NextDouble() * 180, 0);
                sh.GetComponent<Renderer>().material.SetFloat("_Smoothness", 0.9f);
            }
            AddStory(Placeholder.Box("GlassPile", r, new Vector3(8.5f, 0.05f, -2.9f), new Vector3(0.6f, 0.1f, 0.4f), Color.clear, collider: true).transform, null, "Xem",
                "Bóng đèn nổ tung. Mảnh kính văng tới tận mặt bàn.", "Không ai quét dọn. Như thể chẳng ai còn ngồi ăn ở đây nữa.").GetComponent<Renderer>().enabled = false;
        }

        /// Tủ gỗ thấp 1.0×0.9×0.4 m áp tường, mặt quay +Z, kệ giữa cao 0.45 m. Cửa một cánh bản lề trái, ổ khóa số ở mép phải.
        void ShoeCabinet(Transform r, Vector3 at)
        {
            var g = new GameObject("ShoeCabinet").transform;
            g.SetParent(r, false);
            g.localPosition = at;
            const float W = 1.0f, H = 0.9f, D = 0.4f, t = 0.03f;
            var wood = new Color(0.26f, 0.16f, 0.1f);
            System.Action<string, Vector3, Vector3> panel = (n, c, sz) =>
            {
                var b = Placeholder.Box(n, g, c, sz, wood, collider: true);
                if (M != null && M.door != null) { Placeholder.SetColor(b, new Color(0.5f, 0.42f, 0.38f)); Placeholder.SetTexture(b, M.door, 0.15f); }
            };
            panel("Back", new Vector3(0, H / 2, -D / 2 + t / 2), new Vector3(W, H, t));
            panel("SideL", new Vector3(-W / 2 + t / 2, H / 2, 0), new Vector3(t, H, D));
            panel("SideR", new Vector3(W / 2 - t / 2, H / 2, 0), new Vector3(t, H, D));
            panel("Top", new Vector3(0, H - t / 2, 0), new Vector3(W, t, D));
            panel("Bottom", new Vector3(0, 0.06f, 0), new Vector3(W, t, D));
            panel("Shelf", new Vector3(0, 0.45f, 0), new Vector3(W - 2 * t, t, D - t));
            // Cánh cửa: bản lề ở mép trái mặt trước.
            var hinge = new GameObject("Hinge").transform;
            hinge.SetParent(g, false);
            hinge.localPosition = new Vector3(-W / 2, 0, D / 2 + 0.012f);
            var leaf = Placeholder.Box("Door", hinge, new Vector3(W / 2, H / 2, 0), new Vector3(W - 0.01f, H - 0.02f, 0.022f), wood, collider: true);
            if (M != null && M.door != null) { Placeholder.SetColor(leaf, new Color(0.55f, 0.46f, 0.4f)); Placeholder.SetTexture(leaf, M.door, 0.2f); }
            // Ổ khóa: thân đồng, ba vòng số, chữ khắc bên dưới.
            var lockT = new GameObject("CodeLock").transform;
            lockT.SetParent(hinge, false);
            lockT.localPosition = new Vector3(W - 0.12f, 0.55f, 0.02f);
            var brass = new Color(0.45f, 0.36f, 0.16f);
            Placeholder.Box("Body", lockT, Vector3.zero, new Vector3(0.09f, 0.11f, 0.03f), brass);
            Placeholder.Shape(PrimitiveType.Cylinder, "Shackle", lockT, new Vector3(0, 0.075f, -0.005f), new Vector3(0.05f, 0.025f, 0.012f), new Color(0.55f, 0.55f, 0.52f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
            for (int i = 0; i < 3; i++)
                Placeholder.Shape(PrimitiveType.Cylinder, "Wheel", lockT, new Vector3(-0.025f + i * 0.025f, 0.01f, 0.018f), new Vector3(0.02f, 0.008f, 0.02f), new Color(0.2f, 0.18f, 0.14f)).transform.localRotation = Quaternion.Euler(0, 0, 90);
            var carve = Placeholder.FlatText("Carving", lockT, new Vector3(0, -0.1f, 0.012f), "Giờ ấy", 0.035f, new Color(0.12f, 0.08f, 0.05f), font: Placeholder.ScrawlFont);
            carve.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var cl = leaf.AddComponent<CodeLock>();
            cl.prompt = "Xem ổ khóa";
            cl.usesHand = true;
            cl.doorHinge = hinge;
            cl.padlock = lockT.gameObject;
            cl.wrongClip = M?.doorLocked;
            cl.openClip = M?.doorOpen;
            ShoeCabinetLock = cl;
        }

        CodeLock ShoeCabinetLock;

        void Foyer()
        {
            var r = Group("FoyerProps");
            // Đèn chùm treo giữa khoảng thông tầng: mốc định hướng thấy từ cả hai tầng, một nửa bóng hỏng.
            var metal = new Color(0.16f, 0.14f, 0.12f);
            Placeholder.Box("ChandelierChain", r, new Vector3(0, 5.35f, -4.5f), new Vector3(0.03f, 2.1f, 0.03f), metal);
            if (Prop("Light_Chandelier_Quaternius", "Chandelier", r, new Vector3(0, 3.95f, -4.5f), 0, 0.75f, collider: false) == null)
                Placeholder.Box("Chandelier", r, new Vector3(0, 4.3f, -4.5f), new Vector3(0.9f, 0.08f, 0.9f), metal);
            foyerLamps.Add(Lamp(new Vector3(0, 4.1f, -4.5f), 2.8f, new Color(1f, 0.75f, 0.5f), flicker: true, range: 9, kind: LampKind.Chandelier));
            // Đèn tường thấp hai bên sảnh và đèn rọi chân dung ở chiếu nghỉ (kéo mắt lên cầu thang).
            foyerLamps.Add(Lamp(new Vector3(-3.8f, 2.3f, -6), 1.3f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Sconce, yaw: 90));
            foyerLamps.Add(Lamp(new Vector3(3.8f, 2.3f, -6), 1.3f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Sconce, yaw: -90));
            Lamp(new Vector3(0, 3.2f, 0.8f), 0.9f, new Color(1f, 0.7f, 0.45f), kind: LampKind.Sconce, yaw: 180);   // đèn rọi chân dung
            Lamp(new Vector3(-3.8f, F2 + 2, -4), 0.6f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Sconce, yaw: 90);
            Lamp(new Vector3(3.8f, F2 + 2, -4), 0.6f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Sconce, yaw: -90);

            // Chân dung gia đình trên tường chiếu nghỉ.
            var portrait = Placeholder.Box("Portrait", r, new Vector3(0, 2.6f, 0.93f), new Vector3(1.2f, 1.0f, 0.06f), new Color(0.22f, 0.15f, 0.06f), collider: true);
            var photo = Placeholder.Box("PortraitCanvas", r, new Vector3(0, 2.6f, 0.895f), new Vector3(1.05f, 0.85f, 0.01f), new Color(0.42f, 0.34f, 0.24f));
            if (M != null && M.familyPhoto != null) { Placeholder.SetColor(photo, new Color(0.8f, 0.76f, 0.7f)); Placeholder.SetTexture(photo, M.familyPhoto, 0.3f); }
            AddStory(portrait.transform, null, "Xem", "Ảnh gia đình. Ông Đức, một người đàn bà, một bé gái.", "Mặt người đàn bà bị cạo nát, cạo sâu tới lớp giấy.");

            // Tủ giày cạnh cửa chính, cửa tủ khóa ba số khắc "Giờ ấy" (917: giờ đồng hồ phòng khám dừng lại).
            // Hộp giày bên trong: đôi giày Nhân mua tặng Lộc.
            ShoeCabinet(r, new Vector3(1.6f, 0, -8.72f));
            shoebox = Story("Shoebox", r, new Vector3(1.6f, 0.54f, -8.74f), new Vector3(0.34f, 0.14f, 0.22f), new Color(0.55f, 0.42f, 0.28f), "Mở");
            shoebox.usesHand = true;
            Dress(shoebox, "cardboardBoxClosed", 0.14f, fitZ: 0.34f);
            if (shoebox.GetComponent<Renderer>().enabled)
                Placeholder.Box("Lid", shoebox.transform, new Vector3(0, 0.45f, 0), new Vector3(1.04f, 0.18f, 1.04f), new Color(0.42f, 0.3f, 0.2f));
            shoebox.hideAfter = true;
            Gate(shoebox.gameObject, "ch1.cabinet_open", "ch1.shoebox");
            Lamp(new Vector3(1.6f, 1.6f, -8.8f), 0.55f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Sconce);

            // Cửa kho gầm cầu thang: thấp, khóa (ch5).
            var store = Story("StoreDoor", r, new Vector3(0, 0.45f, -1.53f), new Vector3(0.7f, 0.9f, 0.04f), new Color(0.2f, 0.11f, 0.07f), "Mở",
                "Cửa kho dưới gầm cầu thang. Khóa.", "Cốc... cốc... Có gì đó đang gõ ở bên trong.");
            store.usesHand = true;
        }
    }
}
