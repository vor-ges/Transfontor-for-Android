using Transfontor.Core;

namespace Transfontor.Tests;

public class TextPreviewTests
{
    [Theory]
    [InlineData("abc", 5, "abc")]
    [InlineData("abcdef", 3, "abc…")]
    [InlineData("abc", 3, "abc")]
    [InlineData("😀😀😀", 2, "😀😀…")]
    [InlineData("a\r\nb\tc", 10, "a b c")]
    [InlineData("  a  ", 10, "a")]
    [InlineData("", 10, "")]
    public void CreatesSingleLinePreview(string input, int max, string expected) =>
        Assert.Equal(expected, TextPreview.Create(input, max));

    [Fact]
    public void RejectsInvalidMax() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TextPreview.Create("a", 0));
}
