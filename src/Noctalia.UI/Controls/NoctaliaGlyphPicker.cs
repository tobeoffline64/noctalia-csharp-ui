using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Noctalia.UI.Controls
{
    public class NoctaliaGlyphPicker : UserControl
    {
        public static readonly StyledProperty<string?> SelectedGlyphProperty =
            AvaloniaProperty.Register<NoctaliaGlyphPicker, string?>(nameof(SelectedGlyph), "🚀");

        public string? SelectedGlyph
        {
            get => GetValue(SelectedGlyphProperty);
            set => SetValue(SelectedGlyphProperty, value);
        }

        public NoctaliaGlyphPicker()
        {
            var grid = new UniformGrid { Columns = 6 };
            string[] glyphs = new[] { "🚀", "🎨", "⚙️", "🔔", "📶", "🎧", "⚡", "🌙", "☕", "🎵", "💻", "📁" };

            foreach (var g in glyphs)
            {
                grid.Children.Add(new NoctaliaButton
                {
                    Variant = NoctaliaButtonVariant.Ghost,
                    Size = NoctaliaControlSize.Small,
                    Content = g,
                    Margin = new Thickness(2)
                });
            }

            Content = new Border
            {
                Background = Brushes.DarkSlateBlue,
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(10),
                Child = grid
            };
        }
    }
}
