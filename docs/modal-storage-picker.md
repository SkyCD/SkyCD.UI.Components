# ModalStoragePicker

Keeps the owning window unavailable while a native file or folder picker is open, so platform picker windows cannot
fall behind the active application window.

Namespace: `SkyCD.UI.Dialogs`

![ModalStoragePicker](images/modal-storage-picker.png)

## API

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `OpenFileAsync(TopLevel owner, FilePickerOpenOptions options)` | `Task<IReadOnlyList<IStorageFile>>` | Opens the native file picker and returns selected files, or an empty list on cancel. |
| `SaveFileAsync(TopLevel owner, FilePickerSaveOptions options)` | `Task<IStorageFile?>` | Opens the native save picker and returns the chosen file, or `null` on cancel. |
| `OpenFolderAsync(TopLevel owner, FolderPickerOpenOptions options)` | `Task<IReadOnlyList<IStorageFolder>>` | Opens the native folder picker and returns selected folders, or an empty list on cancel. |

## Usage

```csharp
using Avalonia.Platform.Storage;
using SkyCD.UI.Dialogs;

async Task OpenCatalogAsync(Window owner)
{
    var files = await ModalStoragePicker.OpenFileAsync(owner, new FilePickerOpenOptions
    {
        Title = "Open catalog",
        AllowMultiple = false
    });
    if (files.Count > 0)
    {
        LoadCatalog(files[0]);
    }
}
```

```csharp
var file = await ModalStoragePicker.SaveFileAsync(owner, new FilePickerSaveOptions
{
    Title = "Save catalog",
    SuggestedFileName = "catalog.skycd"
});

var folders = await ModalStoragePicker.OpenFolderAsync(owner, new FolderPickerOpenOptions
{
    Title = "Choose folder",
    AllowMultiple = false
});
```

## Disabled owner protection

While a picker is open, the owner is disabled and user close attempts on the owning window are canceled. Programmatic
close still works. If the owner is already disabled, the call returns the cancelled result immediately (an empty list
or `null`) without opening a picker. The owner is enabled again when the picker task finishes.

## Where it is used

`FilePicker` and `FolderPicker` call these methods for their Browse buttons, so a host that uses those controls gets the
same owner protection. `ContentDialog` and `QuestionDialog` use the related application-modal handling.
