# 環境ごとにできること

調査日: 2026-12-13。各エージェントが「どこで何ができるか」を誤らないための早見表。詳細は [environment.md](environment.md)。

| 環境 | できる | できない・未確認 |
|---|---|---|
| Claude Code（クラウド Linux） | cc-repet の取得・push、cc-repet の Issue / PR / Actions の API（プロキシ経由）、cc-muse の匿名読み取り（git） | Unity・Blender の実行、`gh` CLI（トークン無効）、cc-muse の Issue API、Docker Hub への接続、ユーザー PC・Muse への接続 |
| GitHub Actions（cc-repet、標準ランナー） | Unity EditMode テスト、Android APK ビルド（Secrets 登録後） | ライセンス未登録の間は実行しない。6000.3.10f1 イメージの有無は未確認 |
| Muse（Ubuntu 24.04、4 vCPU、約 8 GB、GPU なし） | Blender 4.5.17 LTS のヘッドレス実行、GitHub へのアウトバウンド SSH、定期実行（構築中） | 外部からの起動・接続。GitHub への書き込みは未設定（Deploy Key は読み取り専用）。Unity は担当外（ADR-0007） |
| ユーザーの Windows PC | 成果物の確認、APK の端末導入、Unity Hub でのライセンス取得 | — |
| 実機 | iPhone Air（ARKit）、OPPO A73（ARCore 非対応 → 3DoF）、ARCore 対応 Android（調達中） | iOS への導入は Apple Developer Program 登録後 |

## 記載の食い違い（要確認）

- Muse の報告では「Unity: 未導入」だが、cc-muse の docs/environment.md と 2026-12-13 の check_env.sh の結果では Unity 6000.3.10f1（Linux / WebGL）が `/home/hatch/tools/unity/` に存在する。ADR-0007 により Unity は Muse の担当外とし、どちらであっても計画に影響しないようにした。
