using UnityEngine;

namespace Rejection.Core
{
    [CreateAssetMenu(menuName = "Rejection/Card", fileName = "Card_")]
    public class CardData : ScriptableObject
    {
        [Tooltip("Khóa ổn định dùng trong save. Không đổi sau khi đã phát hành.")]
        public string id;
        public string displayName;
        public CardType type;
        [Range(0, 3)] public int heartCost;
        public int power;
        public EffectType effect;
        public int effectValue;

        [Header("Ký ức")]
        public FriendId memoryOf;
        [Tooltip("Sức khi chính chủ ký ức đánh vào ô của họ.")]
        public int ownerPower;
        public string loreId;

        [Header("Hiển thị")]
        public Sprite art;
        [TextArea] public string description;

        // Đối thủ không được đánh lá Đau (GDD).
        public bool PlayableBy(Side side) => !(type == CardType.Pain && side == Side.Opponent);

        public static CardData Create(string id, CardType type, int cost, int power,
            EffectType effect = EffectType.None, int effectValue = 0,
            FriendId memoryOf = FriendId.None, int ownerPower = 0, string name = null)
        {
            var c = CreateInstance<CardData>();
            c.id = id; c.name = id; c.displayName = name ?? id; c.type = type; c.heartCost = cost;
            c.power = power; c.effect = effect; c.effectValue = effectValue;
            c.memoryOf = memoryOf; c.ownerPower = ownerPower;
            if (type == CardType.Memory) c.loreId = id;
            return c;
        }
    }
}
