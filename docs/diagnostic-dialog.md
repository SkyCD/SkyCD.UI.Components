# Diagnostic dialog

`SkyCD.UI.Dialogs.DiagnosticDialog` provides built-in Review, Save, Find Related, and Close buttons. Close and Escape dismiss the dialog.

Pass `repositoryUrl` with `getIssueBody` to show Review and with `relatedIssuesQuery` to show Find Related. If `issueTitle` is omitted, Review uses the dialog heading. The dialog builds both URLs. Review opens the prefilled issue form for the user to confirm on GitHub, and Find Related opens the repository's issue search. The report body is read when Review is clicked so it reflects the options the user reviewed.

Pass the diagnostic rows directly to the dialog. It displays the labels and values using `OperationLogViewer` and provides **Save diagnostics…** automatically. The ZIP contains those same rows in `report.json`.

```csharp
using SkyCD.UI.Dialogs;

var dialog = new DiagnosticDialog(
    title: "System error",
    heading: "Import failed",
    introduction: "Review the details.",
    details: [
        new(Label: "Application", Value: "Example"),
        new(Label: "Operation", Value: "Import")
    ]);
await dialog.ShowDialog(owner);
```

The optional `pickerOptions` parameter customizes where the ZIP is saved.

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
