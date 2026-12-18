# PropertiesList

A two-column property table for metadata dialogs and detail panels. Rows can be built from a dictionary or a list of
`PropertiesRow` values, and value cells can switch to an inline editor when the host requests it.

Namespace: `SkyCD.UI.Controls.Properties`

![PropertiesList](images/properties-list.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `PropertiesData` | `IReadOnlyDictionary<string, object?>?` | Key and value data converted into rows. |
| `Rows` | `IEnumerable?` | Explicit row source. Defaults to `PropertiesRows`. |
| `PropertiesRows` | `AvaloniaList<PropertiesRow>` | Mutable row collection exposed for code-behind access. |
| `RowsPanel` | `ITemplate<Panel?>?` | Template for the panel that hosts rows. |
| `PropertyHeader` | `string?` | Header above the property column. |
| `ValueHeader` | `string?` | Header above the value column. |
| `DescriptionRowHeader` | `string?` | Key of the single description row in `PropertiesData`, when the list has one. |
| `RowIsTabStop` | `bool` | Whether rows participate in tab navigation. Default is `true`. |
| `EditValueInPlace` | `bool` | Allows value cells to enter in-place editing. |
| `PropertyCellTemplate` | `IDataTemplate?` | Template for the property column cells. |
| `ValueCellTemplate` | `IDataTemplate?` | Template for the value column cells. |
| `SelectedItem` | `object?` | Currently selected row, or `null`. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `ValueCellEditRequested` | `PropertiesValueEditRequestedEventArgs` | Raised when a row asks to edit its value cell. The host owns the editor lifecycle. |
| `RowSelectionChanged` | `EventArgs` | Raised after the grid selection changes, so the host can commit an editor left behind. |

### Methods

| Method | Description |
| --- | --- |
| `FindValueEditor(object item)` | Returns the `TextBox` editor currently shown in the row's value cell, if any. |
| `FocusRow(object item, bool startEditing)` | Focuses a row and optionally starts editing its value. |
| `MoveEdit(object item, int direction)` | Moves editing focus to the neighbouring row. |

## PropertiesRow

`PropertiesRow(string Key, string Value, bool IsDescriptionRow = false, string? Hint = null,
bool IsCopyable = false, bool IsIconRow = false)` describes one row. `IsTextRow` is true for ordinary key/value rows;
`HasHint` reports whether `Hint` is set.

## Usage

```csharp
using SkyCD.UI.Controls.Properties;

var rows = new List<PropertiesRow>
{
    new("Format", "JPEG"),
    new("Dimensions", "1920 x 1080"),
    new("Size", "2.4 MB"),
    new("Camera", "Canon EOS R6")
};

var list = new PropertiesList
{
    PropertyHeader = "Property",
    ValueHeader = "Value",
    EditValueInPlace = true,
    Rows = rows
};
list.ValueCellEditRequested += (_, e) =>
{
    if (e.Item is PropertiesRow row)
    {
        list.FocusRow(row, startEditing: true);
    }
};
```

## In-place editing

Set `EditValueInPlace="True"` and handle `ValueCellEditRequested`. Provide a `ValueCellTemplate` that returns a
`TextBox` for the row being edited and a `TextBlock` otherwise, then call `FocusRow(row, startEditing: true)` to move
focus into it. The built-in helper `FindValueEditor(row)` locates the active editor when committing or cancelling.

## Copying values and hints

Set `Hint` to explain provenance and `IsCopyable="True"` when a value can be copied to the clipboard. Mark a single
descriptive row with `IsDescriptionRow="True"` and name its key in `DescriptionRowHeader` so the richer value surface
can localize the heading.
