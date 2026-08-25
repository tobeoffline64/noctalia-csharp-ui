namespace Noctalia.Core.Platform;

using System;

public enum LayerShellLayer
{
    Background = 0,
    Bottom = 1,
    Top = 2,
    Overlay = 3
}

[Flags]
public enum LayerShellAnchor
{
    None = 0,
    Top = 1,
    Bottom = 2,
    Left = 4,
    Right = 8
}

/// <summary>
/// Specifies layer surface parameters compatible with Umbriel's zwlr_layer_shell_v1.
/// </summary>
public interface ILayerShellWindow
{
    LayerShellLayer Layer { get; set; }
    LayerShellAnchor Anchor { get; set; }
    int ExclusiveZone { get; set; }
    string Namespace { get; set; }
    string OutputName { get; set; }
    void ApplyLayerShellRules();
}
