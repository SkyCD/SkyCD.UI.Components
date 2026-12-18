# ContentDialog

Shows caller-provided Avalonia content in an application-modal window with a title, fixed size and a close callback.

Namespace: `SkyCD.UI.Dialogs`

![ContentDialog](images/content-dialog.png)

## API

### Methods

| Method | Description |
| --- | --- |
| `ShowAsync(string title, double width, double height, Func<Action, Control> createContent)` | Opens the content as a modal dialog on the UI thread when a visible owner exists. Returns a task that completes when the dialog closes. |

The content factory receives an `Action` that closes the dialog. It is called once per dialog and returns the control
placed inside the window.

## Usage

```csharp
using SkyCD.UI.Dialogs;

await ContentDialog.ShowAsync("Rename catalog", 360, 210, close =>
{
    var nameBox = new TextBox { Text = "Demo" };
    var cancel = new Button { Content = "Cancel", MinWidth = 80 };
    var apply = new Button { Content = "Apply", MinWidth = 80, IsDefault = true };
    cancel.Click += (_, _) => close();
    apply.Click += (_, _) =>
    {
        RenameCatalog(nameBox.Text);
        close();
    };

    var actions = new StackPanel
    {
        Orientation = Orientation.Horizontal,
        HorizontalAlignment = HorizontalAlignment.Right,
        Spacing = 8,
        Children = { cancel, apply }
    };
    var panel = new StackPanel { Margin = new Thickness(20), Spacing = 10 };
    panel.Children.Add(nameBox);
    panel.Children.Add(actions);
    return panel;
});
```

## Modal behavior

The dialog is centered on its owner and disables other application windows while open. A close attempt from the window
controls is canceled, so the content's close callback is the supported way to finish the dialog. The task completes
after the window closes.

## Owner requirements

`ShowAsync` returns immediately without opening a dialog when there is no visible owner window, for example during
startup before the main window is shown. Create the dialog from a button click or another action on a visible window.
The `title` sets the window title and `width` and `height` set the content window size; the returned content controls
its own internal layout.
