using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Rejection.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rejection.Tests
{
    /// Boot → Chơi mới → Mansion: 5 cửa khóa, nhặt lá test thì vào deck và nằm trong save; vào lại thì lá không hiện nữa.
    public class MansionPlayTests
    {
        string dir;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "rejection_play_" + System.Guid.NewGuid().ToString("N"));
            GameManager.SavePathOverride = Path.Combine(dir, "save.json");
            GameUI.AutoAdvance = true;
        }

        [TearDown]
        public void TearDown()
        {
            GameManager.SavePathOverride = null;
            GameUI.AutoAdvance = false;
            Time.timeScale = 1;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        static IEnumerator WaitMansion(GameManager gm)
        {
            float timeout = Time.realtimeSinceStartup + 20f;
            while (gm.Busy || !gm.InMansion || Object.FindAnyObjectByType<PlayerInteractor>() == null)
            {
                Assert.Less(Time.realtimeSinceStartup, timeout, "Mansion không load xong");
                yield return null;
            }
        }

        /// Có REJECTION_SCREENSHOT thì chụp vài góc để soát bố cục (đặt camera thẳng, không đi bộ).
        static void Shots()
        {
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            var start = (player.position, player.rotation);
            DreamTablePlayTests.Capture("_room");
            GameObject.Find("Door_Lok")?.GetComponentInChildren<Door>()?.SetOpen(true, true, false);
            var fridge = GameObject.Find("Fridge");
            Assert.IsNotNull(fridge, "thiếu tủ lạnh");
            var fr = fridge.GetComponentInChildren<Renderer>();
            Debug.Log($"[Shots] fridge renderer={fr?.GetType().Name} mats={fr?.sharedMaterials.Length} bounds={fr?.bounds}");
            // REJECTION_SHOT_LIGHT: đèn soi theo camera để nhìn rõ hình khối khi soát model (không phải ánh sáng thật của game).
            if (System.Environment.GetEnvironmentVariable("REJECTION_SHOT_LIGHT") != null)
            {
                var l = new GameObject("ShotLight").AddComponent<Light>();
                l.type = LightType.Point; l.range = 9; l.intensity = 4;
                l.transform.SetParent(Camera.main.transform, false);
            }
            foreach (var (name, pos, yaw) in new[] { ("_hall", new Vector3(-8.5f, 0, 2), 90f), ("_living", new Vector3(-6, 0, -6), -36f),
                         ("_kitchen", new Vector3(8.6f, 0, 6.6f), 125f), ("_bed", new Vector3(-6.0f, 0, 5.6f), 300f),
                         ("_foyer", new Vector3(0, 0, -8.5f), 0f), ("_balcony", new Vector3(-3.2f, 3.4f, -8.3f), 35f),
                         ("_corridor", new Vector3(6, 3.4f, 2), -90f), ("_backstair", new Vector3(6.2f, 0, 2.2f), 0f),
                         ("_desk", new Vector3(-4.7f, 0, 7.0f), 0f), ("_bath", new Vector3(10, 3.4f, 0.4f), 160f), ("_stove", new Vector3(10.5f, 0, 6.2f), 20f), ("_painting", new Vector3(-11.3f, 0, -4), -90f), ("_clinic", new Vector3(-6.2f, 0, 5.0f), 300f), ("_lokdoor", new Vector3(-7.5f, 3.4f, 2), -100f), ("_locroom", new Vector3(-10.0f, 3.4f, 4.2f), -40f), ("_shoebox", new Vector3(1.6f, 0, -7.2f), 180f), ("_landing", new Vector3(0, 1.7f, -1.2f), 0f),
                         ("_stairsW", new Vector3(-3.3f, 0, -3), 90f), ("_stairsN", new Vector3(-3.25f, 0, 3), 180f), ("_stairsE", new Vector3(3.3f, 0, -4), -90f),
                         ("_mirrorDoor", new Vector3(8.5f, 3.4f, 0.8f), 180f), ("_hallpic", new Vector3(-10, 3.4f, 2.6f), 180f), ("_balcony2", new Vector3(-3.2f, 3.4f, -2), 0f) })
            {
                player.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
                DreamTablePlayTests.Capture(name);
            }
            player.SetPositionAndRotation(start.position, start.rotation);
            cc.enabled = true;
        }

        /// Đi bộ bằng CharacterController qua các điểm (bỏ qua y): leo được dốc thì tới nơi.
        static IEnumerator Walk(CharacterController cc, params Vector2[] pts)
        {
            foreach (var p in pts)
            {
                float timeout = Time.realtimeSinceStartup + 15f;
                while (true)
                {
                    var d = new Vector3(p.x, 0, p.y) - cc.transform.position;
                    d.y = 0;
                    if (d.magnitude < 0.15f) break;
                    Assert.Less(Time.realtimeSinceStartup, timeout, $"kẹt khi đi tới {p}, đang ở {cc.transform.position}");
                    cc.Move(Vector3.ClampMagnitude(d, 2.4f * Time.deltaTime) + Vector3.down * 0.02f);
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator Stairs_MainUpToBalcony_BackStairDownToHall()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            gm.NewGame();
            yield return WaitMansion(gm);
            yield return Until(() => gm.Save.HasFlag("ch1.intro_done") && !gm.Busy, 30, "intro không xong");
            var cc = Object.FindAnyObjectByType<FirstPersonController>().GetComponent<CharacterController>();
            cc.enabled = false;
            cc.transform.position = new Vector3(1.55f, 0.05f, -8);
            cc.enabled = true;
            yield return null;
            // Cầu thang lớn: vế Đông lên Bắc, chiếu nghỉ, vế Tây về Nam, ban công Tây, ra hành lang 5 cửa.
            yield return Walk(cc, new Vector2(1.55f, -2.0f), new Vector2(0, -0.4f), new Vector2(-1.55f, -1.9f), new Vector2(-1.55f, -8.0f),
                new Vector2(-3.25f, -8.2f), new Vector2(-3.25f, 2));
            Assert.AreEqual(3.4f, cc.transform.position.y, 0.15f, "không lên tới tầng 2");
            // Cầu thang hậu xuống: bục, vế Tây xuống Bắc, chiếu nghỉ, vế Đông về Nam, ra hành lang sau.
            yield return Walk(cc, new Vector2(4.75f, 2), new Vector2(4.75f, 3.3f), new Vector2(4.75f, 7.9f), new Vector2(6.25f, 8.3f),
                new Vector2(6.25f, 3.3f), new Vector2(6.25f, 2));
            Assert.AreEqual(0, cc.transform.position.y, 0.15f, "không xuống được tầng 1");
        }

        [UnityTest]
        public IEnumerator NewGame_PickupTestCard_PersistsAcrossContinue()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            Assert.IsNotNull(gm, "Boot thiếu GameManager");
            gm.NewGame();
            yield return WaitMansion(gm);

            Shots();
            var doors = Object.FindObjectsByType<Door>(FindObjectsSortMode.None);
            Assert.AreEqual(9, doors.Length);
            Assert.IsTrue(doors.All(d => !d.Unlocked), "đầu Ch1 mọi cửa có cánh phải khóa");

            int deckBefore = gm.Save.deck.Count;
            var pick = Object.FindAnyObjectByType<CardPickup>();
            pick.Interact();
            Assert.AreEqual(deckBefore + 1, gm.Save.deck.Count);
            var saved = SaveSystem.Read(GameManager.SavePath);
            CollectionAssert.Contains(saved.pickedCardIds, pick.pickupId);
            Assert.AreEqual("living", saved.checkpoint);

            // Vào lại như Continue: lá đã nhặt không xuất hiện lại.
            SceneManager.LoadScene("Boot");
            yield return null;
            gm = GameManager.Instance;
            gm.Continue();
            yield return WaitMansion(gm);
            Assert.IsNull(Object.FindAnyObjectByType<CardPickup>(), "lá đã nhặt vẫn hiện sau Continue");
            Assert.AreEqual(deckBefore + 1, gm.Save.deck.Count);
        }

        static IEnumerator Until(System.Func<bool> cond, float seconds, string what)
        {
            float timeout = Time.realtimeSinceStartup + seconds;
            while (!cond())
            {
                Assert.Less(Time.realtimeSinceStartup, timeout, what);
                yield return null;
            }
        }

        static void Put(Transform player, Vector3 pos)
        {
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.position = pos;
            cc.enabled = true;
        }

        /// Chương 1 theo V4.1: mở đầu → luật 1 (đáp giọng trong tường, hành lang kéo dài, đi theo tiếng gõ) → luật 2 (tiểu sành trong gương)
        /// → Lộc gọi → hộp giày (H1 + bậc thềm) → gõ cửa → gặp Lộc → trận (tự đánh) → tỉnh trong phòng Lộc → xé gối → hết chương.
        /// Rồi Continue ở checkpoint sau trận: Lộc đã biến mất, đôi giày còn lại.
        [UnityTest]
        public IEnumerator Chapter1_PlaysFromIntroToChapterEnd_AndContinuesAfterMatch()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            gm.NewGame();
            yield return WaitMansion(gm);
            Assert.IsTrue(gm.Save.HasFlag("ch1.intro_done"));
            Assert.AreEqual("morning", SaveSystem.Read(GameManager.SavePath).checkpoint);
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;

            // Đèn pin trên bàn cạnh tờ nội quy: nhặt thì bật, pin tụt khi sáng; nhặt pin thì nạp thêm.
            var torch = Object.FindAnyObjectByType<Flashlight>();
            Assert.IsFalse(torch.spot.enabled, "chưa nhặt thì chưa có đèn");
            GameObject.Find("FlashlightPickup").GetComponent<StoryInteractable>().Interact();
            yield return null;
            yield return null;
            Assert.IsTrue(gm.Save.HasFlag(Flashlight.Flag) && torch.spot.enabled, "nhặt đèn pin thì đèn phải sáng");
            float before = gm.Save.battery;
            yield return new WaitForSeconds(0.5f);
            Assert.Less(gm.Save.battery, before, "đèn sáng thì pin phải tụt");
            before = gm.Save.battery;
            GameObject.Find("Battery_kitchen").GetComponent<BatteryPickup>().Interact();
            Assert.Greater(gm.Save.battery, before + 0.3f, "nhặt pin phải nạp thêm");
            Assert.IsTrue(gm.Save.HasFlag("ch1.bat_kitchen"));

            // Luật 1: vào phòng khách nghe gọi tên, AutoAdvance chọn đáp lại → hành lang kéo dài.
            Put(player, new Vector3(-8, 0, -4));
            yield return Until(() => GameObject.Find("WallAnswer") != null, 20, "giọng trong tường không hiện chỗ đáp lại");
            Assert.IsFalse(gm.Busy, "giọng trong tường không được khóa người chơi");
            GameObject.Find("WallAnswer").GetComponent<StoryInteractable>().Interact();
            yield return Until(() => gm.Save.HasFlag("ch1.broke_r1") && !gm.Busy, 20, "cảnh giọng trong tường không xong");
            Assert.AreEqual(2, player.position.z, 0.2f, "đáp lại thì phải bị kéo vào hành lang sau");
            Put(player, new Vector3(6.5f, 0, 2));
            yield return null;
            yield return null;
            Assert.Less(player.position.x, 0, "đi hết hành lang phải vòng lại từ đầu");
            Put(player, new Vector3(-7, 0, 2.3f));   // đi theo tiếng gõ về cửa phòng khám
            yield return Until(() => !gm.Busy, 10, "hành lang không trở lại");
            yield return null;
            Put(player, new Vector3(6.5f, 0, 2));
            yield return null;
            yield return null;
            Assert.Greater(player.position.x, 6, "hết kéo dài thì không còn vòng lại");

            // Luật 2: tiểu sành hiện sau gương; mở thì tỉnh lại ở phòng khám.
            gm.SetFlag("ch1.mirror_chest");
            yield return null;
            GameObject.Find("MirrorChest").GetComponent<StoryInteractable>().Interact();
            yield return Until(() => gm.Save.HasFlag("ch1.chest_opened") && !gm.Busy, 15, "mở tiểu sành không xong");
            Assert.Less(Vector3.Distance(player.position, new Vector3(-7, 0, 6)), 0.5f, "mở tiểu sành phải về phòng khám");
            Assert.IsTrue(gm.Save.HasFlag("ch1.broke_r2"));

            // Lộc gọi khi bước lên hành lang tầng 2.
            Put(player, new Vector3(-6, 3.45f, 2));
            yield return Until(() => gm.Save.HasFlag("ch1.heard_loc") && !gm.Busy, 20, "Lộc không gọi");
            var lokDoor = GameObject.Find("Door_Lok").GetComponentInChildren<Door>();
            lokDoor.Interact();   // chưa có hộp giày: chỉ nói qua cửa
            yield return Until(() => !gm.Busy, 10, "nói qua cửa không xong");
            Assert.IsFalse(lokDoor.Unlocked);

            // Tủ giày khóa số "Giờ ấy": sai một lần rồi đúng (917, giờ đồng hồ phòng khám dừng).
            Assert.IsNull(GameObject.Find("Shoebox"), "tủ chưa mở thì chưa thấy hộp giày");
            var codeLock = Object.FindAnyObjectByType<CodeLock>();
            Assert.IsFalse(codeLock.Try("123"));
            Assert.IsFalse(gm.Save.HasFlag("ch1.cabinet_open"));
            Assert.IsTrue(codeLock.Try("917"));
            yield return null;
            var box = GameObject.Find("Shoebox");
            Assert.IsNotNull(box, "mở khóa tủ xong hộp giày phải hiện");
            box.GetComponent<StoryInteractable>().Interact();
            yield return Until(() => gm.Save.HasFlag("ch1.shoebox") && !gm.Busy, 40, "cảnh hộp giày không xong");
            Assert.AreEqual("shoebox", SaveSystem.Read(GameManager.SavePath).checkpoint);

            Put(player, new Vector3(-11, 3.45f, 2.2f));
            lokDoor.Interact();   // tới thẳng cửa từ phía tây: cú lớn B1 vẫn phải chạy trước
            yield return Until(() => gm.Save.HasFlag("ch1.sc_b1") && ScareDirector.I.BigFinished && Patrol.I.Active && !gm.Busy, 20, "B1 không chạy hoặc ông Đức không đi tuần");
            Assert.IsFalse(lokDoor.Unlocked, "sau B1 không tự gõ cửa");
            lokDoor.Interact();   // ông Đức đứng xa ở đầu Đông: gõ được
            yield return Until(() => gm.Save.HasFlag("ch1.door_loc_open") && !gm.Busy, 20, "gõ cửa không mở");
            yield return null;
            Assert.IsFalse(Patrol.I.Active, "cửa mở thì ông Đức thôi đi tuần");
            Assert.IsFalse(gm.Save.HasFlag("ch1.broke_r3"), "đứng trước cửa phòng Lộc không tính là đi theo tiếng hát ru");
            Assert.IsTrue(lokDoor.Unlocked);
            Assert.IsNotNull(GameObject.Find("Loc"), "Lộc phải đứng trong phòng");
            Put(player, new Vector3(-11, 3.45f, 4.5f));

            Time.timeScale = 5;
            yield return Until(() => Object.FindAnyObjectByType<CardTableController>() != null, 30, "gặp Lộc xong DreamTable không load");
            Assert.IsTrue(gm.Save.HasFlag("ch1.met_loc"));
            float timeout = Time.realtimeSinceStartup + 180;
            while (!gm.Save.HasFlag("ch1.match1_done") || gm.Busy || !gm.InMansion)
            {
                Assert.Less(Time.realtimeSinceStartup, timeout, "trận hoặc màn quay về không xong");
                var table = Object.FindAnyObjectByType<CardTableController>();
                if (table != null && table.AcceptingInput)
                {
                    foreach (var c in table.Engine.State.Get(Side.Player).Hand.ToList())
                    {
                        var view = Object.FindObjectsByType<CardView>(FindObjectsSortMode.None).FirstOrDefault(v => v.Card == c);
                        if (view != null && table.TryPlace(view, BodySlot.Hand)) break;
                    }
                    table.RequestCommit();
                }
                yield return null;
            }
            Time.timeScale = 1;
            Assert.AreEqual(1, gm.Save.results.Count);
            Assert.IsTrue(gm.Save.HasFlag("ch1.won_hand") ^ gm.Save.HasFlag("ch1.lost_hand"));
            Assert.IsTrue(gm.Save.HasFlag("ch1.loc_talk1"), "thiếu lựa chọn thoại đầu trận");

            yield return Until(() => gm.Save.HasFlag("ch1.woke") && !gm.Busy, 30, "cảnh tỉnh dậy không xong");
            player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Assert.Greater(player.position.y, 3, "sau trận phải tỉnh trong phòng Lộc");
            Assert.IsNull(GameObject.Find("Loc"), "Lộc phải biến mất sau trận");
            Assert.IsNotNull(GameObject.Find("LocShoes"));
            DreamTablePlayTests.Capture("_locroom");

            GameObject.Find("Pillow").GetComponent<StoryInteractable>().Interact();
            yield return Until(() => gm.Save == null && !gm.InMansion && !gm.Busy, 30, "không về menu sau hết chương");

            gm.Continue();
            yield return WaitMansion(gm);
            yield return null;
            Assert.IsTrue(gm.Save.HasFlag("ch1.woke"));
            Assert.IsNull(GameObject.Find("Loc"));
            Assert.IsNotNull(GameObject.Find("Pillow"), "Continue sau trận: gối phải còn để xé");
        }

        /// P1: mất điện sau B1, ông Đức đi tuần. Đèn pin bật trong tầm 9 m thì bị bắt, tỉnh trên giường phòng khám, pin ≥ 0.35.
        /// Đèn pin tắt, đứng ngoài 3 m thì ông không thấy.
        [UnityTest]
        public IEnumerator Patrol_CatchesWithFlashlight_ReturnsToClinic()
        {
            yield return Morning();
            var gm = GameManager.Instance;
            foreach (var f in new[] { "ch1.heard_loc", "ch1.cabinet_open", "ch1.shoebox", "ch1.sc_b1", Flashlight.Flag }) gm.Save.SetFlag(f);
            gm.Save.battery = 0.1f;
            Flashlight.I.Equip();
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Put(player, new Vector3(-10, 3.45f, 2));
            yield return Until(() => Patrol.I.Active, 5, "ông Đức không đi tuần sau B1");
            Put(player, new Vector3(5.5f, 3.45f, 2));
            player.rotation = Quaternion.Euler(0, 90, 0);
            yield return null;
            DreamTablePlayTests.Capture("_patrol");
            yield return Until(() => gm.Save.HasFlag("ch1.caught") && !gm.Busy, 20, "đèn pin bật trong tầm nhìn mà không bị bắt");
            Assert.Less(Vector3.Distance(player.position, GameObject.Find("Spawn_morning").transform.position), 0.5f, "bị bắt phải tỉnh ở giường phòng khám");
            Assert.GreaterOrEqual(gm.Save.battery, 0.35f, "bị bắt thì pin được nạp tối thiểu");
            Assert.IsNotNull(GameObject.Find("Battery_caught1"), "trên tủ đầu giường phải có thêm viên pin");

            gm.Save.battery = 0;   // đèn pin tắt
            yield return null;
            Put(player, new Vector3(7.6f, 3.45f, 2));
            for (float t = 0; t < 1.5f; t += Time.deltaTime) yield return null;
            Assert.Greater(player.position.y, 3, "đèn tắt, ngoài 3 m thì ông không được thấy");
        }

        /// Thắng trận: lá "Bàn tay Lộc" trên giường Lộc. Thua: không có lá, câu kết chương đổi.
        [UnityTest]
        public IEnumerator MatchResult_ChangesWakeAndEnding()
        {
            foreach (var won in new[] { true, false })
            {
                yield return Morning();
                var gm = GameManager.Instance;
                foreach (var f in new[] { "ch1.heard_loc", "ch1.cabinet_open", "ch1.shoebox", "ch1.sc_b1", "ch1.door_loc_open", "ch1.met_loc", "ch1.match1_done", won ? "ch1.won_hand" : "ch1.lost_hand" })
                    gm.Save.SetFlag(f);
                gm.Checkpoint("after_match");
                yield return SceneManager.UnloadSceneAsync("Mansion");
                gm.Continue();
                yield return WaitMansion(gm);
                yield return Until(() => gm.Save.HasFlag("ch1.woke") && !gm.Busy, 30, "cảnh tỉnh dậy không xong");
                Assert.AreEqual(won, GameObject.Find("LocHandCard") != null, won ? "thắng thì phải có lá Bàn tay Lộc" : "thua thì không có lá");
                Assert.AreEqual(won ? Chapter1Story.Ending : Chapter1Story.EndingLost, Chapter1Story.EndingFor(gm.Save));
            }
        }

        static IEnumerator Morning()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            gm.NewGame();
            yield return WaitMansion(gm);
        }

        /// Luật 2: nhìn gương phòng tắm → bị kéo tới sát gương, con bé hiện trong gương, tiểu sành hiện ra sau lưng.
        [UnityTest]
        public IEnumerator MirrorScare_PullsPlayerToMirror_AndRevealsChest()
        {
            yield return Morning();
            var gm = GameManager.Instance;
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Put(player, new Vector3(8.5f, 3.45f, -0.5f));
            player.rotation = Quaternion.Euler(0, 180, 0);   // nhìn về phía gương
            var mirror = Object.FindAnyObjectByType<Chapter1Director>().mirrorFace;
            yield return Until(() => mirror.activeSelf, 20, "con bé không hiện trong gương");
            DreamTablePlayTests.Capture("mirror");
            yield return Until(() => gm.Save.HasFlag("ch1.mirror_chest") && !gm.Busy, 20, "cảnh gương không xong");
            var stand = new Vector3(8.5f, player.position.y, -2.925f + 0.78f);
            Assert.Less(Vector3.Distance(player.position, stand), 0.3f, "Nhân phải đứng sát gương");
            Assert.IsTrue(GameObject.Find("MirrorChest") != null, "tiểu sành phải hiện ra");
        }

        /// S3: ông Đức đứng sau ô cửa phòng khách; thấy rồi quay đi là mất, lưu flag để không hiện lại.
        [UnityTest]
        public IEnumerator DucSighting_VanishesWhenLookedAway()
        {
            yield return Morning();
            var gm = GameManager.Instance;
            gm.Save.SetFlag("ch1.sc_s2");   // giọng trong tường đã qua
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Put(player, new Vector3(-6.5f, 0, -4));
            player.rotation = Quaternion.identity;   // nhìn về ô cửa phía Bắc
            GameObject duc = null;
            yield return Until(() => (duc = GameObject.Find("Desmond")) != null, 5, "ông Đức không hiện sau ô cửa");
            yield return Until(() => gm.Save.HasFlag("ch1.sc_s3"), 5, "nhìn thẳng mà không tính là đã thấy");
            Assert.IsTrue(duc.activeSelf, "vẫn đang nhìn thì ông còn đứng đó");
            player.rotation = Quaternion.Euler(0, 180, 0);
            yield return Until(() => !duc.activeSelf, 3, "quay đi mà ông Đức không biến mất");
            player.rotation = Quaternion.identity;
            for (int i = 0; i < 30; i++) yield return null;
            Assert.IsFalse(duc.activeSelf, "đã thấy một lần thì không hiện lại");
        }

        /// U1→U3: nghe Lộc gọi rồi xuống tìm hộp giày: tiếng bước dội, cửa chính rung, dấu chân ướt dẫn tới kệ giày.
        [UnityTest]
        public IEnumerator ShoeboxRoute_EscalatesToFootprints()
        {
            yield return Morning();
            var gm = GameManager.Instance;
            foreach (var f in new[] { "ch1.sc_s1", "ch1.sc_s2", "ch1.sc_s3", "ch1.sc_s4" }) gm.Save.SetFlag(f);
            gm.SetFlag("ch1.heard_loc");
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Put(player, new Vector3(-2, 0, 2));
            yield return null;
            for (int i = 0; i < 90; i++) { Put(player, player.position + new Vector3(0.05f, 0, 0)); yield return null; }   // đi dọc hành lang sau
            Assert.IsTrue(gm.Save.HasFlag("ch1.sc_u1"), "đi ở tầng 1 phải nghe tiếng bước dội");
            yield return new WaitForSeconds(1.5f);   // đứng lại: tiếng bước dội tắt
            Put(player, new Vector3(0, 0, -4.5f));
            yield return Until(() => gm.Save.HasFlag("ch1.sc_u2"), 5, "vào sảnh mà cửa chính không rung");
            Put(player, new Vector3(1.6f, 0, -6));
            yield return Until(() => gm.Save.HasFlag("ch1.sc_u3"), 5, "tới gần kệ giày mà không có dấu chân");
            GameObject prints = null;
            yield return Until(() => (prints = GameObject.Find("Footprints")) != null && prints.transform.childCount == 8, 5, "dấu chân không hiện đủ 8");
            DreamTablePlayTests.Capture("_footprints");
        }
    }
}
