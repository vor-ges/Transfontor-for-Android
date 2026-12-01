using Android.App;
using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using WidgetOrientation = global::Android.Widget.Orientation;

namespace Transfontor.Android;

/// <summary>
/// 通常起動の画面上部。タイトルの右に、テーマ切り替え(太陽)と言語切り替え(地球)の丸いボタンを置く。
/// どちらも設定を保存し、onChanged で呼び出し側が画面を作り直す。
/// </summary>
internal static class HeaderBar
{
    public static LinearLayout Build(Activity activity, string title, Action onChanged)
    {
        var bar = new LinearLayout(activity) { Orientation = WidgetOrientation.Horizontal };
        bar.SetGravity(GravityFlags.CenterVertical);
        bar.SetPadding(UiHelper.Dp(activity, 16), UiHelper.Dp(activity, 12), UiHelper.Dp(activity, 12), UiHelper.Dp(activity, 8));

        var titleView = UiHelper.Text(activity, title, 20, UiHelper.TextPrimary, bold: true);
        bar.AddView(titleView, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

        var theme = CircleButton(activity, Resource.Drawable.ic_theme, Strings.ChangeTheme);
        theme.Click += (_, _) =>
        {
            AppSettings.CycleTheme(activity);
            UiHelper.ApplyWindow(activity);
            onChanged();
        };

        var language = CircleButton(activity, Resource.Drawable.ic_language, Strings.ChangeLanguage);
        language.Click += (_, _) => ShowLanguageMenu(activity, language, onChanged);

        bar.AddView(theme, ButtonParams(activity, leftMargin: 8));
        bar.AddView(language, ButtonParams(activity, leftMargin: 8));
        return bar;
    }

    private static LinearLayout.LayoutParams ButtonParams(Activity activity, int leftMargin)
    {
        var size = UiHelper.Dp(activity, 36);
        var layoutParams = new LinearLayout.LayoutParams(size, size);
        layoutParams.SetMargins(UiHelper.Dp(activity, leftMargin), 0, 0, 0);
        return layoutParams;
    }

    private static ImageButton CircleButton(Activity activity, int iconResource, string description)
    {
        var circle = new GradientDrawable();
        circle.SetShape(ShapeType.Oval);
        circle.SetColor(UiHelper.Surface);
        circle.SetStroke(UiHelper.Dp(activity, 1), UiHelper.Border);

        var button = new ImageButton(activity)
        {
            Background = UiHelper.Ripple(circle),
            ContentDescription = description,
            ImageTintList = ColorStateList.ValueOf(UiHelper.TextPrimary),
        };
        button.SetImageResource(iconResource);
        button.SetScaleType(ImageView.ScaleType.Center);
        return button;
    }

    private static void ShowLanguageMenu(Activity activity, View anchor, Action onChanged)
    {
        var list = new LinearLayout(activity) { Orientation = WidgetOrientation.Vertical };
        var padding = UiHelper.Dp(activity, 4);
        list.SetPadding(padding, padding, padding, padding);

        var frame = new GradientDrawable();
        frame.SetColor(UiHelper.Surface);
        frame.SetStroke(UiHelper.Dp(activity, 1), UiHelper.Border);
        frame.SetCornerRadius(UiHelper.Dp(activity, 14));

        var popup = new PopupWindow(list, UiHelper.Dp(activity, 176), ViewGroup.LayoutParams.WrapContent, true)
        {
            OutsideTouchable = true,
            Elevation = UiHelper.Dp(activity, 8),
        };
        popup.SetBackgroundDrawable(frame);

        var current = AppSettings.LanguageCode;
        foreach (var language in Languages.All)
        {
            var row = new LinearLayout(activity) { Orientation = WidgetOrientation.Horizontal, Clickable = true, Focusable = true };
            row.SetGravity(GravityFlags.CenterVertical);
            row.SetPadding(UiHelper.Dp(activity, 12), 0, UiHelper.Dp(activity, 12), 0);
            row.Background = UiHelper.Ripple();

            var selected = language.Code == current;
            row.AddView(UiHelper.Text(activity, language.NativeName, 15, UiHelper.TextPrimary, bold: selected),
                new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            if (selected)
            {
                row.AddView(UiHelper.Text(activity, "✓", 15, UiHelper.Accent, bold: true));
            }

            var code = language.Code;
            row.Click += (_, _) =>
            {
                popup.Dismiss();
                if (code != AppSettings.LanguageCode)
                {
                    AppSettings.SetLanguage(activity, code);
                    onChanged();
                }
            };
            list.AddView(row, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, UiHelper.Dp(activity, 44)));
        }

        popup.ShowAsDropDown(anchor, 0, UiHelper.Dp(activity, 4), GravityFlags.End);
    }
}
