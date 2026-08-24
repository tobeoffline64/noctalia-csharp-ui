using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Noctalia.UI.Controls
{
    public class NoctaliaCalendarView : TemplatedControl
    {
        public static readonly StyledProperty<DateTime> SelectedDateProperty =
            AvaloniaProperty.Register<NoctaliaCalendarView, DateTime>(nameof(SelectedDate), DateTime.Today);

        public DateTime SelectedDate
        {
            get => GetValue(SelectedDateProperty);
            set => SetValue(SelectedDateProperty, value);
        }

        public NoctaliaCalendarView()
        {
            SelectedDate = DateTime.Today;
        }
    }
}
