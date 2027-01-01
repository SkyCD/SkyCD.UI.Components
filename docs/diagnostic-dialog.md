# Diagnostic dialog

`SkyCD.UI.Dialogs.DiagnosticDialog` shows report data with the shared operation log viewer. Add labeled rows after constructing the dialog. **Save diagnostics…** exports the displayed rows to `report.json` in a ZIP.

```csharp
using SkyCD.UI.Dialogs;

var dialog = new DiagnosticDialog(
    title: "System error",
    heading: "Import failed",
    introduction: "Review the details.");
dialog.AddReportData(label: "Application", value: "Example");
dialog.AddReportData(label: "Operation", value: "Import");
await dialog.ShowDialog(owner);
```

`AddReportData` also accepts a list or enumerable of label/value pairs. The exception overload adds the exception type and root cause type, excluding messages and stack traces.

Pass `repositoryUrl` and `getIssueBody` to enable Review. It opens a prefilled New issue form for the user to submit on GitHub. If `issueTitle` is omitted, Review uses the dialog heading. The optional `pickerOptions` parameter customizes where the ZIP is saved.

## Global UI exception handling

Register on the UI thread during startup and dispose the registration when the app shuts down.

```csharp
var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling();
```

The default handler shows a generic error dialog with the exception type when an unhandled exception reaches the UI dispatcher and a visible owner exists. The app can continue after dismissal. Exceptions caught by application code never reach this handler.

Use optional named arguments to translate dialog text, button labels and feedback. Supply `repositoryUrl` to enable the built-in GitHub issue form. Its body contains the same redacted exception type shown in the dialog.

```csharp
var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling(
    title: "Programos klaida",
    heading: "Įvyko netikėta klaida.",
    introduction: "Peržiūrėkite klaidos informaciją.",
    errorTypeLabel: "Klaidos tipas",
    detailsName: "Diagnostikos ataskaita",
    saveText: "Išsaugoti diagnostiką…",
    savedText: "Diagnostika išsaugota.",
    saveFailedText: "Nepavyko išsaugoti diagnostikos.",
    closeText: "Uždaryti");
```
