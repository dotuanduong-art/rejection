using Rejection.Core;

namespace Rejection
{
    /// Chữ mô tả lá bài cho người chơi (dùng chung cho mặt lá và khung chi tiết).
    public static class CardText
    {
        public static string TypeName(CardType t) => t switch
        {
            CardType.Medicine => "Thuốc", CardType.Memory => "Ký ức", CardType.Pain => "Đau", _ => "Ý chí",
        };

        /// Hiệu ứng ngắn gọn, vừa một dòng trên mặt lá. Lá không có hiệu ứng trả về "".
        public static string Short(CardData d) => d.effect switch
        {
            EffectType.RemoveOpponentStitch => $"Xoá {d.effectValue} mũi của địch",
            EffectType.ReduceOpponentPower => $"Địch -{d.effectValue} Sức ở ô",
            EffectType.PeekOpponentHand => "Xem 1 lá trên tay địch",
            EffectType.SacrificeForPower => $"+{d.effectValue} Sức, mất 1 máu",
            _ => d.type == CardType.Memory ? $"Chủ ký ức đánh: Sức {d.ownerPower}" : "",
        };

        /// Mô tả đầy đủ cho khung chi tiết.
        public static string Long(CardData d)
        {
            var s = Short(d);
            if (!string.IsNullOrEmpty(d.description)) s = d.description + (s.Length > 0 ? "\n" + s : "");
            if (d.type == CardType.Pain) s += "\nChỉ Hans đánh được lá Đau.";
            if (d.type == CardType.Memory) s += "\nĐánh Ký ức sẽ mở lại một mảnh chuyện cũ.";
            return s.Trim('\n');
        }
    }
}
