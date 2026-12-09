namespace Transfontor.Android;

/// <summary>画面文言。現在選択中の言語の文言を返す (言語は AppSettings が設定する)。</summary>
internal static class Strings
{
    public const string AppName = "Transfontor";
    public const string HeaderTitle = "Transfontor v0.3.0";

    private static Texts _current = Languages.Get(Languages.English).Texts;

    public static void Use(string languageCode) => _current = Languages.Get(languageCode).Texts;

    public static string OriginalText => _current.OriginalText;
    public static string ChooseStyle => _current.ChooseStyle;
    public static string ReadOnlyNote => _current.ReadOnlyNote;
    public static string TapToReplace => _current.TapToReplace;
    public static string Reset => _current.Reset;
    public static string Copied => _current.Copied;
    public static string EmptyText => _current.EmptyText;
    public static string NothingToConvert => _current.NothingToConvert;
    public static string ConvertFailed => _current.ConvertFailed;
    public static string InputHint => _current.InputHint;
    public static string GoToStyles => _current.GoToStyles;
    public static string TapToCopyAndClose => _current.TapToCopyAndClose;
    public static string MainUsage => _current.MainUsage;
    public static string ChangeTheme => _current.ChangeTheme;
    public static string ChangeLanguage => _current.ChangeLanguage;
    public static string Result => _current.Result;
    public static string OtherStyle => _current.OtherStyle;
    public static string Copy => _current.Copy;
}
