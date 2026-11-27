using System;
using UnityEngine;

namespace Rejection
{
    /// Model nhân vật + xe (PSX, free/CC0, xem LICENSE trong Art/Models). Editor (CastArtBuilder) tạo asset này trong Resources.
    public class CastArt : ScriptableObject
    {
        [Serializable]
        public struct Model
        {
            public GameObject prefab;
            public Texture2D tex;
        }

        public Model an, loc, thien, nhan, my, vy, diep;
        public Model desmond;
        public Model minivan, wreck, arms, suv;
        [Header("Âm thanh đoạn mở đầu (ElevenLabs)")]
        public AudioClip[] introVoice;   // Audio/Voice/intro_vo_01.. theo thứ tự câu thoại
        public AudioClip introEngine, introFlash, introCrash, introRavine, introSteps, introCat, introRain;
        public AudioClip[] introThunder;

        static CastArt cached;
        public static CastArt Load() => cached != null ? cached : cached = Resources.Load<CastArt>("CastArt");
    }
}
