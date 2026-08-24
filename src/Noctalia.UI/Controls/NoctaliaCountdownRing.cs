using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Noctalia.UI.Controls
{
    public class NoctaliaCountdownRing : Control
    {
        public static readonly StyledProperty<float> ProgressProperty =
            AvaloniaProperty.Register<NoctaliaCountdownRing, float>(nameof(Progress), 0.75f);

        public float Progress
        {
            get => GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
        }

        static NoctaliaCountdownRing()
        {
            AffectsRender<NoctaliaCountdownRing>(ProgressProperty);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            double size = Math.Min(Bounds.Width, Bounds.Height);
            if (size <= 0) return;

            var primaryBrush = (IBrush)this.FindResource("NoctaliaPrimaryBrush")! ?? Brushes.Gold;
            var trackBrush = (IBrush)this.FindResource("NoctaliaOutlineBrush")! ?? Brushes.DarkSlateBlue;

            double stroke = 4;
            double radius = (size - stroke) / 2;
            Point center = new Point(size / 2, size / 2);

            // Draw track
            context.DrawEllipse(null, new Pen(trackBrush, stroke), center, radius, radius);

            // Draw progress arc approximation
            double angle = Progress * 360;
            var geom = new StreamGeometry();
            using (var ctx = geom.Open())
            {
                ctx.BeginFigure(new Point(center.X, center.Y - radius), false);
                ctx.ArcTo(new Point(center.X + radius * Math.Sin(angle * Math.PI / 180), center.Y - radius * Math.Cos(angle * Math.PI / 180)), new Size(radius, radius), 0, angle > 180, SweepDirection.Clockwise);
            }

            context.DrawGeometry(null, new Pen(primaryBrush, stroke), geom);
        }
    }
}
