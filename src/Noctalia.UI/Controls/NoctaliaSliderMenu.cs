using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Noctalia.UI.Controls
{
    public class NoctaliaSliderMenu : TemplatedControl
    {
        public static readonly StyledProperty<string> TitleProperty =
            AvaloniaProperty.Register<NoctaliaSliderMenu, string>(nameof(Title), "QUICK SETTINGS & SLIDERS");

        public static readonly StyledProperty<double> VolumeProperty =
            AvaloniaProperty.Register<NoctaliaSliderMenu, double>(nameof(Volume), 75.0);

        public static readonly StyledProperty<double> BrightnessProperty =
            AvaloniaProperty.Register<NoctaliaSliderMenu, double>(nameof(Brightness), 60.0);

        public static readonly StyledProperty<double> MicLevelProperty =
            AvaloniaProperty.Register<NoctaliaSliderMenu, double>(nameof(MicLevel), 80.0);

        public static readonly StyledProperty<double> ScaleProperty =
            AvaloniaProperty.Register<NoctaliaSliderMenu, double>(nameof(Scale), 100.0);

        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public double Volume
        {
            get => GetValue(VolumeProperty);
            set => SetValue(VolumeProperty, value);
        }

        public double Brightness
        {
            get => GetValue(BrightnessProperty);
            set => SetValue(BrightnessProperty, value);
        }

        public double MicLevel
        {
            get => GetValue(MicLevelProperty);
            set => SetValue(MicLevelProperty, value);
        }

        public double Scale
        {
            get => GetValue(ScaleProperty);
            set => SetValue(ScaleProperty, value);
        }
    }
}
