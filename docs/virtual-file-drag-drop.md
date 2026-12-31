# VirtualFileDragDrop

Starts virtual file exports and custom-format drags from an Avalonia window. The dragged item carries a name and id,
and file contents are written only when the drop target accepts the file, so a catalog entry does not need a real file
on disk.

Namespace: `SkyCD.UI.Components.VirtualFileDragDrop`

![VirtualFileDragDrop](images/virtual-file-drag-drop.png)

## API

### Properties and events

| Member | Type | Description |
| --- | --- | --- |
| `CanDrop` | `EventHandler<VirtualFileDragCheckingEventArgs>` | Raised while checking whether the current drop target accepts the item. Set `Cancel` to reject it. |
| `WriteRequested` | `VirtualFileWriteRequestedHandler` | Async handler that writes the item's bytes to the supplied stream. |
| `Completed` | `EventHandler<VirtualFileDragCompletedEventArgs>` | Raised when the drag ends, with the outcome and any error. |

### Methods

| Method | Description |
| --- | --- |
| `StartAsync(Window window, PointerPressedEventArgs press, IVirtualFileDragItem item, DataTransfer? customData = null, CancellationToken cancellationToken = default)` | Starts a virtual file drag. Supply `customData` to run an Avalonia data drag instead. |

`StartAsync` must run on the UI thread. One instance allows one active drag at a time; a second call while a drag is
active throws `InvalidOperationException`.

## Supporting types

| Type | Purpose |
| --- | --- |
| `IVirtualFileDragItem` | `Id` and `FileName` of the dragged item. |
| `VirtualFileDragCheckingEventArgs` | `Item`, `TargetStatus` (`Unknown`, `Accepted`, `Rejected`) and settable `Cancel`. |
| `VirtualFileWriteRequest` | `Item`, `Stream` and `CancellationToken` passed to `WriteRequested`. |
| `VirtualFileWriteRequestedHandler` | `Task`-returning delegate for `WriteRequested`. |
| `VirtualFileDragCompletedEventArgs` | `Item`, `Outcome` and `Error`. |
| `VirtualFileDragOutcome` | `Cancelled`, `Completed`, `Failed`. |
| `VirtualFileDropTargetStatus` | `Unknown`, `Accepted`, `Rejected`. |

## Exceptions

| Exception | Namespace | When |
| --- | --- | --- |
| `InvalidVirtualFileNameException` | `SkyCD.UI.Components.VirtualFileDragDrop.Exceptions` | The file name is not valid for the platform backend. |
| `VirtualFileDragUnavailableException` | `SkyCD.UI.Components.VirtualFileDragDrop.Exceptions` | No drag backend applies to the current window. |
| `VirtualFileWriteUnhandledException` | `SkyCD.UI.Components.VirtualFileDragDrop.Exceptions` | The drop target asked for content but no `WriteRequested` handler wrote it. |

## Item controls

Subscribe to `VirtualFileDragRequested` on `BrowserItemsView`, `VirtualizingTreeView` or `SkyGrid` to enable drag requests.
The request supplies the item under the original press. The browser supports every view mode, the tree supplies
an `IVirtualizingTreeNode`, and the grid gives row reordering priority when `CanReorderRows` is enabled. The last
subscriber's removal disables tracking on the control.

For a custom control that supplies its own item resolver, use `VirtualFileDragBehavior<T>` from
`SkyCD.UI.Components.VirtualFileDragDrop.Behaviors`.

## Usage

```csharp
using Avalonia.Input;
using SkyCD.UI.Components.VirtualFileDragDrop;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;

var drag = new VirtualFileDragDrop();

drag.CanDrop += (_, e) =>
{
    e.Cancel = !CanDropEntry(e.Item);
};

drag.WriteRequested += async request =>
{
    await using var source = await OpenEntryStreamAsync(request.Item);
    await source.CopyToAsync(request.Stream, request.CancellationToken);
};

drag.Completed += (_, e) =>
{
    status.Text = e.Outcome == VirtualFileDragOutcome.Completed
        ? "Saved " + e.Item.FileName
        : "Drag " + e.Outcome;
};

browser.VirtualFileDragRequested += async (_, request) =>
{
    if (request.Item is not CatalogDragItem item || !CanExport(item))
        return;

    await request.AcceptAsync(
        token => CheckAvailabilityAsync(item, token),
        () => drag.StartAsync(window, request.Press, item));
};
```

## Gesture and drag lifecycle

Editing and button controls do not start gestures. A drag request is raised once the pointer moves six
device-independent units along either axis. The request carries the resolved item and the original left mouse press.
For a custom control, construct `VirtualFileDragBehavior<T>` on the UI thread and subscribe to `DragRequested`.
Its resolver can return null to exclude a source.

To accept a request, call `AcceptAsync` before the event handler yields. A handler can decline by returning without
accepting. The preparation callback can decline by returning false. Button release, window deactivation or source
detachment cancel pending gestures and preparation. The start callback runs only after successful preparation. Await
the returned task to handle errors from either callback. The behavior disposes itself when the window closes and can
also be disposed early to remove its handlers.

`VirtualFileDragDrop.StartAsync` uses the original press and selects the
Windows, macOS or X11 backend at run time. Before the drag starts, `CanDrop` asks whether a target accepts the item.
While dragging, a write request streams the content directly to the drop location; handle `WriteRequested` and copy
into `request.Stream`, honoring the token. `Completed` reports whether the drag finished, was cancelled or failed, with
the exception in `Error` for failures.

## Custom data drags

Pass `customData` to `StartAsync` to run an Avalonia data drag with `DragDrop.DoDragDropAsync` instead of exporting a
virtual file. The drop effect decides the outcome: `None` maps to `Cancelled`, any other effect to `Completed`.
