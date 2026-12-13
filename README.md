# SkyCD.UI.Components

Reusable Avalonia controls, dialogs and theme for .NET 10 applications.

Install `SkyCD.UI.Components` from the SkyCD GitHub Packages NuGet feed. The library includes the shared translation catalogs and design tokens.
The package ships one assembly named `SkyCD.UI.dll` for compatibility with existing SkyCD extensions.

Add the theme to your application's styles:

```xml
<Application.Styles>
    <ui:SkyCdTheme />
</Application.Styles>
```

Declare `xmlns:ui="using:SkyCD.UI.Styles"` on the application element.
