using System;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Noctalia.Panels;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F20_PanelsTests
    {
        [AvaloniaFact]
        public void F20_01_BarPanelDefaultLayerAndAnchor()
        {
            var panel = new BarPanel();
            Assert.Equal(LayerShellLayer.Top, panel.Layer);
            Assert.Equal(LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right, panel.Anchor);
            Assert.Equal(34, panel.ExclusiveZone);
            Assert.Equal(34, panel.Height);
        }

        [AvaloniaFact]
        public void F20_02_BarPanelContentIsBorder()
        {
            var panel = new BarPanel();
            Assert.NotNull(panel.Content);
            Assert.IsType<Border>(panel.Content);
        }

        [AvaloniaFact]
        public void F20_03_BarPanelBorderContainsGridWithThreeColumns()
        {
            var panel = new BarPanel();
            var border = (Border)panel.Content!;
            Assert.NotNull(border.Child);
            Assert.IsType<Grid>(border.Child);

            var grid = (Grid)border.Child;
            Assert.Equal(3, grid.ColumnDefinitions.Count);
        }

        [AvaloniaFact]
        public void F20_04_BarPanelSystemDecorationsNone()
        {
            var panel = new BarPanel();
            Assert.Equal(SystemDecorations.None, panel.SystemDecorations);
            Assert.False(panel.ShowInTaskbar);
        }

        [AvaloniaFact]
        public void F20_05_BarPanelExclusiveZoneReservation()
        {
            var panel = new BarPanel();
            Assert.Equal(34, panel.ExclusiveZone);

            panel.ExclusiveZone = 40;
            Assert.Equal(40, panel.ExclusiveZone);
        }
    }
}
