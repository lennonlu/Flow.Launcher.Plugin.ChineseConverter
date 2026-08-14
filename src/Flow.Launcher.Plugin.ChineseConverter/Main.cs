using Flow.Launcher.Plugin;

namespace Flow.Launcher.Plugin.ChineseConverter;

public sealed class Main : IPlugin
{
    private const string ClassName = nameof(Main);
    private const string IconPath = "Images/app.svg";
    private readonly Func<string, bool> _copyText;
    private readonly Func<string?> _readClipboardText;

    private PluginInitContext? _context;
    private ChineseConversionService? _converter;

    public Main()
        : this(ClipboardWriter.TrySetText, ClipboardWriter.TryGetText)
    {
    }

    internal Main(Func<string, bool> copyText, Func<string?>? readClipboardText = null)
    {
        _copyText = copyText ?? throw new ArgumentNullException(nameof(copyText));
        _readClipboardText = readClipboardText ?? (() => null);
    }

    public void Init(PluginInitContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _converter = new ChineseConversionService(context.CurrentPluginMetadata.PluginDirectory);
    }

    public List<Result> Query(Query query)
    {
        var text = query?.Search;
        if (string.IsNullOrWhiteSpace(text))
        {
            return
            [
                new Result
                {
                    Title = "输入需要转换的文本",
                    SubTitle = "用法：st <需要转换的文本>",
                    IcoPath = IconPath,
                    Score = 100,
                    AddSelectedCount = false,
                },
            ];
        }

        try
        {
            text = RestoreMultilineClipboardText(text, _readClipboardText());
            return GetConverter().Convert(text)
                .Select(CreateResult)
                .ToList();
        }
        catch (Exception exception)
        {
            _context?.API.LogException(ClassName, "中文简繁转换失败。", exception);
            return
            [
                new Result
                {
                    Title = "转换失败",
                    SubTitle = "请查看 Flow Launcher 日志了解详细信息",
                    IcoPath = IconPath,
                    Score = 100,
                    AddSelectedCount = false,
                },
            ];
        }
    }

    internal Result CreateResult(ConversionVariant variant)
    {
        var convertedText = variant.Text;
        return new Result
        {
            // Flow Launcher renders result titles on a single line. Keep every line
            // visible in the preview while preserving the original text for copying.
            Title = CreateSingleLinePreview(convertedText),
            SubTitle = $"{variant.Label} · Enter 复制",
            CopyText = convertedText,
            IcoPath = IconPath,
            Score = variant.Score,
            AddSelectedCount = false,
            Action = _ => _copyText(convertedText),
        };
    }

    private static string CreateSingleLinePreview(string text) =>
        text.Replace("\r\n", " ↵ ", StringComparison.Ordinal)
            .Replace("\r", " ↵ ", StringComparison.Ordinal)
            .Replace("\n", " ↵ ", StringComparison.Ordinal);

    internal static string RestoreMultilineClipboardText(string queryText, string? clipboardText)
    {
        if (queryText.IndexOfAny(['\r', '\n']) >= 0 || string.IsNullOrEmpty(clipboardText))
        {
            return queryText;
        }

        var firstLineEnd = clipboardText.IndexOfAny(['\r', '\n']);
        if (firstLineEnd < 0 ||
            !queryText.Equals(clipboardText[..firstLineEnd], StringComparison.Ordinal))
        {
            return queryText;
        }

        return clipboardText;
    }

    private ChineseConversionService GetConverter() =>
        _converter ?? throw new InvalidOperationException("插件尚未初始化。");
}
