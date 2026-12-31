# Diagnostic dialog

`SkyCD.UI.Dialogs.DiagnosticDialog` provides built-in Review, Save, Find Related, and Close buttons. Close and Escape dismiss the dialog.

Configure a GitHub repository URL, title, reviewed body, and search query to show Review and Find Related. The dialog builds both URLs. Review opens the prefilled issue form for the user to confirm on GitHub, and Find Related opens the repository's issue search. The report body is read when Review is clicked so it reflects the options the user reviewed.

Configure file picker options and a report byte provider to show Save. The dialog opens the picker, writes the report, and shows success or failure feedback. It leaves feedback unchanged on cancellation. Omit the repository or export configuration to hide the corresponding buttons.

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
var actions = new DiagnosticDialogActions(
    Repository: new DiagnosticRepositoryReport(
        RepositoryUrl: new Uri("https://github.com/example/project"),
        IssueTitle: "Import failed",
        GetIssueBody: () => reviewedReport,
        RelatedIssuesQuery: "import failure"),
    Export: new DiagnosticReportExport(
        PickerOptions: new FilePickerSaveOptions { Title = "Save diagnostics", SuggestedFileName = "report.txt" },
        GetReportAsync: () => Task.FromResult<ReadOnlyMemory<byte>>(Encoding.UTF8.GetBytes(reviewedReport))));
var dialog = new DiagnosticDialog(
    title: "System error",
    heading: "Import failed",
    introduction: "Review the details.",
    details: fields,
    actions: actions);
await dialog.ShowDialog(owner);
```

The caller supplies the reviewed report text and export bytes. The dialog does not submit an issue.
