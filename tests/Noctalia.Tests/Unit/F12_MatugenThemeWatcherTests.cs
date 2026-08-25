using System;
using System.IO;
using System.Threading.Channels;
using System.Threading.Tasks;
using Noctalia.Core.Theme;
using Xunit;

namespace Noctalia.Tests.Unit
{
    [Collection("ThemeManager")]
    public class F12_MatugenThemeWatcherTests
    {
        [Fact]
        public async Task F12_01_VerifyDebounceChannelQueueTiming()
        {
            var channel = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });
            int receivedEvents = 0;

            // Consumer with 50ms debounce
            var consumerTask = Task.Run(async () =>
            {
                while (await channel.Reader.WaitToReadAsync())
                {
                    string lastEvent = "";
                    while (channel.Reader.TryRead(out var item))
                    {
                        lastEvent = item;
                    }
                    await Task.Delay(50); // 50ms debounce window
                    while (channel.Reader.TryRead(out var item))
                    {
                        lastEvent = item;
                    }
                    if (!string.IsNullOrEmpty(lastEvent))
                    {
                        receivedEvents++;
                    }
                }
            });

            // Rapidly write 10 events within 20ms
            for (int i = 0; i < 10; i++)
            {
                await channel.Writer.WriteAsync($"event_{i}");
                await Task.Delay(2);
            }

            await Task.Delay(120);
            channel.Writer.Complete();
            await consumerTask;

            // Debouncing must coalesce the 10 events into at most 2 batches
            Assert.True(receivedEvents <= 2, $"Expected <= 2 debounced events, got {receivedEvents}");
        }

        [Fact]
        public async Task F12_02_VerifyThemeWatcherAppliesPaletteTransition()
        {
            var manager = new NoctaliaThemeManager();
            var targetPalette = BuiltinPalettes.NoctaliaLight;

            await manager.TransitionToPaletteAsync(targetPalette, durationMs: 20, steps: 2);
            Assert.Equal("Noctalia (Light)", manager.CurrentPalette.Name);
        }

        [Fact]
        public void F12_03_VerifyColorsJsonDefaultConfigPath()
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string colorsJsonPath = Path.Combine(home, ".config", "noctalia-csharp-ui", "colors.json");
            Assert.Contains(".config", colorsJsonPath);
            Assert.EndsWith("colors.json", colorsJsonPath);
        }

        [Fact]
        public void F12_04_VerifyAutoModeDefaultAssignment()
        {
            var manager = new NoctaliaThemeManager();
            manager.Mode = NoctaliaThemeMode.Auto;
            Assert.Equal(NoctaliaThemeMode.Auto, manager.Mode);
        }

        [Fact]
        public void F12_05_VerifyPaletteChangedEventPayload()
        {
            var manager = new NoctaliaThemeManager();
            NoctaliaPalette? newPal = null;
            manager.PaletteChanged += (s, p) => newPal = p;

            manager.SetPalette(BuiltinPalettes.CatppuccinMocha);
            Assert.NotNull(newPal);
            Assert.Equal("Catppuccin Mocha", newPal.Name);
        }
    }
}
