using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using TaskTracker.Contracts.Requests;
using TaskTracker.UI.ViewModels;

namespace TaskTracker.UI.Views.UserControls;

public sealed partial class WorkSpaceView : UserControl
{
    public WorkSpaceView()
    {
        InitializeComponent();
    }

    private void WorkSpaceView_Loaded(object sender, RoutedEventArgs e)
    {
        OverlayDialogHost.ContentTemplateSelector = new DialogTemplateSelector
        {
            ProjectTemplate = (DataTemplate)Resources["EditProjectDialogTemplate"],
            TaskTemplate = (DataTemplate)Resources["EditTaskDialogTemplate"]
        };
    }

    private void TaskBorder_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        if (sender is FrameworkElement fe &&
            fe.DataContext is TaskDto task &&
            DataContext is MainViewModel vm)
        {
            vm.TasksVM.SelectedTask = task;
        }
    }
}
