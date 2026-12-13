#!/usr/bin/env bash
# Muse 上で apps/mobile を扱う共通設定。cc-muse の規約（unity-run 経由・並列実行しない・/home/hatch 配下に出力）に従う。
set -euo pipefail

REPO="${REPO:-/home/hatch/workspace/repositories/cc-repet}"
WORK="${WORK:-/home/hatch/workspace/tests/cc-repet/mobile}"      # 検証用コピー（Git の作業ツリーを汚さない）
OUT_DIR="${OUT_DIR:-/home/hatch/workspace/output/cc-repet}"
LOG_DIR="${LOG_DIR:-/home/hatch/workspace/logs/cc-repet}"
UNITY_RUN="${UNITY_RUN:-/home/hatch/bin/unity-run}"
UNITY_ROOT="${UNITY_ROOT:-/home/hatch/tools/unity/6000.3.10f1}"
STAMP="$(date +%Y%m%d_%H%M%S)_$$"

mkdir -p "$OUT_DIR" "$LOG_DIR"

die() { echo "ERROR: $*" >&2; exit 1; }

refuse_if_busy() {
  if pgrep -f "$UNITY_ROOT/Editor/Unity" >/dev/null || pgrep -x blender >/dev/null; then
    die "Unity または Blender が実行中です。終了してから再実行してください（並列実行しない）"
  fi
}

# 検証用コピーを作る。Library/ は再利用し、Assets・Packages・ProjectSettings だけをリポジトリから同期する。
sync_work_copy() {
  [ -d "$REPO/apps/mobile" ] || die "$REPO/apps/mobile がありません（git pull 済みか確認）"
  mkdir -p "$WORK"
  for d in Assets Packages ProjectSettings; do
    rm -rf "${WORK:?}/$d"
    # 永続化領域では所有者の変更が拒否されるため（gid 65534 固定）、所有者は保持しない
    cp -R --no-preserve=ownership --preserve=mode,timestamps "$REPO/apps/mobile/$d" "$WORK/$d"
  done
  echo "work copy: $WORK (commit $(git -C "$REPO" rev-parse --short HEAD))"
}

# コマンドの実行中、MemAvailable・スワップ・Unity 系プロセスの RSS 合計を 2 秒ごとに CSV に記録する。
# 使い方: run_with_memory_log <csv> <command...>
run_with_memory_log() {
  local csv="$1"; shift
  echo "epoch,mem_available_mib,swap_used_mib,unity_rss_mib" > "$csv"
  "$@" &
  local pid=$!
  while kill -0 "$pid" 2>/dev/null; do
    local avail swap_total swap_free rss
    avail=$(awk '/^MemAvailable:/{print int($2/1024)}' /proc/meminfo)
    swap_total=$(awk '/^SwapTotal:/{print $2}' /proc/meminfo)
    swap_free=$(awk '/^SwapFree:/{print $2}' /proc/meminfo)
    rss=$(ps -eo rss=,args= | awk -v root="$UNITY_ROOT" 'index($0, root) || /gradle|java|il2cpp|clang/ {s+=$1} END{print int(s/1024)}')
    echo "$(date +%s),$avail,$(( (swap_total - swap_free) / 1024 )),$rss" >> "$csv"
    sleep 2
  done
  wait "$pid"
}

summarize_memory() {
  local csv="$1"
  awk -F, 'NR>1{ if(min==""||$2<min)min=$2; if($3>swap)swap=$3; if($4>rss)rss=$4; n++ }
    END{ printf "samples=%d min_mem_available_mib=%d max_swap_used_mib=%d peak_unity_rss_mib=%d\n", n, min, swap, rss }' "$csv"
}
