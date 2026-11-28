# PLAN – Vertical slice Chương 1 · Thải Ghép / REJECTION

Nguồn: `docs/GDD – Thải Ghép REJECTION.md` (24/11/2026). Trạng thái: **đã duyệt 24/11/2026, mọi đề xuất Q1–Q19 được chấp nhận (Q9 vẫn chờ nội dung gốc).** Đang làm M0–M1.

Phạm vi slice: mở đầu → tỉnh dậy ở phòng khám, gặp Desmond → sáng hôm sau khám phá dinh thự → bếp, cắn táo → trận bài với Lok (tutorial không lời) → tỉnh dậy đeo đồng hồ Lok → cửa mở, máu, đôi giày → Desmond ép uống thuốc → hết demo.

Thực trạng thư mục: `D:\Rejection` mới chỉ có `docs/`, **chưa có project Unity, chưa có git**.

---

## 0. Câu hỏi cho bạn (trả lời trước khi code)

Mỗi câu có **đề xuất** của tôi. Bạn chỉ cần trả lời "OK" hoặc sửa. Trong plan, chỗ nào phụ thuộc câu hỏi sẽ ghi `⚠Qn`. Các số đề xuất nằm trong `MatchRulesData` (ScriptableObject), đổi được trong Editor mà không sửa code.

### A. Luật bài (chặn M1)

| # | Câu hỏi | Đề xuất |
|---|---|---|
| Q1 | Ngoài 3 Nhịp tim, mỗi vòng có giới hạn **số lá đánh** không? Năng lực ô Tay "đánh thêm 1 lá mỗi vòng" ngụ ý là có, nhưng GDD không ghi giới hạn gốc. Mỗi ô đặt được nhiều lá không? | Tối đa **2 lá/vòng** (giữ Tay: 3), một ô đặt nhiều lá thoải mái, Sức cộng dồn. |
| Q2 | Tay bài khởi đầu? Tutorial ghi "Lok chia 3 lá", luật vòng ghi "rút 2". | Mỗi bên khởi đầu **3 lá**, vòng 1 không rút, từ vòng 2 rút 2. |
| Q3 | Mũi khâu tính **riêng từng bên** ở mỗi ô (đua đến 3) đúng không? Morphine "xóa mũi khâu của đối thủ" ngụ ý vậy. | Đúng, mỗi ô có 2 bộ đếm. |
| Q4 | Điều kiện thắng "Tim 3 mũi hoặc chiếm 3 ô" không thực hiện được khi chưa đủ ô mở (Ch1 chỉ có Tay, Ch2 có 2 ô, Tim mở ở Ch5). Mỗi chương thắng thế nào? | Thêm `slotsToWin` trong ChapterData: Ch1 = 1, Ch2 = 2, Ch3 = 2, Ch4 = 3, Ch5 = 3 hoặc chiếm Tim. (Lưu ý: "3 mũi ở Tim" cũng chính là chiếm Tim.) |
| Q5 | Thứ tự giải quyết khi lật bài? Hai bên cùng đạt điều kiện thắng trong một vòng (ở 2 ô khác nhau) thì sao? | Thuốc (theo thứ tự ô Tay→Lưỡi→Mắt→Chân→Tim) → Đau cộng Sức → so Sức, cộng mũi → chiếm ô → kiểm thắng. Morphine xóa mũi đang có **trước** khi cộng mũi vòng đó. Cùng thắng thì đánh tiếp 1 vòng phân định (sudden death). |
| Q6 | Bài nhiễm "tự đánh giúp đối thủ": cụ thể là gì? Có tốn Nhịp tim không, vào ô nào? Nếu ô thứ 3 có nhiều lá của đối thủ thì nhiễm lá nào? | Khi Hans rút trúng: lá rời tay Hans, tự úp vào ô của người bạn đã nhiễm nó (ô đó không mở thì vào ô mở đầu tiên) cho phe đối thủ ngay vòng đó, miễn phí, không tính vào giới hạn lá. Đối thủ rút trúng thì đánh như lá thường. Ô có nhiều lá thì nhiễm **lá có Sức cao nhất** (1 lá). |
| Q7 | **Máu** chưa được định nghĩa: Hans có bao nhiêu máu, máu về 0 thì sao, hồi máu khi nào? (Đau, đốt bài nhiễm, giấu thuốc đều trừ máu.) | Máu tối đa 5. Đầu mỗi trận hồi đầy đến máu tối đa. Máu về 0 trong trận = thua trận đó. Máu tối đa mất vĩnh viễn. |
| Q8 | Đối thủ rút trúng lá Đau ("Không dùng"): lá đó nằm chết trên tay họ không? | Có, nó chiếm chỗ trên tay, cuối vòng có thể bị đẩy về đáy deck theo luật quá giới hạn. |

### B. Cốt truyện và luồng chương 1 (chặn M4)

| # | Câu hỏi | Đề xuất |
|---|---|---|
| Q9 | Mục "Vòng lặp mỗi chương" trong GDD là nội dung nhúng **bị mất** (chỉ còn dòng "6 bước, 1 lựa chọn"). Bạn gửi lại được không? Nó quyết định cấu trúc `ChapterData`. | — (cần nội dung gốc) |
| Q10 | Mở đầu bước 10: "uống thuốc… gặp lại Lok, **đấu tiếp**". Chương 1 có 2 trận với Lok, hay đây là cầu nối sang chương 2 (đối thủ là Mira)? Slice kết thúc ở đâu? | Slice kết thúc khi uống thuốc → màn đen → "Hết demo". Chương 1 chỉ có 1 trận. |
| Q11 | Hậu quả khi thua đang có 3 cách nói khác nhau: (a) "chương sau, trận với người đó bắt đầu với 1 mũi cho họ ở ô của họ", nhưng chương sau là người bạn khác; (b) Ezra +1 mũi ở Tim cho mỗi trận thua; (c) bộ phận đã thua "vẫn thuộc về bạn bè" và làm hỏng khám phá. Ở các trận sau, ô đã thua/đã thắng ở trạng thái nào? Có được đấu lại không? | Ô đã thắng: mở, Hans có sẵn 1 mũi. Ô đã thua: mở, đối thủ có sẵn 1 mũi, cộng thêm hiệu ứng hỏng khám phá. Ezra +1 mũi Tim mỗi trận thua ở Ch1–4. Không đấu lại. |
| Q12 | Thua Tay ở Ch1 thì **trong slice** thể hiện thế nào? Sau trận chỉ còn cutscene. Cần một luật cụ thể cho "tay không chịu cầm đồ". | Trong slice: lần đầu nhặt cốc thuốc, tay giật ra (phải bấm lại) và có vết bút trên tường phòng ngủ. Luật chung: tương tác có `usesSlot = Tay` bị từ chối lần đầu, và mỗi chương có 1 sự kiện "tay tự làm" do kịch bản đặt. |
| Q13 | Tutorial bước 5: "Lok rút… cầm đúng lá người chơi vừa bỏ". Theo luật, lá đã đánh vào chồng bỏ chứ không về deck. Có chấp nhận sắp deck theo kịch bản không? | Sắp sẵn thứ tự deck để Lok rút được **một bản cùng tên** với lá Hans vừa đánh (deck có 4 Nắm chặt, 4 Cố gắng). Không phá luật. |
| Q14 | "Không chữ, không UI số" áp dụng cho **cả trận Ch1** hay chỉ phần hướng dẫn? Từ Ch2 có hiện số không? Lựa chọn thoại (là chữ) vẫn hiện trong trận đúng không? | Ch1 không hiện số. Từ Ch2 có số Sức nhỏ trên lá, Nhịp tim vẫn thể hiện bằng âm thanh và đèn. Lựa chọn thoại vẫn hiện. Cờ `showNumbers` đặt trong ChapterData. |
| Q15 | Lore của lá Ký ức hiện ở đâu, mở một lần hay mỗi lần đánh? | Lần đầu Hans đánh lá đó: hiện đoạn chữ ngắn (có thể kèm giọng) và lưu vào nhật ký trong menu pause. |
| Q16 | Phòng khám lúc tỉnh dậy có phải chính là "phòng người chơi" không? | Đúng, cùng một phòng. |
| Q17 | Ngôn ngữ: chỉ tiếng Việt, hay cả tiếng Anh? | Chỉ tiếng Việt cho slice. Chữ nằm trong data, sau này thêm tiếng Anh không phải sửa logic. |
| Q18 | Secret ending: tổng số lá nhặt được trong dinh thự có đúng 10 (20 + 10 = 30) không? Lá đã nhặt rồi bị đốt (do nhiễm) có còn tính là "đã nhặt" không? | Đúng 10. Vẫn tính là đã nhặt (chỉ cần nhặt, không cần còn trong deck). |
| Q19 | Đã có kịch bản thoại Ch1 chưa (Desmond lúc tỉnh dậy, độc thoại Hans, lựa chọn với Lok, cảnh uống thuốc)? Các lựa chọn có hậu quả gì không? | Tôi dùng câu giữ chỗ, lựa chọn chỉ đặt flag (chưa có hậu quả). Bạn thay chữ sau. |

---

## 1. Kiến trúc tổng

### Nguyên tắc
1. **Một nguồn sự thật: `SaveData`.** Mọi thứ cần nhớ (flag cốt truyện, deck, kết quả trận, bài đã nhặt, ô đã thua) đều nằm trong đó. Scene khi load sẽ tự dựng lại trạng thái từ `SaveData`, nhờ vậy chuyển scene và load game dùng chung một đường code.
2. **Logic bài là C# thuần** (không MonoBehaviour), nằm trong assembly riêng, test bằng EditMode test. Phần hiển thị chỉ gửi lệnh vào và phát lại danh sách sự kiện mà logic trả ra.
3. **Data-driven bằng ScriptableObject.** Bài, đối thủ, chương, thoại, cutscene đều là asset. Thêm chương = thêm asset, không sửa code luồng.
4. **Ít package ngoài.** Chỉ dùng thứ Unity 6 có sẵn: URP, Input System, uGUI + TextMeshPro, Test Framework. Không dùng Cinemachine, Timeline, DOTween hay Ink ở slice.

### Các hệ thống

```
                    ┌────────────────── Boot scene (luôn sống) ──────────────────┐
                    │ GameManager ── SaveData (flags, deck, results, pickups)    │
                    │ SceneLoader (fade + additive load/unload)                  │
                    │ AudioManager (mixer: Ambience/SFX/Voice/Music)             │
                    │ UI: DialogueUI, FadeScreen, Prompt, TitleCard, Debug       │
                    │ DialogueRunner, CutscenePlayer                             │
                    └──────────┬───────────────────────────────┬─────────────────┘
                               │ load 1 trong 2                │
                 ┌─────────────▼────────────┐     ┌────────────▼─────────────┐
                 │ Mansion scene            │     │ DreamTable scene         │
                 │ FPS controller, Interact │     │ CardTableController      │
                 │ ChapterDirector          │     │  ├ MatchEngine (C# thuần)│
                 │ Doors/Pickups/Triggers   │     │  ├ IOpponentBrain (AI)   │
                 │ FlagGatedObject          │     │  └ Views (bài, ô, tim)   │
                 └──────────────────────────┘     └──────────────────────────┘
```

### Giao tiếp
- **Trạng thái:** `GameManager.Save` (SaveData) đọc và ghi trực tiếp. Flag là chuỗi, ví dụ `ch1.ate_apple`, `ch1.door_lok_seen`.
- **Sự kiện:** một lớp tĩnh `GameEvents` chứa vài C# event (`FlagChanged`, `CardAdded`, `MatchEnded`, `InteractionRefused`). Không làm event bus tổng quát.
- **Trận bài:** `MatchEngine` nhận lệnh (`Place`, `Unplace`, `Commit`) và trả về `List<MatchEvent>`. `CardTableController` phát lại từng event bằng hoạt ảnh và âm thanh. View không bao giờ tự sửa state.
- **Chuyển cảnh:** cutscene có bước `StartMatch(opponent)`. Khi đó GameManager unload Mansion, load DreamTable. Hết trận, kết quả ghi vào SaveData, unload DreamTable, load lại Mansion. `ChapterDirector` đọc flag và phát cutscene tỉnh dậy.

### Scene
| Scene | Cách load | Nội dung |
|---|---|---|
| `Boot` | Load đầu tiên, không bao giờ unload | Manager, UI, audio, camera fade |
| `Mansion` | Additive, swap với DreamTable | Toàn bộ dinh thự (4 khu của Ch1, sau này thêm phòng) |
| `DreamTable` | Additive, swap với Mansion | Bàn, khay 5 ô, đối thủ, ánh sáng giấc mơ |

Phần mở đầu (vé, leo núi, bão) là title card chữ và âm thanh trên UI của Boot, không cần scene riêng. Chọn swap thay vì giữ Mansion chạy ngầm để hai scene không đụng nhau về camera, ánh sáng và input. Cái giá là Mansion phải dựng lại từ flag, nhưng việc đó vốn cần cho save/load.

---

## 2. Thư mục và script

```
Assets/_Project/
  Scripts/
    Core/            Rejection.Core.asmdef      (C# thuần + ScriptableObject, không MonoBehaviour)
      Data/  Cards/  AI/  Campaign/
    Runtime/         Rejection.Runtime.asmdef   (MonoBehaviour, tham chiếu Core)
      Boot/  Exploration/  Story/  CardTable/  UI/  Audio/
    Editor/          Rejection.Editor.asmdef
  Tests/EditMode/    Rejection.Tests.asmdef
  Data/   Cards/  Opponents/  Chapters/  Dialogue/  Cutscenes/  Rules/
  Scenes/ Boot.unity  Mansion.unity  DreamTable.unity
  Prefabs/  Materials/  Shaders/  Art/ (placeholder)  Fonts/
  Audio/  SFX/  VO/  Ambience/  Music/  Mixer/
  Settings/ (URP asset, renderer, volume)
```

### Core (C# thuần, có test)
**Data**
- `Enums.cs`: `CardType`, `EffectType`, `BodySlot`, `FriendId`, `Side`, `EndingType`.
- `CardData.cs`: SO lá bài: id, tên, loại, giá Nhịp tim, Sức, hiệu ứng và giá trị, chủ Ký ức, Sức khi chủ đánh vào ô của họ, loreId, mặt sau.
- `CardDatabase.cs`: SO chứa mọi CardData, tra theo id (dùng khi load save).
- `MatchRulesData.cs`: SO chứa các con số luật: Nhịp tim 3, rút 2, tay tối đa 5, tay khởi đầu, 3 mũi để chiếm, số lá mỗi vòng ⚠Q1, máu ⚠Q7.
- `OpponentData.cs`: SO đối thủ: friend, ô của họ, tham số AI, kịch bản tutorial, thoại, âm thở.
- `ChapterData.cs`: SO chương: số chương, ô mở, `slotsToWin` ⚠Q4, đối thủ, deck khởi đầu, danh sách lá nhặt được, `showNumbers`, cutscene mở đầu.
- `TutorialScriptData.cs`: SO kịch bản Lok: thứ tự deck ép sẵn, nước đi từng vòng, cue cử chỉ (đẩy bài, gõ bàn).

- `Chapter1Content.cs`: nội dung nháp Ch1 (20 lá, Lok, tutorial) dùng để sinh asset lần đầu và cho test.

> Thực tế M1 (đã code): các class thuần C# nhỏ được gom file để dễ đọc. Mỗi ScriptableObject vẫn nằm riêng một file trùng tên, vì Unity bắt buộc vậy.

**Cards (logic trận)**
- `MatchModel.cs`: `CardInstance` (lá cụ thể, uid = index trong save, cờ nhiễm), `SlotState`, `SideState`, `MatchState`, `MatchConfig`, `Placement`, `InitialStitch`.
- `Deck.cs`: deck chung và chồng bỏ: rút, đặt đáy, trộn lại khi hết (kèm bài nhiễm), `StackTop` cho tutorial, dùng `System.Random` có seed.
- `MatchEngine.cs`: state machine của trận: `Start / CanPlace / Place / Unplace / Resolve`, gồm cả phần giải quyết vòng (lật → Thuốc → Đau → so Sức → mũi → chiếm → nhiễm → kiểm thắng → dọn). Có `SlotAbilities` (Tay +1 lá, Tim +1 Nhịp tim).
- `MatchEvent.cs`: bản ghi sự kiện cho view phát lại.

**AI** (`OpponentBrains.cs`)
- `IOpponentBrain`: `Plan(MatchEngine, Side me) → List<Placement>`.
- `RuleBasedBrain`: AI luật đơn giản (mục 5).
- `ScriptedBrain`: chạy TutorialScriptData theo vòng, hết kịch bản thì chuyển sang RuleBasedBrain.
- `MatchLoop`: áp kế hoạch của brain, chạy trận AI đấu AI đến hết.

**Campaign**
- `SaveData.cs`: dữ liệu lưu (mục 3), chỉ dùng List để JsonUtility serialize được.
- `CampaignRules.cs`: `CampaignRules` (dựng trận từ save, có mũi có sẵn và mũi thưởng Ezra; ghi kết quả; đốt bài nhiễm; nhặt lá, tối đa 30) và `EndingResolver` (4 ending, mục 8).

**Luật tôi tự thêm khi code (chưa có trong GDD):**
- Nếu mọi ô mở đều đã bị chiếm mà hai bên vẫn hòa: bên chiếm nhiều ô hơn thắng; bằng nhau thì bên giữ ô của người bạn thắng. Không có luật này thì trận bị kẹt.
- Không cho đốt bài nhiễm khi máu tối đa chỉ còn 1.

### Runtime (MonoBehaviour)
**Boot**
- `GameManager.cs`: singleton giữ SaveData, checkpoint, bắt đầu trận và quay lại khám phá.
- `SceneLoader.cs`: fade, load/unload additive, đợi xong.
- `SaveSystem.cs`: đọc/ghi JSON ở `persistentDataPath`, có version, ghi file tạm rồi đổi tên để không hỏng save.
- `GameEvents.cs`: vài C# event tĩnh.

**Exploration**
- `FirstPersonController.cs`: CharacterController + Input System, chạy, nhìn chuột, có head-bob.
- `PlayerInteractor.cs`: raycast từ tâm màn hình, hiện gợi ý, bấm E thì tương tác, hỏi `BodyImpairment` trước.
- `Interactable.cs`: lớp cơ sở: chữ gợi ý, điều kiện flag, `usesSlot`, `Interact()`.
- `StoryInteractable.cs`: xem, nhặt vật cốt truyện, chạy thoại hoặc cutscene, đặt flag (táo, chai nước, tranh, thánh giá).
- `CardPickup.cs`: nhặt lá bài: thêm vào deck, ghi pickupId.
- `Door.cs`: cửa khóa hay mở theo flag, có âm thanh khóa.
- `TriggerZone.cs`: bước vào vùng thì chạy cutscene nếu đủ điều kiện (chạy một lần).
- `FlagGatedObject.cs`: bật/tắt object theo flag khi scene load (máu, cửa mở, đôi giày).
- `BodyImpairment.cs`: luật hỏng tương tác theo các ô đã thua ⚠Q12.
- `ChapterDirector.cs`: khi Mansion load, đọc flag/checkpoint, đặt vị trí người chơi, chạy cutscene phù hợp.

**Story**
- `DialogueData.cs`: SO thoại: các node (người nói, chữ, voice clip, next, set flag, lựa chọn).
- `DialogueRunner.cs`: chạy một DialogueData, đợi người chơi, phát voice, trả lựa chọn.
- `CutsceneData.cs`: SO cutscene: danh sách bước (enum loại + tham số).
- `CutscenePlayer.cs`: chạy các bước bằng coroutine, khóa input người chơi khi chạy.
- `CutsceneActor.cs`: đánh dấu diễn viên hoặc điểm neo theo tên (Desmond, camera, cửa).

**CardTable**
- `CardTableController.cs`: nối MatchEngine với view: điều khiển phase, phát event, xử lý thắng thua.
- `CardView.cs`: lá 3D: úp/lật, hover, hiệu ứng nhiễm.
- `HandView.cs`: xếp bài trên tay trước mặt Hans.
- `SlotView.cs`: ô trên khay: vải trắng, mạch đập khi kéo bài qua, mũi khâu, khép lại.
- `TableInput.cs`: chuột hover, kéo thả bài vào ô, nút "gõ bàn" để lật.
- `HeartbeatFeedback.cs`: Nhịp tim còn lại thể hiện bằng nhịp tim và đèn trên khay.
- `OpponentPuppet.cs`: cử chỉ của Lok (chia bài, đẩy bài, gõ bàn, thở), lúc đầu dùng primitive.

**UI và Audio**
- `DialogueUI.cs`: khung thoại, phụ đề, danh sách lựa chọn.
- `FadeScreen.cs`: fade đen.
- `TitleCardUI.cs`: chữ cho phần mở đầu.
- `InteractPromptUI.cs`: tâm ngắm và gợi ý.
- `DebugOverlay.cs`: F1 hiện số, state trận, flag; F2 nhảy checkpoint (chỉ dev).
- `AudioManager.cs`: phát SFX/VO/ambience qua mixer group, nhạc nền có loop.

**Editor**
- `MatchSimulator.cs`: menu "Rejection/Simulate 1000 matches": AI đấu AI, log tỉ lệ thắng, độ dài trận. Dùng để chạy M1 bằng console và cân bằng bài.

- `Chapter1AssetGenerator.cs`: menu "Rejection/Generate Chapter 1 Data": sinh asset Ch1 vào `Assets/_Project/Data`, không ghi đè asset đã có.

**Tests** (EditMode): `MatchTests` (deck, đặt bài, giải quyết vòng, hiệu ứng, nhiễm, tay quá giới hạn, hòa, tutorial, AI) và `CampaignTests` (save JSON, kết quả trận, mũi có sẵn, nhặt bài, đốt bài, ending).

---

## 3. Dữ liệu

### CardData (ScriptableObject)
```csharp
string id;              // "will_grip", "mem_lok_shoes": khóa ổn định cho save
string displayName;
CardType type;          // Will, Medicine, Memory, Pain
int heartCost;          // 0..3
int power;              // Sức
EffectType effect;      // None, RemoveOpponentStitch, ReduceOpponentPower, PeekOpponentHand, SacrificeForPower, (LockSlot từ Ch2+)
int effectValue;        // ví dụ -1 Sức, +2 Sức
FriendId memoryOf;      // chỉ cho Ký ức
int ownerPower;         // Sức khi chủ ký ức đánh vào ô của họ (Lok: 4 và 2)
string loreId;
Sprite art, back;
```
Cờ nhiễm **không nằm trong CardData** (CardData là mẫu, dùng chung). Nhiễm là thuộc tính của từng lá cụ thể: `CardInstance.infectedBy` và `DeckEntry.infectedBy` trong save.

Hiệu ứng dùng `enum + switch` trong `RoundResolver`, không làm class cho từng hiệu ứng. Thêm hiệu ứng mới ở Ch2–5 = thêm 1 giá trị enum + 1 nhánh case + 1 test.

### BodySlot
`enum BodySlot { Hand, Tongue, Eye, Leg, Heart }`, thứ tự mở theo GDD. Mỗi giá trị gắn với: chủ (FriendId), năng lực trong trận (`SlotAbilities`), hiệu ứng khám phá khi thua (`BodyImpairment`). Không cần SO riêng, trừ khi sau này mỗi ô cần art hoặc âm thanh riêng; khi đó thêm `BodySlotData` SO.

### ChapterData
```csharp
int number;                       // 1..5
BodySlot[] openSlots;             // Ch1: { Hand }
int slotsToWin;                   // ⚠Q4
OpponentData opponent;
List<CardCount> startingDeck;     // chỉ Ch1 dùng (20 lá)
List<string> worldCardPickupIds;  // lá nhặt được trong chương này (secret ending)
bool showNumbers;                 // ⚠Q14
CutsceneData openingCutscene;
```

### OpponentData
```csharp
FriendId friend; string displayName; BodySlot slot;
float aggression; bool usesMedicineSmart;     // tham số RuleBasedBrain
TutorialScriptData tutorial;                  // null nếu không có
DialogueData preMatch, midMatch;              // lựa chọn của Hans, đối thủ im lặng (Ch1)
AudioClip[] breathing;
```

### SaveData (JSON)
```csharp
int version;
int chapter;                     // chương hiện tại
string checkpoint;               // "ch1.morning", "ch1.after_match"…
List<string> flags;
List<DeckEntry> deck;            // { cardId, infectedBy }, tối đa 30
List<MatchRecord> results;       // { chapter, opponent, won, rounds }
List<BodySlot> lostSlots;        // ô đã thua (khám phá + trận sau)
List<BodySlot> wonSlots;
List<string> pickedCardIds;      // lá đã nhặt (secret ending) ⚠Q18
List<string> loreUnlocked;       // ⚠Q15
int maxHp;                       // ⚠Q7
```
- Chỉ autosave tại checkpoint (đầu chương, trước trận, sau trận). Không save tự do.
- `CampaignRules.AddCard` từ chối khi deck đã 30 lá. Theo Q18 điều này không xảy ra, nhưng vẫn chặn.

---

## 4. Logic trận bài

### State machine (một vòng)
```
Setup ─► RoundStart ─► Draw ─► Planning ─► Reveal ─► PostReveal ─► Resolve ─► Cleanup ─┐
            ▲                                                                           │
            └──────────────────────────── chưa ai thắng ◄──────────────────────────────┘
                                                                 có người thắng ─► Ended
```
| Phase | Việc |
|---|---|
| Setup | Dựng deck chung từ SaveData, trộn (seed), đặt mũi có sẵn ⚠Q11, chia tay khởi đầu ⚠Q2. |
| RoundStart | Hồi Nhịp tim = 3 (+1 nếu giữ Tim). Đặt lại số lá đã đánh. |
| Draw | Mỗi bên rút 2 (deck hết thì trộn chồng bỏ). Hans rút trúng bài nhiễm thì nó tự đặt cho đối thủ ⚠Q6. |
| Planning | Hans đặt/gỡ bài úp vào các ô mở (kiểm Nhịp tim, giới hạn lá ⚠Q1). AI lên kế hoạch **trước** khi Hans đặt, không nhìn bài úp của Hans. Hook: giữ Lưỡi thì xem ý định AI; giữ Mắt thì xem 3 lá đỉnh deck. Hans "gõ bàn" để Commit. |
| Reveal | Lật tất cả cùng lúc. |
| PostReveal | Hook: giữ Chân thì dời 1 lá sang ô khác. Không ai giữ Chân thì bỏ qua (Ch1 luôn bỏ qua). |
| Resolve | Thuốc → Đau → so Sức từng ô → +1 mũi cho bên cao hơn → đủ 3 thì chiếm ô và nhiễm lá ⚠Q5/Q6 → kiểm thắng (`slotsToWin` hoặc Tim) và máu ⚠Q7. |
| Cleanup | Bài trên bàn vào chồng bỏ. Tay quá 5 thì lá thừa xuống **đáy deck** (người chơi chọn lá; AI bỏ lá yếu nhất). |

- Mọi thứ ngẫu nhiên đi qua một `System.Random` có seed, nên test và tutorial chạy lặp lại được.
- `MatchEngine` không đọc input hay thời gian. View gọi `engine.Place(...)`, nhận `List<MatchEvent>` rồi phát hoạt ảnh. Cách này cũng cho phép replay khi debug.
- Năng lực 5 ô nằm trong `SlotAbilities`, được gọi ở các hook có tên trên. Ch1 chỉ cần hook Planning chạy được. Các hook kia có chỗ sẵn trong state machine nhưng **chỉ code khi tới chương đó**.

### Bài nhiễm
- Lúc chiếm ô: đối thủ chiếm thì lá được chọn ⚠Q6 nhận `infectedBy = friend` → ghi `MatchEvent.Infected` → sau trận `CampaignRules` ghi vào `SaveData.deck`.
- Sau trận có màn "đốt 1 lá nhiễm?" (bỏ qua được): xóa lá khỏi deck, `maxHp -= 1`.
- Mặt sau đổi dần: `CardView` chọn sprite theo `infectedBy` (art làm sau).

---

## 5. AI đối thủ

### RuleBasedBrain (đủ dùng cho cả 5 chương, chỉnh bằng tham số)
1. Liệt kê các ô mở chưa bị chiếm. Chấm điểm mỗi ô: gần chiếm (mũi của mình), nguy hiểm (mũi của Hans), ô của chính mình (Ký ức nhân đôi).
2. Chọn tổ hợp lá tốt nhất trong ngân sách Nhịp tim và giới hạn số lá. Tay tối đa 5 lá nên vét cạn mọi tổ hợp là rẻ, không cần heuristic phức tạp.
3. Thuốc: Morphine khi Hans có ≥2 mũi ở một ô. Gạc lạnh vào ô đang nguy hiểm nhất. Ống nghe khi thừa Nhịp tim.
4. `aggression` quyết định dồn bài vào một ô hay rải ra. Thêm một chút ngẫu nhiên theo seed để không đoán trước được.
5. AI **không nhìn** bài úp và tay bài của Hans (trừ khi có hiệu ứng như Ống nghe).

### ScriptedBrain (tutorial của Lok)
`TutorialScriptData` gồm các vòng. Mỗi vòng có:
- `forcedDraws`: thứ tự lá đỉnh deck để chia ra đúng tình huống mong muốn (⚠Q13).
- `opponentPlays`: Lok đặt lá nào, vào ô nào.
- `cues`: cử chỉ cho `OpponentPuppet` ("đẩy bài về phía Hans", "gõ bàn", "thở", "giơ lá vừa rút").
- `waitForPlayer`: chờ Hans đặt ít nhất 1 lá (vòng 1 bắt chước).

Hết kịch bản (khoảng 2–3 vòng) thì chuyển sang RuleBasedBrain với `aggression` thấp. Luật **không bao giờ bị phá**, kịch bản chỉ sắp deck và chọn nước đi. Có test: chạy kịch bản và khẳng định mũi khâu đầu tiên xuất hiện ở vòng 1, Lok rút trúng lá cùng tên ở vòng 2.

---

## 6. Khám phá

- **Controller:** `CharacterController`, Input System (WASD, chuột, E, Esc). Đi chậm, không nhảy. Head-bob nhẹ, tiếng bước chân theo loại sàn (gỗ kêu).
- **Tương tác:** raycast từ tâm camera (khoảng 2 m, layer Interactable). Hiện chấm tâm và gợi ý ngắn ("Mở", "Nhặt", "Xem"). Bấm E thì `PlayerInteractor` hỏi `BodyImpairment.AllowInteraction(interactable)` rồi mới gọi `Interact()`.
- **Nhặt bài:** `CardPickup` có `pickupId` và `CardData`. Bấm thì lá biến mất kèm âm thanh, `CampaignRules.AddCard`, thêm vào `pickedCardIds`. Lá đã nhặt không xuất hiện lại khi load (FlagGated). Ch1 không có lá để nhặt (theo GDD nhặt bài từ Ch2), nhưng sẽ đặt 1 lá test để kiểm hệ thống.
- **Cửa khóa:** `Door` có `unlockFlag`. Chưa có flag thì kêu cạch và Hans độc thoại ("Khóa rồi"). Có flag thì mở. 5 cửa hành lang đều là Door, Ch1 cửa của Lok mở bằng cutscene.
- **Trigger cutscene:** `TriggerZone` (vùng) hoặc `StoryInteractable` (táo) gọi `CutscenePlayer.Play(data)`. Mỗi trigger có `requiredFlags` và `blockedByFlags`, chạy một lần thì đặt flag.
- **Ảnh hưởng ô bị thua:** `BodyImpairment` đọc `SaveData.lostSlots`:
  - Tay: tương tác có `usesSlot = Hand` bị từ chối lần đầu (tay giật ra, tiếng xương kêu), cộng sự kiện "tay tự làm" do `ChapterDirector` đặt theo kịch bản ⚠Q12.
  - Lưỡi, Mắt, Chân: chỉ để móc trong `BodyImpairment` và `DialogueRunner` (thay lựa chọn), **code khi tới Ch2–4**.
- **Đồng hồ Lok:** một `FlagGatedObject` trên cánh tay viewmodel (placeholder: khối hộp), bật khi có `ch1.watch_on`.
- **Look PS1 (M5):** camera render vào RenderTexture độ phân giải thấp (khoảng 320×240), lọc point, phóng lên màn hình. Sau đó thêm shader rung đỉnh và texture affine. Placeholder trước, look làm sau.

---

## 7. Thoại và cutscene

### DialogueData (SO)
```csharp
List<Node> nodes;
Node { string id; Speaker speaker; string text; AudioClip voice; string next;
       string setFlag; List<Choice> choices; }
Choice { string text; AudioClip voice; string next; string setFlag; string requiredFlag; }
```
- Không chọn gì thì đi `next`; `next` rỗng là hết. Có voice thì chờ voice phát xong hoặc người chơi bấm bỏ qua. Luôn có phụ đề.
- Lựa chọn của Hans có voice riêng: đọc to câu đã chọn khi chọn.
- Ch1: đối thủ không trả lời, node của Lok chỉ là âm thở/gõ (`speaker = None`, có `voice`, không có chữ).
- Khi Lưỡi bị thua (Ch2+), `DialogueRunner` thay chữ hoặc giọng của lựa chọn. Móc này **code khi tới Ch2**.
- Viết thoại trong Inspector khá mệt. Nếu thấy chậm ở M4 thì thêm importer CSV (một file Editor nhỏ, không cần package).

### CutsceneData (SO)
Danh sách bước phẳng (enum + tham số chung), **không** dùng SerializeReference để khỏi phải viết editor tùy biến:
```
Fade(in/out, giây) · Wait(giây) · TitleText(chữ) · Dialogue(DialogueData)
PlaySfx(clip, actor?) · MoveActor(actor, tới điểm, giây) · LookAt(actor)
SetFlag(flag) · LockPlayer(bật/tắt) · TeleportPlayer(điểm) · StartMatch(ChapterData)
WaitForInteract(actor) · Checkpoint(id) · EndDemo
```
Cutscene Ch1 dự kiến: `Intro` (title card) → `WakeClinic` (Desmond nói) → `Morning` → `Apple` (cắn → run → ngất → StartMatch) → `AfterMatch` (tỉnh dậy, đồng hồ) → `DoorOpens` (tiếng động, cửa mở, máu, đôi giày, Desmond đóng cửa) → `Pill` (Desmond dẫn về phòng, WaitForInteract cốc thuốc, uống) → `EndDemo`.

---

## 8. Ending

`EndingResolver` là hàm thuần, có test cho đủ các trường hợp:
```
ResolveOnPrayer(save):   nếu pickedCardIds ⊇ mọi worldCardPickupIds của 5 chương → Secret
ResolveAfterFinal(save, wonFinal):
    !wonFinal                                  → Bad
    wonFinal && không thua trận nào ở Ch1–4    → Good
    wonFinal && thua ≥ 1 trận ở Ch1–4          → Bad_ThaiGhep
EzraBonusStitches(save) = số trận thua ở Ch1–4   (cộng vào ô Tim khi Setup trận Ch5)
```
- Secret kiểm tại tương tác cầu nguyện ở thánh giá ngược (có thể ở bất kỳ chương nào), không cần thắng trận nào.
- Slice chỉ cần code và test resolver. Cảnh ending làm sau Ch5.

---

## 9. Milestone

Ký hiệu: **[Bạn]** việc trong Unity Editor · **[Tôi]** việc code.

**Tiến độ (24/11/2026):** M0 ✅ · M1 ✅ (32 EditMode test) · M2 ✅ về code (1 PlayMode test chơi trọn trận). Còn chờ bạn chơi thử M2 bằng tay.

### M0 – Dựng project (khoảng nửa ngày)
> Thực tế: Claude tạo project bằng Unity CLI với **Unity 6000.6.8f1** (bản duy nhất có trên máy), template URP, và thêm Test Framework 1.8.0.

- [Bạn] Cài Unity 6 LTS, tạo project **3D (URP)**. Unity Hub không cho tạo vào thư mục đã có file, nên tạo project tên `Rejection` ở chỗ khác rồi chép thư mục `docs/` vào, hoặc tạo xong thì chép project vào `D:\Rejection`.
- [Bạn] Kiểm tra Input System (mặc định trong Unity 6) và Test Framework đã có trong Package Manager. Đặt Active Input Handling = Input System.
- [Tôi] `.gitignore` cho Unity, `git init`, tạo thư mục và 4 asmdef.
- **Xong khi:** project mở không lỗi, Test Runner thấy assembly test rỗng.

### M1 – Logic bài chạy bằng test và console
- [Tôi] Toàn bộ `Core/` (Data, Cards, AI, Campaign), asset 10 loại lá Ch1 + deck 20 lá + `MatchRulesData` + OpponentData Lok + kịch bản tutorial, test EditMode, `MatchSimulator`.
- [Bạn] Mở Test Runner → Run All. Chạy menu Simulate, đọc log. Chỉnh số trong asset nếu muốn.
- **Xong khi:** mọi test xanh. Simulator chạy 1000 trận Lok-AI đấu AI-ngẫu-nhiên không lỗi, không treo (mọi trận kết thúc). Log in ra một trận đầy đủ từng vòng đọc hiểu được. Test kịch bản tutorial chạy đúng 6 bước của GDD. Ending resolver có test 4 nhánh.

### M2 – Bàn bài 3D chơi được
- [Tôi] `CardTable/`, `HeartbeatFeedback`, `DebugOverlay`, bootstrap tạm để mở thẳng DreamTable.
- [Bạn] Dựng scene `DreamTable` bằng primitive: bàn (cube), khay 5 ô (quad + collider, gắn `SlotView`), ghế đối diện, Lok (capsule + `OpponentPuppet`), camera ngồi, đèn. Tạo prefab `CardView` (quad mỏng + TextMeshPro tạm ghi tên lá). Kéo tham chiếu vào `CardTableController`.
- **Xong khi:** từ Play mode chơi trọn một trận với Lok bằng chuột: kéo bài vào ô Tay, ô có mạch đập, gõ bàn thì lật, mũi khâu hiện, 3 mũi thì ô khép và trận kết thúc. 4 ô kia phủ vải. Không có số trên màn hình (F1 mới hiện). Tutorial chạy đúng kịch bản, thắng hay thua đều được.
> Thực tế: việc [Bạn] gần như bỏ hết. `CardTableController` tự dựng bàn, khay, ô, lá, đèn nhịp tim và Lok bằng primitive lúc chạy. Menu **Rejection/Build DreamTable Scene (placeholder)** tạo scene, camera, đèn và gắn data. Lá dùng `TextMesh` có sẵn của Unity thay cho TextMeshPro, để khỏi phải import TMP Essentials. Khi có art thật thì thay phần dựng primitive trong `SlotView.Create`, `CardView.Spawn` và `OpponentPuppet.Create`.
> Cách chơi: rê chuột lên lá, kéo vào ô Tay (ô đập như mạch), kéo lá ra khỏi ô để lấy lại. Click khối gỗ bên phải hoặc bấm Space để gõ bàn. F1 bật số/debug. R chơi lại khi trận xong.
> Shortcut còn lại: khi tay quá 5 lá, engine tự đẩy lá yếu nhất xuống đáy deck (chưa có UI để Hans tự chọn). Mỗi trận dùng save mới (M3/M4 sẽ nối với GameManager).

### M3 – Dinh thự khám phá
- [Tôi] `Exploration/`, `FlagGatedObject`, `InteractPromptUI`, `SaveSystem`, `GameManager`, `SceneLoader`.
- [Bạn] Dựng `Mansion` bằng ProBuilder hoặc cube (ProBuilder là package Unity chính thức, chỉ dùng trong Editor, tùy bạn): phòng người chơi, hành lang 5 cửa, phòng khách (thánh giá, tranh = quad), bếp (tủ lạnh, bàn, táo, chai, bộ bài). Gắn các component tương tác, đặt flag và text. Dựng scene `Boot`.
- **Xong khi:** từ Boot vào Mansion, đi khắp 4 khu, 5 cửa kêu khóa, xem tranh/thánh giá ra độc thoại chữ, nhặt lá test thì vào deck. Thoát rồi Continue thì lá vẫn đã nhặt. Bật debug "lost Hand" thì tương tác dùng tay bị từ chối lần đầu.

### M4 – Nối story chương 1
- [Tôi] `Story/` (Dialogue, Cutscene), `ChapterDirector`, `TitleCardUI`, `DialogueUI`, nối swap Mansion ↔ DreamTable, các asset cutscene và thoại Ch1 với chữ placeholder ⚠Q9–Q19.
- [Bạn] Đặt `CutsceneActor` (Desmond capsule, các điểm neo), TriggerZone, cửa phòng Lok, máu (decal/quad đỏ), đôi giày, cốc thuốc. Thay chữ thoại thật nếu có.
- **Xong khi:** New Game chơi liền mạch từ title card đến "Hết demo" không cần debug: tỉnh dậy, Desmond, sáng hôm sau, tìm táo, trận Lok, tỉnh dậy có đồng hồ, cửa mở và đôi giày, bị ép uống thuốc. Có lựa chọn thoại trước và giữa trận. Thoát ở bất kỳ checkpoint nào rồi Continue thì vào lại đúng chỗ. Cả nhánh thắng và thua đều đi hết.

> Trạng thái (25/11/2026): M3 + M4 chạy được, có test PlayMode đi hết chương 1. Dinh thự là greybox dựng lúc chạy (`MansionGreybox`), thoại viết bằng code trong `Chapter1Story.cs` (chưa dùng DialogueData/CutsceneData SO). Chưa có âm thanh, chưa có lồng tiếng.

### M5 – Âm thanh và polish
- [Bạn] Tạo audio bằng ElevenLabs (danh sách SFX trong GDD, giọng Hans và Desmond cho câu quan trọng, tiếng thở Lok), import vào `Audio/`. Gán clip vào DialogueData và các component.
- [Tôi] `AudioManager` + mixer, bước chân theo sàn, ambience bão và gỗ, heartbeat theo Nhịp tim, look PS1 (RenderTexture thấp, rung đỉnh), menu chính / pause / nhật ký lore, cài đặt âm lượng và độ nhạy chuột, build PC.
- **Xong khi:** bản build `.exe` chơi hết slice có đủ âm thanh, không lỗi trong log, ổn định 60 fps trên máy bạn. Người chơi thử chưa đọc GDD hiểu được luật trận Lok mà không cần chữ hướng dẫn.

Ước lượng thô cho solo dev cùng Claude: M1 3–5 ngày, M2 1 tuần, M3 1 tuần, M4 1–2 tuần, M5 1–2 tuần (chưa tính art).

---

## 10. Rủi ro kỹ thuật và chỗ GDD còn mơ hồ

### Rủi ro
| Rủi ro | Mức | Cách giảm |
|---|---|---|
| Tutorial không lời không dạy được luật (người chơi không hiểu mũi khâu, Nhịp tim) | Cao | Cho người thật chơi thử ngay từ M2 bằng primitive. Âm thanh tim/đèn là kênh chính nên phải làm sớm, không để tới M5. |
| Deck chung + lật cùng lúc dễ cảm giác may rủi hoặc AI "ăn gian" | Trung bình | `MatchSimulator` đo tỉ lệ thắng. AI không nhìn bài úp. Seed cố định để tái hiện ván lạ. |
| Font tiếng Việt trong TextMeshPro thiếu dấu (ô vuông) | Trung bình | Dùng font có đủ glyph Việt (Be Vietnam Pro, Noto Sans) với TMP Dynamic font asset, kiểm từ M2. |
| Dựng lại Mansion từ flag sai (cửa đóng lại, vật biến mất sai) | Trung bình | Mọi object có trạng thái đều dùng `FlagGatedObject`. Test M3: thoát và load ở mọi checkpoint. |
| Shader PS1 trên URP Unity 6 (Render Graph) tốn thời gian | Thấp–TB | Bắt đầu bằng mẹo RenderTexture thấp (không cần shader). Shader rung đỉnh làm sau cùng, bỏ được. |
| Kéo thả bài 3D + chuyển chế độ chuột (khóa ở FPS, mở ở bàn bài) | Thấp | Một chỗ duy nhất quản lý cursor lock trong `GameManager`. |
| Scope 5 chương cho solo dev | Cao | Hook cho Lưỡi/Mắt/Chân/Tim chỉ có chỗ trong state machine, không code trước. Chương mới chủ yếu là data. |
| Credit ElevenLabs (khoảng 30.000 ký tự/tháng) | Thấp | Placeholder: im lặng + phụ đề. Lồng tiếng câu quan trọng, chốt kịch bản rồi mới tạo giọng. |
| Chưa có git, mất dữ liệu | Trung bình | Git ở M0. Có thể thêm Git LFS cho audio/art sau. |

### Chỗ GDD còn mơ hồ (đã gom thành câu hỏi ở mục 0)
- Luật: giới hạn lá/vòng (Q1), tay khởi đầu (Q2), mũi khâu từng bên (Q3), điều kiện thắng khi ít ô (Q4), thứ tự giải quyết và hòa (Q5), bài nhiễm tự đánh (Q6), máu (Q7), Đau trên tay đối thủ (Q8).
- Thiết kế còn thiếu: hiệu ứng "khóa ô" của Thuốc có trong bảng loại bài nhưng không có lá nào ở Ch1 (để Ch2+). Có giới hạn số vòng không? (Đề xuất: không, deck trộn lại nên trận luôn kết thúc nhờ Sức.)
- Cốt truyện: nội dung "Vòng lặp mỗi chương" bị mất (Q9), "đấu tiếp" ở bước 10 (Q10), hậu quả thua mâu thuẫn (Q11), thua Tay trong slice (Q12), tutorial bước 5 (Q13), quy tắc số/chữ (Q14), lore (Q15), phòng khám (Q16), ngôn ngữ (Q17), secret (Q18), kịch bản thoại (Q19).

---

# KẾ HOẠCH TOÀN GAME (duyệt 27/11/2026)

### Context
Cốt truyện đã chốt (STORY.md + KICH_BAN.md, bản rà soát 27/11). Game hiện là **slice chương 1 chạy được nhưng còn thô**:
- Dinh thự greybox.
- PS1 mới có render độ phân giải thấp; chưa có dithering, rung đỉnh hay sương đen.
- Nhân vật là khối capsule.
- Chưa có hệ thống dẫn dắt người chơi.
- Nhịp sợ chưa được thiết kế.

Bạn yêu cầu làm theo chuẩn studio: không chỉ "đủ cốt truyện", mà phải **dẫn dắt người chơi, gameplay hấp dẫn, đồ họa đúng ART_STYLE.md**.

Vì vậy kế hoạch làm như studio:
1. Đưa chương 1 lên **chất lượng phát hành** trước (gold slice: mẫu chuẩn cho hình, nhịp, dẫn dắt).
2. Sau đó mới nhân ra chương 2–5 theo đúng chuẩn đó.
3. Mỗi chương qua playtest có số đo.

---

### A. Trụ cột thiết kế (áp cho mọi chương)

### A1. Nhịp sợ (pacing)
Mỗi chương đi theo **đường cong căng thẳng**:

> Yên (khám phá, lore) → Bất an (âm thanh lạ, vật đổi chỗ) → Ngột ngạt (bị theo dõi, lựa chọn đạo đức) → **Đỉnh** (một cú hù lớn hoặc cảnh máu) → Xả (trận bài, rồi tỉnh dậy)

**Ngân sách hù mỗi chương** (ghi thành bảng "scare map" trong `docs/PACING.md`):
- 1 cú hù lớn có dàn dựng.
- 3–5 cú hù nhỏ (bóng, tiếng, vật rơi).
- Không khí liên tục.
- Không có hai cú hù liền nhau dưới 90 giây.
- Trước mỗi cú hù lớn luôn có **5–10 giây im lặng**.

**Leo thang qua các chương:** mỗi chương thêm một mối đe dọa mới.

| Chương | Mối đe dọa mới |
|---|---|
| Ch1 | Ông Đức |
| Ch2 | Lộc còn sống |
| Ch3 | Cái đầu ban đêm |
| Ch4 | Gác xép, bản luyện |
| Ch5 | Bị săn trong màn Diệt Ma Lai |

`Scares` (đã có) đổi thành `ScareDirector`:
- Đọc scare map theo chương.
- Có bộ hẹn giờ tối thiểu giữa các cú hù.
- Chỉ kích khi camera nhìn đúng hướng.

### A2. Dẫn dắt người chơi không cần HUD (diegetic)
- **Ánh sáng dẫn đường:** mỗi phòng một nguồn sáng chính, và nguồn sáng ấy đặt ở chỗ cần đến. Cửa cần mở luôn có vệt sáng hắt ra.
- **Âm thanh dẫn đường:** tiếng hát ru, tiếng gõ, tiếng đồng hồ phát 3D theo vị trí, kéo người chơi về mục tiêu.
- **Gợi ý bằng lời Nhân, ba bậc**, đếm thời gian kẹt trên đường chính:
  - 90 giây: một câu nghĩ mơ hồ.
  - 3 phút: một câu cụ thể hơn.
  - 5 phút: âm thanh dẫn tới tận chỗ.
- **Nhật ký Nhân** (menu pause): một dòng "việc đang nghĩ tới", viết bằng giọng Nhân, kèm tờ Nội quy và lore đã thấy. Không có mũi tên, không có checklist.
- **Đồ tương tác:**
  - Lấp lánh rất nhẹ, chỉ khi ở gần.
  - Dấu chấm giữa màn hình đổi hình khi nhìn trúng vật (đã có prompt).
- **Môi trường kể chuyện:** mỗi phòng có 2–3 chi tiết kể lại chuyện cũ mà không cần chữ (vết kéo, ảnh úp mặt, chén cơm cúng).
- **Mỗi chương có một mục tiêu rõ ngay đầu ngày,** do sự kiện mở ra (ví dụ: RẦM → cửa phòng Lộc). Đường phụ để thưởng lore và lá bài.

### A3. Gameplay hấp dẫn
- **Mỗi chương thêm một cơ chế khám phá và một cơ chế bài mới.** Không chương nào chỉ lặp lại chương trước.

| Chương | Khám phá | Bài |
|---|---|---|
| Ch1 | Tương tác, đọc | Luật gốc |
| Ch2 | Giải mã tiếng gõ | My khai ô, có lá Lời nói dối |
| Ch3 | Hộp nhạc + **đi lén ban đêm** | Flash đánh mù, xếp lại deck |
| Ch4 | Phòng tối, ảnh thật/giả | Đổi chỗ bài, đổi đối thủ giữa trận |
| Ch5 | Rắc tro, nghe đồng hồ, săn Ma Lai | Hai nhịp tim, Hiến, giai đoạn 2 |

- **Hậu quả thấy được trên cơ thể:** thua ô nào thì ban ngày bộ phận đó phá đám (tay giật, lưỡi nói lời My, mắt thấy rương ảo, chân đi lệch). Người chơi cảm thấy cái giá của trận thua.
- **Khám phá có thưởng:** đi đường phụ được lá bài mới (deck 20 → 30), lore và mảnh áo. Khám phá kỹ thì trận dễ hơn.
- **Độ khó trận theo đường cong:** đo bằng `MatchSimulator`. Tỉ lệ thắng mục tiêu của người chơi trung bình:
  - Ch1: ~75%
  - Ch2: ~65%
  - Ch3: ~60%
  - Ch4: ~55%
  - Ch5: ~50%
  Chỉnh bằng tham số `OpponentData` (aggression, noise) và lá đặc biệt.
- **Lựa chọn đạo đức có hệ quả thấy được** trong chương sau: thoại, lá bài, người còn hay mất ở trận cuối.

### A4. Đồ họa đúng ART_STYLE.md
**Pipeline PS1 đầy đủ trên URP**, gom vào một renderer feature + shader dùng chung:
- render 426×240, lọc point;
- màu 15-bit + dithering Bayer 4×4;
- rung đỉnh (vertex snap) trong shader `PS1Lit`;
- sương tuyến tính đen 6–10 m (trắng xám khi bão);
- texture lọc point, 64–256 px, không normal map;
- FOV 60–65, head-bob nhẹ, không motion blur.

**Ánh sáng:**
- Mỗi phòng một nguồn sáng chính, rơi sáng gắt. Bảng màu dinh thự: nâu, xanh rêu, vàng đục. Màu nhấn duy nhất là đỏ sẫm.
- Giấc mơ: một đèn rọi ấm, màu đen, ngà và thép.

**Model 3D:**
- Kiến trúc tiếp tục dựng bằng code / ProBuilder.
- Đồ vật và nhân vật lấy gói **CC0 ngoài** (Quaternius, Kenney, PSX-style asset CC0…). Mình **liệt kê link + license để bạn duyệt** từng gói trước khi tải.
- Bỏ texture gốc, dán texture ElevenLabs.
- Mức chi tiết: đồ vật 100–800 tris, nhân vật ≤1.500.
- Nhân vật **không bao giờ lộ mặt rõ**:
  - Ông Đức: kính lóa.
  - Lộc: mũ trùm.
  - Bản luyện: mắt đen, chỉ đỏ ở khóe miệng.
  - Cái đầu bà Diệp: low-poly kéo ruột.

**Máu me:** dùng decal và texture (vũng, vệt kéo, dấu tay) theo bảng mức độ trong ASSET_PLAN mục 1. Không dùng model nội tạng.

**Lá bài:** tranh khắc sepia, khung chung, chỉ phần máu tô đỏ (`tools/compose_cards.py` đã có). Mỗi lá mới tạo bằng prompt mẫu trong ART_STYLE.

**Hồi tưởng:** post-process ấm và nhòe mép. Riêng H8 dùng màu xám lạnh và nét rõ.

### A5. Âm thanh như studio
- Ambience nhiều lớp theo phòng: gió, gỗ, đồng hồ. Âm thanh 3D theo vị trí.
- **Im lặng có chủ đích** trước cú hù.
- Bước chân thay theo loại sàn. Hơi thở Nhân nhanh dần khi bị săn.
- Mixer có các nhóm: Ambience, SFX, Voice, Music. Ducking khi có thoại.
- Giọng (ElevenLabs) cho câu 🎙 trong KICH_BAN. Nhạc 4–6 bài, chỉ dùng ở menu, trận cuối và ending.
- SFX ngoài thì để bạn duyệt trước.

### A6. Trải nghiệm và tiện ích
- Menu chính, pause, cài đặt:
  - âm lượng từng nhóm;
  - độ nhạy chuột, đảo trục;
  - FOV 60–65;
  - cỡ phụ đề;
  - giảm hình ảnh gây sốc;
  - cảnh báo nhấp nháy.
- Cảnh báo nội dung khi mở game. Checkpoint theo STORY 4e. Không bao giờ mất quá 5 phút chơi.

---

### B. Milestone

### M6 · Gold slice chương 1: chất lượng phát hành
Mục tiêu: chương 1 trông, nghe, nhịp và dẫn dắt **đúng như bản cuối**. Mọi chương sau copy chuẩn này.

1. **Pipeline PS1 đầy đủ** (A4).
   - Mới: `Settings/PS1Feature` (Renderer Feature dither + 15-bit) và shader `Shaders/PS1Lit` (vertex snap, point, fog).
   - `Placeholder.BaseMaterial` và `MansionGreybox.Model` chuyển sang `PS1Lit`.
   - Hiện trạng: `Runtime/Exploration/Ps1Camera.cs` mới chỉ có RenderTexture thấp.
2. **Visual target một phòng (bếp):**
   - model CC0 đã duyệt, texture ElevenLabs, một nguồn sáng, decal máu;
   - chụp so sánh với `refs/mansion_kitchen_mood.jpg`, bạn duyệt rồi mới làm các phòng khác.
3. **Art pass chương 1:** phòng khám, hành lang, phòng khách, bếp, cảnh cửa phòng Lộc (vũng máu, giày); ông Đức và Lộc thành model thật; bàn Mộng có ghế thứ bảy và đôi tay nhỏ dưới khăn.
4. **Dẫn dắt** (A2):
   - `GuidanceDirector`: gợi ý ba bậc theo thời gian kẹt; mục tiêu hiện tại lấy từ flag.
   - Đèn và âm thanh dẫn đường; nhật ký Nhân trong menu pause.
5. **Nhịp sợ:** viết `docs/PACING.md` (scare map chương 1), đổi `Scares` thành `ScareDirector`.
6. **Nội dung chương 1 còn thiếu:**
   - tờ Nội quy để đọc;
   - xé gối ra mảnh áo 1;
   - giọng đàn bà khi ăn táo;
   - H1 tiệm giày (hồi tưởng điều khiển được);
   - nội quy R1 có hậu quả.
7. **Khung nhiều chương** (cần ngay để chương 1 nối sang chương 2):
   - `ChapterDirector` (lớp cơ sở) + lịch ngày–đêm (`[RS#10]`);
   - SaveData v2 có `items`, `fragments`, phase, kèm migrate;
   - `ItemPickup`, `ItemSocket`, `FragmentPickup`, `RuleWatcher`, `FlashbackRunner`;
   - `EndingResolver` theo `fragments` + `ch5.malai_dead` + `ch5.saw_h8`.
8. **Âm thanh:** mixer, bước chân theo sàn, ambience nhiều lớp. Voice design và lồng tiếng cho Nhân và Đức ở các câu 🎙 chương 1.
9. **Menu và tiện ích** (A6).
10. **Playtest có số đo:**
    - Debug log ghi thời gian giữa các mục tiêu, số lần gợi ý bật, tỉ lệ thắng trận.
    - Mục tiêu chương 1: 25–35 phút, không ai kẹt quá 5 phút.

### M7 · Chương 2: Cái Lưỡi (My)
- **Phòng Lộc:** Lộc sống, tay cụt; bảng chữ cào móng tay.
- **Câu đố tiếng gõ:** `SequenceLock`, bảng 5×5 bỏ J (`[RS#04]`). Lộc gõ bằng âm thanh 3D kèm rung ghế.
  - Thắng trận 1: ô trên bảng sáng mờ.
  - Thua trận 1: tay trái gõ chen vào.
- **Lựa chọn cái gối:** giữ phím; tiếng giãy nhỏ dần. Đặt flag `ch2.mercy_loc`.
- **H2.** Mảnh áo 2, 3. Hai lá bài nhặt được.
- **Trận My:**
  - My khai ô sẽ đánh (giọng), có lá Lời nói dối.
  - Giữ ô Lưỡi thì thấy ý định thật.
  - Thua: ban ngày Nhân nói lời My.
- **Đúng chuẩn M6:** scare map, gợi ý ba bậc, art pass, câu 🎙.

### M8 · Chương 3: Con Mắt (Thiện) + đi lén ban đêm
- **Phòng My:** câu đố hộp nhạc (`ItemSocket`) + bước suy luận trục gai theo nhịp đồng dao (`[RS#18]`).
- **Giấy nhắn Vy.** Nội quy thêm dòng 7 bằng chữ trẻ con. H3. Lựa chọn cuộn phim.
- **Đi lén:**
  - Chế độ đêm, chỉ có đèn dầu.
  - Cái đầu bà Diệp tuần theo waypoint, nghe được tiếng bước chạy, thấy được trong tầm nhìn (raycast).
  - Có chỗ trốn. Nhân nín thở bằng cách giữ phím; giữ lâu thì tim đập to.
  - Bị bắt thì chạy cảnh hù rồi quay về checkpoint.
- **Trận Thiện:** lá Chụp (đánh mù), xếp lại deck. Thua ô Mắt thì thấy rương ảo.

### M9 · Chương 4: Đôi Chân
- **Phòng tối:** ảnh thật và ảnh giả (bóng đổ, giờ trên đồng hồ treo). Hai bộ ảnh (`[RS#01]`). H5 nhìn qua ống ngắm.
- **Phòng Vy trống.**
- **Gác xép:** điện thờ, xác không đầu, Sách Khâu, mảnh áo 5. Lựa chọn khai Vy.
- **Đêm lén 2:** mảnh áo 6.
- **Trận 4:**
  - Đổi chỗ bài.
  - Tắt đèn, đổi sang bản luyện, giữ nguyên bàn.
  - H6 trong rương.
  - Lá Ký ức: Nhân kèm âm thanh.

### M10 · Chương 5: Trái Tim + 4 ending
- **Rắc tro** + nghe tiếng đồng hồ tìm tường giả. Phòng Ân, H7.
- **Màn Diệt Ma Lai** (đi lén, bị săn).
- **H8** (dòng chữ "Bạn đang nhớ", cho chống lại 2 lần, cảnh cháo).
- **Trận cuối:** hai giai đoạn, Hiến, ghế thứ bảy.
- **Ending:**
  - E1 Sống Sót, E2 Thải Ghép, E3 Mượn Xác.
  - E4: sám hối, nắp rương, H9, bung chỉ ở mức biểu tượng.
  - Credits theo lựa chọn.
- **Test mọi tổ hợp nhánh** (`[RS#09]`): luôn gom đủ 7 mảnh trước trận cuối.

### M11 · Hoàn thiện và phát hành
- Storyboard intro, H6, H8, E4 trước khi lồng tiếng (`[RS#20]`). Lồng tiếng đủ câu 🎙. Nhạc.
- QA toàn game:
  - chơi hết 4 ending trên exe;
  - 60 fps;
  - log không có Exception.
- Đổi `productName` thành Rejection, có migrate save. Build bản phát hành.

---

### C. Quy trình mỗi chương (giống studio)
1. **Blockout:** phòng bằng khối hộp, chơi được hết luồng. Viết scare map và đường dẫn dắt.
2. **Playtest blockout** (bạn chơi). Chỉnh nhịp.
3. **Art pass:** model CC0 đã duyệt + texture ElevenLabs + ánh sáng + decal.
4. **Audio pass:** ambience, SFX đã duyệt, giọng 🎙.
5. **Polish:** scare timing, gợi ý, cân bằng trận bằng simulator.
6. **Kiểm tra:**
   - EditMode và PlayMode xanh; mỗi chương có test đi hết cả nhánh thắng và thua.
   - Ảnh chụp `REJECTION_SCREENSHOT` so với ART_STYLE.
   - Exe chạy qua `shot.ps1`, Player.log sạch.
   - Bạn duyệt. Chỉ commit khi bạn bảo.

### D. File chính
- **Sửa:**
  - `Runtime/Exploration/{Chapter1Director, Scares, Ps1Camera, MansionGreybox, Readable}.cs`
  - `Runtime/Game/{GameManager, Chapter1Story}.cs`
  - `Runtime/Placeholder.cs`
  - `Core/Campaign/{SaveData, SaveSystem, CampaignRules}.cs`
  - `Core/Cards/{MatchEngine, MatchModel}.cs`, `Core/AI/OpponentBrains.cs`
  - `Core/Data/Chapter1Content.cs` (thành `ChapterContent`)
  - `Editor/MatchSimulator.cs` (đo tỉ lệ thắng theo chương)
- **Mới:**
  - Shader và renderer: `Shaders/PS1Lit.shader`, `PS1Feature`
  - Điều phối: `ChapterDirector`, `ScareDirector`, `GuidanceDirector`, `EndingDirector`
  - Vật phẩm và câu đố: `ItemPickup`, `ItemSocket`, `FragmentPickup`, `SequenceLock`
  - Luật và đêm: `RuleWatcher`, `NightPatrol`, `HideSpot`
  - Hồi tưởng: `FlashbackRunner`
  - Âm thanh và menu: `AudioManager`, `PauseMenu`, `Journal`
  - Tài liệu: `docs/PACING.md`
- **Dùng lại:**
  - `Readable` (Nội quy, Sách Khâu, thư, giấy nhắn)
  - `FlagGatedObject`, `Door`
  - `GameUI` (`Line`, `Choose`, `Flash`, `Fade`, `TitleCard`)
  - `MansionArt` + `MansionArtBuilder`
  - `tools/process_mansion_textures.py`, `tools/compose_cards.py`
  - `shot.ps1`

### E. Ước lượng (solo + Claude)
| Milestone | Thời gian |
|---|---|
| M6 (nặng nhất, vì đặt chuẩn) | 3–4 tuần |
| M7 | 2 tuần |
| M8 | 3 tuần |
| M9 | 2–3 tuần |
| M10 | 3 tuần |
| M11 | 2 tuần |
| **Tổng** | **~4 tháng**, game dài khoảng 4–5 giờ |

Credit ElevenLabs khoảng 30k mỗi chương. Có thể cần nâng gói khi lồng tiếng đủ.

Sau khi bạn duyệt: chép kế hoạch này vào `docs/PLAN.md` (mục "Kế hoạch toàn game"), rồi bắt đầu M6 từ **pipeline PS1 + visual target bếp**. Mình sẽ gửi danh sách gói model CC0 để bạn duyệt trước khi tải.


## Âm thanh & lồng tiếng chương 1 (27/11/2026)
- **Ngôn ngữ lồng tiếng: Quan Thoại**, phụ đề tiếng Việt. Tên: Nhân = 阿仁, Lộc = 阿禄, ông Đức = 董医生.
- 85 câu (`Assets/_Project/Audio/Voice/ch1/manifest.tsv`: id, câu phụ đề, người nói, prompt). `VoiceBankBuilder` gom thành `Resources/VoiceBank.asset`; `GameUI.Line/Say/Choose` tự tra giọng theo chính câu phụ đề (bỏ thẻ, bỏ phần `(...)`). Sửa câu thoại thì phải sửa cột 2 manifest và tạo lại clip, không thì câu đó im.
- Không lồng: tiếng động trong ngoặc, lời dẫn (thắng/thua trận, Lộc im lặng), Nội quy, Sách Khâu, ending.
- SFX ElevenLabs mới: bàn bài (tim, gõ, lật, khâu, rút), nền giấc mơ, cắn táo, xé gối, nuốt thuốc, mở tủ lạnh, lật giấy, đồng hồ, mưa cửa sổ (3D), nền tiệm giày, đèn nổ (cú tắt đèn tầng 2), nhạc menu.

> **28/11/2026:** luồng chương 1 đã viết lại theo Cốt truyện V4.1, xem `docs/V4_1_CHUONG1_CHENH_LECH.md`. Các mục cũ nói về ăn táo, uống thuốc, khâu cổ tay ở trên đã lỗi thời.

> Scare map và quy tắc giãn cách: `docs/PACING.md`.
