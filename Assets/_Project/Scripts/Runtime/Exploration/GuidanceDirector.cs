using UnityEngine;

namespace Rejection
{
    /// Dẫn dắt không HUD (PLAN A2): mục tiêu hiện tại suy ra từ flag; kẹt lâu trên đường chính thì Nhân tự nghĩ ra gợi ý,
    /// mơ hồ trước (90 giây), cụ thể hơn sau (3 phút), cuối cùng (5 phút) tiếng hát ru vọng ra từ đúng chỗ cần đến.
    /// Ghi log [metrics] thời gian mỗi mục tiêu và số gợi ý đã bật, để playtest có số đo.
    public class GuidanceDirector : MonoBehaviour
    {
        public AudioClip beaconClip;

        public struct Goal
        {
            public string id, thought;
            public string[] hints;   // [0] mơ hồ, [1] cụ thể
            public Vector3 target;
        }

        /// Câu "việc đang nghĩ tới" cho nhật ký (menu tạm dừng).
        public static string Thought { get; private set; } = "";

        static readonly float[] Tiers = { 90, 180, 300 };
        string current;
        float since;
        int tier, hintsTotal;
        AudioSource beacon;

        static bool Has(string f) => GameManager.Instance.Save.HasFlag(f);

        /// Đường chính chương 1. null = đang trong cảnh / không có gì để dẫn.
        public static Goal? Current()
        {
            if (GameManager.Instance == null || GameManager.Instance.Save == null) return null;
            if (!Has("ch1.intro_done")) return null;
            if (!Has("ch1.match1_done"))
            {
                if (!Has("ch1.fridge_open"))
                    return new Goal
                    {
                        id = "find_food", target = new Vector3(12.3f, 1.2f, 3.2f),
                        thought = "Đói quá. Phải tìm cái gì ăn.",
                        hints = new[] { "Nhà to thế này... chắc phải có bếp đâu đó.", "Có mùi gì đó... từ cuối hành lang phía sau." },
                    };
                return new Goal
                {
                    id = "apple", target = new Vector3(9.6f, 0.9f, 4.9f),
                    thought = "Quả táo trên bàn bếp. Mình đói lả rồi.",
                    hints = new[] { "Bụng réo từng cơn.", "Chỉ là một quả táo thôi mà." },
                };
            }
            if (Has("ch1.woke") && !Has("ch1.saw_shoes"))
                return new Goal
                {
                    id = "bang", target = new Vector3(-11, 4.6f, 2.5f),
                    thought = "Tiếng RẦM trên tầng hai. Có ai đó... hay cái gì đó.",
                    hints = new[] { "Tiếng đó... ở trên lầu.", "Phía cuối... có cánh cửa đang hé." },
                };
            if (Has("ch1.saw_shoes") && !Has("ch1.took_pill"))
                return new Goal
                {
                    id = "pill", target = new Vector3(-8.4f, 0.8f, 5.6f),
                    thought = "Ông ta đứng ngoài cửa, chờ mình uống thuốc.",
                    hints = new[] { "Ông ta vẫn đứng đó.", "...Mình mệt quá rồi." },
                };
            return null;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Save == null) return;
            var g = Current();
            string id = g?.id;
            if (id != current)
            {
                if (current != null) Debug.Log($"[metrics] {current}: {since:0}s, gợi ý {tier}");
                current = id;
                since = 0;
                tier = 0;
                if (beacon != null) Destroy(beacon.gameObject);
            }
            Thought = g?.thought ?? "";
            if (g == null || gm.Busy) return;   // thời gian kẹt chỉ tính lúc đang tự đi
            since += Time.deltaTime;
            if (tier >= Tiers.Length || since < Tiers[tier]) return;
            if (tier < 2) GameUI.I.Say($"<i>{g.Value.hints[tier]}</i>", 4);
            else if (beaconClip != null)
            {
                beacon = new GameObject("GuideBeacon").AddComponent<AudioSource>();
                beacon.transform.SetParent(transform, false);
                beacon.transform.position = g.Value.target;
                beacon.clip = beaconClip;
                beacon.loop = true;
                beacon.spatialBlend = 1;
                beacon.minDistance = 1.5f;
                beacon.maxDistance = 25;
                beacon.rolloffMode = AudioRolloffMode.Linear;
                beacon.volume = 0.8f;
                beacon.Play();
            }
            tier++;
            hintsTotal++;
            Debug.Log($"[metrics] {g.Value.id}: gợi ý bậc {tier} sau {since:0}s (tổng {hintsTotal})");
        }
    }
}
