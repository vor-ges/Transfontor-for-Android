using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>
/// 共有 (ACTION_SEND, text/plain) の受け口。長押しメニューに Transfontor が出ないアプリでも、
/// 共有メニューから Transfontor を選ぶと、共有された文字列でスタイル選択画面を直接表示する。
/// スタイルをタップすると変換結果をクリップボードへコピーして閉じる (元のアプリへ値は返せないため)。
/// </summary>
[Activity(Name = "io.github.vor_ges.transfontor.ShareTextActivity", Label = "Transfontor", Exported = true,
    Theme = "@android:style/Theme.DeviceDefault.Light.NoActionBar")]
[IntentFilter(new[] { Intent.ActionSend },
    Categories = new[] { Intent.CategoryDefault },
    DataMimeType = "text/plain")]
public class ShareTextActivity : Activity
{
    private string _sourceText = string.Empty;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        AppSettings.Load(this);
        UiHelper.ApplyWindow(this);

        var shared = Intent?.GetCharSequenceExtra(Intent.ExtraText)?.ToString();
        if (string.IsNullOrEmpty(shared))
        {
            Toast.MakeText(this, Strings.EmptyText, ToastLength.Short)?.Show();
            Finish();
            return;
        }

        _sourceText = shared;

        var root = UiHelper.CreateRoot(this);
        root.AddView(UiHelper.Title(this, Strings.ChooseStyle));
        root.AddView(UiHelper.SourceBlock(this, _sourceText));

        var hint = UiHelper.Text(this, Strings.TapToCopyAndClose, 12, UiHelper.TextSecondary);
        hint.SetPadding(UiHelper.Dp(this, 16), UiHelper.Dp(this, 4), UiHelper.Dp(this, 16), 0);
        root.AddView(hint);

        var list = StyleListView.Build(this, ConversionActions.FontManager, ConversionActions.Converter, _sourceText, OnStyleSelected);
        root.AddView(list, new LinearLayout.LayoutParams(global::Android.Views.ViewGroup.LayoutParams.MatchParent, 0, 1f));
        SetContentView(root);
    }

    private void OnStyleSelected(FontDefinition font)
    {
        var converted = ConversionActions.TryConvert(this, _sourceText, font);
        if (converted is null)
        {
            return;
        }

        ClipboardHelper.Copy(this, converted);
        Finish();
    }
}
