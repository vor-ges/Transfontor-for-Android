using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>
/// ACTION_PROCESS_TEXT の受け口。通常起動画面を経由せず、直接スタイル選択画面を表示する。
/// 編集可能な選択元には変換結果を Activity Result で返す。
/// 読み取り専用の選択元には返せないため、変換結果をクリップボードへコピーして閉じる。
/// いずれも確認画面は挟まず、スタイルをタップした時点で完了する。戻る操作はキャンセル (何も変更しない)。
/// </summary>
[Activity(Name = "io.github.vor_ges.transfontor.ProcessTextActivity", Label = "Transfontor", Exported = true,
    Theme = "@android:style/Theme.DeviceDefault.Light.NoActionBar")]
[IntentFilter(new[] { Intent.ActionProcessText },
    Categories = new[] { Intent.CategoryDefault },
    DataMimeType = "text/plain")]
public class ProcessTextActivity : Activity
{
    private string _sourceText = string.Empty;
    // 読み取り専用かどうかが渡されない場合は、元テキストを壊さない側 (読み取り専用扱い) に倒す。
    private bool _readOnly = true;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        AppSettings.Load(this);
        UiHelper.ApplyWindow(this);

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

        var root = UiHelper.CreateRoot(this);
        root.AddView(UiHelper.Title(this, Strings.ChooseStyle));
        root.AddView(UiHelper.SourceBlock(this, _sourceText));

        var hint = UiHelper.Text(this, _readOnly ? Strings.ReadOnlyNote : Strings.TapToReplace, 12, UiHelper.TextSecondary);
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

        if (_readOnly)
        {
            ClipboardHelper.Copy(this, converted);
            SetResult(Result.Canceled);
            Finish();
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
}
