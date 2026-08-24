using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Noctalia.Core.Interop;
using Noctalia.Core.IPC;
using Noctalia.Core.Theme;

namespace Noctalia.Demo
{
    public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
    {
        private readonly List<float> _cpuHistory = new List<float>();
        private readonly DispatcherTimer _telemetryTimer;

        public MainWindow()
        {
            InitializeComponent();

            // Populate initial graph data
            for (int i = 0; i < 30; i++)
            {
                _cpuHistory.Add(20f + (float)(Math.Sin(i * 0.4) * 15f));
            }
            CpuHistoryGraph.Values = _cpuHistory;

            // Start telemetry polling timer
            _telemetryTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _telemetryTimer.Tick += OnTelemetryTick;
            _telemetryTimer.Start();

            // Subscribe to IPC events
            NoctaliaIpcClient.Instance.CommandSent += OnIpcCommandSent;
            UpdateSocketStatus();
        }

        private void OnTelemetryTick(object? sender, EventArgs e)
        {
            var metrics = SystemMetricsService.Instance.GetMetrics();

            DashCpuVal.Text = $"{metrics.CpuUsagePercent:F1}%";
            DashRamVal.Text = $"{metrics.RamUsedMb / 1024.0:F1} GB ({metrics.RamUsagePercent:F0}%)";
            SidebarCpuText.Text = $"{metrics.CpuUsagePercent:F0}%";
            SidebarRamText.Text = $"{metrics.RamUsedMb / 1024.0:F1} GB";

            // Update graph history
            _cpuHistory.Add(metrics.CpuUsagePercent);
            if (_cpuHistory.Count > 40)
            {
                _cpuHistory.RemoveAt(0);
            }
            CpuHistoryGraph.Values = new List<float>(_cpuHistory);
        }

        private void OnNavClicked(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string indexStr && int.TryParse(indexStr, out int index))
            {
                SwitchTab(index);
            }
        }

        private void SwitchTab(int index)
        {
            PanelDashboard.IsVisible = index == 0;
            PanelThemeStudio.IsVisible = index == 1;
            PanelControls.IsVisible = index == 2;
            PanelIpcLab.IsVisible = index == 3;
            PanelWidgets.IsVisible = index == 4;

            NavDashboardBtn.Variant = index == 0 ? UI.Controls.NoctaliaButtonVariant.Primary : UI.Controls.NoctaliaButtonVariant.Ghost;
            NavThemeStudioBtn.Variant = index == 1 ? UI.Controls.NoctaliaButtonVariant.Primary : UI.Controls.NoctaliaButtonVariant.Ghost;
            NavControlsBtn.Variant = index == 2 ? UI.Controls.NoctaliaButtonVariant.Primary : UI.Controls.NoctaliaButtonVariant.Ghost;
            NavIpcLabBtn.Variant = index == 3 ? UI.Controls.NoctaliaButtonVariant.Primary : UI.Controls.NoctaliaButtonVariant.Ghost;
            NavWidgetsBtn.Variant = index == 4 ? UI.Controls.NoctaliaButtonVariant.Primary : UI.Controls.NoctaliaButtonVariant.Ghost;
        }

        private void OnMenuViewDashboard(object? sender, RoutedEventArgs e) => SwitchTab(0);
        private void OnMenuViewThemeStudio(object? sender, RoutedEventArgs e) => SwitchTab(1);
        private void OnMenuViewControls(object? sender, RoutedEventArgs e) => SwitchTab(2);
        private void OnMenuViewIpcLab(object? sender, RoutedEventArgs e) => SwitchTab(3);
        private void OnMenuViewWidgets(object? sender, RoutedEventArgs e) => SwitchTab(4);
        private void OnMenuExitClicked(object? sender, RoutedEventArgs e) => Close();

        private void OnExploreControlsClicked(object? sender, RoutedEventArgs e) => SwitchTab(2);

        private async void OnThemeModeToggleClicked(object? sender, RoutedEventArgs e)
        {
            var manager = NoctaliaThemeManager.Instance;
            var targetMode = manager.Mode == NoctaliaThemeMode.Dark ? NoctaliaThemeMode.Light : NoctaliaThemeMode.Dark;
            manager.Mode = targetMode;

            var targetPalette = targetMode == NoctaliaThemeMode.Dark
                ? BuiltinPalettes.NoctaliaDark
                : BuiltinPalettes.NoctaliaLight;

            await manager.TransitionToPaletteAsync(targetPalette, 300, 20);
            ActivePaletteText.Text = targetPalette.Name;
        }

        private async void ApplyPalette(NoctaliaPalette palette)
        {
            ActivePaletteText.Text = palette.Name;
            await NoctaliaThemeManager.Instance.TransitionToPaletteAsync(palette, 300, 20);
        }

        private void OnSelectPaletteNoctaliaDark(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.NoctaliaDark);
        private void OnSelectPaletteNoctaliaLight(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.NoctaliaLight);
        private void OnSelectPaletteCatppuccin(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.CatppuccinMocha);
        private void OnSelectPaletteNord(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.Nord);
        private void OnSelectPaletteTokyoNight(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.TokyoNight);
        private void OnSelectPaletteDracula(object? sender, RoutedEventArgs e) => ApplyPalette(BuiltinPalettes.Dracula);

        private async void SendIpc(string cmd)
        {
            await NoctaliaIpcClient.Instance.SendCommandAsync(cmd);
        }

        private void OnActionSendNotification(object? sender, RoutedEventArgs e) => SendIpc("notification-show \"Noctalia C# App\" \"Hello from native C# Avalonia app!\"");
        private void OnActionToggleLauncher(object? sender, RoutedEventArgs e) => SendIpc("panel-toggle launcher");
        private void OnActionToggleControlCenter(object? sender, RoutedEventArgs e) => SendIpc("panel-toggle control-center");
        private void OnActionToggleCaffeine(object? sender, RoutedEventArgs e) => SendIpc("caffeine-toggle");

        private void OnIpcSendPreset(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string cmd)
            {
                SendIpc(cmd);
            }
        }

        private void OnIpcSendCustomClicked(object? sender, RoutedEventArgs e)
        {
            string cmd = CustomIpcInput.Text ?? "";
            if (!string.IsNullOrWhiteSpace(cmd))
            {
                SendIpc(cmd);
            }
        }

        private void OnIpcCommandSent(object? sender, IpcMessageEventArgs e)
        {
            Dispatcher.UIThread.Post(() =>
            {
                string statusTag = e.IsSimulated ? "[SIMULATED]" : "[SOCKET]";
                IpcConsoleLog.Text += $"\n{DateTime.Now:HH:mm:ss} {statusTag} > {e.Command}\n{e.Result}\n";
                IpcConsoleScroll.ScrollToEnd();
            });
        }

        private void UpdateSocketStatus()
        {
            string path = NoctaliaIpcClient.Instance.GetSocketPath();
            bool isConn = NoctaliaIpcClient.Instance.IsConnected;

            SocketPathText.Text = $"Path: {path}";
            SocketStatusBadge.Text = isConn ? "CONNECTED / ACTIVE" : "SIMULATED / DEV MODE";
            StatusBarSocketText.Text = $"IPC: {path} ({SocketStatusBadge.Text})";
            DashIpcStateVal.Text = isConn ? "Connected (Unix Socket)" : "Simulated (Dev Mode)";
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
