using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Chụp từng model FBX trong một thư mục (mặt trước, nền xám) để chọn model bằng mắt. Chạy batch:
    /// -executeMethod Rejection.EditorTools.ModelLineup.Run -lineupDir Assets/_Import_tmp -lineupOut Logs/lineup
    public static class ModelLineup
    {
        public static void Run()
        {
            var args = System.Environment.GetCommandLineArgs();
            string dir = Arg(args, "-lineupDir", "Assets/_Import_tmp"), outDir = Arg(args, "-lineupOut", "Logs/lineup");
            Directory.CreateDirectory(outDir);
            var cam = new GameObject("cam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.45f, 0.45f);
            var rt = new RenderTexture(256, 512, 24);
            cam.targetTexture = rt;
            var lit = new GameObject("light").AddComponent<Light>();
            lit.type = LightType.Directional;
            lit.transform.rotation = Quaternion.Euler(30, 160, 0);
            RenderSettings.ambientLight = Color.gray;
            var shader = Shader.Find("Unlit/Texture");
            foreach (var path in Directory.GetFiles(dir, "*.*").Where(p => p.EndsWith(".fbx") || p.EndsWith(".obj")))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Unix(path));
                if (prefab == null) continue;
                var go = Object.Instantiate(prefab);
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Unix(Path.ChangeExtension(path, ".png")));
                var mat = new Material(shader) { mainTexture = tex };
                foreach (var r in go.GetComponentsInChildren<Renderer>()) { var m = new Material[r.sharedMaterials.Length]; for (int i = 0; i < m.Length; i++) m[i] = mat; r.sharedMaterials = m; }
                var b = new Bounds(go.transform.position, Vector3.zero);
                foreach (var r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                foreach (var (suffix, dirv) in new[] { ("", Vector3.forward), ("_side", Vector3.right) })
                {
                    cam.orthographic = true;
                    cam.orthographicSize = Mathf.Max(b.extents.y, Mathf.Max(b.extents.x, b.extents.z) * 2) * 1.05f;
                    cam.transform.position = b.center + dirv * (b.extents.magnitude * 3);
                    cam.transform.LookAt(b.center);
                    cam.Render();
                    RenderTexture.active = rt;
                    var t = new Texture2D(256, 512, TextureFormat.RGB24, false);
                    t.ReadPixels(new Rect(0, 0, 256, 512), 0, 0);
                    File.WriteAllBytes(Path.Combine(outDir, Path.GetFileNameWithoutExtension(path) + suffix + ".png"), t.EncodeToPNG());
                    if (suffix == "") Debug.Log($"[Lineup] {path} height={b.size.y:F2} tris={Tris(go)}");
                }
                Object.DestroyImmediate(go);
            }
        }

        static int Tris(GameObject go)
        {
            int n = 0;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                if (m != null) n += m.triangles.Length / 3;
            }
            return n;
        }

        static string Unix(string p) => p.Replace(Path.DirectorySeparatorChar, '/');

        static string Arg(string[] a, string k, string d) { int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    }
}
