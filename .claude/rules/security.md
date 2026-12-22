---
paths:
  - "Assets/Game/Security/**"
  - "Assets/Plugins/Android/**"
  - "dotnet/Vqsv.Security/**"
---

# Quy tắc cho Security

- Đọc skill `vqsv-security` trước khi sửa.
- Mọi đường đọc save phải có test cho các trường hợp: file bị sửa, bị cắt cụt, bị tráo, bị lùi.
- Không log khóa, mật khẩu, nonce, hay bản rõ của save.
- Không tự viết thuật toán mã hóa. Không dùng `AesGcm` trong code chạy trên máy người chơi.
- Không bao giờ ghi đè save cũ khi đọc thất bại.
