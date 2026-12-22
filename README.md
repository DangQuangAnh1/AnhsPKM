# VQSV Liệt Hỏa: làm lại

Làm lại VQSV Liệt Hỏa. Bạn ra lệnh một lần, agent PM điều phối 6 agent con làm việc.

## Cài một lần

Giai đoạn 0 đến 2 **chưa cần Unity**: nghiên cứu game gốc, nhập dữ liệu, lõi trận đấu, save, và bản chơi thử dạng chữ.

| Việc | Lệnh hoặc cách làm | Bắt buộc từ |
|---|---|---|
| .NET SDK 8 trở lên | đã có (.NET 10) | ngay |
| Python 3 | đã có, hook cần | ngay |
| Java 17 trở lên | đã có (Java 23), để dịch ngược jar | ngay |
| Gitleaks | `winget install gitleaks.gitleaks` | ngay (hook trước commit) |
| JDK 26 | Không cần. `tools/goc.sh chay` dùng Java 26 kèm sẵn trong `runtime/` của game gốc. Chỉ đặt `VQSV_JAVA` nếu muốn dùng JDK riêng | không |
| Unity 6.3 LTS kèm Android Build Support | cài qua Unity Hub, đặt biến `UNITY_EXE` | giai đoạn 3 |
| Điện thoại test | bật USB debugging, `adb devices` thấy máy | giai đoạn 3 |
| Khóa ký APK | tự tạo keystore, cất ngoài repo. Đặt các biến `VQSV_KEYSTORE`, `VQSV_KEYSTORE_PASS`, `VQSV_KEY_ALIAS`, `VQSV_KEY_PASS` | giai đoạn 7 |

Đặt biến môi trường ở mức người dùng của Windows (System Properties > Environment Variables), rồi mở lại VS Code.

Nếu thư mục game gốc không nằm ở `E:/VQSV/VQSV-Liet-Hoa-Rebuild`, sửa `env` và `additionalDirectories` trong `.claude/settings.json`.

## Chạy

```
code E:\VQSV                    # mở thư mục này trong VS Code, mở Claude Code
                                 # bật auto mode (Shift+Tab) để không phải duyệt từng lệnh
/vqsv-pm                         # chạy tới hết giai đoạn 2, hoặc tới khi cần thứ bạn phải làm
```

Phiên bị ngắt thì gõ lại `/vqsv-pm`. PM đọc `production/trang-thai.md` rồi làm tiếp.

Đọc `production/bao-cao.md` mỗi khi PM dừng. Bạn trả lời bằng cách:
- `/vqsv-pm tiếp`: làm tiếp sau mốc dừng
- `/vqsv-pm tiếp tới hết`: không dừng ở mốc chơi thử nữa
- `/vqsv-pm <ghi chú>`: ví dụ "đã cài Unity", "đổi cách đánh boss thành ..."

## Chơi thử khi chưa có Unity

```
dotnet run --project dotnet/Vqsv.Sim
```

## Giới hạn

- Mỗi agent chỉ thấy những gì PM giao. Muốn đổi cách làm thì sửa file trong `.claude/`.
- Hook chặn ghi vào thư mục game gốc bằng cách so khớp chuỗi trong lệnh. Cách này chặn được lỗi vô ý, không chặn được lệnh cố tình lách.
- Chỉ dùng cho mục đích chơi cá nhân. Code dịch ngược nằm ngoài repo và không được commit.
