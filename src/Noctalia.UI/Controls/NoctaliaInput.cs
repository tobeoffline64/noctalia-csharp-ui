using Avalonia;
using Avalonia.Controls;

namespace Noctalia.UI.Controls
{
    public class NoctaliaInput : TextBox
    {
        public static readonly StyledProperty<string?> LeadIconProperty =
            AvaloniaProperty.Register<NoctaliaInput, string?>(nameof(LeadIcon), "🔍");

        public static readonly StyledProperty<string?> TrailIconProperty =
            AvaloniaProperty.Register<NoctaliaInput, string?>(nameof(TrailIcon));

        public string? LeadIcon
        {
            get => GetValue(LeadIconProperty);
            set => SetValue(LeadIconProperty, value);
        }

        public string? TrailIcon
        {
            get => GetValue(TrailIconProperty);
            set => SetValue(TrailIconProperty, value);
        }

        public NoctaliaInput()
        {
            Height = 38;
            CornerRadius = new CornerRadius(6);
        }
    }
}
