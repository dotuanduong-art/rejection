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
                         ("_desk", new Vector3(-4.7f, 0, 7.0f), 0f), ("_bath", new Vector3(10, 3.4f, 0.4f), 160f), ("_stove", new Vector3(10.5f, 0, 6.2f), 20f) })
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

        /// Chương 1 từ đầu tới "Hết demo": mở đầu → táo → trận Lok (tự đánh) → tỉnh dậy → đôi giày → uống thuốc.
        /// Rồi Continue ở checkpoint "pill": Desmond và cốc thuốc phải có lại.
        [UnityTest]
        public IEnumerator Chapter1_PlaysFromIntroToDemoEnd_AndContinuesAtPill()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            gm.NewGame();
            yield return WaitMansion(gm);
            Assert.IsTrue(gm.Save.HasFlag("ch1.intro_done"));
            Assert.AreEqual("morning", SaveSystem.Read(GameManager.SavePath).checkpoint);

            GameObject.Find("Fridge").GetComponent<StoryInteractable>().Interact();
            yield return null;
            var apple = GameObject.Find("Apple");
            Assert.IsNotNull(apple, "mở tủ lạnh xong táo phải hiện trên bàn");
            apple.GetComponent<StoryInteractable>().Interact();

            Time.timeScale = 5;
            yield return Until(() => Object.FindAnyObjectByType<CardTableController>() != null, 20, "DreamTable không load");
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
            var lokDoor = GameObject.Find("Door_Lok").GetComponentInChildren<Door>();
            Assert.IsTrue(lokDoor.Unlocked);

            var player = Object.FindAnyObjectByType<FirstPersonController>();
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.transform.position = new Vector3(-11, 3.45f, 2.2f);
            cc.enabled = true;
            yield return Until(() => gm.Save.HasFlag("ch1.saw_shoes") && !gm.Busy, 30, "cảnh đôi giày không xong");
            Assert.IsFalse(lokDoor.Unlocked, "Desmond phải đóng cửa lại");
            Assert.AreEqual("pill", SaveSystem.Read(GameManager.SavePath).checkpoint);
            Assert.IsNull(GameObject.Find("Desmond"), "Desmond phải ẩn ngoài cửa cho tới khi nhảy ra");

            // Định ra cửa: Desmond nhảy ra chặn, rồi đứng trong ô cửa.
            cc.enabled = false;
            player.transform.position = new Vector3(-7, 0, 4.2f);
            cc.enabled = true;
            yield return Until(() => gm.Save.HasFlag("ch1.desmond_blocked") && !gm.Busy, 20, "Desmond không chặn cửa");
            var guard = GameObject.Find("Desmond");
            Assert.IsNotNull(guard);
            Assert.Less(Vector3.Distance(guard.transform.position, new Vector3(-7, 0, 3.32f)), 0.1f);
            Assert.Greater(player.transform.position.z, 3.5f, "người chơi phải bị đẩy lùi vào phòng");

            GameObject.Find("PillCup").GetComponent<StoryInteractable>().Interact();
            yield return Until(() => gm.Save == null && !gm.InMansion && !gm.Busy, 30, "không về menu sau Hết demo");

            gm.Continue();
            yield return WaitMansion(gm);
            yield return null;
            var des = GameObject.Find("Desmond");
            Assert.IsNotNull(des, "Continue ở pill: thiếu Desmond");
            player = Object.FindAnyObjectByType<FirstPersonController>();
            var look = des.transform.position - player.transform.position;
            look.y = 0;
            player.transform.rotation = Quaternion.LookRotation(look);
            DreamTablePlayTests.Capture("_desmond");
            Assert.IsNotNull(GameObject.Find("PillCup"), "Continue ở pill: thiếu cốc thuốc");

            // Sách Khâu mở trên bàn bếp: cúi xuống đọc rồi đứng dậy (AutoAdvance gấp ngay).
            var book = GameObject.Find("CultBook").GetComponent<Readable>();
            var readView = book.view;
            Camera.main.transform.SetPositionAndRotation(readView.position, readView.rotation);
            yield return null;
            DreamTablePlayTests.Capture("_book");
            book.Interact();
            yield return Until(() => gm.Save.HasFlag("ch1.read_cult_book") && !gm.Busy, 10, "không đọc được Sách Khâu");
        }
    }
}
