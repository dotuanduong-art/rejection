using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Xem, nhặt vật cốt truyện: nói lần lượt các câu, đặt flag, có thể ẩn đi hoặc mở trận bài.
    public class StoryInteractable : Interactable
    {
        [TextArea] public string[] lines;
        public string setFlag;
        public bool hideAfter;
        public bool startsMatch;
        public AudioClip sound;
        /// Kịch bản nghe để chạy cảnh sau khi dùng (vd. cốc thuốc).
        public event System.Action used;
        int next;

        public override void Interact()
        {
            if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position, 0.9f);
            if (lines != null && lines.Length > 0)
            {
                GameUI.I.Say(lines[next]);
                next = Mathf.Min(next + 1, lines.Length - 1);
            }
            if (!string.IsNullOrEmpty(setFlag)) GM.SetFlag(setFlag);
            if (startsMatch) GM.StartMatch(2.2f);
            if (hideAfter) gameObject.SetActive(false);
            used?.Invoke();
        }
    }
}
