using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Giao diện xoay khóa số: A/D chọn ô, W/S đổi số, E thử, Esc thôi.
    public partial class GameUI
    {
        GameObject lockRoot;
        TextMeshProUGUI[] lockDigits;

        /// tryCode trả true khi mở được. Kết thúc khi mở được hoặc người chơi bấm Esc.
        public IEnumerator CodeEntry(int count, Func<string, bool> tryCode)
        {
            if (lockRoot == null)
            {
                lockRoot = new GameObject("CodeLock", typeof(RectTransform));
                lockRoot.transform.SetParent(transform, false);
                Stretch((RectTransform)lockRoot.transform);
                lockDigits = new TextMeshProUGUI[count];
                for (int i = 0; i < count; i++)
                    lockDigits[i] = Text("Digit" + i, bodyFont, new Vector2(0.5f, 0.55f), new Vector2((i - (count - 1) / 2f) * 110, 0), 96, Bone, lockRoot.transform);
                var help = Text("LockHelp", bodyFont, new Vector2(0.5f, 0.4f), Vector2.zero, 28, new Color(0.54f, 0.51f, 0.47f), lockRoot.transform);
                help.text = "[A/D] chọn   [W/S] xoay   [E] thử   [Esc] thôi";
            }
            var code = new int[count];
            int sel = 0;
            lockRoot.SetActive(true);
            yield return new WaitForSecondsRealtime(AutoAdvance ? 0 : 0.2f);   // phím E vừa mở khóa không tính là "thử"
            while (true)
            {
                var kb = Keyboard.current;
                if (kb != null)
                {
                    if (kb.escapeKey.wasPressedThisFrame) break;
                    if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame) sel = (sel + count - 1) % count;
                    if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame) sel = (sel + 1) % count;
                    if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) code[sel] = (code[sel] + 1) % 10;
                    if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame) code[sel] = (code[sel] + 9) % 10;
                    for (int d = 0; d < 10; d++)
                        if (kb[Key.Digit0 + d].wasPressedThisFrame) { code[sel] = d; sel = Mathf.Min(sel + 1, count - 1); }
                    if (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
                    {
                        if (tryCode(string.Concat(code))) break;
                    }
                }
                for (int i = 0; i < count; i++)
                {
                    lockDigits[i].text = code[i].ToString();
                    lockDigits[i].color = i == sel ? Blood : Bone;
                }
                yield return null;
            }
            lockRoot.SetActive(false);
        }
    }
}
