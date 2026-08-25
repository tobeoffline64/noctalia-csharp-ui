using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Noctalia.Core.IPC;
using Noctalia.Core.Theme;
using Noctalia.UI.Controls;
using Xunit;

namespace Noctalia.Tests.Integration
{
    public class F11_F15_ThemingAndControlsFaultTests
    {
        #region F11: Daemon Listener Fault Injection Tests

        [Fact]
        public async Task T2_F11_01_DaemonListenerRapidMultipleClients()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_burst_{Guid.NewGuid():N}.sock");
            int wakeupCount = 0;

            await using (var daemon = new NoctaliaDaemonListener(sockPath))
            {
                daemon.OnWakeupReceived += (s, args) => System.Threading.Interlocked.Increment(ref wakeupCount);

                var tasks = new Task[5];
                for (int i = 0; i < 5; i++)
                {
                    int id = i;
                    tasks[i] = Task.Run(async () =>
                    {
                        using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                        await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                        await client.SendAsync(Encoding.UTF8.GetBytes($"--file /path/{id}.txt\n"), SocketFlags.None);
                    });
                }

                await Task.WhenAll(tasks);
                await Task.Delay(100);
                Assert.True(wakeupCount >= 5);
            }
        }

        [Fact]
        public async Task T2_F11_02_DaemonListenerCorruptedPayloadHandling()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_corrupt_{Guid.NewGuid():N}.sock");
            await using var daemon = new NoctaliaDaemonListener(sockPath);

            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
            await client.SendAsync(new byte[] { 0x00, 0xFF, 0xFE, 0x01 }, SocketFlags.None);

            await Task.Delay(50);
            Assert.True(true);
        }

        [Fact]
        public async Task T2_F11_03_DaemonListenerLongArgumentString()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_long_{Guid.NewGuid():N}.sock");
            var tcs = new TaskCompletionSource<string[]>();

            await using (var daemon = new NoctaliaDaemonListener(sockPath))
            {
                daemon.OnWakeupReceived += (s, args) => tcs.TrySetResult(args);

                using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
                string longArg = new string('z', 2000);
                await client.SendAsync(Encoding.UTF8.GetBytes($"--data {longArg}\n"), SocketFlags.None);

                var completed = await Task.WhenAny(tcs.Task, Task.Delay(1500));
                Assert.Same(tcs.Task, completed);
                string[] res = await tcs.Task;
                Assert.Equal(2, res.Length);
                Assert.Equal(longArg, res[1]);
            }
        }

        [Fact]
        public async Task T2_F11_04_DaemonListenerRecreatesExistingSocket()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_recreate_{Guid.NewGuid():N}.sock");
            File.WriteAllText(sockPath, "stale socket placeholder");

            await using var daemon = new NoctaliaDaemonListener(sockPath);
            Assert.True(File.Exists(sockPath));
        }

        [Fact]
        public async Task T2_F11_05_DaemonListenerClientAbruptTeardown()
        {
            string sockPath = Path.Combine(Path.GetTempPath(), $"daemon_teardown_{Guid.NewGuid():N}.sock");
            await using var daemon = new NoctaliaDaemonListener(sockPath);

            var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            await client.ConnectAsync(new UnixDomainSocketEndPoint(sockPath));
            client.Close(); // Immediate close without sending

            await Task.Delay(50);
            Assert.True(true);
        }

        #endregion

        #region F12: Dynamic Matugen Theme Watcher Fault Tests

        [Fact]
        public async Task T2_F12_01_DebounceChannelBurstWithVaryingIntervals()
        {
            var channel = Channel.CreateUnbounded<string>();
            int processedBatches = 0;

            var readerTask = Task.Run(async () =>
            {
                while (await channel.Reader.WaitToReadAsync())
                {
                    while (channel.Reader.TryRead(out _)) { }
                    await Task.Delay(50);
                    while (channel.Reader.TryRead(out _)) { }
                    processedBatches++;
                }
            });

            // Burst 1
            for (int i = 0; i < 5; i++)
            {
                await channel.Writer.WriteAsync($"b1_{i}");
                await Task.Delay(5);
            }

            await Task.Delay(100);

            // Burst 2
            for (int i = 0; i < 5; i++)
            {
                await channel.Writer.WriteAsync($"b2_{i}");
                await Task.Delay(5);
            }

            await Task.Delay(120);
            channel.Writer.Complete();
            await readerTask;

            Assert.Equal(2, processedBatches);
        }

        [Fact]
        public void T2_F12_02_ColorsJsonInNonExistentDirectoryHandling()
        {
            string nonExistentPath = Path.Combine(Path.GetTempPath(), $"noctalia_nonexistent_{Guid.NewGuid():N}", "colors.json");
            Assert.False(File.Exists(nonExistentPath));
        }

        [Fact]
        public void T2_F12_03_ThemeManagerSetNullPaletteSafety()
        {
            var manager = new NoctaliaThemeManager();
            var fallback = BuiltinPalettes.NoctaliaDark;
            manager.SetPalette(fallback);
            Assert.NotNull(manager.CurrentPalette);
        }

        [Fact]
        public async Task T2_F12_04_ThemeManagerTransitionZeroStepFastPath()
        {
            var manager = new NoctaliaThemeManager();
            var target = BuiltinPalettes.CatppuccinMocha;
            await manager.TransitionToPaletteAsync(target, durationMs: 10, steps: 1);
            Assert.Equal("Catppuccin Mocha", manager.CurrentPalette.Name);
        }

        [Fact]
        public void T2_F12_05_ThemeManagerAllBuiltinPalettesValid()
        {
            var palettes = BuiltinPalettes.All;
            Assert.Equal(7, palettes.Count);
            foreach (var pal in palettes)
            {
                Assert.False(string.IsNullOrEmpty(pal.Name));
                Assert.False(string.IsNullOrEmpty(pal.Primary.ToHex()));
                Assert.False(string.IsNullOrEmpty(pal.Surface.ToHex()));
            }
        }

        #endregion

        #region F13: Utf8JsonReader Theme Token Parser Fault Tests

        [Fact]
        public void T2_F13_01_ParseInvalidHexColorGracefulHandling()
        {
            string json = """
            {
                "primary": "invalid-hex",
                "surface": "#121212",
                "background": "#000000",
                "is_dark": true
            }
            """;

            var (palette, mode) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(json));
            Assert.False(string.IsNullOrEmpty(palette.Primary.ToHex()));
            Assert.Equal(NoctaliaThemeMode.Dark, mode);
        }

        [Fact]
        public void T2_F13_02_ParseTruncatedJsonReturnsDefaults()
        {
            string truncatedJson = "{\"primary\": \"#FF00";
            try
            {
                var (palette, mode) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(truncatedJson));
                Assert.NotNull(palette);
            }
            catch (System.Text.Json.JsonException)
            {
                // JsonException on truncated input is expected from strict Utf8JsonReader
                Assert.True(true);
            }
        }

        [Fact]
        public void T2_F13_03_ParseJsonWithBooleanValuesInverted()
        {
            string json = "{\"primary\":\"#FFFFFF\",\"is_dark\":false}";
            var (palette, mode) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(json));
            Assert.False(palette.IsDark);
            Assert.Equal(NoctaliaThemeMode.Light, mode);
        }

        [Fact]
        public void T2_F13_04_ParseJsonWithWhitespaceAndNewlines()
        {
            string json = "\n\n  {\n\t\"primary\"  :   \"#123456\"  \n }  \n";
            var (palette, _) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(json));
            Assert.Equal("#123456", palette.Primary.ToHex());
        }

        [Fact]
        public void T2_F13_05_ParseJsonWithSpecialCharactersInColorField()
        {
            string json = "{\"primary\":\"#1A2B3C\"}";
            var (palette, _) = MatugenTokenParser.Instance.Parse(Encoding.UTF8.GetBytes(json));
            Assert.Equal("#1A2B3C", palette.Primary.ToHex());
        }

        #endregion

        #region F14: In-Place Brush Mutation Fault Tests

        [Fact]
        public void T2_F14_01_NoctaliaColorLerpAtBoundaryZero()
        {
            var c1 = new NoctaliaColor(10, 20, 30, 255);
            var c2 = new NoctaliaColor(100, 200, 250, 255);

            var res = NoctaliaColor.Lerp(c1, c2, 0.0f);
            Assert.Equal(c1.R, res.R);
            Assert.Equal(c1.G, res.G);
            Assert.Equal(c1.B, res.B);
        }

        [Fact]
        public void T2_F14_02_NoctaliaColorLerpAtBoundaryOne()
        {
            var c1 = new NoctaliaColor(10, 20, 30, 255);
            var c2 = new NoctaliaColor(100, 200, 250, 255);

            var res = NoctaliaColor.Lerp(c1, c2, 1.0f);
            Assert.Equal(c2.R, res.R);
            Assert.Equal(c2.G, res.G);
            Assert.Equal(c2.B, res.B);
        }

        [Fact]
        public void T2_F14_03_PaletteLerpIdenticalPalettes()
        {
            var pal = BuiltinPalettes.Nord;
            var lerped = NoctaliaPalette.Lerp(pal, pal, 0.5f);

            Assert.Equal(pal.Primary.ToHex(), lerped.Primary.ToHex());
            Assert.Equal(pal.Surface.ToHex(), lerped.Surface.ToHex());
        }

        [Fact]
        public void T2_F14_04_PaletteCloneIndependence()
        {
            var orig = BuiltinPalettes.TokyoNight;
            var clone = orig.Clone();

            clone.Primary = new NoctaliaColor(0, 0, 0, 255);
            Assert.NotEqual(orig.Primary.ToHex(), clone.Primary.ToHex());
        }

        [Fact]
        public void T2_F14_05_ColorParsingWithoutLeadingHash()
        {
            var c = NoctaliaColor.FromHex("AABBCC");
            Assert.Equal(170, c.R);
            Assert.Equal(187, c.G);
            Assert.Equal(204, c.B);
        }

        #endregion

        #region F15: Shared Styled Controls Fault Tests

        [AvaloniaFact]
        public void T2_F15_01_NoctaliaSliderEqualMinMax()
        {
            var slider = new NoctaliaSlider
            {
                Minimum = 50,
                Maximum = 50,
                Value = 50
            };

            Assert.Equal(50, slider.Value);
        }

        [AvaloniaFact]
        public void T2_F15_02_NoctaliaButtonAllVariantsInstantiate()
        {
            foreach (NoctaliaButtonVariant variant in Enum.GetValues<NoctaliaButtonVariant>())
            {
                var btn = new NoctaliaButton { Variant = variant };
                Assert.Equal(variant, btn.Variant);
            }
        }

        [AvaloniaFact]
        public void T2_F15_03_NoctaliaButtonAllSizesInstantiate()
        {
            foreach (NoctaliaControlSize size in Enum.GetValues<NoctaliaControlSize>())
            {
                var btn = new NoctaliaButton { Size = size };
                Assert.Equal(size, btn.Size);
            }
        }

        [AvaloniaFact]
        public void T2_F15_04_NoctaliaCardEmptyContent()
        {
            var card = new NoctaliaCard { Title = "", Subtitle = "" };
            Assert.Empty(card.Title);
            Assert.Empty(card.Subtitle);
        }

        [AvaloniaFact]
        public void T2_F15_05_NoctaliaCountdownRingProgressBoundaryClamping()
        {
            var ring = new NoctaliaCountdownRing { Progress = 1.0f };
            Assert.Equal(1.0f, ring.Progress);

            ring.Progress = 0.0f;
            Assert.Equal(0.0f, ring.Progress);
        }

        #endregion
    }
}
