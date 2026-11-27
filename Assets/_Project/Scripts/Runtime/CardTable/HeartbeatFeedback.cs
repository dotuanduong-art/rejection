using UnityEngine;

namespace Rejection
{
    /// Nhịp tim còn lại, không dùng số: mỗi chu kỳ đập N nhịp (N = Nhịp tim còn) và N ống máu chớp theo.
    public class HeartbeatFeedback : MonoBehaviour
    {
        const float Cycle = 1.8f, BeatGap = 0.28f;

        public AudioClip beatClip;
        public int Remaining { get; private set; }

        GameObject[] lamps;
        AudioSource source;
        int max;
        float cycleStart;
        int beatsPlayed;

        static readonly Color Off = new Color(0.12f, 0.05f, 0.05f);
        static readonly Color Dim = new Color(0.45f, 0.08f, 0.08f);
        static readonly Color On = new Color(1f, 0.25f, 0.2f);

        public static HeartbeatFeedback Create(Transform parent, Vector3 localPos, int lampCount)
        {
            var go = new GameObject("Heartbeat");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var h = go.AddComponent<HeartbeatFeedback>();
            h.source = go.AddComponent<AudioSource>();
            h.source.playOnAwake = false;
            h.lamps = new GameObject[lampCount];
            // Giá ống nghiệm: mỗi nhịp tim còn lại là một ống máu; tiêu nhịp nào thì ống đó cạn.
            float w = lampCount * 0.035f + 0.02f;
            Placeholder.Box("Rack", go.transform, new Vector3(0, 0.006f, 0), new Vector3(w, 0.012f, 0.04f), new Color(0.16f, 0.1f, 0.07f));
            Placeholder.Box("RackBack", go.transform, new Vector3(0, 0.03f, 0.016f), new Vector3(w, 0.05f, 0.006f), new Color(0.16f, 0.1f, 0.07f));
            for (int i = 0; i < lampCount; i++)
            {
                float x = (i - (lampCount - 1) / 2f) * 0.035f;
                Placeholder.Shape(PrimitiveType.Cylinder, "Glass" + i, go.transform, new Vector3(x, 0.036f, 0), new Vector3(0.02f, 0.03f, 0.02f), new Color(0.55f, 0.6f, 0.6f));
                Placeholder.Shape(PrimitiveType.Cylinder, "Cork" + i, go.transform, new Vector3(x, 0.07f, 0), new Vector3(0.017f, 0.006f, 0.017f), new Color(0.45f, 0.32f, 0.2f));
                h.lamps[i] = Placeholder.Shape(PrimitiveType.Cylinder, "Blood" + i, go.transform, new Vector3(x, 0.034f, 0), new Vector3(0.021f, 0.026f, 0.021f), Off);
            }
            return h;
        }

        public void Set(int remaining, int maxThisRound)
        {
            if (remaining != Remaining) { cycleStart = Time.time; beatsPlayed = 0; }
            Remaining = remaining;
            max = Mathf.Min(maxThisRound, lamps.Length);
        }

        void Update()
        {
            float t = Time.time - cycleStart;
            if (t > Cycle) { cycleStart = Time.time; beatsPlayed = 0; t = 0; }
            int beat = Mathf.FloorToInt(t / BeatGap);
            bool flash = beat < Remaining && (t % BeatGap) < 0.12f;
            if (beat < Remaining && beat >= beatsPlayed)
            {
                beatsPlayed = beat + 1;
                if (beatClip != null) source.PlayOneShot(beatClip);
            }
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i].SetActive(i < max);
                bool full = i < Remaining;
                Placeholder.SetColor(lamps[i], !full ? Off : (flash ? On : Dim));
                // Ống cạn chỉ còn cặn dưới đáy.
                float hgt = full ? 0.026f : 0.005f;
                lamps[i].transform.localScale = new Vector3(0.021f, hgt, 0.021f);
                lamps[i].transform.localPosition = new Vector3(lamps[i].transform.localPosition.x, 0.012f + hgt, 0);
            }
        }
    }
}
