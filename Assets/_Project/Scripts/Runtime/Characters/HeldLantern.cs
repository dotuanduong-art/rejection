using UnityEngine;

namespace Rejection
{
    /// Đèn dầu trong tay phải của một CharacterRig: tay co khuỷu giữ đèn bên hông (IK rightTarget), đèn treo theo quai ở lòng bàn tay
    /// và đung đưa theo nhịp bước. raise 0..1: giơ đèn lên ngang mặt soi về phía trước (nghi ngờ, soi người).
    /// Chạy sau CharacterRig (order 100) để đặt đèn theo tư thế tay cuối cùng của khung hình.
    [DefaultExecutionOrder(100)]
    public class HeldLantern : MonoBehaviour
    {
        public CharacterRig rig;
        public Transform lamp;
        public Light flame;
        [Range(0, 1)] public float raise;
        public AudioClip creak;

        Transform hold, handle;
        float swing, swingVel, raiseNow, creakAt;
        AudioSource src;

        static readonly Vector3 Low = new Vector3(0.22f, 1.0f, 0.25f), High = new Vector3(0.15f, 1.55f, 0.45f);

        /// Gắn đèn vào nhân vật. Trả null nếu không có rig (chỗ gọi tự đặt đèn).
        public static HeldLantern Attach(CharacterRig rig, Transform parent, float intensity = 2.2f, float range = 6)
        {
            if (rig == null || rig.Bone("RightHand") == null) return null;
            var h = rig.gameObject.AddComponent<HeldLantern>();
            h.rig = rig;
            h.lamp = new GameObject("HeldLantern").transform;
            h.lamp.SetParent(parent, false);
            var glow = new Color(1f, 0.72f, 0.4f);
            var parts = new System.Collections.Generic.List<Renderer>();
            h.handle = LampFixtures.OilLamp(h.lamp, glow, parts);
            foreach (var p in parts) p.material.SetFloat("_Emission", 1);
            h.flame = h.lamp.gameObject.AddComponent<Light>();
            h.flame.type = LightType.Point;
            h.flame.color = new Color(1f, 0.62f, 0.3f);
            h.flame.intensity = intensity;
            h.flame.range = range;
            h.flame.shadows = LightShadows.Soft;
            ShadowBudget.Medium(h.flame);
            h.lamp.gameObject.AddComponent<LampFlicker>().dropChancePerSecond = 0.02f;
            h.hold = new GameObject("LanternHold").transform;
            h.hold.SetParent(rig.transform, false);
            rig.rightTarget = h.hold;
            rig.elbowHint = new Vector3(0.6f, -1, -0.5f);
            return h;
        }

        void LateUpdate()
        {
            if (rig == null || lamp == null) return;
            raiseNow = Mathf.MoveTowards(raiseNow, raise, Time.deltaTime * 2.5f);
            hold.localPosition = Vector3.Lerp(Low, High, Mathf.SmoothStep(0, 1, raiseNow));
            var hand = rig.Bone("RightHand");
            // Con lắc tắt dần: bước chân đẩy nhẹ theo nhịp, quai làm trục.
            float pace = Mathf.Clamp01(rig.walkRate / 5f);
            float push = Mathf.Sin(Time.time * Mathf.Max(rig.walkRate, 0.01f)) * 9f * pace;
            swingVel += (-(swing - push) * 30f - swingVel * 3f) * Time.deltaTime;
            swing += swingVel * Time.deltaTime;
            var yaw = Quaternion.Euler(0, rig.transform.eulerAngles.y, 0);
            var rot = yaw * Quaternion.Euler(swing, 0, swing * 0.3f);
            lamp.rotation = rot;
            // Quai nằm ngay dưới lòng bàn tay.
            lamp.position = hand.position + Vector3.down * 0.03f - rot * handle.localPosition;
            if (creak != null && pace > 0.2f && Time.time > creakAt)
            {
                creakAt = Time.time + Random.Range(1.4f, 2.6f);
                if (src == null) { src = lamp.gameObject.AddComponent<AudioSource>(); src.spatialBlend = 1; src.minDistance = 1; src.maxDistance = 10; src.rolloffMode = AudioRolloffMode.Linear; }
                src.pitch = Random.Range(1.3f, 1.6f);
                src.PlayOneShot(creak, 0.25f);
            }
        }

        void OnDisable()
        {
            if (lamp != null) lamp.gameObject.SetActive(false);
            if (rig != null && rig.rightTarget == hold) rig.rightTarget = null;
        }

        void OnEnable()
        {
            if (lamp != null) lamp.gameObject.SetActive(true);
            if (rig != null && hold != null) rig.rightTarget = hold;
        }
    }
}
