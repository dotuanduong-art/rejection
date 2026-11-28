using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rejection
{
    /// Dinh thự chương 1 dựng bằng khối (placeholder cho model thật sau này), kiêm ChapterDirector tối thiểu:
    /// đặt người chơi ở điểm Spawn_{checkpoint}. Trạng thái vật (táo, chai, lá test) lấy từ flag nên dựng lại được khi load.
    /// Mặt bằng 2 tầng theo docs/LEVEL_DESIGN.md; từng tầng ở MansionGreybox.Floor1/Floor2.cs.
    public partial class MansionGreybox : MonoBehaviour
    {
        public TableArt art;
        public Texture2D cardBack;
        public MansionArt mansionArt;
        [Tooltip("Lá test để kiểm hệ thống nhặt bài (GDD: Ch1 chưa có lá nhặt thật)")] public string testCardId = "med_coldpack";

        const float DoorW = 1f, DoorH = 2.1f, T = 0.12f;
        static readonly Color WallC = new Color(0.27f, 0.22f, 0.19f), CeilC = new Color(0.12f, 0.11f, 0.1f), WoodC = new Color(0.25f, 0.16f, 0.1f);
        Transform root;
        float fy, fh;   // cao độ sàn và chiều cao trần của tầng đang dựng
        Door lokDoor;
        StoryInteractable pillow, shoebox, chest, atticCord;
        Transform mirror, pot;
        GameObject mirrorFace, loc;
        MansionArt M => mansionArt;
        AudioSource sfx;
        readonly System.Collections.Generic.List<Light> hallLamps = new System.Collections.Generic.List<Light>();
        readonly System.Collections.Generic.List<Light> foyerLamps = new System.Collections.Generic.List<Light>();

        void Awake()
        {
            // Mở thẳng scene Mansion trong Editor thì đi qua Boot để có GameManager và save.
            if (GameManager.Instance == null) { SceneManager.LoadScene("Boot"); return; }
            root = transform;
            gameObject.AddComponent<ShadowBudget>();
            // Sáng hơn chút cho dễ đi, vẫn u ám (đặt lúc chạy để không phụ thuộc scene đã dựng lại hay chưa).
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.16f, 0.145f, 0.14f);
            RenderSettings.fogStartDistance = 6;
            RenderSettings.fogEndDistance = 13;
            LampFixtures.Model = (n, parent, at, h) =>
            {
                var go = Prop(n, "Look", parent, at, 0, h, collider: false);
                if (go != null) foreach (var rr in go.GetComponentsInChildren<Renderer>()) rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                return go;
            };
            BatteryLook = (parent, at, yaw) => Prop("Battery_Quaternius", "Look", parent, at, yaw, 0.06f, collider: false);
            Build();
            var player = PlacePlayer(GameManager.Instance.Save.checkpoint);
            Story1(player);
        }

        void Build()
        {
            Floor1();
            Floor2();
            // Tường bao ngoài và tường giếng cầu thang hậu chạy liền 2 tầng.
            SetFloor(0, Roof);
            WallX(-9, -13, 13, (0, DoorW));
            WallX(9, -13, 13);
            WallZ(-13, -9, 9);
            WallZ(13, -9, 9);
            WallZ(4, 3, 9);
            WallZ(7, 3, 9);
            WallZ(5.5f, 3.6f, 7.6f);
            Stairs();
            Batteries();
        }

        /// Pin rơi rải rác trong nhà (mỗi cục nạp thêm khoảng 1/3 đèn).
        void Batteries()
        {
            var r = Group("Batteries");
            Battery(r, "kitchen", new Vector3(7.35f, 0.915f, 3.8f), 20);
            Battery(r, "dining", new Vector3(9.4f, 0.81f, -4.25f), 140);   // trên bàn ăn tối om
            Battery(r, "living", new Vector3(-10.7f, 0.46f, -1.5f), 70);
            Battery(r, "hall2", new Vector3(-5f, F2 + 0.016f, 2.6f), 10);
            Battery(r, "bath", new Vector3(9.4f, F2 + 0.016f, -1.2f), 100);
            Battery(r, "locroom", new Vector3(-10f, F2 + 0.016f, 4.2f), 45);
        }

        static System.Func<Transform, Vector3, float, GameObject> BatteryLook;

        internal static void Battery(Transform parent, string id, Vector3 pos, float yaw)
        {
            var t = new GameObject("Battery_" + id).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0, yaw, 90);   // nằm ngang
            t.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.14f, 0.2f, 0.14f);
            // Model pin (Quaternius, CC0) dựng đứng trên mặt đỡ; thiếu model thì khối trụ nằm ngang.
            var look = BatteryLook?.Invoke(parent, pos - new Vector3(0, 0.03f, 0), yaw);
            if (look != null) look.transform.SetParent(t, true);
            else
            {
                Placeholder.Shape(PrimitiveType.Cylinder, "Cell", t, Vector3.zero, new Vector3(0.03f, 0.028f, 0.03f), new Color(0.12f, 0.12f, 0.1f));
                Placeholder.Shape(PrimitiveType.Cylinder, "Tip", t, new Vector3(0, 0.03f, 0), new Vector3(0.012f, 0.004f, 0.012f), new Color(0.75f, 0.62f, 0.3f));
            }
            t.gameObject.AddComponent<BatteryPickup>().id = "ch1.bat_" + id;
        }

        // ───────────── Helper ─────────────

        Transform Group(string name)
        {
            var g = new GameObject(name).transform;
            g.SetParent(root, false);
            return g;
        }

        void SetFloor(float y, float h) { fy = y; fh = h; }

        void Area(string name, float x0, float x1, float z0, float z1, bool floor = true, bool ceiling = true)
        {
            var size = new Vector3(x1 - x0, 0.1f, z1 - z0);
            var c = new Vector3((x0 + x1) / 2, fy, (z0 + z1) / 2);
            if (floor)
            {
                var f = Placeholder.Box(name + "_Floor", root, c + new Vector3(0, -0.05f, 0), size, WoodC, collider: true);
                var floorTex = M != null && M.floor != null ? M.floor : art != null ? art.tableWood : null;
                if (floorTex != null)
                {
                    Placeholder.SetColor(f, new Color(0.6f, 0.52f, 0.48f));
                    Placeholder.SetTexture(f, floorTex, 0.25f, new Vector2(size.x / 2f, size.z / 2f));
                }
            }
            if (!ceiling) return;
            var ceil = Placeholder.Box(name + "_Ceiling", root, c + new Vector3(0, fh + 0.05f, 0), size, CeilC, collider: true);
            if (M != null && M.ceiling != null)
            {
                Placeholder.SetColor(ceil, new Color(0.38f, 0.35f, 0.32f));
                Placeholder.SetTexture(ceil, M.ceiling, 0.05f, new Vector2(size.x / 2.5f, size.z / 2.5f));
            }
        }

        /// Khối đặc từ sàn tầng 1 lên tới top (chiếu nghỉ).
        void Block(string name, float x0, float x1, float z0, float z1, float top)
        {
            var b = Placeholder.Box(name, root, new Vector3((x0 + x1) / 2, top / 2, (z0 + z1) / 2), new Vector3(x1 - x0, top, z1 - z0), WoodC, collider: true);
            // Cùng gỗ sàn như các bậc: khối trơn màu nâu nhìn lạc quẻ trong sảnh.
            if (M != null && M.floor != null) { Placeholder.SetColor(b, new Color(0.5f, 0.43f, 0.4f)); Placeholder.SetTexture(b, M.floor, 0.25f, new Vector2(Mathf.Max(x1 - x0, z1 - z0) / 1.5f, top / 1.5f)); }
        }

        /// Một vế cầu thang từ (z0, y0) tới (z1, y1): bậc đặc nằm dưới đường mũi bậc, cộng dốc ẩn để controller đi mượt.
        void Flight(string name, float x0, float x1, float z0, float y0, float z1, float y1)
        {
            var g = Group(name);
            int n = Steps(y0, y1);
            float dz = (z1 - z0) / n, dy = (y1 - y0) / n, w = x1 - x0, xc = (x0 + x1) / 2;
            for (int k = 0; k < n; k++)   // k = 0 cũng phải dựng, nếu không vế bắt đầu từ y0 > 0 sẽ thủng bậc đầu
            {
                float top = y0 + k * dy;
                if (top < 0.01f) continue;
                var step = Placeholder.Box("Step", g, new Vector3(xc, top / 2, z0 + (k + 0.5f) * dz), new Vector3(w, top, Mathf.Abs(dz)), WoodC, collider: true);
                if (M != null && M.floor != null) { Placeholder.SetColor(step, new Color(0.5f, 0.43f, 0.4f)); Placeholder.SetTexture(step, M.floor, 0.25f); }
            }
            var dir = new Vector3(0, y1 - y0, z1 - z0);
            var rot = Quaternion.LookRotation(dir);
            var ramp = Placeholder.Box("Ramp", g, new Vector3(xc, (y0 + y1) / 2, (z0 + z1) / 2) - rot * Vector3.up * 0.05f, new Vector3(w, 0.1f, dir.magnitude), WoodC, collider: true);
            ramp.transform.localRotation = rot;
            Destroy(ramp.GetComponent<MeshRenderer>());
        }

        Material railMat;

        /// Gỗ dùng chung cho lan can, dầm, dải đai: một material (texture cửa) cho cả trăm con tiện, khỏi tạo instance mỗi cái.
        GameObject Wood(GameObject go)
        {
            var r = go.GetComponent<Renderer>();
            if (railMat == null)
            {
                bool tex = M != null && M.door != null;
                Placeholder.SetColor(go, tex ? new Color(0.5f, 0.42f, 0.38f) : WoodC);
                if (tex) Placeholder.SetTexture(go, M.door, 0.2f);
                railMat = r.material;
            }
            else r.sharedMaterial = railMat;
            return go;
        }

        static int Steps(float y0, float y1) => Mathf.Max(2, Mathf.RoundToInt((y1 - y0) / 0.17f));

        /// Lan can chấn song từ a tới b (a.y, b.y = cao độ mặt đi): tay vịn 6 cm ở 0.9 m, con tiện 3.5 cm mỗi ~0.28 m, trụ ở hai đầu.
        /// n > 0 là vế cầu thang n bậc: chân con tiện đứng trên mặt từng bậc. Collider ẩn riêng; vế dốc rút ngắn 0.3 m để hộp nghiêng không thò quá đầu vế.
        void Balustrade(Vector3 a, Vector3 b, int n = 0)
        {
            var g = Group("Balustrade");
            var d = b - a;
            float len = d.magnitude;
            var rail = Wood(Placeholder.Box("Handrail", g, (a + b) / 2 + Vector3.up * 0.9f, new Vector3(0.06f, 0.06f, len), Color.white));
            rail.transform.localRotation = Quaternion.LookRotation(d);
            int cnt = Mathf.Max(1, Mathf.RoundToInt(len / 0.28f));
            for (int i = 0; i <= cnt; i++)
            {
                float t = (float)i / cnt;
                float baseY = n > 0 ? (i == cnt ? b.y : a.y + Mathf.Min(Mathf.FloorToInt(t * n), n - 1) * d.y / n) : a.y;
                bool post = i == 0 || i == cnt;
                float topY = a.y + 0.9f + t * d.y + (post ? 0.08f : -0.03f), wd = post ? 0.1f : 0.035f;
                Wood(Placeholder.Box(post ? "Newel" : "Baluster", g, new Vector3(Mathf.Lerp(a.x, b.x, t), (baseY - 0.02f + topY) / 2, Mathf.Lerp(a.z, b.z, t)),
                    new Vector3(wd, topY - baseY + 0.02f, wd), Color.white));
            }
            var col = new GameObject("RailCollider").transform;
            col.SetParent(g, false);
            col.localPosition = (a + b) / 2 + Vector3.up * 0.475f;
            if (n > 0) col.localRotation = Quaternion.LookRotation(d);
            col.gameObject.AddComponent<BoxCollider>().size = n > 0
                ? new Vector3(0.1f, 0.95f, Mathf.Max(0.1f, len - 0.3f))
                : new Vector3(Mathf.Max(Mathf.Abs(d.x), 0.1f), 0.95f, Mathf.Max(Mathf.Abs(d.z), 0.1f));
        }

        void Rail(float x0, float z0, float x1, float z1, float y) => Balustrade(new Vector3(x0, y, z0), new Vector3(x1, y, z1));

        /// Lan can dốc dọc trục Z tại x, theo vế cầu thang từ (z0, y0) tới (z1, y1).
        void SlopeRail(float x, float z0, float y0, float z1, float y1) => Balustrade(new Vector3(x, y0, z0), new Vector3(x, y1, z1), Steps(y0, y1));

        /// Tường chạy theo trục X tại z, từ x0 tới x1, chừa các khe cửa.
        void WallX(float z, float x0, float x1, params (float c, float w)[] gaps) =>
            Wall(x0, x1, gaps, (a, b) => new Vector3((a + b) / 2, 0, z), len => new Vector3(len, 1, T));

        void WallZ(float x, float z0, float z1, params (float c, float w)[] gaps) =>
            Wall(z0, z1, gaps, (a, b) => new Vector3(x, 0, (a + b) / 2), len => new Vector3(T, 1, len));

        void Wall(float from, float to, (float c, float w)[] gaps, System.Func<float, float, Vector3> at, System.Func<float, Vector3> size)
        {
            System.Array.Sort(gaps, (p, q) => p.c.CompareTo(q.c));
            float cur = from;
            foreach (var (c, w) in gaps)
            {
                Segment(at(cur, c - w / 2), size(c - w / 2 - cur), 0, fh);
                Segment(at(c - w / 2, c + w / 2), size(w), DoorH, fh);   // lanh tô
                DoorFrame(at(c, c), size(1).x > size(1).z, w);
                cur = c + w / 2;
            }
            Segment(at(cur, to), size(to - cur), 0, fh);
        }

        /// Khung cửa gỗ ốp ngoài ô cửa (không collider), nhô 1 cm vào ô cửa và dày hơn tường để không trùng mặt phẳng.
        void DoorFrame(Vector3 centre, bool alongX, float w)
        {
            float d = T + 0.06f, jh = DoorH + 0.1f;
            var wall = new Color(0.16f, 0.1f, 0.06f);
            foreach (float s in new[] { -1f, 1f })
            {
                var off = (alongX ? Vector3.right : Vector3.forward) * s * (w / 2 + 0.04f);
                Placeholder.Box("DoorJamb", root, centre + off + new Vector3(0, fy + jh / 2, 0), alongX ? new Vector3(0.1f, jh, d) : new Vector3(d, jh, 0.1f), wall);
            }
            Placeholder.Box("DoorLintel", root, centre + new Vector3(0, fy + DoorH - 0.01f + 0.05f, 0), alongX ? new Vector3(w + 0.2f, 0.1f, d) : new Vector3(d, 0.1f, w + 0.2f), wall);
        }

        void Segment(Vector3 centre, Vector3 size, float y0, float y1)
        {
            if (size.x <= 0.001f || size.z <= 0.001f) return;
            var s = new Vector3(size.x, y1 - y0, size.z);
            var w = Placeholder.Box("Wall", root, centre + new Vector3(0, fy + (y0 + y1) / 2, 0), s, WallC, collider: true);
            if (M != null && M.wallpaper != null)
            {
                Placeholder.SetColor(w, new Color(0.72f, 0.66f, 0.6f));
                Placeholder.SetTexture(w, M.wallpaper, 0.05f, new Vector2(Mathf.Max(s.x, s.z) / 1.4f, s.y / 1.4f));
            }
            if (y0 != 0 || Mathf.Max(s.x, s.z) < 0.3f) return;
            // Len chân tường: nhô 1.5 cm mỗi mặt; cao lệch nhau 5 mm giữa tường dọc X/Z để đỉnh không trùng mặt phẳng ở góc.
            bool alongX = s.x > s.z;
            float h = alongX ? 0.12f : 0.125f;
            Placeholder.Box("Skirting", root, centre + new Vector3(0, fy + h / 2, 0),
                alongX ? new Vector3(s.x, h, s.z + 0.03f) : new Vector3(s.x + 0.03f, h, s.z), new Color(0.16f, 0.1f, 0.06f));
        }

        Door LockedDoor(string name, float x, float y, float z, string unlockFlag, float yaw = 0)
        {
            var frame = new GameObject(name).transform;
            frame.SetParent(root, false);
            frame.localPosition = new Vector3(x, y, z);
            frame.localRotation = Quaternion.Euler(0, yaw, 0);
            // Bản lề ở mép trái ô cửa, cánh cửa là con của bản lề.
            var hinge = new GameObject("Hinge").transform;
            hinge.SetParent(frame, false);
            hinge.localPosition = new Vector3(-DoorW / 2, 0, 0);
            var leaf = Placeholder.Box("Leaf", hinge, new Vector3(DoorW / 2, DoorH / 2, 0), new Vector3(DoorW - 0.02f, DoorH - 0.01f, 0.05f), new Color(0.2f, 0.11f, 0.07f), collider: true);
            Placeholder.Shape(PrimitiveType.Sphere, "Knob", leaf.transform, new Vector3(0.4f, 0, -0.9f), new Vector3(0.05f, 0.025f, 1.2f), new Color(0.6f, 0.5f, 0.3f));
            if (M != null && M.door != null) { Placeholder.SetColor(leaf, new Color(0.5f, 0.42f, 0.38f)); Placeholder.SetTexture(leaf, M.door, 0.2f); }
            var door = leaf.AddComponent<Door>();
            door.prompt = "Mở";
            door.hinge = hinge;
            door.unlockFlag = unlockFlag;
            door.lockedClip = M?.doorLocked;
            door.openClip = M?.doorOpen;
            return door;
        }

        /// Đèn điểm kèm hình (kind). yaw: hướng mặt của đèn tường (tường nằm sau lưng).
        Light Lamp(Vector3 pos, float intensity, Color c, bool flicker = false, float range = 6, LampKind kind = LampKind.None, float yaw = 0)
        {
            var l = new GameObject("Lamp").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.transform.localPosition = pos;
            l.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            l.type = LightType.Point;
            l.range = range;   // ngắn để đèn tầng này không rọi lên tầng kia
            l.intensity = intensity * 2.8f;   // bù cho vignette + màu ngả của hậu kỳ PS1
            l.color = c;
            l.shadows = LightShadows.None;   // ShadowBudget bật bóng cho vài đèn gần nhất
            ShadowBudget.Lamps.Add(l);
            ShadowBudget.Medium(l);
            if (flicker) l.gameObject.AddComponent<LampFlicker>();
            if (kind != LampKind.None)
            {
                var glow = Color.Lerp(c, Color.white, 0.35f);
                var g = l.gameObject.AddComponent<LampGlow>();
                g.parts = LampFixtures.Build(kind, l.transform, glow).ToArray();
                g.glow = glow;
            }
            return l;
        }

        /// Đèn hỏng: chỉ có hình, bóng tối đen, không phát sáng.
        void DeadLamp(Vector3 pos, LampKind kind, float yaw = 0)
        {
            var t = new GameObject("DeadLamp").transform;
            t.SetParent(root, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0, yaw, 0);
            LampFixtures.Build(kind, t, LampFixtures.DeadGlass);
        }

        StoryInteractable Story(string name, Transform parent, Vector3 pos, Vector3 scale, Color c, string prompt, params string[] lines) =>
            Story(name, parent, pos, scale, c, prompt, lines, PrimitiveType.Cube);

        StoryInteractable Story(string name, Transform parent, Vector3 pos, Vector3 scale, Color c, string prompt, string line, PrimitiveType shape) =>
            Story(name, parent, pos, scale, c, prompt, new[] { line }, shape);

        StoryInteractable Story(string name, Transform parent, Vector3 pos, Vector3 scale, Color c, string prompt, string[] lines, PrimitiveType shape)
        {
            var go = Placeholder.Shape(shape, name, parent, pos, scale, c, collider: true);
            return AddStory(go.transform, null, prompt, lines);
        }

        /// Gắn tương tác lên object có sẵn; colliderSize khác null thì thêm BoxCollider bao quanh.
        static StoryInteractable AddStory(Transform t, Vector3? colliderSize, string prompt, params string[] lines)
        {
            if (colliderSize.HasValue && t.GetComponent<Collider>() == null) t.gameObject.AddComponent<BoxCollider>().size = colliderSize.Value;
            var s = t.gameObject.AddComponent<StoryInteractable>();
            s.prompt = prompt;
            s.lines = lines;
            return s;
        }

        static void Gate(GameObject go, string required, string blockedBy)
        {
            var g = go.AddComponent<FlagGatedObject>();
            g.requiredFlag = required;
            g.blockedByFlag = blockedBy;
        }

        Transform Spawn(string id, Vector3 pos, float yaw)
        {
            var s = new GameObject("Spawn_" + id).transform;
            s.SetParent(root, false);
            s.localPosition = pos;
            s.localRotation = Quaternion.Euler(0, yaw, 0);
            return s;
        }

        Transform PlacePlayer(string checkpoint)
        {
            var spawn = root.Find("Spawn_" + checkpoint) ?? root.Find("Spawn_room");
            var player = new GameObject("Player");
            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.28f;
            cc.center = new Vector3(0, 0.875f, 0);
            var head = new GameObject("Head").transform;
            head.SetParent(player.transform, false);
            head.localPosition = new Vector3(0, 1.6f, 0);
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(head, false);
            var cam = camGo.GetComponent<Camera>();
            cam.nearClipPlane = 0.03f;
            cam.fieldOfView = 65;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camGo.AddComponent<Ps1Camera>();
            // Âm nền nhà (gió bão, gỗ kẽo kẹt) lặp mãi; cùng nguồn này phát tiếng hù một lần.
            sfx = camGo.AddComponent<AudioSource>();
            sfx.clip = M?.ambience;
            sfx.loop = true;
            sfx.volume = 0.6f;
            if (sfx.clip != null) sfx.Play();
            var fps = player.AddComponent<FirstPersonController>();
            fps.head = head;
            fps.steps = M?.steps;
            Flashlight.Create(camGo.transform);
            var interact = player.AddComponent<PlayerInteractor>();
            interact.cam = cam;
            // Player tạo lúc chạy nằm ở scene active (Boot); chuyển về Mansion để unload cùng scene.
            SceneManager.MoveGameObjectToScene(player, gameObject.scene);
            return player.transform;
        }

        /// Diễn viên và đạo cụ của kịch bản chương 1, giao cho Chapter1Director.
        void Story1(Transform player)
        {
            var cam = player.GetComponentInChildren<Camera>().transform;
            var d = gameObject.AddComponent<Chapter1Director>();
            d.player = player;
            d.cam = cam;
            d.lokDoor = lokDoor;
            d.desmondIntro = Spawn("desmond_intro", new Vector3(-7.25f, 0, 7.35f), 0);
            d.bedSpot = root.Find("Spawn_morning");
            d.sfx = sfx;
            d.sting = M?.sting;
            d.pillow = pillow;
            d.shoebox = shoebox;
            d.chest = chest;
            d.atticCord = atticCord.transform;
            d.loc = loc;
            d.mirror = mirror;
            d.mirrorFace = mirrorFace;
            d.art = M;

            // Desmond: áo khoác bác sĩ bẩn, mặt khuất trong bóng.
            var des = new GameObject("Desmond").transform;
            des.SetParent(root, false);
            // Có rig (CastArt, giống ông Đức đoạn mở đầu) thì đi bộ được; không thì model tĩnh / khối.
            var cast = CastArt.Load();
            var desRig = cast != null && cast.desmond.prefab != null ? CharacterRig.Spawn(cast.desmond, "Rig", des, Vector3.zero, 0, 1.84f) : null;
            if (desRig != null) { desRig.lean = 0.12f; desRig.breath = 0.8f; }
            else if (Model(M?.desmond, M?.desmondTex, "Model", des, Vector3.zero, DesmondYaw, 1.84f, collider: false) == null)
            {
                Placeholder.Shape(PrimitiveType.Capsule, "Body", des, new Vector3(0, 0.95f, 0), new Vector3(0.5f, 0.95f, 0.38f), new Color(0.62f, 0.6f, 0.55f));
                Placeholder.Shape(PrimitiveType.Sphere, "Head", des, new Vector3(0, 1.78f, 0), new Vector3(0.22f, 0.26f, 0.24f), new Color(0.5f, 0.42f, 0.38f));
            }
            var walker = des.gameObject.AddComponent<Walker>();
            walker.lookAt = cam;
            walker.steps = M?.steps;
            d.desmond = des.gameObject;

            // Cổ tay viewmodel: da; sau trận Bàn Mộng có sợi chỉ đỏ quấn quanh, thắt nút.
            var wrist = new GameObject("Wrist").transform;
            wrist.SetParent(cam, false);
            wrist.localRotation = Quaternion.Euler(-20, 70, 0);
            var skin = new Color(0.62f, 0.5f, 0.43f);
            Placeholder.Box("Forearm", wrist, new Vector3(0, 0, -0.12f), new Vector3(0.07f, 0.06f, 0.3f), skin);
            Placeholder.Box("Hand", wrist, new Vector3(0, 0, 0.08f), new Vector3(0.08f, 0.03f, 0.1f), skin);
            var thread = new Color(0.6f, 0.03f, 0.04f);
            foreach (var (pos, size) in new[] { (new Vector3(0, 0.031f, 0), new Vector3(0.074f, 0.004f, 0.006f)), (new Vector3(0, -0.031f, 0), new Vector3(0.074f, 0.004f, 0.006f)),
                                                (new Vector3(0.036f, 0, 0), new Vector3(0.004f, 0.064f, 0.006f)), (new Vector3(-0.036f, 0, 0), new Vector3(0.004f, 0.064f, 0.006f)),
                                                (new Vector3(0.012f, 0.034f, 0.006f), new Vector3(0.01f, 0.006f, 0.022f)) })
                Placeholder.Box("Thread", wrist, pos, size, thread);
            d.wrist = wrist.gameObject;

            // Bóng đen thoáng qua: cùng dáng người nhưng đen kịt, không chi tiết.
            var shadow = new GameObject("Shadow").transform;
            shadow.SetParent(root, false);
            if (Model(M?.desmond, null, "Model", shadow, Vector3.zero, DesmondYaw, 1.95f, collider: false) == null)
                Placeholder.Shape(PrimitiveType.Capsule, "Body", shadow, new Vector3(0, 0.97f, 0), new Vector3(0.45f, 0.97f, 0.35f), Color.black);
            foreach (var rr in shadow.GetComponentsInChildren<Renderer>())
            {
                rr.material.SetColor("_BaseColor", Color.black);
                rr.material.SetFloat("_Smoothness", 0);
                rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var guide = gameObject.AddComponent<GuidanceDirector>();
            guide.beaconClip = M?.lullaby;
            guide.clockClip = M?.clockTick;
            // Mất điện sau B1: ông Đức cầm đèn dầu đi tuần hành lang tầng 2.
            var patrol = gameObject.AddComponent<Patrol>();
            patrol.desmond = des.gameObject;
            patrol.player = player;
            patrol.cam = cam;
            patrol.bedSpot = root.Find("Spawn_morning");
            patrol.batteryParent = root.Find("Batteries");
            patrol.creak = M?.doorOpen;
            var scares = gameObject.AddComponent<ScareDirector>();
            scares.pot = pot;
            scares.potFall = M?.potFall;
            scares.lampPop = M?.lampPop;
            scares.lullaby = M?.lullaby;
            scares.attic = atticCord.transform.position;
            // Đồng hồ quả lắc phòng khách, mưa hắt cửa sổ: âm 3D để mỗi phòng nghe một khác.
            Loop("Clock", M?.clockTick, new Vector3(-12.5f, 1.6f, -5.4f), 0.5f, 7);
            Loop("RainLiving", M?.rain, new Vector3(-8, 1.8f, -8.6f), 0.55f, 9);
            Loop("RainClinic", M?.rain, new Vector3(-6, 1.8f, 8.6f), 0.5f, 8);
            Loop("RainKitchen", M?.rain, new Vector3(12.6f, 1.8f, 6), 0.45f, 8);
            scares.player = player;
            scares.cam = cam;
            scares.shadow = shadow.gameObject;
            scares.sfx = sfx;
            scares.swell = M?.swell;
            scares.hallLamps = hallLamps.ToArray();
            scares.foyerLamps = foyerLamps.ToArray();
            scares.desmond = des.gameObject;
            scares.steps = M?.steps;
            scares.bang = M?.bang;
        }

        void Loop(string name, AudioClip clip, Vector3 at, float vol, float range)
        {
            if (clip == null) return;
            var a = new GameObject(name).AddComponent<AudioSource>();
            a.transform.SetParent(transform, false);
            a.transform.position = at;
            a.clip = clip; a.loop = true; a.volume = vol;
            a.spatialBlend = 1; a.minDistance = 1; a.maxDistance = range; a.rolloffMode = AudioRolloffMode.Linear;
            a.time = UnityEngine.Random.value * clip.length * 0.9f;
            a.Play();
        }

        // Hướng mặt của model nhân vật CC0 so với trục +Z (chỉnh nếu model quay lưng).
        const float DesmondYaw = 0;

        /// Đặt model CC0: gán texture (material URP Lit), co cho cao đúng height (hoặc dài fitZ theo cạnh ngang dài nhất),
        /// đáy chạm pos, thêm BoxCollider bao quanh. Thiếu prefab thì trả null để chỗ gọi dùng khối thay thế.
        GameObject Model(GameObject prefab, Texture2D tex, string name, Transform parent, Vector3 pos, float yaw, float height, bool collider = true, float fitZ = 0, bool keepColors = false)
        {
            if (prefab == null) return null;
            var go = Instantiate(prefab, parent);
            go.name = name;
            // Giữ góc xoay gốc của FBX (chuyển trục Z-up của Blender), chỉ cộng thêm yaw.
            var baseRot = prefab.transform.localRotation;
            var mat = new Material(Placeholder.BaseMaterial);
            if (tex != null) { mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex; }
            mat.SetFloat("_Smoothness", 0.05f);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                // FBX nhập không kèm material có thể có 0 slot: lấy số submesh để chắc chắn được vẽ.
                var mesh = r is SkinnedMeshRenderer smr ? smr.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                var src = r.sharedMaterials;
                var mats = new Material[Mathf.Max(1, Mathf.Max(src.Length, mesh != null ? mesh.subMeshCount : 1))];
                for (int i = 0; i < mats.Length; i++)
                    mats[i] = keepColors && i < src.Length && src[i] != null ? Grimy(src[i]) : mat;
                r.sharedMaterials = mats;
            }
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = baseRot;
            var b = WorldBounds(go);
            if (b.size.y < 1e-4f) return go;
            float k = fitZ > 0 ? fitZ / Mathf.Max(b.size.z, b.size.x) : height / b.size.y;
            go.transform.localScale *= k;
            b = WorldBounds(go);
            if (collider)
            {
                // Hộp bao theo trục local của model (bounds thế giới đổi qua InverseTransformVector để đúng cả khi model có xoay gốc).
                var bc = go.AddComponent<BoxCollider>();
                bc.center = go.transform.InverseTransformPoint(b.center);
                var sz = go.transform.InverseTransformVector(b.size);
                bc.size = new Vector3(Mathf.Abs(sz.x), Mathf.Abs(sz.y), Mathf.Abs(sz.z));
            }
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0) * baseRot;
            b = WorldBounds(go);
            var target = parent.TransformPoint(pos);
            go.transform.position += target - new Vector3(b.center.x, b.min.y, b.center.z);
            return go;
        }

        static Texture2D grimeTex;
        static readonly System.Collections.Generic.Dictionary<Material, Material> grimy = new System.Collections.Generic.Dictionary<Material, Material>();

        /// Kenney tô màu pastel gần trắng; đổi theo tên vật liệu sang bảng màu dinh thự (nâu, xám đục, vàng ố).
        static Color Palette(string n, Color c) => n switch
        {
            "wood" => new Color(0.30f, 0.18f, 0.10f),
            "woodDark" => new Color(0.17f, 0.10f, 0.06f),
            "metal" => new Color(0.36f, 0.36f, 0.34f),
            "metalDark" => new Color(0.13f, 0.13f, 0.13f),
            "metalLight" => new Color(0.52f, 0.51f, 0.47f),
            "carpetWhite" => new Color(0.58f, 0.54f, 0.44f),
            "carpet" => new Color(0.34f, 0.08f, 0.07f),
            "carpetDarker" => new Color(0.22f, 0.05f, 0.05f),
            "glass" => new Color(0.32f, 0.37f, 0.36f),
            "plant" => new Color(0.16f, 0.2f, 0.1f),
            _ => new Color(c.grayscale * 0.45f, c.grayscale * 0.42f, c.grayscale * 0.36f),
        };

        static Material Grimy(Material src)
        {
            if (grimy.TryGetValue(src, out var m)) return m;
            m = new Material(Placeholder.BaseMaterial);
            m.SetFloat("_Smoothness", 0.05f);
            // Model .glb (glTFast): giữ màu và texture gốc, chỉ hạ sáng và ngả bẩn cho hợp tông dinh thự.
            if (src.HasProperty("baseColorFactor"))
            {
                var bc = src.GetColor("baseColorFactor");
                var tex = src.HasProperty("baseColorTexture") ? src.GetTexture("baseColorTexture") : null;
                m.SetColor("_BaseColor", Color.Lerp(bc, new Color(0.35f, 0.3f, 0.24f), 0.3f) * 0.75f);
                if (tex != null) { m.SetTexture("_BaseMap", tex); m.mainTexture = tex; }
                return grimy[src] = m;
            }
            var c = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor") : src.color;
            var col = Palette(src.name, c);
            m.SetColor("_BaseColor", grimeTex != null ? col * 1.5f : col);   // texture ố trung bình ~0.6, bù lại cho đúng tông
            // Vết ố của trần nhà phủ lên để mặt phẳng không trơn như đồ chơi (Kenney có UV thì mới hiện).
            if (grimeTex != null) { m.SetTexture("_BaseMap", grimeTex); m.mainTexture = grimeTex; }
            m.SetFloat("_Smoothness", 0.05f);
            return grimy[src] = m;
        }

        static bool IsFood(string n) => n == "apple" || n == "pot" || n == "soda-bottle" || n == "glass";
        /// Kenney Graveyard Kit: màu nằm trong atlas colormap (UV), không theo tên vật liệu.
        static bool IsGrave(string n) => n.StartsWith("lantern") || n.StartsWith("candle") || n.StartsWith("urn") || n == "detail-bowl" || n.StartsWith("cross");

        /// Đồ Kenney đặt đáy tại pos. null nếu thiếu model (gọi chỗ dựng khối placeholder).
        GameObject Prop(string kenney, string name, Transform parent, Vector3 pos, float yaw, float height, bool collider = true, float fitZ = 0)
        {
            if (M == null) return null;
            grimeTex = M.ceiling;
            bool food = IsFood(kenney), grave = IsGrave(kenney);
            return Model(M.Kenney(kenney), food ? M.foodTex : grave ? M.graveTex : null, name, parent, pos, yaw, height, collider, fitZ, keepColors: !food && !grave);
        }

        /// Thay hình khối placeholder của vật tương tác bằng model (giữ collider + script trên khối).
        void Dress(Component obj, string kenney, float height, float fitZ = 0)
        {
            if (Prop(kenney, "Look", obj.transform, new Vector3(0, -0.5f, 0), 0, height, false, fitZ) != null)
                obj.GetComponent<Renderer>().enabled = false;
        }

        static Bounds WorldBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        /// Vết máu (decal alpha-clip của bàn mơ) trên sàn hoặc mặt nệm.
        GameObject Splat(Transform parent, Vector3 pos, float size, float yaw, bool smear)
        {
            var mat = art == null ? null : smear ? art.bloodSmear : art.bloodSplatter;
            return Placeholder.Decal(smear ? "BloodSmear" : "BloodSplat", parent, pos, new Vector2(size, size), yaw, mat);
        }
    }
}
