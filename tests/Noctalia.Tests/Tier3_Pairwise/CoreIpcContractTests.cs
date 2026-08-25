using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Noctalia.Core.IPC;
using Noctalia.Plugins;
using Noctalia.Tests.Fixtures;
using Xunit;

namespace Noctalia.Tests.Tier3_Pairwise
{
    public class CoreIpcContractTests
    {
        [Fact]
        public async Task T3_16_IpcClientToMockServerContract()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"contract_ipc_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            await client.SendAsync(Encoding.UTF8.GetBytes("status\n"), SocketFlags.None);

            byte[] buf = new byte[1024];
            int read = await client.ReceiveAsync(buf, SocketFlags.None);
            string response = Encoding.UTF8.GetString(buf, 0, read);

            Assert.Contains("v5.0.0-mock", response);
            Assert.Contains("status", server.ReceivedCommands);
        }

        [Fact]
        public async Task T3_17_DaemonListenerToWakeupContract()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"contract_daemon_{Guid.NewGuid():N}.sock");
            var tcs = new TaskCompletionSource<string[]>();

            await using (var daemon = new NoctaliaDaemonListener(sockPath))
            {
                daemon.OnWakeupReceived += (s, args) => tcs.TrySetResult(args);

                using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                await client.SendAsync(Encoding.UTF8.GetBytes("--launch-files /home/user\n"), SocketFlags.None);

                var completed = await Task.WhenAny(tcs.Task, Task.Delay(1500));
                Assert.Same(tcs.Task, completed);
                string[] args = await tcs.Task;
                Assert.Equal(2, args.Length);
                Assert.Equal("--launch-files", args[0]);
                Assert.Equal("/home/user", args[1]);
            }
        }

        [Fact]
        public void T3_18_PluginContextToIpcPathContract()
        {
            var ctx = new PluginContext();
            Assert.NotNull(ctx.SocketPath);
            Assert.Contains("noctalia.sock", ctx.SocketPath);
        }

        [Fact]
        public void T3_19_PluginContextToActivePaletteContract()
        {
            var ctx = new PluginContext();
            Assert.NotNull(ctx.ActivePalette);
            Assert.False(string.IsNullOrEmpty(ctx.ActivePalette.Primary.ToHex()));
        }

        [Fact]
        public void T3_20_PluginLoaderSingletonContract()
        {
            var loader1 = NoctaliaPluginLoader.Instance;
            var loader2 = NoctaliaPluginLoader.Instance;
            Assert.Same(loader1, loader2);
            Assert.NotNull(loader1.LoadedPlugins);
        }
    }
}
