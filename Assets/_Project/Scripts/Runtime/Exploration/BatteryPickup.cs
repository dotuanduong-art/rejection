using UnityEngine;

namespace Rejection
{
    /// Cục pin nằm đâu đó trong nhà: nhặt thì nạp vào đèn, mỗi cục một lần (flag theo id).
    public class BatteryPickup : Interactable
    {
        public string id;
        public float amount = 0.4f;
        public AudioClip sound;

        void Start()
        {
            prompt = "Nhặt";
            if (GM != null && GM.Save.HasFlag(id)) gameObject.SetActive(false);
        }

        public override void Interact()
        {
            GM.Save.SetFlag(id);
            if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position, 0.8f);
            if (Flashlight.I != null) Flashlight.I.AddBattery(amount);
            else GM.Save.battery = Mathf.Clamp01(GM.Save.battery + amount);
            gameObject.SetActive(false);
        }
    }
}
