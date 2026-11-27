using System.Collections.Generic;
using UnityEngine;

namespace Rejection.Core
{
    [CreateAssetMenu(menuName = "Rejection/Card Database", fileName = "CardDatabase")]
    public class CardDatabase : ScriptableObject
    {
        public List<CardData> cards = new List<CardData>();

        public CardData Find(string id) => cards.Find(c => c != null && c.id == id);
    }
}
