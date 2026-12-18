# ExpansionItem

A collapsible section that shows a header and reveals its content when expanded. It builds on the Avalonia
`Expander` control and adds the library look, a localized toggle tooltip and shared spacing.

Namespace: `SkyCD.UI.Controls.Disclosure`

![ExpansionItem](images/expansion-item.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Header` | `object?` | Header content shown in the toggle bar (inherited from `Expander`). |
| `Content` | `object?` | Content revealed while the section is expanded (inherited from `Expander`). |
| `ToggleToolTip` | `string?` | Tooltip for the expand/collapse toggle. |
| `IsExpanded` | `bool` | Whether the section is open (inherited from `Expander`). |

## Usage

```xml
<disclosure:ExpansionItem Header="Advanced settings"
                          ToggleToolTip="Show or hide advanced settings">
    <StackPanel Spacing="8">
        <CheckBox Content="Include hidden files" />
        <CheckBox Content="Verify checksums after import" IsChecked="True" />
    </StackPanel>
</disclosure:ExpansionItem>
```

```csharp
using SkyCD.UI.Controls.Disclosure;

var item = new ExpansionItem
{
    Header = "Advanced settings",
    ToggleToolTip = "Show or hide advanced settings",
    Content = new StackPanel
    {
        Spacing = 8,
        Children =
        {
            new CheckBox { Content = "Include hidden files" },
            new CheckBox { Content = "Verify checksums after import", IsChecked = true }
        }
    }
};
```

## Expanded state

The section starts collapsed unless `IsExpanded="True"` is set. Handle the inherited `Expanding` and `Collapsed`
events, or bind `IsExpanded` two-way, when a host needs to react to or drive the open state.
