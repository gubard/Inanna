using Avalonia.Collections;
using Gaia.Models;
using Inanna.Models;

namespace Inanna.Ui;

public sealed class ValidationErrorsViewModel : ViewModelBase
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
