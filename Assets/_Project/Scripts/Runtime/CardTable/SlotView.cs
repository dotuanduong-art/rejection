using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Một ô trên khay pháp y: hình khắc bộ phận, vải liệm phủ khi chưa mở, mạch đập khi kéo bài qua,
    /// mũi khâu chữ X, khâu kín bằng da khi bị chiếm.
    public class SlotView : MonoBehaviour
    {
        public const float W = 0.22f, D = 0.34f;

        public BodySlot Slot { get; private set; }
        public bool Pulsing;

        GameObject tray, print, cloth, lid;
        readonly GameObject[][] stitches = { new GameObject[3], new GameObject[3] };
        static readonly Color TrayColor = new Color(0.55f, 0.58f, 0.6f);
        static readonly Color Thread = new Color(0.03f, 0.01f, 0.01f);
        static readonly Color Puncture = new Color(0.3f, 0.02f, 0.03f);

        public static SlotView Create(BodySlot slot, Transform parent, Vector3 localPos, TableArt art)
        {
            var go = new GameObject("Slot_" + slot);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var v = go.AddComponent<SlotView>();
            v.Slot = slot;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(W, 0.05f, D);
            col.center = new Vector3(0, 0.02f, 0);

            v.tray = Placeholder.Textured(PrimitiveType.Cube, "Tray", go.transform, Vector3.zero, new Vector3(W, 0.01f, D), art?.traySteel, TrayColor, 0.5f);
            // Hình khắc giải phẫu trên đáy ô (ảnh tỉ lệ 2:3, gần bằng W:D).
            var printTex = art != null && art.slotPrints != null && (int)slot < art.slotPrints.Length ? art.slotPrints[(int)slot] : null;
            if (printTex != null)
            {
                v.print = Placeholder.FlatQuad("Print", go.transform, new Vector3(0, 0.0052f, 0), new Vector2(W - 0.012f, D - 0.012f));
                Placeholder.SetTexture(v.print, printTex, 0.45f);
            }
            for (int side = 0; side < 2; side++)
                for (int i = 0; i < 3; i++)
                {
                    float z = side == 0 ? -D / 2 + 0.02f : D / 2 - 0.02f;
                    v.stitches[side][i] = Stitch(go.transform, new Vector3(-0.05f + i * 0.05f, 0.0055f, z), $"Stitch_{(Side)side}_{i}");
                }

            // Tấm vải liệm thấm máu phủ ô chưa mở.
            v.cloth = new GameObject("Cloth");
            v.cloth.transform.SetParent(go.transform, false);
            var sheet = Placeholder.Textured(PrimitiveType.Cube, "Sheet", v.cloth.transform, new Vector3(0, 0.014f, 0), new Vector3(W + 0.012f, 0.012f, D + 0.012f), art?.cloth, new Color(0.92f, 0.9f, 0.86f));
            sheet.transform.localRotation = Quaternion.Euler(0, (int)slot % 2 * 180, 0);   // xoay ô lẻ để vết máu không lặp y hệt

            v.lid = Placeholder.Textured(PrimitiveType.Cube, "Lid", go.transform, new Vector3(0, 0.012f, 0), new Vector3(W, 0.012f, D), art?.skinStitched, Color.black, 0.35f);
            v.lid.SetActive(false);
            return v;
        }

        /// Mũi khâu: hai sợi chỉ đen bắt chéo trên một lỗ kim rỉ máu.
        static GameObject Stitch(Transform parent, Vector3 pos, string name)
        {
            var s = new GameObject(name);
            s.transform.SetParent(parent, false);
            s.transform.localPosition = pos;
            Placeholder.Shape(PrimitiveType.Cylinder, "Puncture", s.transform, Vector3.zero, new Vector3(0.016f, 0.0004f, 0.016f), Puncture);
            foreach (var yaw in new[] { 45f, -45f })
            {
                var t = Placeholder.Box("Thread", s.transform, new Vector3(0, 0.0015f, 0), new Vector3(0.03f, 0.0025f, 0.0035f), Thread);
                t.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            }
            s.SetActive(false);
            return s;
        }

        public void SetOpen(bool open) => cloth.SetActive(!open);

        public void SetStitches(Side side, int n)
        {
            for (int i = 0; i < 3; i++) stitches[(int)side][i].SetActive(i < n);
        }

        public void SetCaptured(Side owner)
        {
            lid.SetActive(true);
            // Da khâu vá: Hans giữ lại được thì nhợt, đối thủ lấy mất thì tím bầm.
            Placeholder.SetColor(lid, owner == Side.Player ? new Color(0.95f, 0.88f, 0.82f) : new Color(0.55f, 0.18f, 0.2f));
            foreach (var row in stitches) foreach (var s in row) s.transform.localPosition += Vector3.up * 0.012f;
        }

        /// Vị trí lá thứ i của một bên trong ô (Hans nửa gần, đối thủ nửa xa).
        public (Vector3 pos, Quaternion rot) CardPose(Side side, int index)
        {
            float z = side == Side.Player ? -0.085f : 0.085f;
            var local = new Vector3(-0.02f + index * 0.02f, 0.008f + index * 0.004f, z + index * 0.012f * (side == Side.Player ? -1 : 1));
            return (transform.TransformPoint(local), transform.rotation * Quaternion.Euler(0, (index - 0.5f) * 6f, 0));
        }

        void Update()
        {
            // Mạch đập: nhịp kép kiểu tim, chỉ khi đang kéo bài qua. Hình khắc ửng đỏ theo nhịp.
            float beat = Pulsing ? Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time * 4.2f)), 8) : 0;
            Placeholder.SetColor(tray, Color.Lerp(TrayColor, new Color(0.75f, 0.25f, 0.25f), beat));
            if (print != null) Placeholder.SetColor(print, Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), beat));
        }
    }
}
