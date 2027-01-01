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

`AddReportData` also accepts a list or enumerable of label/value pairs. The exception overload includes the type, HRESULT, and up to 12 managed method names for the exception and its root cause. It excludes exception messages, source file paths, and line numbers.

Pass `repositoryUrl` to enable Review. The default issue body contains the displayed report rows and the title defaults to the dialog heading. Subscribe to `ConfigureIssue` to change the title or body before the issue form opens. Subscribe to `LaunchUriRequested` and set `Handled` to take over opening the URL and reporting launch failures.

The dialog chooses the ZIP picker settings. Optional label arguments such as `errorTypeLabel`, `errorCodeLabel`, and `stackFramesLabel` translate the exception rows.

## Global UI exception handling

Register on the UI thread during startup and dispose the registration when the app shuts down.

```csharp
var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling();
```

The default handler shows a generic error dialog with redacted exception details when an unhandled exception reaches the UI dispatcher and a visible owner exists. The app can continue after dismissal. Exceptions caught by application code never reach this handler.

Use optional named arguments to translate dialog text, button labels and feedback. Supply `repositoryUrl` to enable the built-in GitHub issue form. Its body contains the same redacted exception details shown in the dialog.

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
