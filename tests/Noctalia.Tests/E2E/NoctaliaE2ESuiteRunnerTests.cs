using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Noctalia.Core.Interop;
using Noctalia.Core.Theme;
using Noctalia.Panels;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.E2E
{
    [Collection("GcAssertion")]
    public class NoctaliaE2ESuiteRunnerTests
    {
        [Fact]
        public async Task E2E_01_CompletePipelineSimulation_Wayland_Ipc_Theming_UnmanagedText()
        {
            // 1. Establish Isolated Mock Wayland Environment
            using var waylandEnv = new MockWaylandEnvironment();
            Assert.Equal("wayland-mock-0", Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));

            // 2. Start Mock Noctalia Shell IPC Server
            string socketPath = Path.Combine(waylandEnv.RuntimeDirectory, "noctalia.sock");
            await using var ipcServer = new MockNoctaliaIpcServer(socketPath);

            // 3. Connect raw client & query shell status
            using (var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified))
            {
                await client.ConnectAsync(new UnixDomainSocketEndPoint(socketPath));
                await client.SendAsync(Encoding.UTF8.GetBytes("status\n"), SocketFlags.None);

                byte[] buffer = new byte[1024];
                int bytesRead = await client.ReceiveAsync(buffer, SocketFlags.None);
                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Assert.Contains("v5.0.0-mock", response);
            }

            // 4. Parse Dynamic Matugen Theme Tokens
            string themeJson = """
            {
                "primary": "#FFF59B",
                "surface": "#070722",
                "background": "#030310",
                "is_dark": true
            }
            """;
            var (palette, mode) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(themeJson));
            Assert.Equal("#FFF59B", palette.Primary.ToHex());
            Assert.Equal(NoctaliaThemeMode.Dark, mode);

            // 5. In-place Theme Manager Transition
            var themeManager = new NoctaliaThemeManager();
            await themeManager.TransitionToPaletteAsync(BuiltinPalettes.NoctaliaDark, durationMs: 10, steps: 2);
            Assert.Equal("Noctalia (Dark)", themeManager.CurrentPalette.Name);

            // 6. Allocate Unmanaged Text Document Buffer
            using var docBuffer = new NoctaliaTextBuffer(1024 * 64);
            docBuffer.Append("Noctalia Desktop Shell E2E Integration Suite — All Subsystems Nominal.");
            Assert.True(docBuffer.Length > 0);

            // 7. Validate System Metrics Telemetry
            var metrics = SystemMetricsService.Instance.GetMetrics();
            Assert.NotNull(metrics);
            Assert.True(metrics.RamTotalMb > 0);
        }

        [AvaloniaFact]
        public void E2E_02_FullStackUiControlHierarchyVerification()
        {
            var panel = new BarPanel();
            Assert.Equal(34, panel.ExclusiveZone);
            Assert.NotNull(panel.Content);

            var card = new UI.Controls.NoctaliaCard
            {
                Title = "E2E Card",
                Subtitle = "Verification Pipeline"
            };
            Assert.Equal("E2E Card", card.Title);
        }

        [Fact]
        public void E2E_03_FullStackMemoryAndGcStabilityAssertion()
        {
            UnmanagedMemoryHarness.AssertZeroGcCollections(() =>
            {
                using var mem = new UnmanagedMemoryManager<byte>(1024 * 16);
                var span = mem.GetSpan();
                span.Fill(0xAA);
                Assert.Equal(0xAA, span[512]);
            }, "E2E Unmanaged Memory Cycle");
        }
    }
}
