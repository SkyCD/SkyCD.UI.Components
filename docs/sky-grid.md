# SkyGrid

A compact, selectable table with a fixed header and virtualized rows. It inherits Avalonia `ListBox` and adds a
`Header` control above the rows.

Namespace: `SkyCD.UI.Controls.Grids`

![SkyGrid](images/sky-grid.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Header` | `Control?` | Control pinned above the rows, usually a `Grid` matching the item template's columns. |

`ItemsSource`, `SelectedItem`, `SelectedItems`, `SelectionMode` and the rest of the `ListBox` API are inherited.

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

## Selection and focus

Focusing a control inside a row selects that row, so keyboard and pointer focus stay aligned. Rows are virtualized;
keep item templates lightweight.
