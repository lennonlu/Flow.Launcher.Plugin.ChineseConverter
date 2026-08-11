using System.Diagnostics;
using Flow.Launcher.Plugin.ChineseConverter;

try
{
    RunBenchmark(args.FirstOrDefault());
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    Environment.ExitCode = 1;
}

static void RunBenchmark(string? pluginDirectory)
{
    const int warmupIterations = 100;
    const int measuredIterations = 500;
    var input = string.Concat(Enumerable.Repeat("汉字转换测试以及自行车和个人隐私权。", 100));
    var converter = new ChineseConversionService(pluginDirectory);

    for (var index = 0; index < warmupIterations; index++)
    {
        converter.Convert(input);
    }

    var measurements = new double[measuredIterations];
    for (var index = 0; index < measuredIterations; index++)
    {
        var started = Stopwatch.GetTimestamp();
        converter.Convert(input);
        measurements[index] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
    }

    Array.Sort(measurements);
    var p50 = measurements[(int)(measuredIterations * 0.50)];
    var p95 = measurements[(int)(measuredIterations * 0.95)];

    Console.WriteLine($"Input length: {input.Length:N0} characters");
    Console.WriteLine($"Iterations: {measuredIterations:N0}");
    Console.WriteLine($"P50: {p50:F3} ms");
    Console.WriteLine($"P95: {p95:F3} ms (target: <= 20 ms)");
}
