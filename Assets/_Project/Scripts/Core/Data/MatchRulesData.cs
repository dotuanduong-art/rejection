using UnityEngine;

namespace Rejection.Core
{
    [CreateAssetMenu(menuName = "Rejection/Match Rules", fileName = "MatchRules")]
    public class MatchRulesData : ScriptableObject
    {
        public int heartbeatsPerRound = 3;
        public int drawPerRound = 2;
        public int openingHand = 3;          // Q2: vòng 1 không rút
        public int handLimit = 5;
        public int stitchesToCapture = 3;
        public int cardsPerRound = 2;        // Q1: giữ Tay thì +1
        public int startingMaxHp = 5;        // Q7

        public static MatchRulesData Default() => CreateInstance<MatchRulesData>();
    }
}
