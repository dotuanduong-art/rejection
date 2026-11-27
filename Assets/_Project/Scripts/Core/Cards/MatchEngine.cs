using System;
using System.Collections.Generic;
using System.Linq;

namespace Rejection.Core
{
    /// Luật trận bài. Không đọc input, không đọc thời gian: nhận lệnh, trả danh sách sự kiện.
    /// Vòng: [RoundStart + Draw] → Planning (Place/Unplace) → Resolve (lật, hiệu ứng, mũi, chiếm, thắng, dọn) → vòng sau.
    public class MatchEngine
    {
        public readonly MatchState State;
        readonly MatchRulesData rules;
        readonly Random rng;

        /// Lá Hans chọn đẩy xuống đáy khi quá giới hạn tay. Không đủ thì engine tự chọn lá yếu nhất.
        /// shortcut: UI chọn lá trước khi Resolve; nếu sau này cần hỏi giữa Resolve thì tách Cleanup thành phase riêng.
        public readonly List<int> PlayerOverflowChoice = new List<int>();

        public MatchEngine(MatchConfig config)
        {
            rules = config.Rules != null ? config.Rules : MatchRulesData.Default();
            rng = new Random(config.Seed);
            State = new MatchState(config, new Deck(config.Cards, rng));
        }

        public List<MatchEvent> Start()
        {
            if (State.Phase != MatchPhase.NotStarted) throw new InvalidOperationException("Match already started");
            var ev = new List<MatchEvent>();
            State.Deck.Shuffle();
            State.Deck.StackTop(State.Config.DeckTopOrder);

            foreach (var st in State.Config.InitialStitches)
            {
                var slot = State.Slot(st.Slot);
                slot.Stitches[(int)st.Side] = Math.Min(rules.stitchesToCapture - 1, slot.Stitches[(int)st.Side] + st.Count);
            }

            var p = State.Get(Side.Player);
            p.MaxHp = p.Hp = State.Config.PlayerMaxHp;
            State.Round = 1;
            BeginRound(ev, rules.openingHand);
            return ev;
        }

        // ───────────── Planning ─────────────

        public int CardLimit(Side side) => rules.cardsPerRound + SlotAbilities.ExtraCards(State, side);

        public bool CanPlace(Side side, CardInstance card, BodySlot slot, out string reason)
        {
            var s = State.Get(side);
            var st = State.Slot(slot);
            reason = null;
            if (State.Phase != MatchPhase.Planning) reason = "not planning";
            else if (card == null || !s.Hand.Contains(card)) reason = "not in hand";
            else if (!st.Playable) reason = "slot closed";
            else if (!card.Data.PlayableBy(side)) reason = "unplayable";
            else if (card.Data.heartCost > s.Heartbeats) reason = "no heartbeats";
            else if (s.CardsPlayed >= CardLimit(side)) reason = "card limit";
            return reason == null;
        }

        public List<MatchEvent> Place(Side side, int uid, BodySlot slot)
        {
            var ev = new List<MatchEvent>();
            var s = State.Get(side);
            var card = s.Hand.Find(c => c.Uid == uid);
            if (!CanPlace(side, card, slot, out _)) return ev;
            s.Hand.Remove(card);
            s.Heartbeats -= card.Data.heartCost;
            s.CardsPlayed++;
            State.Slot(slot).PlacedBy(side).Add(card);
            ev.Add(new MatchEvent { Type = MatchEventType.Placed, Side = side, Card = card, Slot = slot });
            return ev;
        }

        public List<MatchEvent> Unplace(Side side, int uid)
        {
            var ev = new List<MatchEvent>();
            if (State.Phase != MatchPhase.Planning || State.ForcedUids.Contains(uid)) return ev;
            foreach (var st in State.Slots)
            {
                var list = st.PlacedBy(side);
                var card = list.Find(c => c.Uid == uid);
                if (card == null) continue;
                list.Remove(card);
                var s = State.Get(side);
                s.Hand.Add(card);
                s.Heartbeats += card.Data.heartCost;
                s.CardsPlayed--;
                ev.Add(new MatchEvent { Type = MatchEventType.Unplaced, Side = side, Card = card, Slot = st.Slot });
                break;
            }
            return ev;
        }

        // ───────────── Resolve ─────────────

        public List<MatchEvent> Resolve()
        {
            if (State.Phase != MatchPhase.Planning) throw new InvalidOperationException("Not in planning");
            var ev = new List<MatchEvent>();
            var slots = State.PlayableSlots().ToList();
            var mod = new int[5, 2];

            foreach (var st in slots)
                foreach (Side side in Sides)
                    foreach (var c in st.PlacedBy(side))
                        ev.Add(new MatchEvent { Type = MatchEventType.Revealed, Side = side, Card = c, Slot = st.Slot });

            // 1. Thuốc, theo thứ tự ô, Hans trước. 2. Đau. (Q5)
            foreach (var st in slots)
                foreach (Side side in Sides)
                    foreach (var c in st.PlacedBy(side))
                        ApplyMedicine(ev, st, side, c, mod);
            foreach (var st in slots)
                foreach (var c in st.PlacedBy(Side.Player))
                    if (c.Data.effect == EffectType.SacrificeForPower)
                    {
                        mod[(int)st.Slot, 0] += c.Data.effectValue;
                        var p = State.Get(Side.Player);
                        p.Hp--;
                        ev.Add(new MatchEvent { Type = MatchEventType.Sacrificed, Side = Side.Player, Card = c, Slot = st.Slot, Value = p.Hp });
                    }

            // Lore: Hans đánh Ký ức.
            foreach (var st in slots)
                foreach (var c in st.PlacedBy(Side.Player))
                    if (c.Data.type == CardType.Memory && !string.IsNullOrEmpty(c.Data.loreId) && !State.LoreUnlocked.Contains(c.Data.loreId))
                    {
                        State.LoreUnlocked.Add(c.Data.loreId);
                        ev.Add(new MatchEvent { Type = MatchEventType.LoreUnlocked, Side = Side.Player, Card = c, Slot = st.Slot });
                    }

            // 3. So Sức, +1 mũi, chiếm ô.
            foreach (var st in slots)
            {
                int pp = Math.Max(0, SlotPower(st, Side.Player) + mod[(int)st.Slot, 0]);
                int op = Math.Max(0, SlotPower(st, Side.Opponent) + mod[(int)st.Slot, 1]);
                ev.Add(new MatchEvent { Type = MatchEventType.SlotPower, Slot = st.Slot, Value = pp, Value2 = op });
                if (pp == op) continue;
                var winner = pp > op ? Side.Player : Side.Opponent;
                int n = ++st.Stitches[(int)winner];
                ev.Add(new MatchEvent { Type = MatchEventType.StitchAdded, Side = winner, Slot = st.Slot, Value = n });
                if (n >= rules.stitchesToCapture) Capture(ev, st, winner);
            }

            // 4. Kiểm thắng.
            var result = CheckWinner();

            // 5. Dọn bàn.
            foreach (var st in State.Slots)
                foreach (Side side in Sides)
                {
                    foreach (var c in st.PlacedBy(side))
                    {
                        State.Deck.Discard(c);
                        ev.Add(new MatchEvent { Type = MatchEventType.Discarded, Side = side, Card = c, Slot = st.Slot });
                    }
                    st.PlacedBy(side).Clear();
                }
            State.ForcedUids.Clear();
            foreach (Side side in Sides) TrimHand(ev, side);
            PlayerOverflowChoice.Clear();

            if (result != null)
            {
                State.Winner = result;
                State.Phase = MatchPhase.Ended;
                ev.Add(new MatchEvent { Type = MatchEventType.MatchEnded, Side = result.Value });
                return ev;
            }

            State.Round++;
            BeginRound(ev, rules.drawPerRound);
            return ev;
        }

        /// Sức hiện tại của một bên ở ô (chưa tính Thuốc/Đau). AI dùng để chấm điểm.
        public int SlotPower(SlotState st, Side side)
        {
            int sum = 0;
            foreach (var c in st.PlacedBy(side)) sum += EffectivePower(c.Data, side, st.Slot);
            return sum;
        }

        /// Ký ức: chính chủ đánh vào ô của họ thì dùng ownerPower (GDD: Sức nhân đôi).
        public int EffectivePower(CardData d, Side side, BodySlot slot)
        {
            if (d.type == CardType.Memory && side == Side.Opponent
                && d.memoryOf == State.Config.OpponentFriend && slot == State.Config.OpponentSlot)
                return d.ownerPower;
            return d.power;
        }

        // ───────────── internals ─────────────

        static readonly Side[] Sides = { Side.Player, Side.Opponent };

        void BeginRound(List<MatchEvent> ev, int drawCount)
        {
            State.Phase = MatchPhase.Planning;
            ev.Add(new MatchEvent { Type = MatchEventType.RoundStarted, Value = State.Round });
            foreach (Side side in Sides)
            {
                var s = State.Get(side);
                s.Heartbeats = rules.heartbeatsPerRound + SlotAbilities.ExtraHeartbeats(State, side);
                s.CardsPlayed = 0;
            }
            foreach (Side side in Sides)
                for (int i = 0; i < drawCount; i++) DrawOne(ev, side);
        }

        void DrawOne(List<MatchEvent> ev, Side side)
        {
            var c = State.Deck.Draw(out bool reshuffled);
            if (reshuffled) ev.Add(new MatchEvent { Type = MatchEventType.Reshuffled });
            if (c == null) return;

            // Q6: Hans rút trúng bài nhiễm → tự úp cho đối thủ, miễn phí, không tính giới hạn lá.
            if (side == Side.Player && c.IsInfected)
            {
                var target = State.Slot(Friends.SlotOf(c.InfectedBy));
                if (!target.Playable) target = State.PlayableSlots().FirstOrDefault();
                if (target != null)
                {
                    target.PlacedBy(Side.Opponent).Add(c);
                    State.ForcedUids.Add(c.Uid);
                    ev.Add(new MatchEvent { Type = MatchEventType.InfectedAutoPlay, Side = Side.Opponent, Card = c, Slot = target.Slot });
                    return;
                }
            }
            State.Get(side).Hand.Add(c);
            ev.Add(new MatchEvent { Type = MatchEventType.Drew, Side = side, Card = c });
        }

        void ApplyMedicine(List<MatchEvent> ev, SlotState st, Side side, CardInstance c, int[,] mod)
        {
            var other = side.Other();
            switch (c.Data.effect)
            {
                case EffectType.RemoveOpponentStitch:
                    int before = st.Stitches[(int)other];
                    st.Stitches[(int)other] = Math.Max(0, before - Math.Max(1, c.Data.effectValue));
                    if (before > 0)
                        ev.Add(new MatchEvent { Type = MatchEventType.StitchRemoved, Side = other, Card = c, Slot = st.Slot, Value = st.Stitches[(int)other] });
                    break;
                case EffectType.ReduceOpponentPower:
                    mod[(int)st.Slot, (int)other] -= Math.Max(1, c.Data.effectValue);
                    ev.Add(new MatchEvent { Type = MatchEventType.PowerReduced, Side = other, Card = c, Slot = st.Slot, Value = c.Data.effectValue });
                    break;
                case EffectType.PeekOpponentHand:
                    var hand = State.Get(other).Hand;
                    if (hand.Count > 0)
                        ev.Add(new MatchEvent { Type = MatchEventType.Peeked, Side = side, Card = hand[rng.Next(hand.Count)], Slot = st.Slot });
                    break;
            }
        }

        void Capture(List<MatchEvent> ev, SlotState st, Side winner)
        {
            st.Owner = winner;
            ev.Add(new MatchEvent { Type = MatchEventType.Captured, Side = winner, Slot = st.Slot });
            if (winner != Side.Opponent) return;

            // Lá đối thủ dùng để đặt mũi thứ 3 bị nhiễm: lá Sức cao nhất chưa nhiễm (Q6).
            var victim = st.PlacedBy(Side.Opponent)
                .Where(c => !c.IsInfected)
                .OrderByDescending(c => EffectivePower(c.Data, Side.Opponent, st.Slot))
                .FirstOrDefault();
            if (victim == null) return;
            victim.InfectedBy = State.Config.OpponentFriend;
            State.NewlyInfected.Add(victim);
            ev.Add(new MatchEvent { Type = MatchEventType.Infected, Side = Side.Opponent, Card = victim, Slot = st.Slot, Value = (int)victim.InfectedBy });
        }

        Side? CheckWinner()
        {
            if (State.Get(Side.Player).Hp <= 0) return Side.Opponent;   // Q7
            bool p = HasWon(Side.Player), o = HasWon(Side.Opponent);
            if (p != o) return p ? Side.Player : Side.Opponent;
            if (State.PlayableSlots().Any()) return null;                // Q5: sudden death
            // Hết ô để đánh mà vẫn hòa: nhiều ô hơn thắng, bằng nhau thì ai giữ ô của người bạn thắng.
            int pc = State.CapturedBy(Side.Player), oc = State.CapturedBy(Side.Opponent);
            if (pc != oc) return pc > oc ? Side.Player : Side.Opponent;
            return State.Slot(State.Config.OpponentSlot).Owner ?? Side.Opponent;
        }

        bool HasWon(Side side) =>
            State.CapturedBy(side) >= State.Config.SlotsToWin || State.Owns(side, BodySlot.Heart);

        void TrimHand(List<MatchEvent> ev, Side side)
        {
            var hand = State.Get(side).Hand;
            while (hand.Count > rules.handLimit)
            {
                CardInstance pick = null;
                if (side == Side.Player)
                    foreach (var uid in PlayerOverflowChoice)
                        if ((pick = hand.Find(c => c.Uid == uid)) != null) break;
                pick ??= hand.OrderBy(c => c.Data.PlayableBy(side) ? 1 : 0)
                             .ThenBy(c => c.Data.power + c.Data.heartCost).First();
                hand.Remove(pick);
                State.Deck.PutBottom(pick);
                ev.Add(new MatchEvent { Type = MatchEventType.ToDeckBottom, Side = side, Card = pick });
            }
        }
    }

    /// Năng lực của 5 ô khi đang giữ trong trận. Lưỡi/Mắt/Chân code khi tới Ch2–4.
    public static class SlotAbilities
    {
        public static int ExtraCards(MatchState s, Side side) => s.Owns(side, BodySlot.Hand) ? 1 : 0;
        public static int ExtraHeartbeats(MatchState s, Side side) => s.Owns(side, BodySlot.Heart) ? 1 : 0;
    }
}
