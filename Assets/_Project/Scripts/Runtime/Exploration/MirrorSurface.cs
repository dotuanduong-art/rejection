using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rejection
{
    /// Gương thật: camera phản chiếu đặt tại mắt người chơi lật qua mặt phẳng gương, frustum lệch trục có near = mặt gương.
    /// transform.forward = hướng gương nhìn ra phòng; transform.position = tâm mặt gương.
    public class MirrorSurface : MonoBehaviour
    {
        public const int ReflectLayer = 31;   // chỉ camera gương thấy (thân Nhân, cô bé trong gương)
        const int FaceLayer = 30;             // mặt gương: camera gương không được vẽ chính nó (đọc RT khi đang ghi)
        const float MaxDist = 8f;   // đứng ở cửa phòng tắm vẫn thấy ảnh phản chiếu

        public float w = 0.9f, h = 0.7f;
        public Camera cam;
        public RenderTexture rt;
        public Renderer face;

        Camera main;
        bool bodyTried;
        Material live, dead;

        void Start()
        {
            // Độ phân giải thấp + Point cho hợp phong cách PS1 và rẻ.
            rt = new RenderTexture(Mathf.Max(16, Mathf.RoundToInt(96 * w / h)), 96, 16) { filterMode = FilterMode.Point, name = "MirrorRT" };

            var cgo = new GameObject("MirrorCam");
            cgo.transform.SetParent(transform, false);
            cam = cgo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = ~(1 << FaceLayer);
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.enabled = false;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false;
            data.renderShadows = false;

            var q = Placeholder.Shape(PrimitiveType.Quad, "MirrorGlass", transform, Vector3.zero, new Vector3(w, h, 1), Color.white);
            q.layer = FaceLayer;
            q.transform.localRotation = Quaternion.Euler(0, 180, 0);   // mặt thấy được của Quad quay về -Z, xoay 180 để nhìn ra +forward (phòng)
            face = q.GetComponent<Renderer>();
            face.shadowCastingMode = ShadowCastingMode.Off;
            face.receiveShadows = false;
            var m = face.material;
            m.SetTexture("_BaseMap", rt);
            m.SetTextureScale("_BaseMap", new Vector2(-1, 1));   // ảnh camera gương bị đảo trái-phải so với gương thật
            m.SetTextureOffset("_BaseMap", new Vector2(1, 0));
            m.SetColor("_BaseColor", new Color(1.6f, 1.7f, 1.7f));   // nhấc sáng: hẻm tối nên ảnh phản chiếu dễ đen kịt
            if (m.HasProperty("_Unlit")) m.SetFloat("_Unlit", 1);
            if (m.HasProperty("_Emission")) m.SetFloat("_Emission", 1);
            live = m;
            dead = new Material(m);
            dead.SetTexture("_BaseMap", null);
            dead.SetColor("_BaseColor", new Color(0.07f, 0.09f, 0.11f));
        }

        void LateUpdate()
        {
            if (cam == null) return;
            var mc = Camera.main;
            if (mc == null) return;
            if (mc != main)
            {
                main = mc;
                main.cullingMask &= ~(1 << ReflectLayer);
                cam.depth = main.depth - 1;
            }
            if (!bodyTried && FirstPersonController.I != null) { bodyTried = true; SpawnBody(); }

            Vector3 n = transform.forward, p = transform.position, e = main.transform.position;
            float d = Vector3.Dot(e - p, n);
            // Ngoài khung hình thì khỏi dựng thêm một lượt render.
            bool on = d >= 0.05f && Vector3.Distance(e, p) <= MaxDist && (face == null || GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(main), face.bounds));
            cam.enabled = on;
            // Tắt camera thì mặt gương đổi sang kính xám xanh tối tĩnh, không để lộ khung gỗ trần hay ảnh cũ.
            if (face != null) face.sharedMaterial = on ? live : dead;
            if (!on) return;

            // Mắt ảo nằm sau gương; từ đó nhìn xuyên mặt gương ra phòng, tức hướng +n (thử: người đứng trước gương nhìn -n, ảnh ảo đứng ngay sau lưng gương nhìn +n).
            cam.transform.SetPositionAndRotation(e - 2 * d * n, Quaternion.LookRotation(n, Vector3.up));
            var c = cam.transform.InverseTransformPoint(p);   // c.z == d
            cam.projectionMatrix = Matrix4x4.Frustum(c.x - w / 2, c.x + w / 2, c.y - h / 2, c.y + h / 2, d, d + 15);
        }

        void SpawnBody()
        {
            var art = CastArt.Load();
            var par = FirstPersonController.I.transform;
            CharacterRig rig = art != null ? CharacterRig.Spawn(art.nhan, "Reflection", par, Vector3.zero, 0, 1.72f) : null;
            Transform body = rig != null ? rig.transform
                : Placeholder.Shape(PrimitiveType.Capsule, "Reflection", par, new Vector3(0, 0.86f, 0), new Vector3(0.45f, 0.86f, 0.35f), new Color(0.12f, 0.12f, 0.14f)).transform;
            foreach (var t in body.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = ReflectLayer;
            foreach (var r in body.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;
        }

        void OnDestroy()
        {
            if (rt != null) { rt.Release(); Destroy(rt); }
        }
    }
}
