using Rejection.Core;
using TMPro;
using UnityEngine;

namespace Rejection
{
    /// Bảng tỉ số dạng bệnh án kẹp trên cột truyền máu, quay về phía Hans.
    /// Chỉ ghi hai thứ: tỉ số ô đã chiếm, và mũi khâu từng ô đang mở (dấu X nét bút).
    public class ScoreChart : MonoBehaviour
    {
        const float BoardW = 0.24f, BoardH = 0.32f;
        // Mực tối trên giấy ngả vàng: nâu đen kiểu bút bi, số và mũi khâu đỏ sẫm.
        static readonly Color Ink = new Color(0.08f, 0.04f, 0.03f);
        static readonly Color BloodInk = new Color(0.4f, 0.02f, 0.03f);
        const float ColHans = -0.06f, ColOpp = 0.06f, RowTop = 0.012f, RowStep = 0.046f;

        TextMeshPro hansScore, oppScore, oppName;
        readonly Row[] rows = new Row[5];
        string last;

        class Row
        {
            public GameObject root;
            public TextMeshPro name, hansWord, oppWord;
            public GameObject[] hans = new GameObject[3], opp = new GameObject[3];
        }

        public static ScoreChart Create(Transform parent, Vector3 boardPos, TableArt art)
        {
            var root = new GameObject("ScoreChart").transform;
            root.SetParent(parent, false);

            // Cột truyền dịch cắm từ sàn, túi máu treo trên.
            var steel = new Color(0.5f, 0.52f, 0.54f);
            var poleBase = new Vector3(boardPos.x - 0.1f, -0.75f, boardPos.z + 0.06f);
            var poleTop = new Vector3(poleBase.x, 0.5f, poleBase.z);
            Placeholder.Segment(Placeholder.Shape(PrimitiveType.Cylinder, "IVPole", root, Vector3.zero, Vector3.one, steel).transform, poleBase, poleTop, 0.014f);
            var hook = poleTop + new Vector3(0.07f, -0.01f, 0);
            Placeholder.Segment(Placeholder.Shape(PrimitiveType.Cylinder, "IVArm", root, Vector3.zero, Vector3.one, steel).transform, poleTop, hook, 0.008f);
            Placeholder.Shape(PrimitiveType.Capsule, "BloodBag", root, hook + new Vector3(0, -0.07f, 0), new Vector3(0.08f, 0.06f, 0.03f), new Color(0.35f, 0.01f, 0.03f));

            // Bìa kẹp hồ sơ, xoay mặt về phía camera của Hans.
            var board = new GameObject("Clipboard").transform;
            board.SetParent(root, false);
            board.localPosition = boardPos;
            board.localRotation = Quaternion.Euler(-58, -28, 0);   // ngả ra sau, gần vuông góc với hướng nhìn
            var c = board.gameObject.AddComponent<ScoreChart>();
            Placeholder.Box("Board", board, new Vector3(0, -0.004f, 0), new Vector3(BoardW + 0.02f, 0.006f, BoardH + 0.02f), new Color(0.22f, 0.14f, 0.09f));
            var paper = Placeholder.FlatQuad("Paper", board, new Vector3(0, 0.0005f, -0.008f), new Vector2(BoardW, BoardH - 0.02f));
            Placeholder.SetTexture(paper, art != null ? art.chartPaper : null);
            Placeholder.SetColor(paper, new Color(0.72f, 0.67f, 0.58f));   // giấy cũ ngả vàng, không loá dưới đèn
            Placeholder.Box("Clip", board, new Vector3(0, 0.004f, BoardH / 2 - 0.004f), new Vector3(0.09f, 0.008f, 0.03f), steel);

            // Đèn rất nhẹ chỉ để giấy không chìm hẳn vào bóng tối.
            var lamp = new GameObject("ChartLight").AddComponent<Light>();
            lamp.transform.SetParent(board, false);
            lamp.transform.localPosition = new Vector3(0.02f, 0.25f, 0.02f);
            lamp.type = LightType.Point;
            lamp.range = 0.45f;
            lamp.intensity = 0.18f;
            lamp.color = new Color(1f, 0.85f, 0.65f);
            lamp.shadows = LightShadows.None;

            // Tỉ số: tên hai bên (Help Me, trang trí) trên số to (Garamond đậm).
            Placeholder.FlatText("HansName", board, new Vector3(ColHans, 0.002f, 0.118f), "NHAN", 0.022f, Ink, font: Placeholder.ScrawlFont, width: 0.1f);
            c.oppName = Placeholder.FlatText("OppName", board, new Vector3(ColOpp, 0.002f, 0.118f), "", 0.022f, BloodInk, font: Placeholder.ScrawlFont, width: 0.1f);
            c.hansScore = Placeholder.FlatText("HansScore", board, new Vector3(ColHans, 0.002f, 0.074f), "0", 0.06f, Ink, bold: true);
            c.oppScore = Placeholder.FlatText("OppScore", board, new Vector3(ColOpp, 0.002f, 0.074f), "0", 0.06f, BloodInk, bold: true);
            Placeholder.FlatText("Colon", board, new Vector3(0, 0.002f, 0.076f), ":", 0.05f, Ink, bold: true);
            Placeholder.Box("Rule", board, new Vector3(0, 0.0012f, 0.042f), new Vector3(BoardW * 0.85f, 0.0006f, 0.0018f), Ink);

            // Mỗi ô đang mở một dòng: tên ô ở giữa, mũi khâu vẽ thành dấu X hai bên.
            for (int i = 0; i < 5; i++)
            {
                var r = new Row { root = new GameObject("Row" + i) };
                r.root.transform.SetParent(board, false);
                r.root.transform.localPosition = new Vector3(0, 0.002f, RowTop - i * RowStep);
                r.name = Placeholder.FlatText("Name", r.root.transform, Vector3.zero, "", 0.022f, Ink, bold: true, width: 0.06f);
                for (int k = 0; k < 3; k++)
                {
                    r.hans[k] = Cross(r.root.transform, new Vector3(ColHans - 0.022f + k * 0.022f, 0, 0), Ink);
                    r.opp[k] = Cross(r.root.transform, new Vector3(ColOpp - 0.022f + k * 0.022f, 0, 0), BloodInk);
                }
                r.hansWord = Placeholder.FlatText("HansWord", r.root.transform, new Vector3(ColHans, 0, 0), "GIỮ", 0.024f, Ink, bold: true);
                r.oppWord = Placeholder.FlatText("OppWord", r.root.transform, new Vector3(ColOpp, 0, 0), "MẤT", 0.024f, BloodInk, bold: true);
                r.root.SetActive(false);
                c.rows[i] = r;
            }
            return c;
        }

        /// Dấu X nét bút: hai vạch chéo nằm trên mặt giấy. Mũi chưa có thì hiện chấm mờ.
        static GameObject Cross(Transform parent, Vector3 pos, Color ink)
        {
            var x = new GameObject("X");
            x.transform.SetParent(parent, false);
            x.transform.localPosition = pos;
            foreach (var yaw in new[] { 45f, -45f })
                Placeholder.Box("Stroke", x.transform, new Vector3(0, -0.0006f, 0), new Vector3(0.018f, 0.0005f, 0.0028f), ink)
                    .transform.localRotation = Quaternion.Euler(0, yaw, 0);
            return x;
        }

        public void Refresh(MatchState st, string opponentName)
        {
            string opp = opponentName.ToUpperInvariant();
            string key = $"{opp}|{st.CapturedBy(Side.Player)}|{st.CapturedBy(Side.Opponent)}";
            foreach (var sl in st.Slots) key += $"|{sl.Open}{sl.Owner}{sl.StitchesOf(Side.Player)}{sl.StitchesOf(Side.Opponent)}";
            if (key == last) return;
            last = key;

            oppName.text = opp;
            hansScore.text = st.CapturedBy(Side.Player).ToString();
            oppScore.text = st.CapturedBy(Side.Opponent).ToString();
            int row = 0;
            foreach (var sl in st.Slots)
            {
                if (!sl.Open || row >= rows.Length) continue;
                var r = rows[row++];
                r.root.SetActive(true);
                r.name.text = PartName(sl.Slot);
                Cell(r.hans, r.hansWord, sl.Owner == Side.Player, sl.StitchesOf(Side.Player));
                Cell(r.opp, r.oppWord, sl.Owner == Side.Opponent, sl.StitchesOf(Side.Opponent));
            }
            for (; row < rows.Length; row++) rows[row].root.SetActive(false);
        }

        /// Ô đã chiếm thì ghi chữ (GIỮ/MẤT), chưa thì vẽ số dấu X bằng số mũi khâu.
        static void Cell(GameObject[] crosses, TextMeshPro word, bool owned, int stitches)
        {
            word.gameObject.SetActive(owned);
            for (int k = 0; k < crosses.Length; k++) crosses[k].SetActive(!owned && k < stitches);
        }

        static string PartName(BodySlot s) => s switch
        {
            BodySlot.Hand => "TAY", BodySlot.Tongue => "LƯỠI", BodySlot.Eye => "MẮT", BodySlot.Leg => "CHÂN", _ => "TIM",
        };
    }
}
