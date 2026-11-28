using System.Collections;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// P1 (docs/PACING.md): sau cú tắt đèn B1, hành lang tầng 2 tối cho tới khi cửa phòng Lộc mở.
    /// Ông Đức cầm đèn dầu đi tuần qua lại, dừng nghe ngóng. Thấy người chơi (nón 70°, có đường nhìn) đủ 0.6 s thì bắt,
    /// đưa về giường phòng khám (không mất tiến trình). Tầm nhìn: 3 m đèn pin tắt, 5 m nếu đang chạy, 9 m đèn pin bật;
    /// sát dưới 1.2 m thì thấy bất kể hướng. Đứng trong hốc cửa (My, Thiên, Vy) với đèn pin tắt thì không thấy.
    public class Patrol : MonoBehaviour
    {
        public GameObject desmond;
        public Transform player, cam, bedSpot, batteryParent;
        public AudioClip creak;
        public static Patrol I { get; private set; }

        const float F2 = 3.4f, HallZ = 2, Slow = 0.8f;
        static readonly float[] Stops = { 11, 5, -2.5f, -10 };
        static readonly float[] Alcoves = { -7, -2.5f, 2 };
        static GameManager GM => GameManager.Instance;
        static bool Has(string f) => GM.Save.HasFlag(f);

        Walker walker;
        CharacterRig rig;
        HeldLantern lantern;
        Coroutine route;
        bool active, catching, alerted;
        float suspicion, lastSeen;
        Vector3 lastPos;
        int catches;

        /// Đang đi tuần (để cảnh gõ cửa chờ ông đi xa).
        public bool Active => active;
        public float Distance => active ? Flat(desmond.transform.position - player.position) : float.MaxValue;
        public bool Near(float m) => Distance < m;

        void Awake() => I = this;

        void Start()
        {
            walker = desmond.GetComponent<Walker>();
            rig = desmond.GetComponentInChildren<CharacterRig>();
            lastPos = player.position;
        }

        bool ShouldRun => GM != null && Has("ch1.sc_b1") && !Has("ch1.door_loc_open") && !Has("ch1.match1_done")
                          && ScareDirector.I != null && !ScareDirector.I.BigRunning;

        void Update()
        {
            if (GM == null) return;
            var p = player.position;
            float speed = Flat(p - lastPos) / Mathf.Max(Time.deltaTime, 1e-4f);
            lastPos = p;
            if (!active && ShouldRun && !GM.Busy) Begin();
            else if (active && Has("ch1.door_loc_open")) End();
            if (!active || catching || GM.Busy) return;

            bool seen = Sees(speed > 2.1f);
            if (seen) { suspicion += Time.deltaTime; lastSeen = Time.time; }
            else suspicion = Mathf.Max(0, suspicion - Time.deltaTime * 0.5f);

            if (suspicion > 0 && !alerted) Alert();
            if (alerted)
            {
                var face = cam.position - desmond.transform.position;
                face.y = 0;
                if (face.sqrMagnitude > 1e-3f)
                    desmond.transform.rotation = Quaternion.Slerp(desmond.transform.rotation, Quaternion.LookRotation(face), Time.deltaTime * 4);
                if (suspicion >= 0.6f) StartCoroutine(Catch());
                else if (suspicion <= 0 && Time.time - lastSeen > 1.5f) Resume();
            }
        }

        bool Sees(bool running)
        {
            var eye = desmond.transform.position + Vector3.up * 1.65f;
            var to = cam.position - eye;
            float dist = to.magnitude;
            bool torch = Flashlight.I != null && Flashlight.I.spot.enabled;
            if (InAlcove(player.position) && !torch) return false;
            if (dist < 1.2f) return true;
            float range = torch ? 9 : running ? 5 : 3;
            if (dist > range) return false;
            var flat = to; flat.y = 0;
            if (Vector3.Angle(desmond.transform.forward, flat) > 35) return false;
            return !Physics.Linecast(eye, cam.position, out var hit) || hit.transform == player || hit.transform.IsChildOf(desmond.transform);
        }

        static bool InAlcove(Vector3 p)
        {
            if (p.y < 2.5f || p.z < 2.95f) return false;
            foreach (var x in Alcoves) if (Mathf.Abs(p.x - x) < 0.5f) return true;
            return false;
        }

        void Begin()
        {
            active = true;
            desmond.SetActive(true);
            if (lantern == null)
            {
                lantern = HeldLantern.Attach(rig, desmond.transform.parent, 2.4f, 6);
                if (lantern != null) lantern.creak = creak;
            }
            if (lantern != null) lantern.enabled = true;
            if (rig != null) rig.lean = 0.22f;
            walker.lookAt = null;
            // Bắt đầu ở đầu Đông, quay về phía Tây (phía phòng Lộc).
            desmond.transform.SetPositionAndRotation(new Vector3(Stops[0], F2, HallZ), Quaternion.LookRotation(Vector3.left));
            route = GameUI.AutoAdvance ? null : StartCoroutine(Route());
        }

        void End()
        {
            active = false;
            if (route != null) StopCoroutine(route);
            if (lantern != null) lantern.enabled = false;
            if (rig != null) { rig.walkRate = 0; rig.headTurn = Vector2.zero; rig.lean = 0.12f; }
            walker.lookAt = cam;
            desmond.SetActive(false);
        }

        IEnumerator Route()
        {
            int i = 0, dir = 1;
            while (true)
            {
                i += dir;
                if (i <= 0 || i >= Stops.Length - 1) dir = -dir;
                i = Mathf.Clamp(i, 0, Stops.Length - 1);
                yield return walker.WalkTo(new Vector3(Stops[i], F2, HallZ), Slow / walker.speed);
                yield return Listen(Random.Range(2.5f, 4f));
            }
        }

        /// Dừng nghe ngóng: đầu quét trái phải chậm.
        IEnumerator Listen(float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                if (rig != null) rig.headTurn = new Vector2(8, Mathf.Sin(t * 1.4f) * 55);
                yield return null;
            }
            if (rig != null) rig.headTurn = Vector2.zero;
        }

        void Alert()
        {
            alerted = true;
            if (route != null) StopCoroutine(route);
            route = null;
            if (rig != null) rig.walkRate = 0;
            walker.lookAt = cam;
            if (lantern != null) lantern.raise = 1;
            GameUI.I.Say(S.PatrolWho, 1.6f);
        }

        void Resume()
        {
            alerted = false;
            walker.lookAt = null;
            if (rig != null) rig.headTurn = Vector2.zero;
            if (lantern != null) lantern.raise = 0;
            if (!GameUI.AutoAdvance) route = StartCoroutine(Route());
        }

        IEnumerator Catch()
        {
            catching = true;
            GM.Lock(true);
            // Ông bước sát tới, người chơi bị quay mặt về phía ông.
            var at = desmond.transform.position;
            var toward = player.position - at; toward.y = 0;
            if (toward.magnitude > 1) yield return walker.WalkTo(player.position - toward.normalized * 0.9f, 1.4f / walker.speed);
            var face = desmond.transform.position - player.position; face.y = 0;
            var r0 = player.rotation;
            for (float k = 0; k < 1; k += Time.deltaTime / 0.3f) { player.rotation = Quaternion.Slerp(r0, Quaternion.LookRotation(face), k); yield return null; }
            yield return GameUI.I.Line(S.Desmond, S.PatrolCatch);
            yield return GameUI.I.Fade(1, 0.6f);
            catches++;
            GM.Save.battery = Mathf.Max(GM.Save.battery, 0.35f);
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.SetPositionAndRotation(bedSpot.position, bedSpot.rotation);
            cc.enabled = true;
            lastPos = player.position;
            // Viên pin trên tủ đầu giường: ông ngầm giúp, đúng như cách ông vẫn chăm "bệnh nhân".
            if (catches <= 3) MansionGreybox.Battery(batteryParent, "caught" + catches, new Vector3(-8.5f - 0.05f * catches, 0.63f, 5.5f), 30 * catches);
            suspicion = 0;
            alerted = false;
            if (lantern != null) lantern.raise = 0;
            desmond.transform.SetPositionAndRotation(new Vector3(Stops[0], F2, HallZ), Quaternion.LookRotation(Vector3.left));
            walker.lookAt = null;
            yield return new WaitForSeconds(GameUI.AutoAdvance ? 0 : 1.2f);
            yield return GameUI.I.Fade(0, 1f);
            if (!Has("ch1.caught"))
            {
                GM.Save.SetFlag("ch1.caught");
                foreach (var l in S.PatrolWake) yield return GameUI.I.Line(S.Hans, l);
            }
            GM.Lock(false);
            catching = false;
            if (!GameUI.AutoAdvance) route = StartCoroutine(Route());
        }

        static float Flat(Vector3 d) { d.y = 0; return d.magnitude; }
    }
}
