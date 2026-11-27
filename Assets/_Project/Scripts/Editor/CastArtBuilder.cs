using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Gom model ở Art/Models/{Characters,Vehicles,Arms} thành Resources/CastArt.asset.
    public static class CastArtBuilder
    {
        const string AssetPath = "Assets/_Project/Resources/CastArt.asset", M = "Assets/_Project/Art/Models/";

        static CastArt.Model Get(string model, string tex) => new CastArt.Model
        {
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(M + model),
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(M + tex),
        };

        static CastArt.Model Char(string n) => Get($"Characters/{n}.fbx", $"Characters/{n}.png");

        [MenuItem("Rejection/Build Cast Art")]
        public static CastArt Build()
        {
            var a = AssetDatabase.LoadAssetAtPath<CastArt>(AssetPath);
            if (a == null)
            {
                a = ScriptableObject.CreateInstance<CastArt>();
                AssetDatabase.CreateAsset(a, AssetPath);
            }
            a.an = Char("Character_04");
            a.loc = Char("Character_02");
            a.thien = Char("Character_15");
            a.nhan = Char("Character_03");
            a.my = Char("Character_35_Female");
            a.vy = Char("Character_34_Female");
            a.diep = Char("Character_32_Female");
            a.desmond = Get("Desmond/psx-male-character.fbx", "Desmond/desmond-texture.png");
            AudioClip Sfx(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/_Project/Audio/intro_{n}.mp3");
            a.introEngine = Sfx("engine"); a.introFlash = Sfx("flash"); a.introCrash = Sfx("crash");
            a.introRavine = Sfx("ravine"); a.introSteps = Sfx("steps"); a.introCat = Sfx("cat"); a.introRain = Sfx("rain");
            a.introThunder = new[] { Sfx("thunder1"), Sfx("thunder2") };
            var vo = new System.Collections.Generic.List<AudioClip>();
            for (AudioClip c; (c = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/_Project/Audio/Voice/intro_vo_{vo.Count + 1:00}.mp3")) != null;) vo.Add(c);
            a.introVoice = vo.ToArray();
            if (vo.Count != 27) Debug.LogWarning($"[Rejection] Lồng tiếng mở đầu: {vo.Count}/27 câu");
            a.minivan = Get("Vehicles/Car4.obj", "Vehicles/car4_grey.png");
            a.suv = Get("Vehicles/SuvInterior.obj", "Vehicles/suv.png");
            a.wreck = Get("Vehicles/Car6.obj", "Vehicles/car6.png");
            a.arms = Get("Arms/Player_Arms.fbx", "Arms/PlayerArms.png");
            foreach (var m in new[] { a.an, a.loc, a.minivan, a.arms, a.suv })
                if (m.prefab == null) Debug.LogError("[Rejection] CastArt thiếu model");
            EditorUtility.SetDirty(a);
            AssetDatabase.SaveAssets();
            return a;
        }
    }
}
