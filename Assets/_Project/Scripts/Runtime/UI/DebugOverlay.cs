using System.Linq;
using System.Text;
using Rejection.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Rejection
{
    /// Chỉ cho dev: F1 hiện số và state trận (đồng thời bật số trên lá), R chơi lại khi trận đã xong.
    public class DebugOverlay : MonoBehaviour
    {
        public static bool Visible;
        public CardTableController table;

        void Awake()
        {
            if (table == null) table = GetComponent<CardTableController>();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.f1Key.wasPressedThisFrame)
            {
                Visible = !Visible;
                if (table != null) table.Relayout();
            }
            if (kb.rKey.wasPressedThisFrame && GameManager.Instance == null && table != null && table.Engine?.State.Phase == MatchPhase.Ended)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void OnGUI()
        {
            var e = table != null ? table.Engine : null;
            if (e == null) return;
            var st = e.State;
            if (st.Phase == MatchPhase.Ended)
                GUI.Label(new Rect(20, Screen.height - 40, 600, 30), $"[dev] Trận kết thúc: {(st.Winner == Side.Player ? "Hans thắng" : "Lok thắng")}. R để chơi lại.");
            if (!Visible) return;

            var sb = new StringBuilder();
            var p = st.Get(Side.Player); var o = st.Get(Side.Opponent);
            sb.AppendLine($"Vòng {st.Round}  phase {st.Phase}  nhận input {table.AcceptingInput}");
            sb.AppendLine($"Hans: ♥{p.Heartbeats}  lá {p.CardsPlayed}/{e.CardLimit(Side.Player)}  máu {p.Hp}/{p.MaxHp}");
            sb.AppendLine($"Lok:  ♥{o.Heartbeats}  lá {o.CardsPlayed}/{e.CardLimit(Side.Opponent)}  tay {o.Hand.Count}");
            sb.AppendLine($"Deck {st.Deck.DrawPile.Count}  bỏ {st.Deck.DiscardPile.Count}");
            foreach (var s in st.Slots.Where(s => s.Open))
                sb.AppendLine($"{s.Slot}: Hans {s.StitchesOf(Side.Player)} mũi, Lok {s.StitchesOf(Side.Opponent)} mũi" +
                              (s.Owner != null ? $"  [chiếm: {s.Owner}]" : "") +
                              $"  Sức đang úp Hans {e.SlotPower(s, Side.Player)}");
            sb.AppendLine("Tay Hans: " + string.Join(", ", p.Hand.Select(c => $"{c.Data.displayName}({c.Data.heartCost}/{c.Data.power})")));
            GUI.Box(new Rect(10, 10, 560, 24 + 18 * sb.ToString().Count(ch => ch == '\n')), GUIContent.none);
            GUI.Label(new Rect(18, 14, 550, 400), sb.ToString());
        }
    }
}
