using UnityEngine;

namespace Rejection
{
    /// Tầng 2 (y = 3.4, trần 3.0) và gác xép (y = 6.6) theo docs/LEVEL_DESIGN.md mục 2, 3, 7.
    public partial class MansionGreybox
    {
        void Floor2()
        {
            SetFloor(F2, H2);
            Area("LocRoom", -13, -9, 3, 9);
            Area("MyRoom", -9, -5, 3, 9);
            Area("ThienRoom", -5, 0, 3, 9);
            Area("VyRoom", 0, 4, 3, 9);
            Area("AnRoom", 7, 13, 3, 9);
            Area("Corridor", -13, 13, 1, 3);
            Area("Master", -13, -4, -9, 1);
            Area("Bath", 4, 13, -3, 1);
            Area("Sewing", 4, 13, -9, -3);
            // Ban công chữ U quanh khoảng thông tầng (phía Bắc là chiếu nghỉ cầu thang lớn).
            Area("BalconyW", -4, -2.5f, -9, 1, ceiling: false);
            Area("BalconyE", 2.5f, 4, -9, 1, ceiling: false);
            Area("BalconyS", -2.5f, 2.5f, -9, -7.5f, ceiling: false);
            Area("FoyerTop", -4, 4, -9, 1, floor: false);
            Area("BackStairPad", 4, 5.5f, 3, 3.6f, ceiling: false);
            Area("BackStairTop", 4, 7, 3, 9, floor: false);

            // Cửa 5 (phòng Ân) xây bít: tường liền, gạch dán lên mặt hành lang.
            WallX(3, -13, 13, (-11, DoorW), (-7, DoorW), (-2.5f, DoorW), (2, DoorW), (4.75f, 1.4f));
            WallZ(-9, 3, 9);
            WallZ(-5, 3, 9);
            WallZ(0, 3, 9);
            WallX(1, -13, -4, (-8, DoorW));
            WallX(1, 4, 13, (8.5f, DoorW));
            WallZ(-4, -9, 1);
            WallZ(4, -9, 1, (-6, DoorW));
            WallX(-3, 4, 13);

            Rail(-2.5f, -7.5f, -2.5f, 1, F2);
            Rail(2.5f, -7.5f, 2.5f, 1, F2);
            Rail(-0.65f, -7.5f, 2.5f, -7.5f, F2);   // x −2.5…−0.65 là đầu cầu thang
            Rail(-2.5f, 1, 2.5f, 1, F2);
            Rail(5.5f, 3, 5.5f, 3.6f, F2);         // mép giếng cầu thang hậu

            // Cửa phòng Lộc (cuối hành lang Tây): mở khi gõ ba tiếng, sau khi tìm được hộp giày.
            lokDoor = LockedDoor("Door_Lok", -11, F2, 3, "ch1.door_loc_open");
            // Ba cửa phòng khóa lùi sâu 0.5 m vào tường: hốc cửa đủ cho một người đứng nép (trốn ông Đức đi tuần).
            foreach (var (n, x) in new[] { ("Door_My", -7f), ("Door_Thien", -2.5f), ("Door_Vy", 2f) })
            {
                LockedDoor(n, x, F2, 3.5f, null);
                // Lùi 3 cm khỏi mặt WallX(3) để không trùng mặt phẳng (z-fighting).
                Segment(new Vector3(x - DoorW / 2 - T / 2, 0, 3.28f), new Vector3(T, 1, 0.44f), 0, fh);
                Segment(new Vector3(x + DoorW / 2 + T / 2, 0, 3.28f), new Vector3(T, 1, 0.44f), 0, fh);
                Segment(new Vector3(x, 0, 3.28f), new Vector3(DoorW, 1, 0.44f), DoorH, fh);
            }
            LockedDoor("Door_Master", -8, F2, 1, null, 180);
            LockedDoor("Door_Sewing", 4, F2, -6, null, 90);

            Corridor();
            LocRoom();
            Bath();
            Attic();
        }

        void Corridor()
        {
            var r = Group("CorridorProps");
            hallLamps.Add(Lamp(new Vector3(-6, F2 + H2 - 0.3f, 2), 1.0f, new Color(1f, 0.75f, 0.5f), flicker: true, kind: LampKind.Pendant));
            hallLamps.Add(Lamp(new Vector3(6, F2 + H2 - 0.3f, 2), 0.9f, new Color(1f, 0.75f, 0.5f), flicker: true, kind: LampKind.Pendant));
            hallLamps.Add(Lamp(new Vector3(0, F2 + H2 - 0.3f, 2), 0.7f, new Color(1f, 0.72f, 0.48f), kind: LampKind.Pendant));

            // Cửa thứ năm xây bít gạch (tường giả phòng Ân ở ch5).
            var brick = Placeholder.Box("BrickedDoor", r, new Vector3(10, F2 + 1.05f, 2.93f), new Vector3(1.1f, 2.1f, 0.04f), new Color(0.38f, 0.12f, 0.08f), collider: true);
            AddStory(brick.transform, null, "Xem", "Ô cửa này bị xây bít bằng gạch.", "Vữa còn mới. Ai đó vừa trát gần đây thôi.");

            // Dây kéo gác xép thòng từ trần đầu Tây (kéo ở ch1–3 là vi phạm nội quy 5).
            Placeholder.Box("AtticCord", r, new Vector3(-12.2f, F2 + H2 - 0.25f, 2), new Vector3(0.012f, 0.5f, 0.012f), new Color(0.55f, 0.5f, 0.4f));
            atticCord = Story("AtticHandle", r, new Vector3(-12.2f, F2 + H2 - 0.53f, 2), new Vector3(0.05f, 0.08f, 0.05f), new Color(0.3f, 0.2f, 0.12f), "Xem",
                "Sợi dây kéo nắp gác xép.", "Tự dưng mình không muốn biết trên đó có gì.");
            atticCord.GetComponent<BoxCollider>().size = new Vector3(5, 4, 5);

            // Thảm chạy dọc hành lang và hai khung tranh trên tường Bắc cho đỡ trống (không collider).
            Placeholder.Box("HallRunner", r, new Vector3(0, F2 + 0.006f, 2), new Vector3(24, 0.012f, 1.0f), new Color(0.25f, 0.06f, 0.05f));
            foreach (float px in new[] { -10f, 6f })
            {
                Placeholder.Box("HallFrame", r, new Vector3(px, F2 + 1.7f, 1.09f), new Vector3(0.8f, 0.6f, 0.04f), new Color(0.2f, 0.13f, 0.06f));
                var canvas = Placeholder.Box("HallCanvas", r, new Vector3(px, F2 + 1.7f, 1.115f), new Vector3(0.68f, 0.48f, 0.01f), new Color(0.3f, 0.27f, 0.22f));
                // Cùng ảnh với các khung khác: khung trống nhìn như tranh bị mất.
                var pic = M?.painting;
                if (pic != null) { Placeholder.SetColor(canvas, new Color(0.85f, 0.8f, 0.78f)); Placeholder.SetTexture(canvas, pic, 0.35f); }
            }
        }

        /// Phòng Lộc sau cánh cửa đầu Tây: giường, mảnh áo rách, vệt tranh biển bạc màu, ảnh nhóm bảy đứa trẻ.
        /// Trước trận Lộc đứng bên cửa sổ; sau trận chỉ còn đôi giày để ngay ngắn.
        void LocRoom()
        {
            var r = Group("LokRoomProps");
            var steel = new Color(0.3f, 0.3f, 0.31f);
            // Giường gỗ đơn (Kenney), đầu giường phía Bắc; mặt nệm cao ~0.36 m như khối cũ.
            var bed = Prop("bedSingle", "LocBed", r, new Vector3(-12.4f, F2, 6.55f), 180, 0.5f, collider: false, fitZ: 2.05f);
            if (bed != null)
                Placeholder.Box("LocBedBlock", r, new Vector3(-12.4f, F2 + 0.25f, 6.5f), new Vector3(0.95f, 0.5f, 2.0f), Color.clear, collider: true).GetComponent<Renderer>().enabled = false;
            else
            {
                Placeholder.Box("LocBed", r, new Vector3(-12.4f, F2 + 0.25f, 6.5f), new Vector3(0.95f, 0.22f, 2.0f), new Color(0.42f, 0.4f, 0.36f), collider: true);
                Placeholder.Box("LocBedFrame", r, new Vector3(-12.4f, F2 + 0.1f, 6.5f), new Vector3(1.0f, 0.2f, 2.05f), steel);
                Placeholder.Box("LocHeadboard", r, new Vector3(-12.4f, F2 + 0.55f, 7.52f), new Vector3(1.0f, 0.7f, 0.04f), steel);
            }
            Splat(r, new Vector3(-11.2f, F2 + 0.012f, 5.6f), 0.9f, 60, false);   // vết bẩn mơ hồ, không rõ của ai

            // Thắng trận 1: lá "Bàn tay Lộc" nằm lại trên tủ đầu giường.
            var hand = Placeholder.Box("LocHandCard", r, new Vector3(-12.36f, F2 + 0.61f, 8.28f), new Vector3(0.07f, 0.003f, 0.1f), new Color(0.22f, 0.12f, 0.1f), collider: true);
            hand.transform.localRotation = Quaternion.Euler(0, -15, 0);
            if (cardBack != null) { Placeholder.SetColor(hand, Color.white); Placeholder.SetTexture(hand, cardBack); }
            hand.GetComponent<BoxCollider>().size = new Vector3(2, 30, 2);
            var handPick = hand.AddComponent<CardPickup>();
            handPick.prompt = "Nhặt";
            handPick.usesHand = true;
            handPick.pickupId = "ch1.loc_hand";
            handPick.cardId = "mem_lok_hand";
            handPick.checkpoint = "after_match";
            Gate(hand, "ch1.won_hand", null);

            var shirt = Story("TornShirt", r, new Vector3(-12.3f, F2 + 0.37f, 6.1f), new Vector3(0.45f, 0.02f, 0.35f), new Color(0.22f, 0.3f, 0.38f), "Xem", Chapter1Story.TornShirt);
            shirt.transform.localRotation = Quaternion.Euler(0, 25, 0);
            Placeholder.Box("Rip", shirt.transform, new Vector3(0.1f, 0.6f, -0.1f), new Vector3(0.35f, 0.2f, 0.08f), new Color(0.12f, 0.1f, 0.09f));

            // Vệt bạc màu trên tường Đông: chỗ bức tranh biển từng treo.
            var ghost = Placeholder.Box("SeaShadow", r, new Vector3(-9.07f, F2 + 1.6f, 6.5f), new Vector3(0.01f, 0.8f, 1.2f), new Color(0.42f, 0.38f, 0.33f), collider: true);
            for (int i = 0; i < 3; i++)
                Placeholder.Box("Wave", ghost.transform, new Vector3(-1.2f, -0.25f + i * 0.2f, 0), new Vector3(1, 0.04f, 0.8f), new Color(0.36f, 0.4f, 0.4f));
            AddStory(ghost.transform, null, "Xem", Chapter1Story.SeaShadow);

            // Bàn đầu giường và ảnh nhóm (đứa thứ bảy mờ mặt).
            if (Prop("cabinetBedDrawerTable", "LocNightstand", r, new Vector3(-12.5f, F2, 8.4f), 180, 0.6f) == null)
                Placeholder.Box("LocNightstand", r, new Vector3(-12.5f, F2 + 0.3f, 8.4f), new Vector3(0.5f, 0.6f, 0.45f), WoodC, collider: true);
            var photo = Placeholder.Box("GroupPhoto", r, new Vector3(-12.5f, F2 + 0.74f, 8.45f), new Vector3(0.36f, 0.24f, 0.015f), new Color(0.5f, 0.42f, 0.3f), collider: true);
            photo.transform.localRotation = Quaternion.Euler(-12, 140, 0);
            if (M != null && M.groupPhoto != null) { Placeholder.SetColor(photo, new Color(0.85f, 0.8f, 0.72f)); Placeholder.SetTexture(photo, M.groupPhoto, 0.25f); }
            photo.GetComponent<BoxCollider>().size = new Vector3(1.6f, 2, 12);
            AddStory(photo.transform, null, "Xem", Chapter1Story.GroupPhoto);

            // Lộc: đứng quay lưng ra cửa, nhìn cửa sổ. Chapter1Director bật/tắt theo flag.
            var locT = new GameObject("Loc").transform;
            locT.SetParent(root, false);
            locT.localPosition = new Vector3(-11.3f, F2, 7.9f);
            var cast = CastArt.Load();
            if (cast == null || cast.loc.prefab == null || CharacterRig.Spawn(cast.loc, "Rig", locT, Vector3.zero, 0, 1.76f) == null)
                Placeholder.Shape(PrimitiveType.Capsule, "Body", locT, new Vector3(0, 0.88f, 0), new Vector3(0.45f, 0.88f, 0.35f), new Color(0.3f, 0.36f, 0.42f));
            loc = locT.gameObject;

            // Đôi giày Lộc để lại sau trận, đặt ngay ngắn cạnh giường.
            var shoes = new GameObject("LocShoes").transform;
            shoes.SetParent(r, false);
            if (Prop("Boots_Isa_Lousberg", "Boots", shoes, new Vector3(-11.48f, F2, 5.9f), 0, 0.22f, collider: false) == null)
            foreach (var (x, yaw) in new[] { (-11.6f, 2f), (-11.35f, -2f) })
            {
                var shoe = Placeholder.Box("Shoe", shoes, new Vector3(x, F2 + 0.05f, 5.9f), new Vector3(0.11f, 0.1f, 0.28f), new Color(0.38f, 0.26f, 0.16f));
                shoe.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                Placeholder.Box("Sole", shoe.transform, new Vector3(0, -0.4f, 0), new Vector3(1.05f, 0.25f, 1.02f), new Color(0.12f, 0.1f, 0.08f));
            }
            Gate(shoes.gameObject, "ch1.match1_done", null);

            Lamp(new Vector3(-11, F2 + H2 - 0.3f, 6), 0.7f, new Color(0.75f, 0.85f, 1f), flicker: true);   // ánh lạnh từ cửa sổ
        }

        void Bath()
        {
            var r = Group("BathProps");
            // Khung gương gỗ tối (có collider để nhìn/tương tác); mặt gương thật do MirrorSurface vẽ ngay trước khung.
            var glass = Placeholder.Box("Mirror", r, new Vector3(8.5f, F2 + 1.5f, -2.925f), new Vector3(1.0f, 0.8f, 0.03f), new Color(0.18f, 0.12f, 0.08f), collider: true);
            AddStory(glass.transform, null, "Nhìn", "Gương mờ hơi nước. Cái mặt trong đó... là mình thật à?", "Thôi. Đừng nhìn nữa.");
            mirror = glass.transform;
            var rig = new GameObject("MirrorRig");
            rig.transform.SetParent(r, false);
            rig.transform.localPosition = new Vector3(8.5f, F2 + 1.5f, -2.895f);   // forward = +z: tường phòng tắm ở z -2.93, phòng nằm phía +z
            var ms = rig.AddComponent<MirrorSurface>();
            ms.w = 0.9f; ms.h = 0.7f;
            // Luật 2: nhìn lâu thì trong gương hiện con bé mắt đen đứng sau lưng; layer 31 nên chỉ thấy trong gương, ngoài đời không có.
            var girl = new GameObject("MirrorGirl");
            girl.transform.SetParent(r, false);
            girl.transform.localPosition = new Vector3(9.15f, F2, -0.85f);
            girl.transform.localRotation = Quaternion.Euler(0, 180, 0);   // quay mặt về phía gương
            var cast = CastArt.Load();
            if (cast == null || CharacterRig.Spawn(cast.vy, "Body", girl.transform, Vector3.zero, 0, 1.15f) == null)
                Placeholder.Shape(PrimitiveType.Capsule, "Body", girl.transform, new Vector3(0, 0.57f, 0), new Vector3(0.3f, 0.57f, 0.25f), Color.black);
            foreach (var rr in girl.GetComponentsInChildren<Renderer>())
            {
                rr.material.SetColor("_BaseColor", Color.black);
                rr.material.SetFloat("_Smoothness", 0);
                rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var faceQ = Placeholder.Shape(PrimitiveType.Quad, "Face", girl.transform, new Vector3(0, 1.0f, 0.12f), new Vector3(0.22f, 0.26f, 1), Color.white);
            faceQ.transform.localRotation = Quaternion.Euler(0, 180, 0);   // Quad nhìn về -Z, xoay để mặt hướng +forward (về phía gương)
            if (M != null && M.mirrorFace != null) Placeholder.SetTexture(faceQ, M.mirrorFace);
            faceQ.GetComponent<Renderer>().material.SetFloat("_Emission", 0.7f);
            foreach (var t in girl.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = MirrorSurface.ReflectLayer;
            girl.SetActive(false);   // Chapter1Director bật khi nhìn gương lâu
            mirrorFace = girl;
            // Luật 2: nhìn gương lâu thì sau lưng hiện ra một cái tiểu sành (hũ đựng cốt cải táng); mở nắp thì tỉnh lại ở phòng khám.
            // Tên object/flag vẫn là "chest" để không vỡ save cũ.
            var glaze = new Color(0.3f, 0.22f, 0.13f);
            chest = Story("MirrorChest", r, new Vector3(9.15f, F2 + 0.25f, -0.85f), new Vector3(0.42f, 0.46f, 0.42f), glaze, "Mở nắp", new string[0], PrimitiveType.Sphere);
            Placeholder.Shape(PrimitiveType.Cylinder, "Base", chest.transform, new Vector3(0, -0.47f, 0), new Vector3(0.62f, 0.06f, 0.62f), glaze);
            Placeholder.Shape(PrimitiveType.Cylinder, "Neck", chest.transform, new Vector3(0, 0.5f, 0), new Vector3(0.55f, 0.08f, 0.55f), glaze);
            Placeholder.Shape(PrimitiveType.Cylinder, "Lid", chest.transform, new Vector3(0, 0.6f, 0), new Vector3(0.7f, 0.04f, 0.7f), new Color(0.2f, 0.14f, 0.08f));
            Placeholder.Shape(PrimitiveType.Sphere, "Knob", chest.transform, new Vector3(0, 0.66f, 0), new Vector3(0.18f, 0.12f, 0.18f), new Color(0.2f, 0.14f, 0.08f));
            // Hũ sành CC0 (Creative Trio) thay khối cầu; còn khối nếu thiếu model.
            Dress(chest, "Jar_CreativeTrio", 0.55f);
            if (!chest.GetComponent<Renderer>().enabled)
                foreach (Transform c in chest.transform) if (c.name != "Look") c.gameObject.SetActive(false);
            chest.usesHand = true;
            Gate(chest.gameObject, "ch1.mirror_chest", "ch1.chest_opened");
            if (Prop("bathtub", "Tub", r, new Vector3(12, F2, -1.9f), 0, 0.6f, fitZ: 1.6f) == null)
                Placeholder.Box("Tub", r, new Vector3(12, F2 + 0.3f, -1.9f), new Vector3(1.6f, 0.6f, 0.8f), new Color(0.7f, 0.68f, 0.62f), collider: true);
            Placeholder.Box("Curtain", r, new Vector3(12, F2 + 1.3f, -1.45f), new Vector3(1.6f, 1.4f, 0.02f), new Color(0.45f, 0.42f, 0.36f));
            if (Prop("bathroomSink", "Basin", r, new Vector3(8.5f, F2, -2.7f), 0, 0.9f) == null)
                Placeholder.Box("Basin", r, new Vector3(8.5f, F2 + 0.45f, -2.7f), new Vector3(0.6f, 0.9f, 0.4f), new Color(0.65f, 0.63f, 0.58f), collider: true);
            Lamp(new Vector3(12.4f, F2 + 2.2f, -0.2f), 0.3f, new Color(0.6f, 0.75f, 1f));   // chỉ còn ánh xanh rất mờ từ cửa sổ: soi gương phải dùng đèn pin
        }

        /// Gác xép trên cánh Tây: mái dốc, chỉ đứng thẳng ở giữa. Ch1 chưa lên được (dây kéo bị cấm).
        void Attic()
        {
            SetFloor(Roof + 0.2f, 2.2f);
            Area("Attic", -13, -4, -9, 3, ceiling: false);
            float y = Roof + 0.2f, ridge = y + 2.2f, half = 4.5f, len = Mathf.Sqrt(half * half + 2.2f * 2.2f);
            float tilt = Mathf.Atan2(2.2f, half) * Mathf.Rad2Deg;
            var west = Placeholder.Box("RoofW", root, new Vector3(-13 + half / 2, y + 1.1f, -3), new Vector3(len, 0.1f, 12), CeilC, collider: true);
            west.transform.localRotation = Quaternion.Euler(0, 0, tilt);
            var east = Placeholder.Box("RoofE", root, new Vector3(-4 - half / 2, y + 1.1f, -3), new Vector3(len, 0.1f, 12), CeilC, collider: true);
            east.transform.localRotation = Quaternion.Euler(0, 0, -tilt);
            Placeholder.Box("GableS", root, new Vector3(-8.5f, (y + ridge) / 2, -9), new Vector3(9, 2.2f, T), WallC, collider: true);
            Placeholder.Box("GableN", root, new Vector3(-8.5f, (y + ridge) / 2, 3), new Vector3(9, 2.2f, T), WallC, collider: true);
        }
    }
}
