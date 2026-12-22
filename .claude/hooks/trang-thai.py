"""Hook SessionStart: đưa trạng thái dự án vào context, để PM làm tiếp sau khi phiên bị ngắt."""
import os
import sys

sys.stdout.reconfigure(encoding="utf-8")
goc = os.environ.get("CLAUDE_PROJECT_DIR", os.getcwd())
f = os.path.join(goc, "production", "trang-thai.md")
if os.path.exists(f):
    with open(f, encoding="utf-8") as h:
        dong = h.read().splitlines()[:60]
    print("Trạng thái dự án (production/trang-thai.md):")
    print("\n".join(dong))
    print("Để làm tiếp: /vqsv-pm")
