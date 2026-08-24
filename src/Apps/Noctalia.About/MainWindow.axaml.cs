using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Noctalia.Core.Interop;

namespace Noctalia.About
{
    public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
    {
        private readonly List<float> _cpuHistory = new List<float>();
        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            LoadSystemSpecs();

            for (int i = 0; i < 20; i++)
            {
                _cpuHistory.Add(15f + (float)(Math.Sin(i * 0.5) * 10f));
            }
            TelemetryGraph.Values = _cpuHistory;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _timer.Tick += OnTelemetryTick;
            _timer.Start();
        }

        private void LoadSystemSpecs()
        {
            OsDistroText.Text = $"{RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})";
            CpuNameText.Text = $"{Environment.ProcessorCount} Cores Architecture ({RuntimeInformation.ProcessArchitecture})";
            HostText.Text = Environment.MachineName;
            KernelText.Text = $"Dotnet Runtime: {RuntimeInformation.FrameworkDescription}";

            var metrics = SystemMetricsService.Instance.GetMetrics();
            RamSizeText.Text = $"{metrics.RamTotalMb / 1024.0:F1} GB Total RAM";
        }

        private void OnTelemetryTick(object? sender, EventArgs e)
        {
            var metrics = SystemMetricsService.Instance.GetMetrics();
            LiveCpuText.Text = $"{metrics.CpuUsagePercent:F1}%";
            LiveRamText.Text = $"{metrics.RamUsedMb / 1024.0:F1} GB / {metrics.RamTotalMb / 1024.0:F1} GB";
            UptimeText.Text = $"System Status: Active ({DateTime.Now:HH:mm:ss})";

            _cpuHistory.Add(metrics.CpuUsagePercent);
            if (_cpuHistory.Count > 30)
            {
                _cpuHistory.RemoveAt(0);
            }
            TelemetryGraph.Values = new List<float>(_cpuHistory);
        }

        private async void OnCopySpecsClicked(object? sender, RoutedEventArgs e)
        {
            string specs = $"""
            # Noctalia System Information
            - OS: {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})
            - Machine Host: {Environment.MachineName}
            - CPU Cores: {Environment.ProcessorCount} ({RuntimeInformation.ProcessArchitecture})
            - Framework: {RuntimeInformation.FrameworkDescription}
            - UI Stack: C# Avalonia 11.2 & Noctalia Stack v5.0
            """;

            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(specs);
                StatusText.Text = "✓ System specs copied to clipboard!";
            }
        }

        private void OnOpenTerminalClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("x-terminal-emulator") { UseShellExecute = true });
            }
            catch
            {
                try
                {
                    Process.Start(new ProcessStartInfo("gnome-terminal") { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    StatusText.Text = $"Could not launch terminal: {ex.Message}";
                }
            }
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = Avalonia.Controls.WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == Avalonia.Controls.WindowState.Maximized ? Avalonia.Controls.WindowState.Normal : Avalonia.Controls.WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
