using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Sách mở trên bàn: bấm E thì camera cúi sát xuống đọc chữ trên trang (không có UI phủ màn), bấm lại để đứng dậy.
    public class Readable : Interactable
    {
        /// Tư thế camera khi đọc (con của sách, trục forward nhìn xuống trang).
        public Transform view;
        public string readFlag;
        /// Câu Nhân nghĩ sau lần đọc đầu tiên.
        public string afterLine;
        public AudioClip sound;

        public override void Interact() => StartCoroutine(ReadRoutine());

        IEnumerator ReadRoutine()
        {
            GM.Lock(true);
            if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position, 0.8f);
            var cam = Camera.main.transform;
            Vector3 fromPos = cam.position;
            Quaternion fromRot = cam.rotation;
            var ps1 = cam.GetComponent<Ps1Camera>();
            yield return Move(cam, fromPos, fromRot, view.position, view.rotation, 0.7f);
            if (ps1 != null) ps1.Sharp(true);   // 270p nhòe hết chữ nhỏ trên trang
            yield return null;   // bỏ qua phím E vừa mở sách
            while (!GameUI.AutoAdvance)
            {
                var kb = Keyboard.current;
                var mouse = Mouse.current;
                if ((kb != null && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    || (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))) break;
                yield return null;
            }
            if (ps1 != null) ps1.Sharp(false);
            if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position, 0.6f);
            yield return Move(cam, view.position, view.rotation, fromPos, fromRot, 0.5f);
            yield return null;   // nuốt phím vừa gấp sách, không để GameManager (Esc) hay PlayerInteractor (E) bắt lại
            GM.Lock(false);
            bool first = string.IsNullOrEmpty(readFlag) || !GM.Save.HasFlag(readFlag);
            if (!string.IsNullOrEmpty(readFlag)) GM.SetFlag(readFlag);
            if (first && !string.IsNullOrEmpty(afterLine)) GameUI.I.Say(afterLine);
        }

        static IEnumerator Move(Transform t, Vector3 p0, Quaternion r0, Vector3 p1, Quaternion r1, float seconds)
        {
            for (float k = 0; k < 1; k += Time.deltaTime / seconds)
            {
                float s = Mathf.SmoothStep(0, 1, k);
                t.SetPositionAndRotation(Vector3.Lerp(p0, p1, s), Quaternion.Slerp(r0, r1, s));
                yield return null;
            }
            t.SetPositionAndRotation(p1, r1);
        }
    }
}
