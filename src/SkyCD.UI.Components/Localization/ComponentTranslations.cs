using SkyCD.UI.Localization;

namespace SkyCD.UI.Components.Localization;

/// <summary>Registers the default translation catalogs for the reusable controls.</summary>
public static class ComponentTranslations
{
    public static void Register(LocalizationService localizer) =>
        localizer.RegisterEmbeddedCoreCatalog(typeof(ComponentTranslations).Assembly, "SkyCD.UI.Translations.");
}
