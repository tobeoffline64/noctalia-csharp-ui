namespace Noctalia.Core.IPC;

using System;
using System.Threading;
using System.Threading.Tasks;

public class NoctaliaStatus
{
    public string Version { get; set; } = string.Empty;
    public string Compositor { get; set; } = string.Empty;
    public string ActiveTheme { get; set; } = string.Empty;
    public string ThemeMode { get; set; } = string.Empty;
    public bool BarVisible { get; set; }
}

public class NoctaliaNotificationPayload
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public int TimeoutMs { get; set; } = 5000;
}

/// <summary>
/// Interface for Unix domain socket IPC communication with the Noctalia desktop shell.
/// </summary>
public interface INoctaliaIpcClient : IAsyncDisposable
{
    string GetSocketPath();
    bool IsConnected { get; }
    Task<string> SendCommandAsync(string commandLine, CancellationToken ct = default);
    Task<NoctaliaStatus?> GetStatusAsync(CancellationToken ct = default);
    Task<bool> PostNotificationAsync(NoctaliaNotificationPayload payload, CancellationToken ct = default);
    Task<bool> SetThemeModeAsync(string mode, CancellationToken ct = default);
    Task<bool> SetColorSchemeAsync(string source, string name, CancellationToken ct = default);
    event EventHandler<IpcMessageEventArgs>? CommandSent;
}
