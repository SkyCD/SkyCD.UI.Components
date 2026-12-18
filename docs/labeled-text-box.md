# LabeledTextBox

A text box with a built-in label, tooltip and validation state. It inherits Avalonia `TextBox`, so text, placeholder,
selection, undo and keyboard behaviour are unchanged.

Namespace: `SkyCD.UI.Controls.Inputs`

![LabeledTextBox](images/labeled-text-box.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the text box. |
| `Tooltip` | `string?` | Help or validation message shown through the field tooltip. |
| `State` | `LabeledTextBoxState` | Validation state: `Normal`, `Error` or `Warning`. |
| `ErrorStateFromTooltip` | `IValueConverter` | Shared converter that maps an error presence to `LabeledTextBoxState.Error`. |

`Text`, `PlaceholderText`, `TextChanged`, `Watermark` and the rest of the `TextBox` API are inherited.

## Usage

```xml
<inputs:LabeledTextBox Label="Catalog name"
                       Tooltip="Spaces slow down search"
                       State="Warning"
                       Text="{Binding CatalogName}" />
```

```csharp
using SkyCD.UI.Controls.Inputs;

var box = new LabeledTextBox
{
    Label = "Catalog name",
    Tooltip = "Spaces slow down search",
    State = LabeledTextBoxState.Warning,
    Text = "My Catalog"
};

box.TextChanged += (_, _) =>
{
    var text = box.Text ?? string.Empty;
    if (text.Contains(' '))
    {
        box.State = LabeledTextBoxState.Warning;
        box.Tooltip = "Spaces slow down search";
    }
    else if (text.Length == 0)
    {
        box.State = LabeledTextBoxState.Error;
        box.Tooltip = "Catalog name is required";
    }
    else
    {
        box.State = LabeledTextBoxState.Normal;
        box.Tooltip = null;
    }
};
```

## Validation states

Use `Warning` for input that is accepted but discouraged, and `Error` for input that must be corrected. Keep
`Tooltip` in sync with `State` so the reason is visible when the user hovers the field. `LabeledTextBoxState` is the
same enum used by `LabeledInput` and `LabeledSelect`.
