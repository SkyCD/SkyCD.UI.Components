# LabeledSelect

A labeled dropdown selector with optional search input, multi-select and clear button. Options can be supplied
directly as `SelectOption` values or as a plain `ItemsSource` whose labels come from a binding.

Namespace: `SkyCD.UI.Controls.Inputs`

![LabeledSelect](images/labeled-select.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the selector. |
| `Tooltip` | `string?` | Help or validation message shown through the field tooltip. |
| `State` | `LabeledTextBoxState` | Validation state: `Normal`, `Error` or `Warning`. |
| `Options` | `IEnumerable<SelectOption>?` | Explicit options with label, value and optional group heading. |
| `ItemsSource` | `IEnumerable?` | Items shown when explicit `Options` are absent. |
| `DisplayMemberBinding` | `BindingBase?` | Binding that evaluates the display label for items from `ItemsSource`. |
| `SelectedIndex` | `int` | Zero-based selection for index-backed single selectors, or `-1` when empty. |
| `SelectedValue` | `object?` | Selected option value in single-select mode. |
| `SelectedValues` | `IReadOnlyList<object>?` | Selected values in multiple mode. User changes publish a new list. |
| `Multiple` | `bool` | Enables checkbox selection of several options. |
| `Clearable` | `bool` | Shows a clear button when a value is selected. |
| `ClearText` | `string` | Accessible label for the clear button. Default is `Clear`. |
| `PlaceholderText` | `string?` | Text shown when nothing is selected. |
| `SearchText` | `string` | Placeholder for the filter input when `UseInput` is enabled. Default is `Search`. |
| `UseInput` | `bool` | Lets the user type a query in the selector to filter the open option list. |
| `ErrorStateFromTooltip` | `IValueConverter` | Shared converter that maps an error presence to `LabeledTextBoxState.Error`. |

## SelectOption

`SelectOption(string Label, object? Value, string? Group = null)` is the explicit option record. When `Group` is set,
the open list shows a heading for each group.

## Usage

```xml
<inputs:LabeledSelect Label="Hidden entries"
                      PlaceholderText="Choose an option"
                      Clearable="True"
                      SelectedValue="{Binding HiddenEntriesMode}">
    <inputs:LabeledSelect.Options>
        <inputs:SelectOption Label="Skip hidden" Value="skip" />
        <inputs:SelectOption Label="Include all" Value="all" />
    </inputs:LabeledSelect.Options>
</inputs:LabeledSelect>
```

```csharp
using SkyCD.UI.Controls.Inputs;

var field = new LabeledSelect
{
    Label = "Hidden entries",
    PlaceholderText = "Choose an option",
    Clearable = true,
    Options =
    [
        new("Skip hidden", 1),
        new("Include all", 2),
        new("Show only visible", 3)
    ]
};

field.PropertyChanged += (_, e) =>
{
    if (e.Property == LabeledSelect.SelectedValueProperty)
    {
        Console.WriteLine($"Selected: {field.SelectedValue ?? "none"}");
    }
};
```

## Multiple selection

Set `Multiple="True"` to render checkboxes in the open list. Read `SelectedValues` for the chosen values; each user
change publishes a new list. `PlaceholderText` shows until at least one value is selected.

## Filtering options

Set `UseInput="True"` when the list is long. The selector becomes a text input while the popup is open and filters
options by label as the user types. Use `SearchText` to localize the filter placeholder.

## Validation and clearing

Enable `Clearable` to show a clear button that resets the selection. Set `State` and `Tooltip` on the field the same
way as `LabeledInput`, including `Warning` for accepted but discouraged values.
