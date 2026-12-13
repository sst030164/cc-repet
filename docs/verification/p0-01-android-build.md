# P0-01 / P0-02: Android ビルドと実機確認

> **2026-12-13 改訂**: ADR-0007 / 0008 により、Unity のテストとビルドは Muse ではなく GitHub Actions（`.github/workflows/mobile-ci.yml`）で行う。下記の Muse 手順 0〜3 は取り下げ（記録として残す）。

## CI での実行（現行）

1. ユーザーが Secrets（UNITY_LICENSE / UNITY_EMAIL / UNITY_PASSWORD）を登録する
2. feature ブランチへの push、または Actions 画面の手動実行（workflow_dispatch）で起動
3. Step Summary に、テスト結果・APK のサイズと SHA-256 が出る。APK は成果物 `repet-p0-apk`（7 日保持）


状態: **未実行**（2026-12-13 作成）。実行結果は本ファイル末尾の「結果」に追記する。

## （取り下げ）0. 初回のみ: Muse にリポジトリを取得

```bash
cd /home/hatch/workspace/repositories && git clone https://github.com/sst030164/cc-repet.git
cd cc-repet && git checkout feature/p0-ar-prototype
```

## 1. 環境確認（読み取りのみ。何も変更しない）

```bash
/home/hatch/workspace/repositories/cc-repet/apps/mobile/Tools/muse/check_env.sh 2>&1 | tee /tmp/repet_check_env.txt
```

出力をそのまま共有してください。Android Build Support（SDK / NDK / OpenJDK）の導入方法は、この結果（Unity CLI が対応するコマンド）を見てから、正規の手順で提示します。

## 2. EditMode テスト（Android Build Support 不要）

```bash
/home/hatch/workspace/repositories/cc-repet/apps/mobile/Tools/muse/run_editmode_tests.sh
```

- 初回はパッケージ（AR Foundation 等）のダウンロードとインポートのため時間がかかります。
- 確認すること: 終了コード、`passed`/`failed` 件数、`error CS` の有無、メモリの要約行。
- パッケージ版の解決に失敗した場合は、ログの該当行を共有してください（manifest の版を調整します）。

## 3. Android ビルド（手順 1 の結果を受けて、導入後に実行）

```bash
/home/hatch/workspace/repositories/cc-repet/apps/mobile/Tools/muse/build_android.sh
```

- 記録されるもの: 終了コード、所要時間、最小 MemAvailable、最大スワップ、Unity 系プロセスの RSS 合計の最大、APK のサイズと SHA-256。
- 実行中は Blender や他の Unity 処理を動かさないでください（スクリプトは実行中なら停止します）。

## 4. 実機への導入と確認

APK を Windows PC にダウンロードし、端末に導入します（USB の `adb install`、またはファイル転送後に端末上で開く）。

| 端末 | 期待する表示 | 確認すること |
|---|---|---|
| OPPO A73 | 「簡易 AR（3DoF）」 | カメラ権限の要求、背景にカメラ映像、端末を回すと向きが追従、ペットのタップで反応、2 本指で大きさ・向き、「正面に戻す」、権限を拒否したときの「カメラなし表示」 |
| ARCore 対応端末（到着後） | 「床に置く AR（6DoF）」 | 平面検出、床タップで配置、別の床タップで再配置、2 本指操作、カメラを手で覆う・素早く振るなどで追跡喪失の案内と移動停止、復帰後の再開、「ペットをしまう」 |

各端末で 1〜2 分の画面録画を残してください（端末の標準の画面録画で可）。録画は公開リポジトリに置かず、共有方法は別途相談します。

## 合格条件（P0-02）

- 6DoF: 平面検出・配置・再配置・追跡喪失時の案内と復帰が対応端末で動作する
- 3DoF: 非対応端末で起動し、自動的に簡易 AR に切り替わり、カメラ映像とペットが表示される
- いずれもクラッシュせず、30 fps 前後で動作する（数値は HUD の表示値。正式な性能基準は P0-09）

## 既知のリスク・未検証事項

- パッケージ版（6.3.1）と Unity 6000.3.10f1 の組合せ
- `ARCoreSettings.GetOrCreateSettings()` など Editor API の版差（コンパイルエラーが出たら修正する）
- Muse での IL2CPP・Gradle ビルドのメモリ（WebGL でもピーク約 1.4 GiB）
- IMGUI の日本語表示（端末のフォントに依存）

## 結果

### 2026-12-13 1回目（Muse・ユーザー実行、コミット e4fa62e）

| 手順 | 結果 |
|---|---|
| check_env.sh | 終了 0。PlaybackEngines は LinuxStandaloneSupport・WebGLSupport のみ。AndroidPlayer・SDK・NDK・OpenJDK・java なし。ANDROID_/JAVA_ 環境変数なし。MemAvailable 約 1.5 GiB |
| run_editmode_tests.sh | 終了 198（Unity ライセンス無効。VM 交換によるもの）。所要 4 秒、Unity 系 RSS 最大 145 MiB。**テストは未実行・コンパイル未確認** |

前回（c171f51）の不具合 2 件（check_env の途中終了、検証用コピーの所有者保持）は e4fa62e で修正済み。

次: （方針変更）CI で実行する。Muse での Android モジュール導入は不要。
