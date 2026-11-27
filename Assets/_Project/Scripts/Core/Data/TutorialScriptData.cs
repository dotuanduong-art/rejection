using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rejection.Core
{
    /// Kịch bản tutorial: sắp deck và nước đi theo vòng. Không phá luật.
    [CreateAssetMenu(menuName = "Rejection/Tutorial Script", fileName = "Tutorial_")]
    public class TutorialScriptData : ScriptableObject
    {
        [Tooltip("Card id theo đúng thứ tự rút: chia Hans, chia đối thủ, rồi mỗi vòng Hans rút trước, đối thủ sau.")]
        public List<string> deckTopOrder = new List<string>();
        public List<TutorialRound> rounds = new List<TutorialRound>();
    }

    [Serializable]
    public class TutorialRound
    {
        public List<ScriptedPlay> plays = new List<ScriptedPlay>();
        [Tooltip("Cue cử chỉ cho OpponentPuppet: push_card, tap_table, breathe, show_drawn")]
        public List<string> cues = new List<string>();
    }

    [Serializable]
    public struct ScriptedPlay
    {
        public string cardId;
        public BodySlot slot;
        public ScriptedPlay(string cardId, BodySlot slot) { this.cardId = cardId; this.slot = slot; }
    }
}
