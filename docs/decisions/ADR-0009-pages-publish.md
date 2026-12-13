# ADR-0009: Unity WebGL の GitHub Pages 公開方式（D52 改訂）

- 状態: 合意済み（ユーザー決定、2026-12-13）
- 日付: 2026-12-13
- 置き換え: ADR-0008

## 決定

**方式 B**: Muse で Unity WebGL をビルドし、検証済みの成果物を GitHub Actions 経由で GitHub Pages に公開する。

1. 既存の cc-muse の Blender・Unity 環境（unity-run、WebGL 設定、メモリ監視、ライセンス復旧手順）を最大限再利用する。
2. GitHub Actions では Unity をビルドしない。Unity のライセンス・認証情報を GitHub Secrets に登録しない。
3. Muse → GitHub の受け渡しは最小権限で行う（ADR-0010 / D54）。
4. 公開前に、ソースコミットと成果物の対応、SHA-256 の整合性、公開対象ファイル（許可リスト）を検証する（[pages-publish.md](../verification/pages-publish.md)）。
5. 公開は手動実行（workflow_dispatch）とし、実行を公開の承認とみなす。
6. GitHub Pages は **3D ビューワー・デモ用**であり、AR 機能の完成条件とは分ける（AR Foundation は WebGL 非対応）。
7. iPhone / Android 向けネイティブ AR ビルドは D53 として別途決める。MVP 完成に必須の作業として全体計画から除外しない。

## 比較（要約）

| 観点 | A: Actions でビルド | B: Muse でビルド（採用） |
|---|---|---|
| ライセンス | Personal の .ulf を Secrets に登録・更新 | Muse で正規の CLI 手順により有効化済み。VM 交換時は手動で復旧 |
| 認証情報 | Unity アカウントのメール・パスワードを GitHub に保存 | GitHub に Unity の認証情報を置かない。Muse に成果物リポジトリへの書き込み鍵 |
| 完全自動化 | 可 | 不可（Issue 依頼・定期実行・ライセンス復旧が介在） |
| 既存環境 | 再利用なし | cc-muse の WebGL パイプラインを再利用 |
| 運用 | ライセンス期限への対応 | VM 交換時のライセンス復旧、メモリ監視 |

## 受け入れたトレードオフ

- 完全自動化はできない。VM 交換後はライセンス復旧（ブラウザでのサインイン）が必要。
- Muse のメモリ制約（WebGL ビルドでピーク約 1.4 GiB）。

## 未検証事項

- AR 関連パッケージを含むプロジェクトの WebGL コンパイル
- アカウントでの Pages 有効化と、Actions からのデプロイ
