using System.Collections.Generic;
using UnityEngine;

namespace Rejection
{
    /// Hình của nguồn sáng. None: ánh sáng phụ không có vật (ánh cửa sổ, ánh dội).
    public enum LampKind { None, Bare, Pendant, Sconce, Candle, Oil, Chandelier }

    /// Dựng chụp/bóng đèn bằng khối nhỏ. Bóng đèn tự phát sáng (_Emission của PS1Lit) theo đèn thật qua LampGlow.
    public static class LampFixtures
    {
        static readonly Color Brass = new Color(0.32f, 0.24f, 0.12f), Iron = new Color(0.1f, 0.09f, 0.08f), Wax = new Color(0.82f, 0.78f, 0.66f);
        public static readonly Color DeadGlass = new Color(0.16f, 0.15f, 0.13f);
        /// Đặt model CC0 (tên, cha, vị trí đáy local, chiều cao) → null nếu thiếu; MansionGreybox gán. Không có thì dựng bằng khối.
        public static System.Func<string, Transform, Vector3, float, GameObject> Model;
        static bool Use(string n, Transform t, Vector3 at, float h) => Model != null && Model(n, t, at, h) != null;

        /// Dựng hình loại kind tại gốc t (gốc = chỗ phát sáng; Sconce quay mặt +Z, tường ở phía −Z). Trả về các phần sẽ phát sáng.
        public static List<Renderer> Build(LampKind kind, Transform t, Color glow)
        {
            var g = new List<Renderer>();
            switch (kind)
            {
                case LampKind.Bare:
                    Part(PrimitiveType.Cylinder, "Cord", t, new Vector3(0, 0.17f, 0), new Vector3(0.012f, 0.15f, 0.012f), Iron);
                    Part(PrimitiveType.Cylinder, "Socket", t, new Vector3(0, 0.05f, 0), new Vector3(0.035f, 0.025f, 0.035f), Brass);
                    g.Add(Part(PrimitiveType.Sphere, "Bulb", t, new Vector3(0, -0.01f, 0), new Vector3(0.065f, 0.08f, 0.065f), glow));
                    break;
                case LampKind.Pendant when Use("lampSquareCeiling", t, new Vector3(0, -0.03f, 0), 0.33f):
                    g.Add(Part(PrimitiveType.Sphere, "Bulb", t, new Vector3(0, -0.02f, 0), new Vector3(0.08f, 0.08f, 0.08f), glow));
                    break;
                case LampKind.Pendant:
                    Part(PrimitiveType.Cylinder, "Cord", t, new Vector3(0, 0.2f, 0), new Vector3(0.012f, 0.12f, 0.012f), Iron);
                    Part(PrimitiveType.Cylinder, "Shade", t, new Vector3(0, 0.06f, 0), new Vector3(0.42f, 0.035f, 0.42f), new Color(0.18f, 0.2f, 0.16f));
                    Part(PrimitiveType.Cylinder, "Cap", t, new Vector3(0, 0.1f, 0), new Vector3(0.12f, 0.03f, 0.12f), new Color(0.18f, 0.2f, 0.16f));
                    g.Add(Part(PrimitiveType.Sphere, "Bulb", t, new Vector3(0, 0.0f, 0), new Vector3(0.09f, 0.09f, 0.09f), glow));
                    break;
                case LampKind.Sconce when Use("lampWall", t, new Vector3(0, -0.16f, -0.07f), 0.3f):
                    g.Add(Part(PrimitiveType.Sphere, "Bulb", t, new Vector3(0, 0.0f, 0), new Vector3(0.06f, 0.07f, 0.06f), glow));
                    break;
                case LampKind.Sconce:
                    Part(PrimitiveType.Cube, "Plate", t, new Vector3(0, -0.06f, -0.135f), new Vector3(0.08f, 0.16f, 0.015f), Brass);
                    Part(PrimitiveType.Cube, "Arm", t, new Vector3(0, -0.1f, -0.07f), new Vector3(0.015f, 0.015f, 0.13f), Brass);
                    Part(PrimitiveType.Cylinder, "Cup", t, new Vector3(0, -0.09f, 0), new Vector3(0.06f, 0.015f, 0.06f), Brass);
                    g.Add(Part(PrimitiveType.Cylinder, "Shade", t, new Vector3(0, 0.0f, 0), new Vector3(0.12f, 0.07f, 0.12f), glow * 0.8f));
                    g.Add(Part(PrimitiveType.Sphere, "Bulb", t, new Vector3(0, 0.02f, 0), new Vector3(0.05f, 0.06f, 0.05f), glow));
                    break;
                case LampKind.Candle when Use("candle", t, new Vector3(0, -0.155f, 0), 0.15f):
                    g.Add(Part(PrimitiveType.Sphere, "Flame", t, new Vector3(0, 0.02f, 0), new Vector3(0.018f, 0.04f, 0.018f), glow));
                    break;
                case LampKind.Candle:
                    Part(PrimitiveType.Cylinder, "Dish", t, new Vector3(0, -0.15f, 0), new Vector3(0.09f, 0.008f, 0.09f), Brass);
                    Part(PrimitiveType.Cylinder, "Wax", t, new Vector3(0, -0.09f, 0), new Vector3(0.035f, 0.055f, 0.035f), Wax);
                    g.Add(Part(PrimitiveType.Sphere, "Flame", t, new Vector3(0, -0.015f, 0), new Vector3(0.018f, 0.04f, 0.018f), glow));
                    break;
                case LampKind.Oil:
                    OilLamp(t, glow, g);
                    break;
                case LampKind.Chandelier:
                    // Vòng sáu bóng nến trên đế đèn chùm; một nửa đã cháy (không sáng).
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * Mathf.PI / 3;
                        var p = new Vector3(Mathf.Cos(a) * 0.38f, 0.25f, Mathf.Sin(a) * 0.38f);
                        Part(PrimitiveType.Cylinder, "Cup", t, p + new Vector3(0, -0.06f, 0), new Vector3(0.05f, 0.012f, 0.05f), Brass);
                        var b = Part(PrimitiveType.Sphere, "Bulb", t, p, new Vector3(0.05f, 0.08f, 0.05f), i % 2 == 0 ? glow : DeadGlass);
                        if (i % 2 == 0) g.Add(b);
                    }
                    break;
            }
            return g;
        }

        /// Đèn dầu: đế, bầu dầu, ống khói kính, chụp và quai (gốc t = ngọn lửa). Dùng cho đèn đầu giường và đèn ông Đức cầm.
        public static Transform OilLamp(Transform t, Color glow, List<Renderer> g)
        {
            Part(PrimitiveType.Cylinder, "Foot", t, new Vector3(0, -0.15f, 0), new Vector3(0.11f, 0.012f, 0.11f), Brass);
            Part(PrimitiveType.Sphere, "Font", t, new Vector3(0, -0.11f, 0), new Vector3(0.12f, 0.07f, 0.12f), Brass);
            Part(PrimitiveType.Cylinder, "Collar", t, new Vector3(0, -0.07f, 0), new Vector3(0.05f, 0.012f, 0.05f), Iron);
            g?.Add(Part(PrimitiveType.Cylinder, "Chimney", t, new Vector3(0, 0.0f, 0), new Vector3(0.065f, 0.065f, 0.065f), glow * 0.55f));
            g?.Add(Part(PrimitiveType.Sphere, "Flame", t, new Vector3(0, -0.02f, 0), new Vector3(0.02f, 0.045f, 0.02f), glow));
            Part(PrimitiveType.Cylinder, "Cap", t, new Vector3(0, 0.075f, 0), new Vector3(0.075f, 0.01f, 0.075f), Iron);
            // Quai cong: ba đoạn thép mảnh nối từ đế lên trên chụp; điểm giữa (Handle) là chỗ tay cầm.
            var h = new GameObject("Handle").transform;
            h.SetParent(t, false);
            h.localPosition = new Vector3(0, 0.15f, 0);
            Bar(t, new Vector3(-0.065f, -0.11f, 0), new Vector3(-0.065f, 0.11f, 0));
            Bar(t, new Vector3(0.065f, -0.11f, 0), new Vector3(0.065f, 0.11f, 0));
            Bar(t, new Vector3(-0.065f, 0.11f, 0), new Vector3(0, 0.15f, 0));
            Bar(t, new Vector3(0.065f, 0.11f, 0), new Vector3(0, 0.15f, 0));
            return h;
        }

        static void Bar(Transform t, Vector3 a, Vector3 b)
        {
            var go = Part(PrimitiveType.Cylinder, "Bail", t, Vector3.zero, Vector3.one, Iron).gameObject;
            Placeholder.Segment(go.transform, a, b, 0.008f);
        }

        static Renderer Part(PrimitiveType type, string name, Transform t, Vector3 pos, Vector3 scale, Color c)
        {
            var r = Placeholder.Shape(type, name, t, pos, scale, c).GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // đèn nằm trong chụp: không được tự che mình
            return r;
        }
    }

    /// Bóng đèn sáng theo đèn: đèn tắt / chập chờn / bị ScareDirector hạ sáng thì bóng tối theo.
    [RequireComponent(typeof(Light))]
    public class LampGlow : MonoBehaviour
    {
        public Renderer[] parts;
        public Color glow;
        Light l;
        float baseI, last = -1;

        void Start()
        {
            l = GetComponent<Light>();
            var f = GetComponent<LampFlicker>();
            baseI = f != null ? f.BaseIntensity : l.intensity;
        }

        void LateUpdate()
        {
            float k = l.enabled && l.gameObject.activeInHierarchy ? Mathf.Clamp01(l.intensity / Mathf.Max(baseI, 1e-3f)) : 0;
            if (Mathf.Abs(k - last) < 0.03f) return;
            last = k;
            foreach (var r in parts)
            {
                var m = r.material;
                m.SetFloat("_Emission", k);
                m.SetColor("_BaseColor", Color.Lerp(LampFixtures.DeadGlass, glow, k));
            }
        }
    }
}

namespace Rejection
{
    /// Chỉ vài đèn gần camera nhất được đổ bóng. Bật bóng cho cả nhà thì atlas bóng URP (4096) tràn,
    /// URP hạ độ phân giải mọi bóng xuống thấp → vật mỏng (tờ giấy, mặt bàn) đen xì tùy góc nhìn.
    public class ShadowBudget : MonoBehaviour
    {
        public static readonly System.Collections.Generic.List<Light> Lamps = new System.Collections.Generic.List<Light>();
        const int Max = 4;   // 4 đèn × 6 mặt + đèn dầu ông Đức 6 + đèn pin 1 = 31 bóng, vừa atlas ở 512 px
        float next;

        void OnDestroy() => Lamps.Clear();

        /// Ghim bóng ở mức Medium (512 px): mặc định High làm atlas tràn, URP hạ độ phân giải khác nhau theo số đèn trong khung hình.
        public static void Medium(Light l)
        {
            if (!l.TryGetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(out var d))
                d = l.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>();
            d.additionalLightsShadowResolutionTier = UnityEngine.Rendering.Universal.UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium;
        }

        void Update()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.2f;
            var cam = Camera.main;
            if (cam == null) return;
            Lamps.RemoveAll(l => l == null);
            var p = cam.transform.position;
            Lamps.Sort((a, b) => Score(a, p).CompareTo(Score(b, p)));
            for (int i = 0; i < Lamps.Count; i++)
            {
                var want = i < Max && Score(Lamps[i], p) < 0 ? LightShadows.Soft : LightShadows.None;
                if (Lamps[i].shadows != want) Lamps[i].shadows = want;
            }
        }

        /// Âm khi camera nằm trong tầm đèn; đèn tắt/ẩn xếp cuối.
        static float Score(Light l, Vector3 p) =>
            l.enabled && l.isActiveAndEnabled && l.intensity > 0.01f ? Vector3.Distance(l.transform.position, p) - l.range : float.MaxValue;
    }
}
