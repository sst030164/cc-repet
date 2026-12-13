# ADR-0008: Unity のビルド・テスト環境（D52）

- 状態: **廃止**（2026-12-13。ADR-0009 で置き換え。必須要件は「GitHub Actions 経由で GitHub Pages に公開できること」であり、Actions での Unity ビルドは必須ではないとユーザーが判断。Unity の認証情報を GitHub に置かない方式 B を採用）
- 日付: 2026-12-13
- 改訂対象: ADR-0002（Unity を Muse で実行する前提を取り下げ）

## 決定

Unity の EditMode テストと Android APK ビルドは、cc-repet の **GitHub Actions（標準の ubuntu-latest ランナー）＋ GameCI** で実行する（`.github/workflows/mobile-ci.yml`）。iOS は後続で macOS ランナーに同じ仕組みを広げる（ADR-0003）。

## 却下した案

- Muse の Unity 6000.3.10f1 を使う: ADR-0007 の役割分担（Muse は Blender 専任）と合わない。空きメモリが少ない。
- ユーザーの Windows PC で Unity を手動実行: 毎回ユーザー操作が必要で、Claude Code が修正・再実行を回せない。

## 理由・根拠

- 公開リポジトリでは標準ランナーの利用が無料（GitHub 公式の課金説明。larger runner は公開リポジトリでも有料のため使わない）。
- Claude Code がワークフローの起動・ログ・成果物を API で扱え、修正サイクルを自分で回せる。
- 標準ランナーは Muse より空きメモリに余裕がある。

## 前提・ユーザー作業

- Unity Personal ライセンスを GameCI の手順で用意し、Secrets に登録する: `UNITY_LICENSE`（.ulf の内容）、`UNITY_EMAIL`、`UNITY_PASSWORD`。GameCI の手順では、ローカルの Unity Hub で Personal ライセンスを追加して .ulf を作成する。
- Claude Code は Secrets の値を扱わない。

## 未検証事項

- 6000.3.10f1 の GameCI 公式イメージ（unityci/editor）の有無（確認できたのは 6000.3.8f1 まで）。ない場合は ProjectVersion を近い版に合わせるか、カスタムイメージを使う。
- Personal ライセンスの CI 利用が継続して動作するか（ライセンスの期限・再発行）
- 標準ランナーのディスク容量で Android イメージ（約 8 GB 圧縮）と IL2CPP ビルドが完走するか
- APK を Actions の成果物として公開リポジトリに置くこと（仮モデルのみ・7 日保持）。商品素材を含む段階では配布方法を見直す。

## 再検討の条件

- ライセンスや容量の制約で CI が安定しない場合（代替: Windows PC、または self-hosted runner）
