using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using TaskTracker.UI.ViewModels;
using System;

namespace TaskTracker.UI.Views;

public sealed partial class RegisterView : Window
{
    public RegisterView(RegisterViewModel vm)
    {
        InitializeComponent();

        if (this.Content is FrameworkElement fe)
        {
            fe.DataContext = vm;
        }

        ConfigureWindow();
    }

    private void ConfigureWindow()
    {
        var hWnd = WindowNative.GetWindowHandle(this);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);

        appWindow?.Resize(new Windows.Graphics.SizeInt32(450, 650));

        if (appWindow != null)
        {
            appWindow.Changed += (sender, args) =>
            {
                if (args.DidSizeChange)
                {
                    const int minWidth = 400;
                    const int minHeight = 600;

                    var currentSize = sender.Size;

                    if (currentSize.Width < minWidth || currentSize.Height < minHeight)
                    {
                        sender.Resize(new Windows.Graphics.SizeInt32(
                            Math.Max(currentSize.Width, minWidth),
                            Math.Max(currentSize.Height, minHeight)
                        ));
                    }
                }
            };
        }
    }

    private async void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        if (this.Content is FrameworkElement fe && fe.DataContext is RegisterViewModel vm)
        {
            if (PasswordBox != null)
            {
                await vm.RegisterAsync(PasswordBox.Password);
                PasswordBox.Password = string.Empty;
            }
        }
    }
}