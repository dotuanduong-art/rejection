using System.Linq;
using System.Text;
using Rejection.Core;
using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Chạy trận AI đấu AI để kiểm luật và cân bằng. Kết quả in ra Console.
    public static class MatchSimulator
    {
        [MenuItem("Rejection/Simulate/1 match (full log)")]
        public static void SimulateOne() => Debug.Log(RunOne(seed: 1, tutorial: true));

        [MenuItem("Rejection/Simulate/1000 matches (stats)")]
        public static void SimulateMany() => Debug.Log(RunMany(1000));

        static (ChapterData ch, CardDatabase db, MatchRulesData rules) LoadData()
        {
            var ch = AssetDatabase.FindAssets("t:ChapterData")
                .Select(g => AssetDatabase.LoadAssetAtPath<ChapterData>(AssetDatabase.GUIDToAssetPath(g)))
                .FirstOrDefault(c => c.number == 1);
            var db = AssetDatabase.FindAssets("t:CardDatabase")
                .Select(g => AssetDatabase.LoadAssetAtPath<CardDatabase>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
            var rules = AssetDatabase.FindAssets("t:MatchRulesData")
                .Select(g => AssetDatabase.LoadAssetAtPath<MatchRulesData>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
            if (ch != null && db != null) return (ch, db, rules);

            Debug.LogWarning("[Rejection] Chưa có asset Ch1, dùng Chapter1Content gốc. Chạy menu Rejection/Generate Chapter 1 Data.");
            var b = Chapter1Content.Create();
            return (b.chapter, b.database, b.rules);
        }

        public static string RunOne(int seed, bool tutorial)
        {
            var (ch, db, rules) = LoadData();
            var save = SaveData.NewGame(ch, rules);
            var cfg = CampaignRules.BuildMatch(save, ch, rules, db, seed);
            if (!tutorial) cfg.DeckTopOrder.Clear();
            var engine = new MatchEngine(cfg);
            IOpponentBrain lok = new RuleBasedBrain(ch.opponent, seed + 1);
            if (tutorial && ch.opponent.tutorial != null) lok = new ScriptedBrain(ch.opponent.tutorial, lok);
            var hans = new RuleBasedBrain(0.5f, 0.3f, seed + 2);

            var sb = new StringBuilder($"=== Match seed {seed} (tutorial {tutorial}) ===\n");
            var winner = MatchLoop.PlayToEnd(engine, hans, lok, log: ev =>
            {
                foreach (var e in ev) sb.AppendLine("  " + e);
            });
            sb.AppendLine($"Winner: {(winner?.ToString() ?? "STALLED")} after {engine.State.Round} rounds, Hans HP {engine.State.Get(Side.Player).Hp}");
            return sb.ToString();
        }

        public static string RunMany(int n)
        {
            var (ch, db, rules) = LoadData();
            int hansWins = 0, lokWins = 0, stalled = 0, rounds = 0, infected = 0, maxRounds = 0;
            for (int seed = 0; seed < n; seed++)
            {
                var save = SaveData.NewGame(ch, rules);
                var cfg = CampaignRules.BuildMatch(save, ch, rules, db, seed);
                cfg.DeckTopOrder.Clear();
                var engine = new MatchEngine(cfg);
                var w = MatchLoop.PlayToEnd(engine, new RuleBasedBrain(0.5f, 0.3f, seed * 7 + 1),
                                            new RuleBasedBrain(ch.opponent, seed * 7 + 2));
                if (w == Side.Player) hansWins++; else if (w == Side.Opponent) lokWins++; else stalled++;
                rounds += engine.State.Round;
                maxRounds = Mathf.Max(maxRounds, engine.State.Round);
                infected += engine.State.NewlyInfected.Count;
            }
            return $"[Rejection] {n} matches Ch1 (Hans AI vs Lok AI, no tutorial): Hans {hansWins} ({100f * hansWins / n:0.0}%), " +
                   $"Lok {lokWins}, stalled {stalled}, avg rounds {(float)rounds / n:0.0}, max rounds {maxRounds}, infected cards {infected}";
        }

        /// Cho batch mode: Unity.exe -batchmode -executeMethod Rejection.EditorTools.MatchSimulator.Batch
        public static void Batch()
        {
            Debug.Log(RunOne(1, true));
            Debug.Log(RunMany(1000));
        }
    }
}
