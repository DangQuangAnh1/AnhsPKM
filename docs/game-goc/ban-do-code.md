# Bản đồ package của code gốc

Nguồn: `$VQSV_GOC_SRC/main/vqsv` (dịch ngược từ `vqsv-liet-hoa-rebuild.jar`) và `$VQSV_GOC_SRC/offline/vqsv` (từ `vqsv-offline.jar`)
Độ chắc: chắc với số file và số dòng (đếm bằng lệnh). Cột "làm gì" viết theo tên class và phần đầu vài class chính, chưa đọc hết từng file.

## Tổng

- `main/`: 524 file `.java`, 141.718 dòng (bản dịch ngược Vineflower, số dòng tính cả import).
- `offline/`: 2 file, 102 dòng: `vqsv.state.GameplayState` (77) và `vqsv.state.DesktopCloudSaveState` (25). Đây là bản vá đè lên 2 class cùng tên trong jar chính để chạy không cần mạng.
- Riêng `vqsv.game` có 176 file, 84.605 dòng, tức khoảng 60% toàn bộ code.
- Ngoài code, jar chứa 770 file dữ liệu ở `vqsv/data/unified/` (TSV/CSV/JSON/PNG) và ảnh ở `vqsv/status/`. Đây là nguồn dữ liệu thứ hai, bên cạnh `$VQSV_GOC/app/modules/*/decoded`.

Lệnh đếm:
```
cd $VQSV_GOC_SRC/main/vqsv
for d in $(find . -type d | sort); do n=$(find $d -maxdepth 1 -name '*.java' | wc -l); [ $n -gt 0 ] && echo "$d $n $(cat $d/*.java | wc -l)"; done
```

## Bảng package

Cột cuối:
- **dùng lại**: chuyển logic sang C# (Core, Security hoặc Presentation).
- **bỏ**: theo CLAUDE.md quy tắc 2 (PvP, đăng nhập, cloud save, cần mạng).
- **chỉ tham khảo**: đọc để biết bản gốc làm gì, không chuyển nguyên.

| Package | Làm gì | Class chính | File, dòng | Xử lý |
|---|---|---|---|---|
| `vqsv` (gốc) | Điểm vào. `Main` gọi `ClientIntegrityGuard.verifyOrThrow()` rồi dựng `GameApp`. `Main320x240` là main của jar crop | `Main`, `Main320x240` | 2, 68 | chỉ tham khảo (bỏ bước kiểm integrity) |
| `vqsv.core` | Cấu hình, vòng đời app, giao diện màn hình | `GameApp`, `GameConfig`, `Screen` | 3, 162 | chỉ tham khảo (Unity thay) |
| `vqsv.runtime` | Khung vẽ Swing, vòng lặp khung hình | `GamePanel` | 1, 266 | chỉ tham khảo (Unity thay) |
| `vqsv.state` | Máy trạng thái màn hình: khởi động, intro, gameplay | `GameStateMachine`, `BootFlowState`, `IntroCutsceneState`, `GameplayState` | 8, 2.294 | dùng lại `BootFlowState`, `IntroCutsceneState`, `GameplayState` (lấy bản vá ở `offline/`). **Bỏ** `PvpLobbyState` (1.210) và `DesktopCloudSaveState` (234) |
| `vqsv.input` | Ảnh chụp phím mỗi khung hình | `InputSnapshot`, `InputState` | 2, 269 | dùng lại (ánh xạ sang input Unity) |
| `vqsv.audio` | Phát nhạc `.mid` | `VqsvMusicPlayer` | 1, 77 | chỉ tham khảo |
| `vqsv.resource` | Đường dẫn tài nguyên, đọc nhị phân, nạp ảnh | `AssetPaths`, `BinaryReader`, `BinaryTables`, `ImageLoader` | 9, 651 | dùng lại cho Importer (`BinaryReader`, `BinaryTables`) |
| `vqsv.text` | Bảng chữ, giải mã chuỗi | `VqsvText`, `VqsvTextCodec` | 2, 511 | dùng lại |
| `vqsv.source` | Cầu nối với logic J2ME gốc: tạo pet, RNG gốc | `PetSourceAdapter`, `VqsvSourceRandom` | 2, 243 | dùng lại (RNG phải trùng từng bước) |
| `vqsv.source.model` | Bọc RNG gốc cho trận đấu | `SourceBattleRandomAdapter` | 1, 19 | dùng lại |
| `vqsv.battle` | Luồng trận: chọn lệnh, thứ tự, thực hiện, kết quả | `BattleActionEngine`, `BattleFlowEngine`, `BattleOutcomeEngine`, `BattleSelectionEngine`, `BattleRequest` | 7, 2.228 | dùng lại |
| `vqsv.battle.model` | Đơn vị trận, tính sát thương, hiệu ứng kỹ năng | `BattleUnit` (2.082), `VqsvBattleEffectLogic`, `UnifiedSkillMechanics`, `BattleDamageResult` | 17, 4.493 | dùng lại |
| `vqsv.battle.data` | Bảng dữ liệu trận: loài, kỹ năng, buff/debuff, vật phẩm, học chiêu | `VqsvBattleTables`, `BattleSpeciesRow`, `UnifiedSkillCatalog`, `UnifiedSkillLearnsetCatalog`, `V4PetStatProfileCatalog` | 23, 3.080 | dùng lại |
| `vqsv.battle.trait` | Đặc tính pet trong trận: đăng ký, móc sự kiện, chỉ số vĩnh viễn | `PetTraitMechanicRegistry`, `PetTraitLifecycleDispatcher`, `PetTraitBattleState`, `PetSpeciesTraitMechanics` | 21, 3.353 | dùng lại |
| `vqsv.battle.ai` | AI đối thủ bản 1: hồ sơ, quyết định, bảng theo trận | `BattleAiDecisionEngine`, `BattleAiEncounterCatalog` (931), `BattleAiCatalog` | 7, 1.453 | dùng lại |
| `vqsv.battle.ai.v2` | AI bản 2: chấm điểm tiện ích, lập kế hoạch lượt đôi, bộ chọn v1/v2 | `BattleAiUtilityEvaluator` (1.026), `BattleAiJointRoundPlanner`, `BattleAiV2RuntimeSelector`, `BattleAiPilotPolicyCatalog` | 21, 3.875 | dùng lại phần quyết định. `BattleAiCampaignTelemetry`, `BattleAiShadowPlanner`, `BattleAiCanaryDecisionAdapter` chỉ tham khảo (đo đạc, chạy song song) |
| `vqsv.battle.ui` | Trạng thái vẽ của màn trận, hoạt ảnh kỹ năng | `VqsvBattleRenderState`, `VqsvBattlePetStateView`, `RainbowSkillAnimationCatalog` | 21, 1.997 | dùng lại (Presentation) |
| `vqsv.status` | Trạng thái bất lợi/có lợi: danh mục, vòng đời, hạn chế lệnh | `StatusLifecycle`, `UnifiedStatusCatalog`, `LietHoaDebuffMechanics`, `RainbowCharmCorrosionMechanics` | 13, 1.817 | dùng lại |
| `vqsv.pet` | Trạng thái một pet, phẩm chất | `PetState`, `PetQuality` | 2, 93 | dùng lại |
| `vqsv.pet.data` | Danh mục loài, phân loại, đặc tính, đột biến, boss riêng | `UnifiedPetCatalog`, `UnifiedV4PetCatalog`, `PetTraitCatalog`, `PetTraitRoller`, `PetTaxonomyCatalog` | 19, 2.231 | dùng lại |
| `vqsv.progression` | Tiến hóa, huy hiệu, trứng, sưu tập, cưỡi, đấu lại theo vùng | `UnifiedEvolutionCatalog`, `EvolutionProgression`, `BadgeProgression`, `EggProgression`, `PetCollectionProgression` | 10, 1.414 | dùng lại |
| `vqsv.inventory` | Túi đồ, tiền, trang bị, nguyên liệu, thưởng đặc biệt | `BagInventoryEngine`, `CurrencyEngine`, `MaterialInventoryEngine`, `UnifiedItemInventoryGateway` | 11, 640 | dùng lại |
| `vqsv.data` | Danh mục vật phẩm và huy hiệu hợp nhất | `UnifiedItemCatalog`, `UnifiedBadgeCatalog`, `ItemDefinition` | 6, 666 | dùng lại |
| `vqsv.gameplay` | Dịch vụ ngoài trận: quản lý pet, trứng, nâng phẩm chất, cửa hàng, thưởng sau trận NPC | `PetManagementService`, `PortableShopService`, `EggService`, `PetQualityUpgradeService`, `NpcBattleRewardService` | 16, 3.349 | dùng lại. `WorldRealtimeClock` đọc giờ thật: Core phải nhận giờ qua tham số |
| `vqsv.quest` | Nhiệm vụ nhánh, dấu nhiệm vụ | `QuestEngine`, `SourceTaskOfferCatalog` | 4, 367 | dùng lại |
| `vqsv.charm` | Bùa Cầu Vồng: danh mục, trạng thái, hiệu lực trong trận | `RainbowCharmService`, `RainbowCharmCatalog`, `RainbowCharmBattleState` | 4, 896 | dùng lại |
| `vqsv.fashion` | Thời trang: kho đồ, kinh tế, quay thưởng | `FashionAcquisitionService`, `FashionEconomyCatalog`, `WardrobeState` | 10, 1.555 | dùng lại |
| `vqsv.battlepass` | Battle pass: cấp, nhiệm vụ, phần thưởng | `BattlePassEngine`, `BattlePassState`, `BattlePassCatalog` | 6, 552 | dùng lại (chạy offline, không cần mạng) |
| `vqsv.world` | Bản đồ thế giới: di chuyển, chuyển phòng, gặp pet, sự kiện, danh mục phòng theo vùng | `WorldEngine`, `WorldRoomCatalog` (944), `WorldEncounterEngine`, `WorldEventEngine`, `UnifiedWorldAcquisitionCatalog`, các `*RoomCatalog` | 47, 7.544 | dùng lại |
| `vqsv.world.event` | Cờ trạng thái sự kiện | `VqsvEventState` | 1, 80 | dùng lại |
| `vqsv.render` | Vẽ bản đồ, ô gạch, sprite, hoạt ảnh, font bitmap | `SpriteAnimator`, `SpriteData`, `RainbowSpriteDataLoader`, `MapRenderer`, `BitmapFont` | 23, 2.949 | dùng lại cách đọc định dạng (`SpriteData`, `TileSet`, `GameMap`) cho Importer; phần vẽ Unity làm lại |
| `vqsv.render.effect` | Hiệu ứng toàn màn hình (rung, chớp, mờ) | `ScreenEffect` | 1, 552 | dùng lại (Presentation) |
| `vqsv.ui.layout` | Tọa độ bố cục UI, thanh cuộn | `VqsvUiLayout`, `UiScrollbarMath` | 2, 563 | dùng lại (Presentation) |
| `vqsv.ui.text` | Hộp thoại, chữ có thẻ, font UI | `TextBox`, `TextBoxRenderer`, `UiFont`, `TaggedText` | 4, 1.132 | dùng lại (Presentation) |
| `vqsv.cutscene` | Vẽ cảnh chữ | `TextCutsceneRenderer` | 1, 279 | dùng lại (Presentation) |
| `vqsv.game` | Cốt truyện từng vùng, runtime trận và bản đồ, các panel menu. Xem đoạn dưới | `VqsvGameRuntime` (5.486), `VqsvBattleRuntime` (9.629), `VqsvPanelRuntime` (10.508), `VqsvDoubleBattleRuntime`, `VqsvBattleRenderer`, `VqsvFreeWorldRuntime` | 176, 84.605 | dùng lại phần lớn. **Bỏ** `DesktopCloudSaveClient` (336), `DesktopCloudSaveSession` (166), `PvpBattleThenResumeWorldRuntime` (54). `GiftCodeCatalog`, `GiftCodeService` (753): bỏ theo quy tắc 10. `VqsvSaveRuntime`, `VqsvSavePromptBlocking`, `VqsvRoom1Group1SavePromptWrapper`: chỉ tham khảo (bỏ menu lưu tay) |
| `vqsv.save` | Định dạng save: mã hóa phong bì, codec properties, ảnh chụp phiên, di trú bản cũ | `SavePropertiesCodec` (1.280), `SaveSnapshot`, `SaveSessionSnapshotMapper`, `SaveEnvelopeCodec` | 7, 3.220 | **chỉ tham khảo**: xem save chứa trường nào; định dạng và mã hóa ta tự làm ở `Assets/Game/Security` |
| `vqsv.integrity` | Kiểm tính toàn vẹn client khi khởi động; định nghĩa pet khởi đầu chính thức | `ClientIntegrityGuard`, `OfficialStarterPetDefinition` | 2, 133 | **chỉ tham khảo**. `ClientIntegrityGuard` bỏ. Riêng `OfficialStarterPetDefinition` là luật chơi, cần lấy (xem dưới) |
| `vqsv.pvp` | Đấu mạng: giao thức, transport, phiên đấu, kiểm đội hình | `PvpMatchSession`, `DesktopPvpTransport`, `PvpBattleModel`, `PvpJson` | 10, 1.843 | **bỏ** (quy tắc 2) |
| `vqsv.session` | Phiên đăng nhập, mạng | `GameSession` | 1, 199 | **bỏ** (quy tắc 2) |
| `offline/vqsv.state` | Bản vá chạy không mạng | `GameplayState`, `DesktopCloudSaveState` | 2, 102 | `GameplayState` lấy bản này làm chuẩn thay cho bản trong `main/`. `DesktopCloudSaveState` **bỏ** |

Dữ liệu kèm jar (`vqsv/data/unified/`, 770 file), đếm theo thư mục con: `rainbow-pets` 339, `vqsv4-pets` 152, `pet-quality-upgrade` 52, `items` 50, `fashion` 40, `badges` 33, `pet-growth` 18, `skills` 15, `giftcodes` 14, `battle-ai` 10, `liet-hoa-mutations` 9, `pet-traits` 6, `pvp-assets` 6, `evolutions` 5, `custom-bosses` 4, `pet-trait-mechanics` 4, `world-acquisition` 4, `v4-pet-growth` 3, `battle-formats` 2, `vqsv4-eggs` 2, `custom-cutscenes` 1, `custom-titles` 1. Importer cần đọc cả chỗ này, trừ `giftcodes` và `pvp-assets`.

Pet khởi đầu (`vqsv.integrity.OfficialStarterPetDefinition.config`, gọi từ `vqsv.game.VqsvSourceStoryState`): slot 0, speciesId 68, level 7, quality 2, nature 2, skillA 40, skillB 45, tạo qua `PetSourceAdapter.create`.

## vqsv.game: cốt truyện viết tay, không có trình thông dịch opcode

Cốt truyện **không** chạy bằng cách thông dịch file sự kiện `modules/event/scene_N.mid`. Mỗi vùng hoặc chương có một cặp class viết tay:

- `<Vùng>Runtime`: luồng sự kiện viết thẳng bằng Java (trận với NPC, chặn đường, cho pet...). Ví dụ `BlcC1Runtime` gọi `new TrainerBattle(7, 6, 5, BlcC1StoryData.METERLU_CHALLENGE, VqsvBattleEventDescriptor.SCENE7_ROOM6_GROUP5_METERLU, 12, 1)`.
- `<Vùng>StoryData`: hằng số thoại và tham số của vùng đó.
- Các vùng: `Blc`, `HacThach`, `NguyenMoc`, `NiemTho`, `Phoenix`, `Sc8`, `Xht`, `BichThuy`, `TanNguyetLongMa`, `T42To48Epilogue`, cùng các `Scene0/1/2...Script` cho phần mở đầu. Đếm theo tiền tố vùng: 80 file, 33.365 dòng (37 file `*Runtime`).
- Phòng thuộc vùng nằm trong `vqsv.world.*RoomCatalog` (ví dụ `BlcC1RoomCatalog`), NPC thường khai báo bằng mảng `VqsvSourceNpcDispatchFlow.ordinary(x, y, tên, thoại)`.

Bằng chứng:
- `AssetPaths.eventOriginalMid`, `eventDecoded`, `eventDecodedMidJson` có khai báo nhưng **không có chỗ nào gọi** (`grep -rn "eventDecoded\|eventOriginalMid\|eventDecodedMidJson"` chỉ ra dòng khai báo).
- Không có `switch` theo opcode trong `vqsv.game`. Các class mang tên opcode (`Opcode34Counter`, `Op10PlayerTimedAction`, `Op13FreeWorldTrigger`, `P7ActorAnimation`) là từng lệnh riêng lẻ, viết lại thành một đối tượng `Blocking` có `tick(Scene)`. Tên chỉ cho biết nó tương ứng với opcode nào của bản J2ME.
- Các khối dùng chung: `Event`, `ActionSet`, `Blocking`, `Delay`, `Move`, `Path`, `CameraPan`, `ChoiceBox`, `TimedAction`, `VqsvSceneScriptSupport`, `VqsvSceneLoaders`.

Hệ quả cho bản làm lại: chuyển cốt truyện là chuyển từng `*Runtime` và `*StoryData` theo vùng sang C#. JSON trong `modules/event/decoded` chỉ dùng để đối chiếu thoại và thứ tự lệnh, game gốc không chạy nó.

Chưa chắc: chưa đọc hết 37 file `*Runtime` để xác nhận không vùng nào tự đọc file sự kiện theo đường khác `AssetPaths`. Lệnh grep `"scene_"`, `worldEvt`, `event/` trong `vqsv.game` không ra kết quả nào, nên khả năng có là thấp.
