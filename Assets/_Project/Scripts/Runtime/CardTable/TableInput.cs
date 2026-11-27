using Rejection.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Chuột trên bàn bài: rê để nhấc bài, kéo vào ô để úp, kéo ra khỏi ô để lấy lại, click khối gỗ hoặc Space để gõ bàn.
    public class TableInput : MonoBehaviour
    {
        public CardTableController table;
        public Camera cam;

        CardView hovered, dragging;
        SlotView pulsing;
        bool dragFromSlot;

        void Awake()
        {
            if (cam == null) cam = Camera.main;
            if (table == null) table = GetComponent<CardTableController>();
        }

        void Update()
        {
            var mouse = Mouse.current;
            var kb = Keyboard.current;
            if (mouse == null || table.Engine == null) return;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            var ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            var hits = Physics.RaycastAll(ray, 5f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            CardView cardHit = null; SlotView slotHit = null; bool knockHit = false;
            foreach (var h in hits)
            {
                var c = h.collider.GetComponentInParent<CardView>();
                if (c != null && c != dragging && cardHit == null) cardHit = c;
                var s = h.collider.GetComponent<SlotView>();
                if (s != null && slotHit == null) slotHit = s;
                if (h.collider.GetComponent<TableKnocker>() != null) knockHit = true;
            }

            if (kb != null && kb.spaceKey.wasPressedThisFrame) table.RequestCommit();

            if (dragging == null)
            {
                // Rê lên bất kỳ lá ngửa nào (kể cả lá đối thủ vừa lật) để xem kỹ; chỉ lá của Hans mới kéo được.
                SetHover(cardHit != null && cardHit.FaceUp ? cardHit : null);
                if (!mouse.leftButton.wasPressedThisFrame || !table.AcceptingInput) return;
                if (hovered != null && (table.IsInPlayerHand(hovered) || table.IsPlacedByPlayer(hovered)))
                {
                    dragging = hovered;
                    dragFromSlot = table.IsPlacedByPlayer(dragging);
                    dragging.Dragging = true;
                    SetHover(null);
                }
                else if (knockHit) table.RequestCommit();
                return;
            }

            // Đang kéo: lá bay theo chuột trên mặt phẳng ngay trên bàn.
            var plane = new Plane(table.transform.up, table.transform.position + table.transform.up * 0.06f);
            if (plane.Raycast(ray, out float d))
            {
                dragging.TargetPos = ray.GetPoint(d);
                dragging.TargetRot = table.transform.rotation;
            }
            var playable = slotHit != null && table.Engine.State.Slot(slotHit.Slot).Playable ? slotHit : null;
            SetPulse(playable);

            if (!mouse.leftButton.wasReleasedThisFrame) return;
            var v = dragging;
            dragging.Dragging = false;
            dragging = null;
            SetPulse(null);
            if (dragFromSlot)
            {
                // Thả ra ngoài ô (hoặc sang ô khác): gỡ về tay rồi đặt lại nếu thả vào ô khác.
                table.TryUnplace(v);
                if (playable != null) table.TryPlace(v, playable.Slot);
            }
            else if (playable != null)
            {
                table.TryPlace(v, playable.Slot);   // không hợp lệ (thiếu Nhịp tim, quá số lá) thì lá tự về tay
            }
            table.Relayout();
        }

        void SetHover(CardView c)
        {
            if (hovered == c) return;
            if (hovered != null) hovered.Hovered = false;
            hovered = c;
            if (hovered != null) hovered.Hovered = true;
        }

        void SetPulse(SlotView s)
        {
            if (pulsing == s) return;
            if (pulsing != null) pulsing.Pulsing = false;
            pulsing = s;
            if (pulsing != null) pulsing.Pulsing = true;
        }
    }
}
