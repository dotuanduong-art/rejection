using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Raycast từ tâm camera khoảng 2 m. Bấm E (hoặc chuột trái) thì hỏi luật bộ phận trước rồi mới tương tác.
    public class PlayerInteractor : MonoBehaviour
    {
        public Camera cam;
        public float reach = 2.4f;
        [Tooltip("Bán kính dò thêm khi tia giữa không trúng vật nhỏ")] public float assistRadius = 0.15f;

        Interactable target;
        // Q12: mỗi vật dùng tay chỉ bị từ chối một lần (trong phiên chơi).
        readonly HashSet<Interactable> refused = new HashSet<Interactable>();

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Busy) { GameUI.I?.SetPrompt(null); return; }

            target = null;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
                target = hit.collider.GetComponentInParent<Interactable>();
            // Tia giữa trượt vật nhỏ (táo, cốc, lá bài) thì dò bằng khối cầu để nhắm dễ hơn.
            if (target == null && Physics.SphereCast(ray, assistRadius, out hit, reach, ~0, QueryTriggerInteraction.Ignore))
                target = hit.collider.GetComponentInParent<Interactable>();
            GameUI.I.SetPrompt(target != null ? target.prompt : null);

            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool press = (kb != null && kb.eKey.wasPressedThisFrame) || (mouse != null && mouse.leftButton.wasPressedThisFrame);
            if (target == null || !press) return;

            if (target.usesHand && gm.Save.lostSlots.Contains(BodySlot.Hand) && refused.Add(target))
            {
                GameUI.I.Say("Tay mình tự giật lại... như không còn là tay mình nữa.");
                StartCoroutine(Flinch());
                return;
            }
            target.Interact();
        }

        /// Camera (con của head) giật nhẹ khi tay từ chối, rồi về lại.
        IEnumerator Flinch()
        {
            var t = cam.transform;
            for (float k = 0; k < 0.3f; k += Time.deltaTime)
            {
                float a = 2.5f * (1 - k / 0.3f);
                t.localRotation = Quaternion.Euler(Random.Range(-a, a), Random.Range(-a, a), 0);
                yield return null;
            }
            t.localRotation = Quaternion.identity;
        }
    }
}
