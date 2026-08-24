using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Noctalia.Core.Theme;

namespace Noctalia.UI.Controls
{
    public class NoctaliaWindow : Window
    {
        public static readonly StyledProperty<string?> TitleTextProperty =
            AvaloniaProperty.Register<NoctaliaWindow, string?>(nameof(TitleText), "Noctalia App");

        public static readonly StyledProperty<string?> SubtitleTextProperty =
            AvaloniaProperty.Register<NoctaliaWindow, string?>(nameof(SubtitleText));

        public static readonly StyledProperty<object?> HeaderExtraContentProperty =
            AvaloniaProperty.Register<NoctaliaWindow, object?>(nameof(HeaderExtraContent));

        public string? TitleText
        {
            get => GetValue(TitleTextProperty);
            set => SetValue(TitleTextProperty, value);
        }

        public string? SubtitleText
        {
            get => GetValue(SubtitleTextProperty);
            set => SetValue(SubtitleTextProperty, value);
        }

        public object? HeaderExtraContent
        {
            get => GetValue(HeaderExtraContentProperty);
            set => SetValue(HeaderExtraContentProperty, value);
        }

        private const int ResizeMargin = 8;

        public NoctaliaWindow()
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            SystemDecorations = SystemDecorations.None; // Frameless native Noctalia style
            CornerRadius = new CornerRadius(12);       // Noctalia radiusXl
            Background = Brushes.Transparent;
            CanResize = true;
            Width = 1180;
            Height = 760;
            MinWidth = 800;
            MinHeight = 500;

            TransparencyLevelHint = new[]
            {
                WindowTransparencyLevel.AcrylicBlur,
                WindowTransparencyLevel.Blur,
                WindowTransparencyLevel.Transparent,
                WindowTransparencyLevel.None
            };

            NoctaliaThemeManager.Instance.TransparencyConfigChanged += OnTransparencyConfigChanged;
        }

        private void OnTransparencyConfigChanged(object? sender, Noctalia.Core.Theme.NoctaliaTransparencyConfig config)
        {
            Background = Brushes.Transparent;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (WindowState == WindowState.Maximized) return;

            var point = e.GetPosition(this);
            var edge = GetWindowEdgeAtPoint(point);

            try
            {
                Cursor = edge switch
                {
                    WindowEdge.North => new Cursor(StandardCursorType.TopSide),
                    WindowEdge.South => new Cursor(StandardCursorType.BottomSide),
                    WindowEdge.West => new Cursor(StandardCursorType.LeftSide),
                    WindowEdge.East => new Cursor(StandardCursorType.RightSide),
                    WindowEdge.NorthWest => new Cursor(StandardCursorType.TopLeftCorner),
                    WindowEdge.SouthEast => new Cursor(StandardCursorType.BottomRightCorner),
                    WindowEdge.NorthEast => new Cursor(StandardCursorType.TopRightCorner),
                    WindowEdge.SouthWest => new Cursor(StandardCursorType.BottomLeftCorner),
                    _ => new Cursor(StandardCursorType.Arrow)
                };
            }
            catch
            {
                // Headless test runner fallback
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;

            var point = e.GetPosition(this);

            if (WindowState != WindowState.Maximized)
            {
                var edge = GetWindowEdgeAtPoint(point);
                if (edge.HasValue)
                {
                    BeginResizeDrag(edge.Value, e);
                    e.Handled = true;
                    return;
                }
            }

            // Titlebar dragging area (Top 44px, excluding edges)
            if (point.Y <= 44 && point.X > ResizeMargin && point.X < Bounds.Width - ResizeMargin)
            {
                BeginMoveDrag(e);
            }
        }

        private WindowEdge? GetWindowEdgeAtPoint(Point pt)
        {
            double w = Bounds.Width;
            double h = Bounds.Height;

            bool top = pt.Y <= ResizeMargin;
            bool bottom = pt.Y >= h - ResizeMargin;
            bool left = pt.X <= ResizeMargin;
            bool right = pt.X >= w - ResizeMargin;

            if (top && left) return WindowEdge.NorthWest;
            if (top && right) return WindowEdge.NorthEast;
            if (bottom && left) return WindowEdge.SouthWest;
            if (bottom && right) return WindowEdge.SouthEast;
            if (top) return WindowEdge.North;
            if (bottom) return WindowEdge.South;
            if (left) return WindowEdge.West;
            if (right) return WindowEdge.East;

            return null;
        }
    }
}
