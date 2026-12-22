#!/usr/bin/env bash
# Chạy Unity ở chế độ batch. Cần biến UNITY_EXE (đường dẫn tới Unity.exe 6.3 LTS).
# Unity khóa project: đóng Unity Editor có giao diện trước khi chạy.
set -uo pipefail
cd "$(dirname "$0")/.."
U="${UNITY_EXE:-}"
mkdir -p build
can_unity() { [ -n "$U" ] && [ -x "$U" ] || { echo "Chưa có Unity: cài Unity 6.3 LTS kèm Android Build Support, đặt biến UNITY_EXE." >&2; exit 3; }; }
P="$(pwd -W 2>/dev/null || pwd)"

chay() {
  local log="build/unity-$1.log"; shift
  "$U" -batchmode -nographics -projectPath "$P" -logFile "$log" "$@"; local r=$?
  [ $r -ne 0 ] && { echo "Unity thoát mã $r. Cuối log $log:" >&2; tail -40 "$log" >&2; }
  return $r
}

case "${1:-}" in
  kiem)  can_unity; "$U" -version 2>/dev/null || echo "Có Unity tại $U";;
  test)  can_unity; nen="${2:-EditMode}"; chay "test-$nen" -runTests -testPlatform "$nen" -testResults "$P/build/test-$nen.xml";;
  build-apk) can_unity; chay build -quit -buildTarget Android -executeMethod Vqsv.EditorTools.BuildScript.BuildApk;;
  method) can_unity; chay "method" -quit -executeMethod "${2:?cần tên method}";;
  *) echo "Dùng: bash tools/unity.sh kiem | test [EditMode|PlayMode] | build-apk | method <Namespace.Class.Method>"; exit 1;;
esac
