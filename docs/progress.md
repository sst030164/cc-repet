# 進捗

GitHub Issue を作業状態の正本とする方針だが、現環境では `gh` が未認証のため、当面は本ファイルで管理する。

## 現在のフェーズ

**P0（初期 AR 技術検証）— ラインA 第1段**（2026-12-13 承認）

| # | 作業 | 状態 |
|---|---|---|
| ① | cc-repet の初期化（CLAUDE.md・台帳・ADR） | 完了 |
| ② | Unity の AR 試作（仮モデル。6DoF と 3DoF の自動切替） | 実装済み・未コンパイル（ブランチ feature/p0-ar-prototype） |
| ③ | Muse で Android APK をビルドし、メモリ・時間を計測 | スクリプト作成済み・未実行（docs/verification/p0-01-android-build.md） |
| ④ | 実機確認（A73: 3DoF、ARCore 対応端末: 6DoF。画面録画） | 未着手（端末待ち含む） |

完了条件:
- 文書骨格と Unity プロジェクトが PR 経由で main に入っている
- Muse で APK ビルドが成功し計測値を記録（失敗時は原因と代替案を記録）
- A73 で 3DoF 簡易 AR、ARCore 対応端末で平面検出・配置・追跡・再配置を確認し、録画で残す
- 未実行のものは未検証と明記

対象外: 商品モデル（ラインB）、iOS のビルド・署名と Apple 登録、P1 本実装、クラウド・課金。

## 並行して協議中

ラインB（商品モデル）に向けて D37（主対象・差別化）→ D38（コア体験）→ D06（画風）の順に協議する。

## ブロッカー・ユーザーへの依頼

- ARCore 対応 Android 端末の用意（候補: 中古 Pixel 7a / 8a。Google Play 搭載の国内版）
- Muse でのコマンド実行（手順は ③ で提示）
- `gh` 未認証: Issue / PR の作成可否を確認中

## 自律判断した軽微事項

- 描画パイプライン: P0 は Built-in（Muse のメモリ・ビルド時間を優先）。計画提示時の「URP 仮採用」から変更。P1 設計で再判断
- 入力: 旧 Input Manager と Input System の併用
- Android の最小 API レベル: 29（P0 のみ。対応範囲は P1 で決める）

## 未検証事項

- Muse での Android（IL2CPP・arm64・Gradle）ビルドの成否とメモリ
- Unity 6000.3.10f1 と AR Foundation 系パッケージの互換性
- iPhone Air の LiDAR 非搭載（見込み）
- 国内の AR 対応端末比率（約 8〜9 割は粗い推定）

最終更新: 2026-12-13
