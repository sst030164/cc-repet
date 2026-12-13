# エージェント間連携設計

ADR-0007 の具体化。役割・責任・承認の流れを定義する。依頼の書式は [agent-task-protocol.md](agent-task-protocol.md)。

## 1. 登場者と責任

| 主体 | 責任 | 権限 |
|---|---|---|
| ユーザー | 方針・承認・費用・公開の判断。Muse とのチャット窓口。ラベル付与（実行の許可） | すべて |
| Claude Code | 設計・計画、Unity / AR / Web / バックエンド開発、Muse への依頼作成、成果物レビュー、統合・テスト、文書・進捗管理 | cc-repet への push・Issue / PR 作成（承認範囲内） |
| Muse | Blender による 3D 制作、Blender Python、加工・軽量化、リグ・アニメーション、画像・動画、品質検証（Unity 取り込み確認を含む）、**Unity WebGL ビルド**（ADR-0009） | 依頼された範囲の実行。成果物は成果物専用リポジトリ（cc-repet-artifacts）にだけ push（ADR-0010） |
| GitHub Actions | 成果物の検証と GitHub Pages への公開（Unity はビルドしない。ADR-0009）、tools のテスト | 読み取り＋Pages デプロイのみ |

## 2. 流れ

```mermaid
sequenceDiagram
  participant U as ユーザー
  participant C as Claude Code
  participant G as GitHub (cc-repet)
  participant M as Muse
  C->>U: 依頼案（目的・入力・受入条件・費用）
  U->>C: 承認
  C->>G: Issue 作成（muse:blender-request 以外の状態）
  U->>G: 承認ラベル付与（実行許可）
  M->>G: 定期確認で検出（15 分間隔）
  M->>M: Blender 実行・自己検証
  M-->>U: Step 1: Muse チャットへ報告
  M->>G: Step 2 以降: cc-repet-artifacts へ成果物 push・報告コメント
  C->>G: 成果物取得・レビュー・PR
  C->>U: レビュー結果・統合判断
```

## 3. 段階（P0-11）

| 段階 | 内容 | Claude Code の作業 | 合格条件 |
|---|---|---|---|
| Step 1 | 依頼の伝達 | 依頼 Issue の作成（承認後） | Muse が検出・実行し、チャットに所定形式で報告。GitHub への書き込みなし |
| Step 2 | 成果物の返却（題材: WebGL ビルド） | 取得・検証・Pages 公開の確認 | Muse が cc-repet-artifacts へ push。マニフェスト検証に合格 |
| Step 3 | 双方向 | レビュー・修正依頼・統合 | 修正依頼から再提出まで 1 往復完了 |

詳細と記録は [verification/muse-integration.md](verification/muse-integration.md)。

## 4. 並行作業

連携基盤の完成を待たずに進める作業:

- Claude Code: Unity AR 試作、WebGL 公開の仕組み（pages / tools-ci）、プロトコル設計
- ユーザー × Claude Code: D38（コア体験）→ D06（画風）→ D07（初期品種）→ D08（素材制作）
- Muse: Step 1 構築、Blender による制作方式の調査（P0-03 の下準備）

## 5. 原則

- Muse への依頼は承認済みの範囲だけ。費用（有料素材・外部 AI）が発生する依頼は事前承認。
- Muse の成果物は Claude Code が検証し、ユーザーが視覚レビューで承認する。自己検証の結果だけで合格にしない。
- 商品モデルの素材は権利（素材台帳）を確認してから使う。公開リポジトリに再配布禁止の素材を置かない（置き場所は D08 で決める）。
