using System.Collections;
using UnityEngine;

namespace Rejection
{
    /// Đối thủ ngồi đối diện, không rõ mặt: áo hoodie, mũ trùm chỉ có bóng tối, đôi tay nhợt có vết khâu.
    public class OpponentPuppet : MonoBehaviour
    {
        public AudioClip[] breathing;
        public AudioClip knockClip;

        Transform body, head, hand, armR;
        Vector3 handRest;
        AudioSource source;
        float nextBreath;

        public static OpponentPuppet Create(Transform parent, Vector3 localPos, TableArt art)
        {
            var go = new GameObject("Opponent");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var p = go.AddComponent<OpponentPuppet>();
            var hoodie = art != null ? art.hoodie : null;
            var skin = art != null ? art.skinStitched : null;
            var cloth = new Color(0.45f, 0.45f, 0.48f);
            var pale = new Color(0.78f, 0.74f, 0.7f);

            // Ghế gỗ phía sau.
            var wood = art != null ? art.tableWood : null;
            Placeholder.Textured(PrimitiveType.Cube, "ChairBack", go.transform, new Vector3(0, 0.45f, 0.24f), new Vector3(0.5f, 0.75f, 0.04f), wood, new Color(0.55f, 0.45f, 0.4f));
            foreach (var x in new[] { -0.23f, 0.23f })
                Placeholder.Textured(PrimitiveType.Cube, "ChairPost", go.transform, new Vector3(x, 0.4f, 0.22f), new Vector3(0.05f, 0.95f, 0.05f), wood, new Color(0.45f, 0.36f, 0.32f));

            // Lok trong áo hoodie: thân, mũ trùm, trong mũ chỉ là khoảng tối.
            var hood = Placeholder.Textured(PrimitiveType.Sphere, "Hood", go.transform, new Vector3(0, 0.66f, 0.01f), new Vector3(0.27f, 0.31f, 0.28f), hoodie, cloth * 0.8f).transform;
            p.head = hood;
            Placeholder.Shape(PrimitiveType.Sphere, "Void", hood, new Vector3(0, -0.06f, -0.38f), new Vector3(0.68f, 0.72f, 0.3f), Color.black);
            foreach (var x in new[] { -0.045f, 0.045f })
            {
                var cord = Placeholder.Shape(PrimitiveType.Cylinder, "Drawstring", go.transform, Vector3.zero, Vector3.one, new Color(0.7f, 0.68f, 0.64f));
                Placeholder.Segment(cord.transform, new Vector3(x, 0.52f, -0.14f), new Vector3(x * 1.2f, 0.4f, -0.16f), 0.007f);
            }

            // Hai tay: tay trái đặt yên, tay phải làm cử chỉ. Da nhợt, cổ tay có vết khâu.
            p.handRest = new Vector3(0.18f, 0.33f, -0.3f);
            p.hand = Hand(go.transform, p.handRest, skin, pale);
            var left = Hand(go.transform, new Vector3(-0.17f, 0.33f, -0.28f), skin, pale);
            left.localRotation = Quaternion.Euler(0, 15, 0);
            // Model Lộc thật (ngồi gù, tay IK tới đôi tay khâu); đầu và bàn tay model co lại, thay bằng mũ trùm và tay khâu.
            var cast = CastArt.Load();
            var rig = cast != null ? CharacterRig.Spawn(cast.loc, "Lok", go.transform, new Vector3(0, -0.8f, 0.05f), 180, 1.75f) : null;
            if (rig != null)
            {
                rig.sit = true;
                rig.lean = 0.3f;
                rig.rightTarget = Wrist(p.hand);
                rig.leftTarget = Wrist(left);
                rig.Hide("Head", "LeftHand", "RightHand");
                rig.AlignHead(hood.position + Vector3.down * 0.04f);
            }
            else
            {
                p.body = Placeholder.Textured(PrimitiveType.Capsule, "Body", go.transform, new Vector3(0, 0.1f, 0), new Vector3(0.45f, 0.45f, 0.3f), hoodie, cloth).transform;
                p.armR = Placeholder.Textured(PrimitiveType.Capsule, "ArmR", go.transform, Vector3.zero, Vector3.one, hoodie, cloth).transform;
                var armL = Placeholder.Textured(PrimitiveType.Capsule, "ArmL", go.transform, Vector3.zero, Vector3.one, hoodie, cloth).transform;
                Placeholder.Segment(armL, ShoulderL, left.localPosition + new Vector3(0, 0.01f, 0.07f), 0.085f);
            }
            p.source = go.AddComponent<AudioSource>();
            p.source.spatialBlend = 1;
            p.nextBreath = Time.time + 2;
            return p;
        }

        static readonly Vector3 ShoulderL = new Vector3(-0.19f, 0.42f, -0.02f), ShoulderR = new Vector3(0.19f, 0.42f, -0.02f);

        /// Điểm cổ tay (sau lòng bàn tay) để IK tay áo model chạm tới.
        static Transform Wrist(Transform hand)
        {
            var w = new GameObject("Wrist").transform;
            w.SetParent(hand, false);
            w.localPosition = new Vector3(0, 0.01f, 0.06f);
            return w;
        }

        static Transform Hand(Transform parent, Vector3 pos, Texture skin, Color pale)
        {
            var h = new GameObject("Hand").transform;
            h.SetParent(parent, false);
            h.localPosition = pos;
            Placeholder.Textured(PrimitiveType.Sphere, "Palm", h, Vector3.zero, new Vector3(0.075f, 0.028f, 0.09f), skin, pale, 0.3f);
            for (int i = 0; i < 4; i++)
            {
                var f = Placeholder.Textured(PrimitiveType.Capsule, "Finger", h, Vector3.zero, Vector3.one, skin, pale, 0.3f);
                float x = -0.027f + i * 0.018f;
                Placeholder.Segment(f.transform, new Vector3(x, 0, -0.03f), new Vector3(x * 1.1f, -0.008f, -0.075f + Mathf.Abs(i - 1.5f) * 0.008f), 0.014f);
            }
            var thumb = Placeholder.Textured(PrimitiveType.Capsule, "Thumb", h, Vector3.zero, Vector3.one, skin, pale, 0.3f);
            Placeholder.Segment(thumb.transform, new Vector3(-0.03f * Mathf.Sign(pos.x), 0, -0.01f), new Vector3(-0.05f * Mathf.Sign(pos.x), -0.004f, -0.045f), 0.015f);
            // Vết khâu quanh cổ tay.
            Placeholder.Shape(PrimitiveType.Cylinder, "WristStitches", h, new Vector3(0, 0, 0.045f), new Vector3(0.06f, 0.003f, 0.04f), new Color(0.25f, 0.02f, 0.03f))
                .transform.localRotation = Quaternion.Euler(90, 0, 0);
            return h;
        }

        IEnumerator MoveHand(Vector3 localTarget, float duration)
        {
            var from = hand.localPosition;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                hand.localPosition = Vector3.Lerp(from, localTarget, Mathf.SmoothStep(0, 1, t / duration));
                yield return null;
            }
            hand.localPosition = localTarget;
        }

        Vector3 Local(Vector3 world) => transform.InverseTransformPoint(world);

        public IEnumerator Deal(Vector3 deckWorld)
        {
            yield return MoveHand(Local(deckWorld) + Vector3.up * 0.03f, 0.3f);
            yield return MoveHand(handRest, 0.3f);
        }

        /// Đẩy nhẹ về phía Hans (gợi ý "bắt chước đặt bài vào ô").
        public IEnumerator Push(Vector3 slotWorld)
        {
            var at = Local(slotWorld) + Vector3.up * 0.03f;
            yield return MoveHand(at, 0.35f);
            yield return MoveHand(at + new Vector3(0, 0, -0.08f), 0.25f);
            yield return new WaitForSeconds(0.2f);
            yield return MoveHand(handRest, 0.4f);
        }

        /// Gõ bàn: tín hiệu lật bài.
        public IEnumerator Knock()
        {
            var up = handRest + Vector3.up * 0.08f;
            var down = new Vector3(handRest.x, Local(transform.parent.position).y + 0.015f, handRest.z);
            yield return MoveHand(up, 0.15f);
            yield return MoveHand(down, 0.07f);
            if (knockClip != null) source.PlayOneShot(knockClip);
            yield return MoveHand(handRest, 0.2f);
        }

        /// Giơ một lá lên cho Hans thấy (lá vừa rút trùng lá Hans vừa bỏ).
        public IEnumerator Show(CardView card, float seconds)
        {
            var oldPos = card.TargetPos; var oldRot = card.TargetRot;
            card.TargetPos = transform.TransformPoint(new Vector3(0, 0.5f, -0.45f));
            card.TargetRot = Quaternion.Euler(-75, 0, 0);   // mặt bài quay về phía Hans
            yield return card.Flip(true);
            yield return new WaitForSeconds(seconds);
            yield return card.Flip(false);
            card.TargetPos = oldPos; card.TargetRot = oldRot;
        }

        void Update()
        {
            float breath = Mathf.Sin(Time.time * 1.3f);
            if (body != null) body.localScale = new Vector3(0.45f, 0.45f + breath * 0.008f, 0.3f);
            // Đầu nghiêng chậm, thỉnh thoảng giật nhẹ.
            float twitch = Mathf.PerlinNoise(Time.time * 0.7f, 3.1f) > 0.78f ? Mathf.Sin(Time.time * 40f) * 1.5f : 0;
            head.localRotation = Quaternion.Euler(8 + breath * 1.5f, 0, Mathf.Sin(Time.time * 0.23f) * 9f + twitch);
            if (armR != null) Placeholder.Segment(armR, ShoulderR, hand.localPosition + new Vector3(0, 0.01f, 0.07f), 0.085f);
            if (Time.time > nextBreath && breathing != null && breathing.Length > 0)
            {
                source.PlayOneShot(breathing[Random.Range(0, breathing.Length)]);
                nextBreath = Time.time + Random.Range(5f, 9f);
            }
        }
    }
}
