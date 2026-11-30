using System.Text.RegularExpressions;

namespace Transfontor.Core;

/// <summary>一覧表示用に文字列を 1 行へ整形・切り詰める。サロゲートペアを分断しない。</summary>
public static partial class TextPreview
{
    public static string Create(string text, int maxCodePoints, string ellipsis = "…")
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCodePoints, 1);

        var singleLine = WhitespaceRuns().Replace(text, " ").Trim();

        var count = 0;
        var index = 0;
        foreach (var rune in singleLine.EnumerateRunes())
        {
            if (count == maxCodePoints)
            {
                return singleLine[..index] + ellipsis;
            }
            index += rune.Utf16SequenceLength;
            count++;
        }
        return singleLine;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRuns();
}
