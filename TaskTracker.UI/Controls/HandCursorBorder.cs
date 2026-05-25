using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace TaskTracker.UI.Controls;

// ContentControl wrapper that shows a hand cursor on hover.
// ContentControl is used because Border is sealed in WinUI 3 and cannot be subclassed.
public sealed class HandCursorControl : ContentControl
{
    public HandCursorControl()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
    }
}
