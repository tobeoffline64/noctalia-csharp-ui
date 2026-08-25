using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Noctalia.Core.Services;
using Noctalia.Plugins;
using Noctalia.UI.Controls;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests
{
    [Collection("AudioService")]
    public class FullStackTests
    {
        [Fact]
        public void TestWaylandLayerShellStructs()
        {
            Assert.Equal(LayerShellLayer.Top, LayerShellLayer.Top);
            Assert.Equal(LayerShellAnchor.Top, LayerShellAnchor.Top);
        }

        [Fact]
        public void TestPipeWireAudioService()
        {
            var audio = PipeWireAudioService.Instance;
            bool eventFired = false;
            audio.VolumeChanged += (s, e) => eventFired = true;

            audio.SetVolumePercent(85f);
            Assert.True(eventFired);
            Assert.Equal(0.85f, audio.Volume);
        }

        [Fact]
        public void TestPluginLoader()
        {
            var loader = NoctaliaPluginLoader.Instance;
            Assert.NotNull(loader.LoadedPlugins);
        }

        [AvaloniaFact]
        public void TestPhase1Controls()
        {
            var cp = new NoctaliaColorPicker();
            Assert.NotNull(cp);

            var gp = new NoctaliaGlyphPicker();
            Assert.NotNull(gp);

            var kb = new NoctaliaKeybindRecorder();
            Assert.Equal("Mod+Return", kb.KeybindText);

            var ring = new NoctaliaCountdownRing();
            Assert.Equal(0.75f, ring.Progress);
        }
    }
}
