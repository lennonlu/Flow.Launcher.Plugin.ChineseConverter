using Xunit;

namespace Flow.Launcher.Plugin.ChineseConverter.Tests;

public sealed class ChineseConversionServiceTests
{
    private readonly ChineseConversionService _service = new();

    [Fact]
    public void SimplifiedText_ReturnsThreeTraditionalVariantsInStableOrder()
    {
        var results = _service.Convert("汉字转换测试");

        Assert.Collection(
            results,
            result =>
            {
                Assert.Equal(ConversionKind.GeneralTraditional, result.Kind);
                Assert.Equal("漢字轉換測試", result.Text);
            },
            result => Assert.Equal(ConversionKind.TaiwanTraditional, result.Kind),
            result => Assert.Equal(ConversionKind.HongKongTraditional, result.Kind));
    }

    [Fact]
    public void TraditionalText_ReturnsOneSimplifiedVariant()
    {
        var result = Assert.Single(_service.Convert("漢字轉換測試"));

        Assert.Equal(ConversionKind.Simplified, result.Kind);
        Assert.Equal("汉字转换测试", result.Text);
    }

    [Fact]
    public void TaiwanVariant_UsesRegionalPhrases()
    {
        var result = _service.Convert("自行车")
            .Single(item => item.Kind == ConversionKind.TaiwanTraditional);

        Assert.Equal("腳踏車", result.Text);
    }

    [Fact]
    public void HongKongVariant_UsesRegionalPhrases()
    {
        var result = _service.Convert("个人隐私权")
            .Single(item => item.Kind == ConversionKind.HongKongTraditional);

        Assert.Equal("個人私隱權", result.Text);
    }

    [Fact]
    public void MixedText_ReturnsEveryDirection()
    {
        var results = _service.Convert("汉字與轉換");

        Assert.Equal(4, results.Count);
        Assert.Equal(
            [
                ConversionKind.GeneralTraditional,
                ConversionKind.TaiwanTraditional,
                ConversionKind.HongKongTraditional,
                ConversionKind.Simplified,
            ],
            results.Select(result => result.Kind));
    }

    [Fact]
    public void TextWithoutConvertibleCharacters_ReturnsEveryDirectionEvenWhenDuplicated()
    {
        var results = _service.Convert("中文 123 😀");

        Assert.Equal(4, results.Count);
        Assert.All(results, result => Assert.Equal("中文 123 😀", result.Text));
    }

    [Fact]
    public void Conversion_PreservesNonChineseContentAndWhitespace()
    {
        var result = _service.Convert("Hello 汉字\n😀 123")
            .Single(item => item.Kind == ConversionKind.GeneralTraditional);

        Assert.Equal("Hello 漢字\n😀 123", result.Text);
    }

    [Fact]
    public void BlankInput_IsRejected()
    {
        Assert.Throws<ArgumentException>(() => _service.Convert("   "));
    }
}
