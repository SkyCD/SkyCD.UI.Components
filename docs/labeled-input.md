# LabeledInput

A form field wrapper that places a label above any editor control and optionally adds an action control beside it.
It carries the shared validation state and tooltip conventions used by the other labeled inputs.

Namespace: `SkyCD.UI.Controls.Inputs`

![LabeledInput](images/labeled-input.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the editor. |
| `Editor` | `Control?` | Editor control placed in the field body. |
| `Action` | `Control?` | Optional action control shown beside the editor. |
| `State` | `LabeledTextBoxState` | Validation state: `Normal`, `Error` or `Warning`. |
| `Tooltip` | `string?` | Help or validation message shown through the field tooltip. |
| `ErrorStateFromTooltip` | `IValueConverter` | Shared converter that maps an error presence to `LabeledTextBoxState.Error`. |

## Usage

```xml
<inputs:LabeledInput Label="Repository"
                     Tooltip="Repository name is already taken"
                     State="Error">
    <inputs:LabeledInput.Editor>
        <TextBox Text="{Binding RepositoryName}" />
    </inputs:LabeledInput.Editor>
    <inputs:LabeledInput.Action>
        <Button Content="Check" Classes="text-action" />
    </inputs:LabeledInput.Action>
</inputs:LabeledInput>
```

```csharp
using SkyCD.UI.Controls.Inputs;

var editor = new TextBox { Text = "skycd" };
var field = new LabeledInput
{
    Label = "Repository",
    Tooltip = "Repository name is already taken",
    State = LabeledTextBoxState.Error,
    Editor = editor,
    Action = new Button { Content = "Check", Classes = { "text-action" } }
};

editor.TextChanged += (_, _) =>
{
    var taken = editor.Text == "skycd";
    field.State = taken ? LabeledTextBoxState.Error : LabeledTextBoxState.Normal;
    field.Tooltip = taken ? "Repository name is already taken" : null;
};
```

## Validation states

`LabeledTextBoxState.Normal` shows the ordinary field appearance. `Error` marks the field red and `Warning` marks it
amber. Pair the state with a `Tooltip` that explains the problem, as the screenshot shows, so the message is available
on hover and to assistive technology.

## Fields with actions

Put a button or other control in `Action` when the field needs an inline command such as checking name availability.
The action sits on the same row to the right of the editor. For pickers that browse for a path, use `FilePicker` or
`FolderPicker`, which build on the same labeled field layout.
