# FilePicker

An editable path field for an existing local file, with a Browse button that opens the native file picker and shared
validation feedback.

Namespace: `SkyCD.UI.Controls.Inputs`

![FilePicker](images/file-picker.png)

## API

### FilePicker properties

| Property | Type | Description |
| --- | --- | --- |
| `FilePath` | `string?` | Selected or typed file path. Two-way by default. |
| `FileTypeFilter` | `IReadOnlyList<FilePickerFileType>?` | Optional filters passed to the native file dialog. |
| `FileError` | `string?` | Validation message shown when the path is not an existing file. Default is `Select an existing file.`. |

### PathPickerBase properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the field. |
| `PickerTitle` | `string?` | Title for the native picker. Falls back to `Label`, `PathName` or the browse automation name. |
| `PathName` | `string?` | Accessible name fragment for the path editor. |
| `BrowseText` | `string` | Browse button label. Default is `Browse...`. |
| `BrowseAutomationName` | `string` | Accessible name for the browse button. Overridden to `Browse for file` in `FilePicker`. |
| `BrowseBelow` | `bool` | Places the Browse button below the editor instead of beside it. |
| `ValidationMessage` | `string?` | General validation message shown by the field. |
| `ValidationBelow` | `bool` | Shows validation feedback below the field rather than only in a tooltip. |
| `ValidationFeedback` | `string?` | Current validation feedback text. |
| `SubmitPathCommand` | `ICommand?` | Command run when Enter is pressed on a valid path. |

### PathPickerBase events and methods

| Member | Description |
| --- | --- |
| `BrowseRequested` | Raised when Browse is clicked; handle it to replace the native picker with a custom selection flow. |
| `FocusPath()` | Focuses the editable path, for example after a validation failure. |

### FilePicker methods

| Method | Description |
| --- | --- |
| `TryValidateFile()` | Checks that the path is an existing local file and updates the validation feedback. Returns whether it is valid. |

## Usage

```xml
<inputs:FilePicker Label="Catalog file"
                   FilePath="{Binding CatalogPath}"
                   ValidationBelow="True"
                   SubmitPathCommand="{Binding ExportCommand}" />
```

```csharp
using SkyCD.UI.Controls.Inputs;

var field = new FilePicker
{
    Label = "Catalog file",
    FilePath = "/home/user/Documents/catalog.csv",
    ValidationBelow = true
};
field.SubmitPathCommand = new RelayCommand(_ => Submit(field.FilePath));
field.BrowseRequested += (_, _) => field.FilePath = ChooseWithCustomDialog();
```

## Validation

Pressing Enter on a path runs `TryValidateFile`: an empty, missing or non-file path sets `ValidationFeedback` from
`FileError` and leaves the command unexecuted, and the field keeps focus on the invalid input. With
`ValidationBelow="True"` the message appears under the field; otherwise it is attached as a tooltip. Call
`TryValidateFile()` yourself before accepting a dialog.

## Native browse and custom selection

The Browse button opens the platform file picker through `ModalStoragePicker`, which keeps the owning window disabled
while the picker is open and starts in the current file's folder when possible. Subscribe to `BrowseRequested` to
bypass the native dialog, for example when a host uses its own catalog file browser; assign `FilePath` in the handler
and the field updates like a native selection.
