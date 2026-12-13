# CLAUDE.md（ルート・共通規則）

ARペットライフ（仮称 Re:Pet）の開発リポジトリ。ルールは最小限から始め、反復作業が明確になってから追加する（ADR-0006 / D45）。

## 正本

- プロダクト要求・開発方針: マスター設計書 `ar_pet_master_design_v0.5.md`（ユーザー保管。本リポジトリは公開のため未格納）
- 意思決定: [docs/decision-register.md](docs/decision-register.md) と [docs/decisions/](docs/decisions/)
- 現在のフェーズ・次の作業・ブロッカー: [docs/progress.md](docs/progress.md)
- 実行環境: [docs/environment.md](docs/environment.md)

セッション開始時に progress.md・decision-register.md・Git 状態を確認し、終了時に progress.md を更新する。

## 必須制約

- フェーズ順（P0→P1→…→P6）を守り、ユーザー承認なしに次フェーズへ進まない。後続フェーズの先行実装・空プロジェクト作成をしない。
- P1/P2 ではバックエンド、クラウド、認証、Web管理、課金、外部AI、プッシュ通知を実装しない。
- 推奨案は承認されるまで「未決」。合意済み事項は台帳で確認し、再質問しない。
- 有料API・クラウド作成・本番公開・課金設定・破壊的変更・外部への写真送信・費用が発生する操作は事前承認。
- 実行していないテスト・実機確認を成功と報告しない。未検証は未検証と明記する。
- 秘密情報・ライセンスファイル・署名鍵を Git やログに入れない。
- **本リポジトリは公開**。購入素材や再配布禁止の資産、ユーザー写真、非公開資料を置かない。

## 作業の流れ

Issue（または progress.md）→ 作業ブランチ → 実装・テスト → PR（変更理由・実行コマンド・結果・画像動画・残課題・切戻し）→ 視覚・実機レビュー → 承認 → main 統合。

## 環境の役割（ADR-0002 / 0007 / 0009 / 0010）

- Claude Code: メイン開発エージェント（設計・Unity/AR・Web・統合・レビュー・進捗管理）
- Muse: Blender による 3D 制作専任。依頼は GitHub Issue（[agent-task-protocol.md](docs/agent-task-protocol.md)、ADR-0007）
- Muse: Unity WebGL ビルド（Pages 公開用 3D ビューワー。ADR-0009）。成果物は cc-repet-artifacts へ（ADR-0010）
- GitHub Actions: 成果物の検証と GitHub Pages 公開。Unity はビルドしない（ADR-0009）。ネイティブ AR ビルドの場所は D53（未決）
- ユーザーの Windows PC: 成果物の確認、実機への APK 導入
- 実機: iPhone Air、ARCore 対応 Android（調達中）、OPPO A73（AR 非対応端末の検証機）

Muse への依頼内容は cc-muse の CLAUDE.md / docs/environment.md の制約（メモリ・ヘッドレス・ライセンス回避の禁止）に合わせる。Muse への依頼 Issue の作成・ラベル付与はユーザー承認後に行う。

各システム直下の CLAUDE.md（例: apps/mobile/CLAUDE.md）は、そのシステムを作成した時点で追加する。
