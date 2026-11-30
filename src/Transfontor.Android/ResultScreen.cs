using Android.App;
using Android.Content;
using Android.Views;
using Android.Widget;

namespace Transfontor.Android;

/// <summary>変換結果の表示とコピー。コピーはユーザーが「コピー」を押したときだけ実行する。</summary>
internal static class ResultScreen
{
    public static LinearLayout Build(Activity activity, string result, Action onOtherStyle)
    {
        var root = UiHelper.CreateRoot(activity);
        root.AddView(UiHelper.Title(activity, Strings.Result));

        var body = UiHelper.Text(activity, result, 20, UiHelper.TextPrimary);
        body.SetTextIsSelectable(true);
        body.SetPadding(UiHelper.Dp(activity, 16), UiHelper.Dp(activity, 8), UiHelper.Dp(activity, 16), UiHelper.Dp(activity, 8));

        var scroll = new ScrollView(activity);
        scroll.AddView(body);
        root.AddView(scroll, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));

        var buttons = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
        buttons.SetPadding(UiHelper.Dp(activity, 8), UiHelper.Dp(activity, 8), UiHelper.Dp(activity, 8), UiHelper.Dp(activity, 8));

        var other = new Button(activity) { Text = Strings.OtherStyle };
        other.Click += (_, _) => onOtherStyle();
        var copy = new Button(activity) { Text = Strings.Copy };
        copy.Click += (_, _) => Copy(activity, result);

        buttons.AddView(other, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
        buttons.AddView(copy, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
        root.AddView(buttons);
        return root;
    }

    private static void Copy(Activity activity, string text)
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
