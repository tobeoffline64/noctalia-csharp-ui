using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Noctalia.UI.Controls
{
    public class NoctaliaScrollBar : RangeBase
    {
        public static readonly StyledProperty<Orientation> OrientationProperty =
            AvaloniaProperty.Register<NoctaliaScrollBar, Orientation>(nameof(Orientation), Orientation.Vertical);

        public static readonly StyledProperty<double> ViewportSizeProperty =
            AvaloniaProperty.Register<NoctaliaScrollBar, double>(nameof(ViewportSize), 100.0);

        public Orientation Orientation
        {
            get => GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public double ViewportSize
        {
            get => GetValue(ViewportSizeProperty);
            set => SetValue(ViewportSizeProperty, value);
        }

        private Border? _track;
        private Border? _thumb;
        private bool _isDragging;
        private Point _dragStartPoint;
        private double _dragStartValue;

        static NoctaliaScrollBar()
        {
            AffectsMeasure<NoctaliaScrollBar>(OrientationProperty, ViewportSizeProperty);
            AffectsRender<NoctaliaScrollBar>(OrientationProperty, ViewportSizeProperty);
        }

        public NoctaliaScrollBar()
        {
            Minimum = 0;
            Maximum = 100;
            Value = 0;
        }

        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);
            _track = e.NameScope.Find<Border>("PART_Track");
            _thumb = e.NameScope.Find<Border>("PART_Thumb");

            if (_thumb != null)
            {
                _thumb.PointerPressed += OnThumbPointerPressed;
                _thumb.PointerMoved += OnThumbPointerMoved;
                _thumb.PointerReleased += OnThumbPointerReleased;
            }

            if (_track != null)
            {
                _track.PointerPressed += OnTrackPointerPressed;
            }
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            double delta = Orientation == Orientation.Vertical ? -e.Delta.Y : e.Delta.X;
            double step = (Maximum - Minimum) * 0.05;
            if (step < 10) step = 10;

            Value = Math.Clamp(Value + (delta * step), Minimum, Maximum);
            e.Handled = true;
        }

        private void OnTrackPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (_isDragging || _track == null) return;
            Point p = e.GetPosition(_track);
            double ratio = Orientation == Orientation.Vertical ? (p.Y / _track.Bounds.Height) : (p.X / _track.Bounds.Width);
            Value = Math.Clamp(Minimum + ratio * (Maximum - Minimum), Minimum, Maximum);
        }

        private void OnThumbPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                _isDragging = true;
                _dragStartPoint = e.GetPosition(this);
                _dragStartValue = Value;
                e.Pointer.Capture(_thumb);
                e.Handled = true;
            }
        }

        private void OnThumbPointerMoved(object? sender, PointerEventArgs e)
        {
            if (_isDragging && _track != null && _track.Bounds.Height > 0 && _track.Bounds.Width > 0)
            {
                Point current = e.GetPosition(this);
                double delta = Orientation == Orientation.Vertical
                    ? (current.Y - _dragStartPoint.Y)
                    : (current.X - _dragStartPoint.X);

                double trackLength = Orientation == Orientation.Vertical ? _track.Bounds.Height : _track.Bounds.Width;
                double valRange = Maximum - Minimum;
                if (trackLength > 0 && valRange > 0)
                {
                    double valDelta = (delta / trackLength) * valRange;
                    Value = Math.Clamp(_dragStartValue + valDelta, Minimum, Maximum);
                }
                e.Handled = true;
            }
        }

        private void OnThumbPointerReleased(object? sender, PointerCaptureLostEventArgs e)
        {
            _isDragging = false;
        }

        private void OnThumbPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            _isDragging = false;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }
}
