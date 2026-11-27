using System.Linq;
using Rejection.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rejection.EditorTools
{
    /// Dựng Boot (GameManager + UI) và Mansion (greybox dựng lúc chạy), rồi xếp build: Boot, Mansion, DreamTable.
    public static class GameScenesBuilder
    {
        const string Folder = "Assets/_Project/Scenes";
        public const string BootPath = Folder + "/Boot.unity", MansionPath = Folder + "/Mansion.unity";

        [MenuItem("Rejection/Build Game Scenes (Boot + Mansion + DreamTable)")]
        public static void Build()
        {
            // Primitive tạo lúc chạy nhận Default-Material (shader Standard) → hồng trong bản build URP.
            // Placeholder lấy material URP Lit này từ Resources nên nó (và shader) được đóng vào build.
            const string baseMat = "Assets/_Project/Resources/PlaceholderLit.mat";
            // Shader PS1Lit (ART_STYLE mục 1): rung đỉnh, Lambert không bóng, sương.
            System.IO.Directory.CreateDirectory("Assets/_Project/Resources");
            var ps1 = Shader.Find("Rejection/PS1Lit");
            var bm = AssetDatabase.LoadAssetAtPath<Material>(baseMat);
            if (bm == null) AssetDatabase.CreateAsset(new Material(ps1), baseMat);
            else if (bm.shader != ps1) { bm.shader = ps1; EditorUtility.SetDirty(bm); }
            // Material cho ảnh 426×240 phóng ra màn hình: 15-bit + dither (Ps1Camera tải từ Resources).
            const string screenMat = "Assets/_Project/Resources/PS1Screen.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(screenMat) == null)
                AssetDatabase.CreateAsset(new Material(Shader.Find("Rejection/PS1Screen")), screenMat);
            AssetDatabase.SaveAssets();
            CastArtBuilder.Build();
            VoiceBankBuilder.Build();
            DreamTableSceneBuilder.Build();
            var art = TableArtBuilder.Build();

            // Boot: camera đen dự phòng (vẽ dưới mọi camera khác) và GameManager.
            var boot = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("BootCamera", typeof(Camera)).GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0;
            cam.depth = -100;
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.chapter1 = Load<ChapterData>(c => c.number == 1);
            gm.database = Load<CardDatabase>(_ => true);
            gm.rules = Load<MatchRulesData>(_ => true);
            gm.bodyFont = art.bodyFont;
            gm.scrawlFont = art.scrawlFont;
            gm.menuTheme = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/menu_theme.mp3");
            EditorSceneManager.SaveScene(boot, BootPath);

            // Mansion: tối, sương đen; hình khối do MansionGreybox dựng lúc chạy.
            var mansion = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.11f, 0.1f, 0.1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Color.black;
            RenderSettings.fogStartDistance = 5f;    // ART_STYLE: sương 6–10 m; bắt đầu sớm hơn chút cho tối
            RenderSettings.fogEndDistance = 10f;
            var g = new GameObject("Mansion").AddComponent<MansionGreybox>();
            g.art = art;
            g.cardBack = CardArt.Back;
            g.mansionArt = MansionArtBuilder.Build();
            EditorSceneManager.SaveScene(mansion, MansionPath);

            var order = new[] { BootPath, MansionPath, DreamTableSceneBuilder.ScenePath };
            EditorBuildSettings.scenes = order.Select(p => new EditorBuildSettingsScene(p, true))
                .Concat(EditorBuildSettings.scenes.Where(s => !order.Contains(s.path)))
                .ToArray();
            EditorSceneManager.OpenScene(BootPath);
            Debug.Log("[Rejection] Built Boot + Mansion + DreamTable");
        }

        static T Load<T>(System.Func<T, bool> pick) where T : Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g)))
                .FirstOrDefault(a => a != null && pick(a));
    }
}
