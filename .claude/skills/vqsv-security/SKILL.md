---
name: vqsv-security
description: Quy tắc save và bảo mật của dự án VQSV. Định dạng save, mã hóa qua Keystore, ghi an toàn, chống lùi save, manifest, danh sách phải soát trước khi ra APK. Obfuz, che giá trị và giftcode là tùy chọn, chỉ làm khi phát hành. Dùng khi làm hoặc soát bất cứ gì liên quan tới save, khóa, quyền hay đóng gói.
---

# Bảo mật VQSV

Mục tiêu: chặn sửa save và mod APK kiểu phổ thông, không làm lộ khóa và dữ liệu. Không cố chặn người có root và biết dịch ngược. Chuẩn đối chiếu: OWASP MASVS, gồm các nhóm Storage, Crypto, Platform, Code, Resilience, Privacy.

## Định dạng file save

```
magic "VQSV" | phiên bản u16 | số đếm u64 | nonce 12 byte | bản mã | tag 16 byte
AAD = magic + phiên bản + số đếm
bản rõ = JSON trạng thái game (UTF-8), có trường "phienBanDuLieu" để nâng cấp save
```

- Ghi: `save.tmp`, flush rồi fsync. Sau đó xoay vòng `save.bak2` ← `save.bak1` ← `save.dat`, rồi đổi tên `save.tmp` thành `save.dat`.
- Đọc: thử lần lượt `save.dat`, `bak1`, `bak2`. Không đọc được file nào thì báo cho người chơi. Không tạo save mới đè lên, giữ nguyên các file cũ.
- Bộ đếm chống lùi: lưu trong SharedPreferences, tách khỏi file save. Nếu số đếm trong save nhỏ hơn số đã lưu thì ghi nhận lại, vẫn cho chơi.
- Tự lưu: chụp trạng thái ở luồng chính, mã hóa và ghi file ở luồng phụ. Mỗi lúc chỉ có một lượt ghi; lượt sau gộp lại.

## Khóa

- Android: khóa AES-256 trong Keystore, `setUserAuthenticationRequired(false)`, ưu tiên StrongBox nếu máy có. Khóa không xuất ra được.
- Mất khóa (`KeyPermanentlyInvalidatedException`, hoặc khóa không còn): báo "Không mở được save trên máy này", gợi ý nhập file Chuyển máy.
- Chuyển máy: xuất ra file mã hóa bằng mật khẩu người chơi tự đặt. Khóa sinh từ mật khẩu bằng PBKDF2-HMAC-SHA256 với 600.000 vòng (hoặc Argon2id nếu có thư viện đáng tin), salt ngẫu nhiên 16 byte. Đầu file ghi phiên bản định dạng, thuật toán, số vòng và salt, rồi mã hóa nội dung bằng AES-256-GCM. Nhắc xuất file mỗi khi người chơi qua một huy hiệu.

## Trong bộ nhớ

**Tùy chọn, giai đoạn 7, chỉ khi phát hành.** Tiền, huy chương, cấp độ: lưu dạng che giá trị, `giaTri XOR mặtNạ` kèm checksum, đổi mặt nạ mỗi lần ghi. Checksum sai thì đặt lại giá trị từ lần lưu gần nhất.

## Giftcode

**Tùy chọn, chỉ khi phát hành.** Mục đích đã chốt là chơi cá nhân nên mặc định không làm. Nội dung mã là `mã quà | hạn | chữ ký Ed25519`, viết bằng base32. Người chơi nhập bằng cách quét QR hoặc dán chuỗi. APK chỉ chứa khóa công khai. Mỗi máy chỉ nhận một lần (ghi trong save).

## Manifest và build

- `Assets/Plugins/Android/AndroidManifest.xml`: gỡ INTERNET và ACCESS_NETWORK_STATE bằng `tools:node="remove"`. Đặt `android:allowBackup="false"`, `android:debuggable="false"`.
- Tắt Unity Analytics và Cloud Diagnostics.
- IL2CPP, ARM64.
- Tùy chọn khi phát hành (giai đoạn 7): bật Obfuz cho Core và Security rồi chạy lại toàn bộ test; so chữ ký APK lúc mở game, sai thì ghi nhận, không chặn chơi. Không bật Obfuz ở giai đoạn 3.

## Phải soát trước khi ra APK

- [ ] Quyền trong APK: lệnh `aapt dump permissions` không có quyền nào liên quan tới mạng
- [ ] `strings` trên APK không thấy khóa, mật khẩu hay danh sách giftcode
- [ ] (Chỉ khi phát hành) Mở APK bằng jadx: Core và Security đã bị làm rối mã
- [ ] (Chỉ khi phát hành) Ký lại APK rồi chạy thử: bị phát hiện
- [ ] Đã chạy hết các test phá save
- [ ] MobSF không còn lỗi mức cao
- [ ] Gitleaks quét toàn bộ lịch sử git không thấy gì
