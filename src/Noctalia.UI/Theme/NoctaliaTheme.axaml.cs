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
                dict["NoctaliaPrimaryBrush"] = ToAvaloniaBrush(palette.Primary, 1.0f);
                dict["NoctaliaOnPrimaryBrush"] = ToAvaloniaBrush(palette.OnPrimary, 1.0f);
                dict["NoctaliaSecondaryBrush"] = ToAvaloniaBrush(palette.Secondary, 1.0f);
                dict["NoctaliaOnSecondaryBrush"] = ToAvaloniaBrush(palette.OnSecondary, 1.0f);
                dict["NoctaliaTertiaryBrush"] = ToAvaloniaBrush(palette.Tertiary, 1.0f);
                dict["NoctaliaOnTertiaryBrush"] = ToAvaloniaBrush(palette.OnTertiary, 1.0f);
                dict["NoctaliaErrorBrush"] = ToAvaloniaBrush(palette.Error, 1.0f);
                dict["NoctaliaOnErrorBrush"] = ToAvaloniaBrush(palette.OnError, 1.0f);

                // Background surfaces with dynamic alpha transparency
                dict["NoctaliaSurfaceBrush"] = ToAvaloniaBrush(palette.Surface, transparency.BackgroundOpacity);
                dict["NoctaliaSurfaceVariantBrush"] = ToAvaloniaBrush(palette.SurfaceVariant, transparency.SurfaceVariantOpacity);
                dict["NoctaliaCardBrush"] = ToAvaloniaBrush(palette.SurfaceVariant, transparency.CardOpacity);

                dict["NoctaliaOnSurfaceBrush"] = ToAvaloniaBrush(palette.OnSurface, 1.0f);
                dict["NoctaliaOnSurfaceVariantBrush"] = ToAvaloniaBrush(palette.OnSurfaceVariant, 1.0f);
                dict["NoctaliaOutlineBrush"] = ToAvaloniaBrush(palette.Outline, 0.85f);
                dict["NoctaliaShadowBrush"] = ToAvaloniaBrush(palette.Shadow, 0.40f);
                dict["NoctaliaHoverBrush"] = ToAvaloniaBrush(palette.Hover, 0.35f);
                dict["NoctaliaOnHoverBrush"] = ToAvaloniaBrush(palette.OnHover, 1.0f);
            }
        }

        private static IBrush ToAvaloniaBrush(NoctaliaColor color, float alphaMultiplier)
        {
            byte a = (byte)Math.Clamp(color.A * alphaMultiplier, 0, 255);
            return new SolidColorBrush(Color.FromArgb(a, color.R, color.G, color.B));
        }
    }
}
