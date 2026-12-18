# OperationLogViewer

A scrollable log panel for import and export operations. It shows timestamped rows with a severity glyph, and provides
Copy and Clear actions whose text and command are supplied by the host.

Namespace: `SkyCD.UI.Controls.Progress`

![OperationLogViewer](images/operation-log-viewer.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Header` | `string?` | Title shown above the log. |
| `ItemsSource` | `IEnumerable?` | Log entries. Use an observable collection so new entries appear as they are added. |
| `ItemTemplate` | `IDataTemplate?` | Template for each entry, typically returning an `OperationLogRow`. |
| `CopyText` | `string` | Label for the copy button. Default is `Copy`. |
| `CopyTextProvider` | `Func<string>?` | Returns the text placed on the clipboard when Copy is clicked. |
| `ClearText` | `string` | Label for the clear button. Default is `Clear`. |
| `ClearCommand` | `ICommand?` | Command invoked when Clear is clicked. |

## OperationLogRow

| Property | Type | Description |
| --- | --- | --- |
| `Timestamp` | `string?` | Time label for the entry. |
| `Message` | `string?` | Log message. |
| `SeverityGlyph` | `string?` | Short glyph shown before the message. |
| `SeverityName` | `string?` | Severity label, such as Info, Warning or Success. |

## Usage

```csharp
using SkyCD.UI.Controls.Progress;

var entries = new ObservableCollection<LogEntry>();
var viewer = new OperationLogViewer
{
    Header = "Import log",
    ItemsSource = entries,
    CopyTextProvider = () => string.Join("\n", entries.Select(e => $"[{e.Timestamp}] {e.Message}")),
    ClearCommand = new RelayCommand(_ => entries.Clear()),
    ItemTemplate = new FuncDataTemplate<LogEntry>((entry, _) => new OperationLogRow
    {
        Timestamp = entry.Timestamp,
        SeverityGlyph = entry.Glyph,
        SeverityName = entry.Severity,
        Message = entry.Message
    })
};

entries.Add(new LogEntry("10:00:01", "i", "Info", "Starting catalog import"));
entries.Add(new LogEntry("10:00:06", "+", "Success", "Imported 42 entries"));
```

## Live updates

Bind `ItemsSource` to an observable collection and add entries as work progresses. The viewer follows the list and
keeps the newest entries visible, so a long import can stream status lines without rebuilding the control.

## Copy and clear

`CopyTextProvider` lets the host choose the clipboard format, for example plain lines with timestamps. `ClearCommand`
decides what clearing means; it may clear the collection, keep a header line, or log a new event. Both buttons are
shown when the provider and command are set, and `CopyText` and `ClearText` localize their labels.
