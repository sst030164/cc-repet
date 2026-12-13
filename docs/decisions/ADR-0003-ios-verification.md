# ADR-0003: D03 iOS 検証の経路

- 状態: 合意済み
- 日付: 2026-12-13
- 決定者: ユーザー（協議に基づく）

## 決定

Android を先行して AR 検証を進める。iOS は GitHub Actions の macOS ランナーでビルドし、TestFlight 等で iPhone 実機に導入する経路を P0 内で別途検証する。

## 却下した案

Mac を用意する／iOS を後回し（P1 未完了扱い）

## 理由・根拠

手元に Mac がなく、Android は Muse でビルドして APK を入れるだけで検証を回せるため。

## 影響範囲・未検証事項

Apple Developer Program（有料・年会費）と署名設定が必要。費用発生前に別途承認を得る。Unity ライセンスの CI 利用条件も確認する。

## 再検討の条件

macOS CI での署名・配布が成立しない場合
