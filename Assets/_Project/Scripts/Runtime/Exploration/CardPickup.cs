using System.Collections;
using System.Collections.Generic;
using Rejection.Core;
using UnityEngine;

namespace Rejection
{
    /// Lá bài nằm trong dinh thự: nhặt thì vào deck, ghi pickupId, lưu checkpoint. Đã nhặt thì không hiện lại.
    public class CardPickup : Interactable
    {
        public string pickupId;
        public string cardId;
        public string checkpoint = "living";

        void Reset() => prompt = "Nhặt";

        void Start()
        {
            if (GM != null && GM.Save.pickedCardIds.Contains(pickupId)) gameObject.SetActive(false);
        }

        public override void Interact()
        {
            var card = GM.database.Find(cardId);
            if (card == null) { Debug.LogError("[Rejection] CardPickup: không có lá " + cardId); return; }
            if (!CampaignRules.AddPickup(GM.Save, pickupId, card))
            {
                GameUI.I.Say("Đầy tay rồi, không cầm thêm được.");
                return;
            }
            GameUI.I.Say($"Một lá bài: {card.displayName}.");
            GM.Checkpoint(checkpoint);
            gameObject.SetActive(false);
        }
    }
}
