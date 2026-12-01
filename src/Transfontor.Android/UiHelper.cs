using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Util;
using Android.Views;
using Android.Widget;
using WidgetOrientation = global::Android.Widget.Orientation;

namespace Transfontor.Android;

internal static class UiHelper
{
    // 現在のテーマ (AppSettings) の配色。
    public static Color Background => AppSettings.Theme.Background;
    public static Color Surface => AppSettings.Theme.Surface;
    public static Color TextPrimary => AppSettings.Theme.TextPrimary;
    public static Color TextSecondary => AppSettings.Theme.TextSecondary;
    public static Color Accent => AppSettings.Theme.Accent;
    public static Color OnAccent => AppSettings.Theme.OnAccent;
    public static Color Border => AppSettings.Theme.Border;

    public static int Dp(Context context, float value) =>
        (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, value, context.Resources!.DisplayMetrics!);

    public static TextView Text(Context context, string text, float sp, Color color, bool bold = false)
    {
        var view = new TextView(context) { Text = text };
        view.SetTextSize(ComplexUnitType.Sp, sp);
        view.SetTextColor(color);
        if (bold)
        {
            view.SetTypeface(null, TypefaceStyle.Bold);
        }
        return view;
    }

    public static TextView Title(Context context, string title)
    {
        var view = Text(context, title, 20, TextPrimary, bold: true);
        view.SetPadding(Dp(context, 16), Dp(context, 16), Dp(context, 16), Dp(context, 8));
        return view;
    }

    public static LinearLayout SourceBlock(Context context, string text)
    {
        var block = new LinearLayout(context) { Orientation = WidgetOrientation.Vertical };
        block.SetBackgroundColor(Surface);
        block.SetPadding(Dp(context, 16), Dp(context, 8), Dp(context, 16), Dp(context, 8));

        block.AddView(Text(context, Strings.OriginalText, 12, TextSecondary));
        var source = Text(context, Core.TextPreview.Create(text, 120), 16, TextPrimary);
        source.SetMaxLines(3);
        source.Ellipsize = TextUtils.TruncateAt.End;
        block.AddView(source);
        return block;
    }

    /// <summary>画面全体の縦並びルート。Android 15 以降の edge-to-edge に備え、システムバー分の余白を付ける。</summary>
    public static LinearLayout CreateRoot(Context context)
    {
        var root = new LinearLayout(context) { Orientation = WidgetOrientation.Vertical };
        root.SetBackgroundColor(Background);
        root.SetOnApplyWindowInsetsListener(new InsetsListener());
        return root;
    }

    /// <summary>
    /// テーマに合わせてウィンドウの背景、ステータスバー/ナビゲーションバーの色とアイコンの明暗を設定する。
    /// 各 Activity で AppSettings.Load の後、およびテーマ変更後に呼ぶ。
    /// </summary>
    public static void ApplyWindow(Activity activity)
    {
        var theme = AppSettings.Theme;
        var window = activity.Window!;
        window.SetBackgroundDrawable(new ColorDrawable(theme.Background));

#pragma warning disable CA1422 // targetSdk 35 未満の OS 向け。35 以降はシステムバーが透明で背景が見える。
        if (!OperatingSystem.IsAndroidVersionAtLeast(35))
        {
            window.SetStatusBarColor(theme.Background);
            window.SetNavigationBarColor(theme.Background);
        }

        var decor = window.DecorView;
        var flags = decor.SystemUiFlags;
        flags = theme.IsLight
            ? flags | SystemUiFlags.LightStatusBar
            : flags & ~SystemUiFlags.LightStatusBar;
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            flags = theme.IsLight
                ? flags | SystemUiFlags.LightNavigationBar
                : flags & ~SystemUiFlags.LightNavigationBar;
        }
        decor.SystemUiFlags = flags;
#pragma warning restore CA1422
    }

    /// <summary>タップ時の波紋 (テーマの文字色を薄くしたもの)。</summary>
    public static Drawable Ripple(Drawable? content = null)
    {
        var tint = Color.Argb(40, TextPrimary.R, TextPrimary.G, TextPrimary.B);
        return new RippleDrawable(ColorStateList.ValueOf(tint), content, new ColorDrawable(Color.Black));
    }

    /// <summary>角丸ボタン。primary は強調色の塗り、そうでなければ枠線のみ。</summary>
    public static Button CreateButton(Context context, string text, bool primary)
    {
        var shape = new GradientDrawable();
        shape.SetCornerRadius(Dp(context, 21));
        if (primary)
        {
            shape.SetColor(Accent);
            shape.SetStroke(Dp(context, 1), Accent);
        }
        else
        {
            shape.SetColor(Color.Transparent);
            shape.SetStroke(Dp(context, 1), Border);
        }

        var button = new Button(context) { Text = text, Background = Ripple(shape) };
        button.SetAllCaps(false);
        button.SetTextColor(primary ? OnAccent : TextPrimary);
        button.StateListAnimator = null;
        button.SetMinHeight(Dp(context, 42));
        button.SetMinimumHeight(Dp(context, 42));
        return button;
    }

    /// <summary>テーマに合わせた複数行の入力欄。</summary>
    public static EditText CreateEditor(Context context, string hint, string text)
    {
        var shape = new GradientDrawable();
        shape.SetCornerRadius(Dp(context, 10));
        shape.SetColor(Color.Transparent);
        shape.SetStroke(Dp(context, 1), Border);

        var editor = new EditText(context)
        {
            Hint = hint,
            Gravity = GravityFlags.Top | GravityFlags.Start,
            InputType = InputTypes.ClassText | InputTypes.TextFlagMultiLine,
            Background = shape,
        };
        editor.SetTextColor(TextPrimary);
        editor.SetHintTextColor(TextSecondary);
        editor.SetPadding(Dp(context, 12), Dp(context, 10), Dp(context, 12), Dp(context, 10));
        editor.Text = text;
        return editor;
    }

    private sealed class InsetsListener : Java.Lang.Object, View.IOnApplyWindowInsetsListener
    {
        public WindowInsets OnApplyWindowInsets(View v, WindowInsets insets)
        {
#pragma warning disable CA1422 // API 24 から使用可能なため旧 API を使用
            v.SetPadding(insets.SystemWindowInsetLeft, insets.SystemWindowInsetTop,
                insets.SystemWindowInsetRight, insets.SystemWindowInsetBottom);
#pragma warning restore CA1422

            return insets;
        }
    }
}
