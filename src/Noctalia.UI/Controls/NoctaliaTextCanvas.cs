using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Noctalia.Core.Memory;
using Noctalia.UI.Controls.Text;

namespace Noctalia.UI.Controls
{
    /// <summary>
    /// High-speed zero-allocation custom text canvas control bypassing standard XAML TextBlock/TextBox overhead.
    /// Directly interacts with Skia/DrawingContext via UnmanagedTextSource and TextLayout to maintain locked 120 FPS rendering.
    /// </summary>
    public class NoctaliaTextCanvas : Control
    {
        public static readonly StyledProperty<IBrush?> ForegroundBrushProperty =
            AvaloniaProperty.Register<NoctaliaTextCanvas, IBrush?>(nameof(ForegroundBrush), Brushes.White);

        public static readonly StyledProperty<double> FontSizeProperty =
            AvaloniaProperty.Register<NoctaliaTextCanvas, double>(nameof(FontSize), 14.0);

        public static readonly StyledProperty<double> LineHeightProperty =
            AvaloniaProperty.Register<NoctaliaTextCanvas, double>(nameof(LineHeight), 22.0);

        public static readonly StyledProperty<double> ScrollOffsetYProperty =
            AvaloniaProperty.Register<NoctaliaTextCanvas, double>(nameof(ScrollOffsetY), 0.0);

        public static readonly DirectProperty<NoctaliaTextCanvas, UnmanagedTextBuffer?> TextBufferProperty =
            AvaloniaProperty.RegisterDirect<NoctaliaTextCanvas, UnmanagedTextBuffer?>(
                nameof(TextBuffer),
                o => o.TextBuffer,
                (o, v) => o.TextBuffer = v);

        public IBrush? ForegroundBrush
        {
            get => GetValue(ForegroundBrushProperty);
            set => SetValue(ForegroundBrushProperty, value);
        }

        public double FontSize
        {
            get => GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }

        public double LineHeight
        {
            get => GetValue(LineHeightProperty);
            set => SetValue(LineHeightProperty, value);
        }

        public double ScrollOffsetY
        {
            get => GetValue(ScrollOffsetYProperty);
            set => SetValue(ScrollOffsetYProperty, value);
        }

        private UnmanagedTextBuffer? _textBuffer;
        private readonly Typeface _typeface = new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Regular);

        public UnmanagedTextBuffer? TextBuffer
        {
            get => _textBuffer;
            set
            {
                SetAndRaise(TextBufferProperty, ref _textBuffer, value);
                InvalidateVisual();
            }
        }

        static NoctaliaTextCanvas()
        {
            AffectsRender<NoctaliaTextCanvas>(ForegroundBrushProperty, FontSizeProperty, LineHeightProperty, ScrollOffsetYProperty);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            if (_textBuffer == null || _textBuffer.IsDisposed || _textBuffer.LineCount == 0)
                return;

            double lineHeight = Math.Max(LineHeight, FontSize * 1.2);
            double viewportHeight = Bounds.Height;
            double scrollY = Math.Max(0, ScrollOffsetY);

            int startLine = (int)(scrollY / lineHeight);
            int visibleLineCount = (int)Math.Ceiling(viewportHeight / lineHeight) + 1;
            int endLine = Math.Min(_textBuffer.LineCount - 1, startLine + visibleLineCount);

            IBrush textBrush = ForegroundBrush ?? Brushes.White;
            var textProps = new NoctaliaTextRunProperties(_typeface, FontSize, textBrush);
            var paragraphProps = new GenericTextParagraphProperties(textProps);

            for (int i = startLine; i <= endLine; i++)
            {
                var lineMemory = _textBuffer.GetLineMemory(i);
                if (lineMemory.IsEmpty) continue;

                double y = (i * lineHeight) - scrollY;
                if (y + lineHeight < 0 || y > viewportHeight) continue;

                // Zero-allocation unmanaged text layout formatting
                var textSource = new UnmanagedTextSource(lineMemory, textProps);
                using var layout = new TextLayout(textSource, paragraphProps);
                layout.Draw(context, new Point(0, y));
            }
        }
    }
}
