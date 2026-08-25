namespace Noctalia.Core.IPC;

using System;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Interface for single-instance app daemon listener receiving wakeups via Unix domain socket.
/// </summary>
public interface INoctaliaDaemonListener : IAsyncDisposable
{
    string AppId { get; }
    string SocketPath { get; }
    bool IsPrimaryInstance { get; }
    Task StartListeningAsync(CancellationToken ct = default);
    Task<bool> TrySignalRunningInstanceAsync(string command, CancellationToken ct = default);
    event EventHandler<string[]>? OnWakeupReceived;
}
