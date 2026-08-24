using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Noctalia.UI.Controls
{
    public class NoctaliaCard : ContentControl
    {
        public static readonly StyledProperty<string?> TitleProperty =
            AvaloniaProperty.Register<NoctaliaCard, string?>(nameof(Title));

        public static readonly StyledProperty<string?> SubtitleProperty =
            AvaloniaProperty.Register<NoctaliaCard, string?>(nameof(Subtitle));

        public static readonly StyledProperty<object?> HeaderContentProperty =
            AvaloniaProperty.Register<NoctaliaCard, object?>(nameof(HeaderContent));

        public static readonly StyledProperty<bool> IsHoverableProperty =
            AvaloniaProperty.Register<NoctaliaCard, bool>(nameof(IsHoverable), false);

        public string? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string? Subtitle
        {
            get => GetValue(SubtitleProperty);
            set => SetValue(SubtitleProperty, value);
        }

        public object? HeaderContent
        {
            get => GetValue(HeaderContentProperty);
            set => SetValue(HeaderContentProperty, value);
        }

        public bool IsHoverable
        {
            get => GetValue(IsHoverableProperty);
            set => SetValue(IsHoverableProperty, value);
        }

        public NoctaliaCard()
        {
            CornerRadius = new CornerRadius(9); // Noctalia radiusLg = 9px
            Padding = new Thickness(14);        // Noctalia cardPadding = 14px
        }
    }
}
