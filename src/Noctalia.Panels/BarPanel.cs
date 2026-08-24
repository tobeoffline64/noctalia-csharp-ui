using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Noctalia.UI.Controls;
using Noctalia.Wayland;

namespace Noctalia.Panels
{
    public class BarPanel : NoctaliaLayerShellWindow
    {
        public BarPanel()
        {
            Layer = LayerShellLayer.Top;
            Anchor = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right;
            ExclusiveZone = 34;
            Height = 34;

            var leftSection = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing = 6,
                Children =
                {
                    new NoctaliaButton { Variant = NoctaliaButtonVariant.Primary, Size = NoctaliaControlSize.Small, Content = "Workspace 1" },
                    new NoctaliaButton { Variant = NoctaliaButtonVariant.Ghost, Size = NoctaliaControlSize.Small, Content = "2" },
                    new NoctaliaButton { Variant = NoctaliaButtonVariant.Ghost, Size = NoctaliaControlSize.Small, Content = "3" },
                }
            };

            var rightSection = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing = 8,
                Children =
                {
                    new TextBlock { Text = "📶 84%", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 12 },
                    new TextBlock { Text = "🔊 80%", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 12 },
                    new TextBlock { Text = "🔋 92%", VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 12 },
                    new TextBlock { Text = "20:49 PM", FontWeight = FontWeight.Bold, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 12 },
                }
            };

            Content = new Border
            {
                Background = Brushes.DarkSlateBlue,
                BorderBrush = Brushes.Navy,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(12, 0),
                Child = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"),
                    Children =
                    {
                        leftSection,
                        new TextBlock { Text = "Terminal — bash", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, FontSize = 12, FontWeight = FontWeight.SemiBold, [Grid.ColumnProperty] = 1 },
                        rightSection
                    }
                }
            };
        }
    }
}
