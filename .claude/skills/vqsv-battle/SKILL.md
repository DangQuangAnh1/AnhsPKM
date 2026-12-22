---
name: vqsv-battle
description: Luật trận đấu của VQSV. Cách chuyển công thức và AI từ bản gốc, khắc hệ, hạt giống ngẫu nhiên theo lượt, cách chạy mô phỏng và so với bản gốc. Dùng khi làm hoặc kiểm tra trận đấu, kỹ năng, trạng thái, AI, bắt pet.
---

# Trận đấu

## Nguồn

Logic lấy từ `vqsv.battle.*` của bản gốc (xem `docs/game-goc/tran-dau.md` do `khao-co` viết). Không còn công thức dự phòng: mọi thứ dưới đây đã đọc được từ code, chỉ cần chuyển nguyên.

**Hệ** (`vqsv.pet.data.PetCombatElement`): Hỏa 0, Mộc 1, Thổ 2, Thủy 3, Điện 4, Quỷ 5, Phong 6.

**Khắc hệ** (`BattleUnit.beats`, khớp lời thoại `BichThuyAmbientData`):
- Địa Giới: Thủy > Hỏa > Mộc > Thổ > Thủy
- Thiên Giới: Điện > Quỷ > Phong > Điện (**không phải** Điện > Phong)
- Khác giới: không khắc.
- `BattleUnit.relationTo`: hệ tấn công lấy `skill.elementFamily` nếu kỹ năng bảng mới (`unifiedV5`) có giá trị, không thì lấy hệ của loài. `relationClass == 2`: pet này khắc được pet thường, còn pet thường không khắc lại được nó.

**Sát thương** (`BattleUnit.computeDamage`, toàn bộ là số nguyên, chia lấy phần nguyên như Java):
- Gốc: `baseAttack()` = công − thủ mục tiêu (`targetDefenseForSourceFormula`), có chiêu bỏ qua một phần trăm thủ.
- Chí mạng: `randomPercent("damage.crit") <= ngưỡng`. Ngưỡng là 5, bằng 30 nếu pet ở dạng cuối của hệ, cộng tốc độ/2 khi tắt bảng kỹ năng mới, cộng thêm theo vật phẩm cầm (form status 4). Chí mạng thì gốc `*3/2`. Số ngẫu nhiên chạy từ 0 đến 99, nên `<= 5` là 6%. Giữ đúng phép so sánh `<=`, đừng "sửa" thành `<`.
- Theo kỹ năng: phần lớn là `gốc * powerPercent / 100`, nhưng có nhiều nhánh riêng theo id kỹ năng (1/7, 2/8/22/28/41/47, 18, 19, 43/49…). Chuyển đủ mọi nhánh.
- Sau đó: `VqsvBattleEffectLogic.planTargetDebuff` (có thể lấy số `damage.debuff`), `applyDamageFormulaHooks`, % sát thương bị động, rồi khắc hệ: khắc `*3`, bị khắc `*60/100`.
- Kết thúc (**đã kiểm bằng bytecode ngày 22/12/2026, khớp bản dịch ngược, không thiếu nhánh**):
  ```
  if (dmg <= 0) dmg = 1;
  else {
    r = randomPercent("damage.jitter");     // luôn lấy số, kể cả khi dmg >= 50
    if ((dmg << 1) / 100 <= 0)              // tức dmg < 50
      dmg += (r > 50) ? 1 : -1;
    if (dmg <= 0) dmg = 1;
  }
  ```

**Ngẫu nhiên**: bản gốc lấy mọi số qua `BattleRandom.next(nhãn, 100, trace)`. Bản thật (`SourceCompatibleBattleRandom`) trả `(nextInt() >>> 1) % 100`, tức 0..99. Nhãn có dạng `damage.crit`, `damage.debuff`, `damage.jitter`, có thể kèm tiền tố từ `randomTraceContext`. Trong một đòn, thứ tự là: crit, rồi các số của kỹ năng và debuff, rồi jitter. Bản C# phải gọi `IRng` **đúng thứ tự và đúng nhãn** như vậy, để có thể đưa cùng một chuỗi số vào cả hai bản.

**Trận 2 đấu 2**: `vqsv.game.VqsvDoubleBattleRuntime`, tạo qua `VqsvBattleRuntimeFactory`. Giai đoạn 2 chỉ cần 1 đấu 1, trận đôi làm ở giai đoạn 4, cũng phải có bộ đối chiếu.

## Xem bytecode gốc

Jar biên dịch cho Java 26 (class bản 70). `javap` của JDK 22 và 23 trên máy báo "Unsupported class file version", còn `runtime/` của game không có `javap`. Cách làm (không sửa jar gốc, chỉ sửa bản chép trong `build/`):

```
mkdir -p build/javap && cd build/javap
unzip -o -q "$VQSV_GOC/app/vqsv-liet-hoa-rebuild.jar" 'vqsv/battle/model/BattleUnit.class'
python -I -c "import sys;p=sys.argv[1];b=bytearray(open(p,'rb').read());b[6:8]=b'\x00\x43';open(p,'wb').write(b)" vqsv/battle/model/BattleUnit.class
"/c/Program Files/Java/jdk-23/bin/javap" -c -p vqsv/battle/model/BattleUnit.class > BattleUnit.txt
```

Dùng khi bản dịch ngược trông lạ (thiếu nhánh, biến lạ) trước khi chuyển sang C#.

## Thiết kế trong Core

```
Assets/Game/Core/Battle/
  BattleState      trạng thái thuần: hai đội, lượt, hiệu ứng, nhật ký
  BattleEngine     Apply(state, action, rng) → state mới + sự kiện. Không có trạng thái riêng
  DamageFormula    chuyển từ gốc, mỗi hằng số có chú thích nguồn
  TypeChart        bảng khắc hệ, nhập từ Content
  Ai/              chuyển từ vqsv.battle.ai
  Traits/          chuyển từ vqsv.battle.trait
```

- Hạt giống: `seedLuot = Hash(seedTran, soLuot)`. Mỗi lượt tạo một `IRng` mới từ hạt giống này. Save lưu `seedTran` và số lượt.
- Khóa lệnh: hạt giống không phụ thuộc lệnh người chơi chọn, nên lệnh của lượt (`LenhLuot`) phải được ghi vào save **ngay lúc chọn, trước khi tính**. Mở lại app giữa lượt thì chạy tiếp đúng lệnh đó, không cho chọn lại. Test: chọn A, tắt trước khi tính, mở lại, phải ra đúng kết quả của A.
- Đơn vị số: dùng đúng kiểu số của bản gốc (`int` hay `float`, chia làm tròn ra sao). Lệch kiểu số là nguồn sai số hay gặp nhất.
- Sự kiện trả ra (đòn đánh, chí mạng, khắc hệ, đổi trạng thái) để phần hiển thị phát hoạt ảnh. Engine không biết gì về hiển thị.

## So với bản gốc: bộ đối chiếu

- `bash tools/goc.sh oracle tools/oracle/<Ten>.java [tham số]` chạy file Java gọi thẳng class gốc bằng Java 26 kèm trong game, không mở giao diện. Mẫu: `tools/oracle/KhacHe.java` (in bảng khắc ra JSON).
- Bộ đối chiếu sát thương: cài `BattleRandom` đọc từ một chuỗi số cho trước, gọi `BattleUnit.setRandomTrace(rng, trace, nhãn)`, dựng hai `BattleUnit`, gọi `computeDamage`, rồi in JSON gồm đầu vào, chuỗi số, kết quả và `trace`. Lưu vào `Assets/Game/Core.Tests/Golden/*.json`.
- Test C# đọc các file golden đó, chạy cùng đầu vào và cùng chuỗi số. **Phải trùng khớp từng điểm**, không có mức sai số cho phép. Lệch thì so `trace` để tìm bước sai.
- Mỗi kỹ năng và mỗi cặp hệ có ít nhất một ca. Thêm vài nghìn ca ngẫu nhiên (hạt giống cố định).
- File `.java` trong `tools/oracle/` là code mới viết để gọi class gốc, không chép code gốc vào.
- `dotnet run --project dotnet/Vqsv.Sim -- --mo-phong <quán chủ> --so-tran 1000` in ra tỷ lệ thắng và sát thương trung bình. Dùng để soát cân bằng cho phần nào phải tự làm.
