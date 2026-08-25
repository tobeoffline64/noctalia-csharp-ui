namespace Noctalia.Core.Logging;

using System;

/// <summary>
/// Defines a zero-allocation, Native AOT compatible logging interface.
/// </summary>
public interface INoctaliaLogger
{
    string Category { get; }
    NoctaliaLogLevel MinimumLevel { get; set; }
    bool IsEnabled(NoctaliaLogLevel level);

    void Log(NoctaliaLogLevel level, string message);
    void Log(NoctaliaLogLevel level, ReadOnlySpan<char> message);
    void LogDebug(string message);
    void LogInfo(string message);
    void LogWarn(string message);
    void LogError(string message, Exception? exception = null);
}
