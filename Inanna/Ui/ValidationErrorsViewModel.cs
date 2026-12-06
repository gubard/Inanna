using Avalonia.Collections;
using CommunityToolkit.Mvvm.Input;
using Gaia.Helpers;
using Gaia.Models;
using Inanna.Models;
using Inanna.Services;

namespace Inanna.Ui;

public sealed partial class ValidationErrorsViewModel : ViewModelBase
{
    public ValidationErrorsViewModel(
        ViewModelServices services,
        params Span<ValidationError> validationErrors
    )
        : base(services)
    {
        _validationErrors = new(validationErrors.ToArray());
    }

    public IEnumerable<ValidationError> ValidationErrors => _validationErrors;

    private readonly AvaloniaList<ValidationError> _validationErrors;
}
