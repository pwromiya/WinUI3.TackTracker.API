using Microsoft.UI.Xaml;

namespace TaskTracker.UI.Services;

/// <summary>
/// Provides the XamlRoot of the active window for modal dialogs.
/// </summary>
public interface IXamlRootProvider
{
    XamlRoot? GetXamlRoot();
}
