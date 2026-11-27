using System.Collections;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// Đọc flag khi Mansion load và chạy cảnh phù hợp của chương 1:
    /// mở đầu (Desmond) → sáng hôm sau → [táo, trận Lok] → tỉnh dậy, đồng hồ, cửa phòng Lok mở → đôi giày, Desmond → uống thuốc → hết demo.
    public class Chapter1Director : MonoBehaviour
    {
        public GameObject desmond, wrist;
        public Door lokDoor;
        public StoryInteractable pillCup;
        public Transform player, cam;
        public Transform desmondIntro, desmondHall, desmondGuard, pillSpawn;
        public AudioSource sfx;
        public AudioClip sting, bang;
        public StoryInteractable apple, pillow;
        public Transform mirror;
        public GameObject mirrorFace;
        public MansionArt art;
        public Transform kitchenCeiling;

        bool running;
        // Ô cửa phòng khám (tường Nam, ra hành lang sau) và chỗ ông Đức đứng chặn ngay trong phòng.
        static readonly Vector3 RoomDoor = new Vector3(-7, 0, 3), BlockSpot = new Vector3(-7, 0, 3.32f);
        static bool PillPhase => Has("ch1.saw_shoes") && !Has("ch1.took_pill");
        static GameManager GM => GameManager.Instance;
        static bool Has(string f) => GM.Save.HasFlag(f);
        static GameUI UI => GameUI.I;

        void Start()
        {
            wrist.SetActive(false);
            desmond.SetActive(false);
            pillCup.used += () => Run(Pill());
            apple.used += () => Run(Apple());
            pillow.used += () => Run(Pillow());
            if (Has("ch1.frag1"))
            {
                pillow.transform.localScale = Vector3.Scale(pillow.transform.localScale, new Vector3(1, 0.45f, 1));
                Destroy(pillow);
            }
            mirrorFace.SetActive(false);
            if (!Has("ch1.intro_done")) Run(Intro());
            else if (Has("ch1.match1_done") && !Has("ch1.woke")) Run(WakeUp());
            else if (PillPhase && Has("ch1.desmond_blocked")) StandInDoor();
        }

        void Update()
        {
            if (running || GM == null || GM.Busy) return;
            var p = player.position;
            // Hành lang 5 cửa tầng 2, trước cửa phòng Lộc.
            bool atLokDoor = p.y > 2.5f && p.x > -12.3f && p.x < -9.7f && p.z < 3;
            if (atLokDoor && Has("ch1.door_loc_open") && !Has("ch1.saw_shoes")) Run(Shoes());
            // Bị bắt về uống thuốc mà định ra cửa: Desmond hiện ra ngay trước mặt.
            var toDoor = RoomDoor - p;   // tính cả y: đứng ở hành lang tầng 2 ngay trên cửa thì không tính
            if (PillPhase && !Has("ch1.desmond_blocked") && toDoor.magnitude < 1.5f) Run(Block());
            WatchMirror();
        }

        void Run(IEnumerator scene) => StartCoroutine(Wrap(scene));

        IEnumerator Wrap(IEnumerator scene)
        {
            running = true;
            GM.Lock(true);
            yield return scene;
            GM.Lock(false);
            running = false;
        }

        // ───────────── Các cảnh ─────────────

        IEnumerator Intro()
        {
            yield return new WaitForSeconds(0.8f);
            yield return UI.Line(S.Hans, S.WakeHurt);
            // Tiếng bước từ cửa sau lưng; ông Đức vòng qua cuối giường, dừng trước mặt Nhân.
            Place(RoomDoor + new Vector3(0, 0, 0.4f));
            yield return Walk.WalkTo(new Vector3(-5.8f, 0, 5.4f));
            yield return Walk.WalkTo(desmondIntro.position);
            yield return Walk.Face(player.position);
            yield return UI.Line(S.Desmond, S.DesmondHello);
            int pick = 0;
            yield return UI.Choose(S.IntroChoices, i => pick = i);
            GM.Save.SetFlag(pick == 0 ? "ch1.asked_friends" : "ch1.asked_wounds");
            yield return UI.Line(S.Desmond, S.IntroAnswers[pick]);
            yield return UI.Line(S.Desmond, S.DesmondStay);
            StartCoroutine(Walk.WalkTo(RoomDoor + new Vector3(0, 0, 0.2f)));
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 2.2f);
            yield return UI.Fade(1, 1.2f);
            desmond.SetActive(false);
            yield return UI.TitleCard(S.NextMorning);
            GM.SetFlag("ch1.intro_done");
            GM.Checkpoint("morning");
            yield return UI.Fade(0, 1.2f);
            UI.Say(S.Hungry);
        }

        IEnumerator WakeUp()
        {
            yield return new WaitForSeconds(0.8f);
            yield return UI.Line(S.Hans, S.WokeKitchen);
            // Giơ cổ tay lên trước mặt rồi hạ xuống.
            wrist.SetActive(true);
            yield return Slide(wrist.transform, new Vector3(-0.05f, -0.75f, 0.45f), new Vector3(-0.05f, -0.16f, 0.42f), 0.7f);
            yield return UI.Line(S.Hans, S.Watch);
            if (Has("ch1.lost_hand")) yield return UI.Line(S.Hans, S.WristStitches);
            yield return Slide(wrist.transform, wrist.transform.localPosition, new Vector3(-0.05f, -0.75f, 0.45f), 0.5f);
            wrist.SetActive(false);
            yield return new WaitForSeconds(0.6f);
            UI.Say(S.Bang, 1.2f);
            if (bang != null) sfx.PlayOneShot(bang);
            StartCoroutine(Shake(0.5f, 4f));
            GM.SetFlag("ch1.door_loc_open");
            lokDoor.SetOpen(true, instant: false, sound: false);   // tiếng RẦM đã là tiếng cửa bật tung
            yield return new WaitForSeconds(1.2f);
            yield return UI.Line(S.Hans, S.WhatNoise);
            GM.SetFlag("ch1.woke");
        }

        IEnumerator Shoes()
        {
            yield return UI.Line(S.Hans, S.Blood);
            yield return UI.Line(S.Hans, S.Shoes);
            Place(desmondHall);
            desmond.transform.position = desmondHall.position + new Vector3(3.5f, 0, 0);
            yield return Walk.WalkTo(desmondHall.position, 1.4f);
            yield return Walk.Face(player.position);
            yield return UI.Line(S.Desmond, S.DesmondCaught);
            lokDoor.SetOpen(false, instant: false);
            GM.SetFlag("ch1.saw_shoes");
            int pick = 0;
            yield return UI.Choose(S.DoorChoices, i => pick = i);
            GM.Save.SetFlag(pick == 0 ? "ch1.asked_room" : "ch1.asked_loc");
            yield return UI.Line(S.Desmond, S.DesmondIgnores);
            yield return UI.Fade(1, 1f);
            Teleport(pillSpawn);
            desmond.SetActive(false);   // Desmond đứng ngoài cửa, không thấy; chỉ nghe giọng
            GM.Checkpoint("pill");
            yield return UI.Fade(0, 1f);
            yield return UI.Line(S.Desmond, S.DesmondWatch);
            if (Has("ch1.lost_hand")) yield return UI.Line(S.Hans, S.Scrawl);
        }

        /// Jumpscare: Desmond bật ra sát mặt, chớp đỏ, rung, giật FOV; sau đó đứng chặn ở cửa cho tới khi uống thuốc.
        IEnumerator Block()
        {
            var p = player.position;
            var dir = RoomDoor - p;
            dir.y = 0;
            dir.Normalize();
            player.rotation = Quaternion.LookRotation(dir);
            desmond.SetActive(true);
            desmond.transform.SetPositionAndRotation(p + dir * 0.6f, Quaternion.LookRotation(-dir));
            var camera = cam.GetComponent<Camera>();
            float fov = camera.fieldOfView;
            camera.fieldOfView = fov - 22;
            if (sting != null) sfx.PlayOneShot(sting);
            StartCoroutine(UI.Flash(new Color(0.55f, 0, 0, 0.75f), 0.45f));
            StartCoroutine(Shake(0.6f, 7f));
            for (float t = 0; t < 1; t += Time.deltaTime / 0.7f)
            {
                camera.fieldOfView = Mathf.Lerp(fov - 22, fov, t * t);
                yield return null;
            }
            camera.fieldOfView = fov;
            yield return UI.Line(S.Desmond, S.DesmondBlock);
            yield return UI.Fade(1, 0.4f);
            Teleport(pillSpawn);
            StandInDoor();
            GM.SetFlag("ch1.desmond_blocked");
            GM.Checkpoint("pill");
            yield return UI.Fade(0, 0.6f);
        }

        /// Desmond đứng ngay trong ô cửa phòng ngủ, quay vào trong: thân chắn hết lối ra.
        void StandInDoor()
        {
            desmond.SetActive(true);
            desmond.transform.SetPositionAndRotation(BlockSpot, Quaternion.LookRotation(Vector3.forward));
        }

        IEnumerator Pill()
        {
            yield return Hand(Held(PrimitiveType.Cylinder, new Vector3(0.07f, 0.07f, 0.07f), new Color(0.85f, 0.85f, 0.8f)), new Vector3(0, -0.12f, 0.2f), 0.9f, 0, art?.pillGulp);
            Place(BlockSpot);
            yield return Walk.WalkTo(new Vector3(-7.7f, 0, 4.9f));
            yield return Walk.Face(player.position);
            yield return UI.Line(S.Desmond, S.DesmondSleep);
            // Ông ngồi xuống cạnh giường; ngực áo thấm một đốm máu nhỏ. Nhân thiếp đi trong tiếng kinh Latin.
            var chest = desmond.transform.Find("BloodSpot");
            if (chest != null) chest.gameObject.SetActive(true);
            yield return UI.Fade(0.55f, 2.5f);
            UI.Say(S.Latin, 4);
            yield return new WaitForSeconds(2.2f);
            yield return UI.Line(S.Hans, S.LatinThought);
            yield return UI.Fade(0.85f, 2f);
            GM.SetFlag("ch1.done");
            GM.EndDemo(S.Ending);
        }

        /// Xé gối: mảnh áo vá 1 rơi ra, rồi một khung hồi tưởng (bàn tay đàn bà khâu áo, tiếng hát ru).
        IEnumerator Pillow()
        {
            Destroy(pillow);
            pillow.transform.localScale = Vector3.Scale(pillow.transform.localScale, new Vector3(1, 0.45f, 1));
            yield return Hand(null, new Vector3(0, -0.32f, 0.42f), 0.7f, 0.035f, art?.clothTear);
            yield return UI.Line(S.Hans, S.PillowFeel);
            yield return UI.Line(S.Hans, S.Fragment1);
            GM.Save.AddFragment(1);
            GM.SetFlag("ch1.frag1");
            yield return UI.Fade(1, 0.8f);
            var hum = Hum(Vector3.zero, false);
            yield return UI.Memory(art != null ? art.memoryPatch1 : null, S.Memory1);
            if (hum != null) Destroy(hum.gameObject);
            yield return UI.Fade(0, 1f);
        }

        /// Ăn táo (vi phạm luật 1, bắt buộc): ngọt rồi tanh, tay run, hát ru vọng từ trần, giọng đàn bà sát tai, ngã gục → H1 → trận.
        IEnumerator Apple()
        {
            yield return Hand(Held(PrimitiveType.Sphere, Vector3.one * 0.09f, new Color(0.5f, 0.04f, 0.05f)), new Vector3(0, -0.1f, 0.18f), 0.8f, 0, art?.appleBite);
            yield return UI.Line(S.Hans, S.AppleSweet);
            var hum = Hum(kitchenCeiling.position, true);
            StartCoroutine(Shake(2.5f, 2.5f));
            StartCoroutine(UI.Flash(new Color(0.35f, 0, 0, 0.5f), 2.5f));
            yield return UI.Line(S.Hans, S.AppleBlood);
            if (art != null && art.earWhisper != null) sfx.PlayOneShot(art.earWhisper, 1f);
            yield return new WaitForSeconds(0.5f);
            yield return UI.Line(S.Woman, S.AppleWhisper);
            GM.Save.SetFlag("ch1.broke_r1");
            // Ngã xuống sàn bếp: đầu đổ nghiêng xuống, màn tối.
            var head = cam.parent;
            Vector3 p0 = head.localPosition;
            Quaternion r0 = head.localRotation;
            StartCoroutine(UI.Fade(1, 1.1f));
            for (float t = 0; t < 1; t += Time.deltaTime / 1.1f)
            {
                head.localPosition = Vector3.Lerp(p0, new Vector3(0.2f, 0.25f, 0), t * t);
                head.localRotation = Quaternion.Slerp(r0, Quaternion.Euler(-10, 0, 75), t * t);
                yield return null;
            }
            yield return new WaitForSeconds(0.6f);
            if (hum != null) Destroy(hum.gameObject);
            head.localPosition = p0;
            head.localRotation = r0;
            // H1: hồi tưởng điều khiển được, ngay trước Bàn Mộng.
            yield return ShoeShop.Play(transform, player, cam, art);
            GM.StartMatch(0.2f);
        }

        float mirrorLook;

        /// Luật 2: đứng nhìn gương hành lang quá 5 giây thì gương "nhìn lại" (một lần).
        void WatchMirror()
        {
            if (Has("ch1.broke_r2") || !Has("ch1.intro_done") || running) return;
            var to = mirror.position - cam.position;
            bool looking = to.magnitude < 2.6f && Vector3.Dot(cam.forward, to.normalized) > 0.93f;
            mirrorLook = looking ? mirrorLook + Time.deltaTime : 0;
            if (mirrorLook == 0) return;
            if (mirrorLook > 2.5f && mirrorLook - Time.deltaTime <= 2.5f) UI.Say(S.MirrorStare, 2.4f);
            if (mirrorLook > 5) Run(MirrorScare());
        }

        IEnumerator MirrorScare()
        {
            GM.Save.SetFlag("ch1.broke_r2");
            mirrorFace.SetActive(true);
            if (sting != null) sfx.PlayOneShot(sting, 0.9f);
            StartCoroutine(Shake(0.5f, 5));
            yield return new WaitForSeconds(0.55f);
            mirrorFace.SetActive(false);
            yield return UI.Flash(new Color(0, 0, 0, 1), 0.4f);
            yield return UI.Line(S.Hans, S.MirrorBroke);
            yield return UI.Line(S.Hans, S.MirrorAfter);
        }

        /// Tiếng hát ru: 3D ở một điểm (vọng từ trần) hoặc 2D sát tai.
        AudioSource Hum(Vector3 at, bool spatial)
        {
            if (art == null || art.lullaby == null) return null;
            var a = new GameObject("Lullaby").AddComponent<AudioSource>();
            a.transform.position = at;
            a.clip = art.lullaby;
            a.loop = true;
            a.spatialBlend = spatial ? 1 : 0;
            a.minDistance = 2;
            a.volume = spatial ? 1 : 0.6f;
            a.Play();
            return a;
        }

        // ───────────── Helper ─────────────

        Walker Walk => desmond.GetComponent<Walker>();

        /// Vật cầm trên tay viewmodel (táo, cốc thuốc).
        GameObject Held(PrimitiveType shape, Vector3 scale, Color c)
        {
            var go = Placeholder.Shape(shape, "Held", wrist.transform, new Vector3(0, 0.05f, 0.13f), scale, c);
            go.transform.localScale = scale;
            return go;
        }

        /// Tay Nhân đưa lên trước mặt (tới `to`, local camera), giữ `hold` giây (rung ngang `shake` = xé), rồi hạ xuống.
        /// Dây đồng hồ chỉ có sau khi tỉnh dậy ở bếp (đồng hồ của Lộc).
        IEnumerator Hand(GameObject held, Vector3 to, float hold, float shake, AudioClip clip = null)
        {
            var w = wrist.transform;
            bool watch = Has("ch1.woke");
            foreach (Transform c in w) if (c.name == "Strap" || c.name == "Face" || c.name.StartsWith("Stitch")) c.gameObject.SetActive(watch);
            var low = new Vector3(-0.05f, -0.75f, 0.45f);
            wrist.SetActive(true);
            yield return Slide(w, low, to, 0.45f);
            if (clip != null) sfx.PlayOneShot(clip, 1f);
            for (float k = 0; k < hold; k += Time.deltaTime)
            {
                w.localPosition = to + new Vector3(Mathf.Sin(k * 40) * shake, held != null ? -Mathf.Abs(Mathf.Sin(k * 6)) * 0.02f : 0, 0);
                yield return null;
            }
            if (held != null) Destroy(held);
            yield return Slide(w, to, low, 0.35f);
            wrist.SetActive(false);
            foreach (Transform c in w) c.gameObject.SetActive(true);
        }

        void Place(Vector3 at)
        {
            desmond.SetActive(true);
            desmond.transform.position = at;
        }

        void Place(Transform spot)
        {
            desmond.SetActive(true);
            desmond.transform.SetPositionAndRotation(spot.position, spot.rotation);
            var look = player.position - spot.position;
            look.y = 0;
            if (look.sqrMagnitude > 0.01f) desmond.transform.rotation = Quaternion.LookRotation(look);
        }

        void Teleport(Transform spot)
        {
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.SetPositionAndRotation(spot.position, spot.rotation);
            cc.enabled = true;
        }

        static IEnumerator Slide(Transform t, Vector3 from, Vector3 to, float seconds)
        {
            for (float k = 0; k < 1; k += Time.deltaTime / seconds)
            {
                t.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, k));
                yield return null;
            }
            t.localPosition = to;
        }

        IEnumerator Shake(float seconds, float degrees)
        {
            for (float k = 0; k < seconds; k += Time.deltaTime)
            {
                float a = degrees * (1 - k / seconds);
                cam.localRotation = Quaternion.Euler(Random.Range(-a, a), Random.Range(-a, a), 0);
                yield return null;
            }
            cam.localRotation = Quaternion.identity;
        }
    }
}
