using System;
using System.Threading.Tasks;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F14_InPlaceBrushMutationTests
    {
        [Fact]
        public void F14_01_NoctaliaColorRgbProperties()
        {
            var color = new NoctaliaColor(200, 100, 50, 255);
            Assert.Equal(200, color.R);
            Assert.Equal(100, color.G);
            Assert.Equal(50, color.B);
            Assert.Equal(255, color.A);
            Assert.Equal("#C86432", color.ToHex());
        }

        [Fact]
        public void F14_02_NoctaliaColorLerpMath()
        {
            var c1 = new NoctaliaColor(0, 0, 0, 255);
            var c2 = new NoctaliaColor(100, 200, 50, 255);

            var mid = NoctaliaColor.Lerp(c1, c2, 0.5f);
            Assert.Equal(50, mid.R);
            Assert.Equal(100, mid.G);
            Assert.Equal(25, mid.B);
        }

        [Fact]
        public void F14_03_PaletteLerpInterpolation()
        {
            var dark = BuiltinPalettes.NoctaliaDark;
            var mocha = BuiltinPalettes.CatppuccinMocha;

            var lerped = NoctaliaPalette.Lerp(dark, mocha, 0.25f);
            Assert.NotNull(lerped);
            Assert.Equal(dark.Name, lerped.Name);
        }

        [Fact]
        public async Task F14_04_ThemeManagerTransitionUpdatesCurrentPalette()
        {
            var manager = new NoctaliaThemeManager();
            var target = BuiltinPalettes.Nord;

            await manager.TransitionToPaletteAsync(target, durationMs: 20, steps: 2);
            Assert.Equal("Nord", manager.CurrentPalette.Name);
        }

        [Fact]
        public void F14_05_ModeChangedEventTrigger()
        {
            var manager = new NoctaliaThemeManager();
            bool eventFired = false;
            NoctaliaThemeMode? capturedMode = null;

            manager.ModeChanged += (s, m) =>
            {
                eventFired = true;
                capturedMode = m;
            };

            manager.Mode = NoctaliaThemeMode.Light;
            Assert.True(eventFired);
            Assert.Equal(NoctaliaThemeMode.Light, capturedMode);
        }
    }
}
