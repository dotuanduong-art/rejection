using System;
using System.Collections.Generic;

namespace Rejection.Core
{
    [Serializable]
    public struct DeckEntry
    {
        public string cardId;
        public FriendId infectedBy;
        public DeckEntry(string cardId, FriendId infectedBy = FriendId.None) { this.cardId = cardId; this.infectedBy = infectedBy; }
    }

    [Serializable]
    public struct MatchRecord
    {
        public int chapter;
        public FriendId opponent;
        public bool won;
        public int rounds;
    }

    /// Một nguồn sự thật cho cả game. Chỉ dùng List để JsonUtility serialize được.
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 2;   // v2: thêm fragments (v1 đọc vào thì list rỗng, không cần migrate)

        public int version = CurrentVersion;
        public int chapter = 1;
        public string checkpoint = "";
        public List<string> flags = new List<string>();
        public List<DeckEntry> deck = new List<DeckEntry>();
        public List<MatchRecord> results = new List<MatchRecord>();
        public List<BodySlot> wonSlots = new List<BodySlot>();
        public List<BodySlot> lostSlots = new List<BodySlot>();
        public List<string> pickedCardIds = new List<string>();
        public List<string> loreUnlocked = new List<string>();
        public int maxHp = 5;
        /// Mảnh áo vá đã nhặt (1..7). Đủ 7 mới mở được E4.
        public List<int> fragments = new List<int>();
        /// Pin đèn pin (0..1). Save cũ không có trường này thì JsonUtility giữ giá trị mặc định.
        public float battery = 0.6f;

        public void AddFragment(int n) { if (!fragments.Contains(n)) fragments.Add(n); }

        public bool HasFlag(string f) => flags.Contains(f);
        public void SetFlag(string f) { if (!flags.Contains(f)) flags.Add(f); }

        public static SaveData NewGame(ChapterData chapter1, MatchRulesData rules)
        {
            var s = new SaveData { maxHp = rules != null ? rules.startingMaxHp : 5 };
            foreach (var cc in chapter1.startingDeck)
                for (int i = 0; i < cc.count; i++) s.deck.Add(new DeckEntry(cc.card.id));
            return s;
        }
    }
}
