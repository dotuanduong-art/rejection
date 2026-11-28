using Rejection.Core;
using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Sinh asset Ch1 từ Chapter1Content. Không ghi đè asset đã có (để giữ số bạn đã chỉnh).
    public static class Chapter1AssetGenerator
    {
        const string Root = "Assets/_Project/Data";

        [MenuItem("Rejection/Generate Chapter 1 Data")]
        public static void Generate()
        {
            var b = Chapter1Content.Create();
            foreach (var c in b.cards) c.name = "Card_" + c.id;

            // Thứ tự quan trọng: asset được tham chiếu phải lưu trước.
            for (int i = 0; i < b.cards.Count; i++) b.cards[i] = Save(b.cards[i], $"{Root}/Cards");
            b.database.cards.Clear();
            b.database.cards.AddRange(b.cards);
            // Database đã có thì không ghi đè, chỉ bổ sung lá mới thêm vào Chapter1Content.
            var db = Save(b.database, Root);
            foreach (var c in b.cards) if (!db.cards.Contains(c)) db.cards.Add(c);
            EditorUtility.SetDirty(db);
            Save(b.rules, $"{Root}/Rules");
            b.lok.tutorial = Save(b.tutorial, $"{Root}/Opponents");
            b.chapter.opponent = Save(b.lok, $"{Root}/Opponents");
            for (int i = 0; i < b.chapter.startingDeck.Count; i++)
            {
                var cc = b.chapter.startingDeck[i];
                b.chapter.startingDeck[i] = new CardCount(b.cards.Find(c => c.id == cc.card.id), cc.count);
            }
            Save(b.chapter, $"{Root}/Chapters");
            AssetDatabase.SaveAssets();
            CardArt.AssignAll();
            Debug.Log("[Rejection] Chapter 1 data generated in " + Root);
        }

        static T Save<T>(T obj, string folder) where T : ScriptableObject
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                var parent = System.IO.Path.GetDirectoryName(folder).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(folder));
            }
            var path = $"{folder}/{obj.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            AssetDatabase.CreateAsset(obj, path);
            return obj;
        }
    }
}
