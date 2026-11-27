using System.IO;
using NUnit.Framework;
using Rejection.Core;
using UnityEngine;

namespace Rejection.Tests
{
    public class SaveSystemTests
    {
        string path;

        [SetUp] public void SetUp() => path = Path.Combine(Path.GetTempPath(), "rejection_test_" + System.Guid.NewGuid().ToString("N"), "save.json");
        [TearDown] public void TearDown() { var d = Path.GetDirectoryName(path); if (Directory.Exists(d)) Directory.Delete(d, true); }

        [Test]
        public void WriteThenRead_KeepsFlagsPickupsAndCheckpoint()
        {
            var b = Chapter1Content.Create();
            var s = SaveData.NewGame(b.chapter, b.rules);
            s.SetFlag("ch1.ate_apple");
            s.checkpoint = "kitchen";
            Assert.IsTrue(CampaignRules.AddPickup(s, "ch1.test_card", b.chapter.startingDeck[0].card));
            SaveSystem.Write(path, s);
            var back = SaveSystem.Read(path);
            Assert.IsTrue(back.HasFlag("ch1.ate_apple"));
            Assert.AreEqual("kitchen", back.checkpoint);
            CollectionAssert.Contains(back.pickedCardIds, "ch1.test_card");
            Assert.AreEqual(s.deck.Count, back.deck.Count);
        }

        [Test]
        public void Read_OldLokFlags_AreRenamedToLoc()
        {
            var s = new SaveData();
            foreach (var f in new[] { "ch1.door_lok_open", "ch1.asked_lok", "ch1.lok_talk1", "ch1.ate_apple", "lore.mem_lok_punch" }) s.SetFlag(f);
            SaveSystem.Write(path, s);
            var back = SaveSystem.Read(path);
            CollectionAssert.AreEqual(new[] { "ch1.door_loc_open", "ch1.asked_loc", "ch1.loc_talk1", "ch1.ate_apple", "lore.mem_lok_punch" }, back.flags);
        }

        [Test]
        public void Write_OverExistingSave_ReplacesItAndLeavesNoTempFile()
        {
            SaveSystem.Write(path, new SaveData { checkpoint = "room" });
            SaveSystem.Write(path, new SaveData { checkpoint = "living" });
            Assert.AreEqual("living", SaveSystem.Read(path).checkpoint);
            Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [Test]
        public void Read_MissingCorruptOrOtherVersion_ReturnsNull()
        {
            Assert.IsNull(SaveSystem.Read(path));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "{ not json");
            Assert.IsNull(SaveSystem.Read(path));
            File.WriteAllText(path, JsonUtility.ToJson(new SaveData { version = SaveData.CurrentVersion + 1 }));
            Assert.IsNull(SaveSystem.Read(path));
        }
    }
}
