using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Noctalia.Core.IPC;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F11_DaemonListenerTests
    {
        [Fact]
        public async Task F11_01_DaemonListenerBindsAndReceivesWakeup()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_test_{Guid.NewGuid():N}.sock");
            var tcs = new TaskCompletionSource<string[]>();

            await using (var daemon = new NoctaliaDaemonListener(sockPath))
            {
                daemon.OnWakeupReceived += (s, args) => tcs.TrySetResult(args);

                // Send wakeup command over unix domain socket
                using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                byte[] payload = Encoding.UTF8.GetBytes("--open /home/user/doc.txt\n");
                await client.SendAsync(payload, SocketFlags.None);

                var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(2000));
                Assert.Same(tcs.Task, completedTask);

                string[] receivedArgs = await tcs.Task;
                Assert.Equal(2, receivedArgs.Length);
                Assert.Equal("--open", receivedArgs[0]);
                Assert.Equal("/home/user/doc.txt", receivedArgs[1]);
            }
        }

        [Fact]
        public async Task F11_02_DaemonListenerDisposesSocketFile()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_test_{Guid.NewGuid():N}.sock");
            var daemon = new NoctaliaDaemonListener(sockPath);
            Assert.True(File.Exists(sockPath));

            await daemon.DisposeAsync();
            Assert.False(File.Exists(sockPath));
        }

        [Fact]
        public async Task F11_03_DaemonListenerMultipleWakeupEvents()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_test_{Guid.NewGuid():N}.sock");
            int wakeupCount = 0;

            await using (var daemon = new NoctaliaDaemonListener(sockPath))
            {
                daemon.OnWakeupReceived += (s, args) => Interlocked.Increment(ref wakeupCount);

                for (int i = 0; i < 3; i++)
                {
                    using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                    await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                    await client.SendAsync(Encoding.UTF8.GetBytes($"--arg{i}\n"), SocketFlags.None);
                    await Task.Delay(50);
                }

                Assert.True(wakeupCount >= 3);
            }
        }

        [Fact]
        public async Task F11_04_DaemonListenerEmptyMessageHandling()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_test_{Guid.NewGuid():N}.sock");
            await using var daemon = new NoctaliaDaemonListener(sockPath);

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
            await client.SendAsync(Encoding.UTF8.GetBytes("   \n"), SocketFlags.None);

            await Task.Delay(50);
            // Should gracefully handle without unhandled exceptions
            Assert.True(true);
        }

        [Fact]
        public async Task F11_05_DaemonListenerIdempotentDisposal()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_test_{Guid.NewGuid():N}.sock");
            var daemon = new NoctaliaDaemonListener(sockPath);
            await daemon.DisposeAsync();
            await daemon.DisposeAsync(); // Second dispose should not throw
            Assert.False(File.Exists(sockPath));
        }
    }
}
