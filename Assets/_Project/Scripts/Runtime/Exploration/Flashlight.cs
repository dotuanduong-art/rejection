using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Đèn pin cầm tay: có sau khi nhặt trên bàn phòng khám (flag ch1.flashlight). F bật/tắt.
    /// Pin (GM.Save.battery, 0..1) tụt khi đèn sáng; yếu thì chập chờn, hết thì tắt hẳn. Nhặt pin trong nhà để nạp thêm.
    public class Flashlight : MonoBehaviour
    {
        public const string Flag = "ch1.flashlight";
        /// Một cục pin đầy chạy được chừng này giây.
        public const float FullSeconds = 300f;
        const float Low = 0.15f;

        public Light spot;
        bool on, warned;
        static GameManager GM => GameManager.Instance;

        public static Flashlight I { get; private set; }

        void Awake() => I = this;

        public static Flashlight Create(Transform cam)
        {
            var go = new GameObject("Flashlight");
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0.18f, -0.12f, 0.05f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.range = 18;   // soi xa hơn, góc giữ nguyên
            l.spotAngle = 52;
            l.innerSpotAngle = 22;
            l.color = new Color(1f, 0.92f, 0.78f);
            l.shadows = LightShadows.Hard;
            l.enabled = false;
            var f = cam.gameObject.AddComponent<Flashlight>();
            f.spot = l;
            return f;
        }

        public bool Has => GM != null && GM.Save.HasFlag(Flag);
        float Battery { get => GM.Save.battery; set => GM.Save.battery = Mathf.Clamp01(value); }

        /// Nhặt được đèn: bật luôn để người chơi thấy nó sáng.
        public void Equip()
        {
            on = Battery > 0;
            GameUI.I.ShowBattery(Battery, "[F]");
        }

        public void AddBattery(float amount)
        {
            Battery += amount;
            if (Battery > Low) warned = false;
            GameUI.I.ShowBattery(Battery, null);
        }

        void Update()
        {
            if (GM == null || !Has) { spot.enabled = false; return; }
            var kb = Keyboard.current;
            if (!GM.Busy && kb != null && kb.fKey.wasPressedThisFrame)
            {
                on = !on && Battery > 0;
                GameUI.I.ShowBattery(Battery, null);
            }
            if (on && !GM.Busy) Battery -= Time.deltaTime / FullSeconds;
            if (Battery <= 0) on = false;
            if (on && Battery < Low && !warned)
            {
                warned = true;
                GameUI.I.ShowBattery(Battery, null);
            }
            spot.enabled = on;
            if (!on) return;
            // Pin yếu: sáng mờ dần và chập chờn.
            float k = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(Battery / 0.5f));
            if (Battery < Low && Mathf.PerlinNoise(Time.time * 9, 0.3f) < 0.35f) k *= 0.15f;
            spot.intensity = 10f * k;   // URP tắt dần theo bình phương khoảng cách: cần mạnh để còn thấy ở xa
        }
    }
}
