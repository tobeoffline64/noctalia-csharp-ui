using Avalonia;
using Avalonia.Controls.Primitives;

namespace Noctalia.UI.Controls
{
    public class NoctaliaToggle : ToggleButton
    {
        public static readonly StyledProperty<NoctaliaControlSize> SizeProperty =
            AvaloniaProperty.Register<NoctaliaToggle, NoctaliaControlSize>(nameof(Size), NoctaliaControlSize.Medium);

        public static readonly StyledProperty<double> ThumbOffsetProperty =
            AvaloniaProperty.Register<NoctaliaToggle, double>(nameof(ThumbOffset), 3.0);

        public NoctaliaControlSize Size
        {
            get => GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public double ThumbOffset
        {
            get => GetValue(ThumbOffsetProperty);
            private set => SetValue(ThumbOffsetProperty, value);
        }

        public double ThumbSize => Size switch
        {
            NoctaliaControlSize.Small => 14,
            NoctaliaControlSize.Medium => 18,
            NoctaliaControlSize.Large => 22,
            _ => 18
        };

        public double Inset => Size switch
        {
            NoctaliaControlSize.Small => 2,
            NoctaliaControlSize.Medium => 3,
            NoctaliaControlSize.Large => 4,
            _ => 3
        };

        public double Travel => Size switch
        {
            NoctaliaControlSize.Small => 12,
            NoctaliaControlSize.Medium => 16,
            NoctaliaControlSize.Large => 20,
            _ => 16
        };

        public double TrackWidth => ThumbSize + Inset * 2 + Travel;
        public double TrackHeight => ThumbSize + Inset * 2;

        public double UncheckedOffset => Inset;
        public double CheckedOffset => Inset + Travel;

        static NoctaliaToggle()
        {
            AffectsRender<NoctaliaToggle>(SizeProperty, ThumbOffsetProperty);
            AffectsMeasure<NoctaliaToggle>(SizeProperty);

            IsCheckedProperty.Changed.AddClassHandler<NoctaliaToggle>((x, e) => x.OnIsCheckedChanged());
            SizeProperty.Changed.AddClassHandler<NoctaliaToggle>((x, e) => x.UpdateThumbOffset());
        }

        public NoctaliaToggle()
        {
            UpdateThumbOffset();

            try
            {
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
            }
            catch
            {
                // Headless test runner fallback
            }
        }

        private void OnIsCheckedChanged()
        {
            UpdateThumbOffset();
        }

        private void UpdateThumbOffset()
        {
            ThumbOffset = IsChecked == true ? CheckedOffset : UncheckedOffset;
        }
    }
}
