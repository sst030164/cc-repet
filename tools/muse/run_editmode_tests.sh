#!/usr/bin/env bash
# EditMode テスト（Repet.Core）を検証用コピーで実行する。
# 使い方: run_editmode_tests.sh <cc-repet のコミット SHA（40 桁）>
source "$(dirname "$(readlink -f "$0")")/common.sh"
[ $# -eq 1 ] || die "使い方: $0 <commit-sha>"
refuse_if_busy
checkout_commit "$1"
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
log "exit=$code elapsed=$(( $(date +%s) - start ))s log=$LOG results=$RESULTS"
summarize_memory "$CSV"
explain_unity_exit "$code"
if [ -f "$RESULTS" ]; then
  grep -o '<test-run [^>]*>' "$RESULTS" | grep -oE '(total|passed|failed|skipped)="[0-9]+"' | tr '\n' ' '; echo
fi
grep -E 'error CS[0-9]+' "$LOG" | sort -u | head -20 || true
exit "$code"
