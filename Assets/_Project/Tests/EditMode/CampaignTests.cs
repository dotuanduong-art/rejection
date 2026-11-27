using System.Linq;
using NUnit.Framework;
using Rejection.Core;
using UnityEngine;

namespace Rejection.Tests
{
    public class CampaignTests
    {
        Chapter1Content.Bundle b;

        [SetUp] public void SetUp() => b = Chapter1Content.Create();

        static ChapterData Chapter(int n, params string[] pickups)
        {
            var c = ScriptableObject.CreateInstance<ChapterData>();
            c.number = n;
            c.worldCardPickupIds.AddRange(pickups);
            return c;
        }

        static void Record(SaveData s, int chapter, bool won) =>
            s.results.Add(new MatchRecord { chapter = chapter, won = won });

        [Test]
        public void NewGame_Has20CardDeck()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            Assert.AreEqual(20, s.deck.Count);
            Assert.AreEqual(5, s.maxHp);
        }

        [Test]
        public void SaveData_RoundTripsThroughJson()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            s.SetFlag("ch1.ate_apple");
            s.lostSlots.Add(BodySlot.Hand);
            s.deck[3] = new DeckEntry(s.deck[3].cardId, FriendId.Loc);
            var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(s));
            Assert.IsTrue(back.HasFlag("ch1.ate_apple"));
            Assert.AreEqual(BodySlot.Hand, back.lostSlots[0]);
            Assert.AreEqual(FriendId.Loc, back.deck[3].infectedBy);
        }

        [Test]
        public void ApplyMatchResult_WritesInfectionAndLossToSave()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            var e = new MatchEngine(CampaignRules.BuildMatch(s, b.chapter, b.rules, b.database, 5));
            e.State.Config.InitialStitches.Add(new InitialStitch(BodySlot.Hand, Side.Opponent, 2));
            e.Start();
            // Lok đặt lá mạnh nhất có thể, Hans không đánh → Lok chiếm Tay
            var plan = new RuleBasedBrain(1f, 0f, 1).Plan(e, Side.Opponent);
            MatchLoop.ApplyPlan(e, Side.Opponent, plan);
            e.Resolve();
            Assert.AreEqual(Side.Opponent, e.State.Winner);

            CampaignRules.ApplyMatchResult(s, b.chapter, e.State);
            Assert.Contains(BodySlot.Hand, s.lostSlots);
            Assert.IsFalse(s.results[0].won);
            Assert.AreEqual(1, CampaignRules.InfectedIndices(s).Count());
        }

        [Test]
        public void BuildMatch_AppliesWonAndLostSlotStitches_AndEzraBonus()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            s.wonSlots.Add(BodySlot.Hand);
            s.lostSlots.Add(BodySlot.Tongue);
            Record(s, 1, true); Record(s, 2, false); Record(s, 3, false);
            var ch5 = Chapter(5);
            ch5.openSlots = new System.Collections.Generic.List<BodySlot> { BodySlot.Hand, BodySlot.Tongue, BodySlot.Eye, BodySlot.Leg, BodySlot.Heart };
            ch5.opponent = b.lok;
            var cfg = CampaignRules.BuildMatch(s, ch5, b.rules, b.database, 1);
            Assert.IsTrue(cfg.InitialStitches.Any(x => x.Slot == BodySlot.Hand && x.Side == Side.Player && x.Count == 1));
            Assert.IsTrue(cfg.InitialStitches.Any(x => x.Slot == BodySlot.Tongue && x.Side == Side.Opponent && x.Count == 1));
            Assert.IsTrue(cfg.InitialStitches.Any(x => x.Slot == BodySlot.Heart && x.Side == Side.Opponent && x.Count == 2));
        }

        [Test]
        public void Pickup_AutoAddsUpTo30_AndOnlyOnce()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            var card = b.database.Find("will_instinct");
            Assert.IsTrue(CampaignRules.AddPickup(s, "kitchen_1", card));
            Assert.IsFalse(CampaignRules.AddPickup(s, "kitchen_1", card));
            for (int i = 0; i < 20; i++) CampaignRules.AddPickup(s, "p" + i, card);
            Assert.AreEqual(30, s.deck.Count);
            Assert.AreEqual(10, s.pickedCardIds.Count);
        }

        [Test]
        public void BurnInfected_RemovesCardAndCostsMaxHp()
        {
            var s = SaveData.NewGame(b.chapter, b.rules);
            Assert.IsFalse(CampaignRules.BurnInfected(s, 0), "lá sạch không đốt được");
            s.deck[0] = new DeckEntry(s.deck[0].cardId, FriendId.Loc);
            Assert.IsTrue(CampaignRules.BurnInfected(s, 0));
            Assert.AreEqual(19, s.deck.Count);
            Assert.AreEqual(4, s.maxHp);
        }

        [Test]
        public void Endings()
        {
            var s = new SaveData();
            for (int ch = 1; ch <= 4; ch++) Record(s, ch, true);
            Assert.AreEqual(EndingType.Good, EndingResolver.ResolveAfterFinal(s, wonFinal: true));
            Assert.AreEqual(EndingType.Bad, EndingResolver.ResolveAfterFinal(s, wonFinal: false));

            s.results[2] = new MatchRecord { chapter = 3, won = false };
            Assert.AreEqual(EndingType.BadRejection, EndingResolver.ResolveAfterFinal(s, wonFinal: true));
            Assert.AreEqual(1, EndingResolver.EzraBonusStitches(s));
        }

        [Test]
        public void SecretEnding_NeedsEveryWorldCard_NoWinsRequired()
        {
            var chapters = new[] { Chapter(1), Chapter(2, "a", "b"), Chapter(3, "c") };
            var s = new SaveData();
            Record(s, 1, false);
            s.pickedCardIds.AddRange(new[] { "a", "b" });
            Assert.AreEqual(EndingType.None, EndingResolver.ResolveOnPrayer(s, chapters));
            s.pickedCardIds.Add("c");
            Assert.AreEqual(EndingType.Secret, EndingResolver.ResolveOnPrayer(s, chapters));
        }
    }
}
