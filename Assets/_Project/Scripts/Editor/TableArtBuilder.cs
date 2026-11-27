using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Rejection.EditorTools
{
    /// Gom texture ở Art/Table (xuất bởi tools/process_table_textures.py) thành asset TableArt.
    /// Material máu tạo sẵn thành asset để variant alpha-clip của URP Lit không bị strip khi build.
    public static class TableArtBuilder
    {
        public const string Folder = "Assets/_Project/Art/Table";
        const string AssetPath = Folder + "/TableArt.asset";

        static Texture2D Tex(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{Folder}/{name}.png");

        [MenuItem("Rejection/Build Table Art")]
        public static TableArt Build()
        {
            var art = AssetDatabase.LoadAssetAtPath<TableArt>(AssetPath);
            if (art == null)
            {
                art = ScriptableObject.CreateInstance<TableArt>();
                AssetDatabase.CreateAsset(art, AssetPath);
            }
            art.tableWood = Tex("tex_dream_table_wood");
            art.traySteel = Tex("tex_dream_tray_steel");
            art.cloth = Tex("tex_dream_cloth");
            art.skinStitched = Tex("tex_dream_skin_stitched");
            art.hoodie = Tex("tex_dream_hoodie");
            art.chartPaper = Tex("tex_dream_chart_paper");
            art.slotPrints = new[] { Tex("print_hand"), Tex("print_tongue"), Tex("print_eye"), Tex("print_leg"), Tex("print_heart") };
            art.bloodSplatter = DecalMaterial("M_BloodSplatter", Tex("decal_blood_splatter"));
            art.bloodSmear = DecalMaterial("M_BloodSmear", Tex("decal_blood_smear"));
            EnsureTmpEssentials();
            // Chữ đọc: EB Garamond (đủ dấu tiếng Việt). Ký hiệu ♥●○ Garamond không có thì lấy từ LiberationSans.
            // Help Me chỉ để trang trí (chữ in hoa không dấu, số); thiếu ký tự thì rơi về Garamond.
            var symbols = FontAsset("Assets/TextMesh Pro/Fonts/LiberationSans.ttf", $"{FontFolder}/Symbols SDF.asset", "♥●○");
            art.bodyFont = FontAsset($"{FontFolder}/EBGaramond.ttf", $"{FontFolder}/EBGaramond SDF.asset", BodyChars);
            art.scrawlFont = FontAsset($"{FontFolder}/HelpMe.ttf", $"{FontFolder}/HelpMe SDF.asset", Ascii);
            Fallback(art.bodyFont, symbols);
            Fallback(art.scrawlFont, art.bodyFont);
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            return art;
        }

        const string FontFolder = "Assets/_Project/Art/Fonts";
        const string TmpSettings = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        const string Ascii = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";
        const string BodyChars = Ascii + "♥●○·–—…ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯưẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ";

        /// TextMeshPro cần shader và TMP Settings trong Assets; nhập gói Essential Resources đi kèm uGUI nếu chưa có.
        static void EnsureTmpEssentials()
        {
            if (File.Exists(TmpSettings)) return;
            var pkg = Path.GetFullPath("Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage");
            AssetDatabase.ImportPackage(pkg, false);
            AssetDatabase.Refresh();
        }

        /// Font SDF động, nạp sẵn bộ ký tự cần dùng để atlas được lưu cùng asset.
        static TMP_FontAsset FontAsset(string ttfPath, string assetPath, string chars)
        {
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (fa == null)
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
                if (font == null) { Debug.LogError("[Rejection] Thiếu font " + ttfPath); return null; }
                fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                fa.name = Path.GetFileNameWithoutExtension(assetPath);
                AssetDatabase.CreateAsset(fa, assetPath);
                fa.atlasTextures[0].name = fa.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
                fa.material.name = fa.name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
            }
            if (!fa.TryAddCharacters(chars, out var missing) && !string.IsNullOrEmpty(missing))
                Debug.Log($"[Rejection] {fa.name} không có {missing.Length} ký tự (sẽ dùng fallback)");
            EditorUtility.SetDirty(fa);
            return fa;
        }

        static void Fallback(TMP_FontAsset font, TMP_FontAsset fallback)
        {
            if (font == null || fallback == null) return;
            font.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
            EditorUtility.SetDirty(font);
        }

        static Material DecalMaterial(string name, Texture2D tex)
        {
            if (tex == null) return null;
            var path = $"{Folder}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_AlphaClip", 1);
            m.SetFloat("_Cutoff", 0.35f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Smoothness", 0.55f);   // máu còn ướt, bắt sáng đèn
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            EditorUtility.SetDirty(m);
            return m;
        }
    }

    /// Texture bàn: lọc Point + mipmap cho chất PS1, decal giữ alpha.
    class TableArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(TableArtBuilder.Folder + "/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = true;
            ti.filterMode = FilterMode.Point;
            ti.maxTextureSize = 512;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            bool decal = System.IO.Path.GetFileName(assetPath).StartsWith("decal_");
            ti.alphaIsTransparency = decal;
            ti.wrapMode = decal || System.IO.Path.GetFileName(assetPath).StartsWith("print_") ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
        }
    }
}
