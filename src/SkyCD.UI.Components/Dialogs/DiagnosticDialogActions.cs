namespace SkyCD.UI.Dialogs;

/// <summary>Configures the actions in a diagnostic dialog. Omitted actions are hidden.</summary>
public sealed record DiagnosticDialogActions(
    DiagnosticDialogAction? Review = null,
    DiagnosticDialogAction? Save = null,
    DiagnosticDialogAction? FindRelated = null,
    string CloseText = "Close");
