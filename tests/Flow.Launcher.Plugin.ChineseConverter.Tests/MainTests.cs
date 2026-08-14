using Xunit;

namespace Flow.Launcher.Plugin.ChineseConverter.Tests;

public sealed class MainTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ResultActionReturnsSynchronousClipboardWriterStatus(bool expectedStatus)
    {
        string? copiedText = null;
        var plugin = new Main(value =>
        {
            copiedText = value;
            return expectedStatus;
        });
        var variant = new ConversionVariant(
            ConversionKind.GeneralTraditional,
            "繁体",
            "漢字",
            100);

        var result = plugin.CreateResult(variant);

        Assert.Equal(expectedStatus, result.Action!(null!));
        Assert.Equal("漢字", copiedText);
        Assert.Equal("漢字", result.CopyText);
    }

    [Fact]
    public void MultilineResultShowsEveryLineAndCopiesOriginalText()
    {
        string? copiedText = null;
        var plugin = new Main(value =>
        {
            copiedText = value;
            return true;
        });
        const string convertedText = "第一行\r\n第二行\n第三行\r第四行";
        var variant = new ConversionVariant(
            ConversionKind.GeneralTraditional,
            "繁体",
            convertedText,
            100);

        var result = plugin.CreateResult(variant);

        Assert.Equal("第一行 ↵ 第二行 ↵ 第三行 ↵ 第四行", result.Title);
        Assert.Equal(convertedText, result.CopyText);
        Assert.True(result.Action!(null!));
        Assert.Equal(convertedText, copiedText);
    }

    [Theory]
    [InlineData("第一行", "第一行\r\n第二行", "第一行\r\n第二行")]
    [InlineData("第一行", "第一行\n第二行", "第一行\n第二行")]
    [InlineData("第一行", "第一行\r第二行", "第一行\r第二行")]
    [InlineData("第一行", "其他内容\n第二行", "第一行")]
    [InlineData("第一行", "第一行", "第一行")]
    [InlineData("第一行", null, "第一行")]
    public void RestoreMultilineClipboardTextOnlyUsesMatchingMultilineClipboard(
        string queryText,
        string? clipboardText,
        string expected)
    {
        Assert.Equal(expected, Main.RestoreMultilineClipboardText(queryText, clipboardText));
    }

    [Fact]
    public void RestoreMultilineClipboardTextKeepsQueryThatAlreadyContainsNewlines()
    {
        const string queryText = "查询第一行\n查询第二行";

        var result = Main.RestoreMultilineClipboardText(queryText, "查询第一行\n剪贴板第二行");

        Assert.Equal(queryText, result);
    }
}
