# SkyGrid

A compact, selectable table with a fixed header and virtualized rows. It inherits Avalonia `ListBox` and adds a
`Header` control above the rows. Optional attributes turn the same control into a details list or an editable
key/value property table, so one type covers a plain table, a details pane and a metadata dialog.

Namespace: `SkyCD.UI.Controls.Grids`

![SkyGrid](images/sky-grid.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Header` | `Control?` | Control pinned above the rows, usually a `Grid` matching the item template's columns. |
| `SelectedItemsSource` | `IList?` | Two-way mirror of the selected rows for hosts that bind a multiple selection. |
| `TypeToSelect` | `bool` | Selects the row whose item `Name` starts with the typed text. |
| `RowIsTabStop` | `bool` | Whether rows participate in tab navigation. Default is `true`. |
| `PropertiesData` | `IReadOnlyDictionary<string, object?>?` | Key and value pairs converted into property rows. Setting it turns the grid into a property table. |
| `PropertyHeader` | `string?` | Header above the property column. |
| `ValueHeader` | `string?` | Header above the value column. |
| `DescriptionRowHeader` | `string?` | Key of the single description row in `PropertiesData`, when the table has one. |
| `EditValueInPlace` | `bool` | Lets a value cell edit in place: a click on the cell or keyboard focus on its row opens the editor. |
| `PropertyCellTemplate` | `IDataTemplate?` | Template for the property column cells. |
| `ValueCellTemplate` | `IDataTemplate?` | Template for the value column cells. |

`ItemsSource`, `SelectedItem`, `SelectedItems`, `SelectionMode` and the rest of the `ListBox` API are inherited.
When `SelectionMode` allows more than one row, `Ctrl+A` selects everything.

### Events

| Event | Type | Description |
| --- | --- | --- |
| `ValueCellEditRequested` | `PropertiesValueEditRequestedEventArgs` | Raised when a row asks to edit its value cell. The host owns the editor lifecycle. |
| `RowSelectionChanged` | `EventArgs` | Raised after the grid selection changes, so the host can commit an editor left behind. |
| `VirtualFileDragRequested` | `EventHandler<VirtualFileDragRequestedEventArgs<object>>` | Enables [virtual-file drag requests](virtual-file-drag-drop.md#item-controls) for the pressed row when `CanReorderRows` is disabled. |

### Methods

| Method | Description |
| --- | --- |
| `FindValueEditor(object item)` | Returns the `TextBox` editor currently shown in the row's value cell, if any. |
| `FocusRow(object item, bool startEditing)` | Focuses a row and optionally starts editing its value. |
| `MoveEdit(object item, int direction)` | Moves editing focus to the neighbouring row. |

## Style classes

| Class | Applied to | Effect |
| --- | --- | --- |
| `grid-cell` | Cell borders in rows and headers | Shared cell padding, border and alignment. |
| `last` | The trailing cell of a row or header | Removes the trailing divider. |
| `heading` | Header cells | Header text and background treatment. |
| `grid-editor` | In-cell editing controls | Compact editor sizing inside a row. |
| `invalid` | An editor with an invalid value | Error border and message color. |

## Usage

```csharp
using SkyCD.UI.Controls.Grids;

var header = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,1*,1*") };
header.Children.Add(Cell(Heading("Name"), 0, heading: true));
header.Children.Add(Cell(Heading("Kind"), 1, heading: true));
header.Children.Add(Cell(Heading("Size"), 2, last: true, heading: true));

var grid = new SkyGrid
{
    Header = header,
    ItemsSource = rows,
    ItemTemplate = new FuncDataTemplate<GridRow>((row, _) =>
    {
        var line = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,1*,1*") };
        var editor = new TextBox
        {
            Text = row.Name,
            Classes = { "grid-editor" },
            VerticalAlignment = VerticalAlignment.Center
        };
        line.Children.Add(Cell(editor, 0));
        line.Children.Add(Cell(new TextBlock { Text = row.Kind }, 1));
        line.Children.Add(Cell(new TextBlock { Text = row.Size }, 2, last: true));
        return line;
    })
};

static Border Cell(Control content, int column, bool last = false, bool heading = false)
{
    var border = new Border { Classes = { "grid-cell" }, Child = content };
    if (last) border.Classes.Add("last");
    if (heading) border.Classes.Add("heading");
    Grid.SetColumn(border, column);
    return border;
}
```

## Inline editing and validation

Place an editor such as `TextBox` in a cell and give it the `grid-editor` class. Add `invalid` while the value fails
validation and attach an explanation with `ToolTip.SetTip`. Remove the class when the value becomes valid, as shown in
`SkyGrid` usage where `cover?.png` is corrected to `cover.png`.

## Details list behavior

Focusing a control inside a row selects that row, so keyboard and pointer focus stay aligned. Rows are virtualized;
keep item templates lightweight.

For details panes, set `Classes="details"` for the compact row look and `TypeToSelect` for type-ahead selection. Bind
`SelectedItemsSource` when the host keeps its own selected-rows collection, and use the inherited `ListBox` API for
context menus and `ScrollIntoView(item)`.

## Property table behavior

Assign `PropertiesData` to render a two-column key/value table. When `Header` and `ItemTemplate` are not set, the grid
builds both from `PropertyHeader` and `ValueHeader`. Name one key in `DescriptionRowHeader` to mark the descriptive
row, and give a row a `Hint` when its value needs provenance.

Set `EditValueInPlace` and handle `ValueCellEditRequested`. Provide a `ValueCellTemplate` that returns a `TextBox` for
the row being edited and a `TextBlock` otherwise, then call `FocusRow(row, startEditing: true)` to move focus into it.
`FindValueEditor(row)` locates the active editor when committing or cancelling, and `MoveEdit` walks to the next row.

```csharp
var table = new SkyGrid
{
    PropertyHeader = "Property",
    ValueHeader = "Value",
    EditValueInPlace = true,
    PropertiesData = new Dictionary<string, object?>
    {
        ["Format"] = "JPEG",
        ["Dimensions"] = "1920 x 1080",
        ["Description"] = "Catalog cover image"
    },
    DescriptionRowHeader = "Description"
};
table.ValueCellEditRequested += (_, e) =>
{
    if (e.Item is PropertiesRow row)
    {
        table.FocusRow(row, startEditing: true);
    }
};
```

`PropertiesRow` describes one rendered row:
`PropertiesRow(string Key, string Value, bool IsDescriptionRow = false, string? Hint = null, bool IsCopyable = false,
bool IsIconRow = false)`. `IsTextRow` is true for ordinary key/value rows and `HasHint` reports whether `Hint` is set.