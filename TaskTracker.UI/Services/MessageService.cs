using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using TaskTracker.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace TaskTracker.UI.Services;

public sealed class MessageService : IMessageService
{
    private readonly IXamlRootProvider _xamlRootProvider;
    private readonly ILanguageService _languageService;

    public MessageService(IXamlRootProvider xamlRootProvider, ILanguageService languageService)
    {
        _xamlRootProvider = xamlRootProvider;
        _languageService = languageService;
    }

    public Task<bool> ConfirmAsync(string message, string title)
    {
        return RunOnUiAsync(async () =>
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                PrimaryButtonText = _languageService.GetString("Yes"),
                CloseButtonText = _languageService.GetString("No"),
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = GetXamlRootOrThrow()
            };

            var result = await dialog.ShowAsync();
            return result == ContentDialogResult.Primary;
        });
    }

    public Task ShowErrorAsync(string message) =>
        ShowSimpleAsync(message, "Error");

    public Task ShowInformationAsync(string message) =>
        ShowSimpleAsync(message, "Info");

    public Task ShowWarningAsync(string message) =>
        ShowSimpleAsync(message, "Warning");

    private Task ShowSimpleAsync(string message, string title)
    {
        return RunOnUiAsync(async () =>
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = GetXamlRootOrThrow()
            };

            await dialog.ShowAsync();
        });
    }

    private Microsoft.UI.Xaml.XamlRoot GetXamlRootOrThrow()
    {
        return _xamlRootProvider.GetXamlRoot()
            ?? throw new InvalidOperationException("No active window for dialog.");
    }

    private static DispatcherQueue GetDispatcherQueue()
    {
        return App.UiDispatcherQueue
            ?? DispatcherQueue.GetForCurrentThread()
            ?? throw new InvalidOperationException("UI dispatcher is not available.");
    }

    private static Task<T> RunOnUiAsync<T>(Func<Task<T>> action)
    {
        var dq = GetDispatcherQueue();
        if (dq.HasThreadAccess)
            return action();

        var tcs = new TaskCompletionSource<T>();
        dq.TryEnqueue(() => _ = InvokeOnUiAsync(action, tcs));
        return tcs.Task;
    }

    private static Task RunOnUiAsync(Func<Task> action)
    {
        var dq = GetDispatcherQueue();
        if (dq.HasThreadAccess)
            return action();

        var tcs = new TaskCompletionSource();
        dq.TryEnqueue(() => _ = InvokeOnUiAsync(action, tcs));
        return tcs.Task;
    }

    private static async Task InvokeOnUiAsync<T>(Func<Task<T>> action, TaskCompletionSource<T> tcs)
    {
        try
        {
            tcs.TrySetResult(await action().ConfigureAwait(true));
        }
        catch (Exception ex)
        {
            tcs.TrySetException(ex);
        }
    }

    private static async Task InvokeOnUiAsync(Func<Task> action, TaskCompletionSource tcs)
    {
        try
        {
            await action().ConfigureAwait(true);
            tcs.TrySetResult();
        }
        catch (Exception ex)
        {
            tcs.TrySetException(ex);
        }
    }
}
