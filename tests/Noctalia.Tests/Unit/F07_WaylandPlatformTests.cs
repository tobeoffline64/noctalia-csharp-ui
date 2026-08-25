using System;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F07_WaylandPlatformTests
    {
        [Fact]
        public void F07_01_WaylandOptionsDefaultValues()
        {
            var options = new NoctaliaWaylandOptions();
            Assert.True(options.UseDmabufSwapchain);
            Assert.True(options.BypassX11);
            Assert.Equal("org.noctalia.app", options.AppId);
            Assert.True(options.EnableLayerShell);
        }

        [Fact]
        public void F07_02_WaylandEnvironmentFixtureInitialization()
        {
            using var env = new MockWaylandEnvironment();
            Assert.Equal("wayland-mock-0", env.WaylandDisplay);
            Assert.Equal("wayland-mock-0", Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
            Assert.False(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR")));
        }

        [Fact]
        public void F07_03_WaylandEnvironmentRestorationOnDispose()
        {
            string? before = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
            using (var env = new MockWaylandEnvironment())
            {
                Assert.Equal("wayland-mock-0", Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
            }
            string? after = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
            Assert.Equal(before, after);
        }

        [Fact]
        public void F07_04_DmabufSwapchainConfigurationSwitch()
        {
            var options = new NoctaliaWaylandOptions { UseDmabufSwapchain = false };
            Assert.False(options.UseDmabufSwapchain);
        }

        [Fact]
        public void F07_05_CustomAppIdConfiguration()
        {
            var options = new NoctaliaWaylandOptions { AppId = "org.noctalia.write" };
            Assert.Equal("org.noctalia.write", options.AppId);
        }
    }
}
