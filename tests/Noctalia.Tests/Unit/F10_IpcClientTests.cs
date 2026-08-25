using System;
using System.IO;
using System.Threading.Tasks;
using Noctalia.Core.IPC;
using Noctalia.Tests.Fixtures;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F10_IpcClientTests
    {
        [Fact]
        public void F10_01_VerifyIpcClientInstanceSingleton()
        {
            var client1 = NoctaliaIpcClient.Instance;
            var client2 = NoctaliaIpcClient.Instance;
            Assert.Same(client1, client2);
        }

        [Fact]
        public void F10_02_VerifyGetSocketPathReturnsNonNull()
        {
            var client = NoctaliaIpcClient.Instance;
            string socketPath = client.GetSocketPath();
            Assert.False(string.IsNullOrEmpty(socketPath));
            Assert.Contains("noctalia.sock", socketPath);
        }

        [Fact]
        public async Task F10_03_VerifySimulatedFallbackStatusResponse()
        {
            var client = NoctaliaIpcClient.Instance;
            string response = await client.SendCommandAsync("status");
            Assert.NotNull(response);
            Assert.Contains("v5.0.0", response);
        }

        [Fact]
        public async Task F10_04_VerifySimulatedFallbackPanelToggleResponse()
        {
            var client = NoctaliaIpcClient.Instance;
            string response = await client.SendCommandAsync("panel-toggle app-launcher");
            Assert.NotNull(response);
            Assert.Contains("app-launcher", response);
        }

        [Fact]
        public async Task F10_05_VerifyCommandSentEventTrigger()
        {
            var client = NoctaliaIpcClient.Instance;
            bool eventFired = false;
            string? capturedCmd = null;

            EventHandler<IpcMessageEventArgs> handler = (s, e) =>
            {
                eventFired = true;
                capturedCmd = e.Command;
            };

            client.CommandSent += handler;
            try
            {
                await client.SendCommandAsync("notification-show test notification");
                Assert.True(eventFired);
                Assert.Equal("notification-show test notification", capturedCmd);
            }
            finally
            {
                client.CommandSent -= handler;
            }
        }
    }
}
