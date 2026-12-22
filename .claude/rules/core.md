---
paths:
  - "Assets/Game/Core/**"
  - "Assets/Game/Core.Tests/**"
---

# Quy tắc cho Core

- C# 9, `netstandard2.1`. Không dùng `record struct`, `required`, file-scoped namespace, raw string, hay collection expression.
- Không dùng `UnityEngine`, `System.IO`, `DateTime.Now`, `System.Random`, `Task.Run`, hay biến static chứa trạng thái.
- Ngẫu nhiên đi qua `IRng`. Giờ đi qua `IClock`.
- Logic chuyển từ bản gốc phải có chú thích `// gốc: <class.method>`.
- Mỗi luật chơi có test. Test dùng hạt giống cố định.
