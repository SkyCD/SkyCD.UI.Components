# NumericUpDownControl

A numeric input styled for the SkyCD component set. It builds on Avalonia `NumericUpDown` and keeps range limits,
spinner buttons and keyboard stepping from the base control.

Namespace: `SkyCD.UI.Controls.Inputs`

![NumericUpDownControl](images/numeric-up-down.png)

## API

`NumericUpDownControl` adds no properties of its own. Use the inherited Avalonia `NumericUpDown` members, including:

| Property | Type | Description |
| --- | --- | --- |
| `Value` | `decimal?` | Current numeric value. |
| `Minimum` | `decimal` | Lowest accepted value. |
| `Maximum` | `decimal` | Highest accepted value. |
| `Increment` | `decimal` | Step used by the spinner buttons and arrow keys. |
| `FormatString` | `string?` | Format applied to the displayed value. |

`ValueChanged` reports edits made by typing or stepping.

## Usage

```xml
<inputs:NumericUpDownControl Width="140"
                              Minimum="0"
                              Maximum="100"
                              Value="{Binding Copies}" />
```

```csharp
using SkyCD.UI.Controls.Inputs;

var number = new NumericUpDownControl
{
    Minimum = 0,
    Maximum = 100,
    Value = 12,
    Width = 140
};

number.ValueChanged += (_, _) =>
{
    status.Text = "Value: " + (int)(number.Value ?? 0);
};
```

## Stepping and typing

Users can type a value directly or click the spinner buttons, and the up and down arrow keys step the value while the
control has focus. The value stays within `Minimum` and `Maximum`. Set `Increment` when the default step of one does not
match the unit, for example when stepping a size in blocks of eight.
