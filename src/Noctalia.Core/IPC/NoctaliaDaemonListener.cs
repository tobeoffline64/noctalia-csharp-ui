namespace Noctalia.Core.IPC;

using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implements single-instance daemon listener via Unix domain socket ($XDG_RUNTIME_DIR/noctalia-app-&lt;app_id&gt;.sock).
/// Handles wakeup notifications from secondary instances with idempotent disposal.
/// </summary>
public sealed class NoctaliaDaemonListener : INoctaliaDaemonListener
{
    private readonly string _appId;
    private readonly string _socketPath;
    private Socket? _listener;
    private readonly CancellationTokenSource _cts = new();
    private Task? _listenLoopTask;
    private bool _isPrimary;
    private int _disposed;

    public event EventHandler<string[]>? OnWakeupReceived;

    public string AppId => _appId;
    public string SocketPath => _socketPath;
    public bool IsPrimaryInstance => _isPrimary;

    public NoctaliaDaemonListener(string appIdOrSocketPath)
    {
        if (appIdOrSocketPath.Contains('/') || appIdOrSocketPath.EndsWith(".sock"))
        {
            _socketPath = appIdOrSocketPath;
            _appId = Path.GetFileNameWithoutExtension(appIdOrSocketPath);
        }
        else
        {
            _appId = appIdOrSocketPath;
            string runtimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR") ?? Path.GetTempPath();
            _socketPath = Path.Combine(runtimeDir, $"{NoctaliaIpcConstants.DefaultAppSocketPrefix}{_appId}.sock");
        }

        try
        {
            if (File.Exists(_socketPath))
            {
                // Test if stale socket by attempting connection
                using var probe = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                try
                {
                    probe.Connect(new UnixDomainSocketEndPoint(_socketPath));
                    // Active instance is already running
                    _isPrimary = false;
                    return;
                }
                catch
                {
                    // Stale socket file, remove it
                    File.Delete(_socketPath);
                }
            }

            _listener = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            _listener.Bind(new UnixDomainSocketEndPoint(_socketPath));
            _listener.Listen(10);
            _isPrimary = true;

            _listenLoopTask = Task.Run(ListenLoop);
        }
        catch
        {
            _isPrimary = false;
        }
    }

    public async Task StartListeningAsync(CancellationToken ct = default)
    {
        await Task.CompletedTask;
    }

    public async Task<bool> TrySignalRunningInstanceAsync(string command, CancellationToken ct = default)
    {
        if (!File.Exists(_socketPath)) return false;

        try
        {
            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(_socketPath), ct);

            string payload = command.TrimEnd('\r', '\n') + "\n";
            byte[] bytes = Encoding.UTF8.GetBytes(payload);
            await client.SendAsync(bytes, SocketFlags.None, ct);
            client.Shutdown(SocketShutdown.Both);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private async Task ListenLoop()
    {
        try
        {
            while (!_cts.IsCancellationRequested && _listener != null)
            {
                Socket client;
                try
                {
                    client = await _listener.AcceptAsync(_cts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    if (_cts.IsCancellationRequested) break;
                    continue;
                }

                _ = Task.Run(async () =>
                {
                    using (client)
                    {
                        try
                        {
                            byte[] buffer = new byte[NoctaliaIpcConstants.MaxCommandBytes];
                            int read = await client.ReceiveAsync(buffer, SocketFlags.None, _cts.Token);
                            if (read > 0)
                            {
                                string msg = Encoding.UTF8.GetString(buffer, 0, read).Trim();
                                if (!string.IsNullOrWhiteSpace(msg))
                                {
                                    string[] args = msg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                    OnWakeupReceived?.Invoke(this, args);
                                }
                            }
                        }
                        catch
                        {
                        }
                    }
                });
            }
        }
        catch
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            try
            {
                if (!_cts.IsCancellationRequested)
                {
                    _cts.Cancel();
                }
            }
            catch { }

            try
            {
                _listener?.Close();
                _listener?.Dispose();
                _listener = null;
            }
            catch { }

            if (_listenLoopTask != null)
            {
                try
                {
                    await Task.WhenAny(_listenLoopTask, Task.Delay(500)).ConfigureAwait(false);
                }
                catch { }
            }

            if (File.Exists(_socketPath))
            {
                try { File.Delete(_socketPath); } catch { }
            }
        }
    }
}
