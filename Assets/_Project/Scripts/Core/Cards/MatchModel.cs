using System.Collections.Generic;

namespace Rejection.Core
{
    /// Một lá cụ thể trong trận. Uid = index của lá trong SaveData.deck để ghi nhiễm ngược về save.
    public class CardInstance
    {
        public readonly int Uid;
        public readonly CardData Data;
        public FriendId InfectedBy;
        public bool IsInfected => InfectedBy != FriendId.None;

        public CardInstance(int uid, CardData data, FriendId infectedBy = FriendId.None)
        {
            Uid = uid; Data = data; InfectedBy = infectedBy;
        }

        public override string ToString() => IsInfected ? $"{Data.id}*{InfectedBy}" : Data.id;
    }

    public struct Placement
    {
        public int CardUid;
        public BodySlot Slot;
        public Placement(int cardUid, BodySlot slot) { CardUid = cardUid; Slot = slot; }
    }

    public struct InitialStitch
    {
        public BodySlot Slot; public Side Side; public int Count;
        public InitialStitch(BodySlot slot, Side side, int count) { Slot = slot; Side = side; Count = count; }
    }

    public class SlotState
    {
        public readonly BodySlot Slot;
        public bool Open;
        public Side? Owner;                         // chiếm rồi thì khép lại đến hết trận
        public readonly int[] Stitches = new int[2];
        public readonly List<CardInstance>[] Placed = { new List<CardInstance>(), new List<CardInstance>() };

        public SlotState(BodySlot slot) { Slot = slot; }
        public bool Playable => Open && Owner == null;
        public int StitchesOf(Side s) => Stitches[(int)s];
        public List<CardInstance> PlacedBy(Side s) => Placed[(int)s];
    }

    public class SideState
    {
        public readonly Side Side;
        public readonly List<CardInstance> Hand = new List<CardInstance>();
        public int Heartbeats;
        public int CardsPlayed;
        public int Hp, MaxHp;
        public SideState(Side side) { Side = side; }
    }

    /// Đầu vào để dựng một trận. MatchSetup tạo cái này từ SaveData + ChapterData.
    public class MatchConfig
    {
        public MatchRulesData Rules;
        public List<BodySlot> OpenSlots = new List<BodySlot>();
        public int SlotsToWin = 1;
        public FriendId OpponentFriend;
        public BodySlot OpponentSlot;
        public List<CardInstance> Cards = new List<CardInstance>();
        public List<InitialStitch> InitialStitches = new List<InitialStitch>();
        public List<string> DeckTopOrder = new List<string>();
        public int PlayerMaxHp = 5;
        public int Seed;
    }

    public class MatchState
    {
        public readonly MatchConfig Config;
        public readonly Deck Deck;
        public readonly SideState[] Sides = { new SideState(Side.Player), new SideState(Side.Opponent) };
        public readonly SlotState[] Slots = new SlotState[5];
        public int Round;
        public MatchPhase Phase = MatchPhase.NotStarted;
        public Side? Winner;
        /// Lá bị nhiễm trong trận này (để CampaignRules ghi về save).
        public readonly List<CardInstance> NewlyInfected = new List<CardInstance>();
        public readonly List<string> LoreUnlocked = new List<string>();
        /// Lá nhiễm tự đánh cho đối thủ: không gỡ được.
        public readonly HashSet<int> ForcedUids = new HashSet<int>();

        public MatchState(MatchConfig config, Deck deck)
        {
            Config = config; Deck = deck;
            for (int i = 0; i < 5; i++) Slots[i] = new SlotState((BodySlot)i);
            foreach (var s in config.OpenSlots) Slots[(int)s].Open = true;
        }

        public SideState Get(Side s) => Sides[(int)s];
        public SlotState Slot(BodySlot s) => Slots[(int)s];

        public IEnumerable<SlotState> PlayableSlots()
        {
            foreach (var s in Slots) if (s.Playable) yield return s;
        }

        public int CapturedBy(Side side)
        {
            int n = 0;
            foreach (var s in Slots) if (s.Owner == side) n++;
            return n;
        }

        public bool Owns(Side side, BodySlot slot) => Slots[(int)slot].Owner == side;
    }

    public static class Friends
    {
        public static BodySlot SlotOf(FriendId f) => f switch
        {
            FriendId.My => BodySlot.Tongue,
            FriendId.Thien => BodySlot.Eye,
            FriendId.Vy => BodySlot.Leg,
            FriendId.An => BodySlot.Heart,
            _ => BodySlot.Hand,
        };
    }
}
