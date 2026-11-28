using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Rejection
{
    /// Look PS1 cho camera khám phá: render vào texture độ phân giải thấp (lọc point) rồi phóng ra màn hình,
    /// cộng hậu kỳ URP: vignette nặng, nhiễu hạt, quang sai màu, màu ngả bệnh. Chỉ gắn ở Mansion (bàn bài giữ nét để đọc chữ).
    [RequireComponent(typeof(Camera))]
    public class Ps1Camera : MonoBehaviour
    {
        public int height = 240;   // ART_STYLE: 426×240

        Camera cam;
        RenderTexture rt;
        GameObject screen;
        VolumeProfile profile;
        Vignette vignette;
        ColorAdjustments color;
        DepthOfField dof;
        const float BaseExposure = 0.6f;
        static Ps1Camera current;

        /// Thanh độ sáng trong menu tạm dừng gọi khi đổi giá trị.
        public static void ApplyBrightness()
        {
            if (current != null && current.color != null) current.color.postExposure.value = BaseExposure + GameSettings.Brightness;
        }

        void Start()
        {
            current = this;
            cam = GetComponent<Camera>();
            int width = Mathf.RoundToInt(height * (float)Screen.width / Mathf.Max(1, Screen.height));
            rt = new RenderTexture(width, height, 24) { filterMode = FilterMode.Point, name = "PS1" };
            cam.targetTexture = rt;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            // Ảnh thấp phân giải phủ kín màn hình, nằm dưới GameUI (sortingOrder 100).
            screen = new GameObject("PS1Screen", typeof(Canvas), typeof(RawImage));
            screen.transform.SetParent(transform, false);
            var canvas = screen.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var img = screen.GetComponent<RawImage>();
            img.texture = rt;
            img.material = Resources.Load<Material>("PS1Screen");   // 15-bit + dither Bayer
            // Rung đỉnh của shader PS1Lit bám theo lưới pixel (nửa độ phân giải vì clip space là -1..1).
            Shader.SetGlobalVector(SnapRes, new Vector4(width * 0.5f, height * 0.5f, 0, 0));
            img.raycastTarget = false;
            img.rectTransform.anchorMin = Vector2.zero;
            img.rectTransform.anchorMax = Vector2.one;
            img.rectTransform.offsetMin = img.rectTransform.offsetMax = Vector2.zero;

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var v = profile.Add<Vignette>(true);
            vignette = v;
            v.intensity.value = 0.48f; v.smoothness.value = 0.5f; v.color.value = Color.black;
            var g = profile.Add<FilmGrain>(true);
            g.type.value = FilmGrainLookup.Medium4; g.intensity.value = 0.55f; g.response.value = 0.6f;
            var ca = profile.Add<ChromaticAberration>(true);
            ca.intensity.value = 0.3f;
            var c = profile.Add<ColorAdjustments>(true);
            color = c;
            c.saturation.value = -30; c.contrast.value = 18; c.postExposure.value = BaseExposure + GameSettings.Brightness;
            c.colorFilter.value = new Color(1f, 0.93f, 0.86f);
            var vol = gameObject.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        /// Tắt tạm độ phân giải thấp (vẫn giữ hậu kỳ): dùng khi cúi sát đọc chữ trên trang sách.
        public void Sharp(bool on)
        {
            cam.targetTexture = on ? null : rt;
            Shader.SetGlobalVector(SnapRes, on ? Vector4.zero : new Vector4(rt.width * 0.5f, rt.height * 0.5f, 0, 0));
            screen.SetActive(!on);
        }

        /// Hấp hối / choáng (0..1): nhòe toàn cảnh, viền tối dày, màu bệch.
        public void Dizzy(float k)
        {
            if (profile == null) return;
            if (dof == null)
            {
                dof = profile.Add<DepthOfField>(true);
                dof.mode.value = DepthOfFieldMode.Gaussian;
                dof.gaussianStart.value = 0;
                dof.highQualitySampling.value = true;
            }
            dof.active = k > 0.01f;
            dof.gaussianEnd.value = Mathf.Lerp(30, 0.3f, k);
            dof.gaussianMaxRadius.value = Mathf.Lerp(0.5f, 1.5f, k);
            vignette.intensity.value = Mathf.Lerp(0.48f, 0.68f, k);
            color.saturation.value = Mathf.Lerp(-30, -65, k);
        }

        /// Hồi tưởng: màu ấm sepia, viền tối dày và mép nhòe (ART_STYLE: H1–H7).
        public void Memory(bool on)
        {
            if (profile == null) return;
            color.colorFilter.value = on ? new Color(1f, 0.8f, 0.58f) : new Color(1f, 0.93f, 0.86f);
            color.saturation.value = on ? -45 : -30;
            vignette.intensity.value = on ? 0.62f : 0.48f;
            Dizzy(0);
            if (on) { dof.active = true; dof.gaussianStart.value = 3; dof.gaussianEnd.value = 9; dof.gaussianMaxRadius.value = 1; }
            else dof.gaussianStart.value = 0;
        }

        static readonly int SnapRes = Shader.PropertyToID("_PS1SnapRes");

        void OnDestroy()
        {
            Shader.SetGlobalVector(SnapRes, Vector4.zero);
            if (cam != null) cam.targetTexture = null;
            if (rt != null) rt.Release();
            if (profile != null) Destroy(profile);
        }
    }
}
