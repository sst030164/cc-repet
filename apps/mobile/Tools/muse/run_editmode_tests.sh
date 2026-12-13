#!/usr/bin/env bash
# EditMode テスト（Repet.Core）を検証用コピーで実行する。Android Build Support は不要。
source "$(dirname "$0")/common.sh"
refuse_if_busy
git -C "$REPO" pull --ff-only
sync_work_copy
RESULTS="$OUT_DIR/editmode_${STAMP}.xml"
LOG="$LOG_DIR/editmode_${STAMP}.log"
CSV="$LOG_DIR/editmode_${STAMP}_mem.csv"
start=$(date +%s)
set +e
# -runTests は -quit と併用しない
run_with_memory_log "$CSV" "$UNITY_RUN" -batchmode -nographics -projectPath "$WORK" -logFile "$LOG" \
  -runTests -testPlatform EditMode -testResults "$RESULTS"
code=$?
set -e
echo "exit=$code elapsed=$(( $(date +%s) - start ))s log=$LOG results=$RESULTS"
summarize_memory "$CSV"
[ -f "$RESULTS" ] && grep -o '<test-run [^>]*>' "$RESULTS" | grep -oE '(total|passed|failed|skipped)="[0-9]+"' | tr '\n' ' '; echo
grep -E 'error CS[0-9]+' "$LOG" | sort -u | head -20 || true
exit "$code"
