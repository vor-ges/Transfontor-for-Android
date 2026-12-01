namespace Transfontor.Android;

/// <summary>1 言語ぶんの画面文言。</summary>
internal sealed record Texts
{
    public required string OriginalText { get; init; }
    public required string ChooseStyle { get; init; }
    public required string ReadOnlyNote { get; init; }
    public required string TapToReplace { get; init; }
    public required string Reset { get; init; }
    public required string Copied { get; init; }
    public required string EmptyText { get; init; }
    public required string NothingToConvert { get; init; }
    public required string ConvertFailed { get; init; }
    public required string InputHint { get; init; }
    public required string GoToStyles { get; init; }
    public required string TapToCopyAndClose { get; init; }
    public required string MainUsage { get; init; }
    public required string ChangeTheme { get; init; }
    public required string ChangeLanguage { get; init; }
    public required string Result { get; init; }
    public required string OtherStyle { get; init; }
    public required string Copy { get; init; }
}

/// <param name="Code">保存・判定に使う識別子。</param>
/// <param name="NativeName">メニューに表示する、その言語での名前。</param>
internal sealed record LanguageInfo(string Code, string NativeName, Texts Texts);

internal static class Languages
{
    public const string English = "en";

    /// <summary>メニューに表示する順序。</summary>
    public static readonly IReadOnlyList<LanguageInfo> All =
    [
        new("en", "English", new Texts
        {
            OriginalText = "Original",
            ChooseStyle = "Select style",
            ReadOnlyNote = "This text is read-only. Tap a style to copy the converted text and close.",
            TapToReplace = "Tap a style to replace the selected text.",
            Reset = "Reset",
            Copied = "Copied",
            EmptyText = "There is no text to convert",
            NothingToConvert = "This style can't convert any of these characters",
            ConvertFailed = "Conversion failed",
            InputHint = "Type or paste text",
            GoToStyles = "Select style",
            TapToCopyAndClose = "Tap a style to copy the converted text and close.",
            MainUsage = "Select text in another app, then choose Transfontor from the text menu or Share. You can also type text here to convert it.",
            ChangeTheme = "Change theme",
            ChangeLanguage = "Change language",
            Result = "Result",
            OtherStyle = "Other style",
            Copy = "Copy",
        }),
        new("ja", "日本語", new Texts
        {
            OriginalText = "変換元",
            ChooseStyle = "スタイルを選択",
            ReadOnlyNote = "このテキストは読み取り専用です。スタイルをタップすると、変換結果をコピーして閉じます。",
            TapToReplace = "スタイルをタップすると、選択した文字列が置き換わります。",
            Reset = "リセット",
            Copied = "コピーしました",
            EmptyText = "変換する文字列がありません",
            NothingToConvert = "このスタイルで変換できる文字がありません",
            ConvertFailed = "変換に失敗しました",
            InputHint = "変換する文字列を入力または貼り付け",
            GoToStyles = "スタイルを選択",
            TapToCopyAndClose = "スタイルをタップすると、変換結果をコピーして閉じます。",
            MainUsage = "他のアプリでテキストを選択し、メニューまたは共有から「Transfontor」を選ぶと、Unicode のスタイルに変換できます。ここに文字列を入力して変換することもできます。",
            ChangeTheme = "テーマを変更",
            ChangeLanguage = "言語を変更",
            Result = "結果",
            OtherStyle = "別のスタイル",
            Copy = "コピー",
        }),
        new("de", "Deutsch", new Texts
        {
            OriginalText = "Originaltext",
            ChooseStyle = "Stil auswählen",
            ReadOnlyNote = "Dieser Text ist schreibgeschützt. Tippe auf einen Stil, um den umgewandelten Text zu kopieren und zu schließen.",
            TapToReplace = "Tippe auf einen Stil, um den ausgewählten Text zu ersetzen.",
            Reset = "Zurücksetzen",
            Copied = "Kopiert",
            EmptyText = "Es gibt keinen Text zum Umwandeln",
            NothingToConvert = "Dieser Stil kann keines dieser Zeichen umwandeln",
            ConvertFailed = "Umwandlung fehlgeschlagen",
            InputHint = "Text eingeben oder einfügen",
            GoToStyles = "Stil auswählen",
            TapToCopyAndClose = "Tippe auf einen Stil, um den umgewandelten Text zu kopieren und zu schließen.",
            MainUsage = "Markiere Text in einer anderen App und wähle Transfontor im Textmenü oder über Teilen. Du kannst auch hier Text eingeben und umwandeln.",
            ChangeTheme = "Design ändern",
            ChangeLanguage = "Sprache ändern",
            Result = "Ergebnis",
            OtherStyle = "Anderer Stil",
            Copy = "Kopieren",
        }),
        new("ko", "한국어", new Texts
        {
            OriginalText = "원본",
            ChooseStyle = "스타일 선택",
            ReadOnlyNote = "읽기 전용 텍스트입니다. 스타일을 탭하면 변환된 텍스트를 복사하고 닫습니다.",
            TapToReplace = "스타일을 탭하면 선택한 텍스트가 바뀝니다.",
            Reset = "초기화",
            Copied = "복사했습니다",
            EmptyText = "변환할 텍스트가 없습니다",
            NothingToConvert = "이 스타일로 변환할 수 있는 문자가 없습니다",
            ConvertFailed = "변환하지 못했습니다",
            InputHint = "텍스트를 입력하거나 붙여넣기",
            GoToStyles = "스타일 선택",
            TapToCopyAndClose = "스타일을 탭하면 변환된 텍스트를 복사하고 닫습니다.",
            MainUsage = "다른 앱에서 텍스트를 선택한 뒤 텍스트 메뉴나 공유에서 Transfontor를 고르세요. 여기에 텍스트를 직접 입력해 변환할 수도 있습니다.",
            ChangeTheme = "테마 변경",
            ChangeLanguage = "언어 변경",
            Result = "결과",
            OtherStyle = "다른 스타일",
            Copy = "복사",
        }),
        new("zh-Hans", "简体中文", new Texts
        {
            OriginalText = "原文",
            ChooseStyle = "选择样式",
            ReadOnlyNote = "此文字为只读。点按样式即可复制转换结果并关闭。",
            TapToReplace = "点按样式即可替换所选文字。",
            Reset = "重置",
            Copied = "已复制",
            EmptyText = "没有可转换的文字",
            NothingToConvert = "此样式无法转换这些字符",
            ConvertFailed = "转换失败",
            InputHint = "输入或粘贴文字",
            GoToStyles = "选择样式",
            TapToCopyAndClose = "点按样式即可复制转换结果并关闭。",
            MainUsage = "在其他应用中选择文字，然后从文字菜单或分享中选择 Transfontor。也可以直接在此输入文字进行转换。",
            ChangeTheme = "切换主题",
            ChangeLanguage = "切换语言",
            Result = "结果",
            OtherStyle = "其他样式",
            Copy = "复制",
        }),
        new("zh-Hant", "繁體中文", new Texts
        {
            OriginalText = "原文",
            ChooseStyle = "選擇樣式",
            ReadOnlyNote = "此文字為唯讀。點一下樣式即可複製轉換結果並關閉。",
            TapToReplace = "點一下樣式即可取代所選文字。",
            Reset = "重設",
            Copied = "已複製",
            EmptyText = "沒有可轉換的文字",
            NothingToConvert = "此樣式無法轉換這些字元",
            ConvertFailed = "轉換失敗",
            InputHint = "輸入或貼上文字",
            GoToStyles = "選擇樣式",
            TapToCopyAndClose = "點一下樣式即可複製轉換結果並關閉。",
            MainUsage = "在其他應用程式中選取文字，然後從文字選單或分享中選擇 Transfontor。也可以直接在此輸入文字進行轉換。",
            ChangeTheme = "切換主題",
            ChangeLanguage = "切換語言",
            Result = "結果",
            OtherStyle = "其他樣式",
            Copy = "複製",
        }),
        new("tr", "Türkçe", new Texts
        {
            OriginalText = "Özgün metin",
            ChooseStyle = "Stil seç",
            ReadOnlyNote = "Bu metin salt okunur. Bir stile dokunarak dönüştürülen metni kopyalayıp kapatın.",
            TapToReplace = "Seçili metni değiştirmek için bir stile dokunun.",
            Reset = "Sıfırla",
            Copied = "Kopyalandı",
            EmptyText = "Dönüştürülecek metin yok",
            NothingToConvert = "Bu stil bu karakterlerin hiçbirini dönüştüremiyor",
            ConvertFailed = "Dönüştürme başarısız oldu",
            InputHint = "Metin yazın veya yapıştırın",
            GoToStyles = "Stil seç",
            TapToCopyAndClose = "Dönüştürülen metni kopyalayıp kapatmak için bir stile dokunun.",
            MainUsage = "Başka bir uygulamada metin seçin, ardından metin menüsünden veya Paylaş’tan Transfontor’u seçin. Metni buraya yazarak da dönüştürebilirsiniz.",
            ChangeTheme = "Temayı değiştir",
            ChangeLanguage = "Dili değiştir",
            Result = "Sonuç",
            OtherStyle = "Diğer stil",
            Copy = "Kopyala",
        }),
    ];

    public static LanguageInfo Get(string? code) =>
        All.FirstOrDefault(l => l.Code == code) ?? All[0];

    /// <summary>端末の言語から対応言語を選ぶ。対応外は English。</summary>
    public static string FromDevice()
    {
        var locale = Java.Util.Locale.Default;
        var language = locale?.Language;
        return language switch
        {
            "ja" => "ja",
            "de" => "de",
            "ko" => "ko",
            "tr" => "tr",
            "zh" => IsTraditionalChinese(locale!) ? "zh-Hant" : "zh-Hans",
            _ => English,
        };
    }

    private static bool IsTraditionalChinese(Java.Util.Locale locale) =>
        locale.Script == "Hant" || locale.Country is "TW" or "HK" or "MO";
}
