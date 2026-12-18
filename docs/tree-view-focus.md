# TreeViewFocus

Helper methods for focusing items in an Avalonia `TreeView`, including items whose containers are not realized yet.

Namespace: `SkyCD.UI.Controls.Tree`

![TreeViewFocus](images/tree-view-focus.png)

## API

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `FindContainer(TreeView treeView, object item)` | `TreeViewItem?` | Returns the realized container for `item`, or `null` when it is not in the visual tree yet. |
| `FocusItem(TreeView treeView, object item)` | `bool` | Expands and scrolls to the item as needed, then focuses its container. Returns whether focus moved. |

## Usage

```csharp
using SkyCD.UI.Controls.Tree;

void Reveal(TreeNode node)
{
    tree.SelectedItem = node;
    var container = TreeViewFocus.FindContainer(tree, node);
    if (!TreeViewFocus.FocusItem(tree, node))
    {
        statusText.Text = "Container not realized";
    }
}
```

```xml
<Button Content="Focus cover.png" Click="OnReveal" HorizontalAlignment="Left" />
<TreeView x:Name="tree" ItemsSource="{Binding Nodes}" />
```

## When containers are virtualized

A `TreeView` creates row containers only for items inside the visible area and inside expanded parents. Call
`FindContainer` when you need the container itself, for example to read its bounds, and `FocusItem` when the goal is
keyboard focus. `FocusItem` returns `false` if the item could not be brought into view, which lets the caller show a
message instead of assuming focus moved.
