namespace Rejection.Core
{
    public enum MatchEventType
    {
        RoundStarted,       // Value = số vòng
        Drew,               // Side, Card
        Reshuffled,
        InfectedAutoPlay,   // Card (của Hans) tự úp cho đối thủ ở Slot
        Placed,             // Side, Card, Slot
        Unplaced,           // Side, Card, Slot
        Revealed,           // Side, Card, Slot
        StitchRemoved,      // Side (bị mất), Slot, Value = mũi còn lại
        PowerReduced,       // Side (bị giảm), Slot, Value
        Peeked,             // Side (người xem), Card (lá trên tay đối phương)
        Sacrificed,         // Side, Card, Slot, Value = máu còn lại
        LoreUnlocked,       // Card
        SlotPower,          // Slot, Value = Sức Hans, Value2 = Sức đối thủ
        StitchAdded,        // Side, Slot, Value = tổng mũi
        Captured,           // Side, Slot
        Infected,           // Card, Value = (int)FriendId
        Discarded,          // Card
        ToDeckBottom,       // Side, Card
        MatchEnded,         // Side = người thắng
    }

    /// Bản ghi cho view phát lại hoạt ảnh. Logic không bao giờ đọc ngược từ đây.
    public class MatchEvent
    {
        public MatchEventType Type;
        public Side Side;
        public CardInstance Card;
        public BodySlot Slot;
        public int Value, Value2;

        public override string ToString() =>
            $"{Type} {Side} {(Card != null ? Card.ToString() : "")} {Slot} {Value} {Value2}".Trim();
    }
}
