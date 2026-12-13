# Unity WebGL の GitHub Pages 公開（ADR-0009 / ADR-0010）

状態: **仕組みは実装済み・未実行**（2026-12-13）。ユーザーの初期設定（下記 1）と Muse 連携 Step 2 を待つ。

Pages は **3D ビューワー・デモ用**。AR Foundation は WebGL に対応していないため、AR 機能の完成条件（実機）とは分ける。

## 全体の流れ

```mermaid
flowchart LR
  A[cc-repet main のコミット] -->|Issue で依頼| B[Muse: build_webgl.sh]
  B --> C[manifest.json 作成・検証]
  C -->|publish_webgl.sh・専用 Deploy Key| D[(cc-repet-artifacts)]
  D -->|手動実行: artifact_commit と build_id| E[cc-repet Actions: pages.yml]
  E --> F{検証}
  F -->|合格| G[GitHub Pages]
  F -->|不合格| H[公開しない]
```

## 1. 初期設定（ユーザー作業・1 回のみ）

いずれも費用はかからない（公開リポジトリ）。Claude Code は実行しない。

1. **成果物リポジトリを作る**: GitHub で `sst030164/cc-repet-artifacts` を **Public** で作成する（README を 1 つ入れて main ブランチを作る）。
2. **Muse で鍵を作る**（Muse で実行）:
   ```bash
   mkdir -p /home/hatch/keys && chmod 700 /home/hatch/keys
   ssh-keygen -t ed25519 -N "" -C "muse cc-repet-artifacts" -f /home/hatch/keys/cc-repet-artifacts_deploy_ed25519
   chmod 600 /home/hatch/keys/cc-repet-artifacts_deploy_ed25519
   cat /home/hatch/keys/cc-repet-artifacts_deploy_ed25519.pub
   ```
   表示されるのは**公開鍵**（`.pub`）。秘密鍵は表示・共有しない。
3. **Deploy Key を登録**: cc-repet-artifacts の Settings → Deploy keys → Add deploy key に公開鍵を貼り、**Allow write access にチェック**。cc-repet には登録しない。
4. **cc-repet の Pages を有効化**: cc-repet の Settings → Pages → Build and deployment の Source を **GitHub Actions** にする。

## 2. ビルドと公開（毎回）

1. Claude Code が依頼 Issue を作成（ユーザー承認・ラベル付与後に Muse が実行）。ソースは cc-repet main のコミット SHA（40 桁）で固定する。
2. Muse:
   ```bash
   cd /home/hatch/workspace/repositories/cc-repet
   tools/muse/run_editmode_tests.sh <commit-sha>     # 任意（推奨）
   tools/muse/build_webgl.sh <commit-sha>            # BUILD_ID が表示される
   tools/muse/publish_webgl.sh <build_id>            # ARTIFACT_COMMIT が表示される
   ```
   Unity が終了コード 198 の場合はライセンス無効。cc-muse の `scripts/restore_environment.sh` で復旧してから再実行する。
3. 公開（承認）: cc-repet の Actions → **pages** → Run workflow で `artifact_commit` と `build_id` を入力する。
4. Step Summary で、ソースコミット・manifest の SHA-256・ファイル数を確認する。

## 3. 検証規則（tools/pages/webgl_manifest.py）

| 項目 | 規則 |
|---|---|
| 形式 | `schema = repet.webgl-manifest/1`、build_id = `<UTC 時刻>-<コミット短縮>`、ディレクトリ名と一致 |
| ソース | `source.repository = sst030164/cc-repet`、40 桁のコミット。**cc-repet main に含まれること**（Actions で確認） |
| ファイル | マニフェストと実ファイルが完全一致（過不足なし）、サイズと SHA-256 一致 |
| 許可 | 拡張子 html / js / wasm / data / css / png / ico / json / svg / jpg / jpeg / webp。隠しファイル・`..`・シンボリックリンク・特殊ファイル不可 |
| 上限 | 1 ファイル 50 MB、合計 200 MB、500 ファイル。index.html 必須 |
| 上書き | 同じ build_id への上書き不可（作成時・push 時） |

Muse での作成と Actions での検証は同じスクリプトで行う。テストは `tools/pages/test_webgl_manifest.py`（19 件。tools-ci で実行）。

## 4. 鍵の管理（ADR-0010）

- ローテーション: 90 日ごと、漏えいの疑い、担当変更時。手順: Muse で新しい鍵を作る → cc-repet-artifacts に新しい公開鍵を登録 → publish_webgl.sh の `ARTIFACTS_KEY` を切り替えて 1 回 push を確認 → 古い Deploy Key を削除 → 古い秘密鍵を削除。
- 漏えい時: Deploy Key を即削除。影響は cc-repet-artifacts のみ（cc-repet は書き換えられない）。Pages は公開時の検証で、main に含まれないソースや不整合なファイルを拒否する。

## 5. 未検証事項

- AR 関連パッケージを含むプロジェクトの WebGL コンパイルとビルド（Muse）
- WebGL での表示（IMGUI の英語表示、マウス操作、ペットの動き）
- 成果物リポジトリへの push と Pages へのデプロイ
- Pages のサブパス（/cc-repet/）での読み込み

## 結果

### 2026-12-13 1回目（Muse ビルド。公開せず）

| 項目 | 結果 |
|---|---|
| ソース | cc-repet main `5aa8496f680c297c709c41ade7aebef1180366fd`（PR #1 のマージ） |
| EditMode テスト（Muse） | **26 件すべて合格**（失敗 0、スキップ 0）。Unity のコンパイル成功を初確認 |
| WebGL ビルド（Muse） | 成功（エラー 0・警告 0）、17 ファイル、44,597,758 bytes（wasm 37 MB）、約 19 分 50 秒 |
| 成果物 | build_id `20261213T121414Z-5aa8496`、cc-repet-artifacts `34cda2eb9dd7c35f05fb1440ba2fd5c6570cf1de` |
| 独立検証（Claude Code） | webgl_manifest.py verify 合格、ソースコミットが main に含まれることを確認 |
| 表示確認（Claude Code、ヘッドレス Chrome + SwiftShader、480×800） | 起動・3D ビューワー表示・60 fps・クリック／ドラッグ操作は動作。**不具合 3 件で公開見送り** |

見つかった不具合（PR #2 で修正）:

1. ペットが画面下端に寄り、ボタンに隠れる（ジャイロなしでカメラが水平のまま）→ ジャイロなし時にカメラを 28° 見下ろす
2. 標準テンプレートの描画領域が 960×600 固定で、縦長画面で左右が切れ HUD の文字が見切れる → 画面いっぱいの専用テンプレート（Assets/WebGLTemplates/Repet）。差し替え後の表示を確認済み
3. `CapsuleCollider` / `SphereCollider` が存在しないというエラー（CreatePrimitive が付ける Collider が WebGL のコード除去で削除）→ Collider を付けない基本図形の生成に変更
4. （軽微）WebGL でのジャイロ接続によるセンサーエラー、ファビコン 404 → WebGL ではジャイロを使わない、空のアイコンを指定

Muse 側で発生し対処された事項（スクリプトに反映）:

- 永続化領域での fchown EPERM により EditMode テストが失敗 → 検証用コピーの既定を `/root/cc-repet-mobile` に変更
- 成果物リポジトリが空で main がなかった → Muse が初期コミット `146529d` を作成。publish_webgl.sh は main がない場合に明示的に停止し、fetch の refspec を明示するよう変更

観察: ビルド時間（約 20 分）とサイズ（44.6 MB）は cc-muse のサンプル（約 5 分）より大きい。AR 関連パッケージと IL2CPP によるものと推定（未分析）。P1 でコード除去レベル等を検討する。
