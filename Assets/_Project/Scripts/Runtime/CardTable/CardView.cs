using System.Collections;
using Rejection.Core;
using TMPro;
using UnityEngine;

namespace Rejection
{
    /// Lá bài 3D. Vị trí do CardTableController đặt qua Target; view tự trượt tới đó.
    public class CardView : MonoBehaviour
    {
        public const float Width = 0.11f, Length = 0.16f;

        public CardInstance Card { get; private set; }
        public bool FaceUp { get; private set; }
        public bool Dragging;
        public bool Hovered;
        const float InspectPull = 0.29f;   // phần quãng đường tới camera khi xem kỹ: to lên 1/(1-0.29) ≈ 1.4 lần
        public Vector3 TargetPos;
        public Quaternion TargetRot = Quaternion.identity;

        GameObject body, face;
        TextMeshPro label, info, power, cost;
        GameObject badges, sticker;
        bool numbers;

        /// Ảnh mặt sau, do CardTableController gán. Thiếu thì dùng màu placeholder.
        public static Texture BackArt;
        public static Texture[] InfectedBackArt;   // đánh số theo FriendId

        static readonly Color Back = new Color(0.22f, 0.12f, 0.1f);
        static readonly Color BackInfected = new Color(0.45f, 0.05f, 0.12f);
        // Băng tên trong khung chung: tâm cách tâm lá 0.408 chiều dài, rộng khoảng 55% bề ngang.
        const float BannerZ = -0.408f * Length, StickerZ = BannerZ + 0.019f;
        static readonly Color Ink = new Color(0.09f, 0.04f, 0.03f);
        static readonly Color InfectedInk = new Color(0.5f, 0.03f, 0.04f);

        public static CardView Spawn(CardInstance card, Transform parent, Vector3 pos, bool showNumbers)
        {
            var go = new GameObject("Card_" + card.Data.id + "_" + card.Uid);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var v = go.AddComponent<CardView>();
            v.Card = card;
            v.TargetPos = pos;
            v.body = Placeholder.Box("Body", go.transform, Vector3.zero, new Vector3(Width, 0.003f, Length), Back, collider: true);
            v.face = Placeholder.Shape(PrimitiveType.Quad, "Face", go.transform, new Vector3(0, 0.0017f, 0), new Vector3(Width, Length, 1), Color.white);
            v.face.transform.localRotation = Quaternion.Euler(90, 0, 0);
            // Tên: mực nâu đen trong băng tên, tự co cho vừa bề ngang băng.
            // Tên tạm cho lá chưa có ảnh (lá có ảnh đã in tên sẵn).
            v.label = Placeholder.FlatText("Label", go.transform, new Vector3(0, 0.0025f, 0), "", 0.011f, Ink, bold: true);
            // Hiệu ứng: mẩu nhãn giấy kem dán ngay trên băng tên, không đè chữ lên hình vẽ.
            v.sticker = Placeholder.FlatQuad("Sticker", go.transform, new Vector3(0, 0.0019f, StickerZ), new Vector2(Width * 0.8f, 0.0135f), 1.5f);
            Placeholder.SetColor(v.sticker, new Color(0.93f, 0.88f, 0.76f));
            v.sticker.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            v.info = Placeholder.FlatText("Info", go.transform, new Vector3(0, 0.0025f, StickerZ), "", 0.0085f, Ink, bold: true, width: Width * 0.74f, outline: 0.12f, outlineColor: Ink);
            // Huy hiệu số: Sức (đĩa đen, góc trái trên) và giá Nhịp tim (đĩa đỏ, góc phải trên).
            v.badges = new GameObject("Badges");
            v.badges.transform.SetParent(go.transform, false);
            v.power = Badge(v.badges.transform, new Vector3(-Width / 2 + 0.017f, 0, Length / 2 - 0.019f), new Color(0.05f, 0.04f, 0.04f), new Color(1f, 0.95f, 0.85f));
            v.cost = Badge(v.badges.transform, new Vector3(Width / 2 - 0.017f, 0, Length / 2 - 0.019f), new Color(0.5f, 0.02f, 0.04f), Color.white);
            v.numbers = showNumbers;
            v.SetFace(false);
            return v;
        }

        static TextMeshPro Badge(Transform parent, Vector3 pos, Color disc, Color ink)
        {
            var d = Placeholder.Shape(PrimitiveType.Cylinder, "Disc", parent, pos + new Vector3(0, 0.0021f, 0), new Vector3(0.026f, 0.0004f, 0.026f), disc);
            Placeholder.Shape(PrimitiveType.Cylinder, "Rim", parent, pos + new Vector3(0, 0.0019f, 0), new Vector3(0.029f, 0.0004f, 0.029f), new Color(0.75f, 0.65f, 0.45f));
            d.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return Placeholder.FlatText("Num", parent, pos + new Vector3(0, 0.0028f, -0.0004f), "", 0.019f, ink, bold: true);
        }

        public void SetNumbers(bool on)
        {
            if (numbers == on) return;
            numbers = on;
            Refresh();
        }

        public void SetFace(bool up)
        {
            FaceUp = up;
            Refresh();
        }

        public void RefreshInfection() => Refresh();

        /// Lật kiểu thu hẹp rồi mở lại (không cần mặt sau thật).
        public IEnumerator Flip(bool up, float duration = 0.25f)
        {
            var s = transform.localScale;
            for (float t = 0; t < duration / 2; t += Time.deltaTime)
            {
                transform.localScale = new Vector3(Mathf.Lerp(1, 0.05f, t / (duration / 2)), 1, 1);
                yield return null;
            }
            SetFace(up);
            for (float t = 0; t < duration / 2; t += Time.deltaTime)
            {
                transform.localScale = new Vector3(Mathf.Lerp(0.05f, 1, t / (duration / 2)), 1, 1);
                yield return null;
            }
            transform.localScale = s;
        }

        void Refresh()
        {
            var d = Card.Data;
            var tex = FaceUp ? (d.art != null ? d.art.texture : null) : BackFor(Card);
            face.SetActive(tex != null);
            if (tex != null)
            {
                Placeholder.SetTexture(face, tex);
                // Mặt bài nhiễm ngả đỏ (mặt sau nhiễm đã có ảnh riêng).
                Placeholder.SetColor(face, FaceUp && Card.IsInfected ? new Color(1f, 0.72f, 0.72f) : Color.white);
            }
            Placeholder.SetColor(body, FaceUp ? FaceColor(d.type) : (Card.IsInfected ? BackInfected : Back));
            // Lá có ảnh đã in sẵn tên trong cuộn giấy (tools/compose_cards.py); chữ 3D chỉ cho lá chưa có ảnh.
            label.gameObject.SetActive(FaceUp && tex == null);
            badges.SetActive(FaceUp && numbers);
            if (!FaceUp) { info.gameObject.SetActive(false); sticker.SetActive(false); return; }

            power.text = d.power.ToString();
            cost.text = "♥" + d.heartCost;
            var effect = CardText.Short(d);
            if (Card.IsInfected) effect = effect.Length > 0 ? effect + " · nhiễm" : "Đã nhiễm";
            bool hasEffect = effect.Length > 0;
            info.gameObject.SetActive(hasEffect);
            sticker.SetActive(hasEffect);
            info.text = effect;
            info.color = Card.IsInfected ? InfectedInk : Ink;
            if (tex == null)
            {
                // Chưa có ảnh: tên to giữa lá.
                label.transform.localPosition = new Vector3(0, 0.0025f, 0);
                label.rectTransform.sizeDelta = new Vector2(Width * 0.9f, Length * 0.5f);
                label.textWrappingMode = TextWrappingModes.Normal;
                label.text = d.displayName;
            }
        }

        static Texture BackFor(CardInstance c)
        {
            var arr = InfectedBackArt;
            int i = (int)c.InfectedBy;
            if (c.IsInfected && arr != null && i < arr.Length && arr[i] != null) return arr[i];
            return BackArt;
        }

        static Color FaceColor(CardType t) => t switch
        {
            CardType.Medicine => new Color(0.78f, 0.86f, 0.9f),
            CardType.Memory => new Color(0.86f, 0.74f, 0.55f),
            CardType.Pain => new Color(0.75f, 0.45f, 0.42f),
            _ => new Color(0.9f, 0.87f, 0.8f),
        };

        void Update()
        {
            float k = 1 - Mathf.Exp(-14f * Time.deltaTime);
            var target = TargetPos;
            var rot = TargetRot;
            var cam = Camera.main;
            if (Hovered && !Dragging && cam != null)
            {
                // Rê chuột: lá bay về phía mắt Hans và quay thẳng mặt vào camera để đọc rõ tên, số, hiệu ứng.
                var toCam = cam.transform.position - TargetPos;
                target = TargetPos + toCam * InspectPull;
                rot = Quaternion.LookRotation(Vector3.ProjectOnPlane(cam.transform.up, toCam), toCam);
            }
            transform.position = Vector3.Lerp(transform.position, target, k);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, k);
        }
    }
}
