using Microsoft.UI.Xaml;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.UI.Views;
using System;

namespace TaskTracker.UI.Services;

public sealed class WindowService : IWindowService, IXamlRootProvider
{
    private readonly IServiceProvider _serviceProvider;
    private Window? _currentWindow;
    private Window? _previousWindow;

    public WindowService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public XamlRoot? GetXamlRoot()
    {
        if (_currentWindow?.Content is FrameworkElement fe)
            return fe.XamlRoot;
        return null;
    }

    public void ShowMain()
    {
        var window = _serviceProvider.GetRequiredService<MainView>();

        _previousWindow = _currentWindow;
        _currentWindow = window;
        window.Activate();
    }

    public void ShowRegister()
    {
        var window = _serviceProvider.GetRequiredService<RegisterView>();

        _previousWindow = _currentWindow;
        _currentWindow = window;
        window.Activate();
    }

    public void ShowLogin()
    {
        var window = _serviceProvider.GetRequiredService<LoginView>();

        _previousWindow = _currentWindow;
        _currentWindow = window;
        window.Activate();
    }

    public void CloseCurrent()
    {
        _currentWindow?.Close();
        _currentWindow = null;
    }

    public void ClosePrevious()
    {
        _previousWindow?.Close();
        _previousWindow = null;
    }
}
