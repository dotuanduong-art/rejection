namespace Rejection.Core
{
    public enum CardType { Will, Medicine, Memory, Pain }

    public enum EffectType
    {
        None,
        RemoveOpponentStitch,   // Morphine: xóa N mũi của đối thủ ở ô
        ReduceOpponentPower,    // Gạc lạnh: đối thủ -N Sức ở ô vòng này
        PeekOpponentHand,       // Ống nghe: xem 1 lá trên tay đối thủ
        SacrificeForPower,      // Đau: +N Sức ngay, mất 1 máu
    }

    // Thứ tự = thứ tự mở theo chương và thứ tự giải quyết hiệu ứng.
    public enum BodySlot { Hand, Tongue, Eye, Leg, Heart }

    public enum FriendId { None, Loc, My, Thien, Vy, An }   // giữ thứ tự: asset và save lưu số

    public enum Side { Player, Opponent }

    public enum EndingType { None, Good, BadRejection, Bad, Secret }

    public enum MatchPhase { NotStarted, Planning, Ended }

    public static class SideExt
    {
        public static Side Other(this Side s) => s == Side.Player ? Side.Opponent : Side.Player;
    }
}
