# ToolbarConfigurator

A two-list toolbar editor for choosing which commands appear on a toolbar, ordering them and adding separators.
Available commands show an icon, label and category; the configured list shows icons and labels or a divider line for
separators. Action buttons and drag and drop move entries between the lists.

Namespace: `SkyCD.UI.Controls.Toolbars`

![ToolbarConfigurator](images/toolbar-configurator.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `AvailableButtons` | `AvaloniaList<ToolbarConfiguratorItem>` | Commands offered to the user. The collection accepts command items and separators. |
| `ConfiguredButtons` | `AvaloniaList<ToolbarConfiguratorItem>` | Current toolbar layout. Commands show their icon and label; separators render as a divider line. |
| `AvailableHeader` | `string` | Header above the available list. Default is `Commands`. |
| `ConfiguredHeader` | `string` | Header above the configured list. Default is `Toolbar buttons`. |
| `AddText` | `string` | Name and tooltip for Add. Default is `Add`. |
| `RemoveText` | `string` | Name and tooltip for Remove, also shown while dragging an entry over the removal area. Default is `Remove`. |
| `AddSeparatorText` | `string` | Name and tooltip for Add separator. Default is `Add separator`. |
| `MoveUpText` | `string` | Name and tooltip for Move up. Default is `Move up`. |
| `MoveDownText` | `string` | Name and tooltip for Move down. Default is `Move down`. |
| `ResetText` | `string` | Name and tooltip for Reset. Default is `Reset`. |
| `SeparatorText` | `string` | Accessible label assigned to separators created by Add separator. Default is `Separator`. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `ResetRequested` | `EventHandler` | Raised when Reset is clicked. The host restores its default layout. |

## ToolbarConfiguratorItem

Both collections use the same item type, so separators can be offered alongside commands.

| Property | Type | Description |
| --- | --- | --- |
| `Id` | `string?` | Stable command identifier. Available and configured commands with the same `Id` (case-insensitive) match, so a command cannot be added twice. |
| `Label` | `string` | Row text and accessible name. |
| `Category` | `string?` | Secondary text shown under the label in the available list. |
| `Icon` | `IImage?` | Icon shown in both lists and in the drag preview. |
| `IsSeparator` | `bool` | Marks the entry as a separator. |
| `IsInToolbar` | `bool` | Maintained by the control for items in `AvailableButtons`; true when a matching command is already configured. |

Use `ToolbarConfiguratorItem.Separator(string label = "Separator")` to create a separator.

## Usage

```csharp
using SkyCD.UI.Controls.Toolbars;

var configurator = new ToolbarConfigurator();
var newCommand = new ToolbarConfiguratorItem { Id = "new", Label = "New", Category = "File" };
var openCommand = new ToolbarConfiguratorItem { Id = "open", Label = "Open", Category = "File" };

configurator.AvailableButtons.Add(newCommand);
configurator.AvailableButtons.Add(openCommand);
configurator.AvailableButtons.Add(ToolbarConfiguratorItem.Separator());
configurator.ConfiguredButtons.Add(newCommand);
configurator.ConfiguredButtons.Add(ToolbarConfiguratorItem.Separator());
configurator.ConfiguredButtons.Add(openCommand);

configurator.ResetRequested += (_, _) =>
{
    configurator.ConfiguredButtons.Clear();
    configurator.ConfiguredButtons.Add(newCommand);
    configurator.ConfiguredButtons.Add(ToolbarConfiguratorItem.Separator());
    configurator.ConfiguredButtons.Add(openCommand);
};
```

```xml
<toolbars:ToolbarConfigurator x:Name="ToolbarEditor" />
```

## Actions

- **Add** places the selected available item after the selected configured entry, or at the end when nothing is
  selected. The new entry becomes selected and a command cannot be configured twice, whether it is the same item or
  shares its `Id`. Selecting a separator adds another separator entry.
- **Remove** deletes the selected configured entry and selects the nearest remaining row.
- **Add separator** inserts a separator after the selected entry using `SeparatorText` as its label. It is disabled
  while the configured list is empty.
- **Move up** and **Move down** reorder the selected entry and keep it selected.
- **Reset** raises `ResetRequested`. A replacement layout added by the handler selects its first entry automatically.
- Double-clicking an available item adds it.

Actions that cannot run are disabled; tooltips stay visible on disabled action buttons.

## Drag and drop

Drag an available command into the configured list to insert it, drag a configured entry to reorder it, or drag a
configured entry onto the available list to remove it. An insertion marker shows where the entry lands and a removal
marker appears over the available list. A preview follows the pointer. Press Escape or deactivate the window to cancel
the drag.

## Host integration

Set the label properties to localized text; the control references no translation service. `ConfiguredButtons` is the
source of truth for persistence: read it after edits or subscribe to its collection changes. Separators may appear in
either collection, and only non-separator items are matched by `Id`. When an available command is added, the configured
list reuses that same item object, so changes to `IsInToolbar` are visible to both lists. A host that stores its own
entries can pre-populate `ConfiguredButtons` with separate items carrying the same `Id`.
