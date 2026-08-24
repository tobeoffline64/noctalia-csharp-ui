using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Noctalia.UI.Controls
{
    public enum NoctaliaButtonVariant
    {
        Primary,
        Secondary,
        Ghost,
        Danger,
        Icon
    }

    public enum NoctaliaControlSize
    {
        Small,
        Medium,
        Large
    }

    public class NoctaliaButton : Button
    {
        public static readonly StyledProperty<NoctaliaButtonVariant> VariantProperty =
            AvaloniaProperty.Register<NoctaliaButton, NoctaliaButtonVariant>(nameof(Variant), NoctaliaButtonVariant.Primary);

        public static readonly StyledProperty<NoctaliaControlSize> SizeProperty =
            AvaloniaProperty.Register<NoctaliaButton, NoctaliaControlSize>(nameof(Size), NoctaliaControlSize.Medium);

        public static readonly StyledProperty<string?> IconTextProperty =
            AvaloniaProperty.Register<NoctaliaButton, string?>(nameof(IconText));

        public NoctaliaButtonVariant Variant
        {
            get => GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public NoctaliaControlSize Size
        {
            get => GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public string? IconText
        {
            get => GetValue(IconTextProperty);
            set => SetValue(IconTextProperty, value);
        }

        static NoctaliaButton()
        {
            AffectsRender<NoctaliaButton>(VariantProperty, SizeProperty, IconTextProperty);
            AffectsMeasure<NoctaliaButton>(SizeProperty);
        }

        public NoctaliaButton()
        {
            ApplyStyleDefaults();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == VariantProperty || change.Property == SizeProperty)
            {
                ApplyStyleDefaults();
            }
        }

        private void ApplyStyleDefaults()
        {
            CornerRadius = Size switch
            {
                NoctaliaControlSize.Small => new CornerRadius(4),
                NoctaliaControlSize.Medium => new CornerRadius(6),
                NoctaliaControlSize.Large => new CornerRadius(9),
                _ => new CornerRadius(6)
            };

            Height = Size switch
            {
                NoctaliaControlSize.Small => 32,
                NoctaliaControlSize.Medium => 38,
                NoctaliaControlSize.Large => 44,
                _ => 38
            };

            Padding = Size switch
            {
                NoctaliaControlSize.Small => new Thickness(10, 4),
                NoctaliaControlSize.Medium => new Thickness(16, 6),
                NoctaliaControlSize.Large => new Thickness(20, 8),
                _ => new Thickness(16, 6)
            };

            FontSize = Size switch
            {
                NoctaliaControlSize.Small => 12,
                NoctaliaControlSize.Medium => 14,
                NoctaliaControlSize.Large => 16,
                _ => 14
            };

            FontWeight = FontWeight.SemiBold;

            try
            {
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
            }
            catch
            {
                // Fallback for headless test runner
            }
        }
    }
}
