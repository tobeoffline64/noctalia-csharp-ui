using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Noctalia.Core.IPC
{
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

    /// <summary>
    /// Communicates with Noctalia shell via Unix domain socket IPC ($XDG_RUNTIME_DIR/noctalia.sock).
    /// </summary>
    public class NoctaliaIpcClient
    {
        private static readonly Lazy<NoctaliaIpcClient> _instance = new Lazy<NoctaliaIpcClient>(() => new NoctaliaIpcClient());
        public static NoctaliaIpcClient Instance => _instance.Value;

        public event EventHandler<IpcMessageEventArgs>? CommandSent;

        private string? _cachedSocketPath;

        public string GetSocketPath()
        {
            if (_cachedSocketPath != null && File.Exists(_cachedSocketPath))
                return _cachedSocketPath;

            string? xdgRuntimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
            if (!string.IsNullOrEmpty(xdgRuntimeDir))
            {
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
        public async Task<string> SendCommandAsync(string commandLine)
        {
            string socketPath = GetSocketPath();
            commandLine = commandLine.TrimEnd('\r', '\n') + "\n";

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
                await socket.ConnectAsync(endPoint);

                byte[] sendBuffer = Encoding.UTF8.GetBytes(commandLine);
                await socket.SendAsync(sendBuffer, SocketFlags.None);

                byte[] recvBuffer = new byte[8192];
                int bytesRead = await socket.ReceiveAsync(recvBuffer, SocketFlags.None);
                string result = Encoding.UTF8.GetString(recvBuffer, 0, bytesRead);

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
}
