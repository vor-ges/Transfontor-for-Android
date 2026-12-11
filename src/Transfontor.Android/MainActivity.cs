using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using Transfontor.Core;

namespace Transfontor.Android;

/// <summary>
/// 通常起動用 Activity。入力 → スタイル選択 の 2 画面。
/// スタイルをタップすると変換結果をクリップボードへコピーし、アプリを閉じる。
/// 戻る操作はスタイル選択 → 入力 → (アプリ終了) の順に前の画面へ戻る。
/// ホームへ出る・タスク切替などでバックグラウンドへ移っても、入力内容と今の画面は保持する。
/// 入力内容は入力画面の「リセット」ボタンで消す。
/// </summary>
[Activity(Name = "io.github.vor_ges.transfontor.MainActivity", Label = "Transfontor", MainLauncher = true, Exported = true,
    Theme = "@android:style/Theme.DeviceDefault.Light.NoActionBar")]
public class MainActivity : BackAwareActivity
{
    private const string StateInput = "input";
    private const string StateChoosing = "choosing";

    private string _input = string.Empty;
    private bool _choosingStyle;
    private EditText? _editor;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        AppSettings.Load(this);
        UiHelper.ApplyWindow(this);
        _input = savedInstanceState?.GetString(StateInput) ?? string.Empty;
        _choosingStyle = savedInstanceState?.GetBoolean(StateChoosing) ?? false;

        if (_choosingStyle && _input.Length > 0)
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

        // 回転・プロセス破棄後の復元のどちらでも、入力内容と今の画面を引き継ぐ。
        outState.PutString(StateInput, _editor?.Text ?? _input);
        outState.PutBoolean(StateChoosing, _choosingStyle);
    }

    /// <summary>テーマ・言語の変更後に、入力内容と今の画面を保ったまま作り直す。</summary>
    private void Rebuild()
    {
        if (_editor is not null)
        {
            _input = _editor.Text ?? string.Empty;
        }

        if (_choosingStyle && _input.Length > 0)
        {
            ShowStyleList();
        }
        else
        {
            ShowInput();
        }
    }

    protected override void OnInterceptedBack()
    {
        // スタイル選択画面 → 入力画面 (入力内容は保持)
        ShowInput();
    }

    // バージョンは csproj の ApplicationDisplayVersion（マニフェストの versionName）を
    // 正本とし、表示側に数値を書かない
    private string HeaderTitleText()
    {
        try
        {
            var info = PackageManager?.GetPackageInfo(PackageName, 0);
            return string.IsNullOrEmpty(info?.VersionName)
                ? Strings.AppName
                : $"{Strings.AppName} v{info.VersionName}";
        }
        catch
        {
            return Strings.AppName;
        }
    }

    private void ShowInput()
    {
        _choosingStyle = false;
        SetBackIntercept(false); // 入力画面での戻る操作は OS 標準 (アプリを閉じる)

        var root = UiHelper.CreateRoot(this);
        root.AddView(HeaderBar.Build(this, HeaderTitleText(), Rebuild));

        var usage = UiHelper.Text(this, Strings.MainUsage, 13, UiHelper.TextSecondary);
        usage.SetPadding(UiHelper.Dp(this, 16), 0, UiHelper.Dp(this, 16), UiHelper.Dp(this, 8));
        root.AddView(usage);

        _editor = UiHelper.CreateEditor(this, Strings.InputHint, _input);
        var editorParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f);
        editorParams.SetMargins(UiHelper.Dp(this, 16), 0, UiHelper.Dp(this, 16), 0);
        root.AddView(_editor, editorParams);

        var reset = UiHelper.CreateButton(this, Strings.Reset, primary: false);
        reset.Click += (_, _) =>
        {
            _input = string.Empty;
            _editor.Text = string.Empty;
        };
        var resetParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
        resetParams.SetMargins(UiHelper.Dp(this, 16), UiHelper.Dp(this, 8), UiHelper.Dp(this, 16), 0);
        root.AddView(reset, resetParams);

        var next = UiHelper.CreateButton(this, Strings.GoToStyles, primary: true);
        next.Click += (_, _) => OnGoToStyles();
        var nextParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
        nextParams.SetMargins(UiHelper.Dp(this, 16), UiHelper.Dp(this, 4), UiHelper.Dp(this, 16), UiHelper.Dp(this, 8));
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
        SetBackIntercept(true);

        var root = UiHelper.CreateRoot(this);
        root.AddView(HeaderBar.Build(this, Strings.ChooseStyle, Rebuild));
        root.AddView(UiHelper.SourceBlock(this, _input));

        var hint = UiHelper.Text(this, Strings.TapToCopyAndClose, 12, UiHelper.TextSecondary);
        hint.SetPadding(UiHelper.Dp(this, 16), UiHelper.Dp(this, 4), UiHelper.Dp(this, 16), 0);
        root.AddView(hint);

        var list = StyleListView.Build(this, ConversionActions.FontManager, ConversionActions.Converter, _input, OnStyleSelected);
        root.AddView(list, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));
        SetContentView(root);
    }

    /// <summary>スタイルのタップ = 変換 + クリップボードへコピー + アプリを閉じる。</summary>
    private void OnStyleSelected(FontDefinition font)
    {
        var converted = ConversionActions.TryConvert(this, _input, font);
        if (converted is null)
        {
            return;
        }

        ClipboardHelper.Copy(this, converted);
        Finish();
    }
}
