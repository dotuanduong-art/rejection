using System.Linq;
using Rejection.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Rejection.EditorTools
{
    /// Dựng scene DreamTable placeholder: camera ngồi của Hans, đèn, và object bàn bài.
    /// Hình của bàn/ô/lá do CardTableController tự dựng lúc chạy, nên scene chỉ cần vài object.
    public static class DreamTableSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/DreamTable.unity";

        [MenuItem("Rejection/Build DreamTable Scene (placeholder)")]
        public static void Build()
        {
            if (AssetDatabase.FindAssets("t:ChapterData").Length == 0) Chapter1AssetGenerator.Generate();
            else CardArt.AssignAll();
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Scenes")) AssetDatabase.CreateFolder("Assets/_Project", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.06f, 0.05f, 0.06f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Color.black;
            RenderSettings.fogStartDistance = 1.2f;
            RenderSettings.fogEndDistance = 3.5f;

            const float tableY = 0.75f;
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.fieldOfView = 55;
            cam.nearClipPlane = 0.02f;
            camGo.transform.position = new Vector3(0, tableY + 0.52f, -0.62f);
            camGo.transform.LookAt(new Vector3(0, tableY, 0.12f));

            var lamp = new GameObject("Lamp", typeof(Light));
            var l = lamp.GetComponent<Light>();
            l.type = LightType.Spot;
            l.spotAngle = 75;
            l.range = 4;
            l.intensity = 6;
            l.color = new Color(1f, 0.9f, 0.78f);
            l.shadows = LightShadows.Soft;
            lamp.transform.position = new Vector3(0, tableY + 1.4f, 0.1f);
            lamp.transform.rotation = Quaternion.Euler(90, 0, 0);
            lamp.AddComponent<LampFlicker>();

            var table = new GameObject("CardTable");
            table.transform.position = new Vector3(0, tableY, 0);
            var ctrl = table.AddComponent<CardTableController>();
            ctrl.chapter = Load<ChapterData>(c => c.number == 1);
            ctrl.database = Load<CardDatabase>(_ => true);
            ctrl.rules = Load<MatchRulesData>(_ => true);
            ctrl.cardBack = CardArt.Back;
            ctrl.infectedBacks = CardArt.InfectedBacks();
            ctrl.art = TableArtBuilder.Build();
            AudioClip Sfx(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/_Project/Audio/{n}.mp3");
            ctrl.heartbeatClip = Sfx("card_heartbeat"); ctrl.knockClip = Sfx("card_knock"); ctrl.flipClip = Sfx("card_flip");
            ctrl.stitchClip = Sfx("card_stitch"); ctrl.drawClip = Sfx("card_draw");
            var amb = new GameObject("DreamAmbience").AddComponent<AudioSource>();
            amb.clip = Sfx("dream_ambience"); amb.loop = true; amb.volume = 0.45f; amb.playOnAwake = true;
            var input = table.AddComponent<TableInput>();
            input.cam = cam;
            input.table = ctrl;
            table.AddComponent<DebugOverlay>().table = ctrl;

            EditorSceneManager.SaveScene(scene, ScenePath);
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("[Rejection] DreamTable scene built at " + ScenePath);
        }

        static T Load<T>(System.Func<T, bool> pick) where T : Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g)))
                .FirstOrDefault(a => a != null && pick(a));
    }
}
