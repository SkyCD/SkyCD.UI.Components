# VirtualizingWrapPanel

A virtualizing items panel that wraps items into rows or columns and reflows them as the available width or height
changes. It uses the Avalonia `VirtualizingPanel` infrastructure, so only visible items are realized.

Namespace: `SkyCD.UI.Controls.Lists`

![VirtualizingWrapPanel](images/virtualizing-wrap-panel.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Orientation` | `Orientation` | Primary wrap direction. With `Horizontal`, items lay out left to right and wrap onto new rows. |

`VirtualizingWrapPanel` derives from `VirtualizingPanel`, so `CanHorizontallyScroll`, `CanVerticallyScroll` and the
measure and arrange contract follow Avalonia's virtualizing panel rules.

## Usage

```xml
<ScrollViewer Width="340"
              Height="225"
              HorizontalScrollBarVisibility="Disabled"
              VerticalScrollBarVisibility="Auto">
    <ItemsControl ItemsSource="{Binding Photos}" Padding="2">
        <ItemsControl.ItemsPanel>
            <ItemsPanelTemplate>
                <lists:VirtualizingWrapPanel Orientation="Horizontal" />
            </ItemsPanelTemplate>
        </ItemsControl.ItemsPanel>
        <ItemsControl.ItemTemplate>
            <DataTemplate>
                <Border Width="102" Height="40" Margin="2"
                        CornerRadius="6" Background="#EEF2FF" BorderBrush="#C7D2FE" BorderThickness="1">
                    <TextBlock Text="{Binding}" FontSize="12"
                               HorizontalAlignment="Center" VerticalAlignment="Center" />
                </Border>
            </DataTemplate>
        </ItemsControl.ItemTemplate>
    </ItemsControl>
</ScrollViewer>
```

## Reflowing on width changes

With `Orientation="Horizontal"`, the panel fits as many items per row as the viewport width allows and creates more
rows as needed. When the width grows or shrinks, the same items regroup into fewer or more columns while the vertical
scroll position remains in the scroll host. Disable horizontal scrolling on the surrounding `ScrollViewer` so the
panel measures against the viewport width rather than its content.

## Panel sizing

The panel is driven by the item template's explicit size, such as the `Width` and `Height` on each item border. Give
items a fixed size so the panel can compute row and column counts before realizing off-screen containers. Use it as
the `ItemsPanel` of an `ItemsControl` or `ListBox`; the built-in `BrowserItemsView` grid layouts already use it.
