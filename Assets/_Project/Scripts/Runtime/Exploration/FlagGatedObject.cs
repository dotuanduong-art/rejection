using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Bật/tắt object theo flag (máu, cửa mở, đồ đã lấy). Chạy khi scene load và mỗi lần GameManager.SetFlag.
    public class FlagGatedObject : MonoBehaviour
    {
        [Tooltip("Chỉ hiện khi đã có flag này (để trống = luôn đạt)")] public string requiredFlag;
        [Tooltip("Ẩn khi đã có flag này")] public string blockedByFlag;

        static readonly List<FlagGatedObject> all = new List<FlagGatedObject>();

        void Awake() => all.Add(this);
        void OnDestroy() => all.Remove(this);
        void Start() => Refresh();

        public static void RefreshAll()
        {
            foreach (var g in all) g.Refresh();
        }

        void Refresh()
        {
            var s = GameManager.Instance != null ? GameManager.Instance.Save : null;
            if (s == null) return;
            bool on = (string.IsNullOrEmpty(requiredFlag) || s.HasFlag(requiredFlag))
                      && (string.IsNullOrEmpty(blockedByFlag) || !s.HasFlag(blockedByFlag));
            gameObject.SetActive(on);
        }
    }
}
