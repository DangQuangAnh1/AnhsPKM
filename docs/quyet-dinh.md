# Nhật ký tự quyết

Mỗi quyết định agent tự đưa ra khi game gốc và kế hoạch không trả lời được. Nhãn `CHƯA-GIỐNG-GỐC` đánh dấu chỗ khác bản gốc, sau này cần quay lại.

| Ngày | Việc | Quyết định | Vì sao | Bằng chứng |
|---|---|---|---|---|
| 2026-12-22 | khởi tạo | Mã hóa save qua `ISaveCipher`. Trên Android dùng Keystore (Kotlin), không dùng `AesGcm` của .NET | Mono và IL2CPP của Unity có thể không hỗ trợ `AesGcm`. Làm trong Keystore thì khóa không bao giờ rời Keystore | skill vqsv-security |
| 2026-12-22 | khởi tạo | Importer là tool dotnet, không phải script trong Unity Editor | Chưa có Unity, và agent chạy được tool dotnet không cần mở Editor | chỉ đạo của người dùng |
| 2026-12-22 | PM | Cho khao-co làm G1-06 (nghiên cứu, chỉ ghi docs) khi giai đoạn 0 còn chờ G0-03/G0-06 | Không đụng việc giai đoạn 0, tiết kiệm thời gian chạy qua đêm; commit vẫn theo nhánh giai đoạn | chỉ đạo người dùng 22/12 tối |
| 2026-12-22 | G1-06 | Giữ đủ 17 huy hiệu (8 gốc J2ME + 9 "unified" id 8..16) | Bản chuẩn là jar rebuild (CLAUDE.md quy tắc 9), `BadgeProgression.BADGE_COUNT = 17`; kế hoạch: mọi thứ khác giữ như cũ | docs/game-goc/nhiem-vu.md |
| 2026-12-22 | G1-06 | Nhiệm vụ phụ id 2, 3, 11, 14, 16, 17: hộp mời (op49) hiện thưởng khác thưởng thật. Importer lấy thưởng thật để trao, và hiện đúng chữ của hộp mời như bản gốc | Game gốc làm vậy: `SourceTaskOfferCatalog` khớp thưởng thật, chữ hộp mời giữ nguyên văn (quy tắc 7) | docs/game-goc/nhiem-vu.md |
| 2026-12-22 | G1-06 | Phòng: `unknown_ab` là `mapId`, bỏ `unknown_skip`; bỏ `scene_13.mib` (Lua nạp tiền SMS) | Khớp 51/51 với `definition(scene, room, mapId)`; `unknown_skip` không được đọc ở đâu; SMS cần mạng/tiền (quy tắc 2) | docs/game-goc/lenh-su-kien.md |
