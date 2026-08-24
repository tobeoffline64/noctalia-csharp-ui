using System;
using System.Threading.Tasks;

namespace Noctalia.Core.Theme
{
    public enum NoctaliaThemeMode
    {
        Dark,
        Light,
        Auto
    }

    /// <summary>
    /// Singleton theme manager providing theme switching, palette interpolation, and change events.
    /// </summary>
    public class NoctaliaThemeManager
    {
        private static readonly Lazy<NoctaliaThemeManager> _instance = new Lazy<NoctaliaThemeManager>(() => new NoctaliaThemeManager());
        public static NoctaliaThemeManager Instance => _instance.Value;

        private NoctaliaPalette _currentPalette;
        private NoctaliaThemeMode _mode = NoctaliaThemeMode.Dark;
        private NoctaliaTransparencyConfig _transparencyConfig = NoctaliaTransparencyConfig.TransparentDefault;

        public event EventHandler<NoctaliaPalette>? PaletteChanged;
        public event EventHandler<NoctaliaThemeMode>? ModeChanged;
        public event EventHandler<NoctaliaTransparencyConfig>? TransparencyConfigChanged;

        public NoctaliaPalette CurrentPalette
        {
            get => _currentPalette;
            private set
            {
                _currentPalette = value;
                PaletteChanged?.Invoke(this, _currentPalette);
            }
        }

        public NoctaliaTransparencyConfig TransparencyConfig
        {
            get => _transparencyConfig;
            set
            {
                if (_transparencyConfig != value)
                {
                    _transparencyConfig = value;
                    TransparencyConfigChanged?.Invoke(this, _transparencyConfig);
                }
            }
        }

        public NoctaliaThemeMode Mode
        {
            get => _mode;
            set
            {
                if (_mode != value)
                {
                    _mode = value;
                    ModeChanged?.Invoke(this, _mode);
                    ApplyModeDefaults();
                }
            }
        }

        public NoctaliaThemeManager()
        {
            _currentPalette = BuiltinPalettes.NoctaliaDark;
        }

        public void SetPalette(NoctaliaPalette palette)
        {
            CurrentPalette = palette;
        }

        /// <summary>
        /// Smoothly transitions from current palette to target palette over the specified duration in milliseconds.
        /// </summary>
        public async Task TransitionToPaletteAsync(NoctaliaPalette targetPalette, int durationMs = 250, int steps = 25)
        {
            var startPalette = _currentPalette.Clone();
            int delayPerStep = durationMs / steps;

            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                CurrentPalette = NoctaliaPalette.Lerp(startPalette, targetPalette, t);
                await Task.Delay(delayPerStep);
            }

            CurrentPalette = targetPalette;
        }

        private void ApplyModeDefaults()
        {
            if (_mode == NoctaliaThemeMode.Dark && !_currentPalette.IsDark)
            {
                SetPalette(BuiltinPalettes.NoctaliaDark);
            }
            else if (_mode == NoctaliaThemeMode.Light && _currentPalette.IsDark)
            {
                SetPalette(BuiltinPalettes.NoctaliaLight);
            }
        }
    }
}
