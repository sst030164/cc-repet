#!/usr/bin/env bash
# build_webgl.sh の成果物を成果物専用リポジトリへ push する（ADR-0010 / D54）。
# 使い方: publish_webgl.sh <build_id>
# 必要: 成果物リポジトリ専用の書き込み Deploy Key（ARTIFACTS_KEY、パーミッション 0600）。cc-repet には書き込まない。
source "$(dirname "$(readlink -f "$0")")/common.sh"
[ $# -eq 1 ] || die "使い方: $0 <build_id>"
BUILD_ID="$1"
ARTIFACTS_SLUG="${ARTIFACTS_SLUG:-sst030164/cc-repet-artifacts}"
ARTIFACTS_KEY="${ARTIFACTS_KEY:-/home/hatch/keys/cc-repet-artifacts_deploy_ed25519}"
ARTIFACTS_CLONE="${ARTIFACTS_CLONE:-/home/hatch/workspace/repositories/cc-repet-artifacts}"
BUILD_DIR="$OUT_DIR/webgl/$BUILD_ID"

[ -d "$BUILD_DIR" ] || die "ビルドがありません: $BUILD_DIR"
[ -f "$ARTIFACTS_KEY" ] || die "Deploy Key がありません: $ARTIFACTS_KEY"
[ "$(stat -c %a "$ARTIFACTS_KEY")" = "600" ] || die "Deploy Key のパーミッションを 600 にしてください"

# push 前に、ビルド直後と同じ規則で再検証する
python3 -I "$REPO/tools/pages/webgl_manifest.py" verify --build-dir "$BUILD_DIR"

export GIT_SSH_COMMAND="ssh -i $ARTIFACTS_KEY -o IdentitiesOnly=yes -o StrictHostKeyChecking=yes"
REMOTE_URL="git@github.com:${ARTIFACTS_SLUG}.git"
# 成果物リポジトリに main がない（空のリポジトリ）場合は止める。README 付きで作成するか、初期コミットを 1 つ入れておく
git ls-remote --exit-code --heads "$REMOTE_URL" main >/dev/null || die "成果物リポジトリに main がありません（初期コミットを作成してください）"
if [ ! -d "$ARTIFACTS_CLONE/.git" ]; then
  git init --quiet "$ARTIFACTS_CLONE"
  git -C "$ARTIFACTS_CLONE" remote add origin "$REMOTE_URL"
fi
[ "$(git -C "$ARTIFACTS_CLONE" remote get-url origin)" = "$REMOTE_URL" ] || die "成果物クローンの origin が想定と異なります"
# 浅いクローンでも確実に main を取得する（fetch の refspec を明示）
git -C "$ARTIFACTS_CLONE" fetch --quiet --depth 1 origin "+refs/heads/main:refs/remotes/origin/main"
git -C "$ARTIFACTS_CLONE" checkout --quiet -B main refs/remotes/origin/main
[ -z "$(git -C "$ARTIFACTS_CLONE" status --porcelain)" ] || die "成果物リポジトリの作業ツリーがクリーンではありません"

DEST="$ARTIFACTS_CLONE/builds/$BUILD_ID"
[ ! -e "$DEST" ] || die "成果物リポジトリに既に存在します: builds/$BUILD_ID（既存のビルドは上書きしない）"
mkdir -p "$ARTIFACTS_CLONE/builds"
cp -R --no-preserve=ownership --preserve=mode,timestamps "$BUILD_DIR" "$DEST"
python3 -I "$REPO/tools/pages/webgl_manifest.py" verify --build-dir "$DEST"

git -C "$ARTIFACTS_CLONE" add "builds/$BUILD_ID"
git -C "$ARTIFACTS_CLONE" -c user.name="Muse" -c user.email="muse@users.noreply.github.com" \
  commit --quiet -m "WebGL build $BUILD_ID"
git -C "$ARTIFACTS_CLONE" push --quiet origin main
ARTIFACT_COMMIT="$(git -C "$ARTIFACTS_CLONE" rev-parse HEAD)"
log "ARTIFACT_COMMIT=$ARTIFACT_COMMIT"
log "BUILD_ID=$BUILD_ID"
echo "Pages 公開: cc-repet の Actions で pages ワークフローを手動実行し、artifact_commit=$ARTIFACT_COMMIT build_id=$BUILD_ID を指定してください。"
