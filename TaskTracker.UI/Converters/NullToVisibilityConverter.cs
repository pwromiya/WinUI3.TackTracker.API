using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace TaskTracker.UI.Converters;

public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var invert = parameter is string p && bool.TryParse(p, out var b) && b;

        var isVisible = value != null;
        if (invert)
            isVisible = !isVisible;

        return isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}
