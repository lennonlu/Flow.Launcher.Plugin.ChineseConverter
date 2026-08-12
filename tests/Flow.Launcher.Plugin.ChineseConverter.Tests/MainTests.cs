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
}
