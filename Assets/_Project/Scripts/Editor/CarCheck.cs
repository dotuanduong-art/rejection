using UnityEditor;
using UnityEngine;

namespace Rejection.EditorTools
{
    /// Chụp nhanh model xe (batch): -executeMethod Rejection.EditorTools.CarCheck.Run → Logs/car_*.png
    public static class CarCheck
    {
        public static void Run()
        {
            var light = new GameObject("light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(40, 150, 0);
            RenderSettings.ambientLight = Color.gray;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Models/Vehicles/SuvInterior.obj");
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Models/Vehicles/suv.png");
            var go = Object.Instantiate(prefab);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { mainTexture = tex };
            mat.SetTexture("_BaseMap", tex);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++) ms[i] = mat;
                r.sharedMaterials = ms;
                Debug.Log($"CARPART {r.name} subs={ms.Length} bounds={r.bounds.min}..{r.bounds.max}");
            }
            foreach (var r in go.GetComponentsInChildren<Renderer>()) if (r.name.StartsWith("Body") || r.name.StartsWith("LDoor") || r.name.StartsWith("Hood")) r.enabled = false;
            PoseCheck.Shot("car_top", new Vector3(0, 4, 0.01f), Vector3.zero);
            PoseCheck.Shot("car_side", new Vector3(4.5f, 0.7f, -0.5f), new Vector3(0, 0.7f, -0.5f));
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.enabled = true;
            PoseCheck.Shot("car_driver", new Vector3(0.0f, 1.0f, -0.2f), new Vector3(-0.33f, 0.75f, 1.2f));
            PoseCheck.Shot("car_back", new Vector3(0, 1.0f, 0.5f), new Vector3(0, 0.6f, -1.3f));
            PoseCheck.Shot("car_out", new Vector3(-3, 2, 4), new Vector3(0, 0.5f, 0));
        }
    }
}
