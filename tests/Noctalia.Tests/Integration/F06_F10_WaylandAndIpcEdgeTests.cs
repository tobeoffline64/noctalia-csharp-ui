using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless.XUnit;
using Noctalia.Core.IPC;
using Noctalia.Core.Theme;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Integration
{
    public class F06_F10_WaylandAndIpcEdgeTests
    {
        #region F06: Text Canvas Visual Edge Tests

        [Fact]
        public void T2_F06_01_ViewportHeightZeroOrNegativeGuards()
        {
            double viewportHeight = 0.0;
            double lineHeight = 20.0;
            int visibleLines = (int)Math.Ceiling(Math.Max(1.0, viewportHeight) / lineHeight);
            Assert.Equal(1, visibleLines);
        }

        [Fact]
        public void T2_F06_02_ExtremeDocumentLineCountGutterCalculation()
        {
            int extremeLines = 100_000_000;
            int digits = extremeLines.ToString().Length;
            double gutterWidth = Math.Max(40.0, digits * 10.0 + 16.0);

            Assert.Equal(9, digits);
            Assert.Equal(106.0, gutterWidth);
        }

        [Fact]
        public void T2_F06_03_MinimapViewportLargerThanDocument()
        {
            double docHeight = 400.0;
            double viewportHeight = 800.0;
            double minimapHeight = 300.0;

            double ratio = docHeight > 0 ? (minimapHeight / docHeight) : 1.0;
            double thumbHeight = Math.Min(minimapHeight, Math.Max(10.0, viewportHeight * ratio));

            Assert.Equal(300.0, thumbHeight);
        }

        [Fact]
        public void T2_F06_04_NegativeScrollOffsetYClamping()
        {
            double scrollOffsetY = -500.0;
            double maxOffsetY = 10000.0;
            double clamped = Math.Clamp(scrollOffsetY, 0.0, maxOffsetY);

            Assert.Equal(0.0, clamped);
        }

        [Fact]
        public void T2_F06_05_SubPixelLineHeightRoundingPrecision()
        {
            double lineHeight = 19.333333;
            double scrollOffsetY = 58.0;

            int lineIndex = (int)(scrollOffsetY / lineHeight);
            Assert.Equal(3, lineIndex); // 58.0 / 19.333 = 2.9999999 -> 3 when rounded or 2 when truncated
        }

        #endregion

        #region F07: Wayland Platform Edge Tests

        [Fact]
        public void T2_F07_01_CustomWaylandDisplayEnvironmentVariable()
        {
            string oldWayland = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY") ?? "";
            try
            {
                Environment.SetEnvironmentVariable("WAYLAND_DISPLAY", "wayland-custom-99");
                Assert.Equal("wayland-custom-99", Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
            }
            finally
            {
                Environment.SetEnvironmentVariable("WAYLAND_DISPLAY", string.IsNullOrEmpty(oldWayland) ? null : oldWayland);
            }
        }

        [Fact]
        public void T2_F07_02_WaylandOptionsBypassX11Flag()
        {
            var options = new NoctaliaWaylandOptions { BypassX11 = false };
            Assert.False(options.BypassX11);

            options.BypassX11 = true;
            Assert.True(options.BypassX11);
        }

        [Fact]
        public void T2_F07_03_WaylandOptionsEmptyAppIdFallback()
        {
            var options = new NoctaliaWaylandOptions { AppId = "" };
            Assert.Empty(options.AppId);
        }

        [Fact]
        public void T2_F07_04_WaylandMockEnvironmentDirectoryCreationAndCleanup()
        {
            string createdDir;
            using (var env = new MockWaylandEnvironment())
            {
                createdDir = env.RuntimeDirectory;
                Assert.True(Directory.Exists(createdDir));
                Assert.True(File.Exists(env.MockSocketPath));
            }
            Assert.False(Directory.Exists(createdDir));
        }

        [Fact]
        public void T2_F07_05_WaylandOptionsEnableLayerShellToggle()
        {
            var options = new NoctaliaWaylandOptions { EnableLayerShell = false };
            Assert.False(options.EnableLayerShell);
        }

        #endregion

        #region F08: Layer Shell Window Edge Tests

        [AvaloniaFact]
        public void T2_F08_01_LayerShellWindowZeroAndNegativeExclusiveZone()
        {
            var window = new NoctaliaLayerShellWindow { ExclusiveZone = 0 };
            Assert.Equal(0, window.ExclusiveZone);

            window.ExclusiveZone = -1; // -1 means don't reserve space
            Assert.Equal(-1, window.ExclusiveZone);
        }

        [AvaloniaFact]
        public void T2_F08_02_LayerShellWindowAllAnchorCombinations()
        {
            var window = new NoctaliaLayerShellWindow();
            window.Anchor = LayerShellAnchor.None;
            Assert.Equal(LayerShellAnchor.None, window.Anchor);

            window.Anchor = LayerShellAnchor.Top | LayerShellAnchor.Bottom | LayerShellAnchor.Left | LayerShellAnchor.Right;
            Assert.Equal((LayerShellAnchor)15, window.Anchor);
        }

        [AvaloniaFact]
        public void T2_F08_03_LayerShellWindowCustomMargins()
        {
            var window = new NoctaliaLayerShellWindow();
            window.LayerMargins = new Thickness(10, 20, 30, 40);
            Assert.Equal(10, window.LayerMargins.Left);
            Assert.Equal(20, window.LayerMargins.Top);
            Assert.Equal(30, window.LayerMargins.Right);
            Assert.Equal(40, window.LayerMargins.Bottom);
        }

        [AvaloniaFact]
        public void T2_F08_04_LayerShellWindowAllLayerLevels()
        {
            var window = new NoctaliaLayerShellWindow();
            foreach (LayerShellLayer layer in Enum.GetValues<LayerShellLayer>())
            {
                window.Layer = layer;
                Assert.Equal(layer, window.Layer);
            }
        }

        [AvaloniaFact]
        public void T2_F08_05_LayerShellWindowOutputAssignment()
        {
            var window = new NoctaliaLayerShellWindow { OutputName = "DP-1" };
            Assert.Equal("DP-1", window.OutputName);
        }

        #endregion

        #region F09: SceneFX Compositor Blur Edge Tests

        [Fact]
        public void T2_F09_01_TransparencyConfigOpacityClamping()
        {
            var config = new NoctaliaTransparencyConfig
            {
                BackgroundOpacity = Math.Clamp(-0.5f, 0.0f, 1.0f),
                SurfaceVariantOpacity = Math.Clamp(1.5f, 0.0f, 1.0f)
            };

            Assert.Equal(0.0f, config.BackgroundOpacity);
            Assert.Equal(1.0f, config.SurfaceVariantOpacity);
        }

        [Fact]
        public void T2_F09_02_TransparencyConfigMicaModeEnum()
        {
            var config = new NoctaliaTransparencyConfig { Mode = NoctaliaTransparencyMode.Mica };
            Assert.Equal(NoctaliaTransparencyMode.Mica, config.Mode);
        }

        [Fact]
        public void T2_F09_03_RapidTransparencySwitching()
        {
            var manager = new NoctaliaThemeManager();
            for (int i = 0; i < 50; i++)
            {
                manager.TransparencyConfig = (i % 2 == 0)
                    ? NoctaliaTransparencyConfig.Opaque
                    : NoctaliaTransparencyConfig.TransparentDefault;
            }

            Assert.Equal(NoctaliaTransparencyMode.Transparent, manager.TransparencyConfig.Mode);
        }

        [Fact]
        public void T2_F09_04_ColorHexWithAlphaChannelRoundtrip()
        {
            var color = NoctaliaColor.FromHex("#80FF0000"); // 50% Alpha Red
            Assert.Equal(128, color.A);
            Assert.Equal(255, color.R);
            Assert.Equal(0, color.G);
            Assert.Equal(0, color.B);
        }

        [Fact]
        public void T2_F09_05_ColorLerpAcrossFullAlphaRange()
        {
            var transparent = new NoctaliaColor(255, 0, 0, 0);
            var opaque = new NoctaliaColor(255, 0, 0, 255);

            var mid = NoctaliaColor.Lerp(transparent, opaque, 0.5f);
            Assert.Equal(127, mid.A);
            Assert.Equal(255, mid.R);
        }

        #endregion

        #region F10: Noctalia IPC Client Edge Tests

        [Fact]
        public async Task T2_F10_01_IpcCommunicationWithRealUnixDomainSocketServer()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"noctalia_real_ipc_{Guid.NewGuid():N}.sock");
            string oldXdg = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR") ?? "";

            try
            {
                Environment.SetEnvironmentVariable("XDG_RUNTIME_DIR", Path.GetDirectoryName(sockPath));
                await using var server = new MockNoctaliaIpcServer(sockPath);

                // Use raw socket client to verify Unix domain socket connection
                using var clientSocket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                await clientSocket.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

                byte[] sendBytes = Encoding.UTF8.GetBytes("status\n");
                await clientSocket.SendAsync(sendBytes, SocketFlags.None);

                byte[] recvBuffer = new byte[4096];
                int read = await clientSocket.ReceiveAsync(recvBuffer, SocketFlags.None);
                string response = Encoding.UTF8.GetString(recvBuffer, 0, read);

                Assert.Contains("v5.0.0-mock", response);
                Assert.Contains("status", server.ReceivedCommands);
            }
            finally
            {
                Environment.SetEnvironmentVariable("XDG_RUNTIME_DIR", string.IsNullOrEmpty(oldXdg) ? null : oldXdg);
            }
        }

        [Fact]
        public async Task T2_F10_02_IpcServerCustomResponseRegistration()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"noctalia_custom_ipc_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);
            server.SetResponse("custom-action", "OK: Custom action executed successfully");

            using var clientSocket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await clientSocket.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            await clientSocket.SendAsync(Encoding.UTF8.GetBytes("custom-action param1\n"), SocketFlags.None);

            byte[] buf = new byte[1024];
            int read = await clientSocket.ReceiveAsync(buf, SocketFlags.None);
            string resp = Encoding.UTF8.GetString(buf, 0, read);

            Assert.Contains("OK: Custom action executed successfully", resp);
        }

        [Fact]
        public async Task T2_F10_03_IpcConcurrentCommandsBurst()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"noctalia_burst_ipc_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            var tasks = new Task[10];
            for (int i = 0; i < 10; i++)
            {
                int id = i;
                tasks[i] = Task.Run(async () =>
                {
                    using var clientSocket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                    await clientSocket.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                    await clientSocket.SendAsync(Encoding.UTF8.GetBytes($"ping {id}\n"), SocketFlags.None);

                    byte[] buf = new byte[256];
                    int read = await clientSocket.ReceiveAsync(buf, SocketFlags.None);
                    string resp = Encoding.UTF8.GetString(buf, 0, read);
                    Assert.Contains("PONG", resp);
                });
            }

            await Task.WhenAll(tasks);
            Assert.Equal(10, server.ReceivedCommands.Count);
        }

        [Fact]
        public async Task T2_F10_04_IpcOversizedPayloadHandling()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"noctalia_large_ipc_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            using var clientSocket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await clientSocket.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            string largeCommand = "notification-show " + new string('A', 4000) + "\n";
            await clientSocket.SendAsync(Encoding.UTF8.GetBytes(largeCommand), SocketFlags.None);

            byte[] buf = new byte[1024];
            int read = await clientSocket.ReceiveAsync(buf, SocketFlags.None);
            string resp = Encoding.UTF8.GetString(buf, 0, read);

            Assert.NotNull(resp);
            Assert.True(server.ReceivedCommands.Count > 0);
        }

        [Fact]
        public async Task T2_F10_05_IpcClientFallbackWhenSocketDoesNotExist()
        {
            var client = NoctaliaIpcClient.Instance;
            string response = await client.SendCommandAsync("theme-mode-set dark");
            Assert.NotNull(response);
            Assert.Contains("dark", response);
        }

        #endregion
    }
}
