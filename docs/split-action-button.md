# SplitActionButton

A two-part action button for commands with a main action and a secondary variant. The primary button runs the main
command; when the secondary action is visible, a split section beside it runs the secondary command.

Namespace: `SkyCD.UI.Controls.Actions`

![SplitActionButton](images/split-action-button.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `PrimaryContent` | `object?` | Content shown on the primary button, usually a short label. |
| `SecondaryContent` | `object?` | Content shown in the split section, such as a chevron or an icon. |
| `PrimaryCommand` | `ICommand?` | Command invoked when the primary button is clicked. |
| `PrimaryCommandParameter` | `object?` | Parameter passed to `PrimaryCommand`. |
| `SecondaryCommand` | `ICommand?` | Command invoked when the split section is clicked. |
| `SecondaryCommandParameter` | `object?` | Parameter passed to `SecondaryCommand`. |
| `PrimaryToolTip` | `string?` | Tooltip for the primary button. |
| `SecondaryToolTip` | `string?` | Tooltip for the split section. |
| `IsPrimaryEnabled` | `bool` | Enables or disables the primary button. |
| `IsSecondaryEnabled` | `bool` | Enables or disables the split section. |
| `IsSecondaryVisible` | `bool` | Shows or hides the split section. |
| `PrimarySizingLabels` | `IReadOnlyList<string>?` | Labels measured to reserve width for the primary button, so its width does not jump when the label changes. |

The rendered buttons are named `PrimaryActionButton` and `SecondaryActionButton`.

## Usage

```xml
<actions:SplitActionButton
    PrimaryContent="Save"
    SecondaryContent="Save a copy..."
    SecondaryToolTip="More save options"
    IsSecondaryVisible="True"
    PrimaryCommand="{Binding SaveCommand}"
    SecondaryCommand="{Binding SaveCopyCommand}" />
```

```csharp
using SkyCD.UI.Controls.Actions;

var button = new SplitActionButton
{
    PrimaryContent = "Save",
    SecondaryContent = "Save a copy...",
    SecondaryToolTip = "More save options",
    IsSecondaryVisible = true,
    PrimarySizingLabels = ["Save", "Saving..."],
    PrimaryCommand = new RelayCommand(_ => Save()),
    SecondaryCommand = new RelayCommand(_ => SaveCopy())
};
```

## Working with labels

Set `PrimaryContent` to plain text or any control. When the primary label changes between states, list the labels in
`PrimarySizingLabels` so the layout reserves room for the longest one and the neighbouring content stays in place.

## Visibility and state

Hide the split section with `IsSecondaryVisible="False"` when there is only one action. Bind `IsPrimaryEnabled` and
`IsSecondaryEnabled` to your view model when a command is temporarily unavailable. Tooltips are exposed separately
through `PrimaryToolTip` and `SecondaryToolTip`.
