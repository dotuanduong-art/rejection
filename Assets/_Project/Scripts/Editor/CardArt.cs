using System.Linq;
using Rejection.Core;
using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Ảnh lá bài nằm ở Art/Cards, tên card_<id>.png (xuất bởi tools/compose_cards.py).
    public static class CardArt
    {
        public const string Folder = "Assets/_Project/Art/Cards";

        public static string PathFor(string name) => $"{Folder}/{name}.png";

        public static Texture2D Back => AssetDatabase.LoadAssetAtPath<Texture2D>(PathFor("card_back"));

        /// Đánh số theo FriendId, ô nào chưa có ảnh để null.
        public static Texture2D[] InfectedBacks() =>
            System.Enum.GetNames(typeof(FriendId))
                .Select(n => AssetDatabase.LoadAssetAtPath<Texture2D>(PathFor("card_back_infected_" + n.ToLowerInvariant())))
                .ToArray();

        /// Gán sprite card_<id>.png vào CardData.art cho mọi lá chưa có art.
        [MenuItem("Rejection/Assign Card Art")]
        public static void AssignAll()
        {
            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:CardData"))
            {
                var card = AssetDatabase.LoadAssetAtPath<CardData>(AssetDatabase.GUIDToAssetPath(guid));
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PathFor("card_" + card.id));
                if (sprite == null || card.art == sprite) continue;
                card.art = sprite;
                EditorUtility.SetDirty(card);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Rejection] Gán art cho {n} lá bài");
        }
    }

    /// Import setting cho ảnh bài: sprite, lọc bilinear + mipmap để nhìn nghiêng không nhòe răng cưa.
    class CardArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(CardArt.Folder + "/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 512;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
