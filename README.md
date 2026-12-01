# Transfontor for Android

An Android app that converts text into Unicode characters, including Mathematical Alphanumeric Symbols. It is an independent Android version of the Windows application [Transfontor](https://github.com/vor-ges/Transfontor).

[日本語](README.ja.md)

## Overview

Transfontor for Android lets you convert text from other apps — or text you type or paste into Transfontor itself — into Unicode characters.

Select text in another app, choose Transfontor from the text selection menu, and pick a conversion style. In editable fields the selected text is replaced directly. Where that is not possible, the converted text is copied to the clipboard.

## Features

- Unicode Text Conversion — Converts text into Unicode characters, including Mathematical Alphanumeric Symbols.
- 23 Conversion Styles — The same styles and groups as the Windows version, such as Bold, Italic, Script, Fraktur, Monospace, Double-Struck, Circled, Squared, Fullwidth, Superscript, and Subscript.
- Three Ways to Use It — The text selection menu, the Share menu, and the app itself.
- Style Preview — Every style is listed with a preview of your own text converted in that style.
- Multilingual Interface — Supports English, Japanese, German, Korean, Simplified Chinese, Traditional Chinese, and Turkish. Switch the language from the round button at the top right of the app.
- Themes — White, Gray, and Black. Switch with the round sun button next to the language button.
- No Permissions — Does not request any Android permissions.

## Conversion Styles

The available conversion styles are organized into the following groups. The list is shown as a single vertical list with the group names as headings.

| Group | Styles |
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

The characters supported by each style vary. Characters without a corresponding Unicode character are left unchanged, as are line breaks and spaces. Conversion works on Unicode code points, so surrogate pairs such as emoji are handled correctly.

## Requirements

- Android 7.0 (API 24) or later
- Built for Android 16 (API 36)

## Installation

Download the latest APK from the [GitHub Releases](https://github.com/vor-ges/Transfontor-for-Android/releases) page and install it. You may need to allow installation from unknown sources for the app you use to open the file.

Package ID: `io.github.vor_ges.transfontor`

## Usage

### 1. From the Text Selection Menu

1. Select text in any app.
2. Choose "Transfontor" from the text selection menu. Depending on the app and the Android version, it may be under the overflow ("⋮") menu.
3. Tap a conversion style.

What happens next depends on the source of the selection:

| Selection | Result |
| --- | --- |
| Editable text field | The selected text is replaced with the converted text. |
| Read-only text (for example, a web page) | The converted text is copied to the clipboard and Transfontor closes. |

If the app does not tell Transfontor whether the text is editable, it is treated as read-only so that the original text is never changed unintentionally.

Pressing Back cancels the conversion and leaves the original text unchanged.

### 2. From the Share Menu

If an app does not show Transfontor in its text selection menu, use its Share button instead.

1. Share the text and choose "Transfontor".
2. Transfontor opens the style list with the shared text.
3. Tap a conversion style. The converted text is copied to the clipboard and Transfontor closes.

Some apps share more than the selection. For example, a browser may share the page URL instead of the selected text.

### 3. From the App

1. Open Transfontor and type or paste text.
2. Tap "Select style" (use "Reset" to clear the input).
3. Tap a conversion style. The converted text is copied to the clipboard and Transfontor closes.

Pressing Back returns to the previous screen: from the style list to the input screen, and from the input screen the app closes. The input and the current screen are kept when the app moves to the background.

### Language and Theme

The two round buttons at the top right of the app switch the theme and the language.

- Theme (sun) — Each tap cycles White → Gray → Black → White. It applies to every screen of the app, including the screens opened from the text selection menu and the Share menu.
- Language (globe) — Opens a menu of the supported languages. Until you choose one, the app follows the language of your device (English if it is not supported).

Both settings are saved and kept the next time you open the app. The "Transfontor" entry in the text selection menu and the Share menu is not translated.

## Notes

- Transfontor does not change the font itself. Instead, it replaces characters with other Unicode characters.
- The appearance of converted text depends on the Unicode support of the app and fonts used to display it. On some devices, certain characters may appear as empty boxes.
- Not all characters are supported by every style. Characters that cannot be converted are preserved unchanged. If the text contains nothing the chosen style can convert, a message is shown and nothing is returned or copied.
- Whether Transfontor appears in the text selection menu, and where, depends on the target app and the Android version. Replacement of selected text depends on the behavior of the target app; compatibility with every app is not guaranteed.
- Transfontor only writes to the clipboard when you tap a style, and does not restore the previous clipboard contents.
- Android 13 and later show their own confirmation when the clipboard is written.
- Style names and group names are shown in English in every language, as in the Windows version.

## Development

- Language: C# 14
- Framework: .NET 10 / .NET for Android (`net10.0-android36.0`)
- Minimum Android API: 24 (`SupportedOSPlatformVersion` 24.0)
- UI: Android native views (.NET MAUI is not used)
- Testing: xUnit

| Project | Description |
| --- | --- |
| `src/Transfontor.Core` | Platform-independent Unicode conversion engine and style definitions |
| `src/Transfontor.Android` | Android app: activities, UI, and intent handling |
| `tests/Transfontor.Core.Tests` | Tests for the conversion engine and style definitions |

The conversion engine is copied from the Windows version and managed independently in this repository. There is no submodule or project reference to the original repository.

Build and test (requires the .NET 10 SDK and the Android workload):

```
dotnet test tests/Transfontor.Core.Tests
dotnet build src/Transfontor.Android -c Debug
pwsh tools/Verify-Manifest.ps1
```

`tools/Verify-Manifest.ps1` builds the app and checks that the generated manifest contains the intent filters for the text selection menu and the Share menu. Pinned versions are recorded in [docs/ENVIRONMENT.md](docs/ENVIRONMENT.md), and the manual device checklist is in [docs/DEVICE-TEST.md](docs/DEVICE-TEST.md).

## Version

`0.3.0`

## Author

- [vor-ges](https://github.com/vor-ges)
- [nur-ieren](https://github.com/nur-ieren)

## License

This project is distributed under the [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0) (SPDX: `PolyForm-Noncommercial-1.0.0`).

- Noncommercial use, modification, and redistribution are permitted for personal use, hobbies, research, educational institutions, nonprofit organizations, and public institutions.
- Commercial use, including use for business purposes by companies, is not permitted.
- When redistributing this software, you must include a copy of the license terms (or the URL above) and the following `Required Notice` line.
- This is a source-available license, not an open-source license as defined by the Open Source Initiative (OSI).

`Required Notice: Copyright (c) 2026 vor_ges and nur_ieren`
