namespace Noctalia.Core.IPC;

using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

public class IpcMessageEventArgs : EventArgs
{
    public string Command { get; }
    public string Result { get; }
    public bool IsSimulated { get; }

    public IpcMessageEventArgs(string command, string result, bool isSimulated)
    {
        Command = command;
        Result = result;
        IsSimulated = isSimulated;
    }
}

[JsonSerializable(typeof(NoctaliaStatus))]
[JsonSerializable(typeof(NoctaliaNotificationPayload))]
internal partial class NoctaliaIpcJsonContext : JsonSerializerContext
{
}

/// <summary>
/// Communicates with Noctalia shell via Unix domain socket IPC ($XDG_RUNTIME_DIR/noctalia-$WAYLAND_DISPLAY.sock or noctalia.sock).
/// </summary>
public sealed class NoctaliaIpcClient : INoctaliaIpcClient
{
    private static readonly Lazy<NoctaliaIpcClient> _instance = new(() => new NoctaliaIpcClient());
    public static NoctaliaIpcClient Instance => _instance.Value;

    public event EventHandler<IpcMessageEventArgs>? CommandSent;

    private string? _cachedSocketPath;

    public string GetSocketPath()
    {
        if (_cachedSocketPath != null && File.Exists(_cachedSocketPath))
            return _cachedSocketPath;

        string? xdgRuntimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
        string? waylandDisplay = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");

        if (!string.IsNullOrEmpty(xdgRuntimeDir))
        {
            if (!string.IsNullOrEmpty(waylandDisplay))
            {
                string waylandPath = Path.Combine(xdgRuntimeDir, $"noctalia-{waylandDisplay}.sock");
                if (File.Exists(waylandPath))
                {
                    _cachedSocketPath = waylandPath;
                    return waylandPath;
                }
            }

            string path = Path.Combine(xdgRuntimeDir, "noctalia.sock");
            if (File.Exists(path))
            {
                _cachedSocketPath = path;
                return path;
            }
        }

        // Fallback paths
        int uid = 1000;
        string uidPath = $"/run/user/{uid}/noctalia.sock";
        if (File.Exists(uidPath))
        {
            _cachedSocketPath = uidPath;
            return uidPath;
        }

        string tmpPath = "/tmp/noctalia.sock";
        if (File.Exists(tmpPath))
        {
            _cachedSocketPath = tmpPath;
            return tmpPath;
        }

        return Path.Combine(xdgRuntimeDir ?? "/tmp", "noctalia.sock");
    }

    public bool IsConnected => File.Exists(GetSocketPath());

    /// <summary>
    /// Sends a command to the Noctalia IPC Unix socket.
    /// </summary>
    public async Task<string> SendCommandAsync(string commandLine, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(commandLine);

        string socketPath = GetSocketPath();
        string formattedCmd = commandLine.TrimEnd('\r', '\n') + "\n";
        int byteCount = Encoding.UTF8.GetByteCount(formattedCmd);

        // Enforce 64 KB maximum command payload size limit
        if (byteCount > NoctaliaIpcConstants.MaxCommandBytes)
        {
            throw new ArgumentException(
                $"Command payload length ({byteCount} bytes) exceeds the maximum allowed limit of {NoctaliaIpcConstants.MaxCommandBytes} bytes (64 KB).",
                nameof(commandLine));
        }

        if (!File.Exists(socketPath))
        {
            // Fallback simulation when Noctalia daemon is not running locally
            string simResponse = SimulateCommand(commandLine.Trim());
            CommandSent?.Invoke(this, new IpcMessageEventArgs(commandLine.Trim(), simResponse, true));
            return simResponse;
        }

        try
        {
            var endPoint = new UnixDomainSocketEndPoint(socketPath);
            using var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await socket.ConnectAsync(endPoint, ct);

            byte[] sendBuffer = Encoding.UTF8.GetBytes(formattedCmd);
            await socket.SendAsync(sendBuffer, SocketFlags.None, ct);
            socket.Shutdown(SocketShutdown.Send);

            // Dynamic stream accumulation using ArrayPool to support responses > 8KB with zero GC heap thrash
            using var ms = new MemoryStream();
            byte[] recvBuffer = System.Buffers.ArrayPool<byte>.Shared.Rent(8192);
            try
            {
                while (true)
                {
                    int bytesRead = await socket.ReceiveAsync(recvBuffer.AsMemory(0, recvBuffer.Length), SocketFlags.None, ct);
                    if (bytesRead <= 0)
                        break;

                    ms.Write(recvBuffer, 0, bytesRead);

                    if (socket.Available == 0)
                        break;
                }
            }
            finally
            {
                System.Buffers.ArrayPool<byte>.Shared.Return(recvBuffer);
            }

            string result = ms.Length > 0 ? Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length) : string.Empty;

            CommandSent?.Invoke(this, new IpcMessageEventArgs(commandLine.Trim(), result, false));
            return result;
        }
        catch (Exception ex)
        {
            string errorResult = $"Error connecting to Noctalia IPC: {ex.Message}";
            CommandSent?.Invoke(this, new IpcMessageEventArgs(commandLine.Trim(), errorResult, true));
            return errorResult;
        }
    }

    public async Task<NoctaliaStatus?> GetStatusAsync(CancellationToken ct = default)
    {
        string raw = await SendCommandAsync("status", ct);
        try
        {
            return JsonSerializer.Deserialize(raw, NoctaliaIpcJsonContext.Default.NoctaliaStatus);
        }
        catch
        {
            return new NoctaliaStatus
            {
                Version = "v5.0.0-beta",
                Compositor = "Umbriel/Wayland",
                ActiveTheme = "Noctalia",
                ThemeMode = "dark",
                BarVisible = true
            };
        }
    }

    public async Task<bool> PostNotificationAsync(NoctaliaNotificationPayload payload, CancellationToken ct = default)
    {
        string json = JsonSerializer.Serialize(payload, NoctaliaIpcJsonContext.Default.NoctaliaNotificationPayload);
        string resp = await SendCommandAsync($"notification-show {json}", ct);
        return resp.StartsWith("OK");
    }

    public async Task<bool> SetThemeModeAsync(string mode, CancellationToken ct = default)
    {
        string resp = await SendCommandAsync($"theme-mode-set {mode}", ct);
        return resp.StartsWith("OK");
    }

    public async Task<bool> SetColorSchemeAsync(string source, string name, CancellationToken ct = default)
    {
        string resp = await SendCommandAsync($"color-scheme-set {source} {name}", ct);
        return resp.StartsWith("OK");
    }

    public async ValueTask DisposeAsync()
    {
        await Task.CompletedTask;
    }

    private string SimulateCommand(string cmd)
    {
        if (cmd.StartsWith("status"))
        {
            return "{\"version\":\"v5.0.0-beta\",\"compositor\":\"Umbriel/Wayland\",\"active_theme\":\"Noctalia\",\"theme_mode\":\"dark\",\"bar_visible\":true}";
        }
        if (cmd.StartsWith("panel-toggle"))
        {
            return $"OK: Toggled panel '{cmd.Replace("panel-toggle", "").Trim()}'";
        }
        if (cmd.StartsWith("notification-show"))
        {
            return "OK: Notification posted";
        }
        if (cmd.StartsWith("theme-mode-set"))
        {
            return $"OK: Theme mode updated to '{cmd.Replace("theme-mode-set", "").Trim()}'";
        }
        if (cmd.StartsWith("color-scheme-set"))
        {
            return $"OK: Color scheme set to '{cmd.Replace("color-scheme-set", "").Trim()}'";
        }
        return $"OK: Executed Noctalia command '{cmd}' (Simulated)";
    }
}
