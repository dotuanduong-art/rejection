using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rejection
{
    /// `Rejection.exe -recordIntro <thư mục>`: vào thẳng chơi mới, ghi đoạn mở đầu thành ảnh JPG 30 fps + âm thanh PCM
    /// (thời gian game khóa theo khung hình nên hình và tiếng luôn khớp), xong thì thoát. Editor ghép lại bằng IntroVideoEncoder.
    public class IntroRecorder : MonoBehaviour
    {
        public const int Fps = 30;
        public static readonly string Dir = Arg("-recordIntro");

        static string Arg(string name)
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return null;
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(Dir);
            Time.captureFramerate = Fps;
            AudioRenderer.Start();
            int channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            using var pcm = new BinaryWriter(File.Create(Path.Combine(Dir, "audio.pcm")));
            var eof = new WaitForEndOfFrame();
            int frame = 0;
            bool sawIntro = false;
            while (true)
            {
                yield return eof;
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(Dir, $"f{frame:00000}.jpg"), tex.EncodeToJPG(92));
                Destroy(tex);
                var buf = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * channels, Allocator.Temp);
                AudioRenderer.Render(buf);
                foreach (var s in buf) pcm.Write(s);
                buf.Dispose();
                frame++;
                bool intro = SceneManager.GetSceneByName("Intro").isLoaded;
                sawIntro |= intro;
                if (sawIntro && !intro) break;   // intro đã dỡ: dừng ngay ở màn đen trước Mansion
            }
            AudioRenderer.Stop();
            File.WriteAllText(Path.Combine(Dir, "info.txt"), $"{frame} {Fps} {AudioSettings.outputSampleRate} {channels} {Screen.width} {Screen.height}");
            Application.Quit();
        }
    }
}
