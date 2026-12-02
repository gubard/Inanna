using Avalonia.Controls;
using Avalonia.Input;

namespace Inanna.Controls;

public sealed class ICalendarDatePicker : CalendarDatePicker
{
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) { }
}

public sealed class IComboBox : ComboBox
{
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) { }
}
