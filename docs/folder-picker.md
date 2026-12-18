# FolderPicker

An editable path field for a local folder, with a Browse button that opens the native folder picker and shared
validation feedback.

Namespace: `SkyCD.UI.Controls.Inputs`

![FolderPicker](images/folder-picker.png)

## API

### FolderPicker properties

| Property | Type | Description |
| --- | --- | --- |
| `FolderPath` | `string?` | Selected or typed folder path. Two-way by default. |

### FolderPicker events

| Event | Type | Description |
| --- | --- | --- |
| `FolderSelected` | `EventHandler<IStorageFolder>` | Raised after browsing selects a local folder and updates the path. |

### PathPickerBase properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the field. |
| `PickerTitle` | `string?` | Title for the native picker. Falls back to `Label` or `PathName`. |
| `PathName` | `string?` | Accessible name fragment for the path editor. |
| `BrowseText` | `string` | Browse button label. Default is `Browse...`. |
| `BrowseAutomationName` | `string` | Accessible name for the browse button. Overridden to `Browse for folder` in `FolderPicker`. |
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

## Usage

```xml
<inputs:FolderPicker Label="Output folder"
                     FolderPath="{Binding OutputFolder}"
                     BrowseBelow="True"
                     SubmitPathCommand="{Binding ExportCommand}" />
```

```csharp
using SkyCD.UI.Controls.Inputs;

var field = new FolderPicker
{
    Label = "Output folder",
    FolderPath = "/home/user/Pictures",
    BrowseBelow = true
};
field.FolderSelected += (_, folder) => status.Text = "Folder selected: " + folder.Name;
field.SubmitPathCommand = new RelayCommand(_ => Export(field.FolderPath));
```

## Submitting a path

Pressing Enter in the path editor validates the field and runs `SubmitPathCommand` when the command can execute.
`BrowseRequested` overrides the native folder picker when the host provides its own selection workflow; update
`FolderPath` in the handler as the native browse does.

## Native browsing

Browse uses `ModalStoragePicker.OpenFolderAsync`, starting from the current path when it can be resolved. The owning
window is disabled for the duration of the native picker so the selection cannot fall behind an active window.
