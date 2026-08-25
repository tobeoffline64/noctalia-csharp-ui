using System;
using System.IO;

namespace Noctalia.Tests.Fixtures
{
    /// <summary>
    /// Simulates a Wayland Compositor environment by establishing isolated temporary runtime directories,
    /// WAYLAND_DISPLAY environment configurations, and mock compositor socket endpoints.
    /// </summary>
    public class MockWaylandEnvironment : IDisposable
    {
        private readonly string _previousXdgRuntimeDir;
        private readonly string _previousWaylandDisplay;
        private readonly string _tempRuntimeDir;
        private readonly string _mockSocketPath;
        private bool _disposed;

        public string RuntimeDirectory => _tempRuntimeDir;
        public string WaylandDisplay => "wayland-mock-0";
        public string MockSocketPath => _mockSocketPath;

        public MockWaylandEnvironment()
        {
            _previousXdgRuntimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR") ?? "";
            _previousWaylandDisplay = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY") ?? "";

            _tempRuntimeDir = Path.Combine(Path.GetTempPath(), $"noctalia_wayland_test_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_tempRuntimeDir);

            _mockSocketPath = Path.Combine(_tempRuntimeDir, WaylandDisplay);
            File.WriteAllText(_mockSocketPath, "mock_wayland_socket_endpoint");

            Environment.SetEnvironmentVariable("XDG_RUNTIME_DIR", _tempRuntimeDir);
            Environment.SetEnvironmentVariable("WAYLAND_DISPLAY", WaylandDisplay);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Environment.SetEnvironmentVariable("XDG_RUNTIME_DIR", string.IsNullOrEmpty(_previousXdgRuntimeDir) ? null : _previousXdgRuntimeDir);
            Environment.SetEnvironmentVariable("WAYLAND_DISPLAY", string.IsNullOrEmpty(_previousWaylandDisplay) ? null : _previousWaylandDisplay);

            try
            {
                if (Directory.Exists(_tempRuntimeDir))
                {
                    Directory.Delete(_tempRuntimeDir, true);
                }
            }
            catch
            {
                // Ignored in cleanup
            }
        }
    }
}
