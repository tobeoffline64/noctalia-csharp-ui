using System;
using System.IO;
using System.Threading.Tasks;

namespace Noctalia.Core.Interop
{
    public class SystemMetrics
    {
        public float CpuUsagePercent { get; set; }
        public float RamUsagePercent { get; set; }
        public double RamUsedMb { get; set; }
        public double RamTotalMb { get; set; }
        public float SwapUsagePercent { get; set; }
        public float BatteryPercent { get; set; }
        public bool IsCharging { get; set; }
        public TimeSpan Uptime { get; set; }
        public double NetworkRxKbps { get; set; }
        public double NetworkTxKbps { get; set; }
    }

    public class SystemMetricsService
    {
        private static readonly Lazy<SystemMetricsService> _instance = new Lazy<SystemMetricsService>(() => new SystemMetricsService());
        public static SystemMetricsService Instance => _instance.Value;

        private ulong _prevIdleTime;
        private ulong _prevTotalTime;
        private DateTime _lastReadTime = DateTime.UtcNow;
        private Random _random = new Random();

        public SystemMetrics GetMetrics()
        {
            var metrics = new SystemMetrics();
            metrics.BatteryPercent = 92f;
            metrics.IsCharging = true;
            metrics.Uptime = TimeSpan.FromHours(5.4);

            ReadCpuUsage(metrics);
            ReadMemoryUsage(metrics);
            ReadBatteryInfo(metrics);

            return metrics;
        }

        private void ReadCpuUsage(SystemMetrics metrics)
        {
            try
            {
                if (File.Exists("/proc/stat"))
                {
                    string[] lines = File.ReadAllLines("/proc/stat");
                    if (lines.Length > 0 && lines[0].StartsWith("cpu "))
                    {
                        string[] parts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 8)
                        {
                            ulong user = ulong.Parse(parts[1]);
                            ulong nice = ulong.Parse(parts[2]);
                            ulong system = ulong.Parse(parts[3]);
                            ulong idle = ulong.Parse(parts[4]);
                            ulong iowait = ulong.Parse(parts[5]);
                            ulong irq = ulong.Parse(parts[6]);
                            ulong softirq = ulong.Parse(parts[7]);

                            ulong idleTime = idle + iowait;
                            ulong totalTime = user + nice + system + idle + iowait + irq + softirq;

                            ulong totalDelta = totalTime - _prevTotalTime;
                            ulong idleDelta = idleTime - _prevIdleTime;

                            _prevTotalTime = totalTime;
                            _prevIdleTime = idleTime;

                            if (totalDelta > 0)
                            {
                                float usage = 100.0f * (1.0f - (float)idleDelta / totalDelta);
                                metrics.CpuUsagePercent = Math.Clamp(usage, 0f, 100f);
                                return;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback simulation
            }

            // Simulated realistic CPU wave for demo preview
            double timeSec = DateTime.UtcNow.TimeOfDay.TotalSeconds;
            metrics.CpuUsagePercent = (float)(24 + 18 * Math.Sin(timeSec * 0.5) + _random.NextDouble() * 5);
        }

        private void ReadMemoryUsage(SystemMetrics metrics)
        {
            try
            {
                if (File.Exists("/proc/meminfo"))
                {
                    string[] lines = File.ReadAllLines("/proc/meminfo");
                    double memTotalKb = 0;
                    double memAvailableKb = 0;

                    foreach (var line in lines)
                    {
                        if (line.StartsWith("MemTotal:"))
                            memTotalKb = ParseKb(line);
                        else if (line.StartsWith("MemAvailable:"))
                            memAvailableKb = ParseKb(line);
                    }

                    if (memTotalKb > 0)
                    {
                        metrics.RamTotalMb = memTotalKb / 1024.0;
                        metrics.RamUsedMb = (memTotalKb - memAvailableKb) / 1024.0;
                        metrics.RamUsagePercent = (float)(100.0 * (memTotalKb - memAvailableKb) / memTotalKb);
                        return;
                    }
                }
            }
            catch
            {
                // Fallback simulation
            }

            metrics.RamTotalMb = 16384;
            metrics.RamUsedMb = 6420;
            metrics.RamUsagePercent = 39.2f;
        }

        private void ReadBatteryInfo(SystemMetrics metrics)
        {
            try
            {
                string batteryPath = "/sys/class/power_supply/BAT0/capacity";
                if (File.Exists(batteryPath))
                {
                    string cap = File.ReadAllText(batteryPath).Trim();
                    if (float.TryParse(cap, out float val))
                    {
                        metrics.BatteryPercent = val;
                    }
                }

                string statusPath = "/sys/class/power_supply/BAT0/status";
                if (File.Exists(statusPath))
                {
                    string status = File.ReadAllText(statusPath).Trim();
                    metrics.IsCharging = status.Equals("Charging", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                // Fallback defaults
            }
        }

        private double ParseKb(string line)
        {
            string[] parts = line.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                string valStr = parts[1].Replace("kB", "").Trim();
                if (double.TryParse(valStr, out double kb))
                    return kb;
            }
            return 0;
        }
    }
}
