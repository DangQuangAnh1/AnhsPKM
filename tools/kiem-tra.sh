#!/usr/bin/env bash
# Cổng kiểm tra. nhanh: build + test dotnet. day-du: thêm gitleaks, test Unity, quyền APK (nếu có).
set -uo pipefail
cd "$(dirname "$0")/.."
che_do="${1:-nhanh}"
loi=0
buoc() { echo; echo "== $1"; }
hong() { echo "  HỎNG: $1"; loi=1; }

buoc "dotnet build"
dotnet build Vqsv.sln -nologo -v q -warnaserror || hong "build"

buoc "dotnet test"
dotnet test Vqsv.sln -nologo -v q --no-build || hong "test"

buoc "Core không dùng UnityEngine / System.IO / System.Random"
if grep -rnE --include='*.cs' 'using UnityEngine|System\.IO|new System\.Random|new Random\(|DateTime\.Now' Assets/Game/Core 2>/dev/null | grep -vE ':[0-9]+:\s*//'; then hong "Core vi phạm quy tắc"; else echo "  ok"; fi

if [ "$che_do" = "day-du" ]; then
  buoc "gitleaks"
  if command -v gitleaks >/dev/null; then gitleaks git --redact --no-banner . || hong "gitleaks thấy bí mật"
  else hong "chưa cài gitleaks (winget install gitleaks.gitleaks)"; fi

  if [ -n "${UNITY_EXE:-}" ]; then
    buoc "Unity EditMode test"
    bash tools/unity.sh test EditMode || hong "Unity EditMode"
  else
    echo; echo "== Unity: bỏ qua (chưa có UNITY_EXE)"
  fi

  apk="build/vqsv.apk"
  if [ -f "$apk" ]; then
    buoc "Quyền trong APK"
    aapt="$(ls "$(dirname "${UNITY_EXE:-/x}")"/Data/PlaybackEngines/AndroidPlayer/SDK/build-tools/*/aapt* 2>/dev/null | head -1)"
    [ -z "$aapt" ] && aapt="$(command -v aapt || true)"
    if [ -z "$aapt" ]; then hong "không tìm thấy aapt"
    else
      quyen="$("$aapt" dump permissions "$apk")"; echo "$quyen" | sed 's/^/  /'
      echo "$quyen" | grep -qiE 'INTERNET|NETWORK_STATE' && hong "APK có quyền mạng"
    fi
  fi
fi

echo
[ $loi = 0 ] && echo "KẾT QUẢ: ĐẠT" || echo "KẾT QUẢ: KHÔNG ĐẠT"
exit $loi
