using System;
using System.Collections.Generic;
using System.Linq;

namespace Rejection.Core
{
    public interface IOpponentBrain
    {
        /// Gọi đầu Planning, trước khi bên kia đặt bài. Không được nhìn bài úp hay tay bài của bên kia.
        List<Placement> Plan(MatchEngine engine, Side me);
    }

    /// AI luật đơn giản: vét cạn mọi cách đặt hợp lệ (tay ≤ 7 lá nên rẻ), chọn cách điểm cao nhất.
    public class RuleBasedBrain : IOpponentBrain
    {
        readonly float aggression, noise;
        readonly Random rng;

        public RuleBasedBrain(float aggression, float noise, int seed)
        {
            this.aggression = aggression; this.noise = noise; rng = new Random(seed);
        }

        public RuleBasedBrain(OpponentData d, int seed) : this(d.aggression, d.noise, seed) { }

        public List<Placement> Plan(MatchEngine engine, Side me)
        {
            var st = engine.State;
            var self = st.Get(me);
            var hand = self.Hand.Where(c => c.Data.PlayableBy(me)).ToList();
            var slots = st.PlayableSlots().Select(s => s.Slot).ToList();
            var best = new List<Placement>();
            if (slots.Count == 0) return best;

            double bestScore = Score(engine, me, best, slots) + rng.NextDouble() * noise;
            var cur = new List<Placement>();
            int limit = engine.CardLimit(me) - self.CardsPlayed;

            void Search(int from, int energy)
            {
                for (int i = from; i < hand.Count; i++)
                {
                    var c = hand[i];
                    if (c.Data.heartCost > energy) continue;
                    foreach (var slot in slots)
                    {
                        cur.Add(new Placement(c.Uid, slot));
                        double sc = Score(engine, me, cur, slots) + rng.NextDouble() * noise;
                        if (sc > bestScore) { bestScore = sc; best = new List<Placement>(cur); }
                        if (cur.Count < limit) Search(i + 1, energy - c.Data.heartCost);
                        cur.RemoveAt(cur.Count - 1);
                    }
                }
            }
            Search(0, self.Heartbeats);
            return best;
        }

        double Score(MatchEngine e, Side me, List<Placement> plan, List<BodySlot> slots)
        {
            var st = e.State;
            var foe = me.Other();
            var hand = st.Get(me).Hand;
            bool foeHasCards = st.Get(foe).Hand.Count > 0;
            double total = 0;
            foreach (var slot in slots)
            {
                var ss = st.Slot(slot);
                double mine = ss.StitchesOf(me), threat = ss.StitchesOf(foe);
                double power = e.SlotPower(ss, me);   // lá đã đặt sẵn (vd. bài nhiễm tự đánh)
                double bonus = 0;
                foreach (var p in plan)
                {
                    if (p.Slot != slot) continue;
                    var d = hand.First(c => c.Uid == p.CardUid).Data;
                    power += e.EffectivePower(d, me, slot);
                    switch (d.effect)
                    {
                        case EffectType.ReduceOpponentPower: power += Math.Max(1, d.effectValue); break;
                        case EffectType.RemoveOpponentStitch: bonus += threat > 0 ? 0.9 + 0.3 * threat : -0.3; break;
                        case EffectType.PeekOpponentHand: bonus += 0.05; break;
                    }
                    bonus -= 0.03;   // giữ bài cho vòng sau nếu không lợi gì
                }
                double weight = 1 + 0.6 * mine + 0.6 * threat
                                + (me == Side.Opponent && slot == st.Config.OpponentSlot ? 0.3 : 0);
                double expected = foeHasCards ? (2.5 / slots.Count + 0.5 * threat) * (1.2 - 0.4 * aggression) : 0;
                double pWin = power <= 0 ? 0 : Math.Min(1, Math.Max(0, 0.5 + (power - expected) * 0.25));
                total += weight * pWin + bonus;
            }
            return total;
        }
    }

    /// Tutorial của Lok: chạy nước đi theo kịch bản, hết kịch bản thì giao cho fallback.
    public class ScriptedBrain : IOpponentBrain
    {
        readonly TutorialScriptData script;
        readonly IOpponentBrain fallback;

        public ScriptedBrain(TutorialScriptData script, IOpponentBrain fallback)
        {
            this.script = script; this.fallback = fallback;
        }

        public bool IsScripted(int round) => script != null && round - 1 < script.rounds.Count;

        public IReadOnlyList<string> CuesFor(int round) =>
            IsScripted(round) ? script.rounds[round - 1].cues : (IReadOnlyList<string>)Array.Empty<string>();

        public List<Placement> Plan(MatchEngine engine, Side me)
        {
            int round = engine.State.Round;
            if (!IsScripted(round)) return fallback.Plan(engine, me);
            var used = new HashSet<int>();
            var result = new List<Placement>();
            foreach (var play in script.rounds[round - 1].plays)
            {
                var card = engine.State.Get(me).Hand.FirstOrDefault(c => c.Data.id == play.cardId && !used.Contains(c.Uid));
                if (card == null) continue;
                used.Add(card.Uid);
                result.Add(new Placement(card.Uid, play.slot));
            }
            return result;
        }
    }

    public static class MatchLoop
    {
        /// Đặt các nước của brain vào engine; nước không hợp lệ bị bỏ qua.
        public static List<MatchEvent> ApplyPlan(MatchEngine e, Side side, List<Placement> plan)
        {
            var ev = new List<MatchEvent>();
            foreach (var p in plan) ev.AddRange(e.Place(side, p.CardUid, p.Slot));
            return ev;
        }

        /// Chạy hết trận giữa hai brain. Trả null nếu quá maxRounds (trận bị kẹt).
        public static Side? PlayToEnd(MatchEngine e, IOpponentBrain player, IOpponentBrain opponent,
            int maxRounds = 200, Action<List<MatchEvent>> log = null)
        {
            var ev = e.State.Phase == MatchPhase.NotStarted ? e.Start() : new List<MatchEvent>();
            log?.Invoke(ev);
            while (e.State.Phase != MatchPhase.Ended)
            {
                if (e.State.Round > maxRounds) return null;
                ev = ApplyPlan(e, Side.Opponent, opponent.Plan(e, Side.Opponent));
                ev.AddRange(ApplyPlan(e, Side.Player, player.Plan(e, Side.Player)));
                ev.AddRange(e.Resolve());
                log?.Invoke(ev);
            }
            return e.State.Winner;
        }
    }
}
