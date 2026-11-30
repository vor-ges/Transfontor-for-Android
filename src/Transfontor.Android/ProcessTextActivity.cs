using Android.App;
using Android.Content;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>
/// ACTION_PROCESS_TEXT の受け口。通常起動画面を経由せず、直接スタイル選択画面を表示する。
/// 編集可能な選択元には変換結果を Activity Result で返し、読み取り専用の場合は結果表示とコピーのみ行う。
/// </summary>
[Activity(Name = "io.github.vor_ges.transfontor.ProcessTextActivity", Label = "Transfontor", Exported = true,
    Theme = "@android:style/Theme.DeviceDefault.Light.NoActionBar")]
[IntentFilter(new[] { Intent.ActionProcessText },
    Categories = new[] { Intent.CategoryDefault },
    DataMimeType = "text/plain")]
public class ProcessTextActivity : Activity
{
    private const string StateResult = "result";

    private static readonly FontManager FontManager = new();
    private static readonly UnicodeConverter Converter = new();

    private string _sourceText = string.Empty;
    // 読み取り専用かどうかが渡されない場合は、元テキストを壊さない側 (読み取り専用扱い) に倒す。
    private bool _readOnly = true;
    private string? _result;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var source = Intent?.GetCharSequenceExtra(Intent.ExtraProcessText)?.ToString();
        if (string.IsNullOrEmpty(source))
        {
            Toast.MakeText(this, Strings.EmptyText, ToastLength.Short)?.Show();
            SetResult(Result.Canceled);
            Finish();
            return;
        }

        _sourceText = source;
        _readOnly = Intent!.GetBooleanExtra(Intent.ExtraProcessTextReadonly, true);
        _result = savedInstanceState?.GetString(StateResult);

        if (_result is null)
        {
            ShowStyleList();
        }
        else
        {
            ShowResult();
        }
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        base.OnSaveInstanceState(outState);
        outState.PutString(StateResult, _result);
    }

    private void ShowStyleList()
    {
        var root = UiHelper.CreateRoot(this);
        root.AddView(CreateTitle(Strings.ChooseStyle));
        root.AddView(CreateSourceBlock());

        if (_readOnly)
        {
            var note = UiHelper.Text(this, Strings.ReadOnlyNote, 12, UiHelper.TextSecondary);
            note.SetPadding(UiHelper.Dp(this, 16), UiHelper.Dp(this, 4), UiHelper.Dp(this, 16), 0);
            root.AddView(note);
        }

        var list = StyleListView.Build(this, FontManager, Converter, _sourceText, OnStyleSelected);
        root.AddView(list, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));
        SetContentView(root);
    }

    private void OnStyleSelected(FontDefinition font)
    {
        string converted;
        try
        {
            converted = Converter.Convert(_sourceText, font.Id);
        }
        catch (Exception)
        {
            Toast.MakeText(this, Strings.ConvertFailed, ToastLength.Short)?.Show();
            return;
        }

        // 変換対象の文字が 1 つもない場合は、何も返さずに画面に留まる。
        if (string.Equals(converted, _sourceText, StringComparison.Ordinal))
        {
            Toast.MakeText(this, Strings.NothingToConvert, ToastLength.Short)?.Show();
            return;
        }

        if (_readOnly)
        {
            _result = converted;
            ShowResult();
            return;
        }

        var data = new Intent();
            data.PutExtra(
                Intent.ExtraProcessText,
                (Java.Lang.ICharSequence)new Java.Lang.String(converted)
            );
        SetResult(Result.Ok, data);
        Finish();
    }

    private void ShowResult() =>
        SetContentView(ResultScreen.Build(this, _result!, () =>
        {
            _result = null;
            ShowStyleList();
        }));

    private View CreateTitle(string title)
    {
        return UiHelper.Title(this, title);
    }

    private View CreateSourceBlock()
    {
        var block = new LinearLayout(this) { Orientation = Orientation.Vertical };
        block.SetBackgroundColor(UiHelper.Surface);
        block.SetPadding(UiHelper.Dp(this, 16), UiHelper.Dp(this, 8), UiHelper.Dp(this, 16), UiHelper.Dp(this, 8));

        block.AddView(UiHelper.Text(this, Strings.OriginalText, 12, UiHelper.TextSecondary));
        var source = UiHelper.Text(this, TextPreview.Create(_sourceText, 120), 16, UiHelper.TextPrimary);
        source.SetMaxLines(3);
        source.Ellipsize = TextUtils.TruncateAt.End;
        block.AddView(source);
        return block;
    }
}
