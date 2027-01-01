# Diagnostic dialog

`SkyCD.UI.Dialogs.DiagnosticDialog` provides built-in Review, Save, Find Related, and Close buttons. Close and Escape dismiss the dialog.

Pass `repositoryUrl` with `getIssueBody` to show Review and with `relatedIssuesQuery` to show Find Related. If `issueTitle` is omitted, Review uses the dialog heading. The dialog builds both URLs. Review opens the prefilled issue form for the user to confirm on GitHub, and Find Related opens the repository's issue search. The report body is read when Review is clicked so it reflects the options the user reviewed.

Pass `pickerOptions` and `getReportAsync` to show Save. The dialog opens the picker, writes the report, and shows success or failure feedback. It leaves feedback unchanged on cancellation. Omit the repository or export configuration to hide the corresponding buttons.

```csharp
using System;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using SkyCD.UI.Controls.Diagnostics;
using SkyCD.UI.Dialogs;

var fields = new DiagnosticDetailsView(
    name: "Error details",
    details: [
        new(Label: "Application", Value: "Example"),
        new(Label: "Operation", Value: "Import")
    ]);
var dialog = new DiagnosticDialog(
    title: "System error",
    heading: "Import failed",
    introduction: "Review the details.",
    details: fields,
    repositoryUrl: new Uri("https://github.com/example/project"),
    issueTitle: "Import failed",
    getIssueBody: () => reviewedReport,
    relatedIssuesQuery: "import failure",
    pickerOptions: new FilePickerSaveOptions { Title = "Save diagnostics", SuggestedFileName = "report.txt" },
    getReportAsync: () => Task.FromResult<ReadOnlyMemory<byte>>(Encoding.UTF8.GetBytes(reviewedReport)));
await dialog.ShowDialog(owner);
```

The caller supplies the reviewed report text and export bytes. The dialog does not submit an issue.

## Global UI exception handling

Register on the UI thread during startup and dispose the registration when the app shuts down.

```csharp
var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling(
    createDialog: exception => CanRecover(exception) ? CreateErrorDialog(exception) : null);
```

The factory decides whether the app can safely continue and supplies a fresh, redacted diagnostic dialog for each accepted exception. The registration handles accepted dispatcher exceptions when a visible owner exists. Exceptions already caught by the application can use the same factory and dialog directly.
