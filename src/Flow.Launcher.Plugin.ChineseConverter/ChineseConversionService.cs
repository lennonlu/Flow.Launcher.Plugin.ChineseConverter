using System.IO;
using OpenCCNET;

namespace Flow.Launcher.Plugin.ChineseConverter;

public sealed class ChineseConversionService
{
    private static readonly object InitializationLock = new();
    private static string? _initializedPluginDirectory;
    private readonly PhraseReplacer _hongKongPhrases;

    public ChineseConversionService(string? pluginDirectory = null)
    {
        var resolvedPluginDirectory = Path.GetFullPath(pluginDirectory ?? AppContext.BaseDirectory);
        _hongKongPhrases = PhraseReplacer.Load(
            Path.Combine(resolvedPluginDirectory, "Dictionaries", "HKPhrases.txt"));

        lock (InitializationLock)
        {
            if (string.Equals(_initializedPluginDirectory, resolvedPluginDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ZhConverter.Initialize(
                Path.Combine(resolvedPluginDirectory, "Dictionary"),
                Path.Combine(resolvedPluginDirectory, "JiebaResource"),
                isParallelEnabled: false,
                segmentMode: SegmentMode.MaxMatch);
            _initializedPluginDirectory = resolvedPluginDirectory;
        }
    }

    public IReadOnlyList<ConversionVariant> Convert(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var generalTraditional = ZhConverter.HansToHant(text);
        var simplified = ZhConverter.HantToHans(text);
        var changesToTraditional = !string.Equals(generalTraditional, text, StringComparison.Ordinal);
        var changesToSimplified = !string.Equals(simplified, text, StringComparison.Ordinal);

        if (changesToTraditional && !changesToSimplified)
        {
            return CreateTraditionalVariants(text, generalTraditional);
        }

        if (changesToSimplified && !changesToTraditional)
        {
            return [CreateSimplifiedVariant(simplified)];
        }

        // Mixed text and text without a detectable script difference deliberately expose
        // every direction, so the user can choose without relying on a heuristic guess.
        return [.. CreateTraditionalVariants(text, generalTraditional), CreateSimplifiedVariant(simplified)];
    }

    private IReadOnlyList<ConversionVariant> CreateTraditionalVariants(string source, string generalTraditional)
    {
        return
        [
            new(ConversionKind.GeneralTraditional, "通用繁体", generalTraditional, 400),
            new(ConversionKind.TaiwanTraditional, "台湾繁体（地区用词）", ZhConverter.HansToTW(source, isIdiomConvert: true), 300),
            new(
                ConversionKind.HongKongTraditional,
                "香港繁体（地区用词）",
                _hongKongPhrases.Replace(ZhConverter.HansToHK(source)),
                200),
        ];
    }

    private static ConversionVariant CreateSimplifiedVariant(string text) =>
        new(ConversionKind.Simplified, "通用简体", text, 100);
}
