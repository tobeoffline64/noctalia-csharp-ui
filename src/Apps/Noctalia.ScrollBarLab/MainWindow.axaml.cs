using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Noctalia.Core.Theme;
using Noctalia.UI.Controls;

namespace Noctalia.ScrollBarLab
{
    public partial class MainWindow : NoctaliaWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            PopulateVerticalCards();
        }

        private void PopulateVerticalCards()
        {
            VerticalCardContainer.Children.Clear();
            for (int i = 1; i <= 50; i++)
            {
                var card = new NoctaliaCard
                {
                    Title = $"Card #{i:D2}: Debug Item",
                    Subtitle = $"Scrollbar & Slider Debug Scenario (Height = 64px)",
                    Height = 64
                };

                var content = new TextBlock
                {
                    Text = $"Item {i} content payload. Scroll down to inspect cards all the way to Card #50.",
                    FontSize = 12,
                    Foreground = (IBrush)this.FindResource("NoctaliaOnSurfaceVariantBrush")!
                };
                card.Content = content;

                VerticalCardContainer.Children.Add(card);
            }
        }

        private void OnMainVerticalScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (OffsetYText != null) OffsetYText.Text = $"Vertical Offset: {MainVerticalScrollViewer.Offset.Y:F1} px";
            if (OffsetXText != null) OffsetXText.Text = $"Horizontal Offset: {MainVerticalScrollViewer.Offset.X:F1} px";
            if (ExtentText != null) ExtentText.Text = $"Total Extent: {MainVerticalScrollViewer.Extent.Height:F0} px (Viewport: {MainVerticalScrollViewer.Viewport.Height:F0} px)";
        }

        private void OnCustomScrollBarValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (CustomScrollProgress != null) CustomScrollProgress.Value = e.NewValue;
            if (CustomScrollValText != null) CustomScrollValText.Text = $"Value: {e.NewValue:F1}%";
        }

        private void OnVertSliderValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (VertSliderValText != null) VertSliderValText.Text = $"Vertical Slider: {e.NewValue:F1}%";
            if (VertSliderValSubText != null) VertSliderValSubText.Text = $"Value: {e.NewValue:F1}%";
        }

        private void OnMasterVolumeChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (VolumeValText != null && MasterVolumeSlider != null)
            {
                string state = MasterVolumeSlider.IsMuted ? "MUTED" : "Active";
                VolumeValText.Text = $"Master Volume: {e.NewValue:F0}% ({state})";
            }
        }

        private void OnBrightnessChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (BrightnessValText != null) BrightnessValText.Text = $"Brightness: {e.NewValue:F0}%";
        }

        private void OnTickSnapChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (TickSnapValText != null) TickSnapValText.Text = $"Tick Snap Zoom: {e.NewValue:F0}%";
        }

        private void OnCpuCapChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (CpuCapValText != null) CpuCapValText.Text = $"CPU Cap: {e.NewValue:F1} GHz";
        }

        // Programmatic Debug Triggers
        private void OnSetVolMaxClicked(object? sender, RoutedEventArgs e)
        {
            if (MasterVolumeSlider != null)
            {
                MasterVolumeSlider.IsMuted = false;
                MasterVolumeSlider.Value = 100;
            }
        }

        private void OnMuteVolClicked(object? sender, RoutedEventArgs e)
        {
            if (MasterVolumeSlider != null)
            {
                MasterVolumeSlider.IsMuted = !MasterVolumeSlider.IsMuted;
            }
        }

        private void OnSetCpuMaxClicked(object? sender, RoutedEventArgs e)
        {
            if (CpuCapSlider != null) CpuCapSlider.Value = 5.0;
        }

        private void OnSetZoomClicked(object? sender, RoutedEventArgs e)
        {
            if (TickSnapSlider != null) TickSnapSlider.Value = 150;
        }

        // Transparency & Glass Blur Engine Handlers
        private void OnTransparencyOpaqueClicked(object? sender, RoutedEventArgs e)
        {
            NoctaliaThemeManager.Instance.TransparencyConfig = NoctaliaTransparencyConfig.Opaque;
        }

        private void OnTransparency85Clicked(object? sender, RoutedEventArgs e)
        {
            NoctaliaThemeManager.Instance.TransparencyConfig = NoctaliaTransparencyConfig.TransparentDefault;
        }

        private void OnTransparency65Clicked(object? sender, RoutedEventArgs e)
        {
            NoctaliaThemeManager.Instance.TransparencyConfig = NoctaliaTransparencyConfig.AcrylicBlurDefault;
        }

        private void OnTransparency50Clicked(object? sender, RoutedEventArgs e)
        {
            NoctaliaThemeManager.Instance.TransparencyConfig = new NoctaliaTransparencyConfig
            {
                Mode = NoctaliaTransparencyMode.AcrylicBlur,
                BackgroundOpacity = 0.50f,
                SurfaceVariantOpacity = 0.60f,
                CardOpacity = 0.55f
            };
        }

        private void OnBackgroundOpacitySliderChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            float opacity = (float)(e.NewValue / 100.0);
            NoctaliaThemeManager.Instance.TransparencyConfig = new NoctaliaTransparencyConfig
            {
                Mode = opacity < 0.95f ? NoctaliaTransparencyMode.Transparent : NoctaliaTransparencyMode.Opaque,
                BackgroundOpacity = opacity,
                SurfaceVariantOpacity = Math.Min(1.0f, opacity + 0.05f),
                CardOpacity = Math.Min(1.0f, opacity + 0.02f)
            };
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
