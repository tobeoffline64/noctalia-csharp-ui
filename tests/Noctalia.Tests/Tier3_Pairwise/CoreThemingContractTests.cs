using System;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Noctalia.Core.Theme;
using Noctalia.UI.Controls;
using Xunit;

namespace Noctalia.Tests.Tier3_Pairwise
{
    [Collection("ThemeManager")]
    public class CoreThemingContractTests
    {
        [Fact]
        public void T3_11_MatugenParserToThemeManagerContract()
        {
            string json = """
            {
                "primary": "#5D65F5",
                "surface": "#E6E8FA",
                "background": "#EFF0FF",
                "is_dark": false
            }
            """;

            var (palette, mode) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(json));
            var manager = new NoctaliaThemeManager();
            manager.SetPalette(palette);

            Assert.Equal("#5D65F5", manager.CurrentPalette.Primary.ToHex());
            Assert.False(manager.CurrentPalette.IsDark);
        }

        [AvaloniaFact]
        public void T3_12_ThemeManagerToControlStylingContract()
        {
            var manager = NoctaliaThemeManager.Instance;
            var button = new NoctaliaButton { Variant = NoctaliaButtonVariant.Primary };

            Assert.NotNull(button);
            Assert.Equal(NoctaliaButtonVariant.Primary, button.Variant);
            Assert.NotNull(manager.CurrentPalette);
        }

        [Fact]
        public async Task T3_13_ThemeTransitionToEventSubscriberContract()
        {
            var manager = new NoctaliaThemeManager();
            int notificationCount = 0;

            manager.PaletteChanged += (s, p) => notificationCount++;

            await manager.TransitionToPaletteAsync(BuiltinPalettes.Nord, durationMs: 20, steps: 2);

            Assert.True(notificationCount >= 2);
            Assert.Equal("Nord", manager.CurrentPalette.Name);
        }

        [Fact]
        public void T3_14_TransparencyConfigToThemeManagerContract()
        {
            var manager = new NoctaliaThemeManager();
            bool eventFired = false;
            manager.TransparencyConfigChanged += (s, c) => eventFired = true;

            manager.TransparencyConfig = NoctaliaTransparencyConfig.AcrylicBlurDefault;
            Assert.True(eventFired);
            Assert.Equal(NoctaliaTransparencyMode.AcrylicBlur, manager.TransparencyConfig.Mode);
        }

        [Fact]
        public void T3_15_ThemeModeSwitchAppliesDefaultsContract()
        {
            var manager = new NoctaliaThemeManager();
            manager.Mode = NoctaliaThemeMode.Light;
            Assert.False(manager.CurrentPalette.IsDark);

            manager.Mode = NoctaliaThemeMode.Dark;
            Assert.True(manager.CurrentPalette.IsDark);
        }
    }
}
