using Android.Content;

namespace Transfontor.Android;

/// <summary>テーマと言語の設定。端末内の SharedPreferences に保存し、次回起動時も保つ。</summary>
internal static class AppSettings
{
    private const string PrefsName = "transfontor_settings";
    private const string KeyTheme = "theme";
    private const string KeyLanguage = "language";

    private static int _themeIndex;
    private static string? _storedLanguage;

    public static AppTheme Theme => AppTheme.All[_themeIndex];

    /// <summary>ユーザーが選んだ言語。未選択の間は端末の言語に合わせる。</summary>
    public static string LanguageCode => _storedLanguage ?? Languages.FromDevice();

    /// <summary>各 Activity の OnCreate の先頭 (UI を作る前) で呼ぶ。</summary>
    public static void Load(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private)!;
        _themeIndex = Math.Clamp(prefs.GetInt(KeyTheme, 0), 0, AppTheme.All.Count - 1);

        var stored = prefs.GetString(KeyLanguage, null);
        _storedLanguage = Languages.All.Any(l => l.Code == stored) ? stored : null;

        Strings.Use(LanguageCode);
    }

    /// <summary>白 → グレー → 黒 → 白 の順に切り替えて保存する。</summary>
    public static void CycleTheme(Context context)
    {
        _themeIndex = (_themeIndex + 1) % AppTheme.All.Count;
        context.GetSharedPreferences(PrefsName, FileCreationMode.Private)!
            .Edit()!.PutInt(KeyTheme, _themeIndex)!.Apply();
    }

    public static void SetLanguage(Context context, string code)
    {
        _storedLanguage = code;
        context.GetSharedPreferences(PrefsName, FileCreationMode.Private)!
            .Edit()!.PutString(KeyLanguage, code)!.Apply();
        Strings.Use(code);
    }
}
