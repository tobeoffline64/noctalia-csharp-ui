namespace Noctalia.Core.Platform;

/// <summary>
/// Defines the windowing and compositor interop hooks for pure Wayland initialization.
/// </summary>
public interface INoctaliaPlatformOptions
{
    bool UseDmabufSwapchain { get; set; }
    bool EnableReconnects { get; set; }
    bool UseGLibMainLoop { get; set; }
    bool BypassX11 { get; set; }
    string? WaylandDisplay { get; set; }
    string AppId { get; set; }
}
