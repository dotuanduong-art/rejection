using UnityEngine;

namespace Rejection
{
    /// Đèn treo chập chờn: dao động nhẹ liên tục, thỉnh thoảng tắt phụt một nhịp ngắn.
    [RequireComponent(typeof(Light))]
    public class LampFlicker : MonoBehaviour
    {
        public float dropChancePerSecond = 0.12f;

        Light lamp;
        float baseIntensity, dropUntil;
        public float BaseIntensity => baseIntensity;

        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
        }

        void Update()
        {
            if (Time.time > dropUntil && Random.value < dropChancePerSecond * Time.deltaTime)
                dropUntil = Time.time + Random.Range(0.05f, 0.18f);
            float hum = 0.92f + Mathf.PerlinNoise(Time.time * 6f, 0) * 0.12f;
            lamp.intensity = baseIntensity * (Time.time < dropUntil ? 0.15f : hum);
        }
    }
}
