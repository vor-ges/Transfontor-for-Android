using Transfontor.Core;

namespace Transfontor.Tests;

public class ExtendedConverterTests
{
    private static readonly UnicodeConverter Converter = new();

    [Fact]
    public void Has23Styles() => Assert.Equal(23, new FontManager().Fonts.Count);

    [Fact]
    public void GroupOrderMatchesReference() =>
        Assert.Equal(
            ["Serif", "Sans-Serif", "Script", "Fraktur", "Monospace", "Double-Struck",
             "Circled", "Squared", "Parenthesized", "Small Capitals", "Fullwidth", "Super/Sub"],
            new FontManager().Groups.Select(g => g.Name));

    [Fact]
    public void EmptyStringStaysEmpty() => Assert.Equal("", Converter.Convert("", "bold"));

    [Fact]
    public void PreservesNewlinesAndSpaces() =>
        Assert.Equal("\U0001D400\r\n \t\U0001D401\n", Converter.Convert("A\r\n \tB\n", "bold"));

    [Fact]
    public void PreservesSurrogatePairsAndEmoji() =>
        Assert.Equal("😀\U0001D400𠮷", Converter.Convert("😀A𠮷", "bold"));

    [Fact]
    public void ConvertingTwiceIsStableForNonAscii() =>
        Assert.Equal("\U0001D400", Converter.Convert("\U0001D400", "bold"));

    [Fact]
    public void MixedContent() =>
        Assert.Equal("\U0001D407\U0001D422 日本 😀 \U0001D7CF\U0001D7D0\U0001D7D1",
            Converter.Convert("Hi 日本 😀 123", "bold"));

    [Fact]
    public void UnknownStyleThrows() =>
        Assert.Throws<ArgumentException>(() => Converter.Convert("a", "nope"));

    [Fact]
    public void NullTextThrows() =>
        Assert.Throws<ArgumentNullException>(() => Converter.Convert(null!, "bold"));
}
