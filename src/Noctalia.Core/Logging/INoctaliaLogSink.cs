namespace Noctalia.Core.Logging;

using System;

/// <summary>
/// Defines a zero-allocation sink interface for receiving log records.
/// </summary>
public interface INoctaliaLogSink
{
    void WriteLog(NoctaliaLogLevel level, string category, ReadOnlySpan<char> message, Exception? exception = null);
}
