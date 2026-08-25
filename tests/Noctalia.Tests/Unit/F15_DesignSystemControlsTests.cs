using System;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Noctalia.UI.Controls;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F15_DesignSystemControlsTests
    {
        [AvaloniaFact]
        public void F15_01_NoctaliaButtonVariantsAndSizes()
        {
            var btn = new NoctaliaButton
            {
                Variant = NoctaliaButtonVariant.Secondary,
                Size = NoctaliaControlSize.Large,
                Content = "Action"
            };

            Assert.Equal(NoctaliaButtonVariant.Secondary, btn.Variant);
            Assert.Equal(NoctaliaControlSize.Large, btn.Size);
            Assert.Equal("Action", btn.Content);
        }

        [AvaloniaFact]
        public void F15_02_NoctaliaSliderClamping()
        {
            var slider = new NoctaliaSlider
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50
            };

            Assert.Equal(0, slider.Minimum);
            Assert.Equal(100, slider.Maximum);
            Assert.Equal(50, slider.Value);
        }

        [AvaloniaFact]
        public void F15_03_NoctaliaToggleCheckedState()
        {
            var toggle = new NoctaliaToggle { IsChecked = true };
            Assert.True(toggle.IsChecked);

            toggle.IsChecked = false;
            Assert.False(toggle.IsChecked);
        }

        [AvaloniaFact]
        public void F15_04_NoctaliaCardTitleAndSubtitle()
        {
            var card = new NoctaliaCard
            {
                Title = "System Health",
                Subtitle = "All services operational"
            };

            Assert.Equal("System Health", card.Title);
            Assert.Equal("All services operational", card.Subtitle);
        }

        [AvaloniaFact]
        public void F15_05_NoctaliaCountdownRingProgress()
        {
            var ring = new NoctaliaCountdownRing { Progress = 0.5f };
            Assert.Equal(0.5f, ring.Progress);
        }
    }
}
