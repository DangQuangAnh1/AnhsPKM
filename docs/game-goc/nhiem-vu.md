# Nhiệm vụ chính, nhiệm vụ phụ, huy hiệu

Nguồn: `$VQSV_GOC/app/modules/script/decoded/data__script__{mTask,bTask,bqTask,db,chs}.mid.json` | jar `vqsv/data/unified/badges/unified-badge-v{1..4}/` | `vqsv.game.VqsvPanelRuntime.loadMainTasks/loadBranchTasks/taskRowsForRender/taskProgressText`, `vqsv.quest.QuestEngine`, `vqsv.quest.SourceTaskOfferCatalog`, `vqsv.game.VqsvBranchQuestRuntime`, `vqsv.progression.BadgeProgression`, `vqsv.data.UnifiedBadgeCatalog`, `vqsv.battle.data.BadgeRow` | không chụp ảnh
Độ chắc: chắc với số lượng (đếm bằng lệnh, đối chiếu chéo nhiều nguồn).

## Tóm tắt: con số cũ "49 chính, 30 phụ, 8 huy hiệu"

| Loại | Số | Nguồn | Kết luận |
|---|---|---|---|
| Nhiệm vụ chính | **49** | `mTask` có 98 dòng = 49 tên + 49 mô tả. Code chia đôi: `loadMainTasks().size() / 2`. Lệnh op45 trong sự kiện đặt tiến độ về đủ 49 giá trị 0..48 | **xác nhận** |
| Nhiệm vụ phụ | **30** | `bTask` có 60 dòng = 30 tên + 30 mô tả. `bqTask` có 30 + 30 bộ ba. op43 và op44 mỗi lệnh có đủ 30 id 0..29. `SourceTaskOfferCatalog` có 30 khóa 0..29 | **xác nhận** |
| Huy hiệu (Chương) gốc | **8** | `db.mid` nhóm 2 có 8 dòng (id 0..7), tên ở `chs` dòng 187..194. Thoại gốc: "Trên thế giới có 8 huy hiệu" | **xác nhận** cho bản J2ME |
| Huy hiệu trong bản rebuild | **17** | `BadgeProgression.BADGE_COUNT = 17` = 8 gốc + 9 huy hiệu "unified" (id 8..16, `unified-badge-v4/catalog.tsv`) | con số cũ thiếu 9 huy hiệu thêm |

Lưu ý: "Huy hiệu" còn là tên một **loại tiền** (op31 với s1=1, `CurrencyEngine.CurrencyKind.BADGES`, ví dụ "Đạt được: 5 Huy hiệu"). Loại tiền này không liên quan đến 17 huy hiệu Chương.

Lệnh đếm:
```
python -I -c "import json,sys;sys.stdout.reconfigure(encoding='utf-8');d=json.load(open(sys.argv[1],encoding='utf-8'));print(len(d['rows']),set(len(r) for r in d['rows']))" "$VQSV_GOC/app/modules/script/decoded/data__script__mTask.mid.json"   # 98 {1}
# bTask: 60 {1};  bqTask: first 30, second 30, mỗi phần tử 3 số;  db.mid: groups[2] 8 dòng × 7 short
unzip -l "$VQSV_GOC/app/vqsv-liet-hoa-rebuild.jar" | grep "unified/badges/.*catalog.tsv"                   # v1..v4
unzip -p "$VQSV_GOC/app/vqsv-liet-hoa-rebuild.jar" vqsv/data/unified/badges/unified-badge-v4/catalog.tsv | wc -l   # 10 = header + 9
```

## Nhiệm vụ chính (`mTask`)

**Dữ liệu**: `data__script__mTask.mid.json`, `format: string_matrix`, `rows[98]`, mỗi dòng 1 chuỗi.
- `rows[i]`, với i từ 0 đến 48: **tên** nhiệm vụ i.
- `rows[i + 49]`: **mô tả**, có thẻ màu `#0`, `#1`, `#2`.
- Không có trường điều kiện hay phần thưởng: điều kiện và phần thưởng nằm trong sự kiện.

Ví dụ:
- 0: "Vòng loại sơ khảo" / 49: "Đến #2[Dường nhỏ phía Đông]#0 bắt Thỏ Di Lặc Bunny giao cho Trưởng thôn."
- 48: "Huấn luyện sư xuất sắc" / 97: "Tập hợp đủ tất cả các sủng vật sau đó tìm sứ giả liên minh đạt được Hoàng Kim Chương."

**Trạng thái**: chỉ có một số nguyên `session.story.mainTaskProgress`, là chỉ số nhiệm vụ chính đang làm.
- Đặt bằng op45 `[k] + text`: `Scene.sourceSetMainTaskProgress(k)` gán `progress = max(0, k)`, rồi hiện taskTip với text. Mỗi giá trị 0..47 xuất hiện 1 hoặc 2 lần trong sự kiện, 48 xuất hiện 1 lần.
- Các `*Runtime` cũng gọi thẳng, ví dụ `BlcC1Runtime` `sourceSetMainTaskProgress(34, …)`, `T42To48EpilogueRuntime` `(48, …)`.
- Một số luật đọc tiến độ, ví dụ `VqsvPanelRuntime`: `mainTaskProgress < 5` thì chặn quản lý bùa trong túi.

**Hiển thị** (`VqsvPanelRuntime.taskRowsForRender`, tab 0), mã giả:
```
N = rows.size / 2                        // 49
hien = min(N, max(1, progress + 1))
for i in 0..hien-1:
    dong(i+1, ten=rows[i], mota=rows[i+N], xong = i < progress)
```

**Phần trăm** (`taskProgressText`, tab 0): `v = progress*1000/49` (chia nguyên).
- Cờ `sourcePremiumUiPercent` bật: chuỗi `v/10 + "." + v%10 + "%"`.
- Cờ tắt: chuỗi `v/50 + "." + d + "%"`, với `d = v%10`, nếu d = 0 thì lấy d = 1.

Cờ `sourcePremiumUiPercent` chỉ được khai báo (`VqsvGameRuntime` dòng 319) và đọc, không có chỗ nào gán true, nên luôn chạy công thức thứ hai. **Chưa chắc** công thức này có chủ ý không: với progress=49 nó cho ra "20.1%".

## Nhiệm vụ phụ (`bTask`, `bqTask`)

**Dữ liệu**:
- `data__script__bTask.mid.json`, `string_matrix`, `rows[60]`: `rows[id]` (0..29) là tên, `rows[id+30]` là mô tả.
  Ví dụ: 0 "Bắt sủng vật 1" / 30 "Đến [Đường nhỏ phía Đông] bắt Khốc Tị Mộc Linh giao cho Dodo tại [Phượng Chi Thủ Hộ Hương]."; 29 "Long kỵ sĩ" / 59 "Cho Kay 20 chocolate."
- `data__script__bqTask.mid.json`, `two_byte_matrices`, `first[30]`, `second[30]`, mỗi phần tử là `[scene, room, group]`:
  - `first[id]` = **nhóm mời nhận** nhiệm vụ id. Nhóm này mở đầu bằng op43 `[id, …]` và chứa op49 (hộp Tiếp nhận/Từ chối).
  - `second[id]` = **nhóm trả** nhiệm vụ. Nhóm này mở đầu bằng op44 `[id, …]` và chứa phần thưởng thật (op17, op18, op19, op31, op36), thường kèm op20 `[1, cờ]` để thu lại vật phẩm nhiệm vụ.
  - Đối chiếu bằng script: `first` khớp nhóm có op43 cùng id **30/30**, `second` khớp nhóm có op44 cùng id **30/30**.
  - Ví dụ: id 0 → first `[1,0,7]` (Dodo mời), second `[1,0,8]` (Dodo nhận Mộc Linh, op17 `[0,1,3]`).
- Code không đọc `bqTask` từ file. Các bộ ba được viết cứng trong `QuestEngine` (chú thích "bqTask aq[0]=[1,0,8]", "ap[1]=[1,0,9]") và trong các hàm `VqsvBranchQuestRuntime.append*Markers`.

**Một bản ghi nhiệm vụ phụ ghép từ các nguồn**:

| Trường | Lấy từ |
|---|---|
| id | 0..29 |
| tên, mô tả | `bTask.rows[id]`, `rows[id+30]` |
| nơi mời: scene, room, actor NPC | op43 s2, s3, s4 (nhóm `bqTask.first[id]`) |
| điều kiện để được mời | op43 s5..s7 = khóa sự kiện, s8 = loại (đoán, xem `lenh-su-kien.md`) |
| phần thưởng hiển thị lúc mời | op49 s0 (loại), s1 (id), str0 "xN" |
| nơi trả | op44 s2, s3, s4 (nhóm `bqTask.second[id]`) |
| mục tiêu | op44 s8 = loại (0 = có pet: s9 = loại sổ, s10 = loài; 3 = có vật phẩm: s9 = id, s10 = số lượng; 1, 2, 4, 6 chưa rõ), kèm khóa sự kiện s5..s7 |
| phần thưởng thật | các lệnh thưởng trong nhóm trả. Bản rebuild viết cứng ở `SourceTaskOfferCatalog.OFFERS` |
| vật phẩm nhiệm vụ đi kèm | op20 (cờ thế giới); `Offer.grantedWorldFlag`, `grantedQuestTokenLabel` (chỉ id 13: cờ 0 "Nguồn cung cấp vật tư") |

**Trạng thái** (`vqsv.quest.QuestEngine`, danh sách `BranchTask{taskId, status}` trong `session.story.branchTasks`):
```
status(id)            = status của phần tử có taskId == id, không có thì -1
unlockOrUpdate(id, s) = có rồi thì gán status = s (UPDATED), chưa có thì thêm vào cuối (ADDED)
complete(id)          = có rồi thì status = 3 (COMPLETED_EXISTING), chưa có thì thêm {id, 3} (COMPLETED_ADDED)
nhận nhiệm vụ (op49 chọn Tiếp nhận) = VqsvBranchQuestRuntime.accept(id) = unlockOrUpdate(id, 1)
    trường hợp riêng: id 6 (Ấp trứng) gọi thêm NiemThoEggQuestProgress.onAccepted khi status cũ khác 1
```
Các giá trị: -1 = chưa có, 1 = đang làm, 3 = xong. Không thấy giá trị 0 hay 2 được gán.

**Dấu trên đầu NPC** (`QuestMarker(actorId, animation)`): 7 = có nhiệm vụ để nhận ("!"), 1 = đủ điều kiện trả, 15 = đang làm nhưng chưa đủ. Bản rebuild tính lại các dấu này mỗi khi vào phòng (`refreshBqTaskMarkers`), viết tay theo từng vùng.

**Hiển thị** (tab 1): liệt kê theo **thứ tự đã nhận**, tức thứ tự trong `branchTasks`, chứ không theo id. Mỗi dòng có tên, mô tả, và đánh dấu xong khi `status == 3`. Nếu nhiệm vụ có `grantedWorldFlag` và người chơi đang giữ cờ đó thì mô tả có thêm dòng "Vật phẩm nhiệm vụ: <nhãn>". Phần trăm: `v = soXong*1000/30`, hiện `v/10 + "." + v%10 + "%"`.

**Phần thưởng hiển thị (op49) khác phần thưởng thật** ở 6/30 nhiệm vụ. Bản rebuild trao đúng phần thưởng thật, khớp `SourceTaskOfferCatalog`:

| id | op49 hiển thị | thưởng thật trong nhóm trả |
|---|---|---|
| 2 | vật phẩm 5 ×3 | op17 vật phẩm 5 ×2 |
| 3 | vật phẩm 3 ×1 | op17 vật phẩm 2 ×1 |
| 11 | vật phẩm 5 ×3 | op17 vật phẩm 4 ×3 |
| 14 | vật phẩm 2 ×2 | không có lệnh thưởng |
| 16 | vật phẩm 5 ×2 | op17 bớt vật phẩm 8 ×3, rồi thêm vật phẩm 5 ×5 |
| 17 | loại 3, id 0, ×1 | op31 +1000 kim tiền |

24 nhiệm vụ còn lại khớp nhau, ví dụ id 9: pet loài 74 ×1 = op36 `[0,74,4,5,0,40,45]`; id 21: thưởng đặc biệt 2 ×1 = op19 `[2,1]`.

## Huy hiệu

**8 huy hiệu gốc**: `db.mid` nhóm 2, mỗi dòng 7 short. Đọc qua `VqsvBattleTables.badge(id)` thành `BadgeRow`:

| trường | chỉ số |
|---|---|
| nameTextId | 0 |
| iconCell | 1 |
| baseDescriptionTextId | 2 |
| enhancedDescriptionTextId | 3 |
| acquisitionTextId | 4 |
| effectParamA | 5 |
| effectParamB | 6 |

Text lấy từ `chs`.

| id | tên (chs) | mô tả cơ bản | mô tả khi cường hóa | cách có | A, B | lệnh sự kiện |
|---|---|---|---|---|---|---|
| 0 | Liệt Hỏa Chương | Gia tăng tầm nhìn trong bóng tối. | Sau khi chiến đấu chỉ số sinh mạng sẽ được khôi phục nhất định. | Đạo tràng đạt được. | 220, 10 | op53 `[0,0]` scene9 room4 group3 |
| 1 | Mộc Quỳ Chương | Có khả năng loại bỏ những cây cối chướng ngại… | Gia tăng thuộc tính của rừng cây. | Đạo tràng | -1, 5 | op53 `[1,0]` 9/1/2 |
| 2 | Đại Địa Chương | Có khả năng phá tan đá… | Gia tăng thuộc tính khu nham thạch. | Đạo tràng | -1, 5 | op53 `[2,0]` 9/5/3 |
| 3 | Thủy Lam Chương | Có thể đi vào vùng thủy vực. | Gia tăng thuộc tính của Thuỷ vực. | Đạo tràng | -1, 2 | op53 `[3,0]` 9/0/4 |
| 4 | Hòa Phong Chương | Gia tăng khả năng phòng ngự 5% | Cải thiện tốc độ chiến đấu của bản thân. | Đạo tràng | 5, 2 | op53 `[4,0]` 9/2/1 |
| 5 | U Linh Chương | Có thể dùng bùa chú làm cho hạt giống sinh trưởng. | Mỗi hiệp thuộc tính Gia tăng 1%, cao nhất 20%. | Đạo tràng | 1, 20 | op53 `[5,0]` 9/7/4 |
| 6 | Lôi Điện Chương | Gia tăng tỷ lệ thương tổn 5% | Duy trì liên tục tính hiệu quả… giảm một nửa. | Đạo tràng | 5, 50 | op53 `[6,0]` 9/6/2 |
| 7 | Hoàng Kim Chương | Mang theo tất cả sủng vật … cũng có thể lấy được giá trị kinh nghiệm. | Không thể cường hóa. | Thu thập 60 loại sủng vật. | 100, -1 | không có op53. Lấy qua nhiệm vụ chính 48 (mô tả dòng 97) |

Dòng db gốc, ví dụ id 0: `[187, 0, 195, 203, 211, 220, 10]`.

**9 huy hiệu thêm của bản rebuild**: `vqsv/data/unified/badges/unified-badge-v4/catalog.tsv` (TSV, header `stable_key runtime_id hidden_until_owned enhanceable name description asset_resource`, 9 dòng; `manifest.properties` ghi `record_count=9`).
- runtime_id 8..16: Điện miêu, Tuyết cầu bảo bảo, Bá tước cánh cụt, Yếu tắc kình, Tiểu bạch long, Lôi Quang Hầu, Hoa mạn đà la, Nham nham quy, Độc ba lợi chương.
- Tất cả `hidden_until_owned=1`, `enhanceable=0`.
- Ví dụ: `UD-BADGE-DIEN-MIEU 8 1 0 Điện miêu chương "Người đầu tiên nâng cấp Điện miêu lên 5 sao - Đỗ Trọng Tín."`.
- Các bản v1, v2, v3 (1, 7, 8 dòng) là bản cũ. `UnifiedBadgeCatalog` chỉ nạp v4 (`PROFILE_VERSION = "unified-badge-v4"`) và kiểm `8 <= runtimeId < 17`.

**Luật** (`vqsv.progression.BadgeProgression`), mã giả:
```
COUNT = 17; achieved[17], enhanced[17] (0 hoặc 2, 0 hoặc 1)
grant(id)       : id hợp lệ và chưa có -> achieved[id] = 2, trả true; ngược lại false
enhanceable(id) : 0 <= id < 8 và id != 7
enhance(id)     : enhanceable, đã có, chưa cường hóa -> enhanced[id] = 1
darknessVisibilityRadius = achieved(0) ? 110 : 50     // Liệt Hỏa
canClearTrees = achieved(1); canBreakRocks = achieved(2); canTraverseWater = achieved(3); canGrowSeeds = achieved(5)
restore(a, e)   : a[i] > 0 -> achieved = 2;  enhanceable(i) và e[i] > 0 -> enhanced = 1
```
Phần đọc `effectParamA/B` trong trận (phòng thủ +5%, sát thương +5%…) chưa tra trong việc này, xem `vqsv.battle.model.BattleBadgeProfile`.

## Ca kiểm tra

| đầu vào | kết quả theo gốc |
|---|---|
| mTask: `rows.size` | 98, N = 49 |
| tab nhiệm vụ chính, progress = 0 | hiện 1 dòng: "1. Vòng loại sơ khảo", chưa xong |
| progress = 6 | hiện 7 dòng (0..6), dòng 0..5 xong, dòng 6 "Tìm Abra đạo sư" đang làm |
| progress = 60 | hiện 49 dòng (bị kẹp về N), tất cả xong |
| phần trăm chính, progress = 10 (công thức đang dùng) | v = 204 → "4.4%" |
| phần trăm chính, progress = 49 | v = 1000 → "20.1%" |
| phần trăm chính, progress = 0 | v = 0 → "0.1%" (d = 0 nên lấy 1) |
| `branchTasks` rỗng: `status(0)` | -1 |
| `accept(0)` rồi `status(0)` | 1; danh sách có 1 phần tử |
| `complete(5)` khi chưa nhận | thêm {5,3} (COMPLETED_ADDED) |
| phần trăm phụ, 3 nhiệm vụ xong | v = 100 → "10.0%" |
| `bqTask.first[2]` / `second[2]` | `[2,1,7]` (Eliza mời) / `[3,3,1]` |
| `BadgeProgression.grant(3)` hai lần | true, rồi false |
| `enhanceable(7)` / `enhanceable(8)` / `enhanceable(4)` | false / false / true |
| `darknessVisibilityRadius` trước và sau `grant(0)` | 50 → 110 |
| `grant(17)` | false (id không hợp lệ) |

## Bỏ hoặc khác bản gốc

- 9 huy hiệu unified (id 8..16) và công thức phần trăm là của bản rebuild, không có trong J2ME. Có giữ hay không là việc của PM, ghi vào `docs/quyet-dinh.md` nếu bỏ.
- Bản rebuild viết cứng `bqTask` và phần thưởng (`SourceTaskOfferCatalog`), không đọc file. Bản làm lại nên nhập từ `bqTask` và sự kiện, rồi đối chiếu với bảng thưởng thật ở trên.
- Thứ tự liệt kê nhiệm vụ phụ theo thứ tự đã nhận là hành vi của bản rebuild (`branchTasks` là danh sách nối thêm). **Chưa chắc** bản J2ME có làm vậy không: trace "game.e.F[H]" gợi ý J2ME cũng có một mảng `F` với con trỏ `H` tăng dần.
