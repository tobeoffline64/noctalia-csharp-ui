using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;

namespace Noctalia.Tests.Fixtures
{
    public static class TestInitializer
    {
        private static bool _initialized;
        private static readonly object _lock = new object();

        [ModuleInitializer]
        public static void Initialize()
        {
            EnsureAvaloniaInitialized();
        }

        public static void EnsureAvaloniaInitialized()
        {
            if (_initialized) return;
            lock (_lock)
            {
                if (_initialized) return;

                try
                {
                    AppBuilder.Configure<Application>()
                        .UseHeadless(new AvaloniaHeadlessPlatformOptions
                        {
                            UseHeadlessDrawing = false
                        })
                        .SetupWithoutStarting();
                }
                catch
                {
                    // Already initialized in test host
                }

                _initialized = true;
            }
        }
    }
}
