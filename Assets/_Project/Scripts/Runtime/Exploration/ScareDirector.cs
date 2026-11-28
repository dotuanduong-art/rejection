using System.Collections;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// Scare map chương 1 (docs/PACING.md). Mỗi nhịp có cửa sổ flag + điều kiện vị trí, và lưu flag ch1.sc_* vào save.
    /// Giãn cách: hai cú "hù" ≥ 45 s; cú lớn ≥ 20 s sau cú trước + 6 s im lặng; nhịp "không khí" ≥ 8 s. Chưa đủ thì chờ, không bỏ.
    ///  S1 ông Đức cuối hành lang sau · S2 giọng trong tường (luật 1) · S3 ông Đức sau ô cửa phòng khách · S4 nồi rơi
    ///  S5 gương (Chapter1Director, dùng Ready/Mark) · U1 tiếng bước dội · U2 cửa chính rung · U3 dấu chân trần ướt
    ///  S6 ông Đức trên chiếu nghỉ sau hộp giày · B1 tắt đèn tầng 2 + hát ru (luật 3), cửa phòng Lộc bảo đảm chạy.
    public class ScareDirector : MonoBehaviour
    {
        public Transform player, cam, pot;
        public GameObject shadow, desmond;
        public Light[] hallLamps, foyerLamps;
        public AudioSource sfx;
        public AudioClip swell, potFall, lampPop, lullaby, bang;
        public AudioClip[] steps;
        public Vector3 attic;
        /// Luật 1: Chapter1Director chạy cảnh giọng trong tường.
        public System.Action wallVoice;
        /// Đèn hành lang tầng 2 đang tắt (luật 3 có hiệu lực).
        public static bool LightsOut { get; private set; }
        /// Chapter1Director giữ khi đang chạy cảnh riêng (hành lang kéo dài): không đặt nhịp mới.
        public static bool Hold;
        public static ScareDirector I { get; private set; }

        const float GapScare = 45, GapBig = 20, GapUnease = 8, Silence = 6;
        static float lastScare, lastUnease;
        bool busy, bigRunning;
        Camera eye;
        float[] foyerBase;

        static float Gap(float g) => GameUI.AutoAdvance ? 0 : g;
        public static bool Ready() => Time.time - lastScare >= Gap(GapScare);
        public static void Mark() => lastScare = Time.time;
        static GameManager GM => GameManager.Instance;
        static bool Has(string f) => GM.Save.HasFlag(f);
        static void Set(string f) => GM.Save.SetFlag(f);
        /// Cú lớn đã chạy xong (hoặc không còn cần).
        public bool BigRunning => bigRunning;
        public bool BigFinished => (Has("ch1.sc_b1") && !bigRunning) || Has("ch1.door_loc_open");

        void Swell() { if (swell != null) sfx.PlayOneShot(swell, 0.9f); }

        void Awake() => I = this;

        void Start()
        {
            shadow.SetActive(false);
            LightsOut = false;
            Hold = false;
            lastScare = lastUnease = -999;
            eye = cam.GetComponent<Camera>();
            lastPos = player.position;
            foyerBase = new float[foyerLamps?.Length ?? 0];
            for (int i = 0; i < foyerBase.Length; i++) foyerBase[i] = foyerLamps[i].intensity;
            // Load lại giữa lúc mất điện (sau B1, cửa phòng Lộc chưa mở): hành lang vẫn tối.
            if (Has("ch1.sc_b1") && !Has("ch1.door_loc_open")) StartCoroutine(PowerOut());
        }

        /// Đèn hành lang tắt cho tới khi cửa phòng Lộc mở (ông Đức đi tuần trong bóng tối, xem Patrol).
        IEnumerator PowerOut()
        {
            yield return null;   // sau Awake của LampFlicker
            SetLamps(0, false);
            while (!Has("ch1.door_loc_open")) yield return null;
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.5f);
            SetLamps(1, false);
            SetLamps(1, true);
        }

        // Hành lang sau (tầng 1) và hành lang 5 cửa (tầng 2) cùng dải z 1…3.
        static bool InBackHall(Vector3 p) => p.y < 1.5f && p.z > 1 && p.z < 3 && p.x > -9 && p.x < 7;
        static bool InUpperHall(Vector3 p) => p.y > 2.5f && p.z > 1 && p.z < 3 && p.x > -13 && p.x < 13;
        static bool InLiving(Vector3 p) => p.y < 1.5f && p.x > -13 && p.x < -4 && p.z > -9 && p.z < 1;
        static bool InKitchen(Vector3 p) => p.y < 1.5f && p.x > 7 && p.x < 13 && p.z > 1 && p.z < 9;
        static bool InFoyer(Vector3 p) => p.y < 1.5f && p.x > -2.5f && p.x < 2.5f && p.z < -3;
        static readonly Vector3 Rack = new Vector3(1.6f, 0, -8.7f);

        void Fire(IEnumerator scare)
        {
            Mark();
            StartCoroutine(scare);
        }

        void Update()
        {
            if (GM == null) return;
            var p = player.position;
            float speed = Planar(p);
            if (GM.Busy || Hold) return;
            var s = GM.Save;
            if (!s.HasFlag("ch1.intro_done") || s.HasFlag("ch1.match1_done")) return;
            bool heard = Has("ch1.heard_loc"), shoe = Has("ch1.shoebox");

            // B1 (lớn): có hộp giày, lên hành lang tầng 2 là chạy, có pha im lặng trước.
            if (shoe && !Has("ch1.sc_b1") && !Has("ch1.door_loc_open") && InUpperHall(p) && Time.time - lastScare >= Gap(GapBig))
            {
                StartCoroutine(Blackout(true));
                return;
            }
            if (busy) return;

            // Đường đi tìm hộp giày: bất an leo thang, mỗi nhịp cách nhau ít nhất 8 s.
            if (heard && !shoe && Time.time - lastUnease >= Gap(GapUnease))
            {
                if (!Has("ch1.sc_u1") && p.y < 3.2f && speed > 0.3f) { Unease("ch1.sc_u1", Echo()); return; }
                if (Has("ch1.sc_u1") && !Has("ch1.sc_u2") && InFoyer(p)) { Unease("ch1.sc_u2", FrontDoor()); return; }
                if (Has("ch1.sc_u2") && !Has("ch1.sc_u3") && Flat(p - Rack) < 4.5f) { Unease("ch1.sc_u3", Footprints()); return; }
            }

            if (!Ready()) return;
            if (!heard && !Has("ch1.sc_s1") && InBackHall(p))
            {
                // Đứng ở đầu hành lang xa người chơi; chờ tới khi lọt mắt.
                var at = p.x < 0 ? new Vector3(6.3f, 0, 2) : new Vector3(-8.4f, 0, 2);
                StartCoroutine(Sighting("ch1.sc_s1", at, false, () => InBackHall(player.position), S.SightHall));
            }
            else if (!Has("ch1.sc_s2") && InLiving(p))
            {
                Set("ch1.sc_s2");
                Mark();
                wallVoice?.Invoke();
            }
            else if (!heard && Has("ch1.sc_s2") && !Has("ch1.sc_s3") && InLiving(p) && p.z < -1.5f)
                StartCoroutine(Sighting("ch1.sc_s3", new Vector3(-6.5f, 0, 1.7f), true, () => InLiving(player.position), null));
            else if (!Has("ch1.sc_s4") && InKitchen(p) && p.x > 8.5f && pot != null)
            {
                Set("ch1.sc_s4");
                Fire(PotFall());
            }
        }

        Vector3 lastPos;
        float Planar(Vector3 p)
        {
            float v = Flat(p - lastPos) / Mathf.Max(Time.deltaTime, 1e-4f);
            lastPos = p;
            return v;
        }
        static float Flat(Vector3 d) { d.y = 0; return d.magnitude; }

        void Unease(string flag, IEnumerator beat)
        {
            Set(flag);
            lastUnease = Time.time;
            StartCoroutine(Serial(beat));
        }

        IEnumerator Serial(IEnumerator beat)
        {
            busy = true;
            yield return beat;
            lastUnease = Time.time;
            busy = false;
        }

        /// S6: gọi ngay khi cảnh hộp giày xong (người chơi đứng ở Spawn_shoebox nhìn về chiếu nghỉ).
        public void AfterShoebox()
        {
            if (Has("ch1.sc_s6") || busy) return;
            StartCoroutine(Sighting("ch1.sc_s6", new Vector3(1.5f, 1.7f, -0.9f), true, () => player.position.y < 1.5f, null));
        }

        /// Cửa phòng Lộc gọi khi người chơi tới trước lúc B1 kịp chạy: chạy luôn, bỏ im lặng.
        public void RunBigNow()
        {
            if (!bigRunning && !Has("ch1.sc_b1")) StartCoroutine(Blackout(false));
        }

        // ───────────── Ông Đức ban ngày ─────────────

        bool Visible(Vector3 at)
        {
            var vp = eye.WorldToViewportPoint(at);
            if (vp.z <= 0 || vp.x < 0.08f || vp.x > 0.92f || vp.y < 0.05f || vp.y > 0.95f) return false;
            return !Physics.Linecast(cam.position, at, out var hit) || hit.transform.IsChildOf(desmond.transform);
        }

        /// Ông Đức đứng chờ ở `at` cho tới khi người chơi thấy (≥ 0.8 s); rời vùng mà chưa thấy thì rút, lần sau đặt lại.
        /// lookAway: quay mặt đi là biến mất (quay lại chỉ còn chỗ trống). Không thì lại gần/nhìn lâu → đèn chớp rồi mất.
        IEnumerator Sighting(string flag, Vector3 at, bool lookAway, System.Func<bool> valid, string after)
        {
            busy = true;
            var face = player.position - at;
            face.y = 0;
            desmond.transform.SetPositionAndRotation(at, Quaternion.LookRotation(face));
            desmond.SetActive(true);
            float seen = 0;
            bool marked = false;
            while (true)
            {
                if (!valid())
                {
                    if (marked) break;   // đã thấy rồi bỏ đi: lặng lẽ rút
                    desmond.SetActive(false); busy = false; yield break;
                }
                bool vis = Visible(at + Vector3.up * 1.5f);
                if (vis) seen += Time.deltaTime;
                if (!marked && seen >= 0.8f) { marked = true; Set(flag); Mark(); Swell(); }
                if (marked)
                {
                    if (lookAway && !vis) break;
                    if ((!lookAway && (Flat(player.position - at) < 4 || seen > 2.5f)) || seen > 4) { yield return Flicker(1.1f); break; }
                }
                yield return null;
            }
            desmond.SetActive(false);
            SetLamps(1, true);
            if (after != null)
            {
                yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.2f);
                GameUI.I.Say(after, 2.8f);
            }
            busy = false;
        }

        IEnumerator Flicker(float seconds)
        {
            for (float t = 0; t < seconds; t += 0.07f)
            {
                SetLamps(Random.value < 0.4f ? 0.1f : 0.8f, false);
                yield return new WaitForSeconds(0.07f);
            }
            SetLamps(0, false);
            yield return new WaitForSeconds(0.25f);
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

        void SetFoyer(float k)
        {
            for (int i = 0; i < foyerBase.Length; i++)
            {
                var f = foyerLamps[i].GetComponent<LampFlicker>();
                if (f != null) f.enabled = k >= 1;
                foyerLamps[i].intensity = foyerBase[i] * k;
            }
        }

        // ───────────── Đường tìm hộp giày ─────────────

        /// U1: mỗi bước của Nhân có một bước nữa dội lại sau lưng, chậm nửa nhịp. Dừng lại thì nó bước thêm một bước rồi im.
        IEnumerator Echo()
        {
            var src = new GameObject("EchoSteps").AddComponent<AudioSource>();
            src.spatialBlend = 1; src.minDistance = 1; src.maxDistance = 12; src.rolloffMode = AudioRolloffMode.Linear;
            float walked = 0, still = 0, t = 0;
            int echoes = 0;
            var last = player.position;
            while (t < 14)
            {
                t += Time.deltaTime;
                float d = Flat(player.position - last);
                last = player.position;
                walked += d;
                still = d < 0.002f ? still + Time.deltaTime : 0;
                if (walked > 0.57f)   // cùng nhịp bước của FirstPersonController
                {
                    walked = 0;
                    StartCoroutine(StepBehind(src, 0.25f));
                    echoes++;
                }
                if (echoes >= 4 && still > 0.5f) break;
                yield return null;
            }
            if (echoes >= 4)
            {
                yield return StepBehind(src, 0.6f);
                yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.2f);
                GameUI.I.Say(S.EchoSteps, 2.6f);
            }
            Destroy(src.gameObject, 2);
        }

        IEnumerator StepBehind(AudioSource src, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (src == null || steps == null || steps.Length == 0) yield break;
            src.transform.position = player.position - player.forward * 2.5f + Vector3.up * 0.1f;
            src.pitch = Random.Range(0.8f, 0.88f);
            src.PlayOneShot(steps[Random.Range(0, steps.Length)], 0.55f);
        }

        /// U2: cửa chính rung mạnh một lần; đèn sảnh tụt, chập chờn, rồi ở lại mức tối hơn.
        IEnumerator FrontDoor()
        {
            if (bang != null) AudioSource.PlayClipAtPoint(bang, new Vector3(0, 1.2f, -9), 1f);
            for (float t = 0; t < 1.4f; t += 0.08f)
            {
                SetFoyer(Random.value < 0.4f ? 0.1f : 0.6f);
                yield return new WaitForSeconds(0.08f);
            }
            SetFoyer(0.55f);
        }

        /// U3: dấu chân trần ướt hiện dần, từ cửa chính vòng vào sảnh rồi dừng trước kệ giày.
        IEnumerator Footprints()
        {
            var path = new[] { new Vector3(0.2f, 0, -8.6f), new Vector3(0.6f, 0, -7.6f), new Vector3(1.3f, 0, -6.9f), new Vector3(2.0f, 0, -7.5f), new Vector3(1.7f, 0, -8.25f) };
            var root = new GameObject("Footprints").transform;
            int n = 0;
            for (int i = 0; i < path.Length - 1; i++)
            {
                var dir = path[i + 1] - path[i];
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                var side = Vector3.Cross(Vector3.up, dir.normalized) * 0.09f;
                for (int k = 0; k < 2; k++, n++)
                {
                    var at = Vector3.Lerp(path[i], path[i + 1], k * 0.5f) + (n % 2 == 0 ? side : -side) + Vector3.up * 0.012f;
                    var print = Placeholder.FlatQuad("Print", root, at, new Vector2(0.09f, 0.22f), yaw);
                    Placeholder.SetColor(print, new Color(0.07f, 0.06f, 0.05f));
                    var m = print.GetComponent<Renderer>().material;
                    if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.85f);
                    yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 0.35f);
                }
            }
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 0.6f);
            GameUI.I.Say(S.WetPrints, 2.8f);
        }

        // ───────────── Các cú cũ ─────────────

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

        IEnumerator Blackout(bool silence)
        {
            bigRunning = true;
            Set("ch1.sc_b1");
            Mark();
            // Im lặng trước cú lớn: âm nền nhỏ dần về không.
            float vol = sfx.volume;
            if (silence && !GameUI.AutoAdvance)
            {
                for (float t = 0; t < 2; t += Time.deltaTime) { sfx.volume = Mathf.Lerp(vol, 0, t / 2); yield return null; }
                sfx.volume = 0;
                yield return new WaitForSeconds(Silence - 2);
            }
            if (lampPop != null) sfx.PlayOneShot(lampPop, 1f);
            SetLamps(0, false);
            LightsOut = true;
            yield return new WaitForSeconds(0.9f);
            // Bóng đứng giữa người chơi và cửa phòng Lộc; đã đứng sát cửa thì nó ở phía cuối hành lang.
            Show(player.position.x < -9 ? new Vector3(-6.5f, 3.4f, 2) : new Vector3(-9.6f, 3.4f, 2));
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
            // Trong bóng tối, tiếng hát ru vọng xuống từ nắp gác xép. Đèn sáng lại sau 14 giây, hoặc khi đã đi theo nó.
            AudioSource hum = null;
            if (lullaby != null)
            {
                hum = new GameObject("AtticLullaby").AddComponent<AudioSource>();
                hum.transform.position = attic;
                hum.clip = lullaby;
                hum.loop = true;
                hum.spatialBlend = 1;
                hum.minDistance = 2;
                hum.maxDistance = 20;
                hum.Play();
            }
            GameUI.I.Say(S.Lullaby, 3.5f);
            float hold = GameUI.AutoAdvance ? 1 : 14;
            for (float t = 0; t < hold && !Has("ch1.broke_r3"); t += Time.deltaTime) yield return null;
            while (GM.Busy && !Has("ch1.broke_r3")) yield return null;
            if (hum != null) Destroy(hum.gameObject);
            LightsOut = false;   // luật 3 chỉ tính khi tiếng hát ru còn vang
            StartCoroutine(PowerOut());
            for (float t = 0; t < 2; t += Time.deltaTime) { sfx.volume = Mathf.Lerp(sfx.volume, vol, t / 2); yield return null; }
            sfx.volume = vol;
            Mark();
            bigRunning = false;
        }
    }
}
