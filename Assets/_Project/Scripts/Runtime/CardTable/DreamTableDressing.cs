using UnityEngine;

namespace Rejection
{
    /// Dựng phần trang trí tĩnh của bàn mơ: bàn gỗ, khay pháp y, dụng cụ mổ, vết máu.
    /// Toạ độ local tính từ tâm mặt bàn (y = 0 là mặt gỗ), +Z hướng về phía đối thủ.
    public static class DreamTableDressing
    {
        public const float TrayTop = 0.005f;

        static readonly Color Steel = new Color(0.62f, 0.64f, 0.66f);
        static readonly Color DarkSteel = new Color(0.3f, 0.31f, 0.32f);
        static readonly Color Thread = new Color(0.04f, 0.02f, 0.02f);
        static readonly Color Rubber = new Color(0.28f, 0.03f, 0.04f);

        public static void Build(Transform root, TableArt art, float slotSpacing)
        {
            var t = new GameObject("Dressing").transform;
            t.SetParent(root, false);
            var wood = art != null ? art.tableWood : null;
            var steel = art != null ? art.traySteel : null;

            // Bàn gỗ cũ, 4 chân, mép bàn.
            Placeholder.Textured(PrimitiveType.Cube, "TableTop", t, new Vector3(0, -0.02f, 0.05f), new Vector3(1.8f, 0.04f, 1.1f), wood, Color.white, 0.25f, new Vector2(1.4f, 1));
            foreach (var x in new[] { -0.84f, 0.84f })
                foreach (var z in new[] { -0.44f, 0.54f })
                    Placeholder.Textured(PrimitiveType.Cube, "Leg", t, new Vector3(x, -0.4f, z), new Vector3(0.07f, 0.72f, 0.07f), wood, new Color(0.7f, 0.6f, 0.55f));
            Placeholder.Textured(PrimitiveType.Cube, "Apron", t, new Vector3(0, -0.07f, -0.47f), new Vector3(1.7f, 0.07f, 0.03f), wood, new Color(0.6f, 0.5f, 0.45f));

            // Khay pháp y inox: đáy, vành, vách ngăn giữa các ô.
            const float TrayW = 1.32f, TrayD = 0.42f, Rim = 0.022f;
            Placeholder.Textured(PrimitiveType.Cube, "Tray", t, new Vector3(0, TrayTop / 2, 0), new Vector3(TrayW, TrayTop, TrayD), steel, Steel, 0.55f, new Vector2(2.5f, 1));
            foreach (var s in new[] { -1, 1 })
            {
                Placeholder.Textured(PrimitiveType.Cube, "RimZ", t, new Vector3(0, Rim / 2, s * (TrayD / 2 + 0.004f)), new Vector3(TrayW + 0.016f, Rim, 0.008f), steel, Steel, 0.6f);
                Placeholder.Textured(PrimitiveType.Cube, "RimX", t, new Vector3(s * (TrayW / 2 + 0.004f), Rim / 2, 0), new Vector3(0.008f, Rim, TrayD + 0.016f), steel, Steel, 0.6f);
            }
            for (int i = 0; i < 4; i++)
                Placeholder.Box("Divider", t, new Vector3((i - 1.5f) * slotSpacing, 0.008f, 0), new Vector3(0.004f, 0.012f, TrayD), DarkSteel);

            // Ghế thứ bảy ở đầu bàn: trống, hơi kéo ra. Đôi tay nhỏ dưới mép bàn đẩy bộ bài về phía đối thủ lúc trận bắt đầu.
            var chair = new GameObject("SeventhChair").transform;
            chair.SetParent(t, false);
            chair.localPosition = new Vector3(1.22f, -0.42f, 0.08f);
            chair.localRotation = Quaternion.Euler(0, -78, 0);
            var cw = new Color(0.5f, 0.42f, 0.38f);
            Placeholder.Textured(PrimitiveType.Cube, "Seat", chair, new Vector3(0, 0, 0), new Vector3(0.42f, 0.04f, 0.42f), wood, cw);
            Placeholder.Textured(PrimitiveType.Cube, "Back", chair, new Vector3(0, 0.38f, 0.2f), new Vector3(0.42f, 0.72f, 0.04f), wood, cw);
            foreach (var x in new[] { -0.18f, 0.18f })
                foreach (var z in new[] { -0.18f, 0.18f })
                    Placeholder.Textured(PrimitiveType.Cube, "ChairLeg", chair, new Vector3(x, -0.2f, z), new Vector3(0.035f, 0.4f, 0.035f), wood, cw);
            t.gameObject.AddComponent<SmallHands>();

            // Dụng cụ: dao mổ, kim chỉ khâu, gạc thấm máu.
            Scalpel(t, new Vector3(0.62f, 0.004f, -0.3f), 35);
            Needle(t, new Vector3(-0.6f, 0.002f, -0.36f), -20);
            var gauze = Placeholder.Box("Gauze", t, new Vector3(0.8f, 0.004f, -0.36f), new Vector3(0.12f, 0.008f, 0.1f), new Color(0.85f, 0.82f, 0.76f));
            gauze.transform.localRotation = Quaternion.Euler(0, 18, 0);
            if (art != null)
            {
                Placeholder.SetTexture(gauze, art.cloth);
                // Vết máu: trên gỗ, trên vành khay, chỗ Hans ngồi.
                Placeholder.Decal("Blood", t, new Vector3(-0.28f, 0.0008f, -0.4f), new Vector2(0.26f, 0.26f), 40, art.bloodSplatter);
                Placeholder.Decal("Blood", t, new Vector3(0.5f, 0.0008f, -0.42f), new Vector2(0.34f, 0.17f), 160, art.bloodSmear);
                Placeholder.Decal("Blood", t, new Vector3(0.32f, 0.0008f, 0.34f), new Vector2(0.2f, 0.2f), 110, art.bloodSplatter);
                Placeholder.Decal("Blood", t, new Vector3(-0.78f, 0.0008f, 0.1f), new Vector2(0.3f, 0.15f), 75, art.bloodSmear);
                Placeholder.Decal("Blood", t, new Vector3(0.125f, TrayTop + 0.0006f, -0.19f), new Vector2(0.07f, 0.07f), 0, art.bloodSplatter);
                Placeholder.Decal("Blood", t, new Vector3(0.8f, 0.0085f, -0.36f), new Vector2(0.09f, 0.09f), 200, art.bloodSplatter);
            }
        }

        static void Scalpel(Transform parent, Vector3 pos, float yaw)
        {
            var s = new GameObject("Scalpel").transform;
            s.SetParent(parent, false);
            s.localPosition = pos;
            s.localRotation = Quaternion.Euler(0, yaw, 0);
            Placeholder.Box("Handle", s, new Vector3(0.04f, 0, 0), new Vector3(0.09f, 0.005f, 0.011f), Steel);
            var blade = Placeholder.Box("Blade", s, new Vector3(-0.022f, 0, 0), new Vector3(0.035f, 0.002f, 0.012f), new Color(0.8f, 0.8f, 0.82f));
            blade.transform.localRotation = Quaternion.Euler(0, 8, 0);
            Placeholder.Box("BloodOnBlade", s, new Vector3(-0.03f, 0.0012f, 0), new Vector3(0.018f, 0.0006f, 0.01f), Rubber);
        }

        static void Needle(Transform parent, Vector3 pos, float yaw)
        {
            var n = new GameObject("NeedleAndThread").transform;
            n.SetParent(parent, false);
            n.localPosition = pos;
            n.localRotation = Quaternion.Euler(0, yaw, 0);
            var needle = Placeholder.Shape(PrimitiveType.Cylinder, "Needle", n, Vector3.zero, Vector3.one, Steel);
            Placeholder.Segment(needle.transform, new Vector3(-0.03f, 0.001f, 0), new Vector3(0.03f, 0.001f, 0.004f), 0.0025f);
            // Chỉ đen vương vãi: vài đoạn gấp khúc.
            var pts = new[] { new Vector3(0.03f, 0.001f, 0.004f), new Vector3(0.06f, 0.001f, 0.03f), new Vector3(0.05f, 0.001f, 0.07f), new Vector3(0.09f, 0.001f, 0.09f), new Vector3(0.13f, 0.001f, 0.06f) };
            for (int i = 0; i + 1 < pts.Length; i++)
            {
                var seg = Placeholder.Shape(PrimitiveType.Cylinder, "Thread", n, Vector3.zero, Vector3.one, Thread);
                Placeholder.Segment(seg.transform, pts[i], pts[i + 1], 0.0018f);
            }
        }

        /// Búa phản xạ y tế (thay khối gỗ gõ bàn). Collider + TableKnocker nằm cùng GO gốc để TableInput bắt được.
        public static GameObject Knocker(Transform parent, Vector3 pos)
        {
            var k = new GameObject("Knocker");
            k.transform.SetParent(parent, false);
            k.transform.localPosition = pos;
            k.transform.localRotation = Quaternion.Euler(0, -30, 0);
            var col = k.AddComponent<BoxCollider>();
            col.size = new Vector3(0.2f, 0.05f, 0.07f);
            k.AddComponent<TableKnocker>();
            var handle = Placeholder.Shape(PrimitiveType.Cylinder, "Handle", k.transform, Vector3.zero, Vector3.one, Steel);
            Placeholder.Segment(handle.transform, new Vector3(-0.06f, 0, 0), new Vector3(0.09f, 0, 0), 0.01f);
            var head = Placeholder.Shape(PrimitiveType.Cylinder, "Head", k.transform, new Vector3(-0.07f, 0.004f, 0), new Vector3(0.026f, 0.035f, 0.026f), Rubber);
            head.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Placeholder.Shape(PrimitiveType.Sphere, "Tip", k.transform, new Vector3(-0.07f, 0.004f, -0.036f), Vector3.one * 0.022f, Rubber);
            return k;
        }
    }

    /// Đôi tay trẻ con thò lên từ dưới mép bàn phía ghế thứ bảy, đẩy nhẹ về phía đối thủ, rồi rút vào. Chỉ một lần mỗi trận.
    public class SmallHands : MonoBehaviour
    {
        System.Collections.IEnumerator Start()
        {
            var hands = new GameObject("SmallHands").transform;
            hands.SetParent(transform, false);
            var skin = new Color(0.72f, 0.6f, 0.55f);
            foreach (var x in new[] { -0.05f, 0.05f })
            {
                var h = Placeholder.Box("Hand", hands, new Vector3(0, 0, x), new Vector3(0.07f, 0.014f, 0.045f), skin);
                for (int f = 0; f < 4; f++)
                    Placeholder.Box("Finger", h.transform, new Vector3(-0.75f, 0, -0.33f + f * 0.22f), new Vector3(0.5f, 0.8f, 0.14f), skin);
            }
            Vector3 hidden = new Vector3(0.95f, -0.05f, 0.1f), edge = new Vector3(0.86f, 0.012f, 0.1f), push = new Vector3(0.7f, 0.012f, 0.32f);
            hands.localPosition = hidden;
            yield return new UnityEngine.WaitForSeconds(GameUI.AutoAdvance ? 0 : 3.5f);
            yield return Move(hands, hidden, edge, 0.35f);
            yield return Move(hands, edge, push, 0.6f);
            yield return new UnityEngine.WaitForSeconds(0.25f);
            yield return Move(hands, push, hidden, 0.3f);
            Destroy(hands.gameObject);
        }

        static System.Collections.IEnumerator Move(Transform t, Vector3 a, Vector3 b, float s)
        {
            for (float k = 0; k < 1; k += Time.deltaTime / s) { t.localPosition = Vector3.Lerp(a, b, Mathf.SmoothStep(0, 1, k)); yield return null; }
            t.localPosition = b;
        }
    }
}
