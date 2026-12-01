using System.Runtime.Versioning;
using Android.App;
using Android.OS;
using Android.Window;

namespace Transfontor.Android;

/// <summary>
/// 画面内の画面遷移 (入力 → スタイル選択 など) で「戻る」を前の画面への移動にするための基底クラス。
/// targetSdk 36 の predictive back (Android 13+ の OnBackInvokedCallback) と、
/// 従来の OnBackPressed (旧 OS / 旧挙動) の両方に対応する。
/// 横取りが不要な画面では SetBackIntercept(false) とし、OS 標準の戻る動作に任せる。
/// </summary>
public abstract class BackAwareActivity : Activity
{
    private bool _intercept;
    private BackCallback? _callback;

    /// <summary>横取りが有効なときの戻る操作の処理 (前の画面へ戻る)。</summary>
    protected abstract void OnInterceptedBack();

    protected void SetBackIntercept(bool intercept)
    {
        _intercept = intercept;
        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            return;
        }

        UpdateDispatcherCallback(intercept);
    }

    [SupportedOSPlatform("android33.0")]
    private void UpdateDispatcherCallback(bool intercept)
    {
        if (intercept && _callback is null)
        {
            _callback = new BackCallback(OnInterceptedBack);
            // 0 = IOnBackInvokedDispatcher.PriorityDefault
            OnBackInvokedDispatcher.RegisterOnBackInvokedCallback(0, _callback);
        }
        else if (!intercept && _callback is not null)
        {
            OnBackInvokedDispatcher.UnregisterOnBackInvokedCallback(_callback);
            _callback = null;
        }
    }

#pragma warning disable CS0672, CA1422 // 旧 OS・旧挙動向けのフォールバック
    public override void OnBackPressed()
    {
        if (_intercept)
        {
            OnInterceptedBack();
        }
        else
        {
            base.OnBackPressed();
        }
    }
#pragma warning restore CS0672, CA1422

    protected override void OnDestroy()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            UpdateDispatcherCallback(false);
        }
        base.OnDestroy();
    }

    [SupportedOSPlatform("android33.0")]
    private sealed class BackCallback(Action action) : Java.Lang.Object, IOnBackInvokedCallback
    {
        public void OnBackInvoked() => action();
    }
}
