using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using Gaia.Helpers;
using Gaia.Models;

namespace Inanna.Models;

public interface IPropertyValidator : INotifyDataErrorInfo
{
    ConfiguredValueTaskAwaitable StartExecuteAsync(CancellationToken ct);
    IEnumerable<ValidationError> Errors { get; }
}

public abstract class PropertyValidator : ObservableObject, IPropertyValidator
{
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public bool HasErrors => Errors.Any();

    public IEnumerable<ValidationError> Errors =>
        _errors
            .ConcatAsMemory(_propertiesErrors.Values.SelectManyAsMemory())
            .ConcatAsMemory(_assignedPropertyValidators.SelectMany(x => x.Errors))
            .ToArray();

    public ConfiguredValueTaskAwaitable StartExecuteAsync(CancellationToken ct)
    {
        return StartExecuteCore(ct).ConfigureAwait(false);
    }

    public IEnumerable GetErrors(string? propertyName)
    {
        try
        {
            if (_isAnyExecute is false || propertyName is null)
            {
                return Enumerable.Empty<ValidationError>();
            }

            if (!_propertiesErrorsBuilder.TryGetValue(propertyName, out var validation))
            {
                return Enumerable.Empty<ValidationError>();
            }

            var errors = validation.Invoke();
            var array = errors.ToArray();
            _propertiesErrors[propertyName] = errors;

            return array;
        }
        finally
        {
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(Errors));
        }
    }

    protected IEnumerable<IPropertyValidator> AssignedPropertyValidators =>
        _assignedPropertyValidators;

    protected T AddAssignedPropertyValidator<T>(T assignedPropertyValidator)
        where T : IPropertyValidator
    {
        _assignedPropertyValidators.Add(assignedPropertyValidator);

        return assignedPropertyValidator;
    }

    protected void AddAssignedPropertyValidators<T>(T[] assignedPropertyValidators)
        where T : IPropertyValidator
    {
        _assignedPropertyValidators.AddRange(
            assignedPropertyValidators.OfType<IPropertyValidator>()
        );
    }

    protected void RemoveAssignedPropertyValidator(IPropertyValidator assignedPropertyValidator)
    {
        _assignedPropertyValidators.Remove(assignedPropertyValidator);
    }

    protected void SetValidation(string propertyName, Func<Memory<ValidationError>> validation)
    {
        _propertiesErrorsBuilder[propertyName] = validation;
    }

    protected virtual ConfiguredValueTaskAwaitable<
        Memory<ValidationError>
    > GetGeneralValidationAsync(CancellationToken ct)
    {
        return TaskHelper.FromResult(Memory<ValidationError>.Empty);
    }

    private bool _isAnyExecute;
    private readonly Dictionary<string, Func<Memory<ValidationError>>> _propertiesErrorsBuilder =
        new();
    private readonly List<IPropertyValidator> _assignedPropertyValidators = new();
    private readonly AvaloniaList<ValidationError> _errors = new();
    private readonly Dictionary<string, Memory<ValidationError>> _propertiesErrors = new();

    private async ValueTask StartExecuteCore(CancellationToken ct)
    {
        _isAnyExecute = true;

        foreach (var error in _propertiesErrorsBuilder)
        {
            ErrorsChanged?.Invoke(this, new(error.Key));
        }

        foreach (var assignedPropertyValidator in _assignedPropertyValidators)
        {
            await assignedPropertyValidator.StartExecuteAsync(ct);
        }

        var errors = await GetGeneralValidationAsync(ct);
        _errors.Clear();
        _errors.AddRange(errors.ToArray());

        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(Errors));
    }
}
