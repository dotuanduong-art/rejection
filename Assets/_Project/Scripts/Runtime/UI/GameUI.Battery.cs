using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rejection
{
    /// Vạch pin đèn pin góc dưới phải: chỉ hiện vài giây khi bật/tắt, nhặt pin hoặc pin yếu.
    public partial class GameUI
    {
        Image[] batteryBars;
        TextMeshProUGUI batteryLabel;
        CanvasGroup batteryGroup;
        Coroutine batteryShow;

        public void ShowBattery(float level, string label)
        {
            if (batteryBars == null) BuildBattery();
            int lit = Mathf.CeilToInt(level * batteryBars.Length - 0.001f);
            for (int i = 0; i < batteryBars.Length; i++)
                batteryBars[i].color = i < lit ? (level < 0.15f ? Blood : new Color(Bone.r, Bone.g, Bone.b, 0.85f)) : new Color(1, 1, 1, 0.12f);
            batteryLabel.text = label ?? "";
            if (batteryShow != null) StopCoroutine(batteryShow);
            batteryShow = StartCoroutine(BatteryFade(label != null ? 4f : 2.2f));
        }

        void BuildBattery()
        {
            var root = new GameObject("Battery", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            root.transform.SetSiblingIndex(fade.transform.GetSiblingIndex());   // dưới màn fade
            var rt = (RectTransform)root.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
            rt.anchoredPosition = new Vector2(-120, 70);
            batteryGroup = root.GetComponent<CanvasGroup>();
            batteryGroup.alpha = 0;
            batteryBars = new Image[4];
            for (int i = 0; i < batteryBars.Length; i++)
            {
                var img = new GameObject("Bar" + i, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                img.transform.SetParent(root.transform, false);
                img.rectTransform.sizeDelta = new Vector2(14, 26);
                img.rectTransform.anchoredPosition = new Vector2(-30 + i * 20, 0);
                img.raycastTarget = false;
                batteryBars[i] = img;
            }
            batteryLabel = Text("BatteryLabel", bodyFont, new Vector2(0.5f, 0.5f), new Vector2(-110, 0), 30, Bone, root.transform);
            batteryLabel.rectTransform.sizeDelta = new Vector2(120, 40);
        }

        IEnumerator BatteryFade(float hold)
        {
            batteryGroup.alpha = 1;
            yield return new WaitForSecondsRealtime(hold);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.8f)
            {
                batteryGroup.alpha = 1 - t;
                yield return null;
            }
            batteryGroup.alpha = 0;
        }
    }
}
