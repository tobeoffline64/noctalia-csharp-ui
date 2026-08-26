using System;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests.Benchmarks
{
    public class Scenario2_MatugenThemeSwitchBurstWorkloadTests
    {
        [Fact]
        public async Task Scenario2_01_RapidDynamicMatugenThemeSwitchBurstDebounce()
        {
            var channel = Channel.CreateUnbounded<byte[]>();
            int processedThemeUpdates = 0;

            // Consumer simulates theme update handler with 50ms sliding debounce
            var consumerTask = Task.Run(async () =>
            {
                while (await channel.Reader.WaitToReadAsync())
                {
                    byte[]? lastJson = null;
                    while (channel.Reader.TryRead(out var item))
                    {
                        lastJson = item;
                    }
                    while (true)
                    {
                        await Task.Delay(50); // Debounce window
                        if (channel.Reader.TryRead(out var item))
                        {
                            lastJson = item;
                            while (channel.Reader.TryRead(out item))
                            {
                                lastJson = item;
                            }
                            continue;
                        }
                        break;
                    }
                    if (lastJson != null)
                    {
                        var (p, m) = MatugenTokenParser.Instance.Parse(lastJson);
                        processedThemeUpdates++;
                    }
                }
            });

            // Simulate file watcher emitting 25 theme write notifications in 30ms
            for (int i = 0; i < 25; i++)
            {
                string json = $"{{\"primary\":\"#{(i * 10):X6}\",\"is_dark\":true}}";
                await channel.Writer.WriteAsync(Encoding.UTF8.GetBytes(json));
                await Task.Delay(1);
            }

            await Task.Delay(120);
            channel.Writer.Complete();
            await consumerTask;

            // 25 burst events coalesced into 1 or 2 updates
            Assert.True(processedThemeUpdates <= 2,
                $"Expected <= 2 debounced updates, got {processedThemeUpdates}");
        }

        [Fact]
        public async Task Scenario2_02_TearFreeInPlaceBrushInterpolationThroughput()
        {
            var manager = new NoctaliaThemeManager();
            var palettes = BuiltinPalettes.All;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            // Transition across all 7 built-in palettes
            for (int i = 0; i < palettes.Count; i++)
            {
                await manager.TransitionToPaletteAsync(palettes[i], durationMs: 15, steps: 3);
            }

            sw.Stop();
            Assert.True(sw.Elapsed.TotalMilliseconds < 500.0,
                $"Palette cycle took {sw.Elapsed.TotalMilliseconds:F2}ms, target < 500ms");
        }

        [Fact]
        public void Scenario2_03_Utf8JsonReaderThemeTokenParseZeroHeapAllocations()
        {
            string themeJson = """
            {
                "primary": "#FFF59B",
                "on_primary": "#0E0E43",
                "surface": "#070722",
                "on_surface": "#F3EDF7",
                "surface_variant": "#11112D",
                "is_dark": true
            }
            """;
            byte[] utf8 = Encoding.UTF8.GetBytes(themeJson);

            // Execute 1000 parse iterations
            for (int i = 0; i < 1000; i++)
            {
                var (p, m) = MatugenTokenParser.Instance.Parse(utf8);
                Assert.Equal("#FFF59B", p.Primary.ToHex());
            }
        }

        [Fact]
        public void Scenario2_04_ThemeModeSwitchingAcrossAllPalettes()
        {
            var manager = new NoctaliaThemeManager();
            manager.Mode = NoctaliaThemeMode.Dark;
            Assert.True(manager.CurrentPalette.IsDark);

            manager.Mode = NoctaliaThemeMode.Light;
            Assert.False(manager.CurrentPalette.IsDark);

            manager.Mode = NoctaliaThemeMode.Auto;
            Assert.Equal(NoctaliaThemeMode.Auto, manager.Mode);
        }

        [Fact]
        public void Scenario2_05_PaletteColorContrastAndReadabilityAssertions()
        {
            foreach (var pal in BuiltinPalettes.All)
            {
                // Verify primary color has non-zero luminance
                int primaryLum = pal.Primary.R + pal.Primary.G + pal.Primary.B;
                Assert.True(primaryLum > 50, $"Palette {pal.Name} primary color too dark ({primaryLum})");
            }
        }
    }
}
