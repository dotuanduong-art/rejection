using System.IO;
using Unity.Collections;
using UnityEditor.Media;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Ghép khung hình + âm thanh do `Rejection.exe -recordIntro <dir>` ghi ra thành MP4 (H.264 + AAC).
    /// unity run . -- -executeMethod Rejection.EditorTools.IntroVideoEncoder.Encode -introDir <dir> -introOut <file.mp4>
    public static class IntroVideoEncoder
    {
        public static void Encode()
        {
            string dir = Arg("-introDir"), outPath = Arg("-introOut");
            var info = File.ReadAllText(Path.Combine(dir, "info.txt")).Split(' ');
            int frames = int.Parse(info[0]), fps = int.Parse(info[1]), rate = int.Parse(info[2]), ch = int.Parse(info[3]);
            var probe = new Texture2D(2, 2);
            probe.LoadImage(File.ReadAllBytes(Path.Combine(dir, "f00000.jpg")));
            int w = probe.width & ~1, h = probe.height & ~1;   // H.264 cần kích thước chẵn
            var video = new VideoTrackAttributes { frameRate = new MediaRational(fps), width = (uint)w, height = (uint)h, includeAlpha = false };
            var audio = new AudioTrackAttributes { sampleRate = new MediaRational(rate), channelCount = (ushort)ch, language = "zh" };
            var pcm = File.ReadAllBytes(Path.Combine(dir, "audio.pcm"));
            int totalSamples = pcm.Length / 4;
            var frame = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var jpg = new Texture2D(2, 2);
            int perFrame = rate / fps * ch, at = 0;
            using (var enc = new MediaEncoder(outPath, video, audio))
            {
                for (int i = 0; i < frames; i++)
                {
                    jpg.LoadImage(File.ReadAllBytes(Path.Combine(dir, $"f{i:00000}.jpg")));
                    frame.SetPixels(jpg.GetPixels(0, 0, w, h));
                    frame.Apply();
                    enc.AddFrame(frame);
                    int n = i == frames - 1 ? totalSamples - at : Mathf.Min(perFrame, totalSamples - at);
                    if (n > 0)
                    {
                        var buf = new NativeArray<float>(n, Allocator.Temp);
                        for (int k = 0; k < n; k++) buf[k] = System.BitConverter.ToSingle(pcm, (at + k) * 4);
                        enc.AddSamples(buf);
                        buf.Dispose();
                        at += n;
                    }
                }
            }
            Debug.Log($"IntroVideoEncoder: {frames} khung, {totalSamples / ch / (float)rate:0.0}s tiếng → {outPath}");
        }

        static string Arg(string name)
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            throw new System.ArgumentException("thiếu " + name);
        }
    }
}
