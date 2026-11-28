using System.Collections.Generic;
using UnityEngine;

namespace Rejection.Core
{
    /// Nội dung bản nháp Ch1 theo GDD. Dùng để sinh asset lần đầu (menu Rejection) và cho test.
    /// Sau khi sinh, chỉnh số trong asset; test vẫn chạy trên bản gốc này.
    public static class Chapter1Content
    {
        public class Bundle
        {
            public List<CardData> cards = new List<CardData>();
            public CardDatabase database;
            public OpponentData lok;
            public TutorialScriptData tutorial;
            public ChapterData chapter;
            public MatchRulesData rules;
        }

        public static Bundle Create()
        {
            var b = new Bundle();
            CardData Add(CardData c, int count, List<CardCount> deck) { b.cards.Add(c); deck.Add(new CardCount(c, count)); return c; }

            var deck = new List<CardCount>();
            Add(CardData.Create("will_grip", CardType.Will, 1, 1, name: "Nắm chặt"), 4, deck);
            Add(CardData.Create("will_try", CardType.Will, 1, 2, name: "Cố gắng"), 4, deck);
            Add(CardData.Create("will_brace", CardType.Will, 2, 3, name: "Gồng mình"), 3, deck);
            Add(CardData.Create("will_instinct", CardType.Will, 3, 4, name: "Bản năng"), 1, deck);
            Add(CardData.Create("med_morphine", CardType.Medicine, 1, 0, EffectType.RemoveOpponentStitch, 1, name: "Morphine"), 1, deck);
            Add(CardData.Create("med_coldpack", CardType.Medicine, 1, 0, EffectType.ReduceOpponentPower, 1, name: "Gạc lạnh"), 2, deck);
            Add(CardData.Create("med_stethoscope", CardType.Medicine, 0, 0, EffectType.PeekOpponentHand, 1, name: "Ống nghe"), 1, deck);
            Add(CardData.Create("mem_lok_punch", CardType.Memory, 2, 2, memoryOf: FriendId.Loc, ownerPower: 4, name: "Ký ức: Cú đấm sân trường"), 1, deck);
            Add(CardData.Create("mem_lok_shoes", CardType.Memory, 1, 1, memoryOf: FriendId.Loc, ownerPower: 2, name: "Ký ức: Đôi giày"), 1, deck);
            // Chỉ nhặt được khi thắng trận 1 (nằm trên giường Lộc), không có trong bộ bài khởi đầu.
            b.cards.Add(CardData.Create("mem_lok_hand", CardType.Memory, 1, 2, memoryOf: FriendId.Loc, ownerPower: 3, name: "Ký ức: Bàn tay Lộc"));
            Add(CardData.Create("pain_torn", CardType.Pain, 0, 0, EffectType.SacrificeForPower, 2, name: "Vết khâu rách"), 2, deck);

            b.database = ScriptableObject.CreateInstance<CardDatabase>();
            b.database.name = "CardDatabase";
            b.database.cards.AddRange(b.cards);

            b.rules = MatchRulesData.Default();
            b.rules.name = "MatchRules";

            // Tutorial (GDD "Hướng dẫn không lời", Q13): Hans cầm 3 lá Cố gắng nên lá nào Hans đánh
            // cũng là Cố gắng; vòng 2 Lok rút đúng lá Cố gắng thứ 4 và giơ ra.
            b.tutorial = ScriptableObject.CreateInstance<TutorialScriptData>();
            b.tutorial.name = "Tutorial_Lok";
            b.tutorial.deckTopOrder.AddRange(new[]
            {
                "will_try", "will_try", "will_try",           // chia Hans
                "will_grip", "will_grip", "med_coldpack",      // chia Lok
                "will_brace", "will_grip",                    // vòng 2: Hans rút
                "will_try", "will_brace",                     // vòng 2: Lok rút (Cố gắng = lá Hans vừa bỏ)
            });
            b.tutorial.rounds.Add(new TutorialRound
            {
                plays = { new ScriptedPlay("will_grip", BodySlot.Hand) },
                cues = { "deal", "push_card", "tap_table" },
            });
            b.tutorial.rounds.Add(new TutorialRound
            {
                plays = { new ScriptedPlay("will_try", BodySlot.Hand), new ScriptedPlay("will_grip", BodySlot.Hand) },
                cues = { "show_drawn", "tap_table" },
            });

            b.lok = ScriptableObject.CreateInstance<OpponentData>();
            b.lok.name = "Opponent_Lok";
            b.lok.friend = FriendId.Loc;
            b.lok.displayName = "Lộc";
            b.lok.slot = BodySlot.Hand;
            b.lok.aggression = 0.3f;
            b.lok.noise = 0.2f;
            b.lok.tutorial = b.tutorial;

            b.chapter = ScriptableObject.CreateInstance<ChapterData>();
            b.chapter.name = "Chapter_1";
            b.chapter.number = 1;
            b.chapter.openSlots = new List<BodySlot> { BodySlot.Hand };
            b.chapter.slotsToWin = 1;
            b.chapter.opponent = b.lok;
            b.chapter.startingDeck = deck;
            b.chapter.showNumbers = false;
            return b;
        }
    }
}
