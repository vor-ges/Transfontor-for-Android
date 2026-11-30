using Android.Content;
using Android.Text;
using Android.Util;
using Android.Views;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>グループを見出しにした縦スクロールのスタイル一覧 (サブメニューなし)。</summary>
internal static class StyleListView
{
    private const int PreviewMaxCodePoints = 40;

    public static ScrollView Build(Context context, FontManager fontManager, UnicodeConverter converter,
        string previewSource, Action<FontDefinition> onSelected)
    {
        var preview = TextPreview.Create(previewSource, PreviewMaxCodePoints);

        var list = new LinearLayout(context) { Orientation = Orientation.Vertical };
        foreach (var group in fontManager.Groups)
        {
            var header = UiHelper.Text(context, group.Name, 13, UiHelper.Accent, bold: true);
            header.SetPadding(UiHelper.Dp(context, 16), UiHelper.Dp(context, 16), UiHelper.Dp(context, 16), UiHelper.Dp(context, 4));
            list.AddView(header);

            foreach (var font in group.Fonts)
            {
                list.AddView(CreateRow(context, converter, font, preview, onSelected));
            }
        }

        var scroll = new ScrollView(context);
        scroll.AddView(list);
        return scroll;
    }

    private static View CreateRow(Context context, UnicodeConverter converter, FontDefinition font,
        string preview, Action<FontDefinition> onSelected)
    {
        var row = new LinearLayout(context) { Orientation = Orientation.Vertical, Clickable = true, Focusable = true };
        row.SetPadding(UiHelper.Dp(context, 16), UiHelper.Dp(context, 10), UiHelper.Dp(context, 16), UiHelper.Dp(context, 10));

        var ripple = new TypedValue();
        if (context.Theme!.ResolveAttribute(global::Android.Resource.Attribute.SelectableItemBackground, ripple, true))
        {
            row.SetBackgroundResource(ripple.ResourceId);
        }

        row.AddView(UiHelper.Text(context, font.Name, 12, UiHelper.TextSecondary));

        var sample = UiHelper.Text(context, converter.Convert(preview, font.Id), 18, UiHelper.TextPrimary);
        sample.SetMaxLines(2);
        sample.Ellipsize = TextUtils.TruncateAt.End;
        row.AddView(sample);

        row.ContentDescription = font.Group is null ? font.Name : $"{font.Group} {font.Name}";
        row.Click += (_, _) => onSelected(font);
        return row;
    }
}
