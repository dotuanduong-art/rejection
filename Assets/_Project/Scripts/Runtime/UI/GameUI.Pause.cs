using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Rejection
{
    /// Âm lượng tổng, độ nhạy chuột, độ sáng; lưu PlayerPrefs.
    public static class GameSettings
    {
        public static float Volume
        {
            get => PlayerPrefs.GetFloat("volume", 0.8f);
            set { PlayerPrefs.SetFloat("volume", Mathf.Clamp01(value)); AudioListener.volume = Volume; }
        }

        public static float Sensitivity
        {
            get => PlayerPrefs.GetFloat("sensitivity", 1f);
            set => PlayerPrefs.SetFloat("sensitivity", Mathf.Clamp(value, 0.2f, 3f));
        }

        /// Cộng vào phơi sáng hậu kỳ (−0.5…+0.5): màn hình tối hay sáng quá thì chỉnh ở đây.
        public static float Brightness
        {
            get => PlayerPrefs.GetFloat("brightness", 0f);
            set { PlayerPrefs.SetFloat("brightness", Mathf.Clamp(Mathf.Round(value * 10) / 10, -0.5f, 0.5f)); Ps1Camera.ApplyBrightness(); }
        }

        public static void Apply() => AudioListener.volume = Volume;
    }

    /// Menu tạm dừng (Esc) với nhật ký của Nhân, và khung ảnh hồi tưởng.
    public partial class GameUI
    {
        GameObject pause;
        TextMeshProUGUI[] pauseItems;
        TextMeshProUGUI journal;
        TMP_FontAsset bodyFont;
        int pauseSel, pauseFrame;
        bool showJournal;
        Func<string> journalText;
        Action<bool> pauseClosed;
        public bool Paused => pause != null && pause.activeSelf;

        RawImage picture;
        TextMeshProUGUI pictureCaption;

        void BuildPause()
        {
            pause = new GameObject("Pause", typeof(RectTransform), typeof(Image));
            pause.transform.SetParent(transform, false);
            Stretch((RectTransform)pause.transform);
            var bg = pause.GetComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.82f);
            bg.raycastTarget = false;
            pause.transform.SetSiblingIndex(fade.transform.GetSiblingIndex());
            Text("PauseTitle", bodyFont, new Vector2(0.5f, 0.8f), Vector2.zero, 64, Blood, pause.transform).text = "Tạm dừng";
            pauseItems = new TextMeshProUGUI[6];
            for (int i = 0; i < pauseItems.Length; i++)
                pauseItems[i] = Text("PauseItem" + i, bodyFont, new Vector2(0.5f, 0.6f), new Vector2(0, -i * 70), 42, Bone, pause.transform);
            journal = Text("Journal", bodyFont, new Vector2(0.5f, 0.5f), Vector2.zero, 34, Bone, pause.transform);
            journal.rectTransform.sizeDelta = new Vector2(1300, 760);
            journal.textWrappingMode = TextWrappingModes.Normal;
            journal.alignment = TextAlignmentOptions.TopLeft;
            pause.SetActive(false);
        }

        /// Mở menu tạm dừng. closed(true) = người chơi chọn về menu chính.
        public void OpenPause(Func<string> journalProvider, Action<bool> closed)
        {
            if (pause == null) BuildPause();
            journalText = journalProvider;
            pauseClosed = closed;
            pauseSel = 0;
            pauseFrame = Time.frameCount;   // phím Esc vừa mở menu không được đóng nó luôn
            showJournal = false;
            pause.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            RefreshPause();
        }

        void RefreshPause()
        {
            string[] labels =
            {
                "Tiếp tục",
                "Nhật ký",
                $"Âm lượng   <  {Mathf.RoundToInt(GameSettings.Volume * 100)}%  >",
                $"Độ nhạy chuột   <  {GameSettings.Sensitivity:0.0}  >",
                $"Độ sáng   <  {GameSettings.Brightness:+0.0;-0.0;0.0}  >",
                "Về menu chính",
            };
            for (int i = 0; i < pauseItems.Length; i++)
            {
                pauseItems[i].gameObject.SetActive(!showJournal);
                pauseItems[i].text = labels[i];
                pauseItems[i].color = i == pauseSel ? Blood : Bone;
            }
            journal.gameObject.SetActive(showJournal);
            if (showJournal) journal.text = (journalText?.Invoke() ?? "") + "\n\n<size=75%><color=#8a8278>[Esc] quay lại</color></size>";
        }

        void ClosePause(bool toMenu)
        {
            pause.SetActive(false);
            Cursor.visible = false;
            pauseClosed?.Invoke(toMenu);
        }

        void UpdatePause()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || Time.frameCount == pauseFrame) return;
            if (showJournal)
            {
                if (kb.escapeKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame || kb.jKey.wasPressedThisFrame
                    || (mouse != null && mouse.leftButton.wasPressedThisFrame)) { showJournal = false; RefreshPause(); }
                return;
            }
            if (kb.escapeKey.wasPressedThisFrame) { ClosePause(false); return; }
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) pauseSel = (pauseSel + pauseItems.Length - 1) % pauseItems.Length;
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) pauseSel = (pauseSel + 1) % pauseItems.Length;
            int step = (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame ? 1 : 0) - (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame ? 1 : 0);
            bool go = kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame;
            if (mouse != null)
                for (int i = 0; i < pauseItems.Length; i++)
                    if (RectTransformUtility.RectangleContainsScreenPoint(pauseItems[i].rectTransform, mouse.position.ReadValue()))
                    {
                        pauseSel = i;
                        if (mouse.leftButton.wasPressedThisFrame)
                        {
                            // Bấm nửa trái/phải của dòng chỉnh số = giảm/tăng.
                            RectTransformUtility.ScreenPointToLocalPointInRectangle(pauseItems[i].rectTransform, mouse.position.ReadValue(), null, out var lp);
                            if (i >= 2 && i <= 4) step = lp.x < 0 ? -1 : 1; else go = true;
                        }
                    }
            if (step != 0 && pauseSel == 2) GameSettings.Volume += step * 0.1f;
            if (step != 0 && pauseSel == 3) GameSettings.Sensitivity += step * 0.1f;
            if (step != 0 && pauseSel == 4) GameSettings.Brightness += step * 0.1f;
            if (go)
            {
                if (pauseSel == 0) { ClosePause(false); return; }
                if (pauseSel == 1) showJournal = true;
                if (pauseSel == 5) { ClosePause(true); return; }
            }
            RefreshPause();
        }

        /// Hồi tưởng một khung hình: ảnh phủ màn (trên lớp đen), từng dòng chữ hiện dưới ảnh. Gọi khi màn đã đen.
        public IEnumerator Memory(Texture2D pic, params string[] lines)
        {
            if (picture == null)
            {
                picture = new GameObject("Memory", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                picture.transform.SetParent(transform, false);
                picture.rectTransform.anchorMin = picture.rectTransform.anchorMax = new Vector2(0.5f, 0.56f);
                picture.rectTransform.sizeDelta = new Vector2(1280, 720);
                picture.raycastTarget = false;
                pictureCaption = Text("MemoryCaption", bodyFont, new Vector2(0.5f, 0), new Vector2(0, 90), 40, Bone);
                pictureCaption.rectTransform.sizeDelta = new Vector2(1500, 120);
                pictureCaption.textWrappingMode = TextWrappingModes.Normal;
                card.transform.SetAsLastSibling();
            }
            picture.texture = pic;
            picture.gameObject.SetActive(pic != null);
            pictureCaption.gameObject.SetActive(true);
            float fadeTime = AutoAdvance ? 0.05f : 1.2f;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / fadeTime) { picture.color = new Color(1, 1, 1, t); yield return null; }
            picture.color = Color.white;
            foreach (var l in lines)
            {
                pictureCaption.text = Clean(l);
                float said = AutoAdvance ? 0 : Voice(StripSpeaker(l));
                yield return new WaitForSecondsRealtime(AutoAdvance ? 0.05f : Mathf.Max(2.2f + l.Length * 0.045f, said + 0.5f));
            }
            pictureCaption.text = "";
            for (float t = 1; t > 0; t -= Time.unscaledDeltaTime / fadeTime) { picture.color = new Color(1, 1, 1, t); yield return null; }
            picture.gameObject.SetActive(false);
        }
    }
}
