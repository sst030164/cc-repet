#!/usr/bin/env bash
# Muse で cc-repet を扱う共通設定（ADR-0009）。cc-muse の規約に従う:
#   Unity は必ず unity-run 経由、Blender と Unity を並列実行しない、出力は /home/hatch 配下、ライセンス回避をしない。
set -euo pipefail

REPO="${REPO:-/home/hatch/workspace/repositories/cc-repet}"
# 検証用コピー（Git の作業ツリーを汚さない）。永続化領域（/home/hatch）ではパッケージ展開時の所有者変更（fchown）が
# EPERM になるため、一時領域に置く（2026-12-13 Muse で確認）。VM 交換で消えるが、Library の再生成で復旧する。
WORK="${WORK:-/root/cc-repet-mobile}"
OUT_DIR="${OUT_DIR:-/home/hatch/workspace/output/cc-repet}"
LOG_DIR="${LOG_DIR:-/home/hatch/workspace/logs/cc-repet}"
UNITY_RUN="${UNITY_RUN:-/home/hatch/bin/unity-run}"
UNITY_ROOT="${UNITY_ROOT:-/home/hatch/tools/unity/6000.3.10f1}"
SOURCE_REPO_SLUG="sst030164/cc-repet"
STAMP="$(date -u +%Y%m%dT%H%M%SZ)"

mkdir -p "$OUT_DIR" "$LOG_DIR"

die() { echo "ERROR: $*" >&2; exit 1; }
log() { echo "[$(date +%H:%M:%S)] $*"; }

refuse_if_busy() {
  if pgrep -f "$UNITY_ROOT/Editor/Unity" >/dev/null || pgrep -x blender >/dev/null; then
    die "Unity または Blender が実行中です。終了してから再実行してください（並列実行しない）"
  fi
}

# 指定コミット（40 桁）を detached HEAD で取り出す。作業ツリーがクリーンでなければ止める。
checkout_commit() {
  local commit="$1"
  [[ "$commit" =~ ^[0-9a-f]{40}$ ]] || die "コミットは 40 桁の SHA で指定してください: $commit"
  [ -d "$REPO/.git" ] || die "$REPO がありません（初回は git clone https://github.com/${SOURCE_REPO_SLUG}.git）"
  [ -z "$(git -C "$REPO" status --porcelain)" ] || die "$REPO の作業ツリーがクリーンではありません"
  git -C "$REPO" fetch --quiet origin
  git -C "$REPO" checkout --quiet --detach "$commit"
  [ "$(git -C "$REPO" rev-parse HEAD)" = "$commit" ] || die "checkout したコミットが一致しません"
  log "source: ${SOURCE_REPO_SLUG}@${commit}"
}

# 検証用コピーを作る。Library/ は再利用し、Assets・Packages・ProjectSettings だけを同期する。
sync_work_copy() {
  mkdir -p "$WORK"
  for d in Assets Packages ProjectSettings; do
    rm -rf "${WORK:?}/$d"
    # 永続化領域では所有者の変更が拒否されるため（gid 65534 固定）、所有者は保持しない
    cp -R --no-preserve=ownership --preserve=mode,timestamps "$REPO/apps/mobile/$d" "$WORK/$d"
  done
  log "work copy: $WORK"
}

# 実行中、MemAvailable・スワップ・Unity 系プロセスの RSS 合計を 2 秒ごとに CSV に記録する。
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
    rss=$(ps -eo rss=,args= | awk -v root="$UNITY_ROOT" 'index($0, root) {s+=$1} END{print int(s/1024)}')
    echo "$(date +%s),$avail,$(( (swap_total - swap_free) / 1024 )),$rss" >> "$csv"
    sleep 2
  done
  wait "$pid"
}

summarize_memory() {
  awk -F, 'NR>1{ if(min==""||$2<min)min=$2; if($3>swap)swap=$3; if($4>rss)rss=$4; n++ }
    END{ printf "memory: samples=%d min_mem_available_mib=%d max_swap_used_mib=%d peak_unity_rss_mib=%d\n", n, min, swap, rss }' "$1"
}

# Unity の終了コード 198 はライセンス無効（VM 交換後など）。cc-muse の復旧手順を案内する。
explain_unity_exit() {
  local code="$1"
  if [ "$code" -eq 198 ]; then
    echo "Unity ライセンスが無効です。cc-muse の scripts/restore_environment.sh で復旧してから再実行してください。" >&2
  fi
}
