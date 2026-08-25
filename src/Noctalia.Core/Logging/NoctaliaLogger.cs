namespace Noctalia.Core.Logging;

using System;
using System.Runtime.CompilerServices;

/// <summary>
/// High-performance default logger implementation for the Noctalia framework.
/// </summary>
public sealed class NoctaliaLogger : INoctaliaLogger
{
    private static readonly Lazy<NoctaliaLogger> _default = new(() => new NoctaliaLogger("Noctalia"));
    public static NoctaliaLogger Default => _default.Value;

    public string Category { get; }
    public NoctaliaLogLevel MinimumLevel { get; set; } = NoctaliaLogLevel.Info;

    private readonly INoctaliaLogSink? _customSink;

    public NoctaliaLogger(string category, NoctaliaLogLevel minimumLevel = NoctaliaLogLevel.Info, INoctaliaLogSink? customSink = null)
    {
        Category = category ?? "Noctalia";
        MinimumLevel = minimumLevel;
        _customSink = customSink;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsEnabled(NoctaliaLogLevel level) => level >= MinimumLevel && level < NoctaliaLogLevel.None;

    public void Log(NoctaliaLogLevel level, string message)
    {
        if (!IsEnabled(level)) return;
        Log(level, message.AsSpan());
    }

    public void Log(NoctaliaLogLevel level, ReadOnlySpan<char> message)
    {
        if (!IsEnabled(level)) return;

        if (_customSink != null)
        {
            _customSink.WriteLog(level, Category, message);
            return;
        }

        // Standard console/debug fallback
        Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss.fff}] [{level}] [{Category}] {message.ToString()}");
    }

    public void LogDebug(string message) => Log(NoctaliaLogLevel.Debug, message);
    public void LogInfo(string message) => Log(NoctaliaLogLevel.Info, message);
    public void LogWarn(string message) => Log(NoctaliaLogLevel.Warn, message);
    public void LogError(string message, Exception? exception = null)
    {
        if (!IsEnabled(NoctaliaLogLevel.Error)) return;

        if (_customSink != null)
        {
            _customSink.WriteLog(NoctaliaLogLevel.Error, Category, message.AsSpan(), exception);
            return;
        }

        string fullMsg = exception != null ? $"{message} | Exception: {exception}" : message;
        Console.Error.WriteLine($"[{DateTime.UtcNow:HH:mm:ss.fff}] [Error] [{Category}] {fullMsg}");
    }
}
