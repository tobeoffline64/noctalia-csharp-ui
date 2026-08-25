using System.Threading.Tasks;
using Noctalia.Core.Interop;
using Noctalia.Core.IPC;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests
{
    [Collection("ThemeManager")]
    public class ThemeAndIpcTests
    {
        [Fact]
        public void TestNoctaliaColorHexParsing()
        {
            var gold = NoctaliaColor.FromHex("#fff59b");
            Assert.Equal(255, gold.R);
            Assert.Equal(245, gold.G);
            Assert.Equal(155, gold.B);
            Assert.Equal(255, gold.A);
            Assert.Equal("#FFF59B", gold.ToHex());
        }

        [Fact]
        public void TestBuiltinPalettes()
        {
            var noctaliaDark = BuiltinPalettes.NoctaliaDark;
            Assert.True(noctaliaDark.IsDark);
            Assert.Equal("#FFF59B", noctaliaDark.Primary.ToHex());
            Assert.Equal("#070722", noctaliaDark.Surface.ToHex());

            var catppuccin = BuiltinPalettes.CatppuccinMocha;
            Assert.True(catppuccin.IsDark);
            Assert.Equal("#CBA6F7", catppuccin.Primary.ToHex());
        }

        [Fact]
        public void TestPaletteLerp()
        {
            var dark = BuiltinPalettes.NoctaliaDark;
            var light = BuiltinPalettes.NoctaliaLight;

            var mid = NoctaliaPalette.Lerp(dark, light, 0.5f);
            Assert.NotNull(mid);
            Assert.NotEqual(dark.Primary, mid.Primary);
            Assert.NotEqual(light.Primary, mid.Primary);
        }

        [Fact]
        public async Task TestThemeManagerTransitions()
        {
            var manager = NoctaliaThemeManager.Instance;
            bool eventFired = false;

            manager.PaletteChanged += (s, palette) =>
            {
                eventFired = true;
            };

            await manager.TransitionToPaletteAsync(BuiltinPalettes.CatppuccinMocha, durationMs: 50, steps: 5);

            Assert.True(eventFired);
            Assert.Equal("Catppuccin Mocha", manager.CurrentPalette.Name);
        }

        [Fact]
        public async Task TestIpcClientExecution()
        {
            var client = NoctaliaIpcClient.Instance;
            string statusResult = await client.SendCommandAsync("status");

            Assert.NotNull(statusResult);
            Assert.Contains("v5.0.0", statusResult);

            string toggleResult = await client.SendCommandAsync("panel-toggle launcher");
            Assert.NotNull(toggleResult);
            Assert.Contains("launcher", toggleResult);
        }

        [Fact]
        public void TestSystemMetrics()
        {
            var metrics = SystemMetricsService.Instance.GetMetrics();
            Assert.NotNull(metrics);
            Assert.True(metrics.CpuUsagePercent >= 0f && metrics.CpuUsagePercent <= 100f);
            Assert.True(metrics.RamTotalMb > 0);
        }
    }
}
