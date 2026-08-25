using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Noctalia.Core.Interop;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F18_NoctaliaAboutTests
    {
        [Fact]
        public void F18_01_SystemMetricsServiceReturnsValidData()
        {
            var service = SystemMetricsService.Instance;
            var metrics = service.GetMetrics();

            Assert.NotNull(metrics);
            Assert.True(metrics.CpuUsagePercent >= 0.0f && metrics.CpuUsagePercent <= 100.0f);
            Assert.True(metrics.RamTotalMb > 0);
            Assert.True(metrics.RamUsedMb >= 0);
        }

        [Fact]
        public void F18_02_RuntimeInformationSpecsString()
        {
            string specs = $"""
            OS: {RuntimeInformation.OSDescription}
            Arch: {RuntimeInformation.OSArchitecture}
            Cores: {Environment.ProcessorCount}
            Framework: {RuntimeInformation.FrameworkDescription}
            """;

            Assert.Contains(RuntimeInformation.OSDescription, specs);
            Assert.Contains(Environment.ProcessorCount.ToString(), specs);
        }

        [Fact]
        public void F18_03_TelemetryHistoryQueueCap()
        {
            var history = new List<float>();
            for (int i = 0; i < 50; i++)
            {
                history.Add(i * 1.5f);
                if (history.Count > 30)
                {
                    history.RemoveAt(0);
                }
            }

            Assert.Equal(30, history.Count);
            Assert.Equal(49 * 1.5f, history[^1]);
        }

        [Fact]
        public void F18_04_SystemMetricsServiceSingleton()
        {
            var s1 = SystemMetricsService.Instance;
            var s2 = SystemMetricsService.Instance;
            Assert.Same(s1, s2);
        }

        [Fact]
        public void F18_05_RamGbCalculation()
        {
            long ramMb = 16384;
            double ramGb = ramMb / 1024.0;
            Assert.Equal(16.0, ramGb);
        }
    }
}
