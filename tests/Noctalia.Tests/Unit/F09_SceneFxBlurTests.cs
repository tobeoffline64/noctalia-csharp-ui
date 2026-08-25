using System;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F09_SceneFxBlurTests
    {
        [Fact]
        public void F09_01_VerifyTransparencyConfigDefaults()
        {
            var config = NoctaliaTransparencyConfig.TransparentDefault;
            Assert.Equal(NoctaliaTransparencyMode.Transparent, config.Mode);
            Assert.Equal(0.85f, config.BackgroundOpacity);
            Assert.Equal(0.90f, config.SurfaceVariantOpacity);
            Assert.Equal(0.80f, config.CardOpacity);
        }

        [Fact]
        public void F09_02_VerifyAcrylicBlurPreset()
        {
            var config = NoctaliaTransparencyConfig.AcrylicBlurDefault;
            Assert.Equal(NoctaliaTransparencyMode.AcrylicBlur, config.Mode);
            Assert.Equal(0.65f, config.BackgroundOpacity);
            Assert.Equal(0.75f, config.SurfaceVariantOpacity);
        }

        [Fact]
        public void F09_03_VerifyOpaquePreset()
        {
            var config = NoctaliaTransparencyConfig.Opaque;
            Assert.Equal(NoctaliaTransparencyMode.Opaque, config.Mode);
            Assert.Equal(1.0f, config.BackgroundOpacity);
            Assert.Equal(1.0f, config.SurfaceVariantOpacity);
            Assert.Equal(1.0f, config.CardOpacity);
        }

        [Fact]
        public void F09_04_VerifyThemeManagerTransparencyConfigEvents()
        {
            var manager = NoctaliaThemeManager.Instance;
            bool eventFired = false;
            NoctaliaTransparencyConfig? capturedConfig = null;

            EventHandler<NoctaliaTransparencyConfig> handler = (s, c) =>
            {
                eventFired = true;
                capturedConfig = c;
            };

            manager.TransparencyConfigChanged += handler;
            try
            {
                var newConfig = NoctaliaTransparencyConfig.AcrylicBlurDefault;
                manager.TransparencyConfig = newConfig;

                Assert.True(eventFired);
                Assert.NotNull(capturedConfig);
                Assert.Equal(NoctaliaTransparencyMode.AcrylicBlur, capturedConfig.Mode);
            }
            finally
            {
                manager.TransparencyConfigChanged -= handler;
                manager.TransparencyConfig = NoctaliaTransparencyConfig.TransparentDefault;
            }
        }

        [Fact]
        public void F09_05_VerifySceneFxAlphaChannelCalculation()
        {
            var color = NoctaliaColor.FromHex("#FF5733");
            var config = NoctaliaTransparencyConfig.AcrylicBlurDefault;
            byte alpha = (byte)Math.Clamp((int)(config.BackgroundOpacity * 255f), 0, 255);

            Assert.Equal(255, color.A);
            Assert.Equal((byte)165, alpha); // 0.65 * 255 = 165.75 -> 165
        }
    }
}
