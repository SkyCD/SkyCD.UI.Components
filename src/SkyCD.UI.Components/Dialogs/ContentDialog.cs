using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace SkyCD.UI.Dialogs;

/// <summary>Hosts caller-provided Avalonia content in an application-modal window.</summary>
public static class ContentDialog
{
    /// <summary>
    /// Shows the content on the UI thread when a visible owner is available.
    /// The content receives a callback that closes the dialog.
    /// </summary>
    public static async Task ShowAsync(string title, double width, double height, Func<Action, Control> createContent)
    {
        ArgumentNullException.ThrowIfNull(createContent);
        if (Application.Current is null)
        {
            return;
        }

        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            if (ApplicationModalWindow.FindOwner() is not { IsVisible: true })
            {
                return;
            }

            var window = new Window
            {
                Title = title,
                Width = width,
                Height = height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Content = createContent(window.Close);
            await ApplicationModalWindow.ShowAsync(window, () => true);
        });
    }
}
