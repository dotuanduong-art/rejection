using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rejection.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rejection.Tests
{
    /// Chạy scene DreamTable thật, giả lập Hans: mỗi vòng úp lá đầu tiên đặt được rồi gõ bàn.
    public class DreamTablePlayTests
    {
        [UnityTest]
        public IEnumerator DreamTable_MatchPlaysToEnd()
        {
            Time.timeScale = 5f;
            SceneManager.LoadScene("DreamTable");
            yield return null;
            var table = Object.FindAnyObjectByType<CardTableController>();
            Assert.IsNotNull(table, "scene thiếu CardTableController");

            float timeout = Time.realtimeSinceStartup + 120f;
            bool captured = false, capturedResult = false;
            while (table.Engine == null || table.Engine.State.Phase != MatchPhase.Ended)
            {
                Assert.Less(Time.realtimeSinceStartup, timeout, "trận không kết thúc trong 120s");
                if (table.AcceptingInput)
                {
                    var st = table.Engine.State;
                    var hand = st.Get(Side.Player).Hand.ToList();
                    foreach (var c in hand)
                    {
                        var view = Object.FindObjectsByType<CardView>(FindObjectsSortMode.None).FirstOrDefault(v => v.Card == c);
                        if (view != null && table.TryPlace(view, BodySlot.Hand)) break;
                    }
                    yield return new WaitForSeconds(0.5f);
                    if (!captured) { Capture(""); captured = true; }
                    else if (!capturedResult && table.Engine.State.Round >= 2) { Capture("_result"); capturedResult = true; }
                    table.RequestCommit();
                }
                yield return null;
            }
            Assert.IsNotNull(table.Engine.State.Winner);
            LogAssert.NoUnexpectedReceived();
            Time.timeScale = 1f;
        }

        /// Chụp camera chính. suffix chèn trước đuôi file.
        internal static void Capture(string suffix)
        {
            var path = System.Environment.GetEnvironmentVariable("REJECTION_SCREENSHOT");
            if (string.IsNullOrEmpty(path)) return;
            path = System.IO.Path.ChangeExtension(path, null) + suffix + ".png";
            // Boot có camera đen dự phòng; lấy camera chính có depth cao nhất (camera đang thật sự hiện).
            var cam = Camera.main;
            foreach (var c in Camera.allCameras) if (c.CompareTag("MainCamera") && c.depth > cam.depth) cam = c;
            var rt = new RenderTexture(1280, 720, 24);
            var prev = cam.targetTexture;   // camera PS1 đang vẽ vào texture riêng
            if (prev != null)
            {
                // Chụp đúng như người chơi thấy: ảnh 426×240 qua shader 15-bit + dither, phóng lên lọc point.
                cam.Render();
                Graphics.Blit(prev, rt, Resources.Load<Material>("PS1Screen"));
            }
            else
            {
                cam.targetTexture = rt;
                cam.Render();
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            cam.targetTexture = prev;
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        }
    }
}
