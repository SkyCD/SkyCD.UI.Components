# MultiSelectDropdown

A dropdown for choosing several options from a filterable list, with an icon picker mode for choosing a single icon
from a keyed icon catalog.

Namespace: `SkyCD.UI.Controls.Selectors.MultiSelectDropdown`

![MultiSelectDropdown](images/multi-select-dropdown.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `ItemsSource` | `IEnumerable<MultiSelectOptionItem>?` | Options shown in the list. Each item exposes `Label` and `IsSelected`. |
| `PlaceholderText` | `string?` | Text shown when nothing is selected. Default is `Select...`. |
| `IsSingleSelect` | `bool` | Limits selection to one option. |
| `GroupSelections` | `bool` | Splits the open list into selected and available groups. |
| `SelectedCountFormat` | `string` | Format for the selection summary. Default is `{0} selected`. |
| `SelectedGroupText` | `string` | Heading for the selected group. Default is `Selected`. |
| `AvailableGroupText` | `string` | Heading for the available group. Default is `Available`. |
| `IsIconPicker` | `bool` | Switches the dropdown to the icon picker surface. |
| `IconKeys` | `IReadOnlyList<string>?` | Catalog of icon keys offered by the icon picker. |
| `SelectedIconKey` | `string?` | Chosen icon key in icon picker mode. Two-way by default. |
| `IconSearchText` | `string` | Placeholder for the icon filter. Default is `Search icons`. |
| `ShowItemLabels` | `bool` | Shows labels beside icon tiles. Default is `true`. |
| `ItemPreviewTemplate` | `IDataTemplate?` | Template for selected item chips in the picker. |
| `ItemTileTemplate` | `IDataTemplate?` | Template for tiles in the picker grid. |

The inline filter box is named `InlineSearchTextBox` and the toggle uses a `DropdownChevron`.

## MultiSelectOptionItem

`MultiSelectOptionItem` notifies on `IsSelected` and `Label` changes, so bind or subscribe to `PropertyChanged` on each
item to observe user selections.

## Usage

```xml
<selectors:MultiSelectDropdown Width="320"
                               PlaceholderText="Select columns"
                               ItemsSource="{Binding ColumnOptions}"
                               GroupSelections="True" />
```

```csharp
using SkyCD.UI.Controls.Selectors.MultiSelectDropdown;

var options = new List<MultiSelectOptionItem>
{
    new() { Label = "Name" },
    new() { Label = "Dimensions" },
    new() { Label = "Camera" },
    new() { Label = "License" }
};

var dropdown = new MultiSelectDropdown
{
    Width = 320,
    ItemsSource = options,
    PlaceholderText = "Select columns"
};
```

## Selection summary and grouping

When no option is selected, `PlaceholderText` is shown; after selection the control shows the chosen labels or a
count formatted with `SelectedCountFormat`. Set `GroupSelections="True"` to place selected options in a `Selected`
group above the `Available` options, which makes long lists easier to scan. `IsSingleSelect="True"` turns the control
into a radio-style chooser.

## Icon picker mode

Set `IsIconPicker="True"` and supply `IconKeys` to replace the checkbox list with a searchable grid of icon tiles. The
chosen key is available in `SelectedIconKey`. Use `ShowItemLabels="False"` for a compact tile grid, and
`ItemTileTemplate` or `ItemPreviewTemplate` to customize how tiles and selected chips are rendered. Localize
`IconSearchText`, `SelectedGroupText` and `AvailableGroupText` for non-English hosts.
