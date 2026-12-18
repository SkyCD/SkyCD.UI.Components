# AsyncThumbnailImage

An `Image` that loads its source asynchronously from an `IPreviewThumbnailProvider`. Only realized containers request
a thumbnail, so a virtualized list never loads more than what is on screen.

Namespace: `SkyCD.UI.Controls.Preview`

![AsyncThumbnailImage](images/async-thumbnail-image.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `ThumbnailKey` | `object?` | Item the thumbnail belongs to. When unset, the control uses its own `DataContext`. |
| `ThumbnailProvider` | `IPreviewThumbnailProvider?` | Provider that resolves a thumbnail for the key. |

`Source`, `Stretch`, `Width` and `Height` are inherited from `Image`.

## IPreviewThumbnailProvider

| Member | Description |
| --- | --- |
| `Task<IImage?> GetThumbnailAsync(object item, CancellationToken cancellationToken)` | Returns the thumbnail for `item`, or `null` when none is available. Respect the cancellation token. |

## Usage

```xml
<Grid>
    <Border Background="#E5E7EB">
        <TextBlock Text="No preview loaded"
                   HorizontalAlignment="Center"
                   VerticalAlignment="Center" />
    </Border>
    <preview:AsyncThumbnailImage Width="320"
                                 Height="170"
                                 Stretch="UniformToFill"
                                 ThumbnailProvider="{Binding ThumbnailProvider}"
                                 ThumbnailKey="{Binding}" />
</Grid>
```

```csharp
using SkyCD.UI.Controls.Preview;

public sealed class MyThumbnailProvider : IPreviewThumbnailProvider
{
    public async Task<IImage?> GetThumbnailAsync(object item, CancellationToken cancellationToken)
    {
        var bytes = await LoadThumbnailBytesAsync(item, cancellationToken);
        return bytes is null ? null : new Bitmap(new MemoryStream(bytes));
    }
}
```

## Loading and cancellation

The control starts collapsed, which lets a fallback icon or placeholder underneath stay visible. When the key or
provider changes it cancels the previous request and asks for the new thumbnail. A cancelled, failed or empty request
keeps the fallback visible, and the control also cancels loading when it leaves the visual tree. A delayed response
for an old key is ignored.

## Using in virtualized lists

Because requests start only when a container is realized, place `AsyncThumbnailImage` directly in an item template and
let `ThumbnailProvider` read from a cache. Bind `ThumbnailKey` to the item when the image does not inherit the item as
its `DataContext`.
