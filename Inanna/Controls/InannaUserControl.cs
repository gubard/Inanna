using Avalonia.Controls;
using Inanna.Models;

namespace Inanna.Controls;

public abstract class InannaUserControl<TViewModel> : UserControl
    where TViewModel : ViewModelBase
{
    public TViewModel ViewModel =>
        DataContext as TViewModel
        ?? throw new InvalidCastException($"DataContext is not of type {typeof(TViewModel)}");
}
