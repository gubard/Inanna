using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Gaia.Helpers;
using Gaia.Models;

namespace Inanna.Ui;

public sealed partial class ValidationErrorsView : UserControl
{
    public ValidationErrorsView()
    {
        InitializeComponent();
    }

    private void CopyButtonOnClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        if (topLevel is null)
        {
            return;
        }

        var clipboard = topLevel.Clipboard;

        if (clipboard is null)
        {
            return;
        }

        Dispatcher.Post(
            () =>
                clipboard
                    .SetTextAsync(
                        ValidationErrorsItemsControl
                            .Items.OfType<SelectableTextBlock>()
                            .Select(x => x.Text)
                            .WhereNotNull()
                            .JoinString(Environment.NewLine)
                    )
                    .GetAwaiter()
                    .GetResult(),
            DispatcherPriority.Background
        );
    }
}
