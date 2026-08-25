namespace Noctalia.Core.Platform;

/// <summary>
/// Default implementation of <see cref="INoctaliaPlatformOptions"/> for pure Wayland execution.
/// </summary>
public sealed class NoctaliaWaylandOptions : INoctaliaPlatformOptions
{
    public bool UseDmabufSwapchain { get; set; } = true;
    public bool EnableReconnects { get; set; } = true;
    public bool UseGLibMainLoop { get; set; } = false;
    public bool BypassX11 { get; set; } = true;
    public string? WaylandDisplay { get; set; }
    public string AppId { get; set; } = "org.noctalia.app";
    public bool EnableLayerShell { get; set; } = true;
}
