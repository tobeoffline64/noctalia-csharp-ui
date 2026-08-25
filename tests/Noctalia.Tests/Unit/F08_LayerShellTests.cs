using System;
using Avalonia;
using Avalonia.Headless.XUnit;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F08_LayerShellTests
    {
        [AvaloniaFact]
        public void F08_01_LayerShellWindowDefaults()
        {
            var window = new NoctaliaLayerShellWindow();
            Assert.Equal(LayerShellLayer.Top, window.Layer);
            Assert.Equal(LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right, window.Anchor);
            Assert.Equal(34, window.ExclusiveZone);
            Assert.Equal(new Thickness(0), window.LayerMargins);
            Assert.Equal("all", window.OutputName);
        }

        [Fact]
        public void F08_02_LayerShellLayerEnumValues()
        {
            Assert.Equal(0, (int)LayerShellLayer.Background);
            Assert.Equal(1, (int)LayerShellLayer.Bottom);
            Assert.Equal(2, (int)LayerShellLayer.Top);
            Assert.Equal(3, (int)LayerShellLayer.Overlay);
        }

        [Fact]
        public void F08_03_LayerShellAnchorBitwiseFlags()
        {
            var anchor = LayerShellAnchor.Top | LayerShellAnchor.Bottom | LayerShellAnchor.Left;
            Assert.True((anchor & LayerShellAnchor.Top) != 0);
            Assert.True((anchor & LayerShellAnchor.Bottom) != 0);
            Assert.True((anchor & LayerShellAnchor.Left) != 0);
            Assert.False((anchor & LayerShellAnchor.Right) != 0);
        }

        [AvaloniaFact]
        public void F08_04_LayerShellExclusiveZoneConfiguration()
        {
            var window = new NoctaliaLayerShellWindow { ExclusiveZone = 48 };
            Assert.Equal(48, window.ExclusiveZone);
        }

        [AvaloniaFact]
        public void F08_05_LayerShellApplyRulesDoesNotThrow()
        {
            var window = new NoctaliaLayerShellWindow();
            var ex = Record.Exception(() => window.ApplyLayerShellRules());
            Assert.Null(ex);
        }
    }
}
