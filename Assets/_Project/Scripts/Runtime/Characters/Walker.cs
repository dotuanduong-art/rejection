using System.Collections;
using UnityEngine;

namespace Rejection
{
    /// Cho một CharacterRig đi bộ tới điểm (chân bước theo quãng đường, xoay người theo hướng đi) và ngoảnh đầu nhìn mục tiêu.
    /// Không có rig thì vẫn trượt tới nơi (khối placeholder).
    public class Walker : MonoBehaviour
    {
        public float speed = 1.1f;
        public Transform lookAt;
        public AudioClip[] steps;
        CharacterRig rig;
        AudioSource feet;
        float stepDist;

        void Awake() => rig = GetComponentInChildren<CharacterRig>();

        public IEnumerator WalkTo(Vector3 to, float speedMul = 1)
        {
            to.y = transform.position.y;
            float v = speed * speedMul;
            while (true)
            {
                var d = to - transform.position;
                d.y = 0;
                if (d.magnitude < 0.03f) break;
                var step = Vector3.ClampMagnitude(d, v * Time.deltaTime);
                transform.position += step;
                stepDist += step.magnitude;
                if (stepDist > 0.7f && steps != null && steps.Length > 0)
                {
                    // Tiếng giày nặng của người khác: 3D, trầm hơn bước của Nhân.
                    stepDist = 0;
                    if (feet == null) { feet = gameObject.AddComponent<AudioSource>(); feet.spatialBlend = 1; feet.minDistance = 1.5f; feet.maxDistance = 18; feet.rolloffMode = AudioRolloffMode.Linear; }
                    feet.pitch = Random.Range(0.72f, 0.8f);
                    feet.PlayOneShot(steps[Random.Range(0, steps.Length)], 0.7f);
                }
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 8);
                if (rig != null) rig.walkRate = v * 4.5f;
                yield return null;
            }
            transform.position = to;
            if (rig != null) rig.walkRate = 0;
        }

        /// Quay hẳn người về phía một điểm trong `seconds`.
        public IEnumerator Face(Vector3 at, float seconds = 0.4f)
        {
            var d = at - transform.position;
            d.y = 0;
            if (d.sqrMagnitude < 1e-4f) yield break;
            Quaternion a = transform.rotation, b = Quaternion.LookRotation(d);
            for (float k = 0; k < 1; k += Time.deltaTime / seconds) { transform.rotation = Quaternion.Slerp(a, b, k); yield return null; }
            transform.rotation = b;
        }

        void Update()
        {
            if (rig == null || lookAt == null) return;
            var head = rig.Bone("Head");
            if (head == null) return;
            var d = transform.InverseTransformDirection(lookAt.position - head.position);
            float yaw = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -70, 70);
            float pitch = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -30, 30);
            rig.headTurn = Vector2.Lerp(rig.headTurn, new Vector2(pitch, yaw), Time.deltaTime * 4);
        }
    }
}
