# CircularProgress

A ring-shaped progress indicator for determinate or incremental work.

Namespace: `SkyCD.UI.Controls.Progress`

![CircularProgress](images/circular-progress.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Minimum` | `double` | Minimum value of the range. |
| `Maximum` | `double` | Maximum value of the range. |
| `Value` | `double` | Current value, between `Minimum` and `Maximum`. |
| `Ratio` | `double` | Read-only fraction of the ring that is filled. |
| `StrokeThickness` | `double` | Thickness of the progress ring. |

## Usage

```xml
<progress:CircularProgress
    Width="140"
    Height="140"
    StrokeThickness="12"
    Minimum="0"
    Maximum="100"
    Value="{Binding ProgressValue}" />
```

```csharp
using SkyCD.UI.Controls.Progress;

var ring = new CircularProgress
{
    Width = 140,
    Height = 140,
    StrokeThickness = 12,
    Value = 0
};

foreach (var value in new[] { 12, 28, 45, 63, 78, 90, 100 })
{
    ring.Value = value;
}
```

## Showing progress

Give the control an explicit square size, as the ring is drawn inside the control bounds. `Value` can be updated
frequently without replacing the control. `Ratio` is computed from `Value`, `Minimum` and `Maximum` and can be read
or bound when another element needs the same fraction.
