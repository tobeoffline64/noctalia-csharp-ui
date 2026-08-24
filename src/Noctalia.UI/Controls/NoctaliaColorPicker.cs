using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Noctalia.Core.Theme;

namespace Noctalia.UI.Controls
{
    public class NoctaliaColorPicker : UserControl
    {
        public static readonly StyledProperty<NoctaliaColor> SelectedColorProperty =
            AvaloniaProperty.Register<NoctaliaColorPicker, NoctaliaColor>(nameof(SelectedColor), NoctaliaColor.FromHex("#FFF59B"));

        public NoctaliaColor SelectedColor
        {
            get => GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }

        public NoctaliaColorPicker()
        {
            Content = new Border
            {
                Background = Brushes.DarkSlateBlue,
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(12),
                Child = new StackPanel
                {
                    Spacing = 8,
                    Children =
                    {
                        new TextBlock { Text = "COLOR PICKER", FontSize = 11, FontWeight = FontWeight.Bold },
                        new Grid
                        {
                            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
                            Children =
                            {
                                new Border { Width = 36, Height = 36, CornerRadius = new CornerRadius(6), Background = Brushes.Gold },
                                new TextBox { Text = "#FFF59B", Height = 36, Margin = new Thickness(8,0,0,0) }
                            }
                        }
                    }
                }
            };
        }
    }
}
