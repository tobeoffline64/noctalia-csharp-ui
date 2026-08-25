namespace Noctalia.Core.Theme;

using System;

/// <summary>
/// Monitors ~/.config/noctalia-csharp-ui/colors.json or custom theme path with debounce queue.
/// </summary>
public interface INoctaliaThemeWatcher : IDisposable
{
    string ConfigFilePath { get; }
    bool IsWatching { get; }
    void StartWatching();
    void StopWatching();
    event EventHandler<NoctaliaPalette>? PaletteUpdated;
    event EventHandler<NoctaliaThemeMode>? ModeUpdated;
}
