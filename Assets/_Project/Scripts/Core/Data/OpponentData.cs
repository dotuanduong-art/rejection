using UnityEngine;

namespace Rejection.Core
{
    [CreateAssetMenu(menuName = "Rejection/Opponent", fileName = "Opponent_")]
    public class OpponentData : ScriptableObject
    {
        public FriendId friend;
        public string displayName;
        public BodySlot slot;
        [Range(0, 1)] public float aggression = 0.5f;
        [Range(0, 1)] public float noise = 0.15f;
        public TutorialScriptData tutorial;
        public AudioClip[] breathing;
    }
}
