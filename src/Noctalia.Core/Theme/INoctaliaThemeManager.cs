namespace Noctalia.Core.Theme;

using System;
using System.Threading.Tasks;

/// <summary>
/// Theme manager contract defining palette mutation, mode switching, and smooth interpolation.
/// </summary>
public interface INoctaliaThemeManager
{
    NoctaliaPalette CurrentPalette { get; }
    NoctaliaThemeMode Mode { get; set; }
    NoctaliaTransparencyConfig TransparencyConfig { get; set; }
    void SetPalette(NoctaliaPalette palette);
    Task TransitionToPaletteAsync(NoctaliaPalette targetPalette, int durationMs = 250, int steps = 25);
    event EventHandler<NoctaliaPalette>? PaletteChanged;
    event EventHandler<NoctaliaThemeMode>? ModeChanged;
    event EventHandler<NoctaliaTransparencyConfig>? TransparencyConfigChanged;
}
