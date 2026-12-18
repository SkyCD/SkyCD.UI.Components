# SearchTextBox

A text box with a search icon for filtering lists and catalogs. It inherits Avalonia `TextBox`, so `Text`,
`PlaceholderText` and `TextChanged` work as usual.

Namespace: `SkyCD.UI.Controls.SearchTextBox`

![SearchTextBox](images/search-text-box.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `ShowSearchIcon` | `bool` | Shows or hides the leading search icon. |

`Text`, `PlaceholderText`, `TextChanged` and the rest of the `TextBox` API are inherited.

## Usage

```xml
<search:SearchTextBox PlaceholderText="Search files"
                      Text="{Binding Query}"
                      ShowSearchIcon="True" />
```

```csharp
using SkyCD.UI.Controls.SearchTextBox;

var search = new SearchTextBox
{
    PlaceholderText = "Search files",
    Width = 300
};
search.TextChanged += (_, _) => Filter(search.Text ?? string.Empty);

void Filter(string query)
{
    foreach (var row in fileRows)
    {
        row.IsVisible = string.IsNullOrEmpty(query)
            || row.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
    }
    emptyMessage.IsVisible = fileRows.All(row => !row.IsVisible);
}
```

## Filtering a list

Update the list from `TextChanged` and show an empty-state message when nothing matches. Because filtering runs on
each keystroke, combine it with an ordinary row container for short lists or with `VirtualizingWrapPanel` or
`BrowserItemsView` when the collection is large. The control is also used inside `MultiSelectDropdown` filtering.
