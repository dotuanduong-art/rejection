using System.Collections;
using UnityEngine;

namespace Rejection
{
    /// Scare map chương 1 (docs/PACING.md). Hai cú hù không cách nhau dưới 90 giây; cú nào lỡ thì bỏ, không dồn.
    /// 1. [nhỏ] Sáng hôm sau, lần đầu nhìn dọc hành lang sau về phía đông: bóng người cuối hành lang, đèn chập chờn, biến mất.
    /// 2. [nhỏ] Ở phòng khách: tiếng thì thầm gọi tên trong bức tường nhà nguyện kín (gợi luật 3).
    /// 3. [nhỏ] Ở bếp trước khi ăn táo: cái nồi trên nóc kệ rơi loảng xoảng.
    /// 4. [lớn] Sau khi tỉnh dậy, bước ra hành lang tầng 2: đèn tắt phụt, chớp lên thấy bóng trước cửa phòng Lộc.
    /// (Cú lớn còn lại, ông Đức chặn cửa, nằm trong Chapter1Director vì gắn với kịch bản.)
    public class ScareDirector : MonoBehaviour
    {
        public Transform player, cam, pot;
        public GameObject shadow;
        public Light[] hallLamps;
        public AudioSource sfx;
        public AudioClip swell, potFall, wallWhisper, lampPop;

        const float MinGap = 90;
        float lastScare = -MinGap;
        bool hallDone, whisperDone, potDone, blackoutDone;

        void Swell() { if (swell != null) sfx.PlayOneShot(swell, 0.9f); }

        void Start() => shadow.SetActive(false);

        // Hành lang sau (tầng 1) và hành lang 5 cửa (tầng 2) cùng dải z 1…3.
        static bool InBackHall(Vector3 p) => p.y < 1.5f && p.z > 1 && p.z < 3 && p.x > -9 && p.x < 7;
        static bool InUpperHall(Vector3 p) => p.y > 2.5f && p.z > 1 && p.z < 3 && p.x > -13 && p.x < 13;
        static bool InLiving(Vector3 p) => p.y < 1.5f && p.x > -13 && p.x < -4 && p.z > -9 && p.z < 1;
        static bool InKitchen(Vector3 p) => p.y < 1.5f && p.x > 7 && p.x < 13 && p.z > 1 && p.z < 9;

        bool Ready => Time.time - lastScare >= MinGap;

        void Fire(IEnumerator scare)
        {
            lastScare = Time.time;
            StartCoroutine(scare);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Busy) return;
            var s = gm.Save;
            var p = player.position;
            bool morning = s.HasFlag("ch1.intro_done") && !s.HasFlag("ch1.match1_done");
            if (!hallDone && morning && Ready && InBackHall(p) && p.x < -2 && Vector3.Dot(cam.forward, Vector3.right) > 0.85f)
            {
                hallDone = true;
                Fire(Figure());
            }
            if (!whisperDone && morning && Ready && InLiving(p))
            {
                whisperDone = true;
                Fire(Whisper());
            }
            if (!potDone && morning && !s.HasFlag("ch1.ate_apple") && Ready && InKitchen(p) && p.x > 8.5f && pot != null)
            {
                potDone = true;
                Fire(PotFall());
            }
            // Cú lớn: bỏ qua giãn cách (nó là nhịp chính của buổi chiều), nhưng vẫn ghi mốc.
            if (!blackoutDone && s.HasFlag("ch1.woke") && !s.HasFlag("ch1.saw_shoes") && InUpperHall(p) && p.x > -6)
            {
                blackoutDone = true;
                Fire(Blackout());
            }
        }

        void Show(Vector3 at)
        {
            var look = player.position - at;
            look.y = 0;
            shadow.transform.SetPositionAndRotation(at, Quaternion.LookRotation(look));
            shadow.SetActive(true);
        }

        void SetLamps(float k, bool flicker)
        {
            foreach (var l in hallLamps)
            {
                var f = l.GetComponent<LampFlicker>();
                if (f != null) f.enabled = flicker;
                if (!flicker) l.intensity = f != null ? f.BaseIntensity * k : l.intensity * k;
            }
        }

        IEnumerator Figure()
        {
            Show(new Vector3(6.3f, 0, 2));        // cuối hành lang sau, trước cửa bếp
            Swell();
            for (float t = 0; t < 1.3f; t += 0.07f)
            {
                SetLamps(Random.value < 0.35f ? 0.1f : 0.8f, false);
                yield return new WaitForSeconds(0.07f);
            }
            SetLamps(0, false);
            yield return new WaitForSeconds(0.25f);
            shadow.SetActive(false);
            SetLamps(1, false);
            SetLamps(1, true);
        }

        IEnumerator Whisper()
        {
            yield return new WaitForSeconds(1.5f);
            if (wallWhisper != null) AudioSource.PlayClipAtPoint(wallWhisper, new Vector3(-11, 1.6f, 1.1f), 1f);
            yield return new WaitForSeconds(2.6f);
            GameUI.I.Say("Ai... vừa gọi tên mình? Trong tường à?", 3.5f);
        }

        IEnumerator PotFall()
        {
            if (potFall != null) sfx.PlayOneShot(potFall, 1f);
            Vector3 v = new Vector3(-1.6f, 0.5f, 0.3f);
            for (float t = 0; t < 1.2f && pot.position.y > 0.05f; t += Time.deltaTime)
            {
                v.y -= 9.8f * Time.deltaTime;
                pot.position += v * Time.deltaTime;
                pot.Rotate(400 * Time.deltaTime, 0, 250 * Time.deltaTime);
                yield return null;
            }
            pot.position = new Vector3(pot.position.x, 0.08f, pot.position.z);
            pot.rotation = Quaternion.Euler(90, 30, 0);
            yield return new WaitForSeconds(0.8f);
            GameUI.I.Say("...Gió thôi. Chắc là gió.", 2.5f);
        }

        IEnumerator Blackout()
        {
            if (lampPop != null) sfx.PlayOneShot(lampPop, 1f);
            SetLamps(0, false);
            yield return new WaitForSeconds(0.9f);
            Show(new Vector3(-9.6f, 3.4f, 2));    // giữa người chơi và cửa phòng Lộc
            Swell();
            for (int i = 0; i < 2; i++)
            {
                SetLamps(0.5f, false);
                yield return new WaitForSeconds(0.12f);
                SetLamps(0, false);
                yield return new WaitForSeconds(0.35f);
            }
            yield return new WaitForSeconds(0.8f);
            shadow.SetActive(false);
            SetLamps(1, false);
            SetLamps(1, true);
        }
    }
}
