# 実行環境

調査日: 2026-12-13。環境に変更があれば更新する。

## 役割（ADR-0002）

| 環境 | 役割 | 備考 |
|---|---|---|
| Claude Code on the web | 設計書・ソース・スクリプトの作成、PR 作成 | Linux・2 CPU・GPU なし。Unity / Blender は未導入。`gh` は未認証 |
| Muse | Blender による 3D 制作、Unity WebGL ビルド（ADR-0007 / 0009） | 詳細は cc-muse の docs/environment.md。外部から接続不可。GitHub Issue による非同期依頼（構築中）。成果物は cc-repet-artifacts へ（ADR-0010） |
| GitHub Actions | 成果物の検証と Pages 公開、tools のテスト（ADR-0009） | 標準ランナーのみ。Unity はビルドしない |
| ユーザーの Windows PC | 成果物確認、APK の実機導入 | |
| 実機 | AR 動作確認 | 下表 |

## Muse（cc-muse より要約）

- Ubuntu 24.04、4 vCPU、メモリ約 7.8 GiB（空きは通常 400〜800 MiB）、GPU・GUI なし、Xvfb あり
- Blender 4.5.17 LTS（`/home/hatch/bin/blender`）
- Unity 6000.3.10f1（Unity 6.3 LTS、Personal）。**必ず `/home/hatch/bin/unity-run` 経由で実行**。追加モジュールは現在 WebGL Build Support のみ
- Git LFS 未導入。永続化領域は `/home/hatch/`（150 GB）
- 実績: WebGL ビルドでピーク RSS 約 1.4 GiB、スワップ使用あり

## Muse でネイティブビルドを行う場合（D53 の候補・未決）

Muse の Unity は WebGL のみ導入済み。ネイティブ（Android）ビルドを Muse で行う場合（D53 の候補）に必要なもの:

| 項目 | 内容 |
|---|---|
| Android Build Support | Android SDK / NDK / OpenJDK を Unity CLI の正規手順で追加 |
| AR パッケージ | AR Foundation、Google ARCore XR Plugin、Apple ARKit XR Plugin |
| ビルド設定 | ARCore は 64bit 必須のため IL2CPP・ARM64 |

## 実機（ADR-0004）

| 端末 | 用途 | AR |
|---|---|---|
| iPhone Air | iOS 代表機 | ARKit 対応。LiDAR 非搭載見込み（未確認） |
| ARCore 対応 Android（調達中） | Android 代表機・6DoF 検証 | 候補: Pixel 7a / 8a |
| OPPO A73 | AR 非対応端末・3DoF 簡易 AR の検証 | ARCore 対応一覧に掲載なし |
