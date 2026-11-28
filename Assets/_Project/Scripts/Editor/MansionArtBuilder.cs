using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Gom texture Art/Mansion (tools/process_mansion_textures.py) và model Art/Models thành asset MansionArt.
    public static class MansionArtBuilder
    {
        const string Tex = "Assets/_Project/Art/Mansion", Models = "Assets/_Project/Art/Models";
        const string AssetPath = Tex + "/MansionArt.asset";

        static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        [MenuItem("Rejection/Build Mansion Art")]
        public static MansionArt Build()
        {
            // Áp lại MansionArtImporter cho file đã import trước khi có importer (lọc point, không material).
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D t:Model", new[] { Tex, Models }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
            var a = Load<MansionArt>(AssetPath);
            if (a == null)
            {
                a = ScriptableObject.CreateInstance<MansionArt>();
                AssetDatabase.CreateAsset(a, AssetPath);
            }
            a.wallpaper = Load<Texture2D>(Tex + "/tex_wallpaper.png");
            a.floor = Load<Texture2D>(Tex + "/tex_floor.png");
            a.ceiling = Load<Texture2D>(Tex + "/tex_ceiling.png");
            a.door = Load<Texture2D>(Tex + "/tex_door.png");
            a.painting = Load<Texture2D>(Tex + "/painting.png");
            a.bookCover = Load<Texture2D>(Tex + "/cult_book_cover.png");
            a.bookPage = Load<Texture2D>(Tex + "/cult_book_page.png");
            a.ambience = Load<AudioClip>("Assets/_Project/Audio/mansion_ambience.mp3");
            a.sting = Load<AudioClip>("Assets/_Project/Audio/jumpscare_sting.mp3");
            a.swell = Load<AudioClip>("Assets/_Project/Audio/shadow_swell.mp3");
            a.doorLocked = Load<AudioClip>("Assets/_Project/Audio/door_locked.mp3");
            a.doorOpen = Load<AudioClip>("Assets/_Project/Audio/door_open.mp3");
            a.bang = Load<AudioClip>("Assets/_Project/Audio/bang.mp3");
            a.lullaby = Load<AudioClip>("Assets/_Project/Audio/lullaby.mp3");
            a.potFall = Load<AudioClip>("Assets/_Project/Audio/pot_fall.mp3");
            a.wallWhisper = Load<AudioClip>("Assets/_Project/Audio/wall_whisper.mp3");
            a.earWhisper = Load<AudioClip>("Assets/_Project/Audio/ear_whisper.mp3");
            AudioClip Sfx(string n) => Load<AudioClip>($"Assets/_Project/Audio/{n}.mp3");
            a.appleBite = Sfx("apple_bite"); a.clothTear = Sfx("cloth_tear"); a.paperRustle = Sfx("paper_rustle");
            a.pillGulp = Sfx("pill_gulp"); a.fridgeOpen = Sfx("fridge_open"); a.clockTick = Sfx("clock_tick");
            a.rain = Sfx("rain_window"); a.lampPop = Sfx("lamp_pop"); a.shopAmbience = Sfx("shop_ambience");
            a.steps = System.Array.ConvertAll(AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Project/Audio/Steps" }),
                g => Load<AudioClip>(AssetDatabase.GUIDToAssetPath(g)));
            a.mirrorFace = Load<Texture2D>(Tex + "/mirror_face.png");
            a.memoryPatch1 = Load<Texture2D>(Tex + "/memory_patch1.png");
            a.familyPhoto = Load<Texture2D>(Tex + "/family_photo.png");
            a.porchMemory = Load<Texture2D>(Tex + "/memory_porch.png");
            a.groupPhoto = Load<Texture2D>(Tex + "/group_photo.png");
            string f = Models + "/Furniture/";
            a.chair = Load<GameObject>(f + "chair.fbx"); a.chairTex = Load<Texture2D>(f + "chair128x128.png");
            a.couch = Load<GameObject>(f + "couch.fbx"); a.couchTex = Load<Texture2D>(f + "couch256x256.png");
            a.fridge = Load<GameObject>(f + "fridge.fbx"); a.fridgeTex = Load<Texture2D>(f + "fridge256x256.png");
            a.mattress = Load<GameObject>(f + "mattress.fbx"); a.mattressTex = Load<Texture2D>(f + "mattress256x256.png");
            a.shelf = Load<GameObject>(f + "shelf.fbx"); a.shelfTex = Load<Texture2D>(f + "shelf256x256.png");
            a.vase = Load<GameObject>(f + "vase.fbx"); a.vaseTex = Load<Texture2D>(f + "vase128x128.png");
            a.desmond = Load<GameObject>(Models + "/Desmond/psx-male-character.fbx");
            a.desmondTex = Load<Texture2D>(Models + "/Desmond/desmond-texture.png");
            // FBX (t:Model) và .glb (glTFast nhập thành GameObject) trong Kenney + External; tra theo tên file.
            var paths = new System.Collections.Generic.HashSet<string>();
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { Models + "/Kenney", Models + "/External" })) paths.Add(AssetDatabase.GUIDToAssetPath(g));
            foreach (var g in AssetDatabase.FindAssets("t:GameObject", new[] { Models + "/External" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (p.EndsWith(".glb")) paths.Add(p);
            }
            a.kenney = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(paths, p => Load<GameObject>(p)));
            a.foodTex = Load<Texture2D>(Models + "/Kenney/food_colormap.png");
            a.graveTex = Load<Texture2D>(Models + "/External/OilLantern/Textures/colormap.png");   // atlas màu chung của Kenney Graveyard Kit
            EditorUtility.SetDirty(a);
            AssetDatabase.SaveAssets();
            return a;
        }
    }

    /// Texture dinh thự và model: lọc Point cho chất PS1; model không tự tạo material (gán lúc chạy).
    class MansionArtImporter : AssetPostprocessor
    {
        static bool Ours(string p) => p.StartsWith("Assets/_Project/Art/Mansion/") || p.StartsWith("Assets/_Project/Art/Models/");

        void OnPreprocessTexture()
        {
            if (!Ours(assetPath)) return;
            var ti = (TextureImporter)assetImporter;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = true;
            ti.maxTextureSize = 512;
            ti.wrapMode = assetPath.Contains("painting") || assetPath.Contains("family_photo") || assetPath.Contains("group_photo") || assetPath.Contains("memory_porch") || assetPath.Contains("tex_door") || assetPath.Contains("cult_book") ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
        }

        void OnPreprocessModel()
        {
            if (!Ours(assetPath)) return;
            var mi = (ModelImporter)assetImporter;
            // Kenney Furniture Kit tô bằng màu material (không UV/texture) nên phải giữ material để đọc màu.
            mi.materialImportMode = assetPath.Contains("/Kenney/") ? ModelImporterMaterialImportMode.ImportViaMaterialDescription : ModelImporterMaterialImportMode.None;
            mi.importAnimation = false;
        }
    }
}
