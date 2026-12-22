---
name: vqsv-event
description: Ngôn ngữ sự kiện và nhiệm vụ mới của VQSV. Cấu trúc dữ liệu sự kiện gốc (phòng, nhóm, 72 opcode), cách lấy nghĩa opcode và cốt truyện từ các class vqsv.game.*Runtime, cách viết và kiểm tra nhiệm vụ. Dùng khi làm máy chạy sự kiện, importer sự kiện, chuyển cốt truyện một vùng, hoặc nội dung nhiệm vụ.
---

# Sự kiện và nhiệm vụ

## Dữ liệu gốc trông thế nào

`$VQSV_GOC/app/modules/event/decoded/`: 13 file `data__event__scene_N.mid.json` (0–12) và một file `scene_13.mib.json` có định dạng khác.

```
file  { format, scene_id, block_count, block_sizes, rooms[] }
room  { room_index, room_name, room_start, string_pool[], actors[],
        event_groups[], unknown_ab, unknown_skip, ... }
group { group_index, scene_id, room_index, world_key, record_count, records[] }
record{ opcode, total_arg_count, short_args[], string_args[{string_index, text}] }
```

- Có 120 phòng, 333 nhóm, 4.239 lệnh thuộc **72 opcode**. Opcode chỉ là số, chưa có tên. Phổ biến nhất: 4 (1.355 lệnh, thoại), 14, 9, 10, 40, 5, 42, 15.
- **`unknown_ab` và `unknown_skip` không phải lệnh.** Đó là hai trường số trong phần đầu mỗi phòng (mỗi phòng một cặp, nên có 120 chỗ). `unknown_skip` gần như luôn bằng 0. Chỉ cần tra xem code đọc phòng có dùng tới chúng không; không dùng thì bỏ qua và ghi lại.
- Nhiệm vụ: `$VQSV_GOC/app/modules/script/decoded/` gồm `mTask` (chính), `bTask`, `bqTask`.

## Logic thật nằm ở đâu

Bản gốc **không có trình thông dịch opcode chung**. Cốt truyện được viết tay theo từng vùng:

- `vqsv.game.*Runtime` (khoảng 62 class, ví dụ `BichThuyHubRuntime`, `NguyenMocC2Runtime`, `Sc8TomasPortalRuntime`, `T42To48EpilogueRuntime`) và các class `*Script`, `*StoryData`.
- `vqsv.world.*RoomCatalog` theo vùng, cùng `WorldEventEngine`, `WorldTalkPromptEngine`, `WorldTransitionEngine`, `world/event/VqsvEventState`.
- Code đọc phòng: `vqsv.game.VqsvSceneLoaders`, `vqsv.world.WorldRoomCatalog`.
- `vqsv.quest`: trạng thái nhiệm vụ.

Riêng `vqsv.game` có 176 file, khoảng 85 nghìn dòng. Đây là phần việc lớn nhất của dự án.

**Lấy nghĩa opcode**: tìm trong code các chú thích và trace dạng `PORTED source WS-3 opcode42 barrier closed`, `op14`, `forced opcode6`:

```
bash tools/goc.sh tim "opcode ?[0-9]+|\bop[0-9]+\b"
```

Hay gặp nhất: op14, op42, op15, op4, opcode6, op54, op23, op47, op13, op56. Opcode nào không thấy trong code thì chạy cảnh có opcode đó trong bản gốc (`goc.sh chay`) rồi quan sát. Bảng kết quả ghi vào `docs/game-goc/lenh-su-kien.md`, mỗi dòng gồm: opcode, nghĩa, ý nghĩa từng tham số, class Java làm bằng chứng, lệnh mới tương ứng.

## Chuyển một vùng

1. `khao-co` đọc các class `*Runtime` và `*RoomCatalog` của vùng, cùng các phòng tương ứng trong `.mid`, rồi viết `docs/game-goc/vung-<ten>.md`: trình tự sự kiện, điều kiện, nhánh, phần thưởng, trận đấu.
2. Lời thoại lấy nguyên văn từ `string_args` và `string_pool`. Trình tự, điều kiện và nhánh lấy theo class Java. **Hai nguồn khác nhau thì class Java là chuẩn**, vì nó là thứ đang chạy.
3. Viết thành sự kiện theo ngôn ngữ mới. Phần nào không diễn đạt được bằng lệnh thì viết thành luật C# trong `Core/` với chú thích `// gốc: vqsv.game.<Class>.<hàm>`, rồi gọi bằng một lệnh có tên rõ ràng. Không thêm lệnh kiểu "chạy code tùy ý".

## Ngôn ngữ mới

JSON, mỗi sự kiện có điều kiện kích hoạt `khi` và danh sách `lenh`. Không cho chạy code tùy ý từ dữ liệu.

```
{ "id": "thuy-moc.sat-hach", "nguon": "scene_1.mid#room3; vqsv.game.<Class>",
  "khi":  { "nhiemVu": "vong-loai", "buoc": 0 },
  "lenh": [
    { "noi": "truong-thon", "loi": "thoai.sat-hach.01" },
    { "chonPet": ["penguin", "la-ech", "rong-bao-boi"] },
    { "dau": "truong-thon-1", "thang": "tiep", "thua": "lam-lai" },
    { "nhiemVuToi": "den-bich-thuy-thanh" } ] }
```

- Trường `nguon` ghi cả phòng trong `.mid` lẫn class Java.
- Mỗi opcode gốc có nghĩa đều có lệnh mới tương ứng trong bảng `lenh-su-kien.md`. Lệnh gốc nào không có lệnh mới tương ứng thì thêm lệnh mới. Không được bỏ âm thầm.
- Lệnh mới đặt tên ngắn, viết tiếng Việt không dấu, dạng camelCase.
- Máy chạy sự kiện nằm trong Core, chạy từng bước, lưu được ở giữa đoạn. Khi tắt app giữa đoạn thoại, mở lại thì chạy lại đoạn đó từ đầu. Phần thưởng có cờ đã nhận, nên không nhận hai lần.

## Kiểm tra

- Lúc nhập: tham chiếu tới thoại, pet, bản đồ, nhiệm vụ đều phải tồn tại. Opcode chưa có trong bảng thì báo lỗi, không bỏ qua.
- Test tự chạy: với mỗi nhiệm vụ chính, giả lập người chơi luôn chọn nhánh đầu tiên và luôn thắng, rồi khẳng định không bị kẹt.
- Với mỗi vùng: đặt trình tự sự kiện của bản mới cạnh trình tự trong `docs/game-goc/vung-<ten>.md` và so thứ tự. Trace `PORTED source …` của bản gốc chỉ nằm trong bộ nhớ (`session.story.trace()`): không có cờ nào ghi nó ra file (`vqsv.movementTrace` và `vqsv.trace.dir` chỉ ghi vết di chuyển). Muốn lấy trace thì tìm cách đọc nó qua bộ đối chiếu `goc.sh oracle`, không ra thì so bằng ảnh chụp.
