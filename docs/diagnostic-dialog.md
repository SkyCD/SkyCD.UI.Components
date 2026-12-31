# Diagnostic dialog

`SkyCD.UI.Dialogs.DiagnosticDialog` provides built-in Review, Save, Find Related, and Close buttons. Configure the optional actions with a label and an `ICommand`. Unconfigured actions are hidden. Close is always available, and Escape dismisses the dialog.

The library passes the dialog as each command's parameter. A save command can use it as the picker owner and call `ShowFeedback` after completion. The calling application supplies the diagnostic data, reporting destination, and export behavior.

```csharp
using SkyCD.UI.Controls.Diagnostics;
using SkyCD.UI.Dialogs;

var fields = new DiagnosticDetailsView("Error details",
    [new("Application", "Example"), new("Operation", "Import")]);
var actions = new DiagnosticDialogActions(
    Review: new("Review report…", reviewCommand),
    Save: new("Save diagnostics…", saveCommand),
    CloseText: "Close");
var dialog = new DiagnosticDialog("System error", "Import failed", "Review the details.", fields, actions);
await dialog.ShowDialog(owner);
```

`reviewCommand` and `saveCommand` are supplied by the caller. Their `CanExecute` results control whether the respective buttons are enabled.
