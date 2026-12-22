# Định dạng sprite
Nguồn: `vqsv.render.SpriteData.load/readFlat/readMatrix/masksByCell`, `vqsv.render.SpriteMetadata.load`, `vqsv.render.SpriteTable`, `vqsv.render.SpriteAnimator` (`loadResolved`, `tick`, `resetDelay`, `drawCell`, `drawRegion`), `vqsv.render.MidpTransform`, `vqsv.render.RainbowSpriteDataLoader`, `RainbowPetSpriteCatalog`, `V4PetSpriteCatalog`, `CustomBossSpriteCatalog`, `LietHoaMutationPetSpriteCatalog`, `RainbowFashionSpriteCatalog`, `vqsv.render.AnimationTiming`, `vqsv.resource.AssetPaths`, `vqsv.game.Actor`.
Dữ liệu: `$VQSV_GOC/app/modules/spr/original/spr_N_all(r)`, `modules/script/original/sprite.mid` (đã giải mã: `script/decoded/data__script__sprite.mid.json`), `modules/img/decoded/data__img__img_N.mid.png`, jar `vqsv/data/unified/{rainbow-pets,vqsv4-pets,custom-bosses,liet-hoa-mutations,fashion}/`.
Ảnh mẫu do class gốc vẽ: `build/oracle/golden/spr_index0_cells.png`, tạo bằng `bash tools/goc.sh oracle build/oracle/SpriteMapGolden.java <thư mục>`. Thư mục `build/` không commit, chạy lại lệnh này để có ảnh.
Độ chắc: chắc. Parser Python viết theo đặc tả dưới đây đọc đúng hết 325/325 file, dừng đúng ở byte cuối. Kết quả khớp `SpriteMetadata`, `SpriteTable` và `SpriteAnimator` gốc khi gọi qua oracle `build/oracle/SpriteMapProbe.java`.

## Tóm tắt

- Có **5 nguồn sprite**. `SpriteAnimator.loadResolved(visualId)` thử lần lượt theo thứ tự sau, gặp nguồn đầu tiên nhận id đó thì dừng:
  1. `CustomBossSpriteCatalog`: id 3004.
  2. `LietHoaMutationPetSpriteCatalog`: id 3000 đến 3003.
  3. `RainbowPetSpriteCatalog`: 1000 ≤ id < 1102 (`UnifiedPetCatalog.isRainbowVisual`).
  4. `V4PetSpriteCatalog`: 2000 ≤ id < 2072 (`UnifiedV4PetCatalog.isV4Visual`).
  5. Còn lại: **sprite J2ME gốc**, tra qua bảng `sprite.mid`.

  Thời trang Cầu Vồng đi đường riêng `SpriteAnimator.loadFashion`.
- Mọi nguồn đều quy về cùng một mô hình `SpriteData` gồm 3 bậc, cộng 2 bảng hộp:
  - `frames`: mảnh ảnh, tức hình chữ nhật cắt trên một ảnh.
  - `cells`: khung hình, ghép từ nhiều mảnh, mỗi mảnh có offset và phép lật/xoay.
  - `anim`: hoạt ảnh, là chuỗi cặp (số tick, cell).
  - `collisionMasks`, `hitMasks`: hộp va chạm theo từng cell.
- Ảnh là **PNG thường**. 293/308 file `img` là PNG có palette (color type 3, 8 bit), 15 file là RGBA (color type 6). 277 file có chunk `tRNS`, tức có trong suốt. Ở `img`, file `original/img_N.mid` giống từng byte file `decoded/data__img__img_N.mid.png` (so cả 308 bằng `cmp`). Importer cứ đọc PNG như bình thường, không cần tự xử lý palette.
- 1 tick = 66 ms (`vqsv.core.GameConfig.ORIGINAL_TICK_MILLIS`).

## 1. Bảng sprite `script/original/sprite.mid` (`SpriteTable`)

Định dạng short-rows (`BinaryTables.readShortRows`), mọi số là int16 big-endian có dấu:
```
rowCount:int16
lặp rowCount lần: len:int16, rồi len giá trị int16
```
- Hàng thứ `i` là **chỉ số sprite** `i`, chính là số mà game truyền vào `SpriteAnimator.load(i)` và các cột `spriteIndex` của RoomCatalog. Nội dung hàng: `[sprId, imgId0, imgId1, ...]`.
- `sprId` là id file `spr_<sprId>_all(r)`. `imgId_k` là ảnh cho **slot ảnh k** của sprite, tức file `img/decoded/data__img__img_<imgId_k>.mid.png`.
- Số liệu thật:
  - 345 hàng. Ở mọi hàng hợp lệ, `sprId == i`.
  - 20 hàng là `[-1,-1]`: 18, 19, 21, 26, 27, 28, 76, 77, 78, 80, 82, 190, 276, 281, 329, 330, 331, 332, 333, 334.
  - Hàng dài nhất có 13 phần tử.
  - Ví dụ: hàng 0 `[0,100]`, hàng 1 `[1,101,100]`, hàng 257 `[257,800,801,802,803]`.
- Hàng có sprId < 0 hoặc không có ảnh thì dùng bảng dự phòng viết cứng `SpriteAnimator.fallbackImageMappings`. Không có trong bảng dự phòng thì danh sách ảnh rỗng, `SpriteData.load` báo lỗi và trả `SpriteData.blank()`:
  - frame `{0,0,0,1,1}`, cell `{0,0,0,0}`, 10 anim `{1,0}`;
  - mask `{-12,-28,24,32}`, ảnh 1×1 trong suốt.
- Ảnh trỏ tới mà không có file thì cũng ra `blank`. Trường hợp duy nhất: hàng 248 cần `img_239`, nhưng `img` không có 239 (jar cũng không có `img/239.png`).
- Trong `img` có 308 ảnh, 325 file `spr`. Mọi sprId hợp lệ của bảng đều có file `spr`, không thừa file nào.

## 2. File `spr/original/spr_N_all(r)` (`SpriteData.load`, `SpriteMetadata.load`)

Chỉ là các int16 big-endian có dấu nối liền nhau, không có header khác, gồm đúng 5 khối liên tiếp:

| Khối | Kiểu đọc | Cột | Ý nghĩa |
|---|---|---|---|
| 1 | flat | 5 | **frames** (mảnh): `[imgSlot, x, y, w, h]`, tọa độ cắt trên ảnh của slot đó |
| 2 | matrix | 4 | **cells** (khung): mỗi hàng là danh sách mảnh `[frameIdx, dx, dy, flag]` |
| 3 | matrix | 2 | **anim**: mỗi hàng là danh sách `[durationTicks, cellIdx]` |
| 4 | flat | 5 | **collision mask**: các bản ghi `[cellIdx, x, y, w, h]` |
| 5 | flat | 5 | **hit mask**: các bản ghi `[cellIdx, x, y, w, h]` |

Cách đọc:
```
flat:   n:int16, w:int16; nếu n==0 thì null (không đọc gì thêm); ngược lại đọc n*w giá trị int16
matrix: n:int16, w:int16; nếu n==0 thì null; lặp n lần: c:int16 rồi c*w giá trị int16 (hàng có độ dài c*w)
```
Gốc dùng hai cách đọc: `SpriteData.readShort` đọc số đếm là số có dấu, `BinaryTables` đọc là số không dấu. Mọi file đều có số đếm nhỏ hơn 32768 nên hai cách cho cùng kết quả.

Kiểm trên cả 325 file:
- Độ rộng cột luôn là (5, 4, 2, 5, 5).
- Mọi chỉ số `frameIdx` và `cellIdx` đều hợp lệ.
- `imgSlot` lớn nhất trong một file: 0 ở 255 file, 1 ở 54 file, 2 ở 14 file, 3 ở 1 file, 11 ở 1 file.
- Giá trị `flag`: 0 (18669 lần), 4 (3061), 6 (371), 2 (308), 1 (59), 3 (53), 5 (30), 7 (14).
- `durationTicks`: 2 (3357), 1 (1143), 3 (354), 5 (130), 10 (16), 4 (5), 40 (4), 20 (1). Có tổng cộng 1265 hoạt ảnh.

Mask (`masksByCell`): duyệt các bản ghi 5 số. Bản ghi có `cellIdx` hợp lệ thì nối `[x,y,w,h]` vào mảng của cell đó, nên một cell có thể có nhiều hộp nối liền nhau (4 số một hộp). Khối 4 là `collisionMasks`, khối 5 là `hitMasks`, theo thứ tự tham số của hàm tạo trong `SpriteData.load`. Khối 4 hoặc 5 có `n==0` thì sprite không có mask loại đó.

Dùng mask:
- `WorldEngine.blockedByActor` dùng collision mask của người chơi so với collision mask của NPC.
- `VqsvFreeWorldRuntime.playerIntersectsSourceTransitionMask` dùng collision mask của người chơi so với hit mask của cửa.
- Tọa độ mask tính tương đối với gốc của actor (`x,y` của actor).

Có cờ `extendedAnimation`: khi bật, bước của anim là 4 thay vì 2. Cờ chỉ bật được qua `SpriteAnimator.load(paths,id,true)`, mà grep không thấy chỗ nào gọi với `true`. Mọi file đều có độ rộng anim là 2.

Jar cũng chứa 69 file `spr_*_all(r)` ở gốc classpath, có file khác kích thước bản trong modules (ví dụ `spr_0_all(r)` trong jar 1930 byte, modules 2064 byte). `SpriteData.readSpriteBytes` **ưu tiên file trong modules**, chỉ khi không có mới lấy trong jar. Ảnh cũng vậy: ưu tiên `img/decoded`, sau đó mới tới `/img/N.png` trong jar (56 file). Importer chỉ cần đọc modules.

## 3. Ghép một khung (`SpriteAnimator.drawCell`, `drawRegion`)

```
vẽ cell c tại điểm gốc (X, Y), flip ∈ {0,1}:
  bảngT = flip==1 ? [2,4,1,7,0,5,3,6] : [0,5,3,6,2,4,1,7]
  với mỗi mảnh [f, dx, dy, flag] trong cells[c], theo thứ tự trong hàng (mảnh sau đè lên mảnh trước):
    bỏ qua nếu f nằm ngoài khoảng [0, số frame)
    [slot, sx, sy, w, h] = frames[f];  bỏ qua nếu w<=0 hoặc h<=0
    t = bảngT[flag & 7]                          // phép biến đổi MIDP
    nếu flip==0: vẽ tại (X + dx, Y + dy)
    nếu flip==1: ww = (flag lẻ) ? h : w;  vẽ tại (X - dx - ww, Y + dy)
    cắt (sx,sy,w,h) từ ảnh images[slot], áp phép t, đặt góc trên-trái ảnh kết quả tại điểm vẽ
```
Phép MIDP (`MidpTransform.mapPoint`) lấy điểm (x,y) trong ảnh cắt w×h, ra điểm trong ảnh đích. Các phép 4 đến 7 đổi trục, nên ảnh đích có kích thước h×w:

| t | tên | (x,y) đi đâu |
|---|---|---|
| 0 | NONE | (x, y) |
| 1 | MIRROR_ROT180 | (x, h-1-y), lật dọc |
| 2 | MIRROR | (w-1-x, y), lật ngang |
| 3 | ROT180 | (w-1-x, h-1-y) |
| 4 | MIRROR_ROT270 | (y, x) |
| 5 | ROT90 | (h-1-y, x) |
| 6 | ROT270 | (y, w-1-x) |
| 7 | MIRROR_ROT90 | (h-1-y, w-1-x) |

Như vậy, khi flip=0 thì `flag` tương ứng với phép: 0 giữ nguyên, 1 ROT90, 2 ROT180, 3 ROT270, 4 lật ngang, 5 MIRROR_ROT270, 6 lật dọc, 7 MIRROR_ROT90. Khi flip=1 thì lật ngang thêm toàn bộ khung quanh trục x = X.

Khi nào lật: `Actor.renderTransform()` cho flip=1 khi hướng là 3 (trái). Với thời trang Cầu Vồng thì lật khi hướng là 1. Hướng của actor: 0 xuống (y+), 1 phải (x+), 2 lên, 3 trái (`Actor.step`).

Gốc (X,Y) là chân nhân vật. Offset của mảnh thường âm (ví dụ cell 0 của nhân vật chính có khung bao `[-13,-36,27,36]`). `cellBounds` tính khung bao từ `dx, dy, w, h` của mảnh và **không** đổi w với h khi mảnh bị xoay.

## 4. Chạy hoạt ảnh (`SpriteAnimator.setState`, `tick`, `resetDelay`)

```
setState(s): nếu s ngoài khoảng thì s=0; cursor=0; delay = max(0, dur(s,0)-1)
tick():                                    // gọi 1 lần mỗi tick 66 ms; trả true khi hết một vòng
  nếu delay>0: delay--; return false
  cursor++
  nếu cursor >= số khung:
     endBehavior >= 0  -> setState(endBehavior)
     endBehavior == -2 -> cursor = khung cuối; resetDelay      // giữ khung cuối
     ngược lại (-1, mặc định) -> cursor = 0; resetDelay        // lặp
     return true
  resetDelay; return false
```
Kết quả: khung có `durationTicks = d` hiện đúng d tick. `setAnimation(state, endBehavior, force)` đặt `endBehavior`. Nếu state không đổi và không ép (`force` false) thì chỉ đặt lại delay, không về khung 0.

Nghĩa của từng state với nhân vật chính (sprite index 0, `variant` 1) theo `Actor.applyMode` và `canonicalDirectionalState`. Coi hướng 3 như hướng 1, sau đó:
- mode 7: state = 3 + hướng;
- mode khác: state = (mode/3)*3 + hướng.

Với spr_0, state 0..2 là đứng (xuống/phải/lên), 3..5 là đi, 6..8 là bơi (mode 9 khi đứng trên ô nước, xem `VqsvFreeWorldRuntime.applySourcePlayerIdleMode`). Nhóm 9..11 và state 12 thì **CHƯA CHẮC** nghĩa. Muốn kiểm thì chạy `goc.sh chay` rồi so với ảnh golden `spr_index0_cells.png`.

## 5. Ví dụ thật: sprite index 0 (nhân vật chính), file `spr_0_all(r)`, ảnh `img_100` (131×111, có palette)

- Header của 5 khối: frames (48,5), cells (36,4), anim (13,2), collision (37,5), hit (0,5), tức không có hit mask.
- Byte đầu file: `0030 0005 | 0000 0000 0000 001b 0019 | ...`, tức 48 mảnh, mảnh 0 = `[slot 0, x 0, y 0, w 27, h 25]`.
- Mảnh 28 = `[0, 87, 15, 6, 8]`.
- Cell 0 = 5 mảnh `[0,-13,-36,0] [28,-6,-8,0] [16,-11,-11,0] [28,0,-8,4] [44,-5,-20,0]`. Mảnh 28 dùng hai lần: lần đầu ở (-6,-8), lần sau lật ngang ở (0,-8), thành hai chân đối xứng. Khung bao `[-13,-36,27,36]`.
- anim 0 = `[2,0, 2,1]`: đứng nhìn xuống, cell 0 rồi cell 1, mỗi cell 2 tick.
- anim 3 = `[2,6, 2,0, 2,7, 2,0]`: đi xuống, cell 6, 0, 7, 0, mỗi cell 2 tick.
- anim 12 = `[1,0, 1,33, 1,34, 1,35]`.
- Collision mask cell 0 = `[-8,-8,16,16]`.
- Chạy `setState(3)` rồi gọi `tick()` 10 lần. Mỗi lần ghi (cursor:cell) trước khi gọi tick, kết quả lấy từ class gốc: `0:6 0:6 1:0 1:0 2:7 2:7 3:0 3:0 0:6 0:6`.
- `animationBounds(0)` = `[-13,-36,28,36]`.

## 6. Sprite Cầu Vồng (`RainbowSpriteDataLoader`): pet 1000..1101 và thời trang Cầu Vồng

Vị trí file:
- Pet: jar `vqsv/data/unified/rainbow-pets/unified-rainbow-pet-v3/npc2/<group>.data` và `<group>.png`. Có 53 nhóm (106 file).
- Danh mục: `asset-manifest.tsv` (cột `sprite_group, metadata_width, region_count, composition_count, animation_count, ...`) và `pets.tsv` (102 pet, cột `visual_id, sprite_group, sprite_variant`).
- Thư mục `v1` và `v2` cũng có, nhưng code chỉ đọc `v3`.

Định dạng `.data`:
```
len:uint16 BE  (phải bằng kích thước file - 2)
sau đó mọi số đều có độ rộng W byte, big-endian:
  W=2: nhóm 4,6,8,13,18,19,23,25,26,43..53 (RainbowPetSpriteCatalog.shortMetadata, khớp cột metadata_width)
  W=1: các nhóm còn lại, và mọi file thời trang
  unsigned() đọc W byte; signed() thì với W=1 lấy giá trị >=128 trừ 256, với W=2 lấy giá trị >=32768 trừ 65536
  array = n:unsigned, rồi n giá trị signed
  table = n:unsigned, rồi n array
  cube  = n:unsigned, rồi n table
nội dung: regions = table; comps = cube; anims = cube; phải đọc hết đúng đến cuối file
```
Quy đổi sang `SpriteData`:
- `frames[i] = [0, r[0], r[1], r[2], r[3]]`. Chỉ có 1 ảnh atlas là `<group>.png`, slot 0.
- `cells[i]` = các mảnh `[region, dx, dy, flag]` nối liền nhau.
- Mỗi khung anim là `[cell, d]`. Khi đổi sang `SpriteData` thì `durationTicks = max(1, d+1)`.
- Không có mask.

Pet: lấy `bank = sprite_variant * 3`, dùng 3 anim liên tiếp `bank..bank+2`, tương ứng (đứng, hành động, ngất).

Ví dụ nhóm 1 (W=1, 671 byte, có 33 region, 10 comp, 9 anim):
- region 0 = `[0,0,23,31]`;
- comp 1 có 7 mảnh, mảnh đầu `[20,-10,-22,4]`;
- anim 0 = `[[1,3],[2,3]]`, tức cell 1 rồi cell 2, mỗi cell 4 tick.

Thời trang: `RainbowFashionSpriteCatalog` đọc file theo cột `packaged_metadata` trong `fashion/source-fashion-v1/catalog.tsv` (36 hàng), W=1, rồi lấy các anim từ `animation_base` đến `animation_base + animation_span - 1`. Hàng thời trang gốc `FASH-BASE-NEIL` trỏ về `spr_0_all(r)` và `img_100`.

## 7. Pet V4 (2000..2071) và các sprite viết cứng

**V4.** Đọc `vqsv/data/unified/vqsv4-pets/unified-v4-pet-v1/sprites.tsv`, phải có đủ 72 hàng.
- Mỗi hàng có `idle_resource` (1 ảnh) và `action_resource` (dải `frame_count` khung xếp ngang, mỗi khung rộng `action_width`).
- `images = [action, idle]`. Mảnh 0 là cả ảnh idle (slot 1). Mảnh k+1 là `[0, k*action_width, 0, action_width, action_height]`.
- Cell 0 = `[0, idle_origin_x, idle_origin_y, 0]`. Cell k+1 = `[k+1, action_origin_x, action_origin_y, 0]`.
- anim 0 và anim 2 = `[1,0]`. anim 1 = các khung action, thời lượng tính bằng `AnimationTiming.scaleUniformDuration(duration_ms, frame_count, tick_ms)`:
  ```
  total = max(n, max(1, round(max(1,ms)/66)))   // tham số tick_ms bị bỏ qua
  khung i = total/n + (i < total%n ? 1 : 0)
  ```
- Ví dụ V4-004 (visual 2000): `frame_count` 2, 420 ms, nên total = round(6.36) = 6, ra [3,3]. V4-005: 4 khung, 840 ms, total = 13, ra [4,3,3,3].

**Viết cứng.** Mỗi sprite sau dùng 2 ảnh `idle.png` và `action.png`, cắt theo lưới ngang, với kích thước kiểm cứng trong code. Cả bốn có `images = [action, idle]` và 3 anim `{idle, action, idle}`.

| visual | thư mục | idle: số khung × kích thước khung | action: số khung × kích thước khung | origin (idle / action) | tick mỗi khung (idle / action) |
|---|---|---|---|---|---|
| 3004 | `custom-bosses/TAN-NGUYET-LONG-MA/` | 8 × 128×112 | 12 × 128×112 | (-64,-112) | 3 / 2 |
| 3000 | `liet-hoa-mutations/LH-023-MUT-01` | 4 × 45×55 | 4 × 79×69 | (-22,-55) / (-39,-69) | 4 / 5 |
| 3001 | `LH-034-MUT-01` | 4 × 103×96 | 8 × 228×101 | (-58,-96) | 4 / 2, riêng khung action cuối 3 |
| 3002 | `LH-064-EVO-01` | 4 × 75×110 | 5 × 100×110 | (-37,-110) / (-50,-110) | 6 / 2, riêng khung action cuối 3 |

Visual 3003 (`LH-004-EVO-01`): idle và action đều 16 khung 128×110, origin (-64,-110). Thời lượng khung của 3003 chưa đọc hết, xem tiếp `LietHoaMutationPetSpriteCatalog.loadThienViemHo`.

## Ca kiểm tra

| đầu vào | kết quả theo gốc |
|---|---|
| đọc `spr_0_all(r)` | 48 mảnh, 36 cell, 13 anim; mảnh 0 `[0,0,0,27,25]`; cell 0 như mục 5; anim 3 `[2,6,2,0,2,7,2,0]`; collision cell 0 `[-8,-8,16,16]`; hitMasks null |
| `SpriteTable` hàng 0 / hàng 18 | sprId 0, ảnh [100] / sprId -1 |
| spr index 0, `setState(3)`, 10 lần `tick` | cursor:cell = `0:6 0:6 1:0 1:0 2:7 2:7 3:0 3:0 0:6 0:6` |
| `cellBounds(0)`, `animationBounds(0)` | `[-13,-36,27,36]`, `[-13,-36,28,36]` |
| `drawCell` flip=0, mảnh `[28,0,-8,4]`, gốc (32,56) | cắt (87,15,6,8) từ `img_100`, lật ngang, đặt tại (32,48) |
| `drawCell` flip=1, cùng mảnh | t = bảng flip[4] = 0 (không lật), đặt tại (32-0-6, 48) = (26,48) |
| `drawCell` flip=1, mảnh `[0,-13,-36,0]` | t = 2 (lật ngang), đặt tại (32+13-27, 56-36) = (18,20) |
| `scaleUniformDuration(420, 2, 60)` | [3,3] |
| `scaleUniformDuration(840, 4, 60)` | [4,3,3,3] |
| parse rainbow `npc2/1.data`, W=1 | 33 region, 10 comp, 9 anim, đọc hết đúng 671 byte |
| sprite index 248 | blank, vì thiếu `img_239` |

Ảnh golden toàn bộ 36 cell của sprite index 0 (hàng trên flip=0, hàng dưới flip=1, gốc tại (32+64i, 56) và (32+64i, 120)) nằm ở `build/oracle/golden/spr_index0_cells.png`.

## Bỏ hoặc khác bản gốc

- Không có dữ liệu `spr` đã giải mã sẵn: thư mục `spr/decoded` không tồn tại, nên importer phải đọc file nhị phân theo đặc tả trên.
- `AssetPaths.sprDecodedJson` có khai báo nhưng code không dùng.
- `tex/original/*.mid` là PNG đã bị cắt chữ ký và độ dài chunk IHDR, nên khác từng byte với `tex/decoded`. Code chỉ đọc `tex/decoded/*.png` (`AssetPaths.texDecodedPng`). tex không dùng cho sprite hay bản đồ, chỉ dùng cho hiệu ứng, menu, đua.
