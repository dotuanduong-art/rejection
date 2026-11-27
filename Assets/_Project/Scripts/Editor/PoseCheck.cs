using System.IO;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Chụp nhanh dáng nhân vật dựng bằng code (không cần Play). Batch:
    /// -executeMethod Rejection.EditorTools.PoseCheck.Run   → Logs/pose_*.png
    public static class PoseCheck
    {
        public static void Run()
        {
            Directory.CreateDirectory("Logs");
            var light = new GameObject("light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(40, 150, 0);
            RenderSettings.ambientLight = Color.gray;
            var puppet = OpponentPuppet.Create(null, Vector3.zero, null);
            puppet.transform.position = Vector3.zero;
            foreach (var rig in Object.FindObjectsByType<CharacterRig>(FindObjectsSortMode.None)) rig.Solve();
            Shot("pose_lok_front", new Vector3(0, 0.6f, -1.6f), new Vector3(0, 0.3f, 0));
            Shot("pose_lok_side", new Vector3(1.8f, 0.6f, 0), new Vector3(0, 0.2f, 0));
            Object.DestroyImmediate(puppet.gameObject);
        }

        internal static void Shot(string name, Vector3 pos, Vector3 look)
        {
            var cam = new GameObject("cam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.35f, 0.35f, 0.4f);
            cam.fieldOfView = 50;
            cam.transform.position = pos;
            cam.transform.LookAt(look);
            var rt = new RenderTexture(512, 512, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(512, 512, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
            File.WriteAllBytes($"Logs/{name}.png", t.EncodeToPNG());
            RenderTexture.active = null;
            Object.DestroyImmediate(cam.gameObject);
        }
    }
}
