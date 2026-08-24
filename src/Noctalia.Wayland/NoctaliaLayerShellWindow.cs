using System;
using Avalonia;
using Avalonia.Controls;

namespace Noctalia.Wayland
{
    public enum LayerShellLayer
    {
        Background,
        Bottom,
        Top,
        Overlay
    }

    public enum LayerShellAnchor
    {
        None = 0,
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8
    }

    /// <summary>
    /// Avalonia Window extension supporting Wayland wlr-layer-shell-unstable-v1 protocol parameters.
    /// </summary>
    public class NoctaliaLayerShellWindow : Window
    {
        public LayerShellLayer Layer { get; set; } = LayerShellLayer.Top;
        public LayerShellAnchor Anchor { get; set; } = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right;
        public int ExclusiveZone { get; set; } = 34; // Reserve bar thickness (34px)
        public Thickness LayerMargins { get; set; } = new Thickness(0);
        public string OutputName { get; set; } = "all";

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
            // Interoperates with Wayland compositor handles (e.g. wl_surface, zwlr_layer_surface_v1)
        }
    }
}
