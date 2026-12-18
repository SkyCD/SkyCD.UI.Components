# DetailsListView

A simple list with a caller-supplied header and row template, built for compact details panes. It supports single and
multiple selection, a context menu and scroll-into-view.

Namespace: `SkyCD.UI.Controls.Lists`

![DetailsListView](images/details-list-view.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | Rows shown in the list. |
| `HeaderContent` | `object?` | Content shown in the fixed header area above the rows. |
| `RowTemplate` | `IDataTemplate?` | Template used to render each row. |
| `SelectedItem` | `object?` | First selected row, or `null`. |
| `SelectedItems` | `IList?` | All selected rows. |
| `ListContextMenu` | `ContextMenu?` | Context menu opened for the list. |
| `ListMinWidth` | `double` | Minimum width of the list area. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `DoubleTapped` | `EventHandler`-based routed event | Raised when a row is double-tapped or double-clicked. |

### Methods

| Method | Description |
| --- | --- |
| `ScrollIntoView(object item)` | Scrolls the list so the given item is visible. |

## Usage

```xml
<lists:DetailsListView ItemsSource="{Binding Files}"
                       SelectedItem="{Binding SelectedFile}"
                       ListContextMenu="{Binding ContextMenu}">
    <lists:DetailsListView.HeaderContent>
        <Grid ColumnDefinitions="2*,1.2*,1*" Margin="4,0,4,8">
            <TextBlock Grid.Column="0" Text="Name" FontWeight="SemiBold" />
            <TextBlock Grid.Column="1" Text="Type" FontWeight="SemiBold" />
            <TextBlock Grid.Column="2" Text="Size" FontWeight="SemiBold" />
        </Grid>
    </lists:DetailsListView.HeaderContent>
    <lists:DetailsListView.RowTemplate>
        <DataTemplate DataType="local:FileEntry">
            <Grid ColumnDefinitions="2*,1.2*,1*">
                <TextBlock Grid.Column="0" Text="{Binding Name}" />
                <TextBlock Grid.Column="1" Text="{Binding Type}" />
                <TextBlock Grid.Column="2" Text="{Binding Size}" />
            </Grid>
        </DataTemplate>
    </lists:DetailsListView.RowTemplate>
</lists:DetailsListView>
```

## Header cells

Use the shared `grid-cell`, `last` and `heading` classes on `Border` wrappers inside `HeaderContent` and row
templates so columns line up and dividers match `SkyGrid`. The header is a plain control, so any layout works as long
as its column definitions match the rows.

## Scrolling and selection

Call `ScrollIntoView(item)` after selecting an item from elsewhere, for example from search or keyboard navigation.
`SelectedItem` and `SelectedItems` update as the user selects rows, and `DoubleTapped` lets a host open the chosen
item.
