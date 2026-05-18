using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace TaskTracker.UI.Converters;

/// <summary>Visible when bound value is false.</summary>
public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is false ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotSupportedException();
}
