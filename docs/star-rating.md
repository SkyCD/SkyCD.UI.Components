# StarRatingControl

A five-star rating control with pointer hover preview, keyboard stepping and locale-ready value text.

Namespace: `SkyCD.UI.Controls.Rating`

![StarRatingControl](images/star-rating.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Value` | `float` | Current rating from 0 to 5, where 0 is unrated. |
| `StarSize` | `double` | Side of one star in device-independent pixels. Default is `18`. |
| `FillLevel` | `int` | Number of stars drawn filled right now, including any pointer hover preview. |
| `Stars` | `IReadOnlyList<StarRatingCell>` | Star cells used for rendering. |
| `RatingName` | `string` | Accessible name of the control. Default is `Rating:`. |
| `RatingValueFormat` | `string` | Format for value text. Default is `{0} of {1} stars`. |
| `StarNameFormat` | `string` | Format for one star's accessible name. Default is `{0} stars`. |
| `UnratedText` | `string` | Text used when the value is 0. Default is `Not rated`. |

### Events

| Event | Type | Description |
| --- | --- | --- |
| `ValueSubmitted` | `RoutedEventArgs` | Raised after a keyboard, pointer or automation change to `Value`. |

### Methods

| Method | Description |
| --- | --- |
| `ApplyValue(float value)` | Sets the rating as a user change and raises `ValueSubmitted`. |
| `ApplyHover(int starIndex)` | Previews stars 1 through `starIndex`; 0 ends the preview. |
| `ApplyStarClick(int starIndex)` | Applies a click on the 1-based star and returns whether it was applied. |
| `ApplyKey(Key key, KeyModifiers modifiers)` | Applies a rating keyboard command. Returns whether the key was handled. |
| `GetValueText(float value)` | Returns `UnratedText` for 0, otherwise `RatingValueFormat` filled with the value and 5. |
| `GetStarText(int starIndex)` | Returns the accessible name for a 1-based star. |
| `GetStarAt(Point point)` | Returns the star index under a point in control coordinates. |
| `CreateStarGeometry(Rect bounds)` | Builds the vector star outline inside the given bounds. |
| `GetValueForKey(int currentValue, Key key, KeyModifiers modifiers)` | Returns the value a key produces, or `null` for non-rating keys. |
| `GetValueForStarClick(int currentValue, int starIndex)` | Returns the value produced by clicking a star. |

`MaximumValue` is 5.

## Usage

```xml
<rating:StarRatingControl x:Name="rating"
                          StarSize="28"
                          Value="3"
                          ValueSubmitted="OnRated" />
```

```csharp
using Avalonia.Media;
using SkyCD.UI.Controls.Rating;

var rating = new StarRatingControl
{
    StarSize = 28,
    VerticalAlignment = VerticalAlignment.Center
};

rating.ValueSubmitted += (_, _) => status.Text = rating.GetValueText(rating.Value);
```

## Pointer and keyboard input

Hovering a star previews that rating through `FillLevel`. Clicking a star sets `Value` and raises
`ValueSubmitted`; clicking the current value again clears the rating back to 0. With focus on the control, Left and
Down lower the rating, Right and Up raise it, and Home, Backspace or Delete clear it. Control, Alt and Meta modifiers
disable the keyboard shortcuts.

## Localization

Override `RatingName`, `RatingValueFormat`, `StarNameFormat` and `UnratedText` to match the host language. The formats
stay plain `string.Format` templates, so a translation receives the current value and the maximum of 5.
