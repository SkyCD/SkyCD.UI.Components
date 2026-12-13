# SkyCD.UI.Components

Reusable Avalonia controls, dialogs and theme for .NET 10 applications.

Install `SkyCD.UI.Components` from the SkyCD GitHub Packages NuGet feed. The library includes the shared translation catalogs and design tokens.
Before loading controls, call `ComponentTranslations.Register(LocalizationService.Current)` to load their default labels. Register application catalogs afterward to override those defaults.
The package ships one assembly named `SkyCD.UI.Components.dll`.

Choose a base theme and include the component styles:

```xml
<Application.Styles>
    <SimpleTheme />
    <ui:SkyCdComponentStyles />
</Application.Styles>
```

Declare `xmlns:ui="using:SkyCD.UI.Styles"` on the application element.
