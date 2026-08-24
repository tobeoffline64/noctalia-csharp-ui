using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;

namespace Noctalia.UI.Controls
{
    public class NoctaliaSlider : RangeBase
    {
        public static readonly StyledProperty<Orientation> OrientationProperty =
            AvaloniaProperty.Register<NoctaliaSlider, Orientation>(nameof(Orientation), Orientation.Horizontal);

        public static readonly StyledProperty<string> ValueFormatProperty =
            AvaloniaProperty.Register<NoctaliaSlider, string>(nameof(ValueFormat), "{0:F0}%");

        public static readonly StyledProperty<string> IconTextProperty =
            AvaloniaProperty.Register<NoctaliaSlider, string>(nameof(IconText), string.Empty);

        public static readonly StyledProperty<string> MuteIconTextProperty =
            AvaloniaProperty.Register<NoctaliaSlider, string>(nameof(MuteIconText), "🔇");

        public static readonly StyledProperty<bool> IsMutedProperty =
            AvaloniaProperty.Register<NoctaliaSlider, bool>(nameof(IsMuted), false);

        public static readonly StyledProperty<double> TickFrequencyProperty =
            AvaloniaProperty.Register<NoctaliaSlider, double>(nameof(TickFrequency), 0.0);

        public static readonly StyledProperty<bool> IsSnapToTickEnabledProperty =
            AvaloniaProperty.Register<NoctaliaSlider, bool>(nameof(IsSnapToTickEnabled), false);

        public static readonly StyledProperty<bool> ShowValueTextProperty =
            AvaloniaProperty.Register<NoctaliaSlider, bool>(nameof(ShowValueText), true);

        public static readonly DirectProperty<NoctaliaSlider, string> FormattedValueProperty =
            AvaloniaProperty.RegisterDirect<NoctaliaSlider, string>(nameof(FormattedValue), o => o.FormattedValue);

        public static readonly DirectProperty<NoctaliaSlider, string> ActiveIconTextProperty =
            AvaloniaProperty.RegisterDirect<NoctaliaSlider, string>(nameof(ActiveIconText), o => o.ActiveIconText);

        public Orientation Orientation
        {
            get => GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public string ValueFormat
        {
            get => GetValue(ValueFormatProperty);
            set => SetValue(ValueFormatProperty, value);
        }

        public string IconText
        {
            get => GetValue(IconTextProperty);
            set => SetValue(IconTextProperty, value);
        }

        public string MuteIconText
        {
            get => GetValue(MuteIconTextProperty);
            set => SetValue(MuteIconTextProperty, value);
        }

        public bool IsMuted
        {
            get => GetValue(IsMutedProperty);
            set => SetValue(IsMutedProperty, value);
        }

        public double TickFrequency
        {
            get => GetValue(TickFrequencyProperty);
            set => SetValue(TickFrequencyProperty, value);
        }

        public bool IsSnapToTickEnabled
        {
            get => GetValue(IsSnapToTickEnabledProperty);
            set => SetValue(IsSnapToTickEnabledProperty, value);
        }

        public bool ShowValueText
        {
            get => GetValue(ShowValueTextProperty);
            set => SetValue(ShowValueTextProperty, value);
        }

        public string FormattedValue => string.Format(ValueFormat, Value);

        public string ActiveIconText => (IsMuted || Value <= Minimum) && !string.IsNullOrEmpty(MuteIconText)
            ? MuteIconText
            : IconText;

        private Border? _track;
        private Border? _thumb;
        private Border? _fill;
        private TextBlock? _iconBtn;
        private bool _isDragging;

        static NoctaliaSlider()
        {
            AffectsMeasure<NoctaliaSlider>(OrientationProperty);
            AffectsRender<NoctaliaSlider>(OrientationProperty, ValueProperty);
        }

        public NoctaliaSlider()
        {
            Minimum = 0;
            Maximum = 100;
            Value = 50;
        }

        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);
            _track = e.NameScope.Find<Border>("PART_Track");
            _thumb = e.NameScope.Find<Border>("PART_Thumb");
            _fill = e.NameScope.Find<Border>("PART_Fill");
            _iconBtn = e.NameScope.Find<TextBlock>("PART_IconText");

            if (_track != null)
            {
                _track.SizeChanged += (s, ev) => UpdateVisualState();
                _track.PointerPressed += OnTrackPointerPressed;
                _track.PointerMoved += OnTrackPointerMoved;
                _track.PointerReleased += OnTrackPointerReleased;
                _track.PointerCaptureLost += OnTrackPointerCaptureLost;
            }

            if (_thumb != null)
            {
                _thumb.SizeChanged += (s, ev) => UpdateVisualState();
                _thumb.PointerPressed += OnTrackPointerPressed;
                _thumb.PointerMoved += OnTrackPointerMoved;
                _thumb.PointerReleased += OnTrackPointerReleased;
                _thumb.PointerCaptureLost += OnTrackPointerCaptureLost;
            }

            if (_iconBtn != null)
            {
                _iconBtn.PointerPressed += OnIconPointerPressed;
            }

            UpdateVisualState();
        }

        private void OnIconPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            IsMuted = !IsMuted;
            e.Handled = true;
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == ValueProperty || change.Property == MinimumProperty || change.Property == MaximumProperty ||
                change.Property == IsMutedProperty || change.Property == IconTextProperty || change.Property == MuteIconTextProperty ||
                change.Property == OrientationProperty)
            {
                UpdateVisualState();
            }
        }

        private double ClampAndSnap(double val)
        {
            val = Math.Clamp(val, Minimum, Maximum);
            if (IsSnapToTickEnabled && TickFrequency > 0)
            {
                double steps = Math.Round((val - Minimum) / TickFrequency);
                val = Minimum + (steps * TickFrequency);
                val = Math.Clamp(val, Minimum, Maximum);
            }
            return val;
        }

        private void UpdateVisualState()
        {
            if (_track == null || Maximum <= Minimum) return;

            double ratio = (Value - Minimum) / (Maximum - Minimum);
            ratio = Math.Clamp(ratio, 0.0, 1.0);

            if (_fill != null)
            {
                if (Orientation == Orientation.Horizontal)
                {
                    _fill.Width = _track.Bounds.Width * ratio;
                }
                else
                {
                    _fill.Height = _track.Bounds.Height * ratio;
                }
            }

            if (_thumb != null)
            {
                if (Orientation == Orientation.Horizontal)
                {
                    double trackW = _track.Bounds.Width;
                    double thumbW = _thumb.Bounds.Width > 0 ? _thumb.Bounds.Width : 16;
                    double avail = Math.Max(0, trackW - thumbW);
                    Canvas.SetLeft(_thumb, ratio * avail);
                }
                else
                {
                    double trackH = _track.Bounds.Height;
                    double thumbH = _thumb.Bounds.Height > 0 ? _thumb.Bounds.Height : 16;
                    double avail = Math.Max(0, trackH - thumbH);
                    Canvas.SetTop(_thumb, (1.0 - ratio) * avail);
                }
            }

            RaisePropertyChanged(FormattedValueProperty, string.Empty, FormattedValue);
            RaisePropertyChanged(ActiveIconTextProperty, string.Empty, ActiveIconText);
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            double delta = Orientation == Orientation.Horizontal ? e.Delta.Y : -e.Delta.Y;
            double step = IsSnapToTickEnabled && TickFrequency > 0 ? TickFrequency : (Maximum - Minimum) * 0.02;
            if (step < 1) step = 1;

            Value = ClampAndSnap(Value + (delta * step));
            e.Handled = true;
        }

        private void OnTrackPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && _track != null)
            {
                _isDragging = true;
                e.Pointer.Capture(_track);
                UpdateValueFromPointer(e.GetPosition(_track));
                e.Handled = true;
            }
        }

        private void OnTrackPointerMoved(object? sender, PointerEventArgs e)
        {
            if (_isDragging && _track != null)
            {
                UpdateValueFromPointer(e.GetPosition(_track));
                e.Handled = true;
            }
        }

        private void OnTrackPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                e.Pointer.Capture(null);
                e.Handled = true;
            }
        }

        private void OnTrackPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
        {
            _isDragging = false;
        }

        private void UpdateValueFromPointer(Point p)
        {
            if (_track == null || _track.Bounds.Width <= 0 || _track.Bounds.Height <= 0) return;

            double ratio;
            if (Orientation == Orientation.Horizontal)
            {
                ratio = p.X / _track.Bounds.Width;
            }
            else
            {
                ratio = 1.0 - (p.Y / _track.Bounds.Height);
            }

            Value = ClampAndSnap(Minimum + ratio * (Maximum - Minimum));
        }
    }
}
