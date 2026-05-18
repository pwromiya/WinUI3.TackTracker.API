using Microsoft.UI.Xaml;
using TaskTracker.UI.ViewModels;

namespace TaskTracker.UI.Views;

public sealed partial class MainView : Window
{
    public MainView(MainViewModel viewModel)
    {
        InitializeComponent();

        if (Content is FrameworkElement root)
            root.DataContext = viewModel;
    }
}