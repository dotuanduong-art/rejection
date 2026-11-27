using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Vật nhìn vào và bấm E được. PlayerInteractor tìm nó qua collider của chính nó hoặc con.
    public abstract class Interactable : MonoBehaviour
    {
        [Tooltip("Chữ ngắn dưới tâm ngắm: Xem, Mở, Nhặt...")] public string prompt = "Xem";
        [Tooltip("Tương tác cần dùng tay: bị từ chối lần đầu nếu đã thua ô Tay (Q12)")] public bool usesHand;

        public abstract void Interact();

        protected static GameManager GM => GameManager.Instance;
    }
}
