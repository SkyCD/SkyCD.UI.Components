# SkyCD.UI.Components

Reusable Avalonia controls, dialogs and theme for .NET 10 applications.

Install `SkyCD.UI.Components` from the SkyCD GitHub Packages NuGet feed. The library includes the shared design tokens.
Controls provide English defaults for labels and accessibility names. Set the control’s text properties directly or through a style to supply different labels.
The package ships one assembly named `SkyCD.UI.Components.dll`.

Choose a base theme and include the component styles:

```xml
<Application.Styles>
    <SimpleTheme />
    <ui:SkyCdComponentStyles />
</Application.Styles>
```

Declare `xmlns:ui="using:SkyCD.UI.Styles"` on the application element.
