"""Hook PreToolUse: chặn sửa game gốc, chặn push, chặn đụng tới khóa.

Thoát mã 2 kèm lời nhắn trên stderr: Claude Code hủy lệnh và cho agent đọc lý do.
Chặn bằng so khớp chuỗi: đủ để chặn lỗi vô ý, không chặn được lệnh cố tình lách.
"""
import json
import os
import re
import sys

sys.stdout.reconfigure(encoding="utf-8")
sys.stderr.reconfigure(encoding="utf-8")


def chuan(p):
    """Chuẩn hóa đường dẫn để so sánh: chữ thường, dấu /, đổi /e/ thành e:/."""
    p = p.replace("\\", "/").lower().rstrip("/")
    m = re.match(r"^/([a-z])/(.*)$", p)
    if m:
        p = m.group(1) + ":/" + m.group(2)
    return p


def chan(ly_do):
    print("BỊ CHẶN bởi .claude/hooks/chan.py: " + ly_do, file=sys.stderr)
    sys.exit(2)


try:
    du_lieu = json.load(sys.stdin)
except Exception:
    sys.exit(0)

cong_cu = du_lieu.get("tool_name", "")
vao = du_lieu.get("tool_input", {}) or {}
goc = chuan(os.environ.get("VQSV_GOC", "E:/VQSV/VQSV-Liet-Hoa-Rebuild"))
# Bản dịch ngược cũng chỉ được đọc. Tạo lại bằng: bash tools/goc.sh giai-ma -f
goc_src = chuan(os.environ.get("VQSV_GOC_SRC", "E:/VQSV/vqsv-goc-src"))
du_an = chuan(os.environ.get("CLAUDE_PROJECT_DIR", os.getcwd()))
BI_MAT = re.compile(r"\.(keystore|jks)\b|(^|[/\s\"'])\.env(\.|\b)", re.I)

if cong_cu in ("Write", "Edit", "MultiEdit", "NotebookEdit"):
    duong_dan = vao.get("file_path") or vao.get("notebook_path") or ""
    if not os.path.isabs(duong_dan):
        duong_dan = os.path.join(du_an, duong_dan)
    p = chuan(os.path.normpath(duong_dan))
    if p == goc or p.startswith(goc + "/"):
        chan("thư mục game gốc chỉ được đọc. Ghi kết quả vào repo này, ví dụ docs/game-goc/.")
    if p == goc_src or p.startswith(goc_src + "/"):
        chan("bản dịch ngược chỉ được đọc. Muốn tạo lại thì chạy: bash tools/goc.sh giai-ma -f")
    if BI_MAT.search(p):
        chan("không được tạo hay sửa file khóa và file bí mật.")
    sys.exit(0)

if cong_cu in ("Bash", "PowerShell"):
    lenh = vao.get("command", "") or ""
    # chữ thường, dấu /, và đổi mọi đường dẫn dạng /e/... (Git Bash) thành e:/...
    thap = os.path.expandvars(lenh).replace("\\", "/").lower()
    thap = re.sub(r"(^|[\s\"'=(])/([a-z])/", r"\1\2:/", thap)
    if re.search(r"\bgit\s+push\b", lenh):
        chan("không được git push. Người dùng tự push.")
    if re.search(r"\bgit\s+(reset\s+--hard|clean\s+-[a-z]*f|filter-branch|update-ref\s+-d)", lenh):
        chan("lệnh git này xóa mất việc. Dùng git stash hoặc tạo nhánh mới.")
    # checkout/restore/switch làm mất thay đổi chưa commit (git restore --staged chỉ bỏ stage nên được phép)
    if (re.search(r"\bgit\s+checkout\b[^|;&\n]*(\s--(\s|$)|\s\.(\s|$)|\s-f\b|\s--force\b)", lenh)
            or re.search(r"\bgit\s+restore\b(?![^|;&\n]*--staged)", lenh)
            or re.search(r"\bgit\s+switch\b[^|;&\n]*(--discard-changes|\s-f\b|--force)", lenh)):
        chan("lệnh này bỏ mất thay đổi chưa commit. Dùng git stash, hoặc git restore --staged để chỉ bỏ stage.")
    if BI_MAT.search(lenh):
        chan("không được đọc hay in file khóa và file bí mật. Lúc build, Unity tự đọc khóa qua biến môi trường.")
    # Game gốc và bản dịch ngược có thể nằm ngay trong thư mục dự án (E:/VQSV): dò cả đường dẫn tương đối.
    can_do = [goc, goc_src]
    for t in (goc, goc_src):
        if t.startswith(du_an + "/"):
            can_do.append(t[len(du_an) + 1:])
    for thu_muc in can_do:
        if thu_muc not in thap:
            continue
        g = r"(\./)?" + re.escape(thu_muc)
        sua = (
            # ghi đè bằng chuyển hướng: > goc/..., tee goc/...
            re.search(r"(>|\btee\s+(-a\s+)?)\s*[\"']?" + g, thap)
            # lệnh sửa mà có nhắc tới đường dẫn gốc trong cùng câu lệnh
            or re.search(r"\b(rm|rmdir|mv|touch|chmod|truncate|sed\s+-i|remove-item|move-item|"
                         r"rename-item|set-content|add-content|clear-content|new-item|out-file)\b"
                         r"[^|;&\n]*" + g, thap)
            # cp hoặc copy-item mà đích (tham số cuối) nằm trong gốc
            or re.search(r"\b(cp|copy-item)\b[^|;&\n]*\s[\"']?" + g + r"[^\s|;&]*[\"']?\s*($|[|;&\n])", thap)
            # git sửa repo gốc
            or re.search(r"\bgit\s+-c\s+[\"']?" + g + r"[^\s\"']*[\"']?\s+(add|commit|checkout|reset|stash|clean|rm|mv|restore)\b", thap)
            or re.search(r"\bcd\s+[\"']?" + g + r"[^|;&\n]*(&&|;)\s*git\s+(add|commit|checkout|reset|stash|clean|rm|mv|restore)\b", thap)
        )
        if sua:
            chan("lệnh có vẻ sửa thư mục game gốc. Game gốc chỉ được đọc. Chạy game bằng: bash tools/goc.sh chay.")
    if re.search(r"\brm\s+-[a-z]*r[a-z]*f?\s+(/|~|\.\.|[a-z]:/)(\s|$)", thap):
        chan("rm -rf trên thư mục gốc của ổ đĩa hoặc thư mục cha.")
    sys.exit(0)

sys.exit(0)
