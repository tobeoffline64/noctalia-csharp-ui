using Avalonia;
using Avalonia.Controls;

namespace Noctalia.UI.Controls
{
    public class NoctaliaTabControl : TabControl
    {
        public NoctaliaTabControl()
        {
            TabStripPlacement = Dock.Top;
        }
    }

    public class NoctaliaTabItem : TabItem
    {
        public static readonly StyledProperty<string?> IconTextProperty =
            AvaloniaProperty.Register<NoctaliaTabItem, string?>(nameof(IconText));

        public string? IconText
        {
            get => GetValue(IconTextProperty);
            set => SetValue(IconTextProperty, value);
        }
    }
}
