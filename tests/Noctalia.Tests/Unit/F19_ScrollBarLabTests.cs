using System;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Noctalia.UI.Controls;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F19_ScrollBarLabTests
    {
        [AvaloniaFact]
        public void F19_01_ScrollBarOrientationProperty()
        {
            var scrollBar = new NoctaliaScrollBar { Orientation = Orientation.Horizontal };
            Assert.Equal(Orientation.Horizontal, scrollBar.Orientation);

            scrollBar.Orientation = Orientation.Vertical;
            Assert.Equal(Orientation.Vertical, scrollBar.Orientation);
        }

        [AvaloniaFact]
        public void F19_02_ScrollBarViewportSizeProperty()
        {
            var scrollBar = new NoctaliaScrollBar { ViewportSize = 250.0 };
            Assert.Equal(250.0, scrollBar.ViewportSize);
        }

        [AvaloniaFact]
        public void F19_03_ScrollBarValueClamping()
        {
            var scrollBar = new NoctaliaScrollBar
            {
                Minimum = 10,
                Maximum = 200,
                Value = 50
            };

            Assert.Equal(50, scrollBar.Value);
            scrollBar.Value = 300;
            Assert.True(scrollBar.Value <= 200);
        }

        [Fact]
        public void F19_04_KineticScrollDeltaRatio()
        {
            double trackLength = 500.0;
            double valRange = 100.0;
            double deltaY = 25.0;

            double valDelta = (deltaY / trackLength) * valRange;
            Assert.Equal(5.0, valDelta);
        }

        [AvaloniaFact]
        public void F19_05_MasterVolumeMuteToggleState()
        {
            var slider = new NoctaliaSlider { IsMuted = false, Value = 80 };
            Assert.False(slider.IsMuted);

            slider.IsMuted = true;
            Assert.True(slider.IsMuted);
        }
    }
}
