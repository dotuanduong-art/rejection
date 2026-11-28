using System.Collections;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// Ổ khóa 3 số trên cửa tủ giày ở sảnh, khắc "Giờ ấy". Đáp án là giờ đồng hồ phòng khám dừng lại (9:17).
    /// Mở được thì đặt openFlag, cửa tủ bật ra và hộp giày bên trong hiện (FlagGatedObject).
    public class CodeLock : Interactable
    {
        public string code = "917";
        public string openFlag = "ch1.cabinet_open";
        public string needFlag = "ch1.heard_loc";
        public Transform doorHinge;
        public GameObject padlock;
        public AudioClip wrongClip, openClip;
        bool looked;

        public bool Open => GM != null && GM.Save.HasFlag(openFlag);

        void Reset() => prompt = "Xoay khóa";

        void Start() { if (Open) Swing(true); }

        public override void Interact()
        {
            if (Open) return;
            if (!string.IsNullOrEmpty(needFlag) && !GM.Save.HasFlag(needFlag)) { GameUI.I.Say(S.LockLook); return; }
            StartCoroutine(Use());
        }

        IEnumerator Use()
        {
            GM.Lock(true);
            if (!looked)
            {
                looked = true;
                yield return GameUI.I.Line(S.Hans, S.LockLook);
                yield return GameUI.I.Line(S.Hans, S.LockWonder);
            }
            yield return GameUI.I.CodeEntry(code.Length, Try);
            GM.Lock(false);
        }

        /// Thử một mã (giao diện xoay số gọi; test gọi thẳng). Đúng thì mở tủ.
        public bool Try(string attempt)
        {
            if (Open) return true;
            if (attempt != code)
            {
                if (wrongClip != null) AudioSource.PlayClipAtPoint(wrongClip, transform.position, 0.8f);
                GameUI.I.Say(S.LockWrong, 1.2f);
                return false;
            }
            if (openClip != null) AudioSource.PlayClipAtPoint(openClip, transform.position, 0.9f);
            GM.SetFlag(openFlag);
            GameUI.I.Say(S.LockOpen, 1.5f);
            Swing(false);
            return true;
        }

        void Swing(bool instant)
        {
            if (padlock != null) padlock.SetActive(false);   // ổ khóa rơi khỏi cửa
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;            // cửa đã mở: không chắn hộp giày bên trong
            if (doorHinge == null) return;
            if (instant) doorHinge.localRotation = Quaternion.Euler(0, -100, 0);
            else doorHinge.gameObject.AddComponent<Swinger>().to = -100;
        }

        class Swinger : MonoBehaviour
        {
            public float to;
            float t;
            Quaternion from;
            void Start() => from = transform.localRotation;
            void Update()
            {
                t += Time.deltaTime / 0.8f;
                transform.localRotation = Quaternion.Slerp(from, Quaternion.Euler(0, to, 0), Mathf.SmoothStep(0, 1, t));
                if (t >= 1) Destroy(this);
            }
        }
    }
}
