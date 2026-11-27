using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using S = Rejection.Chapter1Story;

namespace Rejection
{
    /// [H1] Tiệm giày dưới thị trấn, hai ngày trước. Hồi tưởng điều khiển được, dựng tạm ngoài dinh thự rồi dỡ đi:
    /// người chơi đi lại giữa các kệ; đi đâu thì tay Nhân cũng tự cầm đúng đôi giày leo núi nâu (KICH_BAN cảnh 1.4).
    public static class ShoeShop
    {
        static readonly Vector3 Origin = new Vector3(60, 0, 0);   // ngoài tường dinh thự, sương đen che hết
        static GameManager GM => GameManager.Instance;
        static GameUI UI => GameUI.I;

        public static IEnumerator Play(Transform host, Transform player, Transform cam, MansionArt art)
        {
            var shop = Build(host, out var boots, out var loc);
            var cc = player.GetComponent<CharacterController>();
            var head = cam.parent;
            Vector3 backPos = player.position;
            Quaternion backRot = player.rotation;
            var ps1 = cam.GetComponent<Ps1Camera>();
            // Âm nền dinh thự tắt trong ký ức.
            var muted = new List<AudioSource>();
            foreach (var a in cam.GetComponents<AudioSource>()) if (a.isPlaying && a.loop) { a.Pause(); muted.Add(a); }
            if (art != null && art.shopAmbience != null)
            {
                var amb = shop.gameObject.AddComponent<AudioSource>();
                amb.clip = art.shopAmbience; amb.loop = true; amb.volume = 0.5f; amb.Play();
            }

            Teleport(cc, Origin + new Vector3(0, 0, -2.6f), Quaternion.identity);
            head.localRotation = Quaternion.identity;
            if (ps1 != null) ps1.Memory(true);
            yield return UI.TitleCard(S.H1Title);
            yield return UI.Fade(0, 1.2f);

            // Thả cho đi lại; Lộc nói trong lúc người chơi nhìn quanh.
            GM.Lock(false);
            float t0 = Time.time;
            Vector3 start = player.position;
            UI.Say($"<color=#9E1A1A>{S.Loc}</color>   {S.H1Price}", 3.6f);
            yield return Wait(3.8f);
            UI.Say($"<color=#9E1A1A>{S.Hans}</color>   {S.H1Pay}", 3f);
            yield return Wait(3.2f);
            UI.Say($"<color=#9E1A1A>{S.Loc}</color>   {S.H1Salary}", 3f);
            // Đi vài bước, hoặc đứng ngẩn quá lâu, thì tay tự đưa lên.
            while (!GameUI.AutoAdvance && Time.time - t0 < 16 && Vector3.Distance(player.position, start) < 2.2f) yield return null;
            GM.Lock(true);

            // Camera khựng lại một nhịp, rồi bị kéo về phía đôi giày như không phải ý mình.
            yield return new WaitForSeconds(0.35f);
            var to = boots.position - cam.position;
            Quaternion yaw0 = player.rotation, yaw1 = Quaternion.LookRotation(new Vector3(to.x, 0, to.z));
            Quaternion pitch0 = head.localRotation, pitch1 = Quaternion.Euler(Mathf.Clamp(-Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg, -40, 50), 0, 0);
            for (float k = 0; k < 1; k += Time.deltaTime / 0.9f)
            {
                float e = Mathf.SmoothStep(0, 1, k);
                player.rotation = Quaternion.Slerp(yaw0, yaw1, e);
                head.localRotation = Quaternion.Slerp(pitch0, pitch1, e);
                yield return null;
            }
            Vector3 b0 = boots.position;
            for (float k = 0; k < 1; k += Time.deltaTime / 0.8f)
            {
                boots.position = Vector3.Lerp(b0, cam.position + cam.forward * 0.45f - cam.up * 0.18f, Mathf.SmoothStep(0, 1, k));
                yield return null;
            }
            yield return UI.Line(S.Hans, S.H1Picked);

            // Lộc đi thử, nhảy nhảy như con nít.
            boots.gameObject.SetActive(false);
            if (loc != null)
            {
                var lt = loc.transform;
                lt.position = cam.position + Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 1.3f;
                lt.position = new Vector3(lt.position.x, Origin.y, lt.position.z);
                lt.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(player.position - lt.position, Vector3.up));
                head.localRotation = Quaternion.Euler(8, 0, 0);
                UI.Say($"<color=#9E1A1A>{S.Loc}</color>   {S.H1Soft}", 2.6f);
                for (float k = 0; k < 2.4f; k += Time.deltaTime)
                {
                    lt.position = new Vector3(lt.position.x, Origin.y + Mathf.Abs(Mathf.Sin(k * 7)) * 0.12f, lt.position.z);
                    yield return null;
                }
                lt.position = new Vector3(lt.position.x, Origin.y, lt.position.z);
            }
            yield return UI.Line(S.Hans, S.H1Take);
            // Bàn tay to, ấm đặt lên vai Nhân.
            if (loc != null)
            {
                loc.transform.position += (player.position - loc.transform.position).normalized * 0.45f;
                var shoulder = new GameObject("Shoulder").transform;
                shoulder.SetParent(shop, false);
                shoulder.position = cam.position + cam.right * 0.22f - Vector3.up * 0.22f;
                loc.rightTarget = shoulder;
                loc.headTurn = new Vector2(10, 0);
            }
            yield return UI.Line(S.Loc, S.H1Thanks);
            for (float k = 0; k < 1; k += Time.deltaTime / 1.2f)
            {
                head.localRotation = Quaternion.Slerp(Quaternion.Euler(8, 0, 0), Quaternion.Euler(20, 32, 0), Mathf.SmoothStep(0, 1, k));
                yield return null;
            }
            if (ps1 != null) ps1.Dizzy(0.8f);
            yield return UI.Fade(1, 1.6f);

            Object.Destroy(shop.gameObject);
            if (ps1 != null) ps1.Memory(false);
            foreach (var a in muted) if (a != null) a.UnPause();
            Teleport(cc, backPos, backRot);
            head.localRotation = Quaternion.identity;
        }

        static IEnumerator Wait(float s)
        {
            if (!GameUI.AutoAdvance) yield return new WaitForSeconds(s);
        }

        static void Teleport(CharacterController cc, Vector3 pos, Quaternion rot)
        {
            cc.enabled = false;
            cc.transform.SetPositionAndRotation(pos, rot);
            cc.enabled = true;
        }

        /// Tiệm nhỏ 6×8 m: hai dãy kệ hộp giày, quầy thu ngân, đôi giày nâu trưng trên bục cuối tiệm.
        static Transform Build(Transform host, out Transform boots, out CharacterRig loc)
        {
            var r = new GameObject("H1_ShoeShop").transform;
            r.SetParent(host, false);
            r.position = Origin;
            var plaster = new Color(0.62f, 0.5f, 0.38f);
            var wood = new Color(0.4f, 0.26f, 0.15f);
            Placeholder.Box("Floor", r, new Vector3(0, -0.05f, 0), new Vector3(6, 0.1f, 8), new Color(0.45f, 0.36f, 0.28f), collider: true);
            Placeholder.Box("Ceiling", r, new Vector3(0, 3.05f, 0), new Vector3(6, 0.1f, 8), new Color(0.5f, 0.45f, 0.4f));
            Placeholder.Box("WallN", r, new Vector3(0, 1.5f, 4), new Vector3(6, 3, 0.1f), plaster, collider: true);
            Placeholder.Box("WallS", r, new Vector3(0, 1.5f, -4), new Vector3(6, 3, 0.1f), plaster, collider: true);
            Placeholder.Box("WallW", r, new Vector3(-3, 1.5f, 0), new Vector3(0.1f, 3, 8), plaster, collider: true);
            Placeholder.Box("WallE", r, new Vector3(3, 1.5f, 0), new Vector3(0.1f, 3, 8), plaster, collider: true);
            var rnd = new System.Random(11);
            foreach (float x in new[] { -2.6f, 2.6f })
                for (float z = -2.6f; z <= 2.7f; z += 1.3f)
                {
                    Placeholder.Box("Shelf", r, new Vector3(x, 1.0f, z), new Vector3(0.6f, 2.0f, 1.2f), wood, collider: true);
                    for (int lvl = 0; lvl < 4; lvl++)
                        for (int k = 0; k < 3; k++)
                        {
                            var c = Color.HSVToRGB((float)rnd.NextDouble(), 0.35f, 0.45f + (float)rnd.NextDouble() * 0.3f);
                            Placeholder.Box("ShoeBox", r, new Vector3(x - Mathf.Sign(x) * 0.32f, 0.3f + lvl * 0.48f, z - 0.36f + k * 0.36f), new Vector3(0.12f, 0.14f, 0.3f), c);
                        }
                }
            Placeholder.Box("Counter", r, new Vector3(-1.6f, 0.5f, -3.2f), new Vector3(1.6f, 1.0f, 0.6f), wood, collider: true);
            Placeholder.Box("Plinth", r, new Vector3(0, 0.35f, 3.3f), new Vector3(1.0f, 0.7f, 0.6f), new Color(0.3f, 0.2f, 0.14f), collider: true);
            boots = new GameObject("Boots").transform;
            boots.SetParent(r, false);
            boots.localPosition = new Vector3(0, 0.78f, 3.3f);
            var brown = new Color(0.36f, 0.2f, 0.1f);
            foreach (float x in new[] { -0.09f, 0.09f })
            {
                Placeholder.Box("Boot", boots, new Vector3(x, 0.03f, 0.02f), new Vector3(0.1f, 0.06f, 0.26f), brown);
                Placeholder.Box("Shaft", boots, new Vector3(x, 0.1f, -0.06f), new Vector3(0.1f, 0.16f, 0.1f), brown);
            }
            foreach (var (p, i) in new[] { (new Vector3(0, 2.7f, 1.5f), 2.4f), (new Vector3(0, 2.7f, -1.8f), 1.8f), (new Vector3(0, 1.6f, 3.0f), 1.2f) })
            {
                var l = new GameObject("ShopLamp").AddComponent<Light>();
                l.transform.SetParent(r, false);
                l.transform.localPosition = p;
                l.type = LightType.Point;
                l.range = 7;
                l.intensity = i * 2.8f;
                l.color = new Color(1f, 0.78f, 0.5f);
            }
            var cast = CastArt.Load();
            loc = cast != null ? CharacterRig.Spawn(cast.loc, "Loc", r, new Vector3(1.0f, 0, 0.6f), 200, 1.75f) : null;
            if (loc != null) { loc.breath = 1; loc.lean = 0.05f; }
            return r;
        }
    }
}
