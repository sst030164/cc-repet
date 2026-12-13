#!/usr/bin/env bash
# Pages 公開用の Unity WebGL（3D ビューワー）をビルドし、マニフェストを作る（ADR-0009）。
# 使い方: build_webgl.sh <cc-repet のコミット SHA（40 桁）>
# 出力: $OUT_DIR/webgl/<build_id>/{webgl/, manifest.json}。成果物リポジトリへの push は publish_webgl.sh。
source "$(dirname "$(readlink -f "$0")")/common.sh"
[ $# -eq 1 ] || die "使い方: $0 <commit-sha>"
COMMIT="$1"
refuse_if_busy
checkout_commit "$COMMIT"
sync_work_copy

UNITY_VERSION="$(awk '/^m_EditorVersion:/{print $2}' "$WORK/ProjectSettings/ProjectVersion.txt")"
BUILD_ID="${STAMP}-${COMMIT:0:7}"
BUILD_DIR="$OUT_DIR/webgl/$BUILD_ID"
[ ! -e "$BUILD_DIR" ] || die "既に存在します: $BUILD_DIR"
mkdir -p "$BUILD_DIR"
LOG="$LOG_DIR/build_webgl_${BUILD_ID}.log"
CSV="$LOG_DIR/build_webgl_${BUILD_ID}_mem.csv"

log "MemAvailable before: $(awk '/^MemAvailable:/{print int($2/1024)}' /proc/meminfo) MiB"
start=$(date +%s)
set +e
run_with_memory_log "$CSV" "$UNITY_RUN" -batchmode -nographics -quit -projectPath "$WORK" -logFile "$LOG" \
  -buildTarget WebGL -executeMethod Repet.P0.EditorTools.P0Build.BuildWebGL -repetOutput "$BUILD_DIR/webgl"
code=$?
set -e
log "unity exit=$code elapsed=$(( $(date +%s) - start ))s log=$LOG"
summarize_memory "$CSV"
grep -E '\[P0Build\]|\[P0ProjectSetup\]|error CS[0-9]+|OutOfMemory|Killed' "$LOG" | sort -u | head -40 || true
explain_unity_exit "$code"
[ "$code" -eq 0 ] || die "WebGL ビルドに失敗しました（終了コード $code）"

python3 -I "$REPO/tools/pages/webgl_manifest.py" create --build-dir "$BUILD_DIR" --build-id "$BUILD_ID" \
  --source-repo "$SOURCE_REPO_SLUG" --source-commit "$COMMIT" --unity-version "$UNITY_VERSION"
python3 -I "$REPO/tools/pages/webgl_manifest.py" verify --build-dir "$BUILD_DIR" --expect-source-commit "$COMMIT"
sha256sum "$BUILD_DIR/manifest.json"
log "BUILD_ID=$BUILD_ID"
log "BUILD_DIR=$BUILD_DIR"
