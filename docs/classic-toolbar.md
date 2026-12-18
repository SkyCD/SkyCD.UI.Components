# ClassicToolbar

A command bar with classic desktop toolbar behaviour. It hosts buttons and separators, supports checkable view
toggles and can be dragged to dock at a different row or offset.

Namespace: `SkyCD.UI.Controls.Toolbars`

![ClassicToolbar](images/classic-toolbar.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Items` | `AvaloniaList<IClassicToolbarItem>` | Items shown in the toolbar: `ClassicToolbarButton` and `ClassicToolbarSeparator`. |
| `TopDock` | `ToolbarDockPanel?` | Upper dock panel used while dragging the toolbar. |
| `BottomDock` | `ToolbarDockPanel?` | Lower dock panel used while dragging the toolbar. |
| `DockOffset` | `double` | Horizontal offset of the toolbar within its dock row. |
| `DockRow` | `int` | Dock row the toolbar occupies. |
| `DragHandle` | `Control` | Handle that starts a dock drag. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `DockDropped` | `Action`-based event handler | Raised after the toolbar is dropped at a new dock position. |

### Methods

| Method | Description |
| --- | --- |
| `SetCheckedState(string commandId, bool isChecked)` | Updates the checked state of the button with the given `CommandId` in place. |

## ClassicToolbarButton

| Property | Type | Description |
| --- | --- | --- |
| `Text` | `string?` | Button label. Ampersand mnemonics such as `&New` are converted to Avalonia underscore mnemonics. |
| `ImageSrc` | `IImage?` | Icon shown beside or instead of the label. |
| `CommandId` | `string?` | Stable identifier used by `SetCheckedState` and by host command routing. |
| `Description` | `string?` | Accessible description for the button. |
| `IsToggle` | `bool` | Marks the command as a checkable toggle. |
| `IsChecked` | `bool` | Current checked state of a toggle command. |

`ClassicToolbarButton` inherits `Button`, so `Command`, `CommandParameter` and the `Click` event work as usual.
`ClassicToolbarSeparator` inherits `Separator` and draws a divider between groups. Both implement
`IClassicToolbarItem`.

## Usage

```csharp
using SkyCD.UI.Controls.Toolbars;

var toolbar = new ClassicToolbar();
var hidden = new ClassicToolbarButton
{
    Text = "Hidden",
    CommandId = "hidden",
    IsToggle = true,
    Description = "Show hidden files"
};
hidden.Click += (_, _) =>
{
    hidden.IsChecked = !hidden.IsChecked;
    toolbar.SetCheckedState("hidden", hidden.IsChecked);
};

toolbar.Items.Add(new ClassicToolbarButton { Text = "New", CommandId = "new" });
toolbar.Items.Add(new ClassicToolbarButton { Text = "Open", CommandId = "open" });
toolbar.Items.Add(new ClassicToolbarSeparator());
toolbar.Items.Add(hidden);
```

```xml
<toolbars:ClassicToolbar HorizontalAlignment="Stretch">
    <toolbars:ClassicToolbarButton Text="New" CommandId="new" Command="{Binding NewCommand}" />
    <toolbars:ClassicToolbarButton Text="Open" CommandId="open" Command="{Binding OpenCommand}" />
    <toolbars:ClassicToolbarSeparator />
    <toolbars:ClassicToolbarButton Text="Hidden" CommandId="hidden" IsToggle="True" />
</toolbars:ClassicToolbar>
```

## Toggle state

Set `IsToggle="True"` for view toggles such as hidden files or details mode. When the same command can also change
from a menu item or shortcut, call `SetCheckedState(commandId, isChecked)` so the rendered button updates without
rebuilding the toolbar. Toggle buttons expose a checkable automation state; regular buttons stay invoke-only.

## Docking

Place the toolbar in a layout that provides `TopDock` and `BottomDock` panels and assign a `DragHandle`. The toolbar
reports `DockRow` and `DockOffset` after a drop and raises `DockDropped`, so the host can persist the chosen layout.
