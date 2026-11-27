using System;
using System.Collections.Generic;
using System.Linq;

namespace Rejection.Core
{
    /// Dựng trận từ save, ghi kết quả trận về save, nhặt và đốt bài.
    public static class CampaignRules
    {
        public const int MaxDeckSize = 30;
        public const int FinalChapter = 5;

        public static MatchConfig BuildMatch(SaveData save, ChapterData ch, MatchRulesData rules, CardDatabase db, int seed)
        {
            var cfg = new MatchConfig
            {
                Rules = rules,
                OpenSlots = new List<BodySlot>(ch.openSlots),
                SlotsToWin = ch.slotsToWin,
                OpponentFriend = ch.opponent != null ? ch.opponent.friend : FriendId.None,
                OpponentSlot = ch.opponent != null ? ch.opponent.slot : BodySlot.Hand,
                PlayerMaxHp = save.maxHp,
                Seed = seed,
            };
            for (int i = 0; i < save.deck.Count; i++)
            {
                var data = db.Find(save.deck[i].cardId)
                           ?? throw new InvalidOperationException($"Card '{save.deck[i].cardId}' missing from CardDatabase");
                cfg.Cards.Add(new CardInstance(i, data, save.deck[i].infectedBy));
            }
            if (ch.opponent != null && ch.opponent.tutorial != null)
                cfg.DeckTopOrder.AddRange(ch.opponent.tutorial.deckTopOrder);

            // Q11: ô đã thắng → Hans có sẵn 1 mũi; ô đã thua → đối thủ có sẵn 1 mũi.
            foreach (var slot in ch.openSlots)
            {
                if (save.wonSlots.Contains(slot)) cfg.InitialStitches.Add(new InitialStitch(slot, Side.Player, 1));
                if (save.lostSlots.Contains(slot)) cfg.InitialStitches.Add(new InitialStitch(slot, Side.Opponent, 1));
            }
            if (ch.number == FinalChapter)
            {
                int bonus = EndingResolver.EzraBonusStitches(save);
                if (bonus > 0) cfg.InitialStitches.Add(new InitialStitch(BodySlot.Heart, Side.Opponent, bonus));
            }
            return cfg;
        }

        public static void ApplyMatchResult(SaveData save, ChapterData ch, MatchState final)
        {
            bool won = final.Winner == Side.Player;
            var slot = ch.opponent != null ? ch.opponent.slot : BodySlot.Hand;
            save.results.Add(new MatchRecord
            {
                chapter = ch.number,
                opponent = ch.opponent != null ? ch.opponent.friend : FriendId.None,
                won = won,
                rounds = final.Round,
            });
            var list = won ? save.wonSlots : save.lostSlots;
            if (!list.Contains(slot)) list.Add(slot);

            foreach (var c in final.NewlyInfected)
                if (c.Uid >= 0 && c.Uid < save.deck.Count)
                    save.deck[c.Uid] = new DeckEntry(save.deck[c.Uid].cardId, c.InfectedBy);
            foreach (var lore in final.LoreUnlocked)
                if (!save.loreUnlocked.Contains(lore)) save.loreUnlocked.Add(lore);
        }

        /// Đốt 1 lá nhiễm sau trận: bỏ khỏi deck, mất 1 máu tối đa.
        public static bool BurnInfected(SaveData save, int deckIndex)
        {
            if (deckIndex < 0 || deckIndex >= save.deck.Count || save.deck[deckIndex].infectedBy == FriendId.None) return false;
            if (save.maxHp <= 1) return false;   // không cho tự giết bằng cách đốt bài
            save.deck.RemoveAt(deckIndex);
            save.maxHp--;
            return true;
        }

        /// Nhặt lá trong dinh thự: tự vào deck (tối đa 30). Đã nhặt hoặc deck đầy thì từ chối.
        public static bool AddPickup(SaveData save, string pickupId, CardData card)
        {
            if (save.pickedCardIds.Contains(pickupId) || save.deck.Count >= MaxDeckSize) return false;
            save.pickedCardIds.Add(pickupId);
            save.deck.Add(new DeckEntry(card.id));
            return true;
        }

        public static IEnumerable<int> InfectedIndices(SaveData save) =>
            Enumerable.Range(0, save.deck.Count).Where(i => save.deck[i].infectedBy != FriendId.None);
    }

    public static class EndingResolver
    {
        /// Mỗi trận thua ở Ch1–4 cho Ezra thêm 1 mũi ở Tim khi bắt đầu trận cuối.
        public static int EzraBonusStitches(SaveData save) =>
            save.results.Count(r => r.chapter < CampaignRules.FinalChapter && !r.won);

        /// Cầu nguyện trước thánh giá ngược: đủ mọi lá trong dinh thự thì Secret. Không cần thắng trận nào.
        public static EndingType ResolveOnPrayer(SaveData save, IEnumerable<ChapterData> allChapters)
        {
            var all = allChapters.SelectMany(c => c.worldCardPickupIds).Distinct().ToList();
            return all.Count > 0 && all.All(save.pickedCardIds.Contains) ? EndingType.Secret : EndingType.None;
        }

        public static EndingType ResolveAfterFinal(SaveData save, bool wonFinal)
        {
            if (!wonFinal) return EndingType.Bad;
            return EzraBonusStitches(save) == 0 ? EndingType.Good : EndingType.BadRejection;
        }
    }
}
