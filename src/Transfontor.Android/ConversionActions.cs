using Android.App;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

internal static class ConversionActions
{
    public static readonly FontManager FontManager = new();
    public static readonly UnicodeConverter Converter = new();

    /// <summary>
    /// 変換して結果を返す。失敗または変換対象文字がない場合は理由を Toast で伝え null を返す。
    /// </summary>
    public static string? TryConvert(Activity activity, string text, FontDefinition font)
    {
        string converted;
        try
        {
            converted = Converter.Convert(text, font.Id);
        }
        catch (Exception)
        {
            Toast.MakeText(activity, Strings.ConvertFailed, ToastLength.Short)?.Show();
            return null;
        }

        if (string.Equals(converted, text, StringComparison.Ordinal))
        {
            Toast.MakeText(activity, Strings.NothingToConvert, ToastLength.Short)?.Show();
            return null;
        }

        return converted;
    }
}
