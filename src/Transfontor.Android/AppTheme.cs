using Android.Graphics;

namespace Transfontor.Android;

/// <summary>アプリ内の配色。白 → グレー → 黒 の順に切り替える。</summary>
internal sealed record AppTheme(
    Color Background, Color Surface, Color TextPrimary, Color TextSecondary,
    Color Accent, Color OnAccent, Color Border, bool IsLight)
{
    public static readonly IReadOnlyList<AppTheme> All =
    [
        // 白
        new(Color.ParseColor("#FFFFFF"), Color.ParseColor("#F5F5F5"), Color.ParseColor("#212121"), Color.ParseColor("#616161"),
            Color.ParseColor("#1565C0"), Color.ParseColor("#FFFFFF"), Color.ParseColor("#D9D9D9"), IsLight: true),
        // グレー (少し暗めの落ち着いたグレー)
        new(Color.ParseColor("#3A3A3C"), Color.ParseColor("#4A4A4D"), Color.ParseColor("#F2F2F2"), Color.ParseColor("#C7C7CC"),
            Color.ParseColor("#8AB4F8"), Color.ParseColor("#10243F"), Color.ParseColor("#636366"), IsLight: false),
        // 黒
        new(Color.ParseColor("#000000"), Color.ParseColor("#1C1C1E"), Color.ParseColor("#FFFFFF"), Color.ParseColor("#A0A0A5"),
            Color.ParseColor("#8AB4F8"), Color.ParseColor("#10243F"), Color.ParseColor("#2C2C2E"), IsLight: false),
    ];
}
