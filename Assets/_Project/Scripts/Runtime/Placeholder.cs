using TMPro;
using UnityEngine;

namespace Rejection
{
    /// Dựng hình tạm bằng primitive. Art thật làm sau sẽ thay các object này.
    public static class Placeholder
    {
        static Material baseMaterial;
        /// URP Lit cho primitive (Default-Material của CreatePrimitive không chạy với URP trong bản build).
        public static Material BaseMaterial => baseMaterial != null ? baseMaterial : baseMaterial = Resources.Load<Material>("PlaceholderLit");

        public static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Color color, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            if (BaseMaterial != null) go.GetComponent<Renderer>().sharedMaterial = BaseMaterial;
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            SetColor(go, color);
            return go;
        }

        public static GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 scale, Color color, bool collider = false) =>
            Shape(PrimitiveType.Cube, name, parent, localPos, scale, color, collider);

        public static void SetColor(GameObject go, Color c)
        {
            var r = go.GetComponent<Renderer>();
            if (r == null) return;
            var m = r.material;   // instance riêng, chấp nhận được cho placeholder
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            m.color = c;
        }

        public static void SetTexture(GameObject go, Texture tex, float smoothness = 0.1f, Vector2? tiling = null)
        {
            if (tex == null) return;
            var m = go.GetComponent<Renderer>().material;
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);   // mặc định: giấy, không bóng
            m.mainTexture = tex;
            m.mainTextureScale = tiling ?? Vector2.one;
            if (m.HasProperty("_BaseMap")) m.SetTextureScale("_BaseMap", tiling ?? Vector2.one);
        }

        /// Box/Shape có texture: màu thành tint, thiếu texture thì giữ màu trơn.
        public static GameObject Textured(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale,
            Texture tex, Color tint, float smoothness = 0.1f, Vector2? tiling = null, bool collider = false)
        {
            var go = Shape(type, name, parent, localPos, scale, tint, collider);
            SetTexture(go, tex, smoothness, tiling);
            return go;
        }

        /// Đặt cylinder/capsule (cao 2 đơn vị) nối từ a tới b (toạ độ local của parent).
        public static void Segment(Transform t, Vector3 a, Vector3 b, float thickness)
        {
            var d = b - a;
            t.localPosition = (a + b) / 2;
            t.localRotation = Quaternion.FromToRotation(Vector3.up, d);
            t.localScale = new Vector3(thickness, d.magnitude / 2, thickness);
        }

        /// Quad nằm phẳng (mặt hướng lên), ảnh đứng thẳng khi nhìn từ phía Hans.
        public static GameObject FlatQuad(string name, Transform parent, Vector3 localPos, Vector2 size, float yaw = 0)
        {
            var go = Shape(PrimitiveType.Quad, name, parent, localPos, new Vector3(size.x, size.y, 1), Color.white);
            go.transform.localRotation = Quaternion.Euler(90, yaw, 0);
            return go;
        }

        /// Vết máu trên mặt phẳng: dùng material alpha-clip chung (không instance).
        public static GameObject Decal(string name, Transform parent, Vector3 localPos, Vector2 size, float yaw, Material mat)
        {
            if (mat == null) return null;
            var go = FlatQuad(name, parent, localPos, size, yaw);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        /// Font chữ 3D, do CardTableController gán từ TableArt. Null thì TMP dùng font mặc định.
        public static TMP_FontAsset BodyFont, ScrawlFont;

        /// Chữ 3D (TextMeshPro, SDF nên nét ở mọi khoảng cách) nằm phẳng, đọc được từ phía Hans.
        /// height = chiều cao 1 dòng (m). width > 0: tự thu nhỏ chữ cho vừa bề ngang đó.
        public static TextMeshPro FlatText(string name, Transform parent, Vector3 localPos, string text, float height, Color color,
            bool bold = false, TMP_FontAsset font = null, float width = 0, float outline = 0, Color? outlineColor = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var tm = go.AddComponent<TextMeshPro>();
            var f = font != null ? font : BodyFont;
            if (f != null) tm.font = f;
            float size = height * 10;   // TMP 3D: fontSize 1 ~ 0.1 m chiều cao dòng
            tm.fontSize = size;
            tm.alignment = TextAlignmentOptions.Center;
            tm.textWrappingMode = TextWrappingModes.NoWrap;
            tm.overflowMode = TextOverflowModes.Overflow;
            tm.rectTransform.sizeDelta = new Vector2(width > 0 ? width : 1, height * 1.4f);
            if (width > 0)
            {
                tm.enableAutoSizing = true;
                tm.fontSizeMax = size;
                tm.fontSizeMin = size * 0.35f;
            }
            tm.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tm.color = color;
            if (outline > 0)
            {
                tm.outlineWidth = outline;
                tm.outlineColor = outlineColor ?? Color.black;
            }
            tm.text = text;
            go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return tm;
        }
    }
}
