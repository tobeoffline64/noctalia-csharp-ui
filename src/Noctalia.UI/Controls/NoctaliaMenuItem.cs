using Avalonia;
using Avalonia.Controls;

namespace Noctalia.UI.Controls
{
    public class NoctaliaMenuItem : MenuItem
    {
        public static readonly StyledProperty<string?> ShortcutTextProperty =
            AvaloniaProperty.Register<NoctaliaMenuItem, string?>(nameof(ShortcutText));

        public static readonly StyledProperty<string?> IconTextProperty =
            AvaloniaProperty.Register<NoctaliaMenuItem, string?>(nameof(IconText));

        public string? ShortcutText
        {
            get => GetValue(ShortcutTextProperty);
            set => SetValue(ShortcutTextProperty, value);
        }

        public string? IconText
        {
            get => GetValue(IconTextProperty);
            set => SetValue(IconTextProperty, value);
        }
    }
}
