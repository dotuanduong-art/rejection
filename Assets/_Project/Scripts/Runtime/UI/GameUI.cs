using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Rejection
{
    /// UI tối giản của Boot: màn đen fade, chấm tâm + một chữ gợi ý, một dòng độc thoại, menu chính.
    /// Dựng bằng code (Canvas overlay) để không phải giữ prefab.
    public partial class GameUI : MonoBehaviour
    {
        public static GameUI I { get; private set; }

        Image fade, dot;
        TextMeshProUGUI prompt, subtitle;
        GameObject menu;
        TextMeshProUGUI[] options;
        Action<bool> onPick;
        int selected;
        bool hasContinue;
        float subtitleUntil;
        TextMeshProUGUI[] choices;
        TextMeshProUGUI card;

        /// Test bật để thoại tự qua và lựa chọn tự chọn ô đầu.
        public static bool AutoAdvance;

        static readonly Color Bone = new Color(0.86f, 0.82f, 0.74f);
        static readonly Color Blood = new Color(0.62f, 0.06f, 0.06f);

        public static GameUI Create(Transform parent, TMP_FontAsset body, TMP_FontAsset scrawl)
        {
            var go = new GameObject("GameUI", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1;
            var ui = I = go.AddComponent<GameUI>();
            ui.bodyFont = body;
            GameSettings.Apply();

            ui.dot = ui.Img("Dot", new Vector2(0.5f, 0.5f), new Vector2(6, 6), new Color(1, 1, 1, 0.5f));
            ui.prompt = ui.Text("Prompt", body, new Vector2(0.5f, 0.5f), new Vector2(0, -40), 36, new Color(Bone.r, Bone.g, Bone.b, 0.8f));
            ui.subtitle = ui.Text("Subtitle", body, new Vector2(0.5f, 0), new Vector2(0, 110), 40, Bone);
            ui.subtitle.rectTransform.sizeDelta = new Vector2(1400, 120);
            ui.subtitle.textWrappingMode = TextWrappingModes.Normal;

            ui.menu = new GameObject("Menu", typeof(RectTransform));
            ui.menu.transform.SetParent(go.transform, false);
            Stretch((RectTransform)ui.menu.transform);
            var title = ui.Text("Title", scrawl, new Vector2(0.5f, 0.62f), Vector2.zero, 150, Blood, ui.menu.transform);
            title.text = "REJECTION";
            ui.Text("Subtitle", body, new Vector2(0.5f, 0.62f), new Vector2(0, -110), 48, Bone, ui.menu.transform).text = "Thải Ghép";
            ui.options = new[]
            {
                ui.Text("Continue", body, new Vector2(0.5f, 0.36f), Vector2.zero, 44, Bone, ui.menu.transform),
                ui.Text("NewGame", body, new Vector2(0.5f, 0.36f), new Vector2(0, -70), 44, Bone, ui.menu.transform),
            };
            ui.options[0].text = "Tiếp tục";
            ui.options[1].text = "Chơi mới";
            ui.menu.SetActive(false);

            ui.choices = new TextMeshProUGUI[3];
            for (int i = 0; i < ui.choices.Length; i++)
            {
                ui.choices[i] = ui.Text("Choice" + i, body, new Vector2(0.5f, 0), new Vector2(0, 330 - i * 58), 38, Bone);
                ui.choices[i].gameObject.SetActive(false);
            }

            // Fade nằm trên các thứ khác để che khi chuyển cảnh; title card nằm trên fade.
            ui.fade = ui.Img("Fade", Vector2.zero, Vector2.zero, Color.black);
            Stretch(ui.fade.rectTransform);
            ui.card = ui.Text("TitleCard", body, new Vector2(0.5f, 0.5f), Vector2.zero, 46, Bone);
            ui.card.rectTransform.sizeDelta = new Vector2(1400, 400);
            ui.card.textWrappingMode = TextWrappingModes.Normal;
            ui.card.text = "";
            ui.SetPrompt(null);
            ui.subtitle.text = "";
            return ui;
        }

        Image Img(string name, Vector2 anchor, Vector2 size, Color c)
        {
            var img = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(transform, false);
            img.rectTransform.anchorMin = img.rectTransform.anchorMax = anchor;
            img.rectTransform.sizeDelta = size;
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        TextMeshProUGUI Text(string name, TMP_FontAsset font, Vector2 anchor, Vector2 offset, float size, Color c, Transform parent = null)
        {
            var t = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            t.transform.SetParent(parent != null ? parent : transform, false);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = anchor;
            t.rectTransform.anchoredPosition = offset;
            t.rectTransform.sizeDelta = new Vector2(1200, size * 1.5f);
            if (font != null) t.font = font;
            t.fontSize = size;
            t.color = c;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.raycastTarget = false;
            return t;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        public IEnumerator Fade(float to, float duration)
        {
            float from = fade.color.a;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                fade.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            fade.color = new Color(0, 0, 0, to);
        }

        /// null = không nhìn vào gì: chấm nhỏ mờ. Có chữ: chấm sáng hơn, chữ ngắn ngay dưới.
        public void SetPrompt(string text)
        {
            bool on = !string.IsNullOrEmpty(text);
            prompt.text = on ? $"<color=#9E1A1A>[E]</color>  {text}" : "";
            // Nhìn trúng vật: chấm to và đỏ hẳn lên để biết ngay là bấm được.
            dot.color = on ? new Color(0.75f, 0.1f, 0.1f, 1f) : new Color(1, 1, 1, 0.35f);
            dot.rectTransform.sizeDelta = on ? new Vector2(12, 12) : new Vector2(5, 5);
        }

        public void ShowCrosshair(bool on)
        {
            dot.enabled = on;
            if (!on) prompt.text = "";
        }

        /// Một dòng độc thoại của Hans, tự mờ đi sau vài giây.
        public void Say(string line, float seconds = 0)
        {
            subtitle.text = Clean(line);
            float len = Voice(StripSpeaker(line));
            subtitleUntil = Time.unscaledTime + Mathf.Max(seconds > 0 ? seconds : 1.6f + line.Length * 0.05f, len + 0.4f);
        }

        AudioSource voice;

        /// Phụ đề không hiện chỉ dẫn diễn xuất "(khẽ)", "(ngừng)"... Cả câu nằm trong ngoặc là lời dẫn: bỏ ngoặc, in nghiêng.
        public static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            int sp = s.StartsWith("<color") ? s.IndexOf("</color>   ", StringComparison.Ordinal) : -1;
            if (sp > 0) s = s.Substring(0, sp) + ":" + s.Substring(sp);   // "Tên: thoại"
            var t = System.Text.RegularExpressions.Regex.Replace(s, @"(<i>)?\s*\([^)]*\)\s*(</i>)?", " ");
            t = System.Text.RegularExpressions.Regex.Replace(t, @"\s{2,}", " ").Trim();
            if (System.Text.RegularExpressions.Regex.Replace(t, "<[^>]*>", "").Trim().Length > 0) return t;
            return "<i>" + s.Replace("(", "").Replace(")", "").Replace("<i>", "").Replace("</i>", "").Trim() + "</i>";
        }

        /// ShoeShop gọi Say với tiền tố "<color>Tên</color>   ".
        static string StripSpeaker(string s)
        {
            int i = s.IndexOf("</color>   ", StringComparison.Ordinal);
            return s.StartsWith("<color") && i > 0 ? s.Substring(i + 11) : s;
        }

        /// Phát giọng khớp câu phụ đề (nếu có), cắt câu đang nói dở. Trả về độ dài clip.
        float Voice(string text)
        {
            var clip = VoiceBank.Find(text);
            if (clip == null) return 0;
            if (voice == null) { voice = gameObject.AddComponent<AudioSource>(); voice.playOnAwake = false; voice.spatialBlend = 0; }
            voice.Stop();
            voice.clip = clip;
            voice.Play();
            return clip.length;
        }

        void StopVoice() { if (voice != null) voice.Stop(); }

        static bool AdvancePressed()
        {
            if (AutoAdvance) return true;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            return (kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                   || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        }

        /// Một câu thoại có tên người nói; đợi người chơi bấm E/Space/click để qua.
        public IEnumerator Line(string speaker, string text)
        {
            subtitle.text = string.IsNullOrEmpty(speaker) ? Clean(text) : $"<color=#9E1A1A>{speaker}:</color>  {Clean(text)}";
            subtitleUntil = float.MaxValue;
            Voice(text);
            yield return new WaitForSecondsRealtime(AutoAdvance ? 0.05f : 0.3f);   // tránh cú bấm trước đó nhảy qua luôn
            while (!AdvancePressed()) yield return null;
            StopVoice();
            yield return null;
            subtitleUntil = Time.unscaledTime;
        }

        /// Lựa chọn thoại: phím số, W/S + E, hoặc chuột. Kết quả qua callback (coroutine không trả giá trị).
        public IEnumerator Choose(string[] options, Action<int> picked)
        {
            int sel = 0;
            for (int i = 0; i < choices.Length; i++)
            {
                choices[i].gameObject.SetActive(i < options.Length);
                if (i < options.Length) choices[i].text = $"{i + 1}.  {options[i]}";
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            yield return new WaitForSecondsRealtime(AutoAdvance ? 0.05f : 0.3f);
            while (true)
            {
                var kb = Keyboard.current;
                var mouse = Mouse.current;
                bool go = AutoAdvance;
                if (kb != null)
                {
                    if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) sel = Mathf.Max(0, sel - 1);
                    if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame) sel = Mathf.Min(options.Length - 1, sel + 1);
                    for (int i = 0; i < options.Length; i++)
                        if (kb[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame) { sel = i; go = true; }
                    go |= kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
                }
                if (mouse != null)
                    for (int i = 0; i < options.Length; i++)
                        if (RectTransformUtility.RectangleContainsScreenPoint(choices[i].rectTransform, mouse.position.ReadValue()))
                        {
                            sel = i;
                            go |= mouse.leftButton.wasPressedThisFrame;
                        }
                for (int i = 0; i < options.Length; i++) choices[i].color = i == sel ? Blood : Bone;
                if (go) break;
                yield return null;
            }
            foreach (var c in choices) c.gameObject.SetActive(false);
            Cursor.visible = false;   // trong trận bài TableInput tự bật lại chuột
            // Nhân nói câu vừa chọn; bấm tiếp thì cắt.
            float said = AutoAdvance ? 0 : Voice(options[sel]);
            if (said > 0)
            {
                subtitle.text = Clean(options[sel]);
                subtitleUntil = float.MaxValue;
                yield return new WaitForSecondsRealtime(0.3f);
                for (float t = 0.3f; t < said && !AdvancePressed(); t += Time.unscaledDeltaTime) yield return null;
                StopVoice();
                subtitleUntil = Time.unscaledTime;
            }
            yield return null;
            picked(sel);
        }

        /// Chữ trên nền đen (mở đầu, "Sáng hôm sau", "Hết demo"). Gọi khi màn đã đen.
        public IEnumerator TitleCard(params string[] lines)
        {
            foreach (var l in lines)
            {
                card.text = l;
                float hold = AutoAdvance ? 0.05f : 1.8f + l.Length * 0.04f;
                for (float t = 0; t < 1; t += Time.unscaledDeltaTime / (AutoAdvance ? 0.05f : 0.8f)) { card.alpha = t; yield return null; }
                yield return new WaitForSecondsRealtime(hold);
                for (float t = 1; t > 0; t -= Time.unscaledDeltaTime / (AutoAdvance ? 0.05f : 0.8f)) { card.alpha = t; yield return null; }
            }
            card.text = "";
        }

        Image flash;

        /// Tạo phần tử UI mới nằm ngay dưới lớp fade (để chuyển cảnh vẫn che được).
        T BelowFade<T>(T c) where T : Component
        {
            c.transform.SetSiblingIndex(fade.transform.GetSiblingIndex());
            return c;
        }

        /// Chớp màn (jumpscare): phủ màu rồi tắt dần.
        public IEnumerator Flash(Color c, float seconds)
        {
            if (flash == null)
            {
                flash = BelowFade(Img("Flash", Vector2.zero, Vector2.zero, Color.clear));
                Stretch(flash.rectTransform);
            }
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                flash.color = new Color(c.r, c.g, c.b, c.a * (1 - t / seconds));
                yield return null;
            }
            flash.color = Color.clear;
        }

        public void ShowMenu(bool canContinue, Action<bool> pick)
        {
            hasContinue = canContinue;
            onPick = pick;
            selected = canContinue ? 0 : 1;
            options[0].gameObject.SetActive(canContinue);
            menu.SetActive(true);
            ShowCrosshair(false);
            subtitle.text = "";
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            StartCoroutine(Fade(0, 0.8f));
        }

        void Update()
        {
            float left = subtitleUntil - Time.unscaledTime;
            subtitle.alpha = Mathf.Clamp01(left / 0.6f);
            if (Paused) { UpdatePause(); return; }

            if (!menu.activeSelf) return;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null && hasContinue && (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)) selected = 0;
            if (kb != null && (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)) selected = 1;
            bool click = false;
            if (mouse != null)
                for (int i = 0; i < options.Length; i++)
                    if (options[i].gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(options[i].rectTransform, mouse.position.ReadValue()))
                    {
                        selected = i;
                        click = mouse.leftButton.wasPressedThisFrame;
                    }
            for (int i = 0; i < options.Length; i++)
                options[i].color = i == selected ? Blood : Bone;
            if (click || (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame)))
            {
                menu.SetActive(false);
                ShowCrosshair(true);
                onPick?.Invoke(selected == 0);
            }
        }
    }
}
