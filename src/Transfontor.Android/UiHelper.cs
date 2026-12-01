using Android.Content;
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;

namespace Transfontor.Android;

internal static class UiHelper
{
    public static readonly Color TextPrimary = Color.ParseColor("#212121");
    public static readonly Color TextSecondary = Color.ParseColor("#616161");
    public static readonly Color Accent = Color.ParseColor("#1565C0");
    public static readonly Color Surface = Color.ParseColor("#F5F5F5");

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
        var block = new LinearLayout(context) { Orientation = Orientation.Vertical };
        block.SetBackgroundColor(Surface);
        block.SetPadding(Dp(context, 16), Dp(context, 8), Dp(context, 16), Dp(context, 8));

        block.AddView(Text(context, Strings.OriginalText, 12, TextSecondary));
        var source = Text(context, Core.TextPreview.Create(text, 120), 16, TextPrimary);
        source.SetMaxLines(3);
        source.Ellipsize = global::Android.Text.TextUtils.TruncateAt.End;
        block.AddView(source);
        return block;
    }

    /// <summary>画面全体の縦並びルート。Android 15 以降の edge-to-edge に備え、システムバー分の余白を付ける。</summary>
    public static LinearLayout CreateRoot(Context context)
    {
        var root = new LinearLayout(context) { Orientation = Orientation.Vertical };
        root.SetBackgroundColor(Color.White);
        root.SetOnApplyWindowInsetsListener(new InsetsListener());
        return root;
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
