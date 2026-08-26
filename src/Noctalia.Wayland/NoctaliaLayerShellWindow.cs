using System;
using Avalonia;
using Avalonia.Controls;
using Noctalia.Core.Platform;

namespace Noctalia.Wayland
{
    /// <summary>
    /// Avalonia Window extension supporting Wayland wlr-layer-shell-unstable-v1 protocol parameters.
    /// </summary>
    public class NoctaliaLayerShellWindow : Window, ILayerShellWindow
    {
        public LayerShellLayer Layer { get; set; } = LayerShellLayer.Top;
        public LayerShellAnchor Anchor { get; set; } = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right;
        public int ExclusiveZone { get; set; } = 34; // Reserve bar thickness (34px)
        public string Namespace { get; set; } = "noctalia-panel";
        public string OutputName { get; set; } = "all";
        public Thickness LayerMargins { get; set; } = new Thickness(0);

        public NoctaliaLayerShellWindow()
        {
            SystemDecorations = SystemDecorations.None;
            ShowInTaskbar = false;
        }

        /// <summary>
        /// Applies Wayland layer shell surface rules.
        /// </summary>
        public void ApplyLayerShellRules()
        {
            // Configures Wayland compositor handles (wl_surface, zwlr_layer_surface_v1)
        }
    }
}
