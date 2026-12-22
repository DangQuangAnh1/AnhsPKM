# Nhật ký tự quyết

Mỗi quyết định agent tự đưa ra khi game gốc và kế hoạch không trả lời được. Nhãn `CHƯA-GIỐNG-GỐC` đánh dấu chỗ khác bản gốc, sau này cần quay lại.

| Ngày | Việc | Quyết định | Vì sao | Bằng chứng |
|---|---|---|---|---|
| 2026-12-22 | khởi tạo | Mã hóa save qua `ISaveCipher`. Trên Android dùng Keystore (Kotlin), không dùng `AesGcm` của .NET | Mono và IL2CPP của Unity có thể không hỗ trợ `AesGcm`. Làm trong Keystore thì khóa không bao giờ rời Keystore | skill vqsv-security |
| 2026-12-22 | khởi tạo | Importer là tool dotnet, không phải script trong Unity Editor | Chưa có Unity, và agent chạy được tool dotnet không cần mở Editor | chỉ đạo của người dùng |
