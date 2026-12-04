using CommunityToolkit.Mvvm.ComponentModel;

namespace Inanna.Models;

public partial class IsSelectedNotify<T> : ObservableObject
{
    public IsSelectedNotify(T value)
    {
        Value = value;
    }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial T Value { get; set; }
}
