using Android.App;
using Android.Content;
using Android.Widget;

namespace Transfontor.Android;

internal static class ClipboardHelper
{
    /// <summary>ユーザーの明示的な操作(コピーボタン / スタイルのタップ)から呼ぶこと。</summary>
    public static void Copy(Activity activity, string text)
    {
        if (activity.GetSystemService(Context.ClipboardService) is not ClipboardManager clipboard)
        {
            return;
        }

        clipboard.PrimaryClip = ClipData.NewPlainText(Strings.AppName, text);

        // Android 13 以降はシステムが確認表示を出すため、それ未満のみ自前で通知する。
        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            Toast.MakeText(activity, Strings.Copied, ToastLength.Short)?.Show();
        }
    }
}
