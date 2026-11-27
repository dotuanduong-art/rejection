using TMPro;
using UnityEngine;

namespace Rejection
{
    /// Texture/material cho bàn mơ. Editor (TableArtBuilder) tạo asset này từ Art/Table.
    /// Thiếu field nào thì phần đó giữ màu placeholder.
    [CreateAssetMenu(menuName = "Rejection/Table Art")]
    public class TableArt : ScriptableObject
    {
        public Texture2D tableWood, traySteel, cloth, skinStitched, hoodie, chartPaper;
        [Tooltip("Đánh số theo BodySlot: Hand, Tongue, Eye, Leg, Heart")]
        public Texture2D[] slotPrints = new Texture2D[5];
        [Tooltip("Material alpha-clip (tạo trong Editor để shader variant không bị strip khi build)")]
        public Material bloodSplatter, bloodSmear;
        [Tooltip("Chữ cần đọc (EB Garamond, đủ dấu tiếng Việt)")] public TMP_FontAsset bodyFont;
        [Tooltip("Chữ trang trí kinh dị (Help Me): chỉ chữ in hoa không dấu và số")] public TMP_FontAsset scrawlFont;
    }
}
