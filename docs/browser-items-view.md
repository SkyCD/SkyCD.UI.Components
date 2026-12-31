# BrowserItemsView

A file-browser style item view with tiles, icons, list and details layouts. Columns in details mode can be resized,
reordered and sorted, and items support inline rename with validation.

Namespace: `SkyCD.UI.Controls.Lists`

![BrowserItemsView](images/browser-items-view.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | Items shown by the view. |
| `ViewMode` | `BrowserViewMode` | Active layout: `Tiles`, `SmallIcons`, `LargeIcons`, `List` or `Details`. |
| `IsTilesMode` | `bool` | Whether the active layout is tiles. |
| `DetailsColumns` | `IEnumerable<BrowserDetailsColumn>?` | Columns for details mode. |
| `BrowserGridItemWidth` | `double` | Width of an item cell in grid layouts. |
| `BrowserGridItemHeight` | `double` | Height of an item cell in grid layouts. |
| `ListMinWidth` | `double` | Minimum width of the list area. |
| `IconConverter` | `IValueConverter?` | Converts an item property to the item icon. |
| `StatusIconConverter` | `IValueConverter?` | Converts an item property to a status badge icon. |
| `ThumbnailProvider` | `IPreviewThumbnailProvider?` | Supplies preview thumbnails. |
| `ThumbnailNameFormat` | `string?` | Format used to build thumbnail automation names. |
| `TileTypeBindingFactory` | `Func` returning a binding | Optional secondary label binding for tile layouts. |
| `HeaderContextMenu` | `ContextMenu?` | Context menu for the details header. |
| `ListContextMenu` | `ContextMenu?` | Context menu for the items area. |
| `SelectedItem` | `object?` | Selected item. |
| `SelectedItems` | `IList?` | All selected items. |
| `SortColumnId` | `string?` | Id of the column the list is sorted by. |
| `IsSortDescending` | `bool` | Direction of the current sort. |
| `SortAscendingText` | `string?` | Accessible sort indicator text for ascending order. |
| `SortDescendingText` | `string?` | Accessible sort indicator text for descending order. |
| `EditingItemId` | `string?` | Id of the item whose name is being renamed. |
| `RenameText` | `string?` | Current text of the rename editor. |
| `RenameError` | `string?` | Validation message for the rename editor. |
| `HasRenameError` | `bool` | Whether the rename editor currently shows an error. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `ContextRequested` | `EventHandler`-based routed event | Raised when the user requests a context menu for an item or empty space. |
| `DetailsColumnClicked` | `DetailsColumnClickedEventArgs` | Raised when a details header is clicked without starting a reorder drag. |
| `DetailsColumnReordered` | `DetailsColumnReorderedEventArgs` | Raised when a details header is dragged to a new position. |
| `DetailsColumnResized` | `DetailsColumnResizedEventArgs` | Raised when a header splitter drag finishes with a new width. |
| `DoubleTapped` | `EventHandler`-based routed event | Raised when an item is double-tapped or double-clicked. |
| `RenameCommitted` | `EventArgs` | Raised when Enter confirms the active inline rename edit. |
| `RenameCancelled` | `EventArgs` | Raised when Escape ends the active inline rename edit. |
| `RenameAbandoned` | `EventArgs` | Raised when focus leaving the editor ends the active inline rename edit. |
| `VirtualFileDragRequested` | `EventHandler<VirtualFileDragRequestedEventArgs<object>>` | Enables [virtual-file drag requests](virtual-file-drag-drop.md#item-controls) for the item under the press in any view mode. |

### Methods

| Method | Description |
| --- | --- |
| `FocusActiveControl()` | Moves keyboard focus to the active item view control. |
| `FocusRenameEditor()` | Focuses the inline rename editor when a rename is active. |

## BrowserDetailsColumn

| Property | Type | Description |
| --- | --- | --- |
| `Id` | `string?` | Stable column identifier reported by the column events. |
| `Header` | `string?` | Column header label. |
| `HeaderAlignment` | `HorizontalAlignment` | Alignment of the header cell. |
| `ValueAlignment` | `HorizontalAlignment` | Alignment of the value cells. |
| `ValuePath` | `string?` | Property path used to display a value from each item. |
| `ValueSelector` | `Func<object?, object?>?` | Custom value selector used instead of `ValuePath`. |
| `ValueBindingFactory` | `Func<IBinding>?` | Factory that builds a binding for the value cell. |
| `Width` | `GridLength` | Column width, including star sizing. |
| `MinWidth` | `double` | Minimum column width while resizing. |
| `IsRequired` | `bool` | Prevents the column from being hidden or removed. |
| `ShowsItemIcon` | `bool` | Shows the item icon in this column. |

## Usage

```csharp
using SkyCD.UI.Controls.Lists;

var view = new BrowserItemsView
{
    ItemsSource = items,
    ViewMode = BrowserViewMode.Details,
    IconConverter = iconConverter,
    StatusIconConverter = statusIconConverter,
    DetailsColumns =
    [
        new BrowserDetailsColumn
        {
            Id = "name",
            Header = "Name",
            ValuePath = "DisplayName",
            ShowsItemIcon = true,
            IsRequired = true,
            Width = new GridLength(2, GridUnitType.Star)
        },
        new BrowserDetailsColumn { Id = "type", Header = "Type", ValuePath = "DisplayType" },
        new BrowserDetailsColumn { Id = "size", Header = "Size", ValuePath = "DisplaySize" }
    ]
};
```

## View modes

Switch `ViewMode` between `Tiles`, `SmallIcons`, `LargeIcons`, `List` and `Details` to change layout without
recreating the view. Grid layouts use `BrowserGridItemWidth` and `BrowserGridItemHeight`; `IconConverter` supplies the
item icon and `StatusIconConverter` supplies an optional status badge.

## Details columns

Each `BrowserDetailsColumn` maps a property through `ValuePath` or `ValueSelector` and sizes itself with `Width`. Mark
the main name column with `IsRequired="True"` and `ShowsItemIcon="True"`. Handle `DetailsColumnClicked`,
`DetailsColumnReordered` and `DetailsColumnResized` to sort by a column or persist the user's column layout.

## Inline rename

Set `EditingItemId` to start renaming an item, bind `RenameText` to the editor, and set `RenameError` with
`HasRenameError="True"` when the name is rejected. `RenameCommitted`, `RenameCancelled` and `RenameAbandoned`
distinguish Enter, Escape and focus loss so the host can apply or discard the change.
