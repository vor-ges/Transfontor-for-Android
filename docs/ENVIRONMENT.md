# 開発環境(固定するバージョン)

| 項目 | 値 |
|---|---|
| .NET SDK | 10.0.1xx (global.json: 10.0.100, rollForward=latestFeature) |
| C# | 14 (Directory.Build.props) |
| Android TFM | net10.0-android36.0 (Android プロジェクト追加時) |
| SupportedOSPlatformVersion | 24.0 |
| IDE | Visual Studio 2026 Community + Android ワークロード |
| テスト | xUnit 2.9.3 / Microsoft.NET.Test.Sdk 17.14.1 |

Android SDK / Build-Tools / JDK の具体的バージョンは、Android プロジェクト追加後に
実際にビルドが通った組み合わせをここへ追記する。

## ビルド・テスト
    dotnet test Transfontor.slnx

## 参照元
Windows 版 (vor-ges/Transfontor) は参照専用。Core の変換ロジックは本リポジトリへコピーして独立管理し、
ProjectReference / submodule は使用しない。

## Android ワークロードの固定
初回にビルドが通った環境で次を実行し、出力を `docs/workload-rollback.json` として保存する。
    dotnet workload install android
    dotnet workload update --print-rollback > docs/workload-rollback.json
別マシンでは `dotnet workload update --from-rollback-file docs/workload-rollback.json` で同じ版に揃える。

## ビルド・実行 (Android)
    dotnet build src/Transfontor.Android -c Debug
    dotnet build src/Transfontor.Android -t:Run -f net10.0-android36.0   # 接続中の端末/エミュレータへ

## Release APK

配布用 APK は、0.2.0 と同じ Release キーストアを使って発行する。発行前に
`TRANSFONTOR_KEYSTORE_PATH`、`TRANSFONTOR_KEYSTORE_PASSWORD`、`TRANSFONTOR_KEY_PASSWORD`
を環境変数に設定し、次を実行する。

    dotnet publish src/Transfontor.Android -c Release -f net10.0-android36.0

Release は SDK アセンブリのリンクを有効にし、AOT とデバッグシンボルを無効にする。
Debug 構成の APK や Android Debug キーで署名した APK は、配布用に使用しない。
