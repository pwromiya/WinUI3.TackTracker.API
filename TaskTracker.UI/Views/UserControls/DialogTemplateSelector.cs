using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TaskTracker.UI.ViewModels;

namespace TaskTracker.UI.Views.UserControls;

public sealed class DialogTemplateSelector : DataTemplateSelector
{
    public DataTemplate? ProjectTemplate { get; set; }
    public DataTemplate? TaskTemplate { get; set; }

    protected override DataTemplate? SelectTemplateCore(object item)
    {
        return item switch
        {
            EditProjectViewModel => ProjectTemplate,
            EditTaskViewModel => TaskTemplate,
            _ => null
        };
    }

    protected override DataTemplate? SelectTemplateCore(object item, DependencyObject container) =>
        SelectTemplateCore(item);
}
