using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rejection.Core
{
    [CreateAssetMenu(menuName = "Rejection/Chapter", fileName = "Chapter_")]
    public class ChapterData : ScriptableObject
    {
        public int number = 1;
        public List<BodySlot> openSlots = new List<BodySlot> { BodySlot.Hand };
        public int slotsToWin = 1;                                    // Q4
        public OpponentData opponent;
        public List<CardCount> startingDeck = new List<CardCount>();   // chỉ Ch1
        public List<string> worldCardPickupIds = new List<string>();  // secret ending
        public bool showNumbers;                                       // Q14
    }

    [Serializable]
    public struct CardCount
    {
        public CardData card;
        public int count;
        public CardCount(CardData card, int count) { this.card = card; this.count = count; }
    }
}
