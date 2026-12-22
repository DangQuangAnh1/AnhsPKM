# Backlog

Ký hiệu: `[ ]` chưa làm, `[x]` xong, `[!]` kẹt (xem ket.md), `[cần-unity]` chỉ làm được khi đã có Unity.
Định dạng: `- [ ] Mã [agent] việc. sau: <mã việc phải xong trước>`

## Giai đoạn 0: Chuẩn bị

- [x] G0-01 [kiem-thu] Chạy `bash tools/kiem-tra.sh nhanh`. Kiểm tra hook Claude chặn được việc ghi vào game gốc và chặn `git push`. Nếu có `gitleaks`: bật `git config core.hooksPath .githooks`. Nếu chưa có: không bật (vì hook sẽ chặn mọi commit), ghi "cần cài gitleaks" vào báo cáo, làm tiếp
- [x] G0-02 [khao-co] `bash tools/goc.sh giai-ma`. Viết `docs/game-goc/ban-do-code.md`: mỗi package một dòng (làm gì, class chính, dùng lại hay bỏ)
- [x] G0-03 [khao-co] Tìm class đọc sprite (`spr_`) và bản đồ. Viết `docs/game-goc/dinh-dang-sprite.md` và `dinh-dang-ban-do.md`. sau: G0-02
- [x] G0-04 [nhap-lieu] Thử nhập 1 bản đồ (map_0) và 1 sprite có hoạt ảnh ra PNG + JSON, kèm ảnh xem trước trong build/. Không được thì báo kẹt ngay. sau: G0-03
- [x] G0-05 [lap-trinh-loi] Cài đặt `IRng` (PCG32 hoặc xorshift, có hạt giống) và hàm `Hash(seed, n)`, kèm test. `IRng` nhận nhãn giống `BattleRandom.next(nhãn, 100, trace)` của bản gốc, và có bản `IRng` đọc từ chuỗi số cho trước để chạy file golden
- [x] G0-06 [khao-co] Kiểm tra bộ đối chiếu: `bash tools/goc.sh oracle tools/oracle/KhacHe.java` phải in ra 7 hệ và 7 cặp khắc. Không chạy được thì báo kẹt (G1-02 phụ thuộc vào nó)

## Giai đoạn 1: Dữ liệu và nghiên cứu

- [ ] G1-01 [khao-co] Hệ và khắc chế: đã biết 7 hệ (`PetCombatElement`) và vòng khắc (`BattleUnit.beats`, Thiên Giới là Điện > Quỷ > Phong > Điện). Ghi lại kèm `relationTo` (`relationClass`, `elementFamily` của kỹ năng), hệ số khắc ×3 / bị khắc ×60/100, và lưu JSON từ `tools/oracle/KhacHe.java`. `docs/game-goc/he.md`. sau: G0-06
- [ ] G1-02 [khao-co] Công thức sát thương (`BattleUnit.computeDamage`, mọi nhánh theo kỹ năng), chí mạng, trúng/né, thứ tự lượt, thứ tự và nhãn các lần gọi `BattleRandom`. Đoạn `damage.jitter` đã kiểm bằng bytecode, khớp bản dịch ngược (xem skill `vqsv-battle`), không cần kiểm lại. Ghi cả `damage.debuff` của `planTargetDebuff`. Viết `tools/oracle/SatThuong.java` xuất file golden (đầu vào, chuỗi số, kết quả, trace): mỗi kỹ năng và mỗi cặp hệ ít nhất một ca, cộng vài nghìn ca ngẫu nhiên. `docs/game-goc/tran-dau.md`. sau: G0-06
- [ ] G1-03 [khao-co] Kỹ năng, trạng thái (`bufDebuf`, `vqsv.status`), trait. `docs/game-goc/ky-nang.md`
- [ ] G1-04 [khao-co] AI đối thủ (`vqsv.battle.ai`). `docs/game-goc/ai.md`
- [ ] G1-05 [khao-co] Bắt pet, tiến hóa, dị hóa, ấp trứng, cấp độ và kinh nghiệm. `docs/game-goc/pet.md`
- [x] G1-06 [khao-co] Bảng 72 opcode sự kiện (4.239 lệnh trong `event_groups[].records`): opcode → nghĩa → nghĩa từng tham số → class Java làm bằng chứng. Nghĩa lấy từ chú thích và trace `PORTED source … opN` trong `vqsv.game.*Runtime` (bản gốc không có trình thông dịch opcode chung), không ra mới chạy cảnh. `unknown_ab`, `unknown_skip` là trường ở phần đầu phòng, không phải lệnh: chỉ tra `VqsvSceneLoaders`, `WorldRoomCatalog` có dùng không. Đếm nhiệm vụ chính, phụ, huy hiệu từ `script/decoded` (`mTask`, `bTask`, `bqTask`). `docs/game-goc/lenh-su-kien.md`, `nhiem-vu.md`
- [ ] G1-06b [khao-co] Danh sách các class `vqsv.game.*Runtime`, `*Script`, `*StoryData` và `vqsv.world.*RoomCatalog` theo vùng, kèm số dòng và các phòng `.mid` tương ứng, để chia việc cốt truyện ở giai đoạn 5. Viết riêng `docs/game-goc/vung-thuy-moc.md` cho Thủy Mộc Thôn (cần cho G2-05). `docs/game-goc/vung.md`
- [ ] G1-07 [khao-co] Boss Long Mã: đã có trong code gốc (`vqsv.game.TanNguyetLongMa*`: BossRuntime, BattleMechanics, DefeatCutscene, VictoryRewardRuntime, WorldDecorationRenderer). Ghi cơ chế, phần thưởng, điều kiện xuất hiện, tài nguyên dùng. `docs/game-goc/long-ma.md`. Không được tự thiết kế
- [ ] G1-08 [nhap-lieu] Định dạng dữ liệu trong `Core/Data` + importer: thoại. sau: G0-04
- [ ] G1-09 [nhap-lieu] Importer: pet, kỹ năng, trạng thái, vật phẩm, bảng hệ. sau: G1-01, G1-03, G1-05
- [ ] G1-10 [nhap-lieu] Importer: sự kiện và nhiệm vụ sang ngôn ngữ mới. sau: G1-06
- [ ] G1-11 [nhap-lieu] Importer: toàn bộ bản đồ, ảnh, sprite, UI. Dùng lại `BanDoNhap`/`SpriteNhap`. Thêm `fallbackImageMappings` (20 hàng `[-1,-1]`), hàng 248 thiếu img_239, sprite Cầu Vồng/V4/viết cứng. Sửa lỗi `production/loi/G0-04-1.md` (`int.Parse` chưa bọc). sau: G0-04
- [ ] G1-12 [nhap-lieu] Lệnh `tat-ca` và `kiem`, có báo cáo lỗi. sau: G1-08, G1-09, G1-10, G1-11
- [ ] G1-13 [khao-co] Di chuyển: `WorldEngine.tickMovement`, `resolveTerrainStep` (trượt góc), trượt băng XHT-C3 (`sourceIceCanCarry`), ô nước cần huy hiệu 3. Golden bằng oracle. `docs/game-goc/di-chuyen.md`. sau: G0-03
- [ ] G1-14 [khao-co] Bảng phòng: trích 147 `definition(` trong `*RoomCatalog` và các `tryTransition` trong `<Vùng>Runtime` thành dữ liệu (oracle gọi `WorldRoomCatalog.room(s,r)`), gồm actor, cửa, đích đến. Xuất JSON cho importer. `docs/game-goc/bang-phong.md`. sau: G0-03
- [ ] G1-16 [khao-co] Bộ đối chiếu sự kiện và nhiệm vụ: oracle cho `VqsvEventState`, `BattleFlowEngine.decideBranch`, `BadgeProgression`, `QuestEngine`, xuất golden (ca kiểm tra đã có trong `lenh-su-kien.md`, `nhiem-vu.md`). `docs/game-goc/golden/su-kien/`. sau: G1-06
- [ ] G1-17 [khao-co] Chạy game gốc chốt các opcode còn "đoán": thứ tự s0/s1 của op4 (cảnh Ali scene1 room0 group0 và một cảnh Yafei), op7, op79/83 (4/5/15), op85 (3/7/1), op88 (4/2/2), op57/58 (10/1/1), op76 (3/6/3). Cập nhật `lenh-su-kien.md`. sau: G1-06
- [ ] G1-15 [khao-co] `backPic` và màu nền theo vùng; state 9–12 của sprite nhân vật chính. `docs/game-goc/nen-va-sprite-them.md`. sau: G0-03

## Giai đoạn 2: Lõi và save

- [ ] G2-01 [lap-trinh-loi] Trận đấu 1 đấu 1: công thức, hệ, hạt giống theo lượt. Test đọc file golden của G1-02, phải trùng khớp từng điểm. sau: G1-02, G1-09
- [ ] G2-02 [lap-trinh-loi] Kỹ năng, trạng thái, trait trong trận. sau: G2-01
- [ ] G2-03 [lap-trinh-loi] AI theo bản gốc. sau: G2-02, G1-04
- [ ] G2-04 [lap-trinh-loi] Trạng thái game, lệnh (`ICommand`), đi lại giữa các bản đồ (logic). sau: G1-11
- [ ] G2-05 [lap-trinh-loi] Máy chạy sự kiện và nhiệm vụ, chạy đủ Thủy Mộc Thôn theo `vung-thuy-moc.md`. sau: G1-10, G2-04, G1-06b
- [ ] G2-06 [bao-mat] Định dạng save, ghi an toàn, dự phòng, chống lùi, `ISaveCipher`. Test các kiểu phá save. sau: G2-04
- [ ] G2-07 [lap-trinh-loi] Tự lưu theo các mốc (đổi bản đồ, hết trận, mua bán...) qua Security. Lưu lệnh của lượt ngay lúc chọn, trước khi tính. Test: chọn lệnh A, tắt trước khi tính, mở lại phải ra đúng kết quả của A, không chọn lại được. sau: G2-06
- [ ] G2-08 [lap-trinh-loi] `Vqsv.Sim`: chơi dạng chữ từ đầu tới khi đấu trưởng thôn ở Thủy Mộc Thôn, và chế độ `--mo-phong`. sau: G2-03, G2-05, G2-07
- [ ] G2-09 [kiem-thu] Cổng giai đoạn 2. sau: G2-08

## Giai đoạn 3: Bản chơi thử trên điện thoại

- [ ] G3-01 [lap-trinh-unity] [cần-unity] Tạo dự án Unity 6.3 2D URP ngay trong repo này, cài VContainer và UniTask (ghim phiên bản)
- [ ] G3-02 [bao-mat] [cần-unity] Manifest gỡ INTERNET. Build APK trống, kiểm tra bằng aapt
- [ ] G3-03 [bao-mat] [cần-unity] Kotlin Keystore `ISaveCipher`, xử lý mất khóa, Chuyển máy (PBKDF2-HMAC-SHA256 600.000 vòng, salt 16 byte, AES-256-GCM)
- [ ] G3-04 [lap-trinh-unity] [cần-unity] Màn logic 240×320 dọc (`vqsv.core.GameConfig`), phóng theo bội số nguyên, phần thừa để viền. Tilemap từ Content, nhân vật đi lại, va chạm, nút cảm ứng đặt trong phần viền
- [ ] G3-05 [lap-trinh-unity] [cần-unity] Thoại, chọn pet, màn hình trận đấu
- [x] G3-06 (bỏ) Obfuz dời sang giai đoạn 7, chỉ làm nếu phát hành. Chơi cá nhân thì không bật
- [ ] G3-07 [kiem-thu] [cần-unity] Cổng giai đoạn 3: chơi trọn Thủy Mộc Thôn, tắt app đột ngột rồi mở lại vẫn đúng chỗ, so ảnh chụp với bản gốc

## Giai đoạn 4 đến 7

PM chia nhỏ khi tới, theo kế hoạch: đủ hệ thống, cốt truyện, nội dung thêm, soát bảo mật và đóng gói.

Ghi nhớ khi chia:
- Giai đoạn 4 có trận 2 đấu 2 (`VqsvDoubleBattleRuntime`), có bộ đối chiếu như trận đơn.
- Giai đoạn 5 là phần lớn nhất: chuyển từng vùng từ các class `vqsv.game.*Runtime` theo `docs/game-goc/vung.md` (G1-06b). Mỗi vùng một việc.
