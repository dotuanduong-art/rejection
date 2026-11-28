using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rejection.Tests
{
    /// FirstPersonController.MoveTo/Release: cutscene tự dẫn người chơi (kể cả khi game bị Lock) rồi trả quyền.
    public class PlayerDirectorPlayTests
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
            ScareDirector.Hold = false;
            GameManager.SavePathOverride = null;
            GameUI.AutoAdvance = false;
            Time.timeScale = 1;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        [UnityTest]
        public IEnumerator MoveTo_WalksAndLooks_WhileLocked_ThenReleases()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var gm = GameManager.Instance;
            gm.NewGame();
            float timeout = Time.realtimeSinceStartup + 30f;
            // Chờ intro xong để không tranh quyền với cutscene mở đầu.
            while (gm.Busy || !gm.InMansion || !gm.Save.HasFlag("ch1.intro_done") || Object.FindAnyObjectByType<PlayerInteractor>() == null)
            {
                Assert.Less(Time.realtimeSinceStartup, timeout, "Mansion/intro không xong");
                yield return null;
            }

            ScareDirector.Hold = true;
            gm.Lock(true);
            var fpc = FirstPersonController.I;
            Assert.IsNotNull(fpc, "thiếu FirstPersonController.I");
            var cc = fpc.GetComponent<CharacterController>();
            cc.enabled = false;
            fpc.transform.position = new Vector3(-1, 0, -8.3f);
            cc.enabled = true;
            yield return null;

            var to = new Vector3(1.2f, 0, -8.3f);
            var look = new Vector3(1.6f, 0.6f, -8.72f);
            yield return fpc.MoveTo(to, look);
            Assert.IsTrue(fpc.Scripted, "MoveTo xong phải còn giữ ánh nhìn");
            yield return fpc.LookAt(look, 1f); // pitch quay chậm hơn đoạn đi nên cho thêm thời gian

            var p = fpc.transform.position;
            Assert.Less(new Vector2(p.x - to.x, p.z - to.z).magnitude, 0.15f, $"không tới đích, đang ở {p}");
            var cam = Camera.main.transform;
            Assert.Less(Vector3.Angle(cam.forward, look - cam.position), 5f, "không nhìn đúng hướng");

            fpc.Release();
            Assert.IsFalse(fpc.Scripted);
            gm.Lock(false);
        }
    }
}
