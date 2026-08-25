using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Noctalia.Tests.Fixtures;
using Xunit;

namespace Noctalia.Tests.Benchmarks
{
    public class Scenario3_IpcShellCommandBurstWorkloadTests
    {
        [Fact]
        public async Task Scenario3_01_HighThroughputIpcCommandPipeline()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"ipc_bench_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            var sw = Stopwatch.StartNew();
            const int commandCount = 50;

            for (int i = 0; i < commandCount; i++)
            {
                byte[] sendBytes = Encoding.UTF8.GetBytes($"panel-toggle launcher_{i}\n");
                await client.SendAsync(sendBytes, SocketFlags.None);

                byte[] recvBuffer = new byte[1024];
                int read = await client.ReceiveAsync(recvBuffer, SocketFlags.None);
                Assert.True(read > 0);
            }

            sw.Stop();
            double avgLatencyMs = sw.Elapsed.TotalMilliseconds / commandCount;
            Assert.True(avgLatencyMs < 10.0,
                $"Average IPC command roundtrip took {avgLatencyMs:F2}ms, target < 10ms");
            Assert.Equal(commandCount, server.ReceivedCommands.Count);
        }

        [Fact]
        public async Task Scenario3_02_ConcurrentClientConnectionsToIpcServer()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"ipc_concurrent_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            const int clientCount = 8;
            var tasks = new Task[clientCount];

            for (int i = 0; i < clientCount; i++)
            {
                int id = i;
                tasks[i] = Task.Run(async () =>
                {
                    using var c = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                    await c.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

                    byte[] msg = Encoding.UTF8.GetBytes($"status client_{id}\n");
                    await c.SendAsync(msg, SocketFlags.None);

                    byte[] res = new byte[512];
                    int r = await c.ReceiveAsync(res, SocketFlags.None);
                    Assert.True(r > 0);
                });
            }

            await Task.WhenAll(tasks);
            Assert.Equal(clientCount, server.ReceivedCommands.Count);
        }

        [Fact]
        public async Task Scenario3_03_IpcFramedMessageBoundaryPreservation()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"ipc_framed_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            // Send \x1e framed message
            string framedCmd = "\x1estatus --verbose\x1e\n";
            await client.SendAsync(Encoding.UTF8.GetBytes(framedCmd), SocketFlags.None);

            byte[] buf = new byte[512];
            int read = await client.ReceiveAsync(buf, SocketFlags.None);
            Assert.True(read > 0);
            Assert.Contains("status --verbose", server.ReceivedCommands);
        }

        [Fact]
        public async Task Scenario3_04_IpcServerGracefulShutdownAndSocketCleanup()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"ipc_clean_{Guid.NewGuid():N}.sock");
            var server = new MockNoctaliaIpcServer(sockPath);
            Assert.True(File.Exists(sockPath));

            await server.DisposeAsync();
            Assert.False(File.Exists(sockPath));
        }

        [Fact]
        public async Task Scenario3_05_IpcCommandErrorRecovery()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"ipc_err_{Guid.NewGuid():N}.sock");
            await using var server = new MockNoctaliaIpcServer(sockPath);
            server.SetResponse("unknown-cmd", "ERR: Unknown shell command");

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));

            await client.SendAsync(Encoding.UTF8.GetBytes("unknown-cmd\n"), SocketFlags.None);

            byte[] buf = new byte[256];
            int read = await client.ReceiveAsync(buf, SocketFlags.None);
            string response = Encoding.UTF8.GetString(buf, 0, read);

            Assert.Contains("ERR: Unknown shell command", response);
        }
    }
}
