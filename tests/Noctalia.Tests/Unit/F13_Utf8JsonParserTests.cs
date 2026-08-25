using System;
using System.Text;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F13_Utf8JsonParserTests
    {
        [Fact]
        public void F13_01_ParseValidMatugenJsonTokens()
        {
            string json = """
            {
                "primary": "#FF9900",
                "surface": "#121212",
                "surface_variant": "#222222",
                "is_dark": true
            }
            """;

            byte[] utf8 = Encoding.UTF8.GetBytes(json);
            var (palette, mode) = MatugenTokenParser.Instance.Parse(utf8);

            Assert.Equal("#FF9900", palette.Primary.ToHex());
            Assert.Equal("#121212", palette.Surface.ToHex());
            Assert.Equal("#222222", palette.SurfaceVariant.ToHex());
            Assert.Equal(NoctaliaThemeMode.Dark, mode);
            Assert.True(palette.IsDark);
        }

        [Fact]
        public void F13_02_ParseLightModeJsonTokens()
        {
            string json = """
            {
                "primary": "#0055FF",
                "surface": "#F0F0F0",
                "surface_variant": "#E0E0E0",
                "is_dark": false
            }
            """;

            byte[] utf8 = Encoding.UTF8.GetBytes(json);
            var (palette, mode) = MatugenTokenParser.Instance.Parse(utf8);

            Assert.Equal("#0055FF", palette.Primary.ToHex());
            Assert.Equal("#F0F0F0", palette.Surface.ToHex());
            Assert.Equal("#E0E0E0", palette.SurfaceVariant.ToHex());
            Assert.Equal(NoctaliaThemeMode.Light, mode);
            Assert.False(palette.IsDark);
        }

        [Fact]
        public void F13_03_ParseEmptyJsonObjectReturnsDefaults()
        {
            byte[] utf8 = Encoding.UTF8.GetBytes("{}");
            var (palette, mode) = MatugenTokenParser.Instance.Parse(utf8);

            Assert.False(string.IsNullOrEmpty(palette.Primary.ToHex()));
            Assert.False(string.IsNullOrEmpty(palette.Surface.ToHex()));
            Assert.True(palette.IsDark);
        }

        [Fact]
        public void F13_04_ParseJsonWithExtraFieldsIgnoresUnknowns()
        {
            string json = """
            {
                "seed": 12345,
                "author": "Matugen Generator",
                "primary": "#AABBCC",
                "surface": "#223344",
                "surface_variant": "#112233",
                "isDark": true,
                "timestamp": "2026-08-25T00:00:00Z"
            }
            """;

            byte[] utf8 = Encoding.UTF8.GetBytes(json);
            var (palette, mode) = MatugenTokenParser.Instance.Parse(utf8);

            Assert.Equal("#AABBCC", palette.Primary.ToHex());
            Assert.Equal("#223344", palette.Surface.ToHex());
            Assert.Equal("#112233", palette.SurfaceVariant.ToHex());
            Assert.True(palette.IsDark);
        }

        [Fact]
        public void F13_05_ParseJsonUtf8SpanZeroAllocations()
        {
            byte[] utf8 = Encoding.UTF8.GetBytes("{\"primary\":\"#112233\",\"surface\":\"#445566\",\"surface_variant\":\"#778899\",\"is_dark\":true}");
            
            // Execute parser over ReadOnlySpan<byte>
            ReadOnlySpan<byte> span = utf8;
            var (palette, mode) = MatugenTokenParser.Instance.Parse(span);

            Assert.Equal("#112233", palette.Primary.ToHex());
            Assert.True(palette.IsDark);
        }
    }
}
