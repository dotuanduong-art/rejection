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
            Rail(-0.6f, -7.5f, 2.5f, -7.5f, F2);   // x −2.5…−0.6 là đầu cầu thang
            Rail(-2.5f, 1, 2.5f, 1, F2);
            Rail(5.5f, 3, 5.5f, 3.6f, F2);         // mép giếng cầu thang hậu

            // Cửa phòng Lộc (gần cầu thang lớn xa nhất, cuối hành lang Tây) mở bằng cảnh RẦM.
            lokDoor = LockedDoor("Door_Lok", -11, F2, 3, "ch1.door_loc_open");
            lokDoor.relockFlag = "ch1.saw_shoes";
            LockedDoor("Door_My", -7, F2, 3, null);
            LockedDoor("Door_Thien", -2.5f, F2, 3, null);
            LockedDoor("Door_Vy", 2, F2, 3, null);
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
            hallLamps.Add(Lamp(new Vector3(-6, F2 + H2 - 0.3f, 2), 0.9f, new Color(1f, 0.75f, 0.5f), flicker: true));
            hallLamps.Add(Lamp(new Vector3(6, F2 + H2 - 0.3f, 2), 0.8f, new Color(1f, 0.75f, 0.5f), flicker: true));
            Lamp(new Vector3(0, F2 + H2 - 0.3f, 2), 0.6f, new Color(1f, 0.72f, 0.48f));

            // Cửa thứ năm xây bít gạch (tường giả phòng Ân ở ch5).
            var brick = Placeholder.Box("BrickedDoor", r, new Vector3(10, F2 + 1.05f, 2.93f), new Vector3(1.1f, 2.1f, 0.04f), new Color(0.38f, 0.12f, 0.08f), collider: true);
            AddStory(brick.transform, null, "Xem", "Ô cửa này bị xây bít bằng gạch.", "Vữa còn mới. Ai đó vừa trát gần đây thôi.");

            // Dây kéo gác xép thòng từ trần đầu Tây (kéo ở ch1–3 là vi phạm nội quy 5).
            Placeholder.Box("AtticCord", r, new Vector3(-12.2f, F2 + H2 - 0.25f, 2), new Vector3(0.012f, 0.5f, 0.012f), new Color(0.55f, 0.5f, 0.4f));
            var handle = Story("AtticHandle", r, new Vector3(-12.2f, F2 + H2 - 0.53f, 2), new Vector3(0.05f, 0.08f, 0.05f), new Color(0.3f, 0.2f, 0.12f), "Xem",
                "Sợi dây kéo nắp gác xép.", "Tự dưng mình không muốn biết trên đó có gì.");
            handle.GetComponent<BoxCollider>().size = new Vector3(5, 4, 5);
        }

        /// Phòng Lộc sau cánh cửa đầu Tây: máu loang ra hành lang, kéo dài tới mép ban công và nhỏ xuống chiếu nghỉ.
        void LocRoom()
        {
            var r = Group("LokRoomProps");
            var bloodC = new Color(0.25f, 0.01f, 0.02f);
            const string open = "ch1.door_loc_open";
            // Vũng máu + vệt kéo: decal alpha-clip (mép rách) thay cho khối phẳng.
            Gate(Splat(r, new Vector3(-11, F2 + 0.004f, 4.1f), 2.2f, 10, false), open, null);
            Gate(Splat(r, new Vector3(-10.6f, F2 + 0.005f, 3.6f), 1.2f, 140, false), open, null);
            Gate(Splat(r, new Vector3(-11.1f, F2 + 0.006f, 2.4f), 1.4f, 0, true), open, null);
            for (float x = -10.3f; x < -0.4f; x += 1.1f)
                Gate(Splat(r, new Vector3(x, F2 + 0.006f + (x + 11) * 0.0001f, 1.6f + Mathf.Sin(x * 1.7f) * 0.08f), 1.15f, 90 + Mathf.Sin(x * 3.1f) * 8, true), open, null);
            Gate(Placeholder.Box("BloodOverRail", r, new Vector3(0, F2 + 0.5f, 0.95f), new Vector3(0.25f, 0.9f, 0.01f), bloodC), open, null);
            Gate(Placeholder.Box("BloodDrip", r, new Vector3(0.4f, 2.45f, 0.935f), new Vector3(0.14f, 1.5f, 0.01f), bloodC), open, null);
            var landing = Splat(r, new Vector3(0.3f, 1.705f, 0.2f), 1.0f, 30, false);
            if (landing != null) Gate(landing, open, null);
            foreach (var (x, yaw) in new[] { (-11.15f, 8f), (-10.9f, -5f) })
            {
                var shoe = Placeholder.Box("Shoe", r, new Vector3(x, F2 + 0.05f, 3.65f), new Vector3(0.11f, 0.1f, 0.28f), new Color(0.85f, 0.82f, 0.78f));
                shoe.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                Placeholder.Box("Sole", shoe.transform, new Vector3(0, -0.4f, 0), new Vector3(1.05f, 0.25f, 1.02f), new Color(0.45f, 0.06f, 0.05f));
            }
            Lamp(new Vector3(-11, F2 + H2 - 0.3f, 4.5f), 0.7f, new Color(1f, 0.3f, 0.25f), flicker: true);
            var smear = Splat(r, new Vector3(-11.3f, F2 + 0.009f, 2.1f), 1.2f, 15, true);
            if (smear != null) Gate(smear, open, null);
        }

        void Bath()
        {
            var r = Group("BathProps");
var glass = Placeholder.Box("Mirror", r, new Vector3(10, F2 + 1.5f, -2.93f), new Vector3(1.0f, 0.8f, 0.02f), new Color(0.55f, 0.6f, 0.62f), collider: true);
            AddStory(glass.transform, null, "Nhìn", "Gương mờ hơi nước. Cái mặt trong đó... là mình thật à?", "Thôi. Đừng nhìn nữa.");
            mirror = glass.transform;
            // Luật 2: nhìn lâu thì trong gương hiện mặt con bé mắt đen, chỉ đỏ ở khóe miệng.
            mirrorFace = Placeholder.Shape(PrimitiveType.Quad, "MirrorFace", r, new Vector3(10, F2 + 1.5f, -2.915f), new Vector3(0.55f, 0.66f, 1), Color.white);
            mirrorFace.transform.localRotation = Quaternion.Euler(0, 180, 0);
            if (M != null && M.mirrorFace != null) Placeholder.SetTexture(mirrorFace, M.mirrorFace);
            mirrorFace.GetComponent<Renderer>().material.SetFloat("_Emission", 0.7f);
            if (Prop("bathtub", "Tub", r, new Vector3(12, F2, -1.9f), 0, 0.6f, fitZ: 1.6f) == null)
                Placeholder.Box("Tub", r, new Vector3(12, F2 + 0.3f, -1.9f), new Vector3(1.6f, 0.6f, 0.8f), new Color(0.7f, 0.68f, 0.62f), collider: true);
            Placeholder.Box("Curtain", r, new Vector3(12, F2 + 1.3f, -1.45f), new Vector3(1.6f, 1.4f, 0.02f), new Color(0.45f, 0.42f, 0.36f));
            if (Prop("bathroomSink", "Basin", r, new Vector3(8.5f, F2, -2.7f), 0, 0.9f) == null)
                Placeholder.Box("Basin", r, new Vector3(8.5f, F2 + 0.45f, -2.7f), new Vector3(0.6f, 0.9f, 0.4f), new Color(0.65f, 0.63f, 0.58f), collider: true);
            Lamp(new Vector3(12.4f, F2 + 2.2f, -0.2f), 0.8f, new Color(0.7f, 0.85f, 1f));   // ánh trắng xanh từ cửa sổ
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
