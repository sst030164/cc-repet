# 進捗

作業状態は当面このファイルで管理する（cc-repet の Issue API は利用可能になったが、Issue 運用はプロトコル確定後に開始する）。

## 現在のフェーズ

**P0（初期 AR 技術検証）**

### ラインA 第1段（2026-12-13 承認。D52 により実行環境を GitHub Actions に変更）

| # | 作業 | 状態 |
|---|---|---|
| ① | cc-repet の初期化（CLAUDE.md・台帳・ADR） | 完了 |
| ② | Unity の AR 試作（仮モデル。6DoF と 3DoF の自動切替） | 実装済み・**未コンパイル**（ブランチ feature/p0-ar-prototype） |
| ③ | Android APK ビルドと計測 | CI 作成済み・**未実行**（Unity ライセンスの Secrets 登録待ち） |
| ④ | 実機確認（A73: 3DoF、ARCore 対応端末: 6DoF。画面録画） | 未着手（APK・端末待ち） |

完了条件:
- 文書骨格と Unity プロジェクトが PR 経由で main に入っている
- CI で EditMode テストが成功し、APK がビルドされる（失敗時は原因と対策を記録）
- A73 で 3DoF 簡易 AR、ARCore 対応端末で平面検出・配置・追跡・再配置を確認し、録画で残す
- 未実行のものは未検証と明記

### P0-11 エージェント間連携基盤の検証（追加）

- Muse 側 Step 1 構築中。完了通知と承認の後に REQ-0001 を実施（[verification/muse-integration.md](verification/muse-integration.md)）
- Claude Code 側: プロトコル草案・依頼案を作成済み

### 協議（ラインB の前提）

D37 合意（癒やし＋育成）。D38（自由交流主軸）・D06（セミリアル、画像比較で最終承認）・D07（犬猫各1、試作は犬1匹）は推奨案を採用。次は D08（素材制作方式）と P0-03 の比較計画（Muse 連携 Step 1 の後に依頼）。

## ブロッカー・ユーザーへの依頼

- **Unity Personal ライセンスの Secrets 登録**（UNITY_LICENSE / UNITY_EMAIL / UNITY_PASSWORD。手順は ADR-0008）
- ARCore 対応 Android 端末の用意（候補: 中古 Pixel 7a / 8a）
- Muse の Step 1 構築完了の通知
- 取り消し: Muse への Android モジュール導入依頼（Unity は Muse で実行しないため不要）

## 自律判断した軽微事項

- 描画パイプライン: P0 は Built-in。P1 設計で再判断
- 入力: 旧 Input Manager と Input System の併用
- Android の最小 API レベル: 29（P0 のみ）
- Muse 用の Unity スクリプト（apps/mobile/Tools/muse）は CI 移行に伴い削除

## 未検証事項

- コード全体のコンパイル、パッケージ版（6.3.1）の解決
- GameCI の 6000.3.10f1 イメージの有無、標準ランナーでの Android ビルドの容量・時間
- iPhone Air の LiDAR 非搭載（見込み）
- 国内の AR 対応端末比率（約 8〜9 割は粗い推定）
- Muse の「Unity 未導入」報告と cc-muse 文書の食い違い

最終更新: 2026-12-13
