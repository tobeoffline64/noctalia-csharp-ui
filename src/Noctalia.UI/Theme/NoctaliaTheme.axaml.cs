using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Styling;
using Noctalia.Core.Theme;

namespace Noctalia.UI.Theme
{
    public class NoctaliaTheme : Styles
    {
        public NoctaliaTheme(IServiceProvider? provider = null)
        {
            AvaloniaXamlLoader.Load(provider, this);
            UpdateBrushes(NoctaliaThemeManager.Instance.CurrentPalette, NoctaliaThemeManager.Instance.TransparencyConfig);
            NoctaliaThemeManager.Instance.PaletteChanged += OnPaletteChanged;
            NoctaliaThemeManager.Instance.TransparencyConfigChanged += OnTransparencyConfigChanged;
        }

        private void OnPaletteChanged(object? sender, NoctaliaPalette palette)
        {
            UpdateBrushes(palette, NoctaliaThemeManager.Instance.TransparencyConfig);
        }

        private void OnTransparencyConfigChanged(object? sender, NoctaliaTransparencyConfig config)
        {
            UpdateBrushes(NoctaliaThemeManager.Instance.CurrentPalette, config);
        }

        public void UpdateBrushes(NoctaliaPalette palette, NoctaliaTransparencyConfig transparency)
        {
            if (Resources is ResourceDictionary dict)
            {
                SetOrUpdateBrush(dict, "NoctaliaPrimaryBrush", palette.Primary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOnPrimaryBrush", palette.OnPrimary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaSecondaryBrush", palette.Secondary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOnSecondaryBrush", palette.OnSecondary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaTertiaryBrush", palette.Tertiary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOnTertiaryBrush", palette.OnTertiary, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaErrorBrush", palette.Error, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOnErrorBrush", palette.OnError, 1.0f);

                // Background surfaces with dynamic alpha transparency
                SetOrUpdateBrush(dict, "NoctaliaSurfaceBrush", palette.Surface, transparency.BackgroundOpacity);
                SetOrUpdateBrush(dict, "NoctaliaSurfaceVariantBrush", palette.SurfaceVariant, transparency.SurfaceVariantOpacity);
                SetOrUpdateBrush(dict, "NoctaliaCardBrush", palette.SurfaceVariant, transparency.CardOpacity);

                SetOrUpdateBrush(dict, "NoctaliaOnSurfaceBrush", palette.OnSurface, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOnSurfaceVariantBrush", palette.OnSurfaceVariant, 1.0f);
                SetOrUpdateBrush(dict, "NoctaliaOutlineBrush", palette.Outline, 0.85f);
                SetOrUpdateBrush(dict, "NoctaliaShadowBrush", palette.Shadow, 0.40f);
                SetOrUpdateBrush(dict, "NoctaliaHoverBrush", palette.Hover, 0.35f);
                SetOrUpdateBrush(dict, "NoctaliaOnHoverBrush", palette.OnHover, 1.0f);
            }
        }

        private static void SetOrUpdateBrush(ResourceDictionary dict, string key, NoctaliaColor color, float alphaMultiplier)
        {
            byte a = (byte)Math.Clamp(color.A * alphaMultiplier, 0, 255);
            var avaloniaColor = Color.FromArgb(a, color.R, color.G, color.B);

            if (dict.TryGetValue(key, out var existing) && existing is SolidColorBrush solidBrush)
            {
                solidBrush.Color = avaloniaColor;
            }
            else
            {
                dict[key] = new SolidColorBrush(avaloniaColor);
            }
        }
    }
}
