using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Rejection
{
    /// Đoạn phim mở đầu dựng trong engine (KICH_BAN cảnh 0.1–0.2): xe bảy chỗ lên đèo Phù Vân, con mèo đen,
    /// lao xuống vực, tỉnh dậy treo ngược, ông Đức tới với ngọn đèn bão. Cả cảnh dựng bằng code trong một scene tạm.
    /// Giữ Space/Esc 1 giây để bỏ qua.
    public class IntroCutscene : MonoBehaviour
    {
        /// Test bật để chạy thật dù GameUI.AutoAdvance đang bật.
        public static bool ForcePlay;
        /// Mốc của cảnh (test chụp ảnh): "road", "car", "flash", "cat", "crash", "wreck", "lantern".
        public static event Action<string> Beat;

        // Intro thử giọng Quan Thoại: tên Hán-Việt đủ họ (phụ đề vẫn tiếng Việt). Phần còn lại của game chưa đổi.
        const string Nhan = "Lâm Nhân", An = "Tô Ân", My = "Bạch My", Thien = "Trần Thiện", Vy = "Liễu Vy", Loc = "Hạ Lộc", Duc = "Bác sĩ Đổng Đức";
        // Hướng model xe OBJ so với +Z (chỉnh nếu xe chạy lùi).
        const float CarYaw = 0;
        const float Speed = 11, Ravine = -35, RailX = 4.4f;
        const int RoadLen = 2400;   // đủ dài cho cả đoạn hội thoại (~2 phút × 11 m/s), không hụt đường

        CastArt cast;
        Transform world, car, interior, camRig, cam, cat, lantern, wheelL, wheelR, thienAim;
        CharacterRig an, loc, my, thien, vy, ghost;
        readonly List<Transform> rails = new List<Transform>();
        readonly List<Transform> wipers = new List<Transform>();
        Transform wheel;
        float steer;
        AudioSource engine, sfx, voice, rainLoop;
        ParticleSystem rain;
        Light[] heads;
        readonly List<GameObject> beams = new List<GameObject>();
        bool driving = true, follow, done;
        float shake;
        Ps1Camera ps1;
        GameObject demon;
        // Ai đang nói: người nghe quay đầu nhìn người nói, người nói nhìn người vừa nói trước đó.
        CharacterRig[] passengers;
        CharacterRig talkerRig;
        Transform talker, prevTalker;
        bool lookAround = true, anBusy;
        // Hấp hối ở đáy vực: mí mắt sụp/mở, nhòe, chao.
        RectTransform lidTop, lidBot;
        float lid = 1, dizzy;
        int lidJob;
        bool dying;
        const float LidRest = 0.72f;

        public static IEnumerator Play()
        {
            if (GameUI.AutoAdvance && !ForcePlay) yield break;
            var prev = SceneManager.GetActiveScene();
            var scene = SceneManager.CreateScene("Intro");
            SceneManager.SetActiveScene(scene);
            var c = new GameObject("Intro").AddComponent<IntroCutscene>();
            c.Build();
            var ui = GameUI.I;
            var run = c.StartCoroutine(c.Sequence());
            ui.SetPrompt("Giữ Space để bỏ qua");
            float held = 0, hintUntil = Time.unscaledTime + 5;
            while (!c.done)
            {
                if (Time.unscaledTime > hintUntil) ui.SetPrompt("");
                var kb = Keyboard.current;
                held = kb != null && (kb.spaceKey.isPressed || kb.escapeKey.isPressed) ? held + Time.unscaledDeltaTime : 0;
                if (held > 1f) { c.StopCoroutine(run); yield return ui.Fade(1, 0.4f); break; }
                yield return null;
            }
            ui.SetPrompt("");
            ui.Say("", 0.01f);
            SceneManager.SetActiveScene(prev);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        // ───────────────────────── Dựng cảnh ─────────────────────────

        void Build()
        {
            cast = CastArt.Load();
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.22f, 0.24f, 0.3f);
            RenderSettings.fogStartDistance = 6;
            RenderSettings.fogEndDistance = 75;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.38f, 0.46f);
            var sun = lightning = new GameObject("Dusk").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 0.7f;
            sun.color = new Color(0.55f, 0.6f, 0.8f);
            sun.transform.rotation = Quaternion.Euler(25, -40, 0);

            world = new GameObject("World").transform;
            world.SetParent(transform, false);
            Road();
            Car();
            Cat();
            Demon();
            Eyelids();
            sfx = gameObject.AddComponent<AudioSource>();
            voice = gameObject.AddComponent<AudioSource>();
            NoShadows();
        }

        /// Chỉ đèn pha đổ bóng (đèn điểm 6 shadow map mỗi cái, tràn atlas).
        void NoShadows()
        {
            foreach (var l in GetComponentsInChildren<Light>(true)) l.shadows = l.type == LightType.Spot ? LightShadows.Hard : LightShadows.None;
        }

        void Road()
        {
            var asphalt = new Color(0.12f, 0.12f, 0.13f);
            Placeholder.Box("Road", world, new Vector3(0, -0.05f, RoadLen / 2f), new Vector3(9, 0.1f, RoadLen + 100), asphalt);
            for (int z = 0; z < RoadLen; z += 9) Placeholder.Box("Dash", world, new Vector3(0, 0.005f, z), new Vector3(0.12f, 0.01f, 3), new Color(0.7f, 0.68f, 0.6f));
            // Vách núi bên trái, vực bên phải (đáy vực là bùn đất, ướt mưa).
            Placeholder.Box("Cliff", world, new Vector3(-10, 12, RoadLen / 2f), new Vector3(11, 25, RoadLen + 100), new Color(0.2f, 0.19f, 0.18f));
            Placeholder.Box("RoadEdge", world, new Vector3(RailX + 0.6f, -2, RoadLen / 2f), new Vector3(1.2f, 4, RoadLen + 100), new Color(0.22f, 0.2f, 0.19f));
            Placeholder.Box("RavineFloor", world, new Vector3(60, Ravine - 0.5f, RoadLen / 2f), new Vector3(110, 1, RoadLen + 100), new Color(0.24f, 0.22f, 0.19f));
            var rnd = new System.Random(7);
            for (int i = 0; i < 220; i++)
            {
                float x = 12 + (float)rnd.NextDouble() * 80, z = (float)rnd.NextDouble() * RoadLen, h = 6 + (float)rnd.NextDouble() * 8;
                Placeholder.Box("Pine", world, new Vector3(x, Ravine + h / 2, z), new Vector3(1.2f, h, 1.2f), new Color(0.06f, 0.09f, 0.08f));
            }
            // Lan can: cột mỗi 3 m, thanh ray chia đoạn 6 m (đoạn bị xe húc bay đi).
            var steel = new Color(0.55f, 0.56f, 0.55f);
            for (int z = 0; z < RoadLen; z += 3) Placeholder.Box("Post", world, new Vector3(RailX, 0.35f, z), new Vector3(0.1f, 0.7f, 0.1f), steel);
            for (int z = 0; z < RoadLen; z += 6) rails.Add(Placeholder.Box("Rail", world, new Vector3(RailX, 0.6f, z + 3), new Vector3(0.06f, 0.25f, 6), steel).transform);
        }

        void Car()
        {
            car = new GameObject("Car").transform;
            car.SetParent(world, false);
            car.localPosition = new Vector3(1.8f, 0, 0);
            var body = Suv(cast != null ? cast.suv : default);
            heads = new Light[2];
            for (int i = 0; i < 2; i++)
            {
                var l = new GameObject("Headlight").AddComponent<Light>();
                l.transform.SetParent(car, false);
                l.transform.localPosition = new Vector3(i == 0 ? -0.55f : 0.55f, 0.85f, 3.0f);
                l.transform.localRotation = Quaternion.Euler(3, 0, 0);
                l.type = LightType.Spot;
                l.range = 50;
                l.spotAngle = 50;
                l.intensity = 220;
                l.color = new Color(1f, 0.93f, 0.78f);
                heads[i] = l;
                // Luồng sáng giả (nón cộng sáng, mờ dần theo chiều dài) + mặt kính đèn phát sáng.
                var beam = new GameObject("Beam", typeof(MeshFilter), typeof(MeshRenderer));
                beam.transform.SetParent(l.transform, false);
                beam.GetComponent<MeshFilter>().sharedMesh = Cone(22, 0.12f, 4.2f);
                var br = beam.GetComponent<MeshRenderer>();
                br.sharedMaterial = BeamMaterial();
                br.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                br.receiveShadows = false;
                beams.Add(beam);
                Glow(Placeholder.Box("Headlamp", car, new Vector3(i == 0 ? -0.55f : 0.55f, 0.85f, 3.03f), new Vector3(0.24f, 0.14f, 0.03f), new Color(1f, 0.95f, 0.8f)), 1);
            }

            interior = new GameObject("Interior").transform;
            interior.SetParent(car, false);
            interior.localPosition = new Vector3(0, 0.5f, 0);
            // Khoang xe là model (Red Suv PSX, CC0) đã kéo dài thành 7 chỗ: táp-lô, vô-lăng, ghế trước, băng sau.
            // Hàng ghế giữa (Lộc, My) là ghế dựng thêm trong đoạn thân xe kéo dài.
            var fabric = new Color(0.2f, 0.18f, 0.17f);
            var plastic = new Color(0.11f, 0.11f, 0.12f);
            // Gạt mưa quét đi quét lại trên kính (xoay trong mặt phẳng kính).
            var glass = Point("Windshield", interior, new Vector3(0, 0.76f, 1.7f));
            glass.localRotation = Quaternion.Euler(-30, 0, 0);
            foreach (var x in new[] { -0.55f, 0.1f })
            {
                var pivot = Point("Wiper", glass, new Vector3(x, 0, -0.02f));
                Placeholder.Box("Blade", pivot, new Vector3(0, 0.27f, 0), new Vector3(0.02f, 0.54f, 0.015f), new Color(0.05f, 0.05f, 0.05f));
                wipers.Add(pivot);
            }

            // Vô-lăng của model gắn vào trục quay của mình: tay Ân bám vành nên quay theo khi đánh lái.
            wheel = Point("Wheel", interior, new Vector3(-0.48f, 0.6f, 1.2f));
            var sw = body != null ? body.Find("SteeringWheel_Circle.003") : null;
            if (sw != null)
            {
                wheel.position = sw.GetComponent<Renderer>().bounds.center;
                sw.SetParent(wheel, true);
            }
            wheel.localRotation = Quaternion.Euler(25, 0, 0);
            const float R = 0.22f;
            wheelL = Point("WheelL", wheel, new Vector3(-R, 0.02f, -0.02f));
            wheelR = Point("WheelR", wheel, new Vector3(R, 0.02f, -0.02f));
            thienAim = Point("CameraHand", interior, new Vector3(-0.42f, 1.02f, -0.78f));
            var glow = new GameObject("DashGlow").AddComponent<Light>();
            glow.transform.SetParent(interior, false);
            glow.transform.localPosition = new Vector3(-0.1f, 0.9f, 1.3f);
            glow.type = LightType.Point;
            glow.range = 2.6f;
            glow.intensity = 3.5f;
            glow.color = new Color(0.55f, 0.8f, 0.75f);

            // Ghế: trước (Ân lái bên trái, Nhân ghế phụ), hàng hai (Lộc, My), hàng ba (Thiện, Vy, ghế trống).
            var seats = new[] { (-0.4f, 0.9f), (0.4f, 0.9f), (-0.4f, -0.15f), (0.4f, -0.15f), (-0.5f, -1.25f), (0f, -1.25f), (0.5f, -1.25f) };
            foreach (var (x, z) in seats)
            {
                if (body != null && z != -0.15f) continue;   // model đã có ghế trước và băng sau
                Placeholder.Box("Seat", interior, new Vector3(x, 0.3f, z), new Vector3(0.48f, 0.12f, 0.5f), fabric);
                Placeholder.Box("SeatBack", interior, new Vector3(x, 0.62f, z - 0.27f), new Vector3(0.48f, z > 0 ? 0.56f : 0.6f, 0.1f), fabric);
            }
            an = Seat(cast?.an, An, -0.4f, 0.9f, 1.72f);
            if (an != null) { an.leftTarget = wheelL; an.rightTarget = wheelR; an.elbowHint = new Vector3(1, -1, -0.6f); an.lean = 0.05f; }
            loc = Seat(cast?.loc, Loc, -0.4f, -0.15f, 1.75f);
            if (loc != null) loc.lean = 0.35f;
            my = Seat(cast?.my, My, 0.4f, -0.15f, 1.6f);
            thien = Seat(cast?.thien, Thien, -0.5f, -1.25f, 1.72f);
            vy = Seat(cast?.vy, Vy, 0f, -1.25f, 1.58f);
            // Đứa bé áo vá trên ghế thứ bảy: chỉ hiện trong khung hình flash.
            ghost = Seat(cast?.diep, "Ghost", 0.5f, -1.25f, 1.15f);
            if (ghost != null)
            {
                foreach (var r in ghost.GetComponentsInChildren<Renderer>()) r.material.SetColor("_BaseColor", new Color(0.75f, 0.78f, 0.8f));
                ghost.headTurn = new Vector2(5, -15);
                ghost.gameObject.SetActive(false);
            }

            camRig = Point("NhanEyes", interior, new Vector3(0.36f, 0.98f, 0.92f));
            var dome = new GameObject("Dome").AddComponent<Light>();
            dome.transform.SetParent(interior, false);
            dome.transform.localPosition = new Vector3(0, 1.2f, -0.4f);
            dome.type = LightType.Point;
            dome.range = 3.2f;
            dome.intensity = 2.4f;
            dome.color = new Color(1f, 0.8f, 0.6f);
            var c = new GameObject("IntroCamera").AddComponent<Camera>();
            c.tag = "MainCamera";
            c.fieldOfView = 64;
            c.nearClipPlane = 0.04f;
            c.depth = 5;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = RenderSettings.fogColor;
            ps1 = c.gameObject.AddComponent<Ps1Camera>();
            c.gameObject.AddComponent<AudioListener>();
            cam = c.transform;
            cam.SetParent(camRig, false);

            engine = car.gameObject.AddComponent<AudioSource>();
            engine.clip = cast?.introEngine;
            engine.loop = true;
            engine.volume = 0.6f;
            rainLoop = gameObject.AddComponent<AudioSource>();
            rainLoop.clip = cast?.introRain;
            rainLoop.loop = true;
            rainLoop.volume = 0.18f;   // nền, không lấn thoại

            // Mưa núi: hạt rơi nhanh, kéo dài thành vệt.
            rain = new GameObject("Rain").AddComponent<ParticleSystem>();
            rain.transform.SetParent(car, false);
            rain.transform.localPosition = new Vector3(0, 7, 10);
            var main = rain.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 0.9f;
            main.startSpeed = 0;
            main.startSize = 0.025f;
            main.gravityModifier = 2.2f;
            main.maxParticles = 6000;
            var shape = rain.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(18, 1, 26);
            var em = rain.emission;
            em.rateOverTime = 250;   // lất phất từ đầu, nặng hạt dần khi sương xuống
            var pr = rain.GetComponent<ParticleSystemRenderer>();
            pr.renderMode = ParticleSystemRenderMode.Stretch;
            pr.velocityScale = 0.06f;
            pr.lengthScale = 1;
            pr.material = new Material(Placeholder.BaseMaterial) { color = new Color(0.55f, 0.6f, 0.68f) };
            // Xe không có kính dựng: hạt mưa lọt vào khoang lái thì xóa luôn.
            var cabin = new GameObject("CabinRainStop").AddComponent<BoxCollider>();
            cabin.transform.SetParent(interior, false);
            cabin.isTrigger = true;
            cabin.center = new Vector3(0, 0.7f, -0.1f);
            cabin.size = new Vector3(1.8f, 1.5f, 4.5f);
            var trig = rain.trigger;
            trig.enabled = true;
            trig.AddCollider(cabin);
            trig.inside = ParticleSystemOverlapAction.Kill;
            trig.enter = ParticleSystemOverlapAction.Kill;
            passengers = new[] { an, loc, my, thien, vy };
        }

        static Material beamMat;
        static Material BeamMaterial()
        {
            if (beamMat != null) return beamMat;
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) { float k = Mathf.Pow(1 - y / 63f, 1.6f); tex.SetPixel(0, y, new Color(k, k, k, 1)); }
            tex.Apply();
            beamMat = new Material(Placeholder.BaseMaterial) { renderQueue = 3000 };
            beamMat.SetTexture("_BaseMap", tex);
            beamMat.SetColor("_BaseColor", new Color(0.16f, 0.145f, 0.12f));
            beamMat.SetFloat("_Emission", 1);
            beamMat.SetFloat("_Unlit", 1);
            beamMat.SetFloat("_SrcBlend", 1);
            beamMat.SetFloat("_DstBlend", 1);
            beamMat.SetFloat("_ZWrite", 0);
            beamMat.SetFloat("_Cull", 0);
            return beamMat;
        }

        /// Nón hở hai đầu dọc +Z: v = 0 ở gốc, 1 ở đầu xa.
        static Mesh Cone(float len, float r0, float r1, int seg = 14)
        {
            var v = new List<Vector3>();
            var uv = new List<Vector2>();
            var tri = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float a = i * Mathf.PI * 2 / seg;
                var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                v.Add(d * r0); uv.Add(new Vector2(i / (float)seg, 0));
                v.Add(d * r1 + Vector3.forward * len); uv.Add(new Vector2(i / (float)seg, 1));
            }
            for (int i = 0; i < seg; i++) { int a = i * 2; tri.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 }); }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetUVs(0, uv);
            m.SetTriangles(tri, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        /// Con quỷ gầy trắng ngồi chồm hỗm trên mỏm đá vách núi, nhìn xuống đường: chỉ hiện trong khung hình flash.
        void Demon()
        {
            demon = new GameObject("Demon");
            var d = demon.transform;
            d.SetParent(world, false);
            d.localScale = Vector3.one * 1.6f;
            Placeholder.Box("Ledge", d, new Vector3(0, -0.45f, -0.5f), new Vector3(2.2f, 0.9f, 2.8f), new Color(0.2f, 0.19f, 0.18f));
            var skin = new Color(0.66f, 0.64f, 0.58f);
            var body = Point("Body", d, Vector3.zero);
            body.localRotation = Quaternion.Euler(38, 0, 0);   // chồm người ra mép đá
            var parts = new List<GameObject>
            {
                Placeholder.Shape(PrimitiveType.Capsule, "Torso", body, new Vector3(0, 0.9f, 0), new Vector3(0.5f, 0.75f, 0.38f), skin),
                Placeholder.Shape(PrimitiveType.Sphere, "Head", body, new Vector3(0, 1.85f, 0.22f), new Vector3(0.4f, 0.52f, 0.42f), skin),
            };
            Placeholder.Box("Mouth", body, new Vector3(0, 1.66f, 0.42f), new Vector3(0.2f, 0.05f, 0.03f), new Color(0.05f, 0, 0));
            foreach (var s in new[] { -1f, 1f })
            {
                Glow(Placeholder.Shape(PrimitiveType.Sphere, "Eye", body, new Vector3(s * 0.09f, 1.9f, 0.41f), Vector3.one * 0.07f, new Color(1f, 0.12f, 0.08f)), 1);
                var arm = Placeholder.Box("Arm", body, new Vector3(s * 0.36f, 0.45f, 0.5f), new Vector3(0.08f, 1.8f, 0.08f), skin);
                arm.transform.localRotation = Quaternion.Euler(-30, 0, -s * 6);
                parts.Add(arm);
                parts.Add(Placeholder.Box("Claw", body, new Vector3(s * 0.42f, -0.4f, 1.0f), new Vector3(0.14f, 0.3f, 0.05f), skin));
                var thigh = Placeholder.Box("Thigh", d, new Vector3(s * 0.26f, 0.35f, 0.2f), new Vector3(0.15f, 0.75f, 0.15f), skin);
                thigh.transform.localRotation = Quaternion.Euler(-60, 0, 0);
                parts.Add(thigh);
                parts.Add(Placeholder.Box("Shin", d, new Vector3(s * 0.26f, 0.25f, -0.1f), new Vector3(0.12f, 0.5f, 0.12f), skin));
            }
            foreach (var p in parts) Glow(p, 0.3f);
            demon.SetActive(false);
        }

        void Eyelids()
        {
            var go = new GameObject("Eyelids", typeof(Canvas));
            go.transform.SetParent(transform, false);
            var cv = go.GetComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 50;   // trên ảnh PS1 (0), dưới phụ đề GameUI (100)
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) tex.SetPixel(0, y, new Color(1, 1, 1, Mathf.Clamp01(y / 63f / 0.2f)));   // mép mí mềm
            tex.Apply();
            lidTop = MakeLid(go.transform, tex, false);
            lidBot = MakeLid(go.transform, tex, true);
            SetLids(1);
        }

        static RectTransform MakeLid(Transform parent, Texture2D tex, bool flip)
        {
            var g = new GameObject(flip ? "LidBottom" : "LidTop", typeof(UnityEngine.UI.RawImage));
            g.transform.SetParent(parent, false);
            var img = g.GetComponent<UnityEngine.UI.RawImage>();
            img.texture = tex;
            img.color = Color.black;
            img.raycastTarget = false;
            if (flip) img.uvRect = new Rect(0, 1, 1, -1);
            img.rectTransform.offsetMin = img.rectTransform.offsetMax = Vector2.zero;
            return img.rectTransform;
        }

        /// 1 = mắt mở hẳn, 0 = nhắm kín.
        void SetLids(float open)
        {
            lid = open;
            float a = Mathf.Lerp(0.3f, 1.0f, open);
            lidTop.anchorMin = new Vector2(0, a);
            lidTop.anchorMax = new Vector2(1, a + 0.9f);
            lidBot.anchorMin = new Vector2(0, 1 - a - 0.9f);
            lidBot.anchorMax = new Vector2(1, 1 - a);
        }

        /// Lệnh mí mắt mới nhất thắng (cái chớp mắt nền tự dừng khi có lệnh khác).
        IEnumerator Lid(float to, float secs)
        {
            int job = ++lidJob;
            float from = lid;
            for (float t = 0; t < secs; t += Time.deltaTime)
            {
                if (job != lidJob) yield break;
                SetLids(Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / secs)));
                yield return null;
            }
            if (job == lidJob) SetLids(to);
        }

        IEnumerator Blinking()
        {
            while (dying)
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(2.2f, 4.5f));
                if (!dying) yield break;
                yield return Lid(0.03f, 0.2f);
                yield return new WaitForSeconds(UnityEngine.Random.Range(0.2f, 0.8f));
                if (!dying) yield break;
                yield return Lid(LidRest, 0.6f);
            }
        }

        IEnumerator Blur(float to, float secs)
        {
            float from = dizzy;
            for (float t = 0; t < secs; t += Time.deltaTime)
            {
                dizzy = Mathf.Lerp(from, to, t / secs);
                if (ps1 != null) ps1.Dizzy(dizzy);
                yield return null;
            }
            dizzy = to;
            if (ps1 != null) ps1.Dizzy(to);
        }

        CharacterRig Seat(CastArt.Model? m, string name, float x, float z, float height)
        {
            if (m == null || m.Value.prefab == null) return null;
            var rig = CharacterRig.Spawn(m.Value, name, interior, new Vector3(x, 0, z), 0, height);
            rig.sit = true;
            rig.hipsSeat = new Vector3(0, 0.45f, -0.08f);
            rig.legReach = 0.6f;
            rig.breath = 0.6f;
            return rig;
        }

        /// Model xe: cao/rộng theo tỉ lệ người, hàng ghế trước khớp chỗ ngồi của Ân/Nhân. Thấy được cả trong lẫn ngoài.
        Transform Suv(CastArt.Model m)
        {
            if (m.prefab == null) return null;
            var go = Instantiate(m.prefab, car);
            go.name = "Suv";
            go.transform.localPosition = new Vector3(0, 0, 0.73f);
            go.transform.localScale = Vector3.one * 1.45f;
            var mat = new Material(Placeholder.BaseMaterial);
            if (m.tex != null) { mat.SetTexture("_BaseMap", m.tex); mat.mainTexture = m.tex; }
            mat.SetColor("_BaseColor", new Color(0.8f, 0.78f, 0.76f));
            mat.SetFloat("_Emission", 0.18f);   // đêm mưa: táp-lô tối đen, cho tự sáng nhẹ để còn đọc được hình
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var ms = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
                for (int i = 0; i < ms.Length; i++) ms[i] = mat;
                r.sharedMaterials = ms;
            }
            return go.transform;
        }

        /// Tay người bất tỉnh treo ngược: lắc chậm như con lắc, mỗi tay một nhịp.
        static IEnumerator Dangle(System.Collections.Generic.List<Transform> hands)
        {
            var rest = hands.ConvertAll(h => h.localPosition);
            while (hands.Count > 0 && hands[0] != null)
            {
                for (int i = 0; i < hands.Count; i++)
                {
                    float t = Time.time * (0.9f + i * 0.13f) + i * 1.7f;
                    hands[i].localPosition = rest[i] + new Vector3(Mathf.Sin(t) * 0.03f, 0, Mathf.Sin(t * 0.7f) * 0.02f);
                }
                yield return null;
            }
        }

        static Transform Mirror(Transform t, Vector3 about)
        {
            var p = t.localPosition;
            t.localPosition = new Vector3(2 * about.x - p.x, p.y, p.z);
            return t;
        }

        static Transform Point(string name, Transform parent, Vector3 pos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            return t;
        }

        /// Model tĩnh (xe): material PS1 có texture, co cho cạnh dài nhất bằng length, đáy chạm gốc.
        static Transform Prop(CastArt.Model m, string name, Transform parent, float length)
        {
            if (m.prefab == null) return null;
            var go = Instantiate(m.prefab, parent);
            go.name = name;
            var mat = new Material(Placeholder.BaseMaterial);
            if (m.tex != null) { mat.SetTexture("_BaseMap", m.tex); mat.mainTexture = m.tex; }
            mat.SetFloat("_Smoothness", 0.2f);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
                var mats = new Material[Mathf.Max(1, mesh != null ? mesh.subMeshCount : 1)];
                for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                r.sharedMaterials = mats;
            }
            go.transform.localRotation = Quaternion.Euler(0, CarYaw, 0) * go.transform.localRotation;
            var b = Bounds(go);
            go.transform.localScale *= length / Mathf.Max(b.size.x, b.size.z, 1e-4f);
            b = Bounds(go);
            go.transform.position += parent.position - new Vector3(b.center.x, b.min.y, b.center.z);
            return go.transform;
        }

        static Bounds Bounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(go.transform.position, Vector3.zero);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        void Cat()
        {
            cat = new GameObject("BlackCat").transform;
            cat.SetParent(world, false);
            var fur = new Color(0.03f, 0.03f, 0.035f);
            Placeholder.Shape(PrimitiveType.Capsule, "Body", cat, new Vector3(0, 0.22f, 0), new Vector3(0.18f, 0.22f, 0.18f), fur).transform.localRotation = Quaternion.Euler(0, 0, 90);
            Placeholder.Shape(PrimitiveType.Sphere, "Head", cat, new Vector3(-0.27f, 0.32f, -0.03f), new Vector3(0.15f, 0.14f, 0.14f), fur);
            foreach (var z in new[] { -0.04f, 0.04f })
            {
                Placeholder.Shape(PrimitiveType.Cube, "Ear", cat, new Vector3(-0.29f, 0.41f, z - 0.03f), new Vector3(0.04f, 0.06f, 0.03f), fur);
                Placeholder.Shape(PrimitiveType.Sphere, "Eye", cat, new Vector3(-0.33f, 0.34f, z - 0.09f), Vector3.one * 0.03f, new Color(0.6f, 1f, 0.55f));
            }
            Placeholder.Shape(PrimitiveType.Capsule, "Tail", cat, new Vector3(0.28f, 0.33f, 0), new Vector3(0.04f, 0.16f, 0.04f), fur).transform.localRotation = Quaternion.Euler(0, 0, -30);
            var eyes = new GameObject("EyeShine").AddComponent<Light>();
            eyes.transform.SetParent(cat, false);
            eyes.transform.localPosition = new Vector3(-0.4f, 0.34f, -0.1f);
            eyes.type = LightType.Point;
            eyes.range = 0.4f;
            eyes.intensity = 4;
            eyes.color = new Color(0.5f, 1f, 0.5f);
            cat.gameObject.SetActive(false);
        }

        // ───────────────────────── Diễn ─────────────────────────

        void Update()
        {
            if (driving)
            {
                car.position += car.forward * Speed * Time.deltaTime;
                float sweep = Mathf.SmoothStep(-80, 5, Mathf.PingPong(Time.time * 1.5f, 1));
                foreach (var w in wipers) w.localRotation = Quaternion.Euler(0, 0, sweep);
                if (wheel != null) wheel.localRotation = Quaternion.Euler(25, 0, 0) * Quaternion.Euler(0, 0, steer + Mathf.Sin(Time.time * 0.7f) * 4);
            }
            if (lookAround) LookAtTalker();
            if (follow) cam.LookAt(car.position + Vector3.up * 1.0f);
            else if (dizzy > 0 && cam.parent == camRig)
            {
                float t = Time.time;
                cam.localRotation = Quaternion.Euler(Mathf.Sin(t * 0.6f) * 2.5f * dizzy, Mathf.Sin(t * 0.43f) * 3 * dizzy, Mathf.Sin(t * 0.37f) * 5 * dizzy);
            }
            if (shake > 0)
            {
                shake -= Time.deltaTime;
                cam.localPosition = UnityEngine.Random.insideUnitSphere * 0.03f;
            }
            else if (cam.parent == camRig) cam.localPosition = Vector3.zero;
        }

        IEnumerator Sequence()
        {
            var ui = GameUI.I;
            ui.ShowCrosshair(false);
            if (engine.clip != null) engine.Play();
            if (rainLoop.clip != null) rainLoop.Play();

            // Đèo Phù Vân lúc chạng vạng: xe bảy chỗ bò lên dốc.
            Beat?.Invoke("road");
            Outside(car.position + new Vector3(-3.5f, 2.2f, 34), true);
            yield return ui.Fade(0, 1.5f);
            StartCoroutine(Thunder(0, 1.4f, 0.55f, true));
            yield return new WaitForSeconds(4.5f);
            yield return ui.Fade(1, 0.5f);

            Inside();
            Beat?.Invoke("car");
            yield return ui.Fade(0, 0.8f);
            yield return Look(0, 3, 0);
            yield return new WaitForSeconds(1.2f);
            yield return Talk(1, My, "Ê Ân, khai thật đi... trúng bao nhiêu mà bao cả lũ lên resort thế hả?");
            yield return Talk(2, An, "Đủ để mày khỏi than nghèo... cả năm.");
            yield return Talk(3, Thien, "Độc đắc đấy! Thằng này mua đúng một dãy số suốt mười năm. Ai như tao, mua dãy nào trượt dãy đấy.");
            yield return Talk(4, My, "Mày thì cái gì chả trượt.");
            yield return Talk(5, An, "Ừ. Mười năm.");
            StartCoroutine(Thunder(1, 0, 0.3f, false));
            yield return new WaitForSeconds(2.4f);
            yield return Talk(6, Vy, "Mà... sao chỗ đặt phòng lại bắt khai cả giờ sinh nhỉ? Tớ thấy... kỳ kỳ.");
            yield return Talk(7, An, "Chủ khu nghỉ là người già, tin phong thủy. Kệ đi.");
            yield return Talk(8, My, "Giờ sinh của Vy tao thuộc lòng nhé. Giờ Dậu... đúng lúc gà lên chuồng.");
            if (loc != null) loc.lean = 0.6f;   // nhoài lên ghế trước
            yield return Talk(9, Loc, "Ơ, giày mày tặng êm phết đấy Nhân. Bà tao mà biết lại chửi cho.");
            yield return Talk(10, Nhan, "Sao lại chửi?");
            yield return Talk(11, Loc, "Bà bảo nhận giày của ai... là người ta tiễn mình đi. Mê tín ấy mà.");
            yield return Talk(12, Thien, "Thế còn cái ô đen nó tặng tao? Ai lại đi tặng ô đen bao giờ!");
            yield return Talk(13, My, "Tặng mày cái ô... để che nợ đấy.");
            if (loc != null) loc.lean = 0.35f;

            // Flash: khung hình đóng băng, đứa bé áo vá ngồi trên ghế trống.
            if (thien != null) thien.rightTarget = thienAim;
            StartCoroutine(Look(-30, -14, 1.2f));   // Nhân nhìn vào gương chiếu hậu để cười vào ống kính
            yield return Talk(14, Thien, "Thôi thôi! Cả xe nhìn đây nào. Một, hai... cười!");
            Beat?.Invoke("flash");
            if (cast?.introFlash != null) sfx.PlayOneShot(cast.introFlash);
            if (ghost != null) ghost.gameObject.SetActive(true);
            // Qua kính lái: con quỷ trên mỏm đá vách núi trái, nhìn xuống xe.
            demon.transform.position = new Vector3(-3.9f, 2.6f, car.position.z + 17);
            demon.transform.rotation = Quaternion.LookRotation(new Vector3(1, 0, -0.8f));
            demon.SetActive(true);
            float ts = Time.timeScale;
            Time.timeScale = 0.02f;
            yield return ui.Flash(new Color(1, 1, 1, 0.55f), 1.1f);   // nháy trắng mờ, vẫn thấy cảnh
            Time.timeScale = ts;
            if (ghost != null) ghost.gameObject.SetActive(false);
            demon.SetActive(false);
            if (thien != null) thien.rightTarget = null;
            yield return new WaitForSeconds(0.8f);
            yield return Talk(15, Nhan, "...Thiện. Chụp lại... cái nữa đi.");
            yield return Talk(16, Thien, "Sao thế? Phim đắt lắm đấy.");
            yield return Talk(17, Nhan, "Không. Không có gì.");
            StartCoroutine(Look(0, 3, 1.5f));
            yield return Talk(18, Thien, "Ghế thứ bảy... để phần cho ma mà.");
            yield return Talk(19, An, "<i>(khẽ)</i> Đừng đùa thế.");

            // Không ai cười. Ân liếc gương nhìn ghế trống lâu hơn cần thiết. Mưa nặng hạt, sương núi trùm xuống.
            anBusy = true;
            if (an != null) an.headTurn = new Vector2(-12, 25);
            yield return new WaitForSeconds(2.2f);
            anBusy = false;
            var em = rain.emission;
            em.rateOverTime = 2500;
            StartCoroutine(Swell(rainLoop, 0.4f, 3));
            StartCoroutine(FogIn(22, 4));   // mưa trắng trời, tầm nhìn tụt
            StartCoroutine(Thunder(0, 0.25f, 0.8f, true));
            yield return new WaitForSeconds(3.5f);
            yield return Talk(20, Vy, "Mưa to quá... Ân, đi chậm thôi.");
            yield return Talk(21, An, "Mười một giờ rồi. Sắp tới rồi.");
            yield return Talk(22, Vy, "<i>(khẽ)</i> ...Tới đâu cơ?");
            yield return new WaitForSeconds(2f);   // không ai trả lời, chỉ còn tiếng gạt mưa

            // Con mèo đen.
            Beat?.Invoke("cat");
            cat.gameObject.SetActive(true);
            cat.position = car.position + car.forward * 16 + new Vector3(-1.2f, 0, 0);
            cat.rotation = Quaternion.Euler(0, 180, 0);
            if (cast?.introCat != null) sfx.PlayOneShot(cast.introCat, 0.8f);
            yield return new WaitForSeconds(0.35f);
            ui.Say($"<color=#9E1A1A>{Vy}</color>   ÂN!", 1.2f);
            Voice(24);
            if (cast?.introCrash != null) sfx.PlayOneShot(cast.introCrash);
            yield return Swerve();
        }

        IEnumerator Swerve()
        {
            var ui = GameUI.I;
            shake = 1.2f;
            float yaw = 0;
            for (float t = 0; t < 0.55f; t += Time.deltaTime)
            {
                yaw = Mathf.Lerp(0, 38, t / 0.55f);
                steer = Mathf.Lerp(0, 120, t / 0.3f);   // giật mạnh vô-lăng sang phải
                car.rotation = Quaternion.Euler(0, yaw, Mathf.Sin(t * 30) * 2);
                yield return null;
            }

            // Ngoài xe: húc gãy lan can, chúc xuống vực.
            Beat?.Invoke("crash");
            float railZ = car.position.z + 2.5f;
            // Camera ở lại tầm mắt Nhân: thấy lan can vỡ qua kính, rồi cả khoang xe lộn nhào theo.
            var hit = rails.Find(r => Mathf.Abs(r.position.z - railZ) < 3.1f);
            while (car.position.x < RailX - 0.3f) yield return null;
            driving = false;
            var vel = car.forward * Speed;
            var spin = new Vector3(70, 25, -140);
            var railVel = vel * 0.7f + Vector3.up * 3;
            for (float t = 0; t < 2.2f; t += Time.deltaTime)
            {
                vel.y -= 9.8f * Time.deltaTime;
                car.position += vel * Time.deltaTime;
                car.rotation = Quaternion.Euler(spin * Time.deltaTime) * car.rotation;
                shake = 0.15f;
                if (hit != null)
                {
                    railVel.y -= 9.8f * Time.deltaTime;
                    hit.position += railVel * Time.deltaTime;
                    hit.Rotate(200 * Time.deltaTime, 0, 90 * Time.deltaTime);
                }
                if (t > 1.3f && t - Time.deltaTime <= 1.3f) StartCoroutine(ui.Fade(1, 0.25f));
                yield return null;
            }
            engine.Stop();
            rainLoop.Stop();
            yield return new WaitForSeconds(2f);
            yield return Wreck();
        }

        IEnumerator Wreck()
        {
            var ui = GameUI.I;
            // Đáy vực: xe lật ngửa, Nhân treo ngược trên dây an toàn. Những người phía sau đã biến mất.
            follow = false;
            car.position = new Vector3(14, Ravine + 1.65f, car.position.z + 6);
            car.rotation = Quaternion.Euler(0, 28, 180);
            Inside();
            heads[0].enabled = false;
            heads[1].intensity = 7;
            beams[0].SetActive(false);
            lookAround = false;
            // Cả nhóm vẫn trong xe: treo ngược trên ghế, tay buông về phía trần (giờ ở dưới), đầu ngoẹo, máu nhỏ xuống trần.
            var lean = new System.Random(3);
            var dangling = new System.Collections.Generic.List<Transform>();
            foreach (var r in new[] { loc, my, thien, vy })
            {
                if (r == null) continue;
                var at = r.transform.localPosition;
                r.breath = 0;
                r.lean = 0.15f;
                r.headTurn = new Vector2(-30, (float)lean.NextDouble() * 60 - 30);
                // Không ai buông cả hai tay thẳng đều nhau: một tay rủ hẳn xuống mái (lệch, khuỷu hơi cong),
                // tay kia vắt trên đùi hoặc mắc lại giữa chừng; cả hai đung đưa nhẹ theo xe.
                float rnd() => (float)lean.NextDouble();
                var hang = Point("Limp", interior, at + new Vector3(-0.3f - rnd() * 0.12f, 0.95f + rnd() * 0.12f, 0.05f + rnd() * 0.3f));
                var other = rnd() < 0.5f
                    ? Point("Lap", interior, at + new Vector3(0.12f + rnd() * 0.08f, 0.5f, 0.32f + rnd() * 0.1f))
                    : Point("Limp", interior, at + new Vector3(0.28f + rnd() * 0.1f, 0.72f + rnd() * 0.15f, 0.35f + rnd() * 0.15f));
                if (rnd() < 0.5f) (hang, other) = (Mirror(hang, at), Mirror(other, at));
                r.leftTarget = hang;
                r.rightTarget = other;
                r.elbowHint = new Vector3(rnd() - 0.5f, -0.3f, 1);
                dangling.Add(hang);
                dangling.Add(other);
                Placeholder.Box("Blood", interior, at + new Vector3(0, 1.17f, 0.05f), new Vector3(0.32f, 0.008f, 0.28f), new Color(0.22f, 0.02f, 0.02f));
            }
            var em = rain.emission;
            em.rateOverTime = 1200;
            rain.transform.localPosition = new Vector3(0, -6, 0);   // xe lộn ngược: "trên" là -Y local
            var red = new GameObject("Dim").AddComponent<Light>();
            red.transform.SetParent(interior, false);
            red.transform.localPosition = new Vector3(0, 0.7f, 0.2f);
            red.type = LightType.Point;
            red.range = 3;
            red.intensity = 0.7f;
            red.color = new Color(0.8f, 0.25f, 0.2f);
            if (an != null)
            {
                // Tay Ân buông thõng về phía mái xe (giờ là phía dưới).
                an.leftTarget = Point("HangL", interior, new Vector3(-0.62f, 1.05f, 0.95f));
                an.rightTarget = Point("HangR", interior, new Vector3(-0.3f, 0.78f, 1.2f));   // tay phải còn mắc ở vô-lăng
                dangling.Add(an.leftTarget);
                an.headTurn = new Vector2(10, 40);
                an.breath = 0;
            }
            StartCoroutine(Dangle(dangling));
            var amb = gameObject.AddComponent<AudioSource>();
            amb.clip = cast?.introRavine;
            amb.loop = true;
            if (amb.clip != null) amb.Play();

            Beat?.Invoke("wreck");
            yield return Look(-62, 10, 0);
            // Hấp hối: mắt hé ra rồi sụp xuống mấy lần, mọi thứ nhòe và chao.
            SetLids(0);
            dizzy = 1;
            if (ps1 != null) ps1.Dizzy(1);
            yield return ui.Fade(0, 0.05f);
            yield return new WaitForSeconds(1.5f);
            StartCoroutine(Thunder(1, 0, 0.25f, false));
            yield return Lid(0.25f, 0.9f);
            yield return Lid(0, 0.35f);
            yield return new WaitForSeconds(1f);
            yield return Lid(0.5f, 1.1f);
            yield return Lid(0.1f, 0.3f);
            yield return new WaitForSeconds(0.4f);
            StartCoroutine(Blur(0.4f, 4));
            yield return Lid(LidRest, 1.4f);
            dying = true;
            StartCoroutine(Blinking());
            yield return Talk(25, An, "<i>(thì thầm)</i> Xin lỗi mày...");
            yield return Look(150, 0, 1.6f);
            yield return new WaitForSeconds(2.5f);

            // Ngọn đèn bão lắc lư tiến lại.
            var window = interior.TransformPoint(new Vector3(1.6f, 0.6f, 0.9f));
            window.y = Ravine + 0.9f;
            var outward = Vector3.ProjectOnPlane(interior.TransformDirection(Vector3.right), Vector3.up).normalized;
            var from = window + outward * 9 + Vector3.Cross(Vector3.up, outward) * 3;
            NoShadows();
            CharacterRig duc = null;
            if (cast != null && cast.desmond.prefab != null)
            {
                duc = CharacterRig.Spawn(cast.desmond, "Duc", world, Vector3.zero, 0, 1.84f);
                duc.lean = 0.5f;
            }
            // Đèn nằm trong tay ông Đức (quai ở lòng bàn tay, đung đưa theo bước). Không có rig thì đèn tự trôi như cũ.
            var held = HeldLantern.Attach(duc, world, 3, 7);
            if (held != null) lantern = held.lamp;
            else
            {
                lantern = new GameObject("Lantern").transform;
                lantern.SetParent(world, false);
                var ll = lantern.gameObject.AddComponent<Light>();
                ll.type = LightType.Point;
                ll.range = 7;
                ll.intensity = 3;
                ll.color = new Color(1f, 0.62f, 0.3f);
                LampFixtures.OilLamp(lantern, new Color(1f, 0.72f, 0.4f), null);
            }
            if (cast?.introSteps != null) sfx.PlayOneShot(cast.introSteps);
            StartCoroutine(Look(95, -5, 2f));
            Beat?.Invoke("lantern");
            const float Approach = 8;
            var last = from;
            for (float t = 0; t < Approach; t += Time.deltaTime)
            {
                var p = Vector3.Lerp(from, window, Mathf.SmoothStep(0, 1, t / Approach));
                if (held == null) lantern.position = p + new Vector3(0, Mathf.Sin(t * 4) * 0.08f, 0);
                if (duc != null)
                {
                    var feet = p - Vector3.Cross(Vector3.up, outward) * 0.35f + outward * 0.45f;
                    duc.transform.position = new Vector3(feet.x, Ravine, feet.z);
                    duc.transform.rotation = Quaternion.LookRotation(-outward);
                    // Bước chân theo đúng tốc độ đi; tới nơi thì quỳ xuống bên cửa kính.
                    duc.walkRate = Time.deltaTime > 0 ? Vector3.Distance(p, last) / Time.deltaTime * 4.5f : 0;
                    duc.kneel = t > Approach - 0.6f;
                    if (held != null) held.raise = duc.kneel ? 1 : 0;   // quỳ xuống thì giơ đèn soi vào trong xe
                }
                last = p;
                yield return null;
            }
            Beat?.Invoke("kneel");
            yield return Talk(26, Duc, "Còn sống. Tốt.");
            yield return Talk(27, Duc, "Đừng sợ. Tôi là bác sĩ.");

            // Mũi kim cắm vào cổ.
            StartCoroutine(ui.Flash(new Color(1, 1, 1, 0.7f), 0.3f));
            shake = 0.2f;
            StartCoroutine(Look(80, -25, 3f));
            dying = false;
            StartCoroutine(Blur(1, 2.5f));
            yield return Lid(0.3f, 0.8f);
            yield return Lid(0.55f, 0.6f);   // cố mở mắt
            yield return Lid(0.12f, 1.2f);
            yield return Lid(0.3f, 0.7f);
            yield return Lid(0, 1.6f);
            yield return ui.Fade(1, 0.5f);
            yield return new WaitForSeconds(1);
            yield return ui.TitleCard("THẢI GHÉP");
            done = true;
        }

        void Inside()
        {
            follow = false;
            cam.SetParent(camRig, false);
            cam.localPosition = Vector3.zero;
            cam.localRotation = Quaternion.identity;
        }

        void Outside(Vector3 at, bool track)
        {
            cam.SetParent(world, false);
            cam.position = at;
            follow = track;
            cam.LookAt(car.position);
        }

        IEnumerator Look(float yaw, float pitch, float seconds)
        {
            var from = camRig.localRotation;
            var to = Quaternion.Euler(pitch, yaw, 0);
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                camRig.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0, 1, t / seconds));
                yield return null;
            }
            camRig.localRotation = to;
        }

        Light lightning;

        /// Chớp (ánh trắng xanh rọi cả cảnh, nháy hai nhịp) rồi sấm tới sau `delay` giây; delay lớn = sấm xa.
        IEnumerator Thunder(int clip, float delay, float volume, bool flash)
        {
            var clips = cast?.introThunder;
            if (flash)
            {
                // Mượn đèn hoàng hôn: bật trắng xanh hai nhịp, kéo cả ánh môi trường lên rồi trả lại.
                float baseI = lightning.intensity;
                var baseC = lightning.color;
                var baseAmb = RenderSettings.ambientLight;
                var white = new Color(0.8f, 0.86f, 1f);
                foreach (var (on, k) in new[] { (0.07f, 0.7f), (0.06f, 0f), (0.2f, 1f) })
                {
                    lightning.intensity = Mathf.Lerp(baseI, 3.2f, k);
                    lightning.color = Color.Lerp(baseC, white, k);
                    RenderSettings.ambientLight = Color.Lerp(baseAmb, white, k * 0.6f);
                    yield return new WaitForSeconds(on);
                }
                for (float t = 1; t > 0; t -= Time.deltaTime / 0.6f)
                {
                    lightning.intensity = Mathf.Lerp(baseI, 3.2f, t);
                    lightning.color = Color.Lerp(baseC, white, t);
                    RenderSettings.ambientLight = Color.Lerp(baseAmb, white, t * 0.6f);
                    yield return null;
                }
                lightning.intensity = baseI;
                lightning.color = baseC;
                RenderSettings.ambientLight = baseAmb;
            }
            yield return new WaitForSeconds(delay);
            if (clips != null && clip < clips.Length && clips[clip] != null) sfx.PlayOneShot(clips[clip], volume);
        }

        static IEnumerator Swell(AudioSource a, float to, float time)
        {
            float from = a.volume;
            for (float t = 0; t < 1; t += Time.deltaTime / time) { a.volume = Mathf.Lerp(from, to, t); yield return null; }
            a.volume = to;
        }

        static IEnumerator FogIn(float end, float time)
        {
            float from = RenderSettings.fogEndDistance;
            for (float t = 0; t < 1; t += Time.deltaTime / time)
            {
                RenderSettings.fogEndDistance = Mathf.Lerp(from, end, t);
                yield return null;
            }
            RenderSettings.fogEndDistance = end;
        }

        /// Phát câu lồng tiếng số n (Audio/Voice/intro_vo_NN). Trả về độ dài clip, 0 nếu thiếu.
        float Voice(int n, float volume = 1)
        {
            var clips = cast != null ? cast.introVoice : null;
            var clip = clips != null && n - 1 < clips.Length ? clips[n - 1] : null;
            if (clip == null) return 0;
            voice.PlayOneShot(Normalized(clip), volume);
            return clip.length;
        }

        /// Mỗi giọng ElevenLabs to nhỏ khác nhau: đưa mọi câu về cùng độ to (RMS), không để vỡ tiếng.
        readonly Dictionary<AudioClip, AudioClip> loud = new Dictionary<AudioClip, AudioClip>();
        AudioClip Normalized(AudioClip c)
        {
            if (loud.TryGetValue(c, out var done)) return done;
            var d = new float[c.samples * c.channels];
            var result = c;
            if (d.Length > 0 && c.GetData(d, 0))
            {
                double sum = 0;
                float peak = 1e-4f;
                foreach (var x in d) { sum += x * x; peak = Mathf.Max(peak, Mathf.Abs(x)); }
                float rms = Mathf.Sqrt((float)(sum / d.Length));
                float g = rms > 1e-4f ? Mathf.Min(0.12f / rms, 0.95f / peak) : 1;
                if (Mathf.Abs(g - 1) > 0.05f)
                {
                    for (int i = 0; i < d.Length; i++) d[i] *= g;
                    result = AudioClip.Create(c.name + "_norm", c.samples, c.channels, c.frequency, false);
                    result.SetData(d, 0);
                }
            }
            return loud[c] = result;
        }

        static void Glow(GameObject go, float k) => go.GetComponent<Renderer>().material.SetFloat("_Emission", k);

        IEnumerator Talk(int n, string who, string text, float extra = 0)
        {
            var who_ = Who(who, out var rig);
            if (who_ != talker) { prevTalker = talker; talker = who_; }
            talkerRig = rig;
            float spoken = Voice(n);
            float dur = Mathf.Max(spoken + 0.35f, 1.2f + text.Length * 0.03f) + extra;
            GameUI.I.Say($"<color=#9E1A1A>{who}</color>   {text}", dur / Mathf.Max(0.01f, Time.timeScale));
            yield return new WaitForSeconds(dur + 0.25f);
        }

        Transform Who(string who, out CharacterRig rig)
        {
            rig = who == An ? an : who == Loc ? loc : who == My ? my : who == Thien ? thien : who == Vy ? vy : null;
            if (rig != null) { var h = rig.Bone("Head"); return h != null ? h : rig.transform; }
            return who == Nhan ? camRig : null;
        }

        /// Người nghe quay đầu về người đang nói; người nói gật gù theo câu. Ân đang lái chỉ liếc nhẹ.
        void LookAtTalker()
        {
            if (passengers == null) return;
            float t = Time.time;
            foreach (var r in passengers)
            {
                if (r == null || (r == an && anBusy)) continue;
                var target = r == talkerRig ? prevTalker : talker;
                var want = Vector2.zero;
                var head = r.Bone("Head");
                if (target != null && head != null)
                {
                    var d = r.transform.InverseTransformDirection(target.position - head.position);
                    float yaw = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -75, 75);
                    float pitch = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg * 0.6f, -20, 20);
                    want = r == an ? new Vector2(pitch * 0.3f, Mathf.Clamp(yaw, -18, 18)) : new Vector2(pitch, yaw);
                }
                if (r == talkerRig) want += new Vector2(Mathf.Sin(t * 6.5f) * 4 + Mathf.Sin(t * 2.1f) * 2, Mathf.Sin(t * 1.6f) * 6);
                r.headTurn = Vector2.Lerp(r.headTurn, want, Time.deltaTime * 3.5f);
            }
        }

        void OnDestroy() => done = true;
    }
}
