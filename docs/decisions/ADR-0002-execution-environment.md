# ADR-0002: D02 実行環境の役割分担

- 状態: 変更済み（ADR-0007・ADR-0009・ADR-0010 で改訂。Muse は Blender と Unity WebGL ビルド、Pages 公開は GitHub Actions。ADR-0008 は廃止）
- 日付: 2026-12-13
- 決定者: ユーザー（協議に基づく）

## 決定

開発は Claude Code on the web、Blender / Unity のヘッドレス実行は Muse（ユーザーが実行）、成果物の確認と実機への導入はユーザーの Windows PC と実機で行う。

## 却下した案

Windows PC で Unity Editor を常用／CI のみ

## 理由・根拠

Muse に Blender 4.5.17 LTS と Unity 6000.3.10f1 が導入済みで、cc-muse で実行手順・メモリ監視・ライセンス復旧が整備済み。

## 影響範囲・未検証事項

Muse は空きメモリが少なく（通常 400〜800 MiB）、Android（IL2CPP / Gradle）ビルドの成否は未検証。P0-01 で実測する。

## 再検討の条件

Muse で Android ビルドが安定しない場合（代替: GitHub Actions の Linux ランナー）
