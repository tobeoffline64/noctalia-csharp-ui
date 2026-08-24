using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Noctalia.UI.Controls
{
    public class NoctaliaGraph : Control
    {
        public static readonly StyledProperty<IReadOnlyList<float>?> ValuesProperty =
            AvaloniaProperty.Register<NoctaliaGraph, IReadOnlyList<float>?>(nameof(Values));

        public static readonly StyledProperty<IBrush?> LineBrushProperty =
            AvaloniaProperty.Register<NoctaliaGraph, IBrush?>(nameof(LineBrush));

        public static readonly StyledProperty<IBrush?> FillBrushProperty =
            AvaloniaProperty.Register<NoctaliaGraph, IBrush?>(nameof(FillBrush));

        public static readonly StyledProperty<float> MaxValueProperty =
            AvaloniaProperty.Register<NoctaliaGraph, float>(nameof(MaxValue), 100.0f);

        public IReadOnlyList<float>? Values
        {
            get => GetValue(ValuesProperty);
            set => SetValue(ValuesProperty, value);
        }

        public IBrush? LineBrush
        {
            get => GetValue(LineBrushProperty);
            set => SetValue(LineBrushProperty, value);
        }

        public IBrush? FillBrush
        {
            get => GetValue(FillBrushProperty);
            set => SetValue(FillBrushProperty, value);
        }

        public float MaxValue
        {
            get => GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        static NoctaliaGraph()
        {
            AffectsRender<NoctaliaGraph>(ValuesProperty, LineBrushProperty, FillBrushProperty, MaxValueProperty);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            var bounds = Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            var values = Values;
            if (values == null || values.Count < 2)
                return;

            float max = MaxValue <= 0 ? 100.0f : MaxValue;
            double width = bounds.Width;
            double height = bounds.Height;
            double stepX = width / (values.Count - 1);

            var points = new Point[values.Count];
            for (int i = 0; i < values.Count; i++)
            {
                float val = Math.Clamp(values[i], 0f, max);
                double x = i * stepX;
                double y = height - (val / max * (height - 4)) - 2;
                points[i] = new Point(x, y);
            }

            var lineBrush = LineBrush ?? (IBrush)this.FindResource("NoctaliaPrimaryBrush")! ?? Brushes.Gold;
            var fillBrush = FillBrush ?? (IBrush)this.FindResource("NoctaliaSurfaceVariantBrush")! ?? Brushes.DarkSlateBlue;

            // Render Area Fill
            var fillGeometry = new StreamGeometry();
            using (var ctx = fillGeometry.Open())
            {
                ctx.BeginFigure(new Point(0, height), true);
                foreach (var p in points)
                {
                    ctx.LineTo(p);
                }
                ctx.LineTo(new Point(width, height));
                ctx.EndFigure(true);
            }

            context.DrawGeometry(fillBrush, null, fillGeometry);

            // Render Smooth Line
            var lineGeometry = new StreamGeometry();
            using (var ctx = lineGeometry.Open())
            {
                ctx.BeginFigure(points[0], false);
                for (int i = 1; i < points.Length; i++)
                {
                    ctx.LineTo(points[i]);
                }
                ctx.EndFigure(false);
            }

            context.DrawGeometry(null, new Pen(lineBrush, 2.0), lineGeometry);
        }
    }
}
