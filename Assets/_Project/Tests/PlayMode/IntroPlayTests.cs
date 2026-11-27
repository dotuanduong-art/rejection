using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rejection.Tests
{
    /// Chơi mới → đoạn phim mở đầu chạy hết (tua nhanh) → vào Mansion, không lỗi. Có REJECTION_SCREENSHOT thì chụp từng mốc.
    public class IntroPlayTests
    {
        string dir;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "rejection_intro_" + System.Guid.NewGuid().ToString("N"));
            GameManager.SavePathOverride = Path.Combine(dir, "save.json");
            GameUI.AutoAdvance = true;
            IntroCutscene.ForcePlay = true;
        }

        [TearDown]
        public void TearDown()
        {
            GameManager.SavePathOverride = null;
            GameUI.AutoAdvance = false;
            IntroCutscene.ForcePlay = false;
            Time.timeScale = 1;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        static float Delay(string beat) => beat switch
        {
            "flash" => 0.15f, "cat" => 0.05f, "crash" => 0.35f, "road" => 0.3f, "lantern" => 1.2f, "kneel" => 0.3f, _ => 1.2f,
        };

        [UnityTest]
        public IEnumerator NewGame_IntroPlaysIntoMansion()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            string pending = null;
            void OnBeat(string b) => pending = b;
            IntroCutscene.Beat += OnBeat;
            Time.timeScale = 3;
            GameManager.Instance.NewGame();
            float timeout = Time.realtimeSinceStartup + 120;
            var gm = GameManager.Instance;
            bool sawIntro = false, logsChecked = false;
            while (gm.Busy || !gm.InMansion)
            {
                bool introLoaded = SceneManager.GetSceneByName("Intro").isLoaded;
                sawIntro |= introLoaded;
                // Soát log ngay khi intro dỡ xong (Mansion có log thông tin shadow atlas riêng, không thuộc test này).
                if (sawIntro && !introLoaded && !logsChecked) { LogAssert.NoUnexpectedReceived(); logsChecked = true; }
                Assert.Less(Time.realtimeSinceStartup, timeout, "intro không chạy xong");
                if (pending != null)
                {
                    var b = pending;
                    pending = null;
                    yield return new WaitForSecondsRealtime(Delay(b));   // chờ fade/camera vào khung
                    DreamTablePlayTests.Capture("_intro_" + b);
                }
                yield return null;
            }
            IntroCutscene.Beat -= OnBeat;
            Assert.IsTrue(sawIntro, "intro không chạy");
            Assert.IsTrue(logsChecked, "scene Intro chưa được dỡ trước khi vào Mansion");
        }
    }
}
