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

        void Awake() => cc = GetComponent<CharacterController>();

        void Update()
        {
            var gm = GameManager.Instance;
            bool frozen = gm != null && gm.Busy;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            // Lúc bị khóa (cảnh, lựa chọn thoại) để GameUI quyết định chuột; đi lại thì khóa chuột giữa màn.
            if (frozen || kb == null || mouse == null) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            var look = mouse.delta.ReadValue() * lookSensitivity * GameSettings.Sensitivity;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -80, 80);

            var input = new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
            input = Vector2.ClampMagnitude(input, 1);
            float speed = kb.leftShiftKey.isPressed ? runSpeed : walkSpeed;
            var move = (transform.right * input.x + transform.forward * input.y) * speed;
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
