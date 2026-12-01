# Transfontor for Android

テキストを、数学英数字記号などの Unicode 文字に変換する Android アプリです。Windows 向けアプリケーション [Transfontor](https://github.com/vor-ges/Transfontor) の、独立した Android 版です。

[English](README.md)

## 概要

Transfontor for Android は、他のアプリのテキスト、またはアプリ内で入力・貼り付けたテキストを Unicode 文字に変換します。

他のアプリで文字列を選択し、テキスト選択メニューから Transfontor を選んで、変換スタイルをタップします。編集可能な入力欄では選択範囲が直接置き換わります。置き換えられない場合は、変換結果がクリップボードにコピーされます。

## 機能

- Unicode テキスト変換 — テキストを、数学英数字記号などの Unicode 文字に変換します。
- 23 種類の変換スタイル — Bold、Italic、Script、Fraktur、Monospace、Double-Struck、Circled、Squared、Fullwidth、Superscript、Subscript など、Windows 版と同じスタイルとグループを備えています。
- 3 つの使い方 — テキスト選択メニュー、共有メニュー、アプリ本体から使えます。
- スタイルのプレビュー — 各スタイルに、入力した文字列をそのスタイルで変換したプレビューを表示します。
- 多言語対応 — English、日本語、Deutsch、한국어、簡体字中国語、繁体字中国語、Türkçe に対応しています。アプリ右上の丸いボタンで言語を切り替えられます。
- テーマ — 白、グレー、黒から選べます。言語ボタンの左にある、太陽の丸いボタンで切り替えます。
- 権限不要 — Android の権限を要求しません。

## 変換スタイル

変換スタイルは次のグループに分類されています。画面では、グループ名を見出しにした縦一列のリストとして表示します。

| グループ | スタイル |
| --- | --- |
| Serif | Bold, Italic, Bold Italic |
| Sans-Serif | Regular, Bold, Italic, Bold Italic |
| Script | Regular, Bold, Chancery |
| Fraktur | Regular, Bold |
| Monospace | Monospace |
| Double-Struck | Double-Struck |
| Circled | Regular, Negative |
| Squared | Regular, Negative |
| Parenthesized | Parenthesized |
| Small Capitals | Small Capitals |
| Fullwidth | Fullwidth |
| Super/Sub | Superscript, Subscript |

スタイルごとに対応する文字は異なります。対応する Unicode 文字がない文字、改行、空白は、そのまま維持されます。変換は Unicode コードポイント単位で行うため、絵文字などのサロゲートペアも正しく扱えます。

## 動作環境

- Android 7.0 (API 24) 以上
- Android 16 (API 36) 向けにビルド

## インストール

[GitHub Releases](https://github.com/vor-ges/Transfontor-for-Android/releases) から最新の APK をダウンロードしてインストールしてください。ファイルを開くアプリに対して、提供元不明のアプリのインストールを許可する必要がある場合があります。

パッケージ ID: `io.github.vor_ges.transfontor`

## 使い方

### 1. テキスト選択メニューから

1. 任意のアプリで文字列を選択します。
2. テキスト選択メニューから「Transfontor」を選びます。アプリや Android のバージョンによっては、「︙」メニューの中にあります。
3. 変換スタイルをタップします。

選択元によって、動作が変わります。

| 選択元 | 結果 |
| --- | --- |
| 編集可能な入力欄 | 選択していた文字列が、変換結果に置き換わります。 |
| 読み取り専用のテキスト (Web ページなど) | 変換結果がクリップボードにコピーされ、Transfontor が閉じます。 |

編集可能かどうかが Transfontor に渡されない場合は、元の文章を意図せず変更しないよう、読み取り専用として扱います。

戻る操作で変換をキャンセルでき、元の文字列は変更されません。

### 2. 共有メニューから

アプリのテキスト選択メニューに Transfontor が表示されない場合は、そのアプリの共有ボタンを使います。

1. テキストを共有し、「Transfontor」を選びます。
2. 共有された文字列で、スタイル選択画面が開きます。
3. 変換スタイルをタップします。変換結果がクリップボードにコピーされ、Transfontor が閉じます。

アプリによっては、選択した文字列ではなくそれ以外を共有する場合があります。たとえばブラウザは、選択した文字列ではなくページの URL を共有することがあります。

### 3. アプリから

1. Transfontor を開き、文字列を入力または貼り付けます。
2. 「スタイルを選択」をタップします (入力内容を消すには「リセット」をタップします)。
3. 変換スタイルをタップします。変換結果がクリップボードにコピーされ、Transfontor が閉じます。

戻る操作は 1 つ前の画面に戻ります。スタイル選択画面からは入力画面に戻り、入力画面ではアプリが閉じます。バックグラウンドに移っても、入力内容と今の画面は保持されます。

### 言語とテーマ

アプリ右上の 2 つの丸いボタンで、テーマと言語を切り替えます。

- テーマ (太陽) — タップするたびに、白 → グレー → 黒 → 白 の順に切り替わります。テキスト選択メニューや共有メニューから開く画面を含め、アプリのすべての画面に反映されます。
- 言語 (地球) — 対応している言語のメニューが開きます。選ぶまでは端末の言語に合わせます (対応していない言語のときは English)。

どちらの設定も保存され、次回起動時も保たれます。テキスト選択メニューと共有メニューの「Transfontor」の表記は、翻訳されません。

## 注意事項

- Transfontor はフォント自体を変更するのではなく、文字を別の Unicode 文字に置き換えます。
- 変換後の文字の見え方は、表示するアプリやフォントの Unicode 対応状況に依存します。端末によっては、一部の文字が空の四角で表示される場合があります。
- すべての文字がすべてのスタイルに対応しているわけではありません。変換できない文字はそのまま維持されます。選んだスタイルで変換できる文字が 1 つもない場合は、メッセージを表示し、何も返さず、何もコピーしません。
- テキスト選択メニューに Transfontor が表示されるかどうか、またその位置は、対象アプリと Android のバージョンに依存します。選択文字列の置き換えも対象アプリの動作に依存し、すべてのアプリでの動作は保証されません。
- クリップボードへの書き込みは、スタイルをタップしたときだけ行います。それまでのクリップボードの内容は復元しません。
- Android 13 以降では、クリップボードへの書き込み時にシステムの確認表示が出ます。
- スタイル名とグループ名は、Windows 版と同じく、どの言語でも英語で表示します。

## 開発

- 言語: C# 14
- フレームワーク: .NET 10 / .NET for Android (`net10.0-android36.0`)
- 最小 Android API: 24 (`SupportedOSPlatformVersion` 24.0)
- UI: Android ネイティブの View (.NET MAUI は使用しません)
- テスト: xUnit

| プロジェクト | 内容 |
| --- | --- |
| `src/Transfontor.Core` | プラットフォーム非依存の Unicode 変換エンジンとスタイル定義 |
| `src/Transfontor.Android` | Android アプリ (Activity、UI、Intent 処理) |
| `tests/Transfontor.Core.Tests` | 変換エンジンとスタイル定義のテスト |

変換エンジンは Windows 版からコピーしたもので、このリポジトリ内で独立して管理しています。元のリポジトリへの submodule やプロジェクト参照はありません。

ビルドとテスト (.NET 10 SDK と Android ワークロードが必要です):

```
dotnet test tests/Transfontor.Core.Tests
dotnet build src/Transfontor.Android -c Debug
pwsh tools/Verify-Manifest.ps1
```

`tools/Verify-Manifest.ps1` は、アプリをビルドし、生成されたマニフェストにテキスト選択メニューと共有メニュー用の intent-filter が含まれていることを検査します。固定しているバージョンは [docs/ENVIRONMENT.md](docs/ENVIRONMENT.md)、実機での確認項目は [docs/DEVICE-TEST.md](docs/DEVICE-TEST.md) に記録しています。

## バージョン

`0.3.0`

## 作者

- [vor-ges](https://github.com/vor-ges)
- [nur-ieren](https://github.com/nur-ieren)

## ライセンス

このプロジェクトは [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0) (SPDX: `PolyForm-Noncommercial-1.0.0`) の下で配布されています。

- 個人利用、趣味、研究、教育機関、非営利団体、公的機関による非商用の利用、改変、再配布は許可されます。
- 企業による業務目的の利用を含む商用利用は許可されません。
- このソフトウェアを再配布する場合は、ライセンス条項のコピー (または上記 URL) と、次の `Required Notice` の行を含める必要があります。
- これはソース公開型のライセンスであり、Open Source Initiative (OSI) が定義するオープンソースライセンスではありません。

`Required Notice: Copyright (c) 2026 vor_ges and nur_ieren`
