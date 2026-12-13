# apps/mobile — Unity（P0 試作）

## 前提

- Unity 6000.3.10f1（Unity 6.3 LTS）、Built-in Render Pipeline（Muse のメモリ制約のため P0 は Built-in。URP 移行は P1 設計で判断）
- AR Foundation / ARCore XR Plugin / ARKit XR Plugin 6.3.1（仮。Muse で解決結果を確認して更新する）
- 入力: 旧 Input Manager（タップ・ジャイロ）と Input System（AR の姿勢）を併用（Active Input Handling = Both）

## 構成

| パス | 内容 |
|---|---|
| `Assets/Repet/Core/` | 表示・入力・AR に依存しない計算と状態機械（asmdef `Repet.Core`）。EditMode テストの対象 |
| `Assets/Repet/Runtime/` | 起動・表示方式（6DoF / 3DoF）・入力・HUD・仮モデル |
| `Assets/Repet/Editor/` | 設定・シーン生成（`P0ProjectSetup.Run`）と Android ビルド（`P0Build.BuildAndroid`） |
| `Assets/Repet/Tests/EditMode/` | `Repet.Core` のテスト |
| `Assets/Repet/Generated/` | 生成物（Git 管理外） |
| `Tools/muse/` | Muse で実行するスクリプト（環境確認・テスト・ビルド） |

## ルール

- シーン・素材・Player/XR 設定は手で編集せず `P0ProjectSetup` を変更する（GUI 操作を前提としない）。
- 判断ロジックは `Repet.Core` に置き、テストを付ける。
- 仮モデル（`ProvisionalPet`）は技術検証用であり、商品モデルと混同しない。
- `.meta` は Git 管理する。Unity が設定ファイルを更新したら、Muse の検証用コピーとの差分を確認してコミットする。
- 実機で確認していない AR 挙動を「動作確認済み」と書かない。
