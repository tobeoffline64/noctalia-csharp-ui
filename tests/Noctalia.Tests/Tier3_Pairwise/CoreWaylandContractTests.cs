using System;
using Avalonia;
using Avalonia.Headless.XUnit;
using Noctalia.Panels;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Tier3_Pairwise
{
    public class CoreWaylandContractTests
    {
        [AvaloniaFact]
        public void T3_06_WaylandOptionsToLayerShellWindowContract()
        {
            var options = new NoctaliaWaylandOptions
            {
                UseDmabufSwapchain = true,
                BypassX11 = true,
                EnableLayerShell = true
            };

            var window = new NoctaliaLayerShellWindow();
            Assert.True(options.EnableLayerShell);
            Assert.Equal(LayerShellLayer.Top, window.Layer);
        }

        [AvaloniaFact]
        public void T3_07_LayerShellWindowToBarPanelContract()
        {
            var panel = new BarPanel();
            Assert.IsAssignableFrom<NoctaliaLayerShellWindow>(panel);
            Assert.Equal(34, panel.ExclusiveZone);
            Assert.Equal(LayerShellLayer.Top, panel.Layer);
            Assert.True((panel.Anchor & LayerShellAnchor.Top) != 0);
        }

        [Fact]
        public void T3_08_WaylandMockEnvironmentToProtocolNegotiationContract()
        {
            using var env = new MockWaylandEnvironment();
            Assert.Equal("wayland-mock-0", Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
            Assert.False(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR")));
        }

        [AvaloniaFact]
        public void T3_09_LayerShellAnchorToWindowBoundsContract()
        {
            var window = new NoctaliaLayerShellWindow
            {
                Anchor = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right,
                Height = 34,
                ExclusiveZone = 34
            };

            Assert.Equal(34, window.Height);
            Assert.Equal(34, window.ExclusiveZone);
            Assert.False((window.Anchor & LayerShellAnchor.Bottom) != 0);
        }

        [AvaloniaFact]
        public void T3_10_LayerShellSystemDecorationsContract()
        {
            var window = new NoctaliaLayerShellWindow();
            Assert.Equal(Avalonia.Controls.SystemDecorations.None, window.SystemDecorations);
            Assert.False(window.ShowInTaskbar);
        }
    }
}
