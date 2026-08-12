using Flow.Launcher.Plugin;

namespace Flow.Launcher.Plugin.ChineseConverter;

public sealed class Main : IPlugin
{
    private const string ClassName = nameof(Main);
    private const string IconPath = "Images/app.svg";
    private readonly Func<string, bool> _copyText;

    private PluginInitContext? _context;
    private ChineseConversionService? _converter;

    public Main()
        : this(ClipboardWriter.TrySetText)
    {
    }

    internal Main(Func<string, bool> copyText)
    {
        _copyText = copyText ?? throw new ArgumentNullException(nameof(copyText));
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
            Title = convertedText,
            SubTitle = $"{variant.Label} · Enter 复制",
            CopyText = convertedText,
            IcoPath = IconPath,
            Score = variant.Score,
            AddSelectedCount = false,
            Action = _ => _copyText(convertedText),
        };
    }

    private ChineseConversionService GetConverter() =>
        _converter ?? throw new InvalidOperationException("插件尚未初始化。");
}
