using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Đọc Audio/Voice/ch1/manifest.tsv (id, câu phụ đề, người nói, prompt) thành Resources/VoiceBank.asset.
    public static class VoiceBankBuilder
    {
        const string AssetPath = "Assets/_Project/Resources/VoiceBank.asset", Dir = "Assets/_Project/Audio/Voice/ch1/";

        [MenuItem("Rejection/Build Voice Bank")]
        public static VoiceBank Build()
        {
            var a = AssetDatabase.LoadAssetAtPath<VoiceBank>(AssetPath);
            if (a == null)
            {
                a = ScriptableObject.CreateInstance<VoiceBank>();
                AssetDatabase.CreateAsset(a, AssetPath);
            }
            var keys = new List<string>();
            var clips = new List<AudioClip>();
            foreach (var row in File.ReadAllLines(Dir + "manifest.tsv"))
            {
                var f = row.Split('\t');
                if (f.Length < 2 || string.IsNullOrWhiteSpace(f[0])) continue;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Dir}ch1_{f[0]}.mp3");
                if (clip == null) { Debug.LogWarning($"[Rejection] Thiếu giọng {f[0]}"); continue; }
                keys.Add(f[1]);
                clips.Add(clip);
            }
            a.keys = keys.ToArray();
            a.clips = clips.ToArray();
            Debug.Log($"[Rejection] VoiceBank: {clips.Count} câu");
            EditorUtility.SetDirty(a);
            AssetDatabase.SaveAssets();
            return a;
        }
    }
}
