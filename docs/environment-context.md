# 環境ごとにできること

調査日: 2026-12-13。各エージェントが「どこで何ができるか」を誤らないための早見表。詳細は [environment.md](environment.md)。

| 環境 | できる | できない・未確認 |
|---|---|---|
| Claude Code（クラウド Linux） | cc-repet の取得・push、cc-repet の Issue / PR / Actions の API（プロキシ経由）、cc-muse の匿名読み取り（git） | Unity・Blender の実行、`gh` CLI（トークン無効）、cc-muse の Issue API、Docker Hub への接続、ユーザー PC・Muse への接続 |
| GitHub Actions（cc-repet、標準ランナー） | tools のテスト、WebGL 成果物の検証と Pages 公開（ADR-0009） | Unity のビルド（行わない方針）、Unity ライセンスの利用 |
| Muse（Ubuntu 24.04、4 vCPU、約 8 GB、GPU なし） | Blender 4.5.17 LTS、Unity 6000.3.10f1 の WebGL ビルド（ライセンス登録済み。VM 交換時は手動復旧）、GitHub へのアウトバウンド SSH、定期実行（構築中） | 外部からの起動・接続。書き込みは cc-repet-artifacts 専用の Deploy Key のみ（未設定）。Android ビルドは未導入（D53） |
| ユーザーの Windows PC | 成果物の確認、APK の端末導入、Unity Hub でのライセンス取得 | — |
| 実機 | iPhone Air（ARKit）、OPPO A73（ARCore 非対応 → 3DoF）、ARCore 対応 Android（調達中） | iOS への導入は Apple Developer Program 登録後 |

## 記載の食い違い（解消）

- Muse の報告では「Unity: 未導入」だったが、2026-12-13 にユーザーが「Muse には Unity 導入済み・ライセンス登録済み」と確認した。Unity 6000.3.10f1（Linux / WebGL Build Support のみ。Android は未導入）。
- 用途は 3D 資産の Unity 取り込み確認と、Pages 公開用の WebGL ビルド（ADR-0009）。ネイティブ AR ビルドの場所は D53 で決める。
