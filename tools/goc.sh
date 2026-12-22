#!/usr/bin/env bash
# Làm việc với game gốc: dịch ngược, tìm code, chạy, chụp màn hình. Không bao giờ ghi vào $VQSV_GOC.
set -euo pipefail
cd "$(dirname "$0")/.."
GOC="${VQSV_GOC:-E:/VQSV/VQSV-Liet-Hoa-Rebuild}"
SRC="${VQSV_GOC_SRC:-E:/VQSV/vqsv-goc-src}"
VF_VER="1.12.0"
VF="tools/bin/vineflower-$VF_VER.jar"
PID_FILE="build/goc.pid"
mkdir -p build tools/bin

case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*) SEP=";";; *) SEP=":";; esac

tai_vineflower() {
  [ -f "$VF" ] && return 0
  echo "Tải Vineflower $VF_VER (trình dịch ngược Java, Apache-2.0)..."
  curl -fsSL -o "$VF.part" "https://github.com/Vineflower/vineflower/releases/download/$VF_VER/vineflower-$VF_VER.jar"
  unzip -l "$VF.part" >/dev/null   # phải là file jar hợp lệ
  mv "$VF.part" "$VF"
}

java_bat_ky() { command -v java >/dev/null || { echo "Không thấy java trong PATH (cần Java 17+)." >&2; exit 1; }; echo java; }

EXE_DIR="build/goc-exe"
# Chép launcher .exe + runtime Java 26 của game gốc ra build/goc-exe (một lần). runtime/ không có java.exe.
chuan_bi_exe() {
  [ "$SEP" = ";" ] || { echo "Ngoài Windows: đặt VQSV_JAVA trỏ tới java 26." >&2; exit 3; }
  if [ ! -f "$EXE_DIR/VQSV Liet Hoa Rebuild.exe" ] || [ ! -d "$EXE_DIR/runtime" ]; then
    echo "Chuẩn bị launcher Java 26 từ game gốc (chép khoảng 125 MB, chỉ một lần)..."
    mkdir -p "$EXE_DIR/app"
    cp "$GOC/VQSV Liet Hoa Rebuild.exe" "$EXE_DIR/"
    cp -r "$GOC/runtime" "$EXE_DIR/"
  fi
}

case "${1:-}" in
  giai-ma)
    tai_vineflower
    J="$(java_bat_ky)"
    for ten in main:vqsv-liet-hoa-rebuild.jar offline:vqsv-offline.jar; do
      dich="$SRC/${ten%%:*}"; jar="$GOC/app/${ten#*:}"
      if [ -d "$dich" ] && [ "${2:-}" != "-f" ]; then echo "Đã có $dich (thêm -f để dịch lại)"; continue; fi
      mkdir -p "$dich"
      echo "Dịch ngược $jar → $dich"
      "$J" -jar "$VF" --silent "$jar" "$dich"
      # Vineflower có thể ra một file .jar chứa mã nguồn: giải nén nếu có
      for z in "$dich"/*.jar; do [ -f "$z" ] && (cd "$dich" && unzip -oq "$(basename "$z")" && rm -f "$(basename "$z")"); done
      echo "  $(find "$dich" -name '*.java' | wc -l) file .java"
    done
    ;;
  tim)
    shift; [ -d "$SRC/main" ] || { echo "Chưa dịch ngược. Chạy: bash tools/goc.sh giai-ma" >&2; exit 1; }
    grep -rnE --include='*.java' "$@" "$SRC/main" | head -200
    ;;
  chay)
    if [ -f "$PID_FILE" ] && kill -0 "$(cat "$PID_FILE")" 2>/dev/null; then echo "Game gốc đang chạy (pid $(cat "$PID_FILE"))"; exit 0; fi
    # Save riêng để không đụng save thật. Game gốc lấy APPDATA trước, chỉ khi không có mới dùng user.home
    # (vqsv.game.VqsvSaveRuntime.primarySavePath, DesktopCloudSaveSession), nên phải đặt cả hai.
    HOME_GOC="$PWD/build/goc-home"; mkdir -p "$HOME_GOC"
    HOME_GOC_W="$(cygpath -w "$HOME_GOC" 2>/dev/null || echo "$HOME_GOC")"
    J="${VQSV_JAVA:-}"
    if [ -n "$J" ] && [ -x "$J" ]; then
      CP="$GOC/app/vqsv-offline.jar${SEP}$GOC/app/vqsv-liet-hoa-rebuild.jar${SEP}$GOC/app/vqsv-liet-hoa-rebuild-320x240-crop.jar"
      APPDATA="$HOME_GOC_W" "$J" -Dvqsv.modules="$GOC/app/modules" -Duser.home="$HOME_GOC" -cp "$CP" vqsv.Main \
        > build/goc.log 2>&1 &
    else
      # Không có VQSV_JAVA: dùng Java 26 kèm sẵn trong game gốc (runtime/, không có java.exe nên phải qua launcher .exe).
      # Chép launcher + runtime ra build/goc-exe một lần, cfg mới đặt vqsv-offline.jar lên đầu classpath.
      chuan_bi_exe; EXE="$EXE_DIR/VQSV Liet Hoa Rebuild.exe"
      GW="$(cygpath -w "$GOC/app")"
      printf '[Application]\r\napp.classpath=%s\\vqsv-offline.jar\r\napp.classpath=%s\\vqsv-liet-hoa-rebuild.jar\r\napp.classpath=%s\\vqsv-liet-hoa-rebuild-320x240-crop.jar\r\napp.mainclass=vqsv.Main\r\n\r\n[JavaOptions]\r\njava-options=-Djpackage.app-version=1.0\r\njava-options=-Dvqsv.modules=%s\\modules\r\njava-options=-Duser.home=%s\r\n' \
        "$GW" "$GW" "$GW" "$GW" "$HOME_GOC_W" > "$EXE_DIR/app/VQSV Liet Hoa Rebuild.cfg"
      APPDATA="$HOME_GOC_W" "$EXE" > build/goc.log 2>&1 &
    fi
    echo $! > "$PID_FILE"
    # PID Windows để tắt cả cây tiến trình (launcher .exe sinh ra JVM con)
    cat "/proc/$!/winpid" > build/goc.winpid 2>/dev/null || true
    sleep 5
    if kill -0 "$(cat "$PID_FILE")" 2>/dev/null; then echo "Đã mở game gốc (pid $(cat "$PID_FILE")). Save riêng ở build/goc-home. Log: build/goc.log"
    else echo "Game gốc tắt ngay sau khi mở. Xem build/goc.log:" >&2; tail -20 build/goc.log >&2; exit 1; fi
    ;;
  oracle)
    # Bộ đối chiếu: chạy một file .java gọi thẳng class gốc (không mở giao diện), dùng Java 26 kèm trong game.
    # Ví dụ: bash tools/goc.sh oracle tools/oracle/SatThuong.java > build/oracle/sat-thuong.json
    tep="${2:?cần đường dẫn file .java}"; shift 2
    [ -f "$tep" ] || { echo "Không thấy $tep" >&2; exit 1; }
    J="${VQSV_JAVA:-}"
    if [ -n "$J" ] && [ -x "$J" ]; then
      exec "$J" -Djava.awt.headless=true -Dvqsv.modules="$GOC/app/modules" \
        -cp "$GOC/app/vqsv-offline.jar${SEP}$GOC/app/vqsv-liet-hoa-rebuild.jar" "$tep" "$@"
    fi
    chuan_bi_exe
    [ -f "$EXE_DIR/oracle.exe" ] || cp "$EXE_DIR/VQSV Liet Hoa Rebuild.exe" "$EXE_DIR/oracle.exe"
    GW="$(cygpath -w "$GOC/app")"
    # Launcher jpackage đọc app/<tên exe>.cfg. Main class là trình chạy file nguồn của JDK (module jdk.compiler có trong runtime).
    printf '[Application]\r\napp.classpath=%s\\vqsv-offline.jar\r\napp.classpath=%s\\vqsv-liet-hoa-rebuild.jar\r\napp.mainclass=com.sun.tools.javac.launcher.SourceLauncher\r\n\r\n[JavaOptions]\r\njava-options=--add-modules=jdk.compiler\r\njava-options=-Djava.awt.headless=true\r\njava-options=-Dvqsv.modules=%s\\modules\r\n' \
      "$GW" "$GW" "$GW" > "$EXE_DIR/app/oracle.cfg"
    exec "$EXE_DIR/oracle.exe" "$(cygpath -w "$(cd "$(dirname "$tep")" && pwd)/$(basename "$tep")")" "$@"
    ;;
  chup)
    ten="${2:?cần tên ảnh}"; mkdir -p docs/game-goc/anh
    out="$(cd docs/game-goc/anh && pwd -W 2>/dev/null || pwd)/$ten.png"
    powershell.exe -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms,System.Drawing; \$b=[System.Windows.Forms.SystemInformation]::VirtualScreen; \$i=New-Object System.Drawing.Bitmap \$b.Width,\$b.Height; \$g=[System.Drawing.Graphics]::FromImage(\$i); \$g.CopyFromScreen(\$b.Left,\$b.Top,0,0,\$i.Size); \$i.Save('$out'); \$g.Dispose(); \$i.Dispose()"
    echo "docs/game-goc/anh/$ten.png"
    ;;
  dung)
    if [ -f "$PID_FILE" ]; then
      if [ -s build/goc.winpid ] && command -v taskkill >/dev/null; then taskkill //PID "$(cat build/goc.winpid)" //T //F >/dev/null 2>&1 || true; fi
      kill "$(cat "$PID_FILE")" 2>/dev/null || true; rm -f "$PID_FILE" build/goc.winpid; echo "Đã tắt game gốc"
    else echo "Game gốc không chạy"; fi
    ;;
  *)
    echo "Dùng: bash tools/goc.sh giai-ma [-f] | tim <regex> | chay | oracle <file.java> [tham số] | chup <tên> | dung"; exit 1;;
esac
