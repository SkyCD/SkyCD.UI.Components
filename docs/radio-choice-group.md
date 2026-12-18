# RadioChoiceGroup

A labeled vertical group of radio buttons that scopes exclusive selection to one choice.

Namespace: `SkyCD.UI.Controls.Inputs`

![RadioChoiceGroup](images/radio-choice-group.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Label shown above the group of choices. |
| `Options` | `Controls` | Child controls rendered in the group, usually `RadioButton` instances. Also the XAML content property. |

## Usage

```xml
<inputs:RadioChoiceGroup Label="Sort files by">
    <RadioButton Content="Name" IsChecked="True" GroupName="sort" />
    <RadioButton Content="Date modified" GroupName="sort" />
    <RadioButton Content="File size" GroupName="sort" />
</inputs:RadioChoiceGroup>
```

```csharp
using SkyCD.UI.Controls.Inputs;

var group = new RadioChoiceGroup
{
    Label = "Sort files by",
    Options =
    {
        new RadioButton { Content = "Name", IsChecked = true, GroupName = "sort" },
        new RadioButton { Content = "Date modified", GroupName = "sort" },
        new RadioButton { Content = "File size", GroupName = "sort" }
    }
};
```

## Selection handling

The group does not own a selected-value property; each `RadioButton` keeps its own `IsChecked` state. Give every
radio in the group the same `GroupName`, as the examples show, so selection is scoped to this control and does not
interfere with other radio groups in the window. Handle `IsChecked` changes, bind each button to a view model
property, or read the checked button's content or tag when the user changes the choice.
