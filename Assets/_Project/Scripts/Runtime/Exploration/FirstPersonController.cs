using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejection
{
    /// Đi chậm, không nhảy, nhìn chuột, head-bob nhẹ. Camera là con trực tiếp.
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public Transform head;
        public float walkSpeed = 1.6f, runSpeed = 2.6f, lookSensitivity = 0.08f;
        public float eyeHeight = 1.6f;
        /// Tiếng bước trên sàn gỗ; cầu thang dùng cùng bộ nhưng trầm và to hơn (gỗ kêu cót két).
        public AudioClip[] steps;
        AudioSource feet;

        CharacterController cc;
        float pitch, bobPhase, fallSpeed;

        public static FirstPersonController I;

        // Điều khiển bằng script cho cutscene: tự đi / tự nhìn, yaw+pitch thật vẫn là nguồn sự thật nên trả quyền không giật camera.
        Vector3? autoTo, autoLook;
        float autoSpeed = 1.3f;

        /// Đang bị script lái (bỏ qua phím/chuột, vẫn chạy khi GameManager.Busy).
        public bool Scripted => autoTo.HasValue || autoLook.HasValue;

        void Awake() { cc = GetComponent<CharacterController>(); I = this; }
        void OnDestroy() { if (I == this) I = null; }

        /// Tự đi tới `to` rồi giữ ánh nhìn tại `look`. Người gọi PHẢI Release() trước khi chạy animation ghi thẳng vào head/camera.
        public IEnumerator MoveTo(Vector3 to, Vector3? look = null, float speed = 1.3f, float timeout = 5f)
        {
            autoTo = to; autoSpeed = speed;
            autoLook = look ?? to + Vector3.up * eyeHeight;
            float end = Time.time + timeout;
            while (Time.time < end && Flat(to - transform.position).magnitude >= 0.1f) yield return null;
            autoTo = null; // giữ autoLook để ánh nhìn không bật về
        }

        /// Quay đầu nhìn `at` tới khi lệch < 2° hoặc hết `seconds`.
        public IEnumerator LookAt(Vector3 at, float seconds = 0.6f)
        {
            autoLook = at;
            float end = Time.time + seconds;
            while (Time.time < end && Vector3.Angle(head.forward, at - head.position) >= 2f) yield return null;
        }

        /// Trả quyền cho người chơi.
        public void Release() { autoTo = null; autoLook = null; }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        void Update()
        {
            var gm = GameManager.Instance;
            bool frozen = gm != null && gm.Busy;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            // Cutscene lock game (Busy) nhưng vẫn phải lái được người chơi, nên Scripted bỏ qua cả khóa lẫn thiết bị nhập.
            if (!Scripted && (frozen || kb == null || mouse == null)) return;

            Vector3 move;
            if (Scripted)
            {
                float dt = Time.deltaTime;
                if (autoLook.HasValue)
                {
                    var d = autoLook.Value - (transform.position + Vector3.up * eyeHeight);
                    var flat = Flat(d);
                    if (flat.sqrMagnitude > 1e-4f)
                        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(flat), 180f * dt);
                    pitch = Mathf.MoveTowards(pitch, Mathf.Clamp(-Mathf.Atan2(d.y, flat.magnitude) * Mathf.Rad2Deg, -80, 80), 120f * dt);
                }
                move = autoTo.HasValue && dt > 0 ? Vector3.ClampMagnitude(Flat(autoTo.Value - transform.position), autoSpeed * dt) / dt : Vector3.zero;
            }
            else
            {
                // Lúc bị khóa (cảnh, lựa chọn thoại) để GameUI quyết định chuột; đi lại thì khóa chuột giữa màn.
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                var look = mouse.delta.ReadValue() * lookSensitivity * GameSettings.Sensitivity;
                transform.Rotate(0, look.x, 0);
                pitch = Mathf.Clamp(pitch - look.y, -80, 80);

                var input = new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
                input = Vector2.ClampMagnitude(input, 1);
                float speed = kb.leftShiftKey.isPressed ? runSpeed : walkSpeed;
                move = (transform.right * input.x + transform.forward * input.y) * speed;
            }
            fallSpeed = cc.isGrounded ? -1f : fallSpeed - 9.8f * Time.deltaTime;
            move.y = fallSpeed;
            cc.Move(move * Time.deltaTime);

            // Head-bob theo quãng đường đi được, tắt dần khi đứng yên.
            float planar = new Vector2(cc.velocity.x, cc.velocity.z).magnitude;
            float before = bobPhase;
            bobPhase += planar * Time.deltaTime * 5.5f;
            if (steps != null && steps.Length > 0 && Mathf.Floor(before / Mathf.PI) != Mathf.Floor(bobPhase / Mathf.PI)) Step(planar);
            float amp = Mathf.Clamp01(planar / walkSpeed) * 0.035f;
            head.localPosition = new Vector3(Mathf.Cos(bobPhase * 0.5f) * amp * 0.5f, eyeHeight + Mathf.Sin(bobPhase) * amp, 0);
            head.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        void Step(float speed)
        {
            if (feet == null) { feet = gameObject.AddComponent<AudioSource>(); feet.spatialBlend = 0; }
            bool stair = Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out var hit, 0.8f)
                         && (hit.collider.name.StartsWith("Step") || hit.collider.name.StartsWith("Ramp"));
            feet.pitch = Random.Range(0.9f, 1.08f) * (stair ? 0.82f : 1);
            float vol = Mathf.Lerp(0.25f, 0.45f, speed / runSpeed) * (stair ? 1.4f : 1);
            feet.PlayOneShot(steps[Random.Range(0, steps.Length)], vol);
        }
    }
}
