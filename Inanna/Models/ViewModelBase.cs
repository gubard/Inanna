using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Gaia.Helpers;
using Gaia.Models;
using Inanna.Helpers;
using Inanna.Services;

namespace Inanna.Models;

public abstract class ViewModelBase : PropertyValidator
{
    protected ViewModelServices Services;

    protected ViewModelBase(ViewModelServices services)
    {
        Services = services;
    }

    protected string GetLang(string key)
    {
        return Services.AppResourceService.GetResource<string>($"Lang.{key}");
    }

    protected T InvokeUi<T>(Func<T> action)
    {
        return Dispatcher.UIThread.Invoke(action);
    }

    protected void InvokeUi(Action action)
    {
        Dispatcher.UIThread.Invoke(action);
    }

    protected void InvokeUiBackground(Action action)
    {
        Dispatcher.UIThread.Invoke(action, DispatcherPriority.Background);
    }

    protected void PostUi(Action action)
    {
        Dispatcher.UIThread.Post(action);
    }

    protected void PostUiBackground(Action action)
    {
        Dispatcher.UIThread.Post(action, DispatcherPriority.Background);
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(
        Action action,
        CancellationToken ct,
        bool isIgnoreErrors = false,
        bool isStartExecute = true
    )
    {
        return WrapCommandCore(action, ct, isIgnoreErrors, isStartExecute).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(
        Func<ValueTask> func,
        CancellationToken ct,
        bool isIgnoreErrors = false,
        bool isStartExecute = true
    )
    {
        return WrapCommandAsync(
            () => func.Invoke().ConfigureAwait(false),
            ct,
            isIgnoreErrors,
            isStartExecute
        );
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(
        Func<ConfiguredValueTaskAwaitable> func,
        CancellationToken ct,
        bool isIgnoreErrors = false,
        bool isStartExecute = true
    )
    {
        return WrapCommandCore(func, ct, isIgnoreErrors, isStartExecute).ConfigureAwait(false);
    }

    protected async ValueTask WrapCommandCore(
        Func<ConfiguredValueTaskAwaitable> func,
        CancellationToken ct,
        bool isIgnoreErrors = false,
        bool isStartExecute = true
    )
    {
        if (isStartExecute)
        {
            await StartExecuteAsync(ct);
        }

        if (HasErrors && !isIgnoreErrors)
        {
            Services.NotificationService.ShowNotification(
                GetLang("PropertyValidationErrors").DispatchToNotification(),
                NotificationType.Warning
            );

            return;
        }

        await Services.SafeExecuteWrapper.ExecuteAsync(func, ct);
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(
        Func<ConfiguredValueTaskAwaitable<Result>> func,
        CancellationToken ct,
        bool isBackground = false
    )
    {
        return WrapCommandCore(func, ct, isBackground).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(
        Func<ValueTask<Result>> func,
        CancellationToken ct
    )
    {
        return WrapCommandCore(func, ct).ConfigureAwait(false);
    }

    protected async ValueTask WrapCommandCore(Func<ValueTask<Result>> func, CancellationToken ct)
    {
        await StartExecuteAsync(ct);

        if (HasErrors)
        {
            Services.NotificationService.ShowNotification(
                GetLang("PropertyValidationErrors").DispatchToNotification(),
                NotificationType.Warning
            );

            return;
        }

        await Services.SafeExecuteWrapper.ExecuteAsync(
            () => func.Invoke().ConfigureAwait(false),
            ct
        );
    }

    protected ConfiguredValueTaskAwaitable WrapCommandAsync(Func<Result> func)
    {
        return WrapCommandCore(func).ConfigureAwait(false);
    }

    private async ValueTask WrapCommandCore(Func<Result> func)
    {
        await StartExecuteAsync(CancellationToken.None);

        if (HasErrors)
        {
            Services.NotificationService.ShowNotification(
                GetLang("PropertyValidationErrors").DispatchToNotification(),
                NotificationType.Warning
            );

            return;
        }

        Services.SafeExecuteWrapper.Execute(func);
    }

    protected ConfiguredValueTaskAwaitable<T?> ShowSelectItemAsync<T>(
        object header,
        T[] items,
        CancellationToken ct
    )
    {
        return ShowSelectItemCore(header, items, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<T?> ShowSelectItemAsync<T>(
        T[] items,
        CancellationToken ct
    )
    {
        return ShowSelectItemCore(
                Services.AppResourceService.GetResource<string>("Lang.Select"),
                items,
                ct
            )
            .ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<T[]> ShowSelectItemsAsync<T>(
        T[] items,
        CancellationToken ct
    )
    {
        return ShowSelectItemsCore(items, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable ShowErrorAsync(
        ValidationError error,
        CancellationToken ct
    )
    {
        return ShowErrorCore(error, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable ShowErrorAsync(
        Exception[] exceptions,
        CancellationToken ct
    )
    {
        return ShowErrorCore(exceptions, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IStorageFile?> OpenFilePickerAsync(
        string defaultFileName,
        CancellationToken ct
    )
    {
        return OpenFilePickerCore(
                new()
                {
                    AllowMultiple = false,
                    Title = Services.AppResourceService.GetResource<string>("Lang.SelectFile"),
                    SuggestedFileName = defaultFileName,
                },
                ct
            )
            .ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IStorageFolder?> OpenFolderPickerAsync(
        CancellationToken ct
    )
    {
        return OpenFolderPickerCore(
                new()
                {
                    AllowMultiple = false,
                    Title = Services.AppResourceService.GetResource<string>("Lang.SelectFolder"),
                },
                ct
            )
            .ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IStorageFile?> SaveFilePickerAsync(
        CancellationToken ct,
        string? suggestedFileName = null,
        string? defaultExtension = null,
        Uri? suggestedStartLocation = null
    )
    {
        return SaveFilePickerCore(suggestedFileName, defaultExtension, suggestedStartLocation, ct)
            .ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IReadOnlyList<IStorageFile>> OpenFilesPickerAsync(
        CancellationToken ct
    )
    {
        return OpenFilesPickerCore(null, null, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IReadOnlyList<IStorageFile>> OpenFilesPickerAsync(
        IReadOnlyList<FilePickerFileType> filter,
        CancellationToken ct
    )
    {
        return OpenFilesPickerCore(null, filter, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IReadOnlyList<IStorageFile>> OpenFilesPickerAsync(
        Uri suggestedStartLocation,
        CancellationToken ct
    )
    {
        return OpenFilesPickerCore(suggestedStartLocation, null, ct).ConfigureAwait(false);
    }

    protected ConfiguredValueTaskAwaitable<IReadOnlyList<IStorageFile>> OpenFilesPickerAsync(
        Uri suggestedStartLocation,
        IReadOnlyList<FilePickerFileType> filter,
        CancellationToken ct
    )
    {
        return OpenFilesPickerCore(suggestedStartLocation, filter, ct).ConfigureAwait(false);
    }

    private async ValueTask<IStorageFile?> SaveFilePickerCore(
        string? suggestedFileName,
        string? defaultExtension,
        Uri? suggestedStartLocation,
        CancellationToken ct
    )
    {
        var storageProvider = Services.App.GetStorageProvider();

        if (storageProvider is null)
        {
            return null;
        }

        var ssl = suggestedStartLocation is not null
            ? await storageProvider
                .TryGetFolderFromPathAsync(suggestedStartLocation)
                .WaitAsync(TimeSpan.FromSeconds(3), ct)
                .ConfigureAwait(false)
            : null;

        return await storageProvider.SaveFilePickerAsync(
            new()
            {
                Title = Services.AppResourceService.GetResource<string>("Lang.SaveFile"),
                DefaultExtension = defaultExtension,
                SuggestedStartLocation = ssl,
                SuggestedFileName = suggestedFileName,
            }
        );
    }

    private async ValueTask<IStorageFolder?> OpenFolderPickerCore(
        FolderPickerOpenOptions options,
        CancellationToken ct
    )
    {
        var topLevel = Services.App.GetTopLevel();

        if (topLevel is null)
        {
            return null;
        }

        ct.ThrowIfCancellationRequested();
        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(options);

        if (folders.Count == 0)
        {
            return null;
        }

        return folders[0];
    }

    private async ValueTask<IStorageFile?> OpenFilePickerCore(
        FilePickerOpenOptions options,
        CancellationToken ct
    )
    {
        var topLevel = Services.App.GetTopLevel();

        if (topLevel is null)
        {
            return null;
        }

        ct.ThrowIfCancellationRequested();
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(options);

        if (files.Count == 0)
        {
            return null;
        }

        return files[0];
    }

    private async ValueTask WrapCommandCore(
        Action action,
        CancellationToken ct,
        bool isIgnoreErrors = false,
        bool isStartExecute = true
    )
    {
        if (isStartExecute)
        {
            await StartExecuteAsync(ct);
        }

        if (HasErrors && !isIgnoreErrors)
        {
            Services.NotificationService.ShowNotification(
                GetLang("PropertyValidationErrors").DispatchToNotification(),
                NotificationType.Warning
            );

            return;
        }

        Services.SafeExecuteWrapper.Execute(action);
    }

    private async ValueTask<IReadOnlyList<IStorageFile>> OpenFilesPickerCore(
        Uri? suggestedStartLocation,
        IReadOnlyList<FilePickerFileType>? filter,
        CancellationToken ct
    )
    {
        var storageProvider = Services.App.GetStorageProvider();

        if (storageProvider is null)
        {
            return [];
        }

        var ssl = suggestedStartLocation is not null
            ? await storageProvider
                .TryGetFolderFromPathAsync(suggestedStartLocation)
                .WaitAsync(TimeSpan.FromSeconds(3), ct)
                .ConfigureAwait(false)
            : null;

        return await storageProvider
            .OpenFilePickerAsync(
                new()
                {
                    AllowMultiple = true,
                    Title = Services.AppResourceService.GetResource<string>("Lang.SelectFiles"),
                    SuggestedStartLocation = ssl,
                    FileTypeFilter = filter,
                }
            )
            .ConfigureAwait(false);
    }

    private async ValueTask ShowErrorCore(Exception[] exceptions, CancellationToken ct)
    {
        await Services.DialogService.ShowMessageBoxAsync(
            GetLang("Lang.Error").DispatchToDialogHeader(),
            Services.ErrorDialogFactory.Create(exceptions),
            ct,
            Services.DialogService.OkButton
        );
    }

    private async ValueTask ShowErrorCore(ValidationError error, CancellationToken ct)
    {
        await Services.DialogService.ShowMessageBoxAsync(
            GetLang("Lang.Error").DispatchToDialogHeader(),
            Services.ErrorDialogFactory.Create(error),
            ct,
            Services.DialogService.OkButton
        );
    }

    private async ValueTask<T?> ShowSelectItemCore<T>(
        object header,
        T[] items,
        CancellationToken ct
    )
    {
        var selectedItem = default(T);

        var list = await Dispatcher.UIThread.InvokeAsync(
            () =>
            {
                var l = new ListBox
                {
                    [ItemsControl.ItemsSourceProperty] = items,
                    [ListBox.SelectionModeProperty] = SelectionMode.Single,
                };

                l.SelectionChanged += async (_, e) =>
                {
                    selectedItem = e.AddedItems.OfType<T>().First();
                    await Services.DialogService.CloseMessageBoxAsync(CancellationToken.None);
                };

                return l;
            },
            DispatcherPriority.Background
        );

        await Services.DialogService.ShowMessageBoxAsync(
            header,
            list,
            ct,
            Services.DialogService.CancelButton
        );

        return selectedItem;
    }

    private async ValueTask<T[]> ShowSelectItemsCore<T>(T[] items, CancellationToken ct)
    {
        var list = await Dispatcher.UIThread.InvokeAsync(() =>
            new ListBox
            {
                [ItemsControl.ItemsSourceProperty] = items,
                [ListBox.SelectionModeProperty] = SelectionMode.Multiple,
            }
        );

        await Services.DialogService.ShowMessageBoxAsync(
            GetLang("Lang.Select").DispatchToDialogHeader(),
            list,
            ct,
            Services.DialogService.CreateButton(
                Services.AppResourceService.GetResource<string>("Lang.Ok"),
                async c => await Services.DialogService.CloseMessageBoxAsync(c),
                DialogButtonType.Primary
            )
        );

        return await Dispatcher.UIThread.InvokeAsync(
            () => list.SelectedItems?.OfType<T>().ToArray() ?? [],
            DispatcherPriority.Background
        );
    }

    private async ValueTask WrapCommandCore(
        Func<ConfiguredValueTaskAwaitable<Result>> func,
        CancellationToken ct,
        bool isBackground = false
    )
    {
        await StartExecuteAsync(ct);

        if (HasErrors)
        {
            Services.NotificationService.ShowNotification(
                GetLang("PropertyValidationErrors").DispatchToNotification(),
                NotificationType.Warning
            );

            return;
        }

        var c = isBackground ? CancellationToken.None : ct;
        var task = Services.SafeExecuteWrapper.ExecuteAsync(func, c);

        if (isBackground)
        {
            return;
        }

        await task;
    }

    public ConfiguredValueTaskAwaitable SaveAssignedPropertyValidatorsAsync(CancellationToken ct)
    {
        return TaskHelper.WhenAllAsync(
            AssignedPropertyValidators.OfType<ISave>().Select(x => x.SaveAsync(ct)).ToArray(),
            ct
        );
    }
}
