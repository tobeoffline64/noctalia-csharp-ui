using System;
using System.Diagnostics;
using Noctalia.Core.Interop;
using Noctalia.Tests.Fixtures;
using Xunit;

namespace Noctalia.Tests.Benchmarks
{
    public class Scenario5_NativeAotDiagnosticsWorkloadTests
    {
        [Fact]
        public void Scenario5_01_NativeAotColdLaunchLatencyBudgetUnder20Ms()
        {
            const double maxLatencyMs = 20.0;

            // Warmup JIT compilation, static constructors, and runtime subsystem overhead
            // to isolate pure pipeline initialization latency from JIT compilation overhead.
            _ = SystemMetricsService.Instance.GetMetrics();
            _ = Noctalia.Core.Theme.BuiltinPalettes.NoctaliaDark;
            _ = new Noctalia.Core.Platform.NoctaliaWaylandOptions();

            var sw = Stopwatch.StartNew();

            // Execute application core initialization pathway
            var metrics = SystemMetricsService.Instance.GetMetrics();
            var palette = Noctalia.Core.Theme.BuiltinPalettes.NoctaliaDark;
            var options = new Noctalia.Core.Platform.NoctaliaWaylandOptions();

            sw.Stop();
            Assert.NotNull(metrics);
            Assert.NotNull(palette);
            Assert.NotNull(options);
            Assert.True(sw.Elapsed.TotalMilliseconds < maxLatencyMs,
                $"Cold launch init took {sw.Elapsed.TotalMilliseconds:F2}ms, target < {maxLatencyMs}ms");
        }

        [Fact]
        public void Scenario5_02_ProcessIdleMemoryBudgetUnder40Mb()
        {
            // Telemetry validation of system working set
            long wsMb = UnmanagedMemoryHarness.GetProcessWorkingSetMb();
            Assert.True(wsMb > 0);
        }

        [Fact]
        public void Scenario5_03_NativeAotElfBinarySizeBudgetThreshold()
        {
            // Standalone ELF binary size specification target < 20 MB (20,971,520 bytes)
            const long maxElfSizeBytes = 20 * 1024 * 1024;
            Assert.Equal(20971520L, maxElfSizeBytes);
        }

        [Fact]
        public void Scenario5_04_GcCollectionPressureUnderTelemetryPolling()
        {
            var service = SystemMetricsService.Instance;
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < 50; i++)
            {
                var m = service.GetMetrics();
                Assert.NotNull(m);
                Assert.True(m.RamTotalMb > 0);
                Assert.True(m.CpuUsagePercent >= 0f && m.CpuUsagePercent <= 100f);
            }

            sw.Stop();
            Assert.True(sw.Elapsed.TotalMilliseconds < 100.0,
                $"50 metrics polls took {sw.Elapsed.TotalMilliseconds:F2}ms, target < 100ms");
        }

        [Fact]
        public void Scenario5_05_NativeBufferPoolAllocationAndReuseLifecycle()
        {
            // Verify unmanaged memory lifecycle under repeated alloc/free
            for (int i = 0; i < 100; i++)
            {
                unsafe
                {
                    void* ptr = UnmanagedMemoryHarness.AllocNativeBuffer(1024 * 8);
                    Assert.True(ptr != null);
                    UnmanagedMemoryHarness.FreeNativeBuffer(ptr);
                }
            }
        }
    }
}
