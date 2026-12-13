#!/usr/bin/env bash
# P0-01: Android APK（IL2CPP・ARM64）をビルドし、時間とメモリを記録する。Android Build Support の導入後に実行する。
source "$(dirname "$0")/common.sh"
refuse_if_busy
git -C "$REPO" pull --ff-only
sync_work_copy
APK="$OUT_DIR/repet-p0_${STAMP}.apk"
LOG="$LOG_DIR/build_android_${STAMP}.log"
CSV="$LOG_DIR/build_android_${STAMP}_mem.csv"
echo "MemAvailable before: $(awk '/^MemAvailable:/{print int($2/1024)}' /proc/meminfo) MiB"
start=$(date +%s)
set +e
run_with_memory_log "$CSV" "$UNITY_RUN" -batchmode -nographics -quit -projectPath "$WORK" -logFile "$LOG" \
  -buildTarget Android -executeMethod Repet.P0.EditorTools.P0Build.BuildAndroid -repetOutput "$APK"
code=$?
set -e
echo "exit=$code elapsed=$(( $(date +%s) - start ))s log=$LOG"
summarize_memory "$CSV"
grep -E '\[P0Build\]|\[P0ProjectSetup\]|error CS[0-9]+|BuildFailedException|OutOfMemory|Killed' "$LOG" | sort -u | head -40 || true
if [ "$code" -eq 0 ] && [ -f "$APK" ]; then
  ls -l "$APK"; sha256sum "$APK"
fi
grep -E 'oom_kill' /proc/vmstat || true
exit "$code"
