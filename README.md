# cc-repet — ARペットライフ（仮称 Re:Pet）

「いつでも、どこでも、ペットと暮らそう。」犬・猫をスマホの AR 空間で迎えて触れ合うアプリの開発リポジトリです。

## 現在の状態

- フェーズ: **P0（初期 AR 技術検証）**。詳細は [docs/progress.md](docs/progress.md)。
- 本リポジトリの内容は検証段階のものであり、製品仕様として確定していません。決定事項は [docs/decision-register.md](docs/decision-register.md) を参照してください。

## 構成（現時点）

```
.
├── CLAUDE.md                 # 共通の開発規則
├── apps/mobile/              # Unity（P0 試作）
├── tools/pages/              # WebGL 成果物のマニフェスト作成・検証
├── tools/muse/               # Muse で実行するテスト・WebGL ビルド・成果物 push
├── .github/workflows/        # pages（検証して Pages 公開）、tools-ci
├── docs/
│   ├── decision-register.md  # 意思決定台帳（D01〜D50）
│   ├── decisions/            # ADR
│   ├── environment.md        # 実行環境
│   ├── progress.md           # 進捗・次の作業・ブロッカー
│   └── verification/         # 検証記録
```

`apps/mobile/`（Unity）などは必要になった時点で追加します。後続フェーズ用のディレクトリは先行作成しません。
