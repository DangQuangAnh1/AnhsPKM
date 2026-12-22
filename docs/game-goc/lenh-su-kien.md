# Lệnh sự kiện (opcode) trong `event/decoded/*.mid.json`

Nguồn: `$VQSV_GOC/app/modules/event/decoded/data__event__scene_{0..12}.mid.json` | trace và hàm `opN…` trong `$VQSV_GOC_SRC/main/vqsv/game/*`, `vqsv.world.event.VqsvEventState` | không chụp ảnh
Độ chắc: chắc với số đếm (đếm bằng script). Nghĩa từng opcode ghi riêng ở cột "độ chắc".

## Tóm tắt

- 13 file `.mid.json` (scene 0 đến 12), 120 phòng, 333 nhóm, **4.239 lệnh, 72 opcode khác nhau**. Opcode nằm trong khoảng 1 đến 88. Không xuất hiện: 26, 27, 28, 50, 55, 62, 63, 64, 68, 69, 70, 71, 73, 74, 75, 81.
- `scene_13.mib.json` không phải file sự kiện: nó là bytecode Lua (`format: vm_bytecode_tree`, hằng chuỗi "Đang gửi tin nhắn thứ…", "Cảm ơn bạn đã mua…"). Đây là luồng nạp tiền qua SMS. **Bỏ.**
- Bản rebuild **không đọc** file sự kiện: `AssetPaths.eventDecoded/eventOriginalMid/eventDecodedMidJson/eventDecodedMibJson` chỉ có dòng khai báo, không có chỗ gọi. Mỗi vùng được viết lại tay thành class Java (`*Runtime`, `*Script`). Nghĩa opcode dưới đây lấy từ:
  1. hàm mang tên opcode (`VqsvSourceEffects.op5ActorEffect`, `VqsvSourceOps.op17Item`, `VqsvEventState.op14CompleteEvent`, `Op10PlayerTimedAction`…),
  2. trace `PORTED source … opN`,
  3. đặt cạnh nhau một nhóm trong dữ liệu và class Java đã chuyển đúng nhóm đó, so từng bản ghi. Ví dụ `Scene0IntroScript` là bản chuyển từng bản ghi của scene0 room0 group0; `Room0Group3PetOffer` là scene1 room0 group3.
- Trace có nhắc tới tên class J2ME gốc: `game.c case39`, `game.e case87`, `game.e opcode49`, `game.e opcode53`. Nghĩa là trình thông dịch gốc nằm ở package `game` của bản J2ME. Package này **không có** trong `modules/root_misc/original`: chỉ có các class ở gói gốc `a.class`…`z.class`, trong khi `MANIFEST.MF` trỏ tới `game.GameMIDLet`. Vì vậy không đọc được trình thông dịch gốc.

Lệnh thống kê (script viết mới, đặt ở `build/g106/`):
```
python -I build/g106/thong_ke_opcode.py "$VQSV_GOC/app/modules/event/decoded"          # bảng đếm + 3 ví dụ mỗi opcode
python -I build/g106/tim_rec.py "$VQSV_GOC/app/modules/event/decoded" group 1 0 3     # in một nhóm
python -I build/g106/tim_rec.py "$VQSV_GOC/app/modules/event/decoded" op 22           # mọi lệnh của một opcode
grep -rnE "opcode ?[0-9]+|\b[Oo]p[0-9]+[A-Za-z]*\b" --include=*.java "$VQSV_GOC_SRC/main/vqsv" > build/g106/hits.txt   # 1.211 dòng
python -I build/g106/gom_hits.py build/g106/hits.txt 5 9 14                          # gom trace theo opcode
```

## Cấu trúc bản ghi và quy ước chung

```
record { opcode, total_arg_count, short_args[], string_args[{string_index, text}] }
total_arg_count = len(short_args) + len(string_args)    (đúng với mọi bản ghi)
```

- **Khóa sự kiện** = `(scene, room, group)`. `VqsvEventState` giữ mỗi khóa một byte trạng thái, mặc định 0. Các giá trị: 3 = xong (op14, op23); 4 = đóng nhưng còn chạy lại được (op42, op77). `sourceEventStateDispatchable` cho chạy khi trạng thái là 0 hoặc 4; `sourceEventStateInactive` đúng khi trạng thái là 3 hoặc 4.
- **Đích nhảy** (op35, op38, op41, op47, op49, op83, op85, op88) là **số thứ tự bản ghi đếm từ 1** trong cùng nhóm: đích t tức là bản ghi `records[t-1]`. Đích 0 ở op47 nghĩa là không nhảy, chạy tiếp bản ghi kế. Kiểm chứng ở scene1 room0 group3: op38 `'4,8,12'` trỏ tới op4 ở chỉ số 3, 7, 11; op41 `[16]` trỏ tới op3 ở chỉ số 15 ("op41 [16] jump to record 15", `Room0Group3PetOffer`). Ở scene1 room1 group0: op47 `[12,0,0]`, khi thắng bằng cách đánh gục thỏ thì nhảy tới chỉ số 11, câu "Chỉ có thể đến một lần nữa!".
- **Mảng trong chuỗi**: nhiều lệnh truyền danh sách dạng `"18,19,20"` trong `string_args`. Tham số short đầu thường là số phần tử n.
- **Actor -1 = người chơi** (op5, op7, op10, op11, op21, op72).
- **Bản ghi đầu nhóm thường là điều kiện kích hoạt**: op15, op86, op13, op16, op43, op44, op57, op59, op61, op78, op79. Đây là suy ra từ dữ liệu (các opcode này hầu như chỉ đứng ở chỉ số 0 hoặc 1) và từ các `*FreeWorldTrigger`.

## Bảng opcode

Cột "short/str" là dạng hay gặp nhất: số short / số string, kèm số lần (nếu có nhiều dạng thì ghi thêm). Cột "trace" là số dòng grep khớp `opN`/`opcodeN` trong code dịch ngược.

| op | số lần | short/str | nghĩa | tham số | bằng chứng | độ chắc |
|---|---|---|---|---|---|---|
| 1 | 9 | 3/1 | Chữ toàn màn hình nền đen (cảnh mở đầu), chờ phím | s0=10 (chưa rõ), s1=lề x, s2=y; str0=chữ có mã màu `#FFFFFF` | `Scene0IntroScript`: bản ghi 0 → `TextBox.full(30, 90, text, true)`; `Scene1Room0Group0Script` "Mười năm sau" `[10,60,90]` → `full(60,90)`. trace 1 | chắc (s0 chưa rõ) |
| 2 | 109 | 1/3 (108), 1/2 (1) | Hiện actor (bật hiển thị, đặt hướng) | s0=n; str0=id actor, str1=hướng, str2=trạng thái (hầu hết 1) | `VqsvSceneScriptSupport.setActive(ids, dirs)`; trace "op2 show actors ids=[58,59] dirs=[0,2]", "op2 actor12 direction2 state1 visible". trace 8 | chắc (str2 đoán) |
| 3 | 85 | 1/2 | Ẩn actor | s0=n; str0=id, str1=trạng thái (luôn 1 ở ví dụ) | `VqsvSceneScriptSupport.hide`; trace "op3 hide pets ids=[53,54,55] states=[1,1,1]". trace 7 | chắc |
| 4 | 1355 | 2/2 | Thoại có khung, chờ phím | s0=chân dung (-1 không có, 0 Neil, 1 Yafei/Sophie, 2 Silia), s1=bên/kiểu khung (0, 1; -1 là không có bảng tên); str0=tên người nói, str1=lời | `TextBox.dialog(font, speaker, text, mode, portrait)`, `TextBoxRenderer.renderDialogFrame/renderDialogPortrait`. Thống kê người nói theo (s0,s1) ở mục dưới. trace 23 | chắc cho tên và lời; **chưa chắc** thứ tự s0/s1 (xem mục "op4") |
| 5 | 131 | 5/0 | Hiệu ứng sprite ngắn (sprite 259) trên actor hoặc tại tọa độ | s0=kiểu (0 = trên người chơi; 1 = trên actor, hoặc tại (x,y) nếu x hoặc y ≠ 0), s1=id actor, s2=id hoạt ảnh, s3=x, s4=y | `VqsvSourceEffects.op5ActorEffect` (thêm `TempSprite` sống 120 tick). trace 136 | chắc |
| 6 | 29 | 4/0 | Chuyển sang phòng hoặc cảnh khác | s0=scene, s1=room, s2=id actor cửa vào (đặt người chơi cạnh actor này; bỏ qua khi lệnh op21/op22 đứng ngay trước đã cho tọa độ), s3=0 (1 lần bằng 1, chưa rõ) | `BichThuyHubRuntime.forceRoom` → `markWorldTransition(s,r,actor)`, `loadWorldRoom`, `placePlayerAtTransitionActorApprox`; `Sc8TomasPortalRuntime.transfer` "op22/opcode6". trace 24 | chắc (s3 chưa rõ) |
| 7 | 100 | 1/3 | Đặt hướng (và trạng thái) cho actor, chờ hết một vòng hoạt ảnh | s0=n; str0=id (-1 = người chơi), str1=trạng thái (gần như luôn 0), str2=hướng 0..3 | `BichThuyHubRuntime.SourceOpcode7Action(record, ids, states, directions)`: chờ `consumeCycleComplete`, khung cuối, hoặc quá 45 tick. trace 4 | chắc vừa: `Room0Group6Start` hiểu str2 là trạng thái chứ không phải hướng |
| 8 | 33 | 2/0 | Đặt vị trí người chơi, không dời camera | s0=x, s1=y | `BichThuyHubRuntime.setPlayerPositionFromSourceOp8`. trace 6 | chắc |
| 9 | 179 | 6/0 | Hiệu ứng màn hình; s0 chọn loại | s0=id: 1 = hiện dần từ màu (alpha 255→0), 2 = tối dần về màu, 10 = chớp (s1=giới hạn, s2=kiểu), 12/13 = sọc chuyển cảnh (s1..s5 = tổng, bước, rộng, trên, dưới), 16 = hạt (s1=0 tuyết/hạt thường, 1 hoặc 2 = hạt lửa, còn lại = tắt; s2×10 = số hạt, tối đa 180), 17 = vòng tròn (`startCircle(s1,s2,s3,s4,s5)`), 19/20 = chuyển cảnh từng điểm ảnh, 14/15 = chưa chuyển. Màu = `(s2&0xFF)<<16 \| (s3&0xFF)<<8 \| (s4&0xFF)` | `VqsvSourceEffects.op9SourceEffect`, `ScreenEffect.startFade/startFlash/startBars/startCircle/startPixelTransition`. Tần suất s0: 2 (63), 1 (55), 10 (40), 16 (9), 17 (4), 19 (2), 20 (2), 13 (2), 15 (1), 12 (1). trace 143 | chắc (14, 15 chưa rõ) |
| 10 | 153 | 1/4 | Cho actor đi theo một hướng trong N tick | s0=n, hoặc -1 = người chơi; str0=id (khi s0=-1 thì là 0 hoặc 1, bị bỏ qua), str1=hướng, str2=tốc độ (px/tick), str3=số tick | `Op10PlayerTimedAction(dir, speed, remaining)`; trace "op10 player direction1 speed4 duration4" khớp `[-1] ['0','1','4','4']`. s0 bằng -1 ở 71 lần. trace 74 | chắc |
| 11 | 70 | 8/0 | Camera: theo actor, lia tới actor, hoặc lia tới tọa độ | s0=240, s1=320 (khung nhìn); s2=kiểu (0 = actor, 1 = tọa độ); s3=id actor (-1 = người chơi); s4=x, s5=y (khi kiểu 1); s6=1 lia hoặc theo, 0 đặt ngay; s7=tốc độ (0 = bám theo actor) | `Scene0IntroScript`: `[..,1,-1,190,0,0,0]` → `setCameraCenter(190,0)`; scene0 room1: `[..,0,30,0,0,1,0]` → `followActor(30)`; `BichThuyHubRuntime.SourceActorCameraPan(actor, speed)`, `CameraPan`. trace 1 | chắc vừa (s6 đoán) |
| 12 | 115 | 1/0 | Chờ N tick | s0=số tick (15 gặp 79 lần) | `Delay(15)` trong `Scene0IntroScript`; trace "op12 wait15". trace 5 | chắc |
| 13 | 118 | 4/0 | Kích hoạt khi người chơi bước vào hình chữ nhật | s0=x, s1=y, s2=rộng, s3=cao | `Op13FreeWorldTrigger.tryTrigger` → `playerIntersectsSourceRect`. trace 23 | chắc |
| 14 | 296 | 0/0 | Kết thúc nhóm, đánh dấu nhóm hiện tại **xong** (trạng thái 3, không chạy lại) | (không) | `VqsvEventState.op14CompleteEvent` → 3. trace 181 | chắc |
| 15 | 123 | 3/0 | Điều kiện: nhóm khác đã đóng (trạng thái 3 hoặc 4); chưa đạt thì nhóm này không chạy | s0=scene, s1=room, s2=group | `VqsvEventState.op15CheckEventState`; `Room0Group3PetOffer.tick`: chưa đạt thì chỉ cho người chơi đi lại. trace 34 | chắc |
| 16 | 55 | 1/0 | Kích hoạt khi người chơi nhấn nút hành động trước actor | s0=id actor | `ActorInteractionFreeWorldTrigger` "op16 wait actor=… game.k.u emulated by key0". trace 7 | chắc |
| 17 | 77 | 3/0 | Thêm hoặc bớt vật phẩm túi, hiện hộp "Đạt được/Mất" | s0=0 thêm, khác 0 bớt; s1=id vật phẩm; s2=số lượng | `VqsvSourceOps.op17Item`. Phần vượt sức chứa túi được chuyển sang kho nguyên liệu: đây là luật thêm của bản rebuild ("UNIFIED-DESIGN"). trace 63 | chắc |
| 18 | 2 | 3/0 | Thêm hoặc bớt nguyên liệu | s0=0 thêm, 1 bớt; s1=id nguyên liệu; s2=số lượng | `VqsvSourceOps.op18Material` ("aq.c[3]"). trace 9 | chắc |
| 19 | 7 | 2/0 | Phần thưởng đặc biệt (trứng, vật phẩm đặc biệt) | s0=id phần thưởng (0 = trứng: kích hoạt ấp), s1=số lượng | `VqsvSourceOps.op19SpecialReward`. trace 24 | chắc |
| 20 | 28 | 2/1 | Thêm hoặc bớt vật phẩm nhiệm vụ (lưu là cờ thế giới) | s0=0 thêm, 1 bớt; s1=id cờ; str0=tên vật phẩm ("Quả may mắn", "Công cụ") | trace "op20 [1,7] consume world flag7" (`NiemThoC4Runtime`: `sourceWorldFlags.remove(7)`), "Edern rescue op20 add flag3". trace 2 | chắc vừa |
| 21 | 5 | 7/0 | Chuẩn bị điểm vào cho lệnh op6 kế tiếp (dạng của phần mở đầu) | s0=1; s1=0 hoặc 1 (chưa rõ); s2=id actor (-1 = dùng x,y); s3=x; s4=y; s5=240, s6=320 | `Scene0IntroScript`: `[1,1,-1,199,79,240,320]` + op6 `[1,3,0,0]` → `prepareTransition(199,79,240,320)`, `markWorldTransition(1,3,0)`. Không có trace | đoán (khớp từng bản ghi ở 3/5 lần) |
| 22 | 25 | 6/0 | Chuẩn bị điểm vào cho op6 hoặc op76 kế tiếp | s0=1 (1 lần bằng 0); s1=hướng người chơi; s2=x; s3=y; s4=240, s5=320 | `Sc8TomasPortalRuntime.transfer(…, x, y, dir)` "op22/opcode6": `[1,0,262,262,240,320]` → x=262, y=262, dir=0; `T42To48EpilogueRuntime` `[1,2,192,224]` → dir=2. trace 13 | chắc (s0 chưa rõ) |
| 23 | 33 | 3/0 | Đánh dấu một nhóm **khác** là xong (trạng thái 3) | s0=scene, s1=room, s2=group | `VqsvEventState.op23MarkEventComplete`. trace 46 | chắc |
| 24 | 14 | 3/0 | Rung khung nhìn | s0=kiểu, s1=mẫu (chỉ hỗ trợ 2 = [-5,10,-5]), s2=số lần lặp | `VqsvSourceEffects.op24ViewportShake`, `ScreenEffect.startShake` (mẫu khác 2 thì ném lỗi). trace 18 | chắc |
| 25 | 3 | 1/0 | Đặt cờ `game.c.f` = (s0 == 0) | s0 | `VqsvSourceEffects.op25SetGameFlag`; được lưu vào save là `sourceGameCF`. Cờ dùng để làm gì: chưa rõ | chắc về cơ chế; công dụng chưa rõ |
| 29 | 26 | 1/5 | Dời actor theo bước mỗi tick | s0=n; str0=id; str1=dx; str2=dy; str3, str4=bộ đếm tick (mỗi tick: nếu còn bộ đếm nào > 0 thì cả hai cùng giảm 1, x += dx, y += dy) | `Move(ids, dx, dy, tx, ty)`, khớp từng bản ghi trong `Scene0IntroScript`. Không có trace | chắc |
| 30 | 8 | 1/3 | Dịch chuyển actor qua từng điểm, mỗi tick một điểm | s0=n; str0=danh sách x của từng actor, cách nhau bằng `#`; str1=danh sách y; str2=id | `Path(ids, xs, ys)`, khớp `Scene0IntroScript`. Không có trace | chắc |
| 31 | 11 | 3/0 | Thêm hoặc bớt tiền | s0=0 thêm, 1 bớt; s1=0 kim tiền, 1 huy hiệu (tiền tệ); s2=số lượng | `VqsvSourceOps.op31CurrencyReward` (tổ hợp khác thì ghi UNKNOWN). trace 32 | chắc |
| 32 | 110 | 2/0 | Kiểu trận cho trận kế tiếp | s0=battleMode, s1=backgroundMode; `[0,2]` gặp 87 lần | `VqsvBattleEventDescriptor.op32Mode` → `BattleRequest.Mode(battleMode, backgroundMode)`. trace 12 | chắc về vị trí; ý nghĩa từng giá trị chưa rõ |
| 33 | 6 | 1/0 | Làm mới bản đồ hoặc sprite | s0=kiểu 2 hoặc 3 | trace "op33 mode=… map/sprite refresh owned continuously by PC renderer" (bản PC bỏ qua). trace 5 | chưa rõ |
| 34 | 1 | 5/0 | Hiện ảnh nền minh họa cốt truyện | `[1,0,70,0,0]`: ảnh `ikon_2`, góc trên trái (0,70) | `BichThuyHubRuntime`: `effect.startStoryBackdrop("ikon_2", 0, 70, 10)` | đoán (chỉ 1 mẫu: ảnh = ikon_(s0+1)?, x=s1, y=s2) |
| 35 | 15 | 2/3 | Hộp chọn, nhảy theo lựa chọn | s0=số lựa chọn; s1=0 hoặc 2 (chưa rõ, có thể là lựa chọn khi bấm Quay lại); str0=nhãn cách nhau dấu phẩy; str1=đích nhảy cho từng lựa chọn; str2=câu hỏi (có thể rỗng) | `Room0Group3PetOffer`: "Có, Không" + `'6,2'` → Có thì op87 (chỉ số 5), Không thì quay lại. trace 4 | chắc (s1 chưa rõ) |
| 36 | 5 | 7/0 | Tặng pet (thêm vào đội, đầy thì vào kho) | s0=0; s1=loài; s2=cấp; s3=phẩm chất; s4=tính cách; s5=kỹ năng A; s6=kỹ năng B | `VqsvSourceOps.op36PetReward` → `PetSourceAdapter.create(slot, species, level, quality, nature, skillA, skillB)`, `BattleOutcomeEngine.decideCatchStorage`. trace 10 | chắc |
| 37 | 43 | 3/0 | Đối thủ cho trận kế tiếp: một pet | s0=loài, s1=cấp, s2=tính cách | `VqsvBattleEventDescriptor.op37Encounter`, `BattleRequest.Encounter(species, level, nature)`; scene4 room2 group3 `[21,23,3]` = `SCENE4_ROOM2_GROUP3_ATAI {21,23,3}`. trace 11 | chắc |
| 38 | 1 | 0/2 | Chờ người chơi chọn một trong các actor, rồi nhảy | str0=id actor, str1=đích nhảy tương ứng | `Room0Group3PetOffer` "op38 wait pets=[53,54,55] branches=[4,8,12]". trace 3 | chắc |
| 39 | 3 | 0/0 | Hồi đầy HP và PP cho cả đội | (không) | `VqsvSourceEffects.op39RefreshPets` ("game.c case39 -> game.g.z[i].I()"). trace 7 | chắc |
| 40 | 150 | 0/1 | Hộp thông báo nhiệm vụ (taskTip), chờ phím | str0=chữ | `TextBox.taskTip`; `Scene1Room0Group7DodoScript.startTaskTip`. trace 14 | chắc |
| 41 | 7 | 1/0 | Nhảy không điều kiện | s0=đích (đếm từ 1) | `Room0Group3PetOffer` "op41 [16] jump to record 15". trace 1 | chắc |
| 42 | 128 | 0/0 | Kết thúc nhóm, nhóm **còn chạy lại được** (trạng thái 4) | (không) | `VqsvEventState.op42RepeatEvent` → 4; trace "opcode42 barrier closed", "op42 repeatable". trace 45 | chắc |
| 43 | 34 | 11/0 | Đầu nhóm **mời nhận** nhiệm vụ phụ | s0=id nhiệm vụ phụ; s1=1 (1 lần bằng 0); s2=scene, s3=room của NPC; s4=id actor NPC; s5,s6,s7=khóa sự kiện điều kiện (scene, room, group; `0,0,-1` hoặc `0,0,0` khi không có); s8=loại điều kiện (-1, 1, 3, 5: chưa rõ); s9, s10=0 | 30 id khác nhau (0..29). Vị trí nhóm trùng 30/30 với `bqTask.first[id]`. `QuestEngine` "bqTask ap[1]=[1,0,9] opcode43 available branch task1"; dấu "!" trên đầu NPC (`QuestMarker(actor, 7)`). trace 6 | chắc với s0, s2..s4; đoán với s5..s8 |
| 44 | 31 | 12/0 | Đầu nhóm **trả** nhiệm vụ phụ | s0=id; s1=1; s2, s3=scene, room; s4=actor NPC; s5..s7=khóa sự kiện điều kiện; s8=loại mục tiêu; s9, s10=tham số mục tiêu; s11=0 (1 lần bằng 1) | 30 id, trùng 30/30 với `bqTask.second[id]`. Nhiệm vụ 0 `[…,0,1,23,0]`: "objective … game.j.a(1,23)!=2", tức phải có pet loài 23. Nhiệm vụ 29 `[…,3,5,20,0]`: "op44 item5x20", tức phải có 20 vật phẩm 5. trace 5 | chắc với s0..s4; loại mục tiêu: 0 = pet (s9 = loại sổ, s10 = loài), 3 = vật phẩm (s9 = id, s10 = số lượng). Các loại 1, 2, 4, 6 chưa rõ |
| 45 | 55 | 1/1 | Đặt tiến độ nhiệm vụ chính và hiện taskTip | s0=chỉ số nhiệm vụ chính (0..48); str0=chữ | `BichThuyHubRuntime.Lines`: op45 → `sourceSetMainTaskProgress(side)` + `TextBox.taskTip`. Giá trị s0 phủ đủ 0..48. trace 50 | chắc |
| 46 | 9 | 0/1 | Hỏi lưu game "Bạn có muốn lưu trữ không?" | str0=câu hỏi | `VqsvSavePromptBlocking`, `VqsvRoom1Group1SavePromptWrapper`. trace 23 | chắc. **Bỏ** theo quy tắc 2 (game tự lưu). Có thể dùng làm điểm tự lưu |
| 47 | 110 | 3/0 | Rẽ nhánh theo kết quả trận | s0..s2 = đích cho kết quả 0, 1, 2 (0 = chạy tiếp bản ghi kế). Kết quả: thắng → 0, hoặc `captureSuccessResultIndex` nếu bắt được; thua → `playerDefeatResultIndex` (thường là 1, trận C4 là 2) | `BattleFlowEngine.decideBranch`, `BattleOutcomeEngine.winResultIndex/loseResultIndex`, `VqsvBattleEventDescriptor.op47BranchTargets`. trace 43 | chắc |
| 48 | 12 | 6/1 | Hộp chữ cốt truyện ở vị trí tùy ý | s0=10 (chưa rõ, giống op1); s1=x; s2=y; s3=rộng; s4=cao; s5=1 chờ phím, 0 không chờ; str0=chữ | `Scene0IntroScript` `[10,10,270,220,50,0]` → `TextBox.box(10,270,220,50,…,false)`; `BichThuyHubRuntime` `[10,20,220,200,40,1]` → `box(20,220,200,40,…,true)`. trace 1 | chắc (s0 chưa rõ) |
| 49 | 30 | 4/4 | Hộp mời nhận nhiệm vụ phụ (Tiếp nhận/Từ chối) kèm phần thưởng hiển thị | s0=loại thưởng (0 vật phẩm, 1 nguyên liệu, 2 thưởng đặc biệt, 3 biểu tượng cố định, 6 pet); s1=id; s2, s3=-1; str0="xN" số lượng; str1=phụ (rỗng hoặc "0"); str2=đích khi nhận, khi từ chối; str3=nhãn lựa chọn | `VqsvBranchQuestRuntime.accept` "game.e opcode49 accepted branch task"; `VqsvPanelRuntime.openBranchTaskAcceptOption`; `SourceTaskOfferCatalog`. Id nhiệm vụ lấy từ op43 ở đầu nhóm. trace 15 | chắc. Có 6 nhiệm vụ mà phần thưởng hiển thị khác phần thưởng thật (xem `nhiem-vu.md`) |
| 51 | 1 | 5/1 | Hộp chữ không chờ phím | s0=10; s1=x; s2=y; s3=rộng; s4=cao; str0=chữ | `Scene1Room0Group0Script`: `TextBox.box(10, 260, 220, 50, "#1c6c91Tiếng huyên náo...", false)` | chắc vừa (1 mẫu) |
| 52 | 3 | 2/0 | Cờ trận cho trận kế tiếp | s0=lossRule, s1=inputRule | `SCENE1_ROOM1_GROUP0_BUNNY` có `battleFlags {0,1}` khớp op52 `[0,1]` → `BattleRequest.Flags(lossRule, inputRule)`. trace "op52 this.i=true game.c.j=false args=[0,1]". trace 1 | chắc vừa |
| 53 | 7 | 2/1 | Trao huy hiệu (Chương) qua giao diện badge.ui | s0=id huy hiệu 0..6 (id 7 Hoàng Kim không có trong sự kiện); s1=0; str0=mô tả | `VqsvPanelRuntime.openSourceBadgeAward` "game.e opcode53 badge.ui award badgeId=", `BadgeProgression.grant`. trace 9 | chắc |
| 54 | 67 | 1/3 | Đội đối thủ nhiều pet cho trận kế tiếp | s0=n; str0=các loài; str1=các cấp; str2=các tính cách | `SCENE7_ROOM6_GROUP5_METERLU {92,37,5, 93,38,5, 94,39,5}` khớp `['92,93,94','37,38,39','5,5,5']`; `sequentialOp54Descriptor`. trace 25 | chắc |
| 56 | 54 | 2/2 | Hiện hoặc ẩn actor mà không chạy hoạt ảnh | s0=0 hiện (có hướng), 1 ẩn; s1=n; str0=id; str1=hướng | `VqsvSourceEffects.op56ActorVisibility`. trace 59 | chắc. Khác op2/op3 ở điểm nào: chưa rõ |
| 57 | 13 | 4/0 | Câu đố đẩy khối (scene 10): kích hoạt khi chạm actor công tắc | s0=actor mục tiêu; s1=x, s2=y (vị trí cổng); s3=actor kích hoạt | `BlcC2Runtime.ResetContract(room, group, targetActor, gateX, gateY, resetX, resetY, triggerActor)`; trace "op57 keyboard-contact trigger=". trace 1 | đoán |
| 58 | 13 | 4/0 | Đặt lại actor về vị trí cho trước (đi kèm op57) | s0=actor mục tiêu; s1=x, s2=y; s3=actor kích hoạt | `BlcC2Runtime.resetActor` "op58 reset actor=". trace 1 | chắc vừa |
| 59 | 4 | 0/1 | Điều kiện: mọi actor trong danh sách có trạng thái khác 0 (đuốc hoặc công tắc đã bật) | str0=id | trace "opcode59 actors0-27 all state nonzero", "op59 torch actor state0->1->2 persistent". trace 5 | chắc vừa |
| 60 | 14 | 1/2 | Đặt trạng thái hoặc hoạt ảnh của actor | s0=n; str0=id; str1=trạng thái | trace "op60 actor31 states1->2 -> op14", "op60 actors=[2..9] states=0". trace 4 | chắc vừa |
| 61 | 4 | 0/1 | Điều kiện: mọi công tắc trong danh sách khác 0 | str0=id | `XhtC1Runtime` "opcode61 switches=… all nonzero". trace 1 | chắc vừa. Khác op59 ở điểm nào: chưa rõ |
| 65 | 1 | 2/0 | Kích hoạt trả phí qua SMS | `[18,19]` | trace "op65 legacy SMS activation classified already-satisfied on PC rebuild; no gameplay gate or charge" | chắc. **Bỏ** (coi như đã đạt) |
| 66 | 5 | 1/0 | Đặt chế độ hướng dẫn hoặc giao diện (`an.U`) | s0=0, 1, 3, 5, 6 | trace "op66 an.U=0" (trận thỏ), "op66 mode5 locks the tutorial command to catch", "op66 mode6 track3". trace 4 | chưa rõ |
| 67 | 61 | 1/0 | Chọn NPC làm đối thủ cho trận kế tiếp | s0=id actor | `VqsvSourceEffects.op67SetBattleActor` (`game.k.v`); `VqsvBattleEventDescriptor.op67ActorId`. trace 17 | chắc |
| 72 | 10 | 0/2 | Hiệu ứng hoạt ảnh trên nhiều actor cùng lúc | str0=id (-1 = người chơi), str1=id hoạt ảnh (thường 7) | trace "op72 ids=[49,68] animations=[7,7]", "op72 actors65-73 anim7". trace 6 | chắc vừa |
| 76 | 1 | 3/0 | Chuyển sang cảnh khác (đi tàu), điểm vào lấy từ op22 đứng trước | `[4,0,0]`: s0=scene, s1=room, s2=0 | `NguyenMocC4DockRuntime` "op22=[1,2,48,160,240,320] opcode76=[4,0,0] … destination=[4,0]". trace 3 | đoán (khác op6 ở điểm nào: chưa rõ) |
| 77 | 6 | 3/0 | Đóng một nhóm **khác** ở trạng thái 4 | s0=scene, s1=room, s2=group | `VqsvEventState.op77RetireEvent`. trace 7 | chắc |
| 78 | 2 | 0/3 | Điều kiện: nhiều nhóm cùng đã xong | str0=các scene, str1=các room, str2=các group (bộ ba theo cột) | trace "op78 guardians=[10:11:g0,10:12:g1,10:0:g1]" khớp `['10,10,10','11,12,0','0,1,1']`. trace 1 | chắc vừa |
| 79 | 1 | 4/0 | Điều kiện kèm tương tác: nhóm (s0,s1,s2) đã xong, rồi chờ người chơi nói chuyện với actor s3 | `[4,5,18,34]` | `NiemThoC2Runtime`: Jones (actor 34) mở `JonesExchange` khi `complete(4,5,18)`. Không có trace | đoán |
| 80 | 3 | 1/0 | Đồng hồ đua (scene3 room7) | s0=0 đếm ngược rồi bắt đầu tính giờ; 1 dừng giờ và chấm hạng | `NguyenMocC4RaceRuntime` "op80[0] countdown=4", "op80[1] elapsedMs=… tier=". trace 3 | chắc vừa |
| 82 | 3 | 1/1 | Ghi nhớ trạng thái và vị trí actor để giữ qua lần tải phòng sau | s0=n; str0=id | `BichThuyHubRuntime.commitSourceActorStates` "op82 actor state committed". trace 3 | chắc vừa |
| 83 | 1 | 2/0 | Hỏi Có/Không rồi nhảy | `[5,8]`: Có → đích 5, Không → đích 8 | scene4 room5 group15 (Jones đổi trứng). Không có trace. `JonesExchange` viết lại thành menu 4 lựa chọn | đoán |
| 84 | 2 | 3/2 | Thoại có số chèn vào lúc chạy (`%s`) | s0=chân dung, s1=bên (như op4); s2=loại bộ đếm (1 = số lượt đua đã chạy và lượt còn lại; 0 = số loài pet đã có và số loài chưa có, tổng 202); str0=người nói, str1=mẫu chữ | `NguyenMocC4RaceRuntime` `String.format(REPEAT_STATUS, usedCount, remainingUses)`; `NiemThoC2Runtime` "Hiện tại đã tìm được …, còn (202-n)". Không có trace | chắc vừa |
| 85 | 1 | 2/0 | Kiểm tra giới hạn lượt trong ngày, hết lượt thì nhảy | `[4,24]`: đích 24 là câu "Đã đạt mức giới hạn trong hôm nay". s0=4 có thể là số lượt tối đa | scene3 room7 group1. Bản rebuild dùng 5 lượt mỗi khung thời gian (`RepeatableEconomyService.windowStatus(…, 5, …)`), không lấy s0 | đoán |
| 86 | 9 | 3/0 | Điều kiện: nhóm khác **xong hẳn** (trạng thái == 3, không chấp nhận 4) | s0=scene, s1=room, s2=group | `VqsvEventState.op86CheckEventState`; `ActorInteractionFreeWorldTrigger` "op86 gate". trace 5 | chắc |
| 87 | 3 | 8/0 | Chèn pet vào đội tại một vị trí | s0=0 (khác 0 thì UNKNOWN); s1=loài; s2=cấp; s3=phẩm chất; s4=tính cách; s5=kỹ năng A; s6=kỹ năng B; s7=vị trí | `Room0Group3PetOffer.applySourceOp87` ("game.e case87 -> game.j.a(slot,species,level,...)"). Ba pet khởi đầu: `[0,51,7,3,2,30,45,0]`, `[0,16,7,3,2,10,45,0]`, `[0,6,7,3,2,0,45,0]`. trace 3 | chắc |
| 88 | 1 | 2/0 | Đội và kho pet đều đầy thì nhảy | `[17,3]`: đích 17 là câu "Sủng vật đã đầy…"; s1=3 chưa rõ | scene4 room2 group2 (Senta tặng pet); `NiemThoC1Runtime`: `roster.size() >= 6 && PetBankExpansionService.full(…)` → "Sủng vật đã đầy". Không có trace | đoán |

Tổng số lần ở cột 2 cộng lại đúng 4.239.

## op4: thứ tự hai tham số short

Dữ liệu cho thấy s0 chọn **nhân vật có chân dung**, s1 chọn **bên hoặc kiểu khung**. Đếm người nói theo cặp (s0, s1):

| (s0,s1) | số lần | người nói |
|---|---|---|
| (-1,0) | 904 | Neil 196, Trưởng thôn 43, Binh lính Hắc Long 34, Sophie 28, Abra 26… (NPC thường) |
| (0,0) | 270 | Neil 268, Trưởng thôn 1, Gottardo 1 |
| (0,1) | 16 | Neil 16 |
| (1,0) | 73 | Yafei 64, Sophie 9 |
| (1,1) | 54 | Yafei 37, Sophie 17 |
| (2,0) | 24 | Silia 24 |
| (-1,1) | 5 | Neil 4, Yafei 1 |
| (-1,-1) | 9 | "" 7, Sophie 1, "-1" 1 (lời dẫn, không có tên) |

Cách vẽ (`TextBox` và `TextBoxRenderer`): `dialog(font, speaker, text, mode, portrait)`. Có chân dung khi `portrait >= 0` và `mode >= 0`, dùng sprite 323 ở trạng thái `max(0,mode) + portrait*2`. Bảng tên chỉ vẽ khi `mode` bằng 0 (bên trái) hoặc 1 (bên phải).

Hai bản chuyển trong code gốc **ngược nhau**:
- `Sc8C1StoryData.line(rec, portrait=s0, side=s1)`, `Scene1Room0Group0Script.dialogOp4(…, 0, -1)` cho `[-1,0]`: tức `mode=s1, portrait=s0`.
- `BichThuyStoryData.Line(rec, op, side=s0, portrait=s1)`, `Scene1Room0Group7DodoScript.startDialog(…, -1, 0)` cho `[-1,0]`: tức `mode=s0, portrait=s1`.

Cách thứ nhất hợp với dữ liệu hơn. Theo cách đó, các dòng `(-1,-1)` (lời dẫn, tên rỗng) là những dòng duy nhất không có bảng tên, và mỗi nhân vật có 2 trạng thái chân dung (Neil 0 và 1, Yafei 2 và 3, Silia 4). Theo cách thứ hai, 904 dòng NPC thường sẽ không có bảng tên. **Chưa chắc**: cần chụp game gốc một cảnh có `[-1,0]` (ví dụ scene1 room0 group0, Ali) và một cảnh Yafei `[1,1]` để chốt.

## `unknown_ab` và `unknown_skip`

Đây không phải lệnh mà là hai trường số trong phần đầu mỗi phòng: 120 phòng, mỗi phòng một cặp.

- **`unknown_ab` = id bản đồ của phòng.** So với 51 lệnh `definition(scene, room, mapId, actors)` viết cứng trong `vqsv.world.*RoomCatalog`: khớp **51/51**, lệch 0. Giá trị nằm trong 0..101, đúng bằng số bản đồ trong `modules/map/decoded` (102 file `map_N`). Cả 102 giá trị 0..101 đều xuất hiện; 96 giá trị chỉ dùng một lần; giá trị 4 và 77 dùng 5 lần, 21 và 74 dùng 4 lần, 75 và 76 dùng 3 lần. Như vậy có những phòng dùng chung một bản đồ.
- **`unknown_skip`**: phân bố 0 ở 80 phòng, 1 ở 20, 2 ở 16, 3 ở 3, 4 ở 1. Không khớp với số nhóm, số actor hay số tên NPC (`post_actor_strings`). Nghĩa: **chưa rõ**.
- **Code có đọc không: không.** Grep `unknown_?ab|unknown_?skip|unknownAb|post_actor|room_start|block_size` trong `$VQSV_GOC_SRC/main` không ra kết quả nào. `VqsvSceneLoaders`, `WorldRoomCatalog`, `VqsvFreeWorldRuntime` không có dòng nào đọc `.mid`, `event/` hay `scene_`. `WorldRoomCatalog.room(scene, room)` trả về `RoomDefinition` viết cứng, trong đó có `mapId`.
- Kết luận cho importer: lấy `unknown_ab` làm `mapId` của phòng (đã kiểm chứng), bỏ qua `unknown_skip`.

Lệnh kiểm chứng:
```
grep -rhzoE "definition\(\s*-?[0-9]+,\s*-?[0-9]+,\s*-?[0-9]+" "$VQSV_GOC_SRC/main/vqsv/world"/*.java | tr '\0' '\n' | tr -d ' \n' | sed 's/definition(/\n/g' | grep -v '^$' > build/g106/room_map.txt
# rồi so từng (scene,room) với rooms[].unknown_ab: ok 51, bad 0 (thêm 1 dòng -1,-1,100 là phòng mở đầu, không có trong file sự kiện)
```

## Ca kiểm tra

| đầu vào | kết quả theo gốc |
|---|---|
| `VqsvEventState` mới, hỏi `op15Check(1,0,2)` | false (trạng thái 0) |
| `op14Complete(1,0,2)` rồi `op15Check(1,0,2)` / `op86Check(1,0,2)` | true / true |
| `op42Repeat(2,1,4)` rồi `op15Check` / `op86Check` / `dispatchable` | true / false / true (trạng thái 4) |
| `op23Mark(5,6,6)` rồi `sourceEventState(5,6,6)` | 3 |
| op47 `decideBranch(result=0, [12,0,0])` | 12, tức nhảy tới `records[11]` |
| op47 `decideBranch(result=1, [12,0,0])` | 0, tức chạy tiếp bản ghi kế |
| op47 `decideBranch(result=5, [6,6,0])` | 0 (chỉ số bị kẹp về 2) |
| op47 `decideBranch(result=-2, [6,6,0])` hoặc mảng rỗng | -1 (không rẽ) |
| op9 `[2,0,0,0,0,0]` | tối dần về màu 0x000000, alpha bắt đầu từ 0 |
| op9 `[1,0,0,0,0,0]` | hiện dần từ 0x000000, alpha bắt đầu từ 255 |
| op9 `[16,0,80,0,0,0]` / `[16,1,100,…]` / `[16,-1,…]` | 800 → kẹp còn 180 hạt thường / 180 hạt lửa / tắt hạt |
| op9 màu, với s2=0x12, s3=0x34, s4=0x56 | 0x123456 |
| op24 `[0,3,4]` | ném IllegalArgumentException (chỉ mẫu 2) |
| op31 `[0,0,500]` / `[1,1,5]` / `[2,0,1]` | +500 kim tiền / -5 huy hiệu / UNKNOWN, không đổi gì |
| op5 `[0,0,13,0,0]` | hiệu ứng 13 trên người chơi, lệch y = `-max(0, collisionMask[3])` |
| op5 `[1,57,13,0,0]` / `[1,0,7,120,80]` | hiệu ứng 13 trên actor 57 / hiệu ứng 7 tại (120,80) |
| op29 str `['30','-5','1','84','84']` | actor 30 đi 84 tick, mỗi tick x-=5, y+=1 |
| op29 tx=5, ty=0, dx=-26 | 5 tick, mỗi tick x-=26 (điều kiện là `tx>0 \|\| ty>0`, cả hai cùng giảm) |
| op35 `[2,0] ['Có, Không','6,2','']`, chọn Không | nhảy tới `records[1]` |
| op45 `[6] 'Tìm Abra…'` | `mainTaskProgress = 6`, hiện taskTip |
| nhóm scene1 room0 group3, chọn pet 54 rồi "Có" | op87 `[0,16,7,3,2,10,45,0]`: chèn Frog (loài 16, cấp 7) vào vị trí 0, op14 đóng (1,0,3) |

## Bỏ hoặc khác bản gốc

- op46 (hỏi lưu) và op65 (SMS): bỏ theo quy tắc 2. op46 có thể đổi thành điểm tự lưu.
- `scene_13.mib`: luồng SMS bằng Lua, bỏ.
- op17: phần vượt sức chứa túi chuyển sang kho nguyên liệu là thiết kế của bản rebuild ("UNIFIED-DESIGN"), không phải của bản J2ME.
- op85: bản rebuild dùng 5 lượt mỗi khung thời gian, không dùng tham số s0=4.
- Các opcode còn "đoán" hoặc "chưa rõ" (21, 33, 34, 57, 66, 76, 79, 83, 85, 88, s5..s8 của op43, loại mục tiêu 1/2/4/6 của op44, s1 của op35): cần chạy game gốc ở đúng nhóm đó để quan sát.
