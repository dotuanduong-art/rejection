using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rejection.Core;

namespace Rejection.Tests
{
    public class MatchTests
    {
        Chapter1Content.Bundle b;

        [SetUp] public void SetUp() => b = Chapter1Content.Create();

        CardData C(string id) => b.database.Find(id);

        /// Trận với deck tùy ý, không trộn ngẫu nhiên ảnh hưởng: deckTopOrder xếp đúng thứ tự rút.
        MatchEngine Engine(IEnumerable<string> order, int extraFiller = 10, List<BodySlot> open = null, int slotsToWin = 1)
        {
            var ids = order.ToList();
            var cfg = new MatchConfig
            {
                Rules = b.rules,
                OpenSlots = open ?? new List<BodySlot> { BodySlot.Hand },
                SlotsToWin = slotsToWin,
                OpponentFriend = FriendId.Loc,
                OpponentSlot = BodySlot.Hand,
                Seed = 42,
            };
            int uid = 0;
            foreach (var id in ids) cfg.Cards.Add(new CardInstance(uid++, C(id)));
            for (int i = 0; i < extraFiller; i++) cfg.Cards.Add(new CardInstance(uid++, C("will_grip")));
            cfg.DeckTopOrder = ids;
            return new MatchEngine(cfg);
        }

        static CardInstance InHand(MatchEngine e, Side s, string id) => e.State.Get(s).Hand.First(c => c.Data.id == id);

        // ───── Deck ─────

        [Test]
        public void Deck_ReshufflesDiscardWhenEmpty()
        {
            var deck = new Deck(new[] { new CardInstance(0, C("will_grip")) }, new System.Random(1));
            var a = deck.Draw(out _);
            deck.Discard(a);
            var again = deck.Draw(out bool reshuffled);
            Assert.IsTrue(reshuffled);
            Assert.AreSame(a, again);
            Assert.IsNull(deck.Draw(out _));
        }

        [Test]
        public void Chapter1_StartingDeckIs20Cards()
        {
            Assert.AreEqual(20, b.chapter.startingDeck.Sum(c => c.count));
        }

        // ───── Setup & Planning ─────

        [Test]
        public void Start_DealsOpeningHandOf3_NoDrawRound1()
        {
            var e = Engine(new[] { "will_try", "will_try", "will_try", "will_grip", "will_grip", "will_grip" });
            e.Start();
            Assert.AreEqual(3, e.State.Get(Side.Player).Hand.Count);
            Assert.AreEqual(3, e.State.Get(Side.Opponent).Hand.Count);
            Assert.IsTrue(e.State.Get(Side.Player).Hand.All(c => c.Data.id == "will_try"));
            Assert.AreEqual(3, e.State.Get(Side.Player).Heartbeats);
        }

        [Test]
        public void Place_RespectsHeartbeatsAndCardLimit()
        {
            var e = Engine(new[] { "will_brace", "will_brace", "will_try", "will_grip", "will_grip", "will_grip" });
            e.Start();
            Assert.IsNotEmpty(e.Place(Side.Player, InHand(e, Side.Player, "will_brace").Uid, BodySlot.Hand));
            // còn 1 Nhịp tim: Gồng mình giá 2 không đặt được
            Assert.IsFalse(e.CanPlace(Side.Player, InHand(e, Side.Player, "will_brace"), BodySlot.Hand, out var why));
            Assert.AreEqual("no heartbeats", why);
            Assert.IsNotEmpty(e.Place(Side.Player, InHand(e, Side.Player, "will_try").Uid, BodySlot.Hand));
            Assert.AreEqual(0, e.State.Get(Side.Player).Heartbeats);
        }

        [Test]
        public void Place_CardLimitIs2PerRound()
        {
            var e = Engine(new[] { "med_stethoscope", "pain_torn", "pain_torn", "will_grip", "will_grip", "will_grip" });
            e.Start();
            var hand = e.State.Get(Side.Player).Hand.ToList();
            e.Place(Side.Player, hand[0].Uid, BodySlot.Hand);
            e.Place(Side.Player, hand[1].Uid, BodySlot.Hand);
            Assert.IsFalse(e.CanPlace(Side.Player, hand[2], BodySlot.Hand, out var why));
            Assert.AreEqual("card limit", why);
        }

        [Test]
        public void Place_ClosedSlotRejected()
        {
            var e = Engine(new[] { "will_grip", "will_grip", "will_grip", "will_grip", "will_grip", "will_grip" });
            e.Start();
            Assert.IsFalse(e.CanPlace(Side.Player, e.State.Get(Side.Player).Hand[0], BodySlot.Heart, out var why));
            Assert.AreEqual("slot closed", why);
        }

        [Test]
        public void Unplace_RefundsHeartbeats()
        {
            var e = Engine(new[] { "will_brace", "will_grip", "will_grip", "will_grip", "will_grip", "will_grip" });
            e.Start();
            var c = InHand(e, Side.Player, "will_brace");
            e.Place(Side.Player, c.Uid, BodySlot.Hand);
            e.Unplace(Side.Player, c.Uid);
            Assert.AreEqual(3, e.State.Get(Side.Player).Heartbeats);
            Assert.Contains(c, e.State.Get(Side.Player).Hand);
        }

        [Test]
        public void Opponent_CannotPlayPain()
        {
            var e = Engine(new[] { "will_grip", "will_grip", "will_grip", "pain_torn", "will_grip", "will_grip" });
            e.Start();
            Assert.IsFalse(e.CanPlace(Side.Opponent, InHand(e, Side.Opponent, "pain_torn"), BodySlot.Hand, out _));
        }

        // ───── Resolve ─────

        [Test]
        public void HigherPowerGetsStitch_TieGetsNothing()
        {
            var e = Engine(new[] { "will_try", "will_grip", "will_grip", "will_grip", "will_grip", "will_grip" });
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "will_try").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_grip").Uid, BodySlot.Hand);
            e.Resolve();
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Player));

            e.Place(Side.Player, InHand(e, Side.Player, "will_grip").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_grip").Uid, BodySlot.Hand);
            e.Resolve();
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Player));
            Assert.AreEqual(0, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Opponent));
        }

        [Test]
        public void ThreeStitchesCapturesSlotAndWinsChapter1()
        {
            var e = Engine(new string[0]);
            e.Start();
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(MatchPhase.Planning, e.State.Phase);
                e.Place(Side.Player, e.State.Get(Side.Player).Hand[0].Uid, BodySlot.Hand);
                e.Resolve();
            }
            Assert.AreEqual(Side.Player, e.State.Slot(BodySlot.Hand).Owner);
            Assert.AreEqual(MatchPhase.Ended, e.State.Phase);
            Assert.AreEqual(Side.Player, e.State.Winner);
            Assert.IsEmpty(e.State.NewlyInfected, "Hans chiếm ô không làm nhiễm bài");
        }

        [Test]
        public void OpponentCapture_InfectsHighestPowerCard()
        {
            var e = Engine(new[] { "will_grip", "will_grip", "will_grip", "will_grip", "will_try", "will_grip" });
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Hand, Side.Opponent, 2));
            e.Start();
            var strong = InHand(e, Side.Opponent, "will_try");
            e.Place(Side.Opponent, strong.Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_grip").Uid, BodySlot.Hand);
            var ev = e.Resolve();
            Assert.AreEqual(Side.Opponent, e.State.Winner);
            Assert.AreEqual(FriendId.Loc, strong.InfectedBy);
            Assert.AreEqual(1, e.State.NewlyInfected.Count);
            Assert.IsTrue(ev.Any(x => x.Type == MatchEventType.Infected && x.Card == strong));
        }

        [Test]
        public void Morphine_RemovesStitchBeforeScoring()
        {
            var e = Engine(new[] { "med_morphine", "will_grip", "will_grip", "will_try", "will_grip", "will_grip" });
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Hand, Side.Opponent, 1));
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "med_morphine").Uid, BodySlot.Hand);
            e.Place(Side.Player, InHand(e, Side.Player, "will_grip").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_try").Uid, BodySlot.Hand);
            e.Resolve();
            // 1 mũi có sẵn bị xóa, rồi Lok (2) thắng Hans (1) → Lok có lại 1 mũi
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Opponent));
        }

        [Test]
        public void ColdPack_ReducesOpponentPower()
        {
            var e = Engine(new[] { "med_coldpack", "will_grip", "will_grip", "will_try", "will_grip", "will_grip" });
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "med_coldpack").Uid, BodySlot.Hand);
            e.Place(Side.Player, InHand(e, Side.Player, "will_grip").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_try").Uid, BodySlot.Hand);
            e.Resolve();
            // Hans 1 vs Lok 2-1 = 1 → hòa
            Assert.AreEqual(0, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Player));
            Assert.AreEqual(0, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Opponent));
        }

        [Test]
        public void Pain_AddsTwoPowerAndCostsHp()
        {
            var e = Engine(new[] { "pain_torn", "will_grip", "will_grip", "will_try", "will_grip", "will_grip" });
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "pain_torn").Uid, BodySlot.Hand);
            e.Place(Side.Player, InHand(e, Side.Player, "will_grip").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_try").Uid, BodySlot.Hand);
            e.Resolve();
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Player));   // 3 > 2
            Assert.AreEqual(4, e.State.Get(Side.Player).Hp);
        }

        [Test]
        public void ZeroHp_LosesMatch()
        {
            var e = Engine(new[] { "pain_torn", "will_grip", "will_grip", "will_grip", "will_grip", "will_grip" });
            e.State.Config.PlayerMaxHp = 1;
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "pain_torn").Uid, BodySlot.Hand);
            e.Resolve();
            Assert.AreEqual(Side.Opponent, e.State.Winner);
        }

        [Test]
        public void Memory_DoublesForOwnerInOwnSlot_AndUnlocksLoreForHans()
        {
            var e = Engine(new[] { "mem_lok_shoes", "will_grip", "will_grip", "mem_lok_punch", "will_grip", "will_grip" });
            e.Start();
            Assert.AreEqual(4, e.EffectivePower(C("mem_lok_punch"), Side.Opponent, BodySlot.Hand));
            Assert.AreEqual(2, e.EffectivePower(C("mem_lok_punch"), Side.Player, BodySlot.Hand));
            e.Place(Side.Player, InHand(e, Side.Player, "mem_lok_shoes").Uid, BodySlot.Hand);
            var ev = e.Resolve();
            Assert.IsTrue(ev.Any(x => x.Type == MatchEventType.LoreUnlocked));
            Assert.Contains("mem_lok_shoes", e.State.LoreUnlocked);
        }

        [Test]
        public void InfectedCardDrawnByHans_AutoPlaysForOpponent()
        {
            var cfg = new MatchConfig
            {
                Rules = b.rules, OpenSlots = { BodySlot.Hand }, OpponentFriend = FriendId.Loc, Seed = 1,
                DeckTopOrder = { "will_brace" },
            };
            cfg.Cards.Add(new CardInstance(0, C("will_brace"), FriendId.Loc));
            for (int i = 1; i < 10; i++) cfg.Cards.Add(new CardInstance(i, C("will_grip")));
            var e = new MatchEngine(cfg);
            var ev = e.Start();
            Assert.IsTrue(ev.Any(x => x.Type == MatchEventType.InfectedAutoPlay));
            Assert.AreEqual(2, e.State.Get(Side.Player).Hand.Count, "lá nhiễm không vào tay Hans");
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).PlacedBy(Side.Opponent).Count);
            Assert.IsEmpty(e.Unplace(Side.Opponent, 0), "lá tự đánh không gỡ được");
            e.Resolve();
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).StitchesOf(Side.Opponent));
        }

        [Test]
        public void HandOverLimit_PushesWeakestToDeckBottom()
        {
            var e = Engine(new string[0], extraFiller: 30);
            e.Start();
            // Không đánh gì: 3 → 5 → 7 lá (rút đầu vòng), cuối vòng 3 phải đẩy 2 lá xuống đáy
            e.Resolve();
            e.Resolve();
            Assert.AreEqual(7, e.State.Get(Side.Player).Hand.Count);
            var ev = e.Resolve();
            Assert.AreEqual(2, ev.Count(x => x.Type == MatchEventType.ToDeckBottom && x.Side == Side.Player));
            Assert.AreEqual(7, e.State.Get(Side.Player).Hand.Count, "5 sau khi dọn + 2 rút vòng mới");
        }

        [Test]
        public void BothSidesWinSameRound_SuddenDeath()
        {
            var e = BothCaptureOneSlot(new List<BodySlot> { BodySlot.Hand, BodySlot.Tongue, BodySlot.Eye });
            Assert.AreEqual(Side.Player, e.State.Slot(BodySlot.Hand).Owner);
            Assert.AreEqual(Side.Opponent, e.State.Slot(BodySlot.Tongue).Owner);
            Assert.AreEqual(MatchPhase.Planning, e.State.Phase, "cả hai đạt điều kiện, còn ô Mắt → đánh tiếp");
        }

        [Test]
        public void BothSidesWin_NoSlotLeft_OwnerOfFriendSlotWins()
        {
            var e = BothCaptureOneSlot(new List<BodySlot> { BodySlot.Hand, BodySlot.Tongue });
            Assert.AreEqual(MatchPhase.Ended, e.State.Phase);
            Assert.AreEqual(Side.Player, e.State.Winner, "Hans giữ ô Tay của Lok");
        }

        MatchEngine BothCaptureOneSlot(List<BodySlot> open)
        {
            var e = Engine(new[] { "will_try", "will_grip", "will_grip", "will_try", "will_grip", "will_grip" }, open: open);
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Hand, Side.Player, 2));
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Tongue, Side.Opponent, 2));
            e.Start();
            e.Place(Side.Player, InHand(e, Side.Player, "will_try").Uid, BodySlot.Hand);
            e.Place(Side.Opponent, InHand(e, Side.Opponent, "will_try").Uid, BodySlot.Tongue);
            e.Resolve();
            return e;
        }

        [Test]
        public void OwningHand_GivesExtraCard()
        {
            var open = new List<BodySlot> { BodySlot.Hand, BodySlot.Tongue };
            var e = Engine(new[] { "will_grip", "will_grip", "will_grip", "will_grip", "will_grip", "will_grip" }, open: open, slotsToWin: 2);
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Hand, Side.Player, 2));
            e.Start();
            Assert.AreEqual(2, e.CardLimit(Side.Player));
            e.Place(Side.Player, e.State.Get(Side.Player).Hand[0].Uid, BodySlot.Hand);
            e.Resolve();
            Assert.AreEqual(3, e.CardLimit(Side.Player));
        }

        // ───── AI & tutorial ─────

        [Test]
        public void Tutorial_FollowsGddSteps()
        {
            var save = SaveData.NewGame(b.chapter, b.rules);
            var e = new MatchEngine(CampaignRules.BuildMatch(save, b.chapter, b.rules, b.database, seed: 123));
            var lok = new ScriptedBrain(b.tutorial, new RuleBasedBrain(b.lok, 1));
            e.Start();

            // Bước 2: Hans cầm 3 lá, Lok úp 1 lá vào ô Tay
            Assert.AreEqual(3, e.State.Get(Side.Player).Hand.Count);
            Assert.Contains("push_card", lok.CuesFor(1).ToList());
            MatchLoop.ApplyPlan(e, Side.Opponent, lok.Plan(e, Side.Opponent));
            Assert.AreEqual(1, e.State.Slot(BodySlot.Hand).PlacedBy(Side.Opponent).Count);

            // Bước 3–4: Hans bắt chước, lật, Sức cao hơn được mũi
            var played = e.State.Get(Side.Player).Hand[0];
            e.Place(Side.Player, played.Uid, BodySlot.Hand);
            var ev = e.Resolve();
            Assert.IsTrue(ev.Any(x => x.Type == MatchEventType.StitchAdded && x.Side == Side.Player));

            // Bước 5: vòng 2 Lok rút đúng loại lá Hans vừa bỏ
            Assert.IsTrue(ev.Any(x => x.Type == MatchEventType.Drew && x.Side == Side.Opponent && x.Card.Data.id == played.Data.id));
            Assert.Contains("show_drawn", lok.CuesFor(2).ToList());
        }

        [Test]
        public void AiVsAi_AllMatchesTerminate()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var save = SaveData.NewGame(b.chapter, b.rules);
                var e = new MatchEngine(CampaignRules.BuildMatch(save, b.chapter, b.rules, b.database, seed));
                var w = MatchLoop.PlayToEnd(e, new RuleBasedBrain(0.5f, 0.3f, seed), new ScriptedBrain(b.tutorial, new RuleBasedBrain(b.lok, seed + 1)), maxRounds: 100);
                Assert.IsNotNull(w, $"seed {seed} stalled");
            }
        }

        [Test]
        public void Ai_NeverExceedsBudget()
        {
            var e = Engine(new[] { "will_instinct", "will_brace", "will_try", "will_instinct", "will_brace", "will_try" });
            e.Start();
            var plan = new RuleBasedBrain(1f, 0f, 1).Plan(e, Side.Opponent);
            var ev = MatchLoop.ApplyPlan(e, Side.Opponent, plan);
            Assert.AreEqual(plan.Count, ev.Count, "mọi nước AI đưa ra đều hợp lệ");
            Assert.GreaterOrEqual(e.State.Get(Side.Opponent).Heartbeats, 0);
        }
    }
}
