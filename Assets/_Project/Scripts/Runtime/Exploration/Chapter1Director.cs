using System.Collections;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// Chương 1 theo Cốt truyện V4.1. Đọc flag khi Mansion load và chạy cảnh phù hợp:
    /// mở đầu (ông Đức) → sáng hôm sau, tự khám phá (3 điều nội quy có hậu quả) → Lộc gọi từ phòng khóa
    /// → hộp giày (H1 + bậc thềm) → gõ ba tiếng, gặp Lộc → trận Bàn Mộng → tỉnh trong phòng Lộc, chỉ đỏ
    /// → xé gối phòng khám, mảnh khăn cũ → hết chương.
    public class Chapter1Director : MonoBehaviour
    {
        public GameObject desmond, wrist, loc, mirrorFace;
        public Door lokDoor;
        public StoryInteractable pillow, shoebox, chest;
        public Transform player, cam, desmondIntro, mirror, atticCord, bedSpot;
        public AudioSource sfx;
        public AudioClip sting;
        public MansionArt art;

        bool running, stretch;
        float mirrorLook;
        AudioClip knock;
        // Ô cửa phòng khám (tường Nam, ra hành lang sau), cũng là chỗ phát tiếng gõ khi hành lang kéo dài.
        static readonly Vector3 RoomDoor = new Vector3(-7, 0, 3);
        static readonly Vector3 LokDoorPos = new Vector3(-11, 3.4f, 3), ChapelWall = new Vector3(-11, 1.6f, 1.1f);
        static GameManager GM => GameManager.Instance;
        static bool Has(string f) => GM.Save.HasFlag(f);
        static GameUI UI => GameUI.I;
        static bool InUpperHall(Vector3 p) => p.y > 2.5f && p.z > 1 && p.z < 3 && p.x > -13 && p.x < 13;
        /// Đứng ngay dưới dây kéo gác xép (không tính lúc đứng trước cửa phòng Lộc, cách 1.2 m).
        bool UnderAttic(Vector3 p) { var d = p - atticCord.position; d.y = 0; return p.y > 2.5f && d.magnitude < 0.8f; }
        static bool InLocRoom(Vector3 p) => p.y > 2.5f && p.z > 3.4f && p.x > -13 && p.x < -9;

        void Start()
        {
            knock = KnockClip();
            wrist.SetActive(false);
            desmond.SetActive(false);
            mirrorFace.SetActive(false);
            loc.SetActive(Has("ch1.door_loc_open") && !Has("ch1.match1_done"));
            // Chưa tới cuối chương thì chỉ một câu cảm nhận, không khóa người chơi.
            pillow.used += () => { if (Has("ch1.woke")) Run(Pillow()); else UI.Say(S.PillowFeel, 2.5f); };
            shoebox.used += () => Run(Shoebox());
            chest.used += () => Run(OpenChest());
            lokDoor.lockedUse = LokDoorLocked;
            var scares = GetComponent<ScareDirector>();
            if (scares != null) scares.wallVoice = () => RunFree(WallVoice());
            if (Has("ch1.frag1")) Flatten();
            if (!Has("ch1.intro_done")) Run(Intro());
            else if (Has("ch1.match1_done") && !Has("ch1.woke")) Run(WakeUp());
        }

        void Update()
        {
            if (running || GM == null || GM.Busy) return;
            var p = player.position;
            bool morning = Has("ch1.intro_done") && !Has("ch1.match1_done");
            if (morning && !Has("ch1.heard_loc") && InUpperHall(p)) Run(LocCalls());
            else if (morning && Has("ch1.door_loc_open") && !Has("ch1.met_loc") && InLocRoom(p)) Run(MeetLoc());
            else if (stretch) StretchHall(p);
            else if (ScareDirector.LightsOut && !Has("ch1.broke_r3") && UnderAttic(p)) Run(Attic());
            else WatchMirror();
        }

        void Run(IEnumerator scene) => StartCoroutine(Wrap(scene));

        /// Cảnh không khóa người chơi (thoại Say, vẫn đi lại được); cảnh tự khóa/mở khóa khi cần.
        void RunFree(IEnumerator scene) => StartCoroutine(scene);

        IEnumerator Wrap(IEnumerator scene)
        {
            running = true;
            GM.Lock(true);
            yield return scene;
            GM.Lock(false);
            running = false;
        }

        // ───────────── Mở đầu ─────────────

        IEnumerator Intro()
        {
            // Nhân nằm ngửa trên giường, đầu trên gối, nhìn trần nhà (đầu giường phía Bắc nên "trên" của khung hình là hướng Bắc).
            cam.position = new Vector3(-8.2f, 0.72f, 7.75f);
            cam.rotation = Quaternion.LookRotation(new Vector3(0.08f, 1f, -0.4f), Vector3.forward);
            yield return new WaitForSeconds(0.8f);
            yield return UI.Line(S.Hans, S.WakeHurt);
            // Tiếng bước từ cửa phòng; ông Đức đi dọc mép giường bên phải, dừng cạnh đầu giường, cúi nhìn Nhân.
            Place(RoomDoor + new Vector3(0, 0, 0.4f));
            var track = StartCoroutine(TrackHead(desmond.transform));
            yield return Walk.WalkTo(new Vector3(-7.1f, 0, 5.4f));
            yield return Walk.WalkTo(desmondIntro.position);
            yield return Walk.Face(cam.position);
            yield return UI.Line(S.Desmond, S.DesmondHello);
            int pick = 0;
            yield return UI.Choose(S.IntroChoices, i => pick = i);
            GM.Save.SetFlag(pick == 0 ? "ch1.asked_friends" : "ch1.asked_wounds");
            yield return UI.Line(S.Desmond, S.IntroAnswers[pick]);
            yield return UI.Line(S.Desmond, S.DesmondStay);
            StartCoroutine(Walk.WalkTo(RoomDoor + new Vector3(0, 0, 0.2f)));
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 2.2f);
            yield return UI.Fade(1, 1.2f);
            StopCoroutine(track);
            desmond.SetActive(false);
            // Sáng hôm sau: đã ngồi dậy, đứng cạnh giường, nhìn về phía bàn viết.
            cam.localPosition = Vector3.zero;
            cam.localRotation = Quaternion.identity;
            Teleport(bedSpot.position, 45);
            yield return UI.TitleCard(S.NextMorning);
            GM.SetFlag("ch1.intro_done");
            GM.Checkpoint("morning");
            yield return UI.Fade(0, 1.2f);
            UI.Say(S.Morning, 5);
        }

        // ───────────── Luật 1: giọng gọi tên trong tường ─────────────

        IEnumerator WallVoice()
        {
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.2f);
            if (art != null && art.wallWhisper != null) AudioSource.PlayClipAtPoint(art.wallWhisper, ChapelWall, 1f);
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.6f);
            // Không khóa người chơi: giọng gọi hiện lên, muốn đáp thì bấm vào bức tường; bỏ đi hoặc im lặng thì thôi.
            ScareDirector.Hold = true;
            UI.Say($"<color=#9E1A1A>{S.WallVoice}</color>   {S.WallCall}", 3.5f);
            bool answered = false;
            var spot = new GameObject("WallAnswer");
            spot.transform.position = new Vector3(-11, 1.5f, 0.74f);
            spot.AddComponent<BoxCollider>().size = new Vector3(2.4f, 1.6f, 0.08f);
            var answer = spot.AddComponent<StoryInteractable>();
            answer.prompt = "Đáp lại";
            answer.used += () => answered = true;
            for (float t = 0; t < 10 && !answered; t += Time.deltaTime)
            {
                var d = player.position - ChapelWall;
                d.y = 0;
                if (d.magnitude > 6) break;
                yield return null;
            }
            Destroy(spot);
            if (!answered) { UI.Say(S.WallSilent, 3); ScareDirector.Hold = false; yield break; }
            // Đáp lại: hành lang sau kéo dài, chỉ thoát khi đi theo ba tiếng gõ (vọng từ cửa phòng khám).
            UI.Say(S.WallChoices[0], 2.5f);
            GM.Lock(true);   // khóa trước khi đặt flag để test/cảnh khác không thấy flag mà GM còn rảnh
            GM.Save.SetFlag("ch1.broke_r1");
            if (sting != null) sfx.PlayOneShot(sting, 0.7f);
            yield return UI.Fade(1, 0.5f);
            Teleport(new Vector3(-3, 0, 2), 90);
            stretch = true;
            yield return UI.Fade(0, 0.8f);
            GM.Lock(false);
            UI.Say(S.HallLong, 3.5f);
            StartCoroutine(KnockLoop());
        }

        /// Hành lang không có thật: đi về phía Đông thì vòng lại từ đầu, rẽ ra cửa nào cũng bị đẩy về giữa hành lang.
        void StretchHall(Vector3 p)
        {
            if (Vector3.Distance(new Vector3(p.x, 0, p.z), RoomDoor) < 1.3f) { Run(StretchEnd()); return; }
            if (p.x > 6.3f) Teleport(new Vector3(p.x - 12, 0, p.z), player.eulerAngles.y);
            else if (p.y > 1.5f || p.z < 1.1f || p.z > 2.95f && Mathf.Abs(p.x - RoomDoor.x) > 0.6f)
            {
                StartCoroutine(UI.Flash(Color.black, 0.25f));
                Teleport(new Vector3(Mathf.Clamp(p.x, -8.5f, 6), 0, 2), player.eulerAngles.y);
            }
        }

        IEnumerator KnockLoop()
        {
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 3);
            bool said = false;
            while (stretch)
            {
                yield return Knock(RoomDoor + new Vector3(0, 1.2f, 0.1f), 1f);
                if (!said) { UI.Say(S.HallKnock, 3.5f); said = true; }
                yield return new WaitForSeconds(5);
            }
        }

        IEnumerator StretchEnd()
        {
            stretch = false;
            ScareDirector.Hold = false;
            yield return UI.Flash(new Color(0, 0, 0, 1), 0.4f);
            UI.Say(S.HallBack, 3);
        }

        // ───────────── Luật 2: cái tiểu sành trong gương ─────────────

        /// Vào phòng tắm, đứng gần và nhìn gương liên tục 0.8 s: Nhân bị kéo tới sát gương, con bé hiện sau lưng (chỉ thấy trong gương), rồi tiểu sành hiện đúng chỗ nó đứng.
        void WatchMirror()
        {
            var p = player.position;
            bool inBath = p.y > 2.5f && p.x > 4 && p.x < 13 && p.z > -3 && p.z < 1;
            if (Has("ch1.mirror_chest") || !Has("ch1.intro_done") || !inBath) { mirrorLook = 0; return; }
            var to = mirror.position - cam.position;
            bool looking = to.magnitude < 3.5f && Vector3.Dot(cam.forward, to.normalized) > 0.85f;
            mirrorLook = looking ? mirrorLook + Time.deltaTime : 0;
            if (mirrorLook > 0.8f && ScareDirector.Ready()) { mirrorLook = 0; ScareDirector.Mark(); Run(MirrorScare()); }
        }

        IEnumerator MirrorScare()
        {
            var fpc = FirstPersonController.I;
            float fast = GameUI.AutoAdvance ? 0.2f : 1f;   // test tự chạy thì rút ngắn các nhịp chờ
            try
            {
                var stand = new Vector3(mirror.position.x, player.position.y, mirror.position.z + 0.78f);
                if (fpc != null) yield return fpc.MoveTo(stand, mirror.position, 1.1f);
                UI.Say(S.MirrorStare, 2.4f);
                yield return new WaitForSeconds(1.6f * fast);
                // Con bé tiến lại sau lưng Nhân, chỉ lộ ra trong gương (layer riêng).
                var g = mirrorFace.transform;
                var end = g.position;
                var start = new Vector3(end.x, end.y, -0.5f);
                g.position = start;
                mirrorFace.SetActive(true);
                for (float k = 0; k < 1; k += Time.deltaTime / (1.2f * fast))
                {
                    g.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0, 1, k));
                    yield return null;
                }
                g.position = end;
                if (fpc != null) fpc.Release();   // Shake ghi thẳng vào camera
                if (sting != null) sfx.PlayOneShot(sting, 0.9f);
                yield return Shake(0.5f * fast, 5);
                // Quay phắt lại nhìn sau lưng; đúng lúc đang quay thì con bé biến mất và tiểu sành hiện ra chỗ nó đứng.
                Coroutine turn = fpc != null ? StartCoroutine(fpc.LookAt(new Vector3(end.x, cam.position.y, end.z), 0.5f)) : null;
                yield return new WaitForSeconds(0.2f);
                mirrorFace.SetActive(false);
                GM.SetFlag("ch1.mirror_chest");   // tiểu sành hiện ra (FlagGatedObject)
                if (turn != null) yield return turn;
                yield return UI.Line(S.Hans, S.MirrorChest);
            }
            finally
            {
                mirrorFace.SetActive(false);
                if (fpc != null) fpc.Release();
            }
        }

        IEnumerator OpenChest()
        {
            GM.Save.SetFlag("ch1.broke_r2");
            if (sting != null) sfx.PlayOneShot(sting, 1f);
            StartCoroutine(Shake(0.4f, 4));
            yield return UI.Fade(1, 0.35f);
            GM.SetFlag("ch1.chest_opened");
            Teleport(bedSpot.position, bedSpot.eulerAngles.y);
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.5f);
            yield return UI.Fade(0, 1.2f);
            UI.Say(S.ChestWake, 3.5f);   // câu cuối nói sau khi mở khóa, đi lại được ngay
        }

        // ───────────── Luật 3: tiếng hát ru trên gác xép khi đèn tắt ─────────────

        IEnumerator Attic()
        {
            GM.Save.SetFlag("ch1.broke_r3");
            yield return UI.Fade(1, 0.8f);
            yield return UI.Memory(art != null ? art.memoryPatch1 : null, S.AtticMemory);
            yield return UI.Fade(0, 1f);
            UI.Say(S.AtticAfter, 3.5f);
        }

        // ───────────── Lộc ─────────────

        IEnumerator LocCalls()
        {
            GM.SetFlag("ch1.heard_loc");   // hộp giày hiện ra (FlagGatedObject)
            var fpc = FirstPersonController.I;
            var door = LokDoorPos + Vector3.up * 1.3f;
            try
            {
                // Nghe tiếng đập thì quay lại nhìn cửa; câu đầu của Lộc kèm cửa rung.
                if (fpc != null) yield return fpc.LookAt(door, 0.7f);
                yield return Knock(LokDoorPos + new Vector3(0, 1.2f, 0.2f), 0.8f, 2);
                for (int i = 0; i < S.LocCall.Length; i++)
                {
                    bool isLoc = i % 2 == 0;
                    if (isLoc) lokDoor.Shake();
                    yield return UI.Line(isLoc ? S.Loc : S.Hans, S.LocCall[i]);
                    // Đứng quá gần thì lùi nhẹ ra, vẫn quay mặt về cửa.
                    if (i == 0 && fpc != null && player.position.x > -9.6f)
                        yield return fpc.MoveTo(new Vector3(Mathf.Max(player.position.x - 2.5f, -9.6f), player.position.y, 2), door, 1.4f, 3f);
                }
            }
            finally { if (fpc != null) fpc.Release(); }
        }

        /// Cửa phòng Lộc còn khóa: có hộp giày thì gõ ba tiếng; đã nghe Lộc gọi thì nói qua cửa; chưa thì rung cạch như thường.
        bool LokDoorLocked()
        {
            if (running || talking) return true;
            if (Has("ch1.shoebox"))
            {
                // B1 (tắt đèn, hát ru) phải chạy trước khi cửa mở; chờ không khóa GM vì B1 đợi GM rảnh.
                var scares = ScareDirector.I;
                if (scares != null && !scares.BigFinished) { if (!waitingBig) StartCoroutine(BigThenKnock(scares)); return true; }
                // Mất điện: ông Đức đang đi tuần gần đây thì chưa dám gõ.
                if (Patrol.I != null && Patrol.I.Near(6)) { UI.Say(S.PatrolNear, 2.5f); return true; }
                Run(KnockDoor());
                return true;
            }
            if (Has("ch1.heard_loc")) { RunFree(TalkThroughDoor()); return true; }
            return false;
        }

        bool waitingBig, talking;
        IEnumerator BigThenKnock(ScareDirector scares)
        {
            waitingBig = true;
            scares.RunBigNow();
            while (!scares.BigFinished) yield return null;
            waitingBig = false;
            // Sau cú tắt đèn không tự gõ: ông Đức bắt đầu đi tuần, người chơi tự chọn lúc gõ.
        }

        IEnumerator TalkThroughDoor()
        {
            talking = true;   // RunFree không đặt `running`, nên chặn bấm lặp bằng cờ riêng
            UI.Say(S.LocDoorLocked, 2.5f);
            yield return new WaitForSeconds(2.6f);
            lokDoor.Shake();
            UI.Say(S.LocDoorWait, 3);
            yield return new WaitForSeconds(3);
            talking = false;
        }

        IEnumerator Shoebox()
        {
            yield return UI.Line(S.Hans, S.Shoebox);
            yield return UI.Fade(1, 1f);
            yield return ShoeShop.Play(transform, player, cam, art);
            yield return UI.Memory(art != null ? art.porchMemory : null, S.Porch);
            yield return UI.Fade(0, 1.2f);
            GM.SetFlag("ch1.shoebox");
            GM.Checkpoint("shoebox");
            ScareDirector.I?.AfterShoebox();
        }

        IEnumerator KnockDoor()
        {
            var fpc = FirstPersonController.I;
            yield return UI.Line(S.Hans, S.Knock);
            try
            {
                // Gõ cửa thì phải đang quay mặt vào cửa.
                if (fpc != null) yield return fpc.LookAt(LokDoorPos + Vector3.up * 1.3f, 0.6f);
                yield return Knock(LokDoorPos + new Vector3(0, 1.2f, -0.1f), 1f);
                if (PatrolClose()) { yield return UI.Line(S.Hans, S.KnockStop); yield break; }
                yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.4f);
                if (PatrolClose()) { yield return UI.Line(S.Hans, S.KnockStop); yield break; }
                yield return Knock(LokDoorPos + new Vector3(0, 1.2f, 0.3f), 0.7f);
                yield return UI.Line(null, S.KnockBack);
            }
            finally { if (fpc != null) fpc.Release(); }
            GM.SetFlag("ch1.door_loc_open");
            lokDoor.SetOpen(true, instant: false);
            loc.SetActive(true);
            GM.Checkpoint("lokdoor");
        }

        static bool PatrolClose() => Patrol.I != null && Patrol.I.Near(6);

        /// Lộc đứng quay lưng bên cửa sổ; quay lại khi Nhân bước vào. Nói xong thì Nhân gục xuống → Bàn Mộng.
        IEnumerator MeetLoc()
        {
            GM.Save.SetFlag("ch1.met_loc");
            var lt = loc.transform;
            var look = player.position - lt.position;
            look.y = 0;
            Quaternion r0 = lt.rotation, r1 = Quaternion.LookRotation(look);
            var fpc = FirstPersonController.I;
            var locHead = lt.position + Vector3.up * 1.6f;
            if (fpc != null) StartCoroutine(fpc.LookAt(locHead, 1.2f));   // nhìn Lộc trong lúc ông quay lại
            for (float k = 0; k < 1; k += Time.deltaTime / 0.9f)
            {
                lt.rotation = Quaternion.Slerp(r0, r1, Mathf.SmoothStep(0, 1, k));
                yield return null;
            }
            // Đứng xa quá thì bước lại gần, cách Lộc 1.3 m.
            if (fpc != null && look.magnitude > 1.8f)
                yield return fpc.MoveTo(new Vector3(lt.position.x, player.position.y, lt.position.z) + look.normalized * 1.3f, locHead);
            yield return UI.Line(S.Hans, S.LocAlive);
            yield return UI.Line(S.Loc, S.LocWhat);
            yield return UI.Line(S.Hans, S.LocShoes);
            yield return UI.Line(S.Loc, S.LocDrive);
            yield return UI.Line(S.Loc, S.LocForget);
            yield return UI.Choose(S.LocChoices, i => GM.Save.SetFlag(i == 0 ? "ch1.loc_comfort" : "ch1.loc_asked_cold"));
            yield return UI.Line(S.Loc, S.LocCold);
            if (fpc != null) fpc.Release();   // Collapse ghi thẳng vào head
            if (sting != null) sfx.PlayOneShot(sting, 0.6f);
            StartCoroutine(UI.Flash(new Color(0.3f, 0, 0, 0.5f), 1.5f));
            yield return Collapse();
            GM.StartMatch(0.2f);
        }

        /// Sau trận: tỉnh dậy trên sàn phòng Lộc. Lộc đã bị kéo vào phòng ký ức; cổ tay có sợi chỉ đỏ.
        IEnumerator WakeUp()
        {
            yield return new WaitForSeconds(0.8f);
            yield return UI.Line(S.Hans, S.WokeLocRoom);
            wrist.SetActive(true);
            ShowThread(true);
            yield return Slide(wrist.transform, new Vector3(-0.05f, -0.75f, 0.45f), new Vector3(-0.05f, -0.16f, 0.42f), 0.7f);
            yield return UI.Line(S.Hans, S.RedThread);
            // Kết quả trận: giành lại "bàn tay" thì tay còn ấm (chỉ lỏng); thua thì lạnh ngắt (chỉ thắt chặt).
            bool won = Has("ch1.won_hand");
            if (won || Has("ch1.lost_hand")) yield return UI.Line(S.Hans, won ? S.HandWarm : S.HandCold);
            yield return Slide(wrist.transform, wrist.transform.localPosition, new Vector3(-0.05f, -0.75f, 0.45f), 0.5f);
            wrist.SetActive(false);
            if (won)
            {
                yield return UI.Fade(1, 0.8f);
                yield return UI.Memory(art != null ? art.porchMemory : null, S.HandMemory);
                yield return UI.Fade(0, 1f);
            }
            yield return UI.Line(S.Hans, S.LocGone);
            GM.SetFlag("ch1.woke");
            GM.Checkpoint("after_match");
        }

        // ───────────── Cái gối: mảnh khăn cũ, hết chương ─────────────

        IEnumerator Pillow()
        {
            Flatten();
            yield return Hand(null, new Vector3(0, -0.32f, 0.42f), 0.7f, 0.035f, art?.clothTear);
            yield return UI.Line(S.Hans, S.Fragment1);
            GM.Save.AddFragment(1);
            GM.SetFlag("ch1.frag1");
            yield return UI.Line(S.Hans, S.Fragment1After);
            yield return UI.Fade(0.85f, 2f);
            GM.SetFlag("ch1.done");
            GM.EndDemo(S.EndingFor(GM.Save));
        }

        void Flatten()
        {
            if (pillow == null) return;
            pillow.transform.localScale = Vector3.Scale(pillow.transform.localScale, new Vector3(1, 0.45f, 1));
            Destroy(pillow);
        }

        // ───────────── Helper ─────────────

        Walker Walk => desmond.GetComponent<Walker>();

        /// Ngã gục: đầu đổ nghiêng xuống sàn, màn tối.
        IEnumerator Collapse()
        {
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
            head.localPosition = p0;
            head.localRotation = r0;
        }

        /// Ba tiếng gõ (hoặc `count`) phát 3D tại `at`.
        IEnumerator Knock(Vector3 at, float volume, int count = 3)
        {
            for (int i = 0; i < count; i++)
            {
                AudioSource.PlayClipAtPoint(knock, at, volume);
                yield return new WaitForSeconds(0.42f);
            }
        }

        /// Tiếng gõ gỗ tổng hợp: nhịp trầm tắt nhanh + chút tiếng lách cách.
        static AudioClip KnockClip()
        {
            const int rate = 44100, n = rate / 6;
            var d = new float[n];
            var rng = new System.Random(7);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                d[i] = (Mathf.Sin(2 * Mathf.PI * 95 * t) * 0.8f + Mathf.Sin(2 * Mathf.PI * 210 * t) * 0.35f) * Mathf.Exp(-t * 38)
                       + ((float)rng.NextDouble() * 2 - 1) * 0.5f * Mathf.Exp(-t * 160);
            }
            var c = AudioClip.Create("Knock", n, 1, rate, false);
            c.SetData(d, 0);
            return c;
        }

        readonly System.Collections.Generic.Dictionary<Transform, Vector3> threadRest = new System.Collections.Generic.Dictionary<Transform, Vector3>();

        void ShowThread(bool on)
        {
            bool won = Has("ch1.won_hand"), lost = Has("ch1.lost_hand");
            foreach (Transform c in wrist.transform)
            {
                if (c.name != "Thread") continue;
                c.gameObject.SetActive(on);
                if (!threadRest.ContainsKey(c)) threadRest[c] = c.localPosition;
                var rest = threadRest[c];
                // Thắng: vòng chỉ lỏng, xệ xuống cổ tay. Thua: thắt sát da, đỏ thẫm.
                c.localPosition = won ? rest * 1.12f + new Vector3(0, -0.006f, 0) : lost ? rest * 0.97f : rest;
                Placeholder.SetColor(c.gameObject, won ? new Color(0.72f, 0.1f, 0.1f) : lost ? new Color(0.3f, 0.01f, 0.02f) : new Color(0.6f, 0.03f, 0.04f));
            }
        }

        /// Tay Nhân đưa lên trước mặt (tới `to`, local camera), giữ `hold` giây (rung ngang `shake` = xé), rồi hạ xuống.
        IEnumerator Hand(GameObject held, Vector3 to, float hold, float shake, AudioClip clip = null)
        {
            var w = wrist.transform;
            ShowThread(Has("ch1.match1_done"));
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
        }

        /// Nằm trên giường quay đầu theo ông Đức: camera xoay dần về phía đầu ông ta, khung hình dựng thẳng lại.
        IEnumerator TrackHead(Transform who)
        {
            while (true)
            {
                var to = Quaternion.LookRotation(who.position + Vector3.up * 1.6f - cam.position, Vector3.up);
                cam.rotation = Quaternion.Slerp(cam.rotation, to, Time.deltaTime * 2.2f);
                yield return null;
            }
        }

        void Place(Vector3 at)
        {
            desmond.SetActive(true);
            desmond.transform.position = at;
        }

        void Teleport(Vector3 pos, float yaw)
        {
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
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
