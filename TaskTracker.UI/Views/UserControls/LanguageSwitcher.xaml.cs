using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.UI.ViewModels;

namespace TaskTracker.UI.Views.UserControls;

public partial class LanguageSwitcher : UserControl
{
    public LanguageSwitcher()
    {
        this.InitializeComponent();

        this.Loaded += (s, e) =>
        {
            this.DataContext = App.ServiceProvider.GetService<LanguageViewModel>();
        };
    }
}