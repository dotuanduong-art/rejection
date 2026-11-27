using System.Collections.Generic;
using UnityEngine;

namespace Rejection
{
    /// Tạo dáng bằng code cho model rig Mixamo (không có clip animation): ngồi/đứng, tay buông hoặc IK tới điểm,
    /// thở, nghiêng đầu. Mỗi frame trả xương về T-pose rồi xoay theo hướng thế giới tính trên trục của object này
    /// (forward = hướng nhân vật nhìn).
    public class CharacterRig : MonoBehaviour
    {
        public bool sit;
        [Tooltip("Vị trí xương hông (local) khi ngồi")] public Vector3 hipsSeat;
        public Transform leftTarget, rightTarget;
        [Tooltip("Gù lưng về trước (0 = thẳng)")] public float lean = 0.1f;
        public float breath = 1;
        [Tooltip("Xoay đầu thêm: x cúi, y quay ngang (độ)")] public Vector2 headTurn;
        [Tooltip("Hướng gối tay (local): khuỷu chỉ ra ngoài, xuống dưới")] public Vector3 elbowHint = new Vector3(1, -1, -0.3f);
        [Tooltip("Hai chân duỗi ra trước (ngồi ghế xe)")] public float legReach = 0.1f;
        [Tooltip("Tốc độ bước (rad/giây, ~4.5 × m/s); 0 = đứng yên")] public float walkRate;
        [Tooltip("Quỳ một gối")] public bool kneel;

        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        Transform[] all;
        Quaternion[] restRot;
        Vector3[] restPos;
        float phase, walkPhase, walkAmp;

        public Transform Bone(string n) => bones.TryGetValue(n, out var t) ? t : null;

        /// Đặt model: material PS1 có texture, co cho cao đúng height, chân chạm gốc, mặt nhìn theo forward của gốc.
        public static CharacterRig Spawn(CastArt.Model m, string name, Transform parent, Vector3 localPos, float yaw, float height = 1.7f)
        {
            if (m.prefab == null) return null;
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            root.localRotation = Quaternion.Euler(0, yaw, 0);
            var go = Instantiate(m.prefab, root);
            go.name = "Model";
            var mat = new Material(Placeholder.BaseMaterial);
            if (m.tex != null) { mat.SetTexture("_BaseMap", m.tex); mat.mainTexture = m.tex; }
            mat.SetFloat("_Smoothness", 0.05f);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                var mats = new Material[Mathf.Max(1, mesh != null ? mesh.subMeshCount : 1)];
                for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                r.sharedMaterials = mats;
                if (r is SkinnedMeshRenderer smr) smr.updateWhenOffscreen = true;   // tạo dáng bằng code: bounds gốc không còn đúng
            }
            foreach (var a in go.GetComponentsInChildren<Animator>()) a.enabled = false;
            var b = Bounds(go);
            if (b.size.y > 1e-4f) go.transform.localScale *= height / b.size.y;
            b = Bounds(go);
            go.transform.position += root.position - new Vector3(b.center.x, b.min.y, b.center.z);
            var rig = root.gameObject.AddComponent<CharacterRig>();
            rig.Init(go.transform);
            return rig;
        }

        static Bounds Bounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        void Init(Transform model)
        {
            all = model.GetComponentsInChildren<Transform>();
            restRot = new Quaternion[all.Length];
            restPos = new Vector3[all.Length];
            for (int i = 0; i < all.Length; i++)
            {
                restRot[i] = all[i].localRotation;
                restPos[i] = all[i].localPosition;
                var n = all[i].name;
                bones[n.Substring(n.LastIndexOf(':') + 1)] = all[i];   // "mixamorig:LeftArm" → "LeftArm"
            }
            // Rig Rigify (model ông Đức): đổi tên xương DEF-* sang tên Mixamo mà code tạo dáng dùng.
            foreach (var (mix, def) in RigifyNames)
                if (!bones.ContainsKey(mix) && bones.TryGetValue(def, out var t)) bones[mix] = t;
            var hips = Bone("Hips");
            if (hips != null) hipsSeat = transform.InverseTransformPoint(hips.position) + new Vector3(0, -0.45f, 0.1f);
            phase = Random.value * 10;
        }

        static readonly (string, string)[] RigifyNames =
        {
            ("Hips", "DEF-spine"), ("Spine", "DEF-spine.001"), ("Spine1", "DEF-spine.002"), ("Spine2", "DEF-spine.003"),
            ("Neck", "DEF-spine.004"), ("Head", "DEF-spine.006"),
            ("LeftUpLeg", "DEF-thigh.L"), ("LeftLeg", "DEF-shin.L"), ("LeftFoot", "DEF-foot.L"), ("LeftToeBase", "DEF-toe.L"),
            ("RightUpLeg", "DEF-thigh.R"), ("RightLeg", "DEF-shin.R"), ("RightFoot", "DEF-foot.R"), ("RightToeBase", "DEF-toe.R"),
            ("LeftArm", "DEF-upper_arm.L"), ("LeftForeArm", "DEF-forearm.L"), ("LeftHand", "DEF-hand.L"),
            ("RightArm", "DEF-upper_arm.R"), ("RightForeArm", "DEF-forearm.R"), ("RightHand", "DEF-hand.R"),
        };

        /// Giấu phần model bị che (đầu trong mũ trùm, bàn tay thay bằng tay khâu): co xương về 0.
        public void Hide(params string[] names)
        {
            foreach (var n in names) { var t = Bone(n); if (t != null) t.localScale = Vector3.one * 0.001f; }
        }

        /// Dời hông sao cho xương đầu nằm đúng điểm này (dùng sau khi đã chọn dáng).
        public void AlignHead(Vector3 world)
        {
            Solve();
            var head = Bone("Head");
            if (head == null) return;
            hipsSeat += transform.InverseTransformVector(world - head.position);
            Solve();
        }

        void LateUpdate()
        {
            walkPhase += walkRate * Time.deltaTime;
            walkAmp = Mathf.MoveTowards(walkAmp, walkRate > 0.01f && !kneel ? 1 : 0, Time.deltaTime * 3);
            Solve();
        }

        public void Solve()
        {
            if (all == null) return;
            for (int i = 0; i < all.Length; i++) { all[i].localRotation = restRot[i]; all[i].localPosition = restPos[i]; }
            Vector3 f = transform.forward, u = transform.up, r = transform.right;
            float br = Mathf.Sin((Time.time + phase) * 1.3f) * breath;
            var hips = Bone("Hips");
            if (sit && hips != null) hips.position = transform.TransformPoint(hipsSeat);
            else if (kneel && hips != null) hips.position -= u * 0.42f;
            else if (hips != null) hips.position += u * Mathf.Abs(Mathf.Cos(walkPhase)) * 0.03f * walkAmp;
            Aim("Spine", "Spine1", u + f * (lean + br * 0.015f));
            Aim("Spine1", "Spine2", u + f * lean);
            Aim("Spine2", "Neck", u + f * lean * 0.5f);
            Aim("Neck", "Head", u + f * lean * 0.3f);
            foreach (var (side, s) in new[] { ("Left", -1f), ("Right", 1f) })
            {
                if (sit)
                {
                    Aim(side + "UpLeg", side + "Leg", f - u * 0.1f + r * s * 0.06f);
                    Aim(side + "Leg", side + "Foot", -u + f * legReach);
                    Aim(side + "Foot", side + "ToeBase", f - u * 0.3f);
                }
                else if (kneel)
                {
                    // Gối trái chống lên trước, gối phải chạm đất, cẳng chân phải duỗi ra sau.
                    if (s < 0) { Aim(side + "UpLeg", side + "Leg", f - u * 0.25f); Aim(side + "Leg", side + "Foot", -u + f * 0.05f); Aim(side + "Foot", side + "ToeBase", f); }
                    else { Aim(side + "UpLeg", side + "Leg", -u + f * 0.1f); Aim(side + "Leg", side + "Foot", -f - u * 0.15f); Aim(side + "Foot", side + "ToeBase", -u - f * 0.2f); }
                }
                else if (walkAmp > 0)
                {
                    // Bước đi: đùi lắc trước/sau, gối gập khi chân đưa lên trước.
                    float p = walkPhase + (s < 0 ? 0 : Mathf.PI);
                    float swing = Mathf.Sin(p) * 0.45f * walkAmp, lift = Mathf.Max(0, Mathf.Cos(p)) * 0.7f * walkAmp;
                    Aim(side + "UpLeg", side + "Leg", -u + f * swing);
                    Aim(side + "Leg", side + "Foot", -u + f * (swing - lift));
                    Aim(side + "Foot", side + "ToeBase", f - u * 0.2f);
                }
                var target = s < 0 ? leftTarget : rightTarget;
                if (target != null) Reach(side, target.position, r * s * elbowHint.x + u * elbowHint.y + f * elbowHint.z);
                else
                {
                    float arm = -Mathf.Sin(walkPhase + (s < 0 ? 0 : Mathf.PI)) * 0.35f * walkAmp;   // tay đánh ngược chân cùng bên
                    Aim(side + "Arm", side + "ForeArm", -u + r * s * 0.12f + f * arm);
                    Aim(side + "ForeArm", side + "Hand", -u + f * (0.08f + arm * 1.3f));
                }
            }
            var head = Bone("Head");
            if (head != null && headTurn != Vector2.zero)
                head.rotation = Quaternion.AngleAxis(headTurn.y, u) * Quaternion.AngleAxis(headTurn.x, r) * head.rotation;
        }

        void Aim(string bone, string child, Vector3 dir)
        {
            Transform a = Bone(bone), b = Bone(child);
            if (a == null || b == null) return;
            a.rotation = Quaternion.FromToRotation(b.position - a.position, dir) * a.rotation;
        }

        /// IK 2 xương: vai → khuỷu → cổ tay chạm target, khuỷu cong về phía pole.
        void Reach(string side, Vector3 target, Vector3 pole)
        {
            Transform up = Bone(side + "Arm"), lo = Bone(side + "ForeArm"), end = Bone(side + "Hand");
            if (up == null || lo == null || end == null) return;
            float a = Vector3.Distance(up.position, lo.position), b = Vector3.Distance(lo.position, end.position);
            var to = target - up.position;
            float d = Mathf.Clamp(to.magnitude, Mathf.Abs(a - b) + 1e-3f, a + b - 1e-3f);
            var dir = to.normalized;
            float along = (a * a - b * b + d * d) / (2 * d);
            float h = Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
            var bend = Vector3.ProjectOnPlane(pole, dir).normalized;
            var elbow = up.position + dir * along + bend * h;
            up.rotation = Quaternion.FromToRotation(lo.position - up.position, elbow - up.position) * up.rotation;
            lo.rotation = Quaternion.FromToRotation(end.position - lo.position, up.position + dir * d - lo.position) * lo.rotation;
        }
    }
}
