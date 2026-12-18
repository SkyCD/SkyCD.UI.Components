# ColorPaletteDropdownControl

A color selector with a saturation/value square, a hue bar and an editable hex value. Selecting a color updates the
saturation and hue positions and publishes the new color.

Namespace: `SkyCD.UI.Controls.Selectors.ColorPaletteDropdown`

![ColorPaletteDropdownControl](images/color-palette-dropdown.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `SelectedColor` | `string` | Selected color as a hex string. Two-way by default and initialized to `#FFFFFF`. |
| `SelectedBrush` | `IBrush` | Read-only brush for `SelectedColor`, for binding swatches. |
| `ColorText` | `string` | Label for the color section. Default is `Color`. |
| `HueText` | `string` | Label for the hue control. Default is `Hue`. |
| `HexText` | `string` | Label for the hex input. Default is `Hex`. |
| `ItemsSource` | `IEnumerable<string>?` | Optional list of preset color strings offered in the dropdown. |

The toggle button, popup and palette surfaces are named `ToggleButton`, `PalettePopup`, `SvSurface` and
`HueBarSurface`.

## Usage

```xml
<selectors:ColorPaletteDropdownControl
    SelectedColor="{Binding AccentColor, Mode=TwoWay}" />
```

```csharp
using SkyCD.UI.Controls.Selectors.ColorPaletteDropdown;

var palette = new ColorPaletteDropdownControl
{
    SelectedColor = "#3B82F6",
    Width = 260
};

var swatch = new Border
{
    Width = 36,
    Height = 36,
    CornerRadius = new CornerRadius(6),
    Background = palette.SelectedBrush
};

palette.PropertyChanged += (_, e) =>
{
    if (e.Property == ColorPaletteDropdownControl.SelectedColorProperty)
    {
        swatch.Background = palette.SelectedBrush;
    }
};
```

## Picking a color

Open the dropdown and drag or click inside the saturation/value square to set lightness and saturation, then use the
hue bar to choose the hue. The hex input accepts a hex string directly. Bind `SelectedBrush` to preview the choice
elsewhere in the window without parsing `SelectedColor`.

## Preset colors

Set `ItemsSource` to a list of hex color strings to add presets next to the free color picker. Localize the popup
labels with `ColorText`, `HueText` and `HexText` when the host language is not English.
