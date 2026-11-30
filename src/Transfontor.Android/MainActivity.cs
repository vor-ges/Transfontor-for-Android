using Android.App;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>
/// 通常起動用 Activity。入力(貼り付け) → スタイル選択 → 結果表示/コピー の 3 画面を行き来する。
/// Android 16 (targetSdk 36) の predictive back では onBackPressed が呼ばれないため、
/// 画面間の移動は戻る操作に頼らず、画面内のボタンで行う。戻る操作はアプリを閉じる。
/// </summary>
[Activity(Name = "io.github.vor_ges.transfontor.MainActivity", Label = "Transfontor", MainLauncher = true, Exported = true,
    Theme = "@android:style/Theme.DeviceDefault.Light.NoActionBar")]
public class MainActivity : Activity
{
    private const string StateInput = "input";
    private const string StateResult = "result";

    private static readonly FontManager FontManager = new();
    private static readonly UnicodeConverter Converter = new();

    private string _input = string.Empty;
    private string? _result;
    private EditText? _editor;
    private bool _choosingStyle;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        _input = savedInstanceState?.GetString(StateInput) ?? string.Empty;
        _result = savedInstanceState?.GetString(StateResult);
        _choosingStyle = savedInstanceState?.GetBoolean("choosing") ?? false;

        if (_result is not null)
        {
            ShowResult();
        }
        else if (_choosingStyle && _input.Length > 0)
        {
            ShowStyleList();
        }
        else
        {
            ShowInput();
        }
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        base.OnSaveInstanceState(outState);
        outState.PutString(StateInput, _editor?.Text ?? _input);
        outState.PutString(StateResult, _result);
        outState.PutBoolean("choosing", _choosingStyle);
    }

    private void ShowInput()
    {
        _choosingStyle = false;
        var root = UiHelper.CreateRoot(this);
        root.AddView(UiHelper.Title(this, Strings.AppName));

        var usage = UiHelper.Text(this, Strings.MainUsage, 13, UiHelper.TextSecondary);
        usage.SetPadding(UiHelper.Dp(this, 16), 0, UiHelper.Dp(this, 16), UiHelper.Dp(this, 8));
        root.AddView(usage);

        _editor = new EditText(this)
        {
            Hint = Strings.InputHint,
            Gravity = GravityFlags.Top | GravityFlags.Start,
            InputType = InputTypes.ClassText | InputTypes.TextFlagMultiLine,
        };
        _editor.Text = _input;
        var editorParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f);
        editorParams.SetMargins(UiHelper.Dp(this, 16), 0, UiHelper.Dp(this, 16), 0);
        root.AddView(_editor, editorParams);

        var next = new Button(this) { Text = Strings.GoToStyles };
        next.Click += (_, _) => OnGoToStyles();
        var nextParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
        nextParams.SetMargins(UiHelper.Dp(this, 16), UiHelper.Dp(this, 8), UiHelper.Dp(this, 16), UiHelper.Dp(this, 8));
        root.AddView(next, nextParams);

        SetContentView(root);
    }

    private void OnGoToStyles()
    {
        var text = _editor?.Text ?? string.Empty;
        if (string.IsNullOrEmpty(text))
        {
            Toast.MakeText(this, Strings.EmptyText, ToastLength.Short)?.Show();
            return;
        }

        _input = text;
        ShowStyleList();
    }

    private void ShowStyleList()
    {
        _choosingStyle = true;
        _editor = null;

        var root = UiHelper.CreateRoot(this);
        root.AddView(UiHelper.Title(this, Strings.ChooseStyle));

        var back = new Button(this) { Text = Strings.BackToInput };
        back.Click += (_, _) => ShowInput();
        root.AddView(back);

        var list = StyleListView.Build(this, FontManager, Converter, _input, OnStyleSelected);
        root.AddView(list, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));
        SetContentView(root);
    }

    private void OnStyleSelected(FontDefinition font)
    {
        string converted;
        try
        {
            converted = Converter.Convert(_input, font.Id);
        }
        catch (Exception)
        {
            Toast.MakeText(this, Strings.ConvertFailed, ToastLength.Short)?.Show();
            return;
        }

        if (string.Equals(converted, _input, StringComparison.Ordinal))
        {
            Toast.MakeText(this, Strings.NothingToConvert, ToastLength.Short)?.Show();
            return;
        }

        _result = converted;
        ShowResult();
    }

    private void ShowResult() =>
        SetContentView(ResultScreen.Build(this, _result!, () =>
        {
            _result = null;
            ShowStyleList();
        }));
}
