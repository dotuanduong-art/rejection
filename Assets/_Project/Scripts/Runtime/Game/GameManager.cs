using System.Collections;
using System.IO;
using Rejection.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Rejection
{
    /// Nằm ở scene Boot, không bao giờ unload. Giữ SaveData, chuyển Mansion ↔ DreamTable (additive, fade đen).
    public class GameManager : MonoBehaviour
    {
        public const string MansionScene = "Mansion", DreamScene = "DreamTable";

        public static GameManager Instance { get; private set; }
        /// Test đặt đường dẫn riêng để không ghi đè save thật.
        public static string SavePathOverride;
        public static string SavePath => SavePathOverride ?? Path.Combine(Application.persistentDataPath, "save.json");

        public ChapterData chapter1;
        public CardDatabase database;
        public MatchRulesData rules;
        public TMP_FontAsset bodyFont, scrawlFont;
        public AudioClip menuTheme;
        AudioSource music;

        public SaveData Save { get; private set; }
        /// Đang chuyển scene hoặc đang chạy cảnh: khóa đi lại và tương tác.
        public bool Busy => swapping || sceneLocks > 0;
        bool swapping;
        int sceneLocks;
        public bool InMansion => SceneManager.GetSceneByName(MansionScene).isLoaded;

        void Awake()
        {
            Instance = this;
            Placeholder.BodyFont = bodyFont;
            Placeholder.ScrawlFont = scrawlFont;
            GameUI.Create(transform, bodyFont, scrawlFont);
            if (IntroRecorder.Dir != null)
            {
                SavePathOverride = System.IO.Path.Combine(IntroRecorder.Dir, "save.json");   // không đè save thật
                gameObject.AddComponent<IntroRecorder>();
                NewGame();
                return;
            }
            ShowMenu();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void ShowMenu()
        {
            if (menuTheme != null)
            {
                if (music == null) { music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.volume = 0.6f; }
                music.clip = menuTheme;
                music.Play();
            }
            GameUI.I.ShowMenu(SaveSystem.Read(SavePath) != null, cont =>
            {
                if (music != null) StartCoroutine(FadeOut(music, 1.5f));
                if (cont) Continue(); else NewGame();
            });
        }

        static IEnumerator FadeOut(AudioSource a, float seconds)
        {
            float v = a.volume;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / seconds) { a.volume = v * (1 - t); yield return null; }
            a.Stop();
            a.volume = v;
        }

        public void NewGame()
        {
            Save = SaveData.NewGame(chapter1, rules);
            Checkpoint("room");
            StartCoroutine(NewGameRoutine());
        }

        IEnumerator NewGameRoutine()
        {
            swapping = true;
            GameUI.I.ShowCrosshair(false);
            yield return GameUI.I.Fade(1, 0.6f);
            yield return IntroCutscene.Play();
            GameUI.I.ShowCrosshair(true);
            yield return Swap(null, MansionScene);
        }

        public void Continue()
        {
            Save = SaveSystem.Read(SavePath) ?? SaveData.NewGame(chapter1, rules);
            StartCoroutine(Swap(null, MansionScene));
        }

        /// Autosave chỉ ở checkpoint. id trùng tên điểm xuất hiện trong Mansion (Spawn_room, Spawn_kitchen...).
        public void Checkpoint(string id)
        {
            Save.checkpoint = id;
            SaveSystem.Write(SavePath, Save);
        }

        public void SetFlag(string flag)
        {
            Save.SetFlag(flag);
            FlagGatedObject.RefreshAll();
        }

        /// Cảnh (cutscene/thoại) gọi Lock(true) khi bắt đầu và Lock(false) khi xong.
        public void Lock(bool on) => sceneLocks = Mathf.Max(0, sceneLocks + (on ? 1 : -1));

        public void StartMatch(float delay) => StartCoroutine(MatchRoutine(delay));

        IEnumerator MatchRoutine(float delay)
        {
            swapping = true;
            yield return new WaitForSeconds(delay);
            yield return Swap(MansionScene, DreamScene);
            var table = FindFirstObjectByType<CardTableController>();
            MatchState result = null;
            table.MatchFinished += st => result = st;
            while (result == null) yield return null;
            yield return new WaitForSeconds(3f);   // để Hans kịp thấy kết quả trên bàn
            yield return GameUI.I.Line(null, result.Winner == Side.Player ? Chapter1Story.MatchWon : Chapter1Story.MatchLost);
            CampaignRules.ApplyMatchResult(Save, chapter1, result);
            Save.SetFlag(result.Winner == Side.Player ? "ch1.won_hand" : "ch1.lost_hand");
            Save.SetFlag("ch1.match1_done");
            Checkpoint("after_match");
            yield return Swap(DreamScene, MansionScene);
        }

        IEnumerator Swap(string from, string to)
        {
            swapping = true;
            yield return GameUI.I.Fade(1, 0.6f);
            if (from != null && SceneManager.GetSceneByName(from).isLoaded) yield return SceneManager.UnloadSceneAsync(from);
            if (to != null)
            {
                yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);
                // Sương mù và ánh sáng môi trường lấy theo scene active.
                SceneManager.SetActiveScene(SceneManager.GetSceneByName(to));
            }
            yield return GameUI.I.Fade(0, 0.8f);
            swapping = false;
        }

        /// Thoại của chương trong trận bài (DreamTable gọi đầu mỗi vòng).
        public IEnumerator MatchBeat(int round) => Chapter1Story.MatchBeat(this, round);

        /// Hết slice: màn đen, chữ kết, về menu. Không ghi save (Continue sẽ vào lại cảnh uống thuốc).
        public void EndDemo(params string[] lines) => StartCoroutine(EndDemoRoutine(lines));

        IEnumerator EndDemoRoutine(string[] lines)
        {
            swapping = true;
            yield return GameUI.I.Fade(1, 1.5f);
            GameUI.I.ShowCrosshair(false);
            yield return GameUI.I.TitleCard(lines);
            if (SceneManager.GetSceneByName(MansionScene).isLoaded) yield return SceneManager.UnloadSceneAsync(MansionScene);
            sceneLocks = 0;
            swapping = false;
            Save = null;
            ShowMenu();
        }

        /// Esc: dừng thời gian và âm thanh, mở menu tạm dừng. Về menu chính thì mất tiến độ sau checkpoint cuối.
        void Pause()
        {
            Lock(true);
            Time.timeScale = 0;
            AudioListener.pause = true;
            GameUI.I.OpenPause(Journal, toMenu =>
            {
                Time.timeScale = 1;
                AudioListener.pause = false;
                Lock(false);
                if (toMenu) StartCoroutine(QuitToMenu());
            });
        }

        /// Nhật ký của Nhân: việc đang nghĩ tới, nội quy (nếu đã đọc), mảnh áo, những luật đã phạm.
        string Journal()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<color=#9E1A1A>Đang nghĩ</color>\n");
            sb.Append(string.IsNullOrEmpty(GuidanceDirector.Thought) ? "..." : GuidanceDirector.Thought).Append("\n\n");
            if (Save.HasFlag("ch1.read_rules"))
            {
                sb.Append("<color=#9E1A1A>Nội quy của ông Đức</color>\n");
                for (int i = 0; i < Chapter1Story.RuleNames.Length; i++)
                {
                    bool broke = Save.HasFlag($"ch1.broke_r{i + 1}");
                    sb.Append(broke ? $"<s>{i + 1}. {Chapter1Story.RuleNames[i]}</s>  <color=#9E1A1A>đã phạm</color>" : $"{i + 1}. {Chapter1Story.RuleNames[i]}").Append("\n");
                }
                sb.Append("\n");
            }
            if (Save.HasFlag("ch1.won_hand")) sb.AppendLine("<color=#9E1A1A>Bàn tay</color>   Lộc buông tay mình ra. Tay vẫn còn ấm.");
            else if (Save.HasFlag("ch1.lost_hand")) sb.AppendLine("<color=#9E1A1A>Bàn tay</color>   Lộc giữ lại bàn tay mình. Sợi chỉ thắt chặt, lạnh ngắt.");
            if (Save.fragments.Count > 0) sb.Append($"<color=#9E1A1A>Mảnh áo vá</color>   {Save.fragments.Count} / 7\n");
            return sb.ToString();
        }

        IEnumerator QuitToMenu()
        {
            yield return Swap(MansionScene, null);
            sceneLocks = 0;
            Save = null;
            ShowMenu();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || Busy || Save == null || !InMansion) return;
            if (kb.escapeKey.wasPressedThisFrame) Pause();
            if (Debug.isDebugBuild && kb.f3Key.wasPressedThisFrame)
            {
                bool lost = Save.lostSlots.Remove(BodySlot.Hand);
                if (!lost) Save.lostSlots.Add(BodySlot.Hand);
                GameUI.I.Say(lost ? "[dev] Tay: bình thường" : "[dev] Tay: đã thua (từ chối lần đầu)");
            }
        }
    }
}
