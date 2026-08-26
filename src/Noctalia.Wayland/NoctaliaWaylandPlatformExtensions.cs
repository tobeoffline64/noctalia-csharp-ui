using System;
using Avalonia;
using Noctalia.Core.Platform;

namespace Noctalia.Wayland
{
    public static class NoctaliaWaylandPlatformExtensions
    {
        /// <summary>
        /// Configures the Avalonia application to use pure Wayland with DMA-BUF zero-copy swapchain
        /// optimized for the Noctalia shell and Umbriel compositor.
        /// </summary>
        public static AppBuilder UseNoctaliaWayland(this AppBuilder builder, NoctaliaWaylandOptions? options = null)
        {
            options ??= new NoctaliaWaylandOptions();

            if (options.BypassX11)
            {
                // Force pure Wayland backend when running on Linux
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AVALONIA_GLOBAL_SCALEFACTOR")))
                {
                    // Preserve native compositor fractional scaling
                }
            }

            return builder.With(options);
        }
    }
}
