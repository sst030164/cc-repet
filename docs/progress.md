# 進捗

作業状態は当面このファイルで管理する（cc-repet の Issue / PR API は利用可能。Issue 運用はプロトコル確定後に開始する）。

レビュー中の PR: [#1 P0 第1段](https://github.com/sst030164/cc-repet/pull/1)（AR 試作と Pages 公開の仕組み。Unity・WebGL・実機は未検証）

## 現在のフェーズ

**P0（初期 AR 技術検証）**

### ラインA 第1段

| # | 作業 | 状態 |
|---|---|---|
| ① | cc-repet の初期化（CLAUDE.md・台帳・ADR） | 完了 |
| ② | Unity の AR 試作（仮モデル。6DoF / 3DoF 自動切替、WebGL は 3D ビューワー） | 実装済み・**未コンパイル**（ブランチ feature/p0-ar-prototype） |
| ③ | ビルド | WebGL: Muse 用スクリプト作成済み・未実行。ネイティブ（Android / iOS）: **D53 未決（MVP 必須）** |
| ④ | 実機確認（A73: 3DoF、ARCore 対応端末: 6DoF） | 未着手（ネイティブビルドと端末待ち） |

### Pages 公開の仕組み（B 方式、ADR-0009 / 0010。2026-12-13 承認・実装）

| # | 作業 | 状態 |
|---|---|---|
| W1 | ADR-0008 廃止、ADR-0009 / 0010 追加、D52 改訂・D53 / D54 追加 | 完了 |
| W2 | mobile-ci.yml 削除 | 完了 |
| W3 | WebGL ビルド処理・3D ビューワー（マウス操作・英語表示） | 実装済み・未コンパイル |
| W4 | Muse 用スクリプト（テスト・WebGL ビルド・マニフェスト・成果物 push） | 実装済み・shellcheck 合格・Muse で未実行 |
| W5/W6 | pages.yml（検証して公開）、マニフェスト検証とテスト 19 件 | 実装済み。テストはローカルで合格、Pages 公開は未実行 |
| W7 | 文書（pages-publish.md ほか） | 完了 |

### P0-11 エージェント間連携基盤の検証

- Step 1: Muse 側構築中。完了通知と承認の後に REQ-0001
- Step 2: 題材を WebGL ビルドの受け渡しに変更（[verification/muse-integration.md](verification/muse-integration.md)）

### 協議

D37・D38・D06・D07 合意済み。次は D08（素材制作方式）、D53（ネイティブ AR ビルドの場所。P1 開始前に必須）。

## ブロッカー・ユーザーへの依頼

- 初期設定（[pages-publish.md](verification/pages-publish.md) の 1）: cc-repet-artifacts の作成、Muse での鍵作成と Deploy Key 登録、cc-repet の Pages 有効化
- Muse の Step 1 構築完了の通知
- ARCore 対応 Android 端末の用意（候補: 中古 Pixel 7a / 8a）
- 保留: Unity ライセンスの GitHub Secrets 登録（行わない。ADR-0009）

## 自律判断した軽微事項

- 描画パイプライン: P0 は Built-in。P1 設計で再判断
- 入力: 旧 Input Manager と Input System の併用。WebGL はマウス（クリック・ドラッグ・ホイール）
- Android の最小 API レベル: 29（P0 のみ）
- WebGL の表示文言は英語（IMGUI で日本語フォントが使えないため。D43）
- Muse 用スクリプトは apps/mobile/Tools/muse から tools/muse に移し、コミット SHA 指定で実行する形に変更

## 未検証事項

- コード全体のコンパイル、パッケージ版（6.3.1）の解決、AR パッケージを含む WebGL ビルド
- WebGL の表示・操作、成果物リポジトリへの push、Pages デプロイとサブパスでの読み込み
- iPhone Air の LiDAR 非搭載（見込み）
- 国内の AR 対応端末比率（約 8〜9 割は粗い推定）

最終更新: 2026-12-13
