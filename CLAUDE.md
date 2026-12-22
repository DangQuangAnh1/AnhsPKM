# VQSV Liệt Hỏa: làm lại

Làm lại game VQSV Liệt Hỏa: C#, chơi offline, ra APK Android. Bám sát game gốc.
Kế hoạch đầy đủ: `E:/VQSV/VQSV-Liet-Hoa-Rebuild/ke-hoach-unity.html`.
Trạng thái hiện tại: `production/trang-thai.md`. Đọc file này trước khi làm gì.

## Đường dẫn

Repo nằm ở `E:/VQSV`. Game gốc (`VQSV-Liet-Hoa-Rebuild/`), bản dịch ngược (`vqsv-goc-src/`) và `vqsv.zip` nằm ngay trong thư mục này nhưng **không thuộc repo**: `.gitignore` đã bỏ qua, chỉ được đọc. Không `git add` chúng, không dùng `git add -A` hay `git add .` khi chưa xem `git status`.

| Biến | Mặc định | Là gì |
|---|---|---|
| `VQSV_GOC` | `E:/VQSV/VQSV-Liet-Hoa-Rebuild` | Game gốc: jar, `app/modules/*/decoded`. **Chỉ đọc, không bao giờ sửa** |
| `VQSV_GOC_SRC` | `E:/VQSV/vqsv-goc-src` | Code Java dịch ngược từ jar gốc (526 file: 524 class của jar chính trong `main/`, 2 của `vqsv-offline.jar` trong `offline/`). **Chỉ đọc**, tạo lại bằng `goc.sh giai-ma -f`. Nằm ngoài repo, không commit |
| `VQSV_JAVA` | (không bắt buộc) | `java` 26. Không đặt thì `goc.sh chay` dùng Java 26 kèm sẵn trong game gốc |
| `UNITY_EXE` | (chưa cài) | Unity 6.3 LTS. Chưa có thì dừng ở các việc cần Unity |

## Cấu trúc

```
Assets/Game/Core/        luật chơi, C# thuần. Không dùng UnityEngine, không I/O, không DateTime.Now
Assets/Game/Core.Tests/  test NUnit của Core
Assets/Game/Security/    định dạng save, mã hóa (C# thuần, khóa lấy qua interface)
Assets/Game/Content/     dữ liệu đã chuyển đổi (JSON), do Vqsv.Importer sinh ra
Assets/Game/Presentation/  phần Unity: bản đồ, UI, âm thanh (cần Unity)
Assets/Plugins/Android/  cầu nối Android Keystore bằng Kotlin (cần Unity)
dotnet/                  project dotnet để build và test mà không cần Unity
  Vqsv.Core  Vqsv.Security  Vqsv.Tests  Vqsv.Importer  Vqsv.Sim
tools/                   goc.sh (game gốc), kiem-tra.sh (cổng kiểm tra), unity.sh
production/              trạng thái, backlog, báo cáo của PM
docs/game-goc/           bằng chứng từ game gốc. docs/quyet-dinh.md: nhật ký tự quyết
```

Core và Security là `netstandard2.1` với `LangVersion 9`, đúng mức Unity hỗ trợ. Không dùng tính năng C# mới hơn.

## Lệnh

```
dotnet build Vqsv.sln
dotnet test Vqsv.sln
dotnet run --project dotnet/Vqsv.Importer -- <lệnh>
dotnet run --project dotnet/Vqsv.Sim                  # chơi thử dạng chữ
bash tools/goc.sh giai-ma | chay | chup <tên> | dung
bash tools/goc.sh oracle tools/oracle/<Ten>.java   # bộ đối chiếu: gọi thẳng class gốc, in JSON
bash tools/kiem-tra.sh                                # cổng kiểm tra: build, test, gitleaks, quyền APK
```

Dùng Bash (Git Bash) cho lệnh shell, không dùng PowerShell, để các lệnh khớp danh sách được phép.

## Quy tắc

1. **Game gốc là chuẩn.** Với mỗi việc, tìm theo thứ tự và dừng ở bậc đầu tiên có câu trả lời:
   (a) dữ liệu trong `$VQSV_GOC/app/modules/*/decoded`,
   (b) code Java trong `$VQSV_GOC_SRC`, chuyển sang C# giữ nguyên logic,
   (c) với phần tính toán: chạy bộ đối chiếu `goc.sh oracle` gọi class gốc, xuất file golden cho test C#,
   (d) chạy game gốc rồi quan sát,
   (e) tự làm, ghi vào `docs/quyet-dinh.md` kèm nhãn `CHƯA-GIỐNG-GỐC`.
2. **Bỏ khỏi bản gốc:** menu lưu tay (game tự lưu), PvP, đăng nhập, cloud save, mọi thứ cần mạng (`vqsv.pvp`, `vqsv.session`, `DesktopCloudSaveState`).
3. **Không hỏi người dùng** trừ các trường hợp ghi trong skill `vqsv-pm`. Thứ tự tự quyết: game gốc, rồi kế hoạch, rồi cách đơn giản và dễ sửa lại nhất, và ghi lại quyết định.
4. Code chuyển từ Java phải có chú thích nguồn: `// gốc: vqsv.battle.BattleActionEngine.resolve`.
5. Không chép nguyên văn code Java vào repo, chỉ viết lại bằng C#. Không commit `$VQSV_GOC_SRC`. Riêng `tools/oracle/*.java` là code mới viết để gọi class gốc, được commit.
6. Không `git push`. Không đọc hoặc in khóa ký APK, mật khẩu.
7. Thoại giữ nguyên văn bản gốc. Chỉ sửa lỗi mã hóa ký tự.
8. Viết test trước cho mọi luật chơi. Ngẫu nhiên chỉ qua `IRng` có hạt giống, gọi đúng thứ tự và nhãn như bản gốc. Phần tính toán chuyển từ code phải trùng khớp từng điểm với file golden, không có mức sai số cho phép.
9. Bản chuẩn là `vqsv.Main` trong `vqsv-liet-hoa-rebuild.jar`, màn logic 240×320 dọc. Jar `-320x240-crop` có cùng class, chỉ khác main class, không dùng làm chuẩn.
10. Mục đích là chơi cá nhân: không làm Obfuz, che giá trị bộ nhớ, so chữ ký APK, giftcode, trừ khi người dùng đổi sang phát hành.
