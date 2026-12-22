# Trạng thái

giai đoạn: 1
nhánh: giai-doan-1
đang làm: G1-01 + G1-02 (khao-co)
việc xong gần nhất: cổng giai đoạn 0 ĐẠT (65/65 test, hook 24 ca, gitleaks bật, oracle chạy, nhập thử 102 map + 325 sprite khớp class gốc). Giai đoạn 1 đã xong G1-06
có Unity: không
chạy được game gốc: có (Java 26 kèm trong game, `bash tools/goc.sh chay`)
mốc dừng đang chờ: (không)

## Chỉ đạo của người dùng

- 2026-12-22: Chưa cài Unity, làm trong VS Code trước. Làm hết những việc chưa cần Unity, tới mốc thì dừng.
- 2026-12-22: Bám theo game gốc. Ra lệnh một lần, đừng hỏi lại nhiều.
- 2026-12-22: Mục đích là chơi cá nhân, dùng lại tài nguyên gốc.
- 2026-12-22 (tối): Người dùng đi ngủ. Chạy tới mốc dừng giai đoạn 2, không hỏi lại gì. Dậy là muốn chơi được bản dạng chữ.

## Ghi chú của PM

- G0-02: pet khởi đầu nằm ở `vqsv.integrity.OfficialStarterPetDefinition` (species 68, level 7, quality 2, nature 2, skill 40 và 45). Phải lấy dù package này chỉ tham khảo. Cần cho G2-05, G2-08.
- G0-02: `gameplay.WorldRealtimeClock` đọc giờ thật: Core nhận giờ qua `IClock`.
- G0-02: dữ liệu kèm jar ở `vqsv/data/unified/` (770 file). Importer phải đọc cả chỗ này, trừ `giftcodes`, `pvp-assets`.
- G0-05: có `JavaRandomRng` (LCG của java.util.Random) và `ScriptedRng` (nhận giá trị `return=` trong trace). Bộ đối chiếu G1-02 nên cố định seed hoặc xuất trace để nạp vào hai lớp này.
- Hook chặn mọi lệnh Bash có chuỗi "git" + " push", kể cả trong heredoc: ghi file bằng Write/Edit.
