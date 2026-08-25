using System;
using Avalonia;
using Avalonia.Headless.XUnit;
using Noctalia.Panels;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Benchmarks
{
    public class Scenario4_LayerShellMultiSurfaceWorkloadTests
    {
        [AvaloniaFact]
        public void Scenario4_01_LayerShellExclusiveZoneNegotiation34Px()
        {
            var panel = new BarPanel();
            Assert.Equal(34, panel.ExclusiveZone);
            Assert.Equal(34, panel.Height);

            // Re-negotiate exclusive zone for high-DPI scaling
            panel.ExclusiveZone = (int)(34 * 1.5);
            panel.Height = 34 * 1.5;

            Assert.Equal(51, panel.ExclusiveZone);
            Assert.Equal(51.0, panel.Height);
        }

        [AvaloniaFact]
        public void Scenario4_02_MultiMonitorLayerShellSurfaceLayout()
        {
            var panelPrimary = new BarPanel { OutputName = "DP-1" };
            var panelSecondary = new BarPanel { OutputName = "HDMI-A-1" };

            Assert.Equal("DP-1", panelPrimary.OutputName);
            Assert.Equal("HDMI-A-1", panelSecondary.OutputName);
            Assert.Equal(panelPrimary.ExclusiveZone, panelSecondary.ExclusiveZone);
        }

        [AvaloniaFact]
        public void Scenario4_03_LayerShellAnchorTransitions()
        {
            var panel = new BarPanel();
            // Start at top
            panel.Anchor = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right;
            Assert.True((panel.Anchor & LayerShellAnchor.Top) != 0);

            // Switch to bottom dock
            panel.Anchor = LayerShellAnchor.Bottom | LayerShellAnchor.Left | LayerShellAnchor.Right;
            Assert.True((panel.Anchor & LayerShellAnchor.Bottom) != 0);
            Assert.False((panel.Anchor & LayerShellAnchor.Top) != 0);
        }

        [AvaloniaFact]
        public void Scenario4_04_LayerShellWindowRulesDecorationVerification()
        {
            var panel = new BarPanel();
            Assert.Equal(Avalonia.Controls.SystemDecorations.None, panel.SystemDecorations);
            Assert.False(panel.ShowInTaskbar);
        }

        [AvaloniaFact]
        public void Scenario4_05_LayerShellMarginsAdjustment()
        {
            var panel = new BarPanel { LayerMargins = new Thickness(8, 8, 8, 0) };
            Assert.Equal(8, panel.LayerMargins.Left);
            Assert.Equal(8, panel.LayerMargins.Top);
            Assert.Equal(8, panel.LayerMargins.Right);
            Assert.Equal(0, panel.LayerMargins.Bottom);
        }
    }
}
