# Nhật ký tự quyết

Mỗi quyết định agent tự đưa ra khi game gốc và kế hoạch không trả lời được. Nhãn `CHƯA-GIỐNG-GỐC` đánh dấu chỗ khác bản gốc, sau này cần quay lại.

| Ngày | Việc | Quyết định | Vì sao | Bằng chứng |
|---|---|---|---|---|
| 2026-12-22 | khởi tạo | Mã hóa save qua `ISaveCipher`. Trên Android dùng Keystore (Kotlin), không dùng `AesGcm` của .NET | Mono và IL2CPP của Unity có thể không hỗ trợ `AesGcm`. Làm trong Keystore thì khóa không bao giờ rời Keystore | skill vqsv-security |
| 2026-12-22 | khởi tạo | Importer là tool dotnet, không phải script trong Unity Editor | Chưa có Unity, và agent chạy được tool dotnet không cần mở Editor | chỉ đạo của người dùng |
| 2026-12-22 | PM | Cho khao-co làm G1-06 (nghiên cứu, chỉ ghi docs) khi giai đoạn 0 còn chờ G0-03/G0-06 | Không đụng việc giai đoạn 0, tiết kiệm thời gian chạy qua đêm; commit vẫn theo nhánh giai đoạn | chỉ đạo người dùng 22/12 tối |
