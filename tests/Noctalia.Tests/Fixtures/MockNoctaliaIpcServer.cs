using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Noctalia.Tests.Fixtures
{
    /// <summary>
    /// Mock Unix Domain Socket server simulating the Noctalia Shell IPC endpoint.
    /// Handles \x1e framed messages and newline-delimited command exchanges.
    /// </summary>
    public class MockNoctaliaIpcServer : IAsyncDisposable
    {
        private readonly string _socketPath;
        private readonly Socket _listenerSocket;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private readonly ConcurrentBag<string> _receivedCommands = new ConcurrentBag<string>();
        private readonly ConcurrentDictionary<string, string> _customResponses = new ConcurrentDictionary<string, string>();
        private Task? _listenTask;
        private bool _disposed;

        public string SocketPath => _socketPath;
        public ConcurrentBag<string> ReceivedCommands => _receivedCommands;

        public MockNoctaliaIpcServer(string socketPath)
        {
            _socketPath = socketPath;

            if (File.Exists(_socketPath))
            {
                try { File.Delete(_socketPath); } catch { }
            }

            string? dir = Path.GetDirectoryName(_socketPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            _listenerSocket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            _listenerSocket.Bind(new UnixDomainSocketEndPoint(_socketPath));
            _listenerSocket.Listen(10);

            _listenTask = Task.Run(ListenLoopAsync);
        }

        public void SetResponse(string commandPrefix, string response)
        {
            _customResponses[commandPrefix] = response;
        }

        private async Task ListenLoopAsync()
        {
            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    Socket clientSocket = await _listenerSocket.AcceptAsync(_cts.Token);
                    _ = Task.Run(() => HandleClientAsync(clientSocket, _cts.Token));
                }
            }
            catch (OperationCanceledException)
            {
                // Expected upon cancellation
            }
            catch (Exception)
            {
                // Socket closed or error during shutdown
            }
        }

        private async Task HandleClientAsync(Socket client, CancellationToken ct)
        {
            using (client)
            {
                byte[] buffer = new byte[65536];
                while (!ct.IsCancellationRequested && client.Connected)
                {
                    try
                    {
                        int bytesRead = await client.ReceiveAsync(buffer, SocketFlags.None, ct);
                        if (bytesRead == 0) break;

                        string raw = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        string cleanCommand = raw.Trim('\r', '\n', '\0', '\x1e');
                        _receivedCommands.Add(cleanCommand);

                        string responsePayload = GetResponseForCommand(cleanCommand);
                        byte[] sendBytes = Encoding.UTF8.GetBytes(responsePayload + "\n");
                        await client.SendAsync(sendBytes, SocketFlags.None, ct);
                    }
                    catch
                    {
                        break;
                    }
                }
            }
        }

        private string GetResponseForCommand(string cmd)
        {
            foreach (var kvp in _customResponses)
            {
                if (cmd.StartsWith(kvp.Key, StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value;
                }
            }

            if (cmd.StartsWith("status", StringComparison.OrdinalIgnoreCase))
            {
                return "{\"version\":\"v5.0.0-mock\",\"compositor\":\"Umbriel/Wayland\",\"active_theme\":\"NoctaliaDark\",\"theme_mode\":\"dark\",\"bar_visible\":true}";
            }
            if (cmd.StartsWith("panel-toggle", StringComparison.OrdinalIgnoreCase))
            {
                return $"OK: Toggled panel '{cmd.Replace("panel-toggle", "").Trim()}' (MockServer)";
            }
            if (cmd.StartsWith("ping", StringComparison.OrdinalIgnoreCase))
            {
                return "PONG";
            }

            return $"OK: Executed '{cmd}' on MockNoctaliaIpcServer";
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;
            _disposed = true;

            _cts.Cancel();
            _listenerSocket.Close();

            if (_listenTask != null)
            {
                try
                {
                    await _listenTask;
                }
                catch
                {
                    // Ignore task cancellation
                }
            }

            _cts.Dispose();
            _listenerSocket.Dispose();

            if (File.Exists(_socketPath))
            {
                try { File.Delete(_socketPath); } catch { }
            }
        }
    }
}
