using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Cửa: chưa có unlockFlag thì rung cạch và Hans nói "Khóa rồi"; có thì mở/đóng.
    public class Door : Interactable
    {
        public string unlockFlag;
        [Tooltip("Có flag này thì khóa lại dù đã có unlockFlag (vd. Desmond đóng cửa phòng Lok)")] public string relockFlag;
        public string lockedLine = "Khóa rồi.";
        public AudioClip lockedClip, openClip;
        public Transform hinge;
        /// Kịch bản bắt lấy cú bấm lúc cửa còn khóa (vd. gõ cửa phòng Lộc); trả true thì bỏ qua câu "Khóa rồi".
        public System.Func<bool> lockedUse;
        bool open, busy;

        public bool Unlocked => !string.IsNullOrEmpty(unlockFlag) && GM != null && GM.Save.HasFlag(unlockFlag)
                                && (string.IsNullOrEmpty(relockFlag) || !GM.Save.HasFlag(relockFlag));

        // Dựng lại từ flag khi load: cửa đã mở khóa thì đứng mở sẵn.
        void Start() { if (Unlocked) SetOpen(true, instant: true); }

        /// Kịch bản mở/đóng cửa (không qua người chơi).
        public void SetOpen(bool on, bool instant, bool sound = true)
        {
            open = on;
            StopAllCoroutines();
            busy = false;
            if (instant) hinge.localRotation = Quaternion.Euler(0, on ? -95 : 0, 0);
            else StartCoroutine(Swing(on ? -95 : 0, sound));
        }

        void Reset() => prompt = "Mở";

        public override void Interact()
        {
            if (busy) return;
            if (!Unlocked)
            {
                if (lockedUse != null && lockedUse()) return;
                GameUI.I.Say(lockedLine);
                if (lockedClip != null) AudioSource.PlayClipAtPoint(lockedClip, transform.position);
                StartCoroutine(Rattle());
                return;
            }
            open = !open;
            StartCoroutine(Swing(open ? -95 : 0, true));
        }

        /// Kịch bản làm cửa rung (Lộc đập từ bên trong); đang xoay/rung dở thì bỏ qua.
        public void Shake() { if (!busy) StartCoroutine(Rattle()); }

        IEnumerator Rattle()
        {
            busy = true;
            var rest = hinge.localRotation;
            for (float t = 0; t < 0.35f; t += Time.deltaTime)
            {
                hinge.localRotation = rest * Quaternion.Euler(0, Mathf.Sin(t * 70) * 1.2f * (1 - t / 0.35f), 0);
                yield return null;
            }
            hinge.localRotation = rest;
            busy = false;
        }

        IEnumerator Swing(float yaw, bool sound)
        {
            busy = true;
            // Đóng thì kẽo kẹt nhỏ hơn mở.
            if (sound && openClip != null) AudioSource.PlayClipAtPoint(openClip, transform.position, yaw != 0 ? 1f : 0.6f);
            var from = hinge.localRotation;
            var to = Quaternion.Euler(0, yaw, 0);
            for (float t = 0; t < 1; t += Time.deltaTime / 0.9f)
            {
                hinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            hinge.localRotation = to;
            busy = false;
        }
    }
}
