using UnityEngine;

namespace Rejection
{
    /// Dẫn dắt không HUD (PLAN A2): mục tiêu hiện tại suy ra từ flag; kẹt lâu trên đường chính thì Nhân tự nghĩ ra gợi ý,
    /// mơ hồ trước (90 giây), cụ thể hơn sau (3 phút), cuối cùng (5 phút) tiếng hát ru vọng ra từ đúng chỗ cần đến.
    /// Ghi log [metrics] thời gian mỗi mục tiêu và số gợi ý đã bật, để playtest có số đo.
    public class GuidanceDirector : MonoBehaviour
    {
        public AudioClip beaconClip, clockClip;

        public struct Goal
        {
            public string id, thought;
            public string[] hints;   // [0] mơ hồ, [1] cụ thể
            public Vector3 target;
            public bool clock;       // bậc 3 là tiếng tích tắc đồng hồ thay cho tiếng hát ru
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
            if (!Has("ch1.heard_loc"))
                return new Goal
                {
                    id = "find_friends", target = new Vector3(-8, 4.6f, 2),
                    thought = "Mấy đứa kia đang nằm ở đâu trong cái nhà này?",
                    hints = new[] { "Nhà to thế này... phòng ngủ chắc ở trên lầu.", "Cầu thang lớn ngoài sảnh dẫn lên tầng hai." },
                };
            if (!Has("ch1.cabinet_open") && !Has("ch1.shoebox"))
                return new Goal
                {
                    id = "cabinet", target = new Vector3(-8.92f, 2.1f, 5.2f), clock = true,
                    thought = "Tủ giày ngoài sảnh khóa số. \"Giờ ấy\"... là giờ nào?",
                    hints = new[] { Chapter1Story.LockHint1, Chapter1Story.LockHint2 },
                };
            if (!Has("ch1.shoebox"))
                return new Goal
                {
                    id = "shoebox", target = new Vector3(1.6f, 0.6f, -8.7f),
                    thought = "Lộc bị nhốt. Nó cứ nhắc đôi giày mình mua cho nó.",
                    hints = new[] { "Tủ mở rồi. Bên trong có gì?", "Cái hộp trong tủ giày, cạnh cửa chính." },
                };
            if (!Has("ch1.door_loc_open"))
                return new Goal
                {
                    id = "knock", target = new Vector3(-11, 4.6f, 2.8f),
                    thought = "Gõ ba cái là Lộc biết mình.",
                    hints = new[] { "Lộc vẫn đang chờ sau cánh cửa ấy.", "Gõ cửa ba cái. Như hồi bé." },
                };
            if (!Has("ch1.match1_done"))
                return new Goal
                {
                    id = "meet_loc", target = new Vector3(-11.3f, 4.6f, 7.5f),
                    thought = "Cửa phòng Lộc mở rồi.",
                    hints = new[] { "Lộc ở ngay trong đó.", "Vào đi. Nó đang đợi." },
                };
            if (Has("ch1.woke") && !Has("ch1.frag1"))
                return new Goal
                {
                    id = "pillow", target = new Vector3(-8.2f, 0.5f, 7.9f),
                    thought = "Lộc đi đâu mất rồi. Mình mệt quá, muốn nằm xuống một lát.",
                    hints = new[] { "Cái giường sắt dưới phòng khám.", "Cái gối trên giường... cộm cộm, có gì bên trong." },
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
            else if ((g.Value.clock ? clockClip : beaconClip) != null)
            {
                beacon = new GameObject("GuideBeacon").AddComponent<AudioSource>();
                beacon.transform.SetParent(transform, false);
                beacon.transform.position = g.Value.target;
                beacon.clip = g.Value.clock ? clockClip : beaconClip;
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
