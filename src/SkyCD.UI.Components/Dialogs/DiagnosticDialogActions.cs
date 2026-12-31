namespace SkyCD.UI.Dialogs;

/// <summary>Supplies the optional repository and export data for the dialog's built-in actions.</summary>
public sealed record DiagnosticDialogActions(
    DiagnosticRepositoryReport? Repository = null,
    DiagnosticReportExport? Export = null,
    string CloseText = "Close");
