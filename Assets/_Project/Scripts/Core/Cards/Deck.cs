using System;
using System.Collections.Generic;

namespace Rejection.Core
{
    /// Deck chung + chồng bỏ. Index 0 của DrawPile là đỉnh deck.
    public class Deck
    {
        readonly List<CardInstance> draw;
        readonly List<CardInstance> discard = new List<CardInstance>();
        readonly Random rng;

        public IReadOnlyList<CardInstance> DrawPile => draw;
        public IReadOnlyList<CardInstance> DiscardPile => discard;

        public Deck(IEnumerable<CardInstance> cards, Random rng)
        {
            draw = new List<CardInstance>(cards);
            this.rng = rng;
        }

        public void Shuffle() => ShuffleList(draw);

        /// Đưa các lá có id theo đúng thứ tự lên đỉnh deck (tutorial). Id không còn trong deck thì bỏ qua.
        public void StackTop(IList<string> ids)
        {
            var top = new List<CardInstance>();
            foreach (var id in ids)
            {
                int i = draw.FindIndex(c => c.Data.id == id);
                if (i < 0) continue;
                top.Add(draw[i]);
                draw.RemoveAt(i);
            }
            draw.InsertRange(0, top);
        }

        /// Rút lá đỉnh. Hết deck thì trộn chồng bỏ (kể cả bài nhiễm) làm deck mới. Cả hai rỗng thì trả null.
        public CardInstance Draw(out bool reshuffled)
        {
            reshuffled = false;
            if (draw.Count == 0)
            {
                if (discard.Count == 0) return null;
                draw.AddRange(discard);
                discard.Clear();
                ShuffleList(draw);
                reshuffled = true;
            }
            var c = draw[0];
            draw.RemoveAt(0);
            return c;
        }

        public void Discard(CardInstance c) => discard.Add(c);
        public void PutBottom(CardInstance c) => draw.Add(c);

        void ShuffleList(List<CardInstance> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
