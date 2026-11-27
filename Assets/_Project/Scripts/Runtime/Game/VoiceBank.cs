using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Rejection
{
    /// Lồng tiếng Quan Thoại, tra theo chính câu phụ đề tiếng Việt (Audio/Voice/ch1/manifest.tsv).
    /// Nhờ vậy mọi chỗ gọi GameUI.Line/Say không phải đổi gì.
    public class VoiceBank : ScriptableObject
    {
        public string[] keys;
        public AudioClip[] clips;

        static VoiceBank cached;
        static Dictionary<string, AudioClip> map;

        /// Bỏ thẻ rich-text, phần (…) chú thích, khoảng trắng thừa.
        public static string Key(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = Regex.Replace(s, "<[^>]*>", "");
            s = Regex.Replace(s, @"\([^)]*\)", "");
            s = s.Replace('*', ' ');
            return Regex.Replace(s, @"\s+", " ").Trim();
        }

        public static AudioClip Find(string text)
        {
            if (map == null)
            {
                map = new Dictionary<string, AudioClip>();
                cached = Resources.Load<VoiceBank>("VoiceBank");
                if (cached != null)
                    for (int i = 0; i < cached.keys.Length; i++)
                        if (cached.clips[i] != null) map[Key(cached.keys[i])] = cached.clips[i];
            }
            return map.TryGetValue(Key(text), out var c) ? c : null;
        }
    }
}
