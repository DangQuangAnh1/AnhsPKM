---
name: vqsv-import
description: Cách chuyển từng loại dữ liệu game VQSV gốc (thoại, nhiệm vụ, pet, kỹ năng, vật phẩm, bản đồ, ảnh, sprite, UI) sang Content của game mới bằng dotnet/Vqsv.Importer. Dùng khi viết hoặc sửa importer.
---

# Nhập dữ liệu

## Lệnh

```
dotnet run --project dotnet/Vqsv.Importer -- tat-ca          # nhập lại toàn bộ
dotnet run --project dotnet/Vqsv.Importer -- <loai>          # thoai | nhiem-vu | pet | ky-nang | vat-pham | ban-do | anh | sprite | ui
dotnet run --project dotnet/Vqsv.Importer -- kiem            # chỉ kiểm tra tham chiếu, không ghi file
```

Importer đọc `$VQSV_GOC/app/modules`. Có thể gọi logic đọc file của bản gốc (xem code dịch ngược trong `vqsv.resource`, `vqsv.data`) bằng cách viết lại bằng C#.

## Từng loại

| Loại | Nguồn | Ra | Ghi chú |
|---|---|---|---|
| Thoại | `event/decoded/*.json` → `string_pool` | `Content/thoai/<cảnh>.json` | Giữ nguyên văn, có mã ổn định `<cảnh>.<room>.<chỉ số>`. Bỏ các chuỗi tọa độ hay danh sách số, chúng là tham số lệnh |
| Sự kiện | `event/decoded` | `Content/su-kien/` | Xem skill `vqsv-event` |
| Nhiệm vụ | `script/decoded/mTask`, `bTask`, `bqTask` | `Content/nhiem-vu/` | Đếm và báo số nhiệm vụ chính, phụ |
| Pet, kỹ năng, trạng thái | `vqsv.pet.data`, `vqsv.battle.data`, `script/bufDebuf`, `petArea` | `Content/pet/`, `ky-nang/`, `trang-thai/` | Nếu dữ liệu nằm trong code Java (bảng hằng số) thì chuyển sang JSON |
| Bản đồ | `map/decoded/*.json` (102 file) | `Content/ban-do/` | Lớp ô, vùng va chạm, điểm dịch chuyển, NPC. Unity dựng Tilemap từ đây sau |
| Ảnh | `img`, `tex` (đã là PNG) | `Content/anh/img_N.png` | Chép nguyên byte (giữ palette, tRNS). Không đổi điểm ảnh |
| Sprite | `spr/original` (325 file) + `script/original/sprite.mid` | `Content/sprites/spr_N.json` (ảnh dùng `Content/anh/`) | Đã có `SpriteNhap` (G0-04, khớp golden). Còn thiếu: `fallbackImageMappings` cho 20 hàng `[-1,-1]`, hàng 248 thiếu img_239, sprite Cầu Vồng/V4/viết cứng. Bản đồ: `BanDoNhap`, ra `Content/maps/map_N.json` + `Content/tileset/mod_K.json`, đọc `.mid` gốc (không dùng map/decoded) |
| UI | `ui/decoded` (42 file) | `Content/ui/` | Bố cục tham khảo cho phần hiển thị |
| Âm thanh | `sound/original` (7 file `.mid`) | `Assets/Audio/` | Kiểm tra xem đây là MIDI thật hay chỉ là đuôi `.mid` của game |

Đuôi `.mid` trong game gốc là định dạng dữ liệu riêng của game, không phải MIDI. Riêng với âm thanh thì phải kiểm tra lại.

## Thứ tự làm

Giai đoạn 0 làm trước: 1 bản đồ và 1 sprite có hoạt ảnh, để biết sớm việc nhập ảnh có khả thi không. Sau đó lần lượt: thoại, nhiệm vụ, pet và kỹ năng, phần còn lại của bản đồ, toàn bộ sprite, UI.
