# Định dạng bản đồ
Nguồn: `vqsv.render.GameMap.load/terrainAtWorld`, `vqsv.render.TileSet.load`, `vqsv.render.MapModInfo.load`, `vqsv.render.MapRenderer` (`renderDenseLayer`, `renderSparseLayer`, `drawTile`, `setCamera`), `vqsv.game.VqsvSceneView.renderWorld`, `vqsv.game.VqsvSceneLoaders.loadMapRenderer`, `vqsv.world.WorldEngine` (`tickMovement`, `resolveTerrainStep`, `passable`), `vqsv.world.WorldRoomCatalog` (`definition`, `ActorDefinition`), `vqsv.world.WorldTransitionEngine`, `vqsv.game.VqsvFreeWorldRuntime.trySourceTransition`, `vqsv.game.BichThuyHubRuntime.tickScene2Room3`, `vqsv.game.VqsvSourceWorldObstacleRuntime`.
Dữ liệu: `$VQSV_GOC/app/modules/map/original/map_N.mid` (102 file), `modules/mod/original/modInfo.mid`, `modules/mod/original/mod_0..6.mid`, ảnh `modules/img/decoded/data__img__img_N.mid.png`.
Ảnh mẫu do class gốc vẽ: `build/oracle/golden/map_0_layers123.png` (lệnh `bash tools/goc.sh oracle build/oracle/SpriteMapGolden.java <thư mục>`).
Độ chắc: chắc về định dạng và cách vẽ. Parser Python đọc đủ 102/102 bản đồ, và kết quả khớp `GameMap`, `TileSet`, `MapModInfo` gốc qua oracle `build/oracle/SpriteMapProbe.java`. Phần chưa chắc nằm ở cuối file.

## Tóm tắt

- Ô vuông 16×16 px ở mọi bản đồ. Bản đồ lớn nhất 51×45 ô, map_0 có 23×23 ô.
- Mỗi map có 5 lớp, đánh số theo chỉ số lớp:
  - Lớp 0: **địa hình/va chạm**, không vẽ.
  - Lớp 1: nền, lưới đặc.
  - Lớp 2: vật thể dưới nhân vật, danh sách thưa.
  - Lớp 3: vật thể **trên** nhân vật, danh sách thưa.
  - Lớp 4: luôn rỗng.
- Tileset (`mod_K`) là danh sách hình chữ nhật cắt từ tối đa 9 ảnh PNG. `modInfo` cho biết mỗi mod dùng ảnh nào.
- Ô cấm đi lưu ở **lớp 0 của file map**. Cửa chuyển phòng **không** nằm trong file map: cửa là actor khai báo trong `*RoomCatalog`, còn đích đến viết cứng trong `<Vùng>Runtime`.
- `modules/map/decoded/*.json` **không đủ dữ liệu** để làm importer. JSON chỉ có `entries_sample` (80 mục đầu mỗi lớp) chứ không có toàn bộ ô, nên importer phải đọc file `original/map_N.mid`.

## 1. File `map/original/map_N.mid` (`GameMap.load`)

Số nhiều byte là big-endian. `s8` là byte có dấu, `s16` là int16 có dấu.
```
compact:s8           // = 1 ở cả 102 file
modId:s8             // tileset mod_<modId>
widthTiles:  compact==1 ? s8 : s16
heightTiles: compact==1 ? s8 : s16
tileSize:s8          // = 16 ở cả 102 file (rộng = cao)
layerCount:s8        // = 5 ở cả 102 file
lặp layerCount lần:
  layerIndex:s8, layerType:s8, count:s16
  lặp count lần:
    a: compact==1 ? s8 : s16
    b: compact==1 ? s8 : s16
    raw: s16
// mọi file thừa đúng 1 byte cuối = 0xFF; GameMap không đọc byte này
```
Ghi vào lớp theo `layerType`:

| layerType | dạng | ghi | gặp ở |
|---|---|---|---|
| 0 | lưới `[w][h]`, khởi tạo -1 | `grid[a][b] = raw & 0x0FFF` | lớp 0 |
| 1 | lưới `[w][h]`, khởi tạo -1 | `grid[a][b] = raw` (giữ cả bit cờ) | lớp 1 |
| 2, 3, 4 | danh sách `count` bản ghi | `[tile = raw & 0x0FFF, x = a, y = b, flag = (raw & 0x7000) >> 12]` | lớp 2 (type 2), lớp 3 (type 4), lớp 4 (type 3) |

`a` là cột (x, tính bằng ô) và `b` là hàng (y). Lưới đánh chỉ số `[x][y]`.

Các type khác báo lỗi "Unsupported map layer type". Thống kê trên 102 file:
- Bộ (chỉ số lớp, type) luôn là `(0,0) (1,1) (2,2) (3,4) (4,3)`.
- Lớp 3 có dữ liệu ở 36 map. Lớp 4 rỗng ở cả 102 map.
- Lớp 0 phủ đủ w×h ở 99 map. Ba map còn lại thiếu: map_63 có 638/640, còn map_99 và map_101 không có ô nào, nên mọi ô là -1.
- modId: mod 4 dùng cho 28 map, 6 cho 22, 2 cho 15, 3 cho 10, 0 cho 10, 1 cho 9, 5 cho 8.

## 2. Tileset: `mod/original/modInfo.mid` và `mod_K.mid` (`MapModInfo.load`, `TileSet.load`)

```
modInfo.mid: modCount:s8; lặp: imgCount:s8, rồi imgCount × s16 (id ảnh)      // thừa 1 byte cuối
mod_K.mid:   rectCount:s16; lặp: imgSlot:s8, x:s16, y:s16, w:s16, h:s16          // đọc hết đúng cuối file
```
- Ảnh của slot `i` trong mod K là `img/decoded/data__img__img_<modInfo[K][i]>.mid.png` (`ImageLoader.loadDecodedImage`).
- Giá trị thật của `modInfo`:

  | mod | id ảnh |
  |---|---|
  | 0 | 0, 1, 2, 17, 5, 6 |
  | 1 | 0, 3, 4, 12, 13, 5, 214, 10093, 209 |
  | 2 | 0, 5, 6, 3, 10, 1, 2 |
  | 3 | 0, 7, 17, 18, 16 |
  | 4 | 0, 10, 11, 8, 9, 6, 5, 16 |
  | 5 | 0, 12, 13, 14, 15, 6, 5 |
  | 6 | 0, 16 |

- Số hình chữ nhật mỗi mod: 215, 167, 260, 214, 347, 156, 101.
- Phần lớn rect là 16×16. Vật thể ở lớp thưa có thể lớn hơn, ví dụ mod 5 có 16×87 và 28×51, mod 4 có 32×42.
- Tile id trong map là **chỉ số rect** của mod.

## 3. Vẽ (`MapRenderer`, `VqsvSceneView.renderWorld`)

```
TRANSFORM = [0,5,3,6,2,4,1,7]      // flag 0..7 -> phép MIDP (bảng phép ở dinh-dang-sprite.md mục 3)
drawTile(id, flag, sx, sy):  [slot,x,y,w,h] = rect[id]; cắt (x,y,w,h) từ ảnh slot, áp TRANSFORM[flag], đặt góc trên-trái tại (sx,sy)
lớp dense (type 0/1), ô (cx,cy) có v != -1:
   type 0: id=v, flag=0;   type 1: id=v&0x0FFF, flag=(v&0x7000)>>12
   vẽ tại (cx*16 - camX, cy*16 - camY)
   chỉ duyệt cx trong [camX/16, min(w, (camX+240)/16+2)), cy tương tự với 320
lớp sparse: mỗi [id,x,y,flag] vẽ tại (x*16 - camX, y*16 - camY); bỏ nếu nằm hẳn ngoài khung 240x320
```
Như vậy flag 4 là lật ngang, 6 là lật dọc, 2 là xoay 180, còn 1, 3, 5, 7 là các phép xoay 90°.

Thứ tự vẽ một khung (`VqsvSceneView.renderWorld`):
1. Tô nền đen, hoặc màu do `NguyenMocRoutePresentationPolicy.background` quy định.
2. `renderSourceBackPic` (ảnh nền theo `script/backPic`, **chưa nghiên cứu**).
3. Map lớp 1, rồi map lớp 2.
4. Actor `layer` 2, rồi actor `layer` 1 cùng người chơi và pet đi theo, sắp theo `y` tăng dần.
5. Map lớp 3.
6. Actor `layer` 0.

Lớp 0 không bao giờ được vẽ.

Camera (`setCamera`, `centerCameraOn`): `camX = clamp(cx - 120, 0, max(0, mapW - 240))`, `camY = clamp(cy - 160, 0, max(0, mapH - 320))`.

Trong tileset có ô bán trong suốt, ví dụ nước ở map_0. Khi ghép nhiều khung camera thành một ảnh thì phải ghi đè, không được trộn alpha hai lần.

## 4. Va chạm

**Địa hình** (`GameMap.terrainAtWorld(px,py)`):
```
nếu không có lớp 0: -1
nếu px>0 && px<mapW && py>0 && py<mapH: return layer0[px/16][py/16]   // có thể là -1 nếu ô trống
ngược lại: return 1            // biên và ngoài map là tường; lưu ý px==0 hoặc py==0 cũng là 1
```
Số ô theo từng giá trị địa hình, cộng trên 102 map:

| giá trị | số ô | nghĩa |
|---|---|---|
| 0 | 25445 | đi được |
| 1 | 21836 | cấm (`WorldEngine.TERRAIN_BLOCKED`) |
| 2 | 2518 | nước: đi được khi đã có huy hiệu 3 (`TERRAIN_BADGE_GATED`, `TERRAIN_2_BADGE_ID = 3`). Đứng trên ô 2 mà không cưỡi thú thì nhân vật bơi, mode 9 |
| 3 | 221 | **băng trơn**, chỉ có ở map_32 (vùng XHT-C3). `XhtC3Runtime.tickIceWorld`: khi người chơi vừa đi vào một ô 3, nhân vật trượt theo hướng đang đi, 8 px mỗi tick, cho tới khi rời khỏi ô 3, rồi đi nốt 4 px. Chi tiết nằm ở `sourceIceCanCarry`, chưa đọc hết. `passable` coi ô 3 là đi được |

Quy tắc đi được: `passable(t, coHuyHieu3) = t != 1 && (t != 2 || coHuyHieu3)`, nên -1 và 3 đều đi được.

**Di chuyển** (`WorldEngine.tickMovement`), tóm tắt. Thuật toán trượt góc nên có một thẻ nghiên cứu riêng.
- Tốc độ mặc định là 4 px mỗi tick.
- Hộp của người chơi là `x-8 .. x+7`, `y-8 .. y+7` (`MapBounds.actorHalfSize = 8`).
- Thứ tự kiểm tra:
  1. Chặn bởi actor: so collision mask của người chơi với collision mask của actor, xem `staticSourceActorBlocks`.
  2. `resolveTerrainStep`: xem địa hình ở hai góc của cạnh đi tới, cộng thêm các điểm phụ để trượt góc 4 px.
- Ra ngoài map (`x<=0`, `x>=mapW`, `y<=0`, `y>=mapH`) thì bị chặn.

**Vật cản có thể xóa** (`VqsvSourceWorldObstacleRuntime`) không nằm trong map. Đó là actor:
- `sourceKind 0, variant 7` là cây, chặt được khi có huy hiệu `canClearTrees`.
- `sourceKind 0, variant 6` là đá, phá được khi có huy hiệu `canBreakRocks`.

Ngoại lệ: cây và đá ở scene 3 phòng 7, và đá ở scene 10 phòng 12, không do module này quản lý.

Các actor chặn đường được khai báo trong RoomCatalog.

## 5. Phòng và cửa chuyển phòng

- Phòng là cặp (sceneId, roomIndex), đối tượng `WorldRoomCatalog.RoomDefinition(sceneId, roomIndex, mapId, actors[])`.
- Các phòng khai báo bằng mảng Java trong `WorldRoomCatalog` và các `vqsv.world.*RoomCatalog` (147 lệnh gọi `definition(`). File map không biết mình thuộc phòng nào.
- Mỗi hàng actor có 8 đến 11 cột `[id, spriteIndex, state, x, y, visible(1/0), variant, layer, sourceKind?, markerAnimation?, sourceTransitionDirection?]`:
  - Thiếu cột 9 thì `sourceKind` lấy theo `sourceKindFor(scene, room, id)`, mặc định 0.
  - `sourceKind`: 0 là NPC hoặc vật thường, 1 là **cửa**, 3 là vật như rương hay đá, xem `staticSourceActorBlocks`.
  - Với cửa (`sourceKind 1`) không có cột 11 thì `sourceTransitionDirection = cột layer`.
- **Đích đến của cửa** viết cứng trong runtime của vùng, dạng `tryTransition(actorId, sourceC, targetScene, targetRoom, targetActor)`.
- `WorldTransitionEngine.evaluate` cho chuyển phòng khi đủ ba điều kiện:
  1. không đang đánh trận;
  2. người chơi nhìn đúng hướng `requiredDirection(sourceC)`, với sourceC 0 → lên (2), 1 → trái (3), 2 → xuống (0), 3 → phải (1). Ngoại lệ: actor có sprite 310 hoặc 320 thì không xét hướng;
  3. collision mask của người chơi chạm hit mask của actor cửa (`playerIntersectsSourceTransitionMask`).

  Khi đó game nạp phòng đích và đặt người chơi tại actor `targetActor` của phòng đích.

## 6. Ví dụ thật: map_0 = scene 2, phòng 3 (`BichThuyRoomCatalog.SCENE2_ROOM3`)

- Header: `01 01 17 17 10 05`, tức compact 1, mod 1, 23×23 ô, ô 16 px, 5 lớp. Kích thước 368×368 px. File 4795 byte, đọc hết 4794 byte, byte cuối là `FF`.
- Lớp 0 (type 0), 529 ô:
  - Số ô theo giá trị: 0 có 218 ô, 1 có 104 ô, 2 có 207 ô.
  - Ba bản ghi đầu: `(0,0)=1 (1,0)=1 (2,0)=1`.
- Lớp 1 (type 1), 529 ô:
  - `[0][0]=53`, `[1][0]=54`.
  - Phân bố cờ (bit 12..14): 0 có 347 ô, 1 có 27, 2 có 12, 3 có 21, 4 có 65, 5 có 15, 6 có 13, 7 có 29.
- Lớp 2 (type 2), 134 vật. Bốn vật đầu: `[35,5,0,0] [36,6,0,0] [5,10,0,0] [6,11,0,4]`. Vật thứ tư có raw = 16390 = 0x4006, tức tile 6, flag 4, lật ngang.
- Lớp 3 (type 4) và lớp 4 (type 3) đều rỗng.
- Tileset mod 1: 167 rect, ảnh slot là `[img_0, img_3, img_4, img_12, img_13, img_5, img_214, img_10093, img_209]`.
  - rect 53 = `[2,0,0,16,16]`, tức cắt từ img_4 tại (0,0).
  - rect 35 = `[1,224,16,16,16]`.
  - rect 5 = `[1,0,0,16,16]`.
- Cửa trong phòng này, cả ba đều dùng sprite 223, `variant` 1, `sourceKind` 1:

  | actor | vị trí | cột layer = hướng | lệnh trong `tickScene2Room3` | phải nhìn | đích |
  |---|---|---|---|---|---|
  | 3 | (296,17) | 0 | `tryTransition(3,0,2,4,5)` | lên | scene 2 phòng 4, actor 5 |
  | 4 | (88,368) | 2 | `tryTransition(4,2,2,5,0)` | xuống | scene 2 phòng 5, actor 0 |
  | 5 | (9,192) | 1 | `tryTransition(5,1,2,1,12)` | trái | scene 2 phòng 1, actor 12 |

- Rương là actor 1, 2, 8, 9: sprite 243, `sourceKind` 3, được xử lý bằng `tryChests`.
- Ảnh do class gốc vẽ các lớp 1, 2, 3: `build/oracle/golden/map_0_layers123.png`.

## Ca kiểm tra (đã chạy bằng class gốc qua oracle)

| đầu vào (map_0) | kết quả theo gốc |
|---|---|
| `terrainAtWorld(0,0)` | 1 (biên) |
| `terrainAtWorld(1,1)` | 1 |
| `terrainAtWorld(100,100)` | 2 |
| `terrainAtWorld(200,300)` | 0 |
| `terrainAtWorld(184,200)` | 1 |
| `terrainAtWorld(367,367)` | 1 |
| `terrainAtWorld(368,10)` | 1 (ngoài map) |
| `layerRecordCount` của lớp 0..4 | 529, 529, 134, 0, 0 |
| `MapModInfo.modCount()` | 7 |
| `TileSet` mod 1: `rectCount`, rect 53 | 167, `[2,0,0,16,16]` |
| `setCamera(1000,1000)` trên map_0 | camX 128, camY 48 |
| `passable(2, false)` / `passable(2, true)` / `passable(-1, x)` | false / true / true |
| `requiredDirection(0..3)` | 2, 3, 0, 1 |

Ca `setCamera` tính bằng tay theo công thức ở mục 3: `clamp(1000, 0, 368-240)` = 128 và `clamp(1000, 0, 368-320)` = 48.

## CHƯA CHẮC

- Địa hình 3 (băng): đã biết là trượt, nhưng điều kiện dừng nằm ở `XhtC3Runtime.sourceIceCanCarry` và chưa đọc hết. Việc này thuộc thẻ nghiên cứu di chuyển.
- Ô địa hình bằng -1 (ở map_99, map_101 và 2 ô của map_63) thì đi được theo `passable`. Map_101 là biển trong `VqsvWharfTravelRuntime`. Chưa kiểm map_99 dùng ở đâu.
- Ảnh nền `backPic` và màu nền theo vùng chưa nghiên cứu.
