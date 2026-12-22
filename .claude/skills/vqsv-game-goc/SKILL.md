---
name: vqsv-game-goc
description: Cách tìm hiểu game VQSV gốc. Bản đồ thư mục dữ liệu, cách dịch ngược và đọc jar, cách chạy game gốc và chụp màn hình, mẫu ghi bằng chứng vào docs/game-goc. Dùng mỗi khi cần biết bản gốc làm thế nào.
---

# Tìm hiểu game gốc

Game gốc ở `$VQSV_GOC` (mặc định `E:/VQSV/VQSV-Liet-Hoa-Rebuild`). **Chỉ đọc**, hook chặn mọi lệnh ghi.

## Có những gì

| Chỗ | Là gì |
|---|---|
| `app/vqsv-liet-hoa-rebuild.jar` | Bản rebuild bằng Java 26, khoảng 2.600 class, không làm rối mã. **Nguồn logic chính** |
| `app/vqsv-liet-hoa-rebuild-320x240-crop.jar` | Bản cắt khung 320x240, gần như giống jar trên |
| `app/vqsv-offline.jar` | Bản vá 2 class (`GameplayState`, `DesktopCloudSaveState`) để chạy không cần mạng |
| `app/modules/event` | 15 cảnh `scene_N.mid` và `worldEvt.mid`. Đã giải mã 14 cảnh ra JSON: `rooms[]`, `string_pool[]` (có thoại), danh sách lệnh |
| `app/modules/script` | 19 file. Đã giải mã 15: `bTask`, `mTask`, `bqTask` (nhiệm vụ), `npcDialog`, `petArea` (vùng gặp pet), `bufDebuf`, `effect`, `speffect`, `sprite`, `pos`, `cpos`, `chs`, `db`, `blood`, `backPic`. Chưa giải mã: `battleNpc`, `layer`, `media`, `petRide` |
| `app/modules/map` | 102 bản đồ, đã giải mã ra JSON |
| `app/modules/mod` | `modInfo` và 7 mod, đã giải mã ra JSON |
| `app/modules/ui` | 42 bố cục UI, đã giải mã ra JSON |
| `app/modules/img`, `tex` | 308 và 25 ảnh, đã có PNG |
| `app/modules/spr` | 325 sprite `spr_N_all(r)`, **chưa giải mã**. Cách đọc nằm trong code Java (tìm class đọc file `spr_`) |
| `app/modules/sound` | 7 file `.mid` |
| `app/modules/root_misc` | Class J2ME gốc đã bị làm rối mã (`a.class`, `aa.class`...). Chỉ đọc khi jar rebuild không có câu trả lời |

Các package đáng chú ý trong jar: `vqsv.battle` (`battle.ai`, `battle.trait`, `battle.data`, `battle.model`), `vqsv.pet`, `vqsv.pet.data`, `vqsv.status`, `vqsv.quest`, `vqsv.world.event`, `vqsv.progression`, `vqsv.inventory`, `vqsv.charm`, `vqsv.fashion`, `vqsv.battlepass`, `vqsv.save`, `vqsv.data.unified`, `vqsv.resource`, `vqsv.text`.

**Bỏ, không nghiên cứu:** `vqsv.pvp`, `vqsv.session`, `vqsv.integrity`, cloud save.

## Lệnh

```
bash tools/goc.sh oracle tools/oracle/KhacHe.java   # bộ đối chiếu: chạy file .java gọi thẳng class gốc (Java 26 kèm sẵn, không mở giao diện), in JSON
bash tools/goc.sh giai-ma        # dịch ngược jar ra $VQSV_GOC_SRC/main và /offline (Vineflower). Chạy một lần
bash tools/goc.sh tim <mẫu>      # grep trong code đã dịch ngược
bash tools/goc.sh chay           # mở game gốc ở chế độ offline, chạy nền (dùng VQSV_JAVA nếu có, không thì dùng Java 26 kèm trong game gốc; save riêng ở build/goc-home)
bash tools/goc.sh chup <tên>     # chụp màn hình vào docs/game-goc/anh/<tên>.png
bash tools/goc.sh dung           # tắt game gốc
```

Đọc dữ liệu JSON lớn: dùng `python -I -c "import json; ..."` để đếm và lọc, đừng `cat` cả file.

## Cách trả lời một câu hỏi

1. Tìm tên class: `bash tools/goc.sh tim "class .*Damage"` hoặc `grep -rl` trong `$VQSV_GOC_SRC/main/vqsv/<package>`.
2. Đọc theo luồng gọi, từ điểm vào (ví dụ hàm tính sát thương) đi xuống. Ghi lại hằng số và các nhánh điều kiện.
3. Đối chiếu với dữ liệu: các số trong code lấy từ file nào trong `modules`.
4. Nếu được, xác nhận bằng cách chạy game gốc và chụp màn hình.

## Mẫu `docs/game-goc/<chủ-đề>.md`

```
# <chủ đề>
Nguồn: <class.method gốc> | <file dữ liệu> | <ảnh>
Độ chắc: chắc | chưa chắc (lý do)

## Tóm tắt
## Logic (mã giả)
## Hằng số và bảng
## Ca kiểm tra
| đầu vào | kết quả theo gốc |
## Bỏ hoặc khác bản gốc
```

Bản đồ code tổng quát nằm ở `docs/game-goc/ban-do-code.md`. Mỗi package ghi một dòng: package làm gì, class chính, dùng lại hay bỏ.
