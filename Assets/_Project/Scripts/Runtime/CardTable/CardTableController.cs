using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Nối MatchEngine (logic thuần) với bàn 3D. Vị trí mọi lá suy ra từ state (Relayout);
    /// sự kiện từ engine chỉ dùng để phát hoạt ảnh theo thứ tự.
    /// Gốc của object này = tâm mặt bàn, trục +Z hướng về phía đối thủ.
    public class CardTableController : MonoBehaviour
    {
        [Header("Data")]
        public ChapterData chapter;
        public CardDatabase database;
        public MatchRulesData rules;
        public bool useTutorial = true;
        [Tooltip("0 = ngẫu nhiên mỗi lần chơi")] public int seed;

        [Header("Art mặt sau (để trống được)")]
        public Texture2D cardBack;
        [Tooltip("Đánh số theo FriendId: 0 None, 1 Loc, 2 My, 3 Thien, 4 Vy, 5 An")]
        public Texture2D[] infectedBacks = new Texture2D[6];

        [Header("Texture bàn (để trống được)")]
        public TableArt art;

        [Header("Audio (để trống được)")]
        public AudioClip heartbeatClip, knockClip, flipClip, stitchClip, drawClip;

        public event Action<MatchState> MatchFinished;

        public MatchEngine Engine { get; private set; }
        public bool AcceptingInput { get; private set; }
        // Luôn hiện số: người mới phải thấy lá nào mạnh hơn (bỏ quyết định Q14 "Ch1 không số").
        public bool ShowNumbers => true;
        public IReadOnlyList<SlotView> Slots => slots;

        readonly Dictionary<int, CardView> views = new Dictionary<int, CardView>();
        readonly SlotView[] slots = new SlotView[5];
        Transform deckPile, discardPile, cardsRoot;
        Vector3 deckPos, discardPos;
        OpponentPuppet puppet;
        HeartbeatFeedback heart;
        ScoreChart chart;
        BloodJar blood;
        IOpponentBrain brain;
        ScriptedBrain scripted;
        AudioSource sfx;
        bool commitRequested;
        int roundMaxHeartbeats;

        // Bố cục (m), tính từ tâm mặt bàn.
        static readonly Vector3 HandCenter = new Vector3(0, 0.09f, -0.24f);
        static readonly Vector3 OppHandCenter = new Vector3(0, 0.01f, 0.38f);
        const float SlotSpacing = 0.25f;

        void Awake()
        {
            sfx = gameObject.AddComponent<AudioSource>();
            Placeholder.BodyFont = art != null ? art.bodyFont : null;
            Placeholder.ScrawlFont = art != null ? art.scrawlFont : null;
            CardView.BackArt = cardBack;
            CardView.InfectedBackArt = infectedBacks;
            DreamTableDressing.Build(transform, art, SlotSpacing);
            for (int i = 0; i < 5; i++)
                slots[i] = SlotView.Create((BodySlot)i, transform, new Vector3((i - 2) * SlotSpacing, 0.005f, 0), art);
            blood = BloodJar.Create(transform, new Vector3(0.74f, 0, 0.16f));
            chart = ScoreChart.Create(transform, new Vector3(-0.64f, 0.145f, 0.36f), art);
            heart = HeartbeatFeedback.Create(transform, new Vector3(-0.42f, 0, -0.28f), 4);
            heart.beatClip = heartbeatClip;
            deckPos = transform.TransformPoint(new Vector3(0.52f, 0, 0.36f));
            discardPos = transform.TransformPoint(new Vector3(-0.52f, 0, 0.36f));
            deckPile = Placeholder.Box("Deck", transform, new Vector3(0.52f, 0, 0.36f), new Vector3(CardView.Width, 0.001f, CardView.Length), new Color(0.22f, 0.12f, 0.1f)).transform;
            if (cardBack != null) { Placeholder.SetColor(deckPile.gameObject, Color.white); Placeholder.SetTexture(deckPile.gameObject, cardBack); }
            discardPile = Placeholder.Box("Discard", transform, new Vector3(-0.52f, 0, 0.36f), new Vector3(CardView.Width, 0.001f, CardView.Length), new Color(0.3f, 0.25f, 0.22f)).transform;
            // Chồng bỏ: mặt sau sẫm lại như đã thấm máu.
            if (cardBack != null) { Placeholder.SetColor(discardPile.gameObject, new Color(0.45f, 0.3f, 0.3f)); Placeholder.SetTexture(discardPile.gameObject, cardBack); }
            // Nút gõ bàn của Hans: búa phản xạ bên phải.
            DreamTableDressing.Knocker(transform, new Vector3(0.42f, 0.012f, -0.28f));
            puppet = OpponentPuppet.Create(transform, new Vector3(0, -0.3f, 0.85f), art);
            puppet.knockClip = knockClip;
            cardsRoot = new GameObject("Cards").transform;
            cardsRoot.SetParent(transform, false);
        }

        void Start()
        {
            if (chapter == null || database == null)
            {
                Debug.LogError("[Rejection] CardTableController thiếu ChapterData/CardDatabase");
                return;
            }
            if (chapter.opponent != null) puppet.breathing = chapter.opponent.breathing;
            StartCoroutine(RunMatch());
        }

        // ───────────── Vòng lặp trận ─────────────

        IEnumerator RunMatch()
        {
            // Chạy qua Boot thì dùng save thật; mở thẳng scene DreamTable (dev/test) thì dùng save mới.
            var save = GameManager.Instance != null ? GameManager.Instance.Save : SaveData.NewGame(chapter, rules);
            int s = seed != 0 ? seed : Environment.TickCount;
            var cfg = CampaignRules.BuildMatch(save, chapter, rules, database, s);
            if (!useTutorial) cfg.DeckTopOrder.Clear();
            Engine = new MatchEngine(cfg);
            brain = new RuleBasedBrain(chapter.opponent, s + 1);
            if (useTutorial && chapter.opponent.tutorial != null) brain = scripted = new ScriptedBrain(chapter.opponent.tutorial, brain);

            var st = Engine.State;
            for (int i = 0; i < 5; i++) slots[i].SetOpen(st.Slots[i].Open);

            var ev = Engine.Start();
            foreach (var sl in st.Slots)
                foreach (Side side in new[] { Side.Player, Side.Opponent })
                    slots[(int)sl.Slot].SetStitches(side, sl.StitchesOf(side));

            while (true)
            {
                // Thoại của chương (lựa chọn với Lok) chen vào đầu vòng, trước khi chia bài.
                if (GameManager.Instance != null) yield return GameManager.Instance.MatchBeat(st.Round);
                var cues = scripted != null ? scripted.CuesFor(st.Round) : Array.Empty<string>();
                if (cues.Contains("deal")) StartCoroutine(puppet.Deal(deckPos));
                yield return Play(ev);
                if (st.Phase == MatchPhase.Ended) break;

                if (cues.Contains("show_drawn")) yield return ShowLastOpponentDraw(ev);

                var plan = brain.Plan(Engine, Side.Opponent);
                yield return Play(MatchLoop.ApplyPlan(Engine, Side.Opponent, plan));
                if (cues.Contains("push_card") && plan.Count > 0)
                    yield return puppet.Push(slots[(int)plan[0].Slot].transform.position);

                commitRequested = false;
                AcceptingInput = true;
                roundMaxHeartbeats = st.Get(Side.Player).Heartbeats;
                UpdateHeart();
                while (!commitRequested) yield return null;
                AcceptingInput = false;

                yield return puppet.Knock();
                Play(knockClip);
                yield return new WaitForSeconds(0.2f);
                ev = Engine.Resolve();
            }

            MatchFinished?.Invoke(st);
            Debug.Log($"[Rejection] Match ended. Winner: {st.Winner} after {st.Round} rounds");
        }

        IEnumerator ShowLastOpponentDraw(List<MatchEvent> ev)
        {
            var last = ev.LastOrDefault(e => e.Type == MatchEventType.Drew && e.Side == Side.Opponent);
            if (last != null && views.TryGetValue(last.Card.Uid, out var v)) yield return puppet.Show(v, 1.6f);
        }

        IEnumerator Play(List<MatchEvent> events)
        {
            foreach (var e in events)
            {
                float wait = 0;
                CardView v = e.Card != null && views.TryGetValue(e.Card.Uid, out var found) ? found : null;
                switch (e.Type)
                {
                    case MatchEventType.Drew:
                    case MatchEventType.InfectedAutoPlay:
                        Spawn(e.Card);
                        Play(drawClip);
                        wait = 0.12f;
                        break;
                    case MatchEventType.Placed when e.Side == Side.Opponent:
                        wait = 0.3f;
                        break;
                    case MatchEventType.Revealed:
                        if (v != null && !v.FaceUp) { Play(flipClip); yield return v.Flip(true); }
                        break;
                    case MatchEventType.SlotPower:
                        wait = 0.6f;   // để kịp nhìn Sức trên các lá vừa lật
                        break;
                    case MatchEventType.StitchAdded:
                    case MatchEventType.StitchRemoved:
                        slots[(int)e.Slot].SetStitches(e.Side, e.Value);
                        Play(stitchClip);
                        wait = 0.5f;
                        break;
                    case MatchEventType.Captured:
                        slots[(int)e.Slot].SetCaptured(e.Side);
                        wait = 1.0f;
                        break;
                    case MatchEventType.Infected:
                        v?.RefreshInfection();
                        wait = 0.6f;
                        break;
                    case MatchEventType.Peeked when e.Side == Side.Player && v != null:
                        yield return puppet.Show(v, 1.2f);
                        break;
                    case MatchEventType.Discarded:
                        if (v != null) { v.TargetPos = discardPos; Despawn(v, 0.35f); }
                        wait = 0.05f;
                        break;
                    case MatchEventType.ToDeckBottom:
                        if (v != null) { v.SetFace(false); v.TargetPos = deckPos; Despawn(v, 0.35f); }
                        wait = 0.1f;
                        break;
                    case MatchEventType.RoundStarted:
                        wait = 0.3f;
                        break;
                }
                if (e.Type != MatchEventType.Revealed) Relayout();
                if (wait > 0) yield return new WaitForSeconds(wait);
            }
            Relayout();
            yield return new WaitForSeconds(0.2f);
        }

        // ───────────── Lệnh từ TableInput ─────────────

        public bool TryPlace(CardView v, BodySlot slot)
        {
            if (!AcceptingInput) return false;
            bool ok = Engine.Place(Side.Player, v.Card.Uid, slot).Count > 0;
            Relayout();
            UpdateHeart();
            return ok;
        }

        public bool TryUnplace(CardView v)
        {
            if (!AcceptingInput) return false;
            bool ok = Engine.Unplace(Side.Player, v.Card.Uid).Count > 0;
            Relayout();
            UpdateHeart();
            return ok;
        }

        public bool IsInPlayerHand(CardView v) => Engine != null && Engine.State.Get(Side.Player).Hand.Contains(v.Card);

        public bool IsPlacedByPlayer(CardView v) =>
            Engine != null && Engine.State.Slots.Any(s => s.PlacedBy(Side.Player).Contains(v.Card) && !Engine.State.ForcedUids.Contains(v.Card.Uid));

        public void RequestCommit()
        {
            if (AcceptingInput) commitRequested = true;
        }

        // ───────────── Bố cục ─────────────

        public void Relayout()
        {
            if (Engine == null) return;
            var st = Engine.State;
            LayoutHand(st.Get(Side.Player).Hand, HandCenter, Quaternion.Euler(-50, 0, 0), faceUp: true, spacing: 0.12f);
            LayoutHand(st.Get(Side.Opponent).Hand, OppHandCenter, Quaternion.identity, faceUp: false, spacing: 0.07f);
            foreach (var sl in st.Slots)
                foreach (Side side in new[] { Side.Player, Side.Opponent })
                {
                    var list = sl.PlacedBy(side);
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (!views.TryGetValue(list[i].Uid, out var v) || v.Dragging) continue;
                        var (pos, rot) = slots[(int)sl.Slot].CardPose(side, i);
                        v.TargetPos = pos;
                        v.TargetRot = rot;
                    }
                }
            foreach (var v in views.Values) v.SetNumbers(ShowNumbers);
            deckPile.localScale = new Vector3(CardView.Width, 0.001f + st.Deck.DrawPile.Count * 0.0015f, CardView.Length);
            discardPile.localScale = new Vector3(CardView.Width, 0.001f + st.Deck.DiscardPile.Count * 0.0015f, CardView.Length);
            blood.Set(st.Get(Side.Player).Hp, st.Get(Side.Player).MaxHp);
            chart.Refresh(st, chapter.opponent != null ? chapter.opponent.displayName : "?");
        }

        void LayoutHand(List<CardInstance> hand, Vector3 center, Quaternion rot, bool faceUp, float spacing)
        {
            for (int i = 0; i < hand.Count; i++)
            {
                if (!views.TryGetValue(hand[i].Uid, out var v) || v.Dragging) continue;
                float x = (i - (hand.Count - 1) / 2f) * spacing;
                float fan = (i - (hand.Count - 1) / 2f) * 3f;
                v.TargetPos = transform.TransformPoint(center + new Vector3(x, Mathf.Abs(x) * -0.08f, i * 0.002f));
                v.TargetRot = transform.rotation * rot * Quaternion.Euler(0, -fan, 0);
                if (v.FaceUp != faceUp) v.SetFace(faceUp);
            }
        }

        void Spawn(CardInstance c)
        {
            if (views.ContainsKey(c.Uid)) return;
            var v = CardView.Spawn(c, cardsRoot, deckPos + Vector3.up * 0.03f, ShowNumbers);
            v.TargetRot = transform.rotation;
            views[c.Uid] = v;
        }

        void Despawn(CardView v, float delay)
        {
            views.Remove(v.Card.Uid);
            Destroy(v.gameObject, delay);
        }

        void UpdateHeart()
        {
            var p = Engine.State.Get(Side.Player);
            heart.Set(p.Heartbeats, roundMaxHeartbeats);
        }

        void Play(AudioClip clip)
        {
            if (clip != null) sfx.PlayOneShot(clip);
        }
    }
}
