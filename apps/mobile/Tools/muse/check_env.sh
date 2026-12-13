#!/usr/bin/env bash
# P0-01: Android ビルドに必要なものの有無を読み取りだけで調べる。何も導入・変更しない。
source "$(dirname "$0")/common.sh"
# 調査用のため、個々のコマンドが失敗しても最後まで続ける
set +e +o pipefail

echo "== OS / memory / disk"
uname -m; grep -E '^(MemTotal|MemAvailable|SwapTotal|SwapFree):' /proc/meminfo; df -h /home/hatch | tail -1
echo "== Unity PlaybackEngines"
ls "$UNITY_ROOT/Editor/Data/PlaybackEngines/" 2>&1
echo "== Android support detail (if any)"
ls "$UNITY_ROOT/Editor/Data/PlaybackEngines/AndroidPlayer/" 2>&1 | head
for d in SDK NDK OpenJDK; do printf '%s: ' "$d"; [ -d "$UNITY_ROOT/Editor/Data/PlaybackEngines/AndroidPlayer/$d" ] && echo present || echo missing; done
echo "== Unity CLI help (module install commands)"
/home/hatch/bin/unity-cli --help 2>&1 | head -40
/home/hatch/bin/unity-cli editors --help 2>&1 | head -40 || true
/home/hatch/bin/unity-cli install-modules --help 2>&1 | head -40 || true
echo "== Java / tools"
command -v java && java -version 2>&1 | head -2 || echo "java: none"
command -v unzip xz tar | cat
echo "== env"
env | grep -E '^(ANDROID|JAVA)_' || echo "(no ANDROID_*/JAVA_* vars)"
