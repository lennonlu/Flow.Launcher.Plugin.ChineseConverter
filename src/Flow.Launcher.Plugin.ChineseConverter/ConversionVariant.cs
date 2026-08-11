namespace Flow.Launcher.Plugin.ChineseConverter;

public enum ConversionKind
{
    GeneralTraditional,
    TaiwanTraditional,
    HongKongTraditional,
    Simplified,
}

public sealed record ConversionVariant(ConversionKind Kind, string Label, string Text, int Score);
