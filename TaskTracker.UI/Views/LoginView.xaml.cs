using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using TaskTracker.UI.ViewModels;
using System;

namespace TaskTracker.UI.Views;
public sealed partial class LoginView : Window
{
    public LoginView(LoginViewModel vm)
    {
        InitializeComponent();

        if (Content is FrameworkElement root)
            root.DataContext = vm;

        ConfigureWindow();
    }

    private void ConfigureWindow()
    {
        var hWnd = WindowNative.GetWindowHandle(this);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);

        appWindow?.Resize(new Windows.Graphics.SizeInt32(380, 520));

        if (appWindow?.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
        }
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (Content is FrameworkElement root && root.DataContext is LoginViewModel vm)
        {
            var passwordBox = root.FindName("LoginPasswordBox") as PasswordBox;
            if (passwordBox != null)
            {
                await vm.LoginAsync(passwordBox.Password);
                passwordBox.Password = string.Empty;
            }
        }
    }
}