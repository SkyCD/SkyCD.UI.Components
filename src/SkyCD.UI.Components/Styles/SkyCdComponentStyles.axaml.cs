using System;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using SkyCD.UI.Dialogs;

namespace SkyCD.UI.Styles;

/// <summary>Default styles and resources for the reusable controls.</summary>
public partial class SkyCdComponentStyles : Avalonia.Styling.Styles
{
    public SkyCdComponentStyles()
    {
        ApplicationModalWindow.Initialize();
        AvaloniaXamlLoader.Load(this);

        // Hosts that still use the umbrella package also need the compatible template.
        var genericIconType = Type.GetType("IconPacks.Avalonia.PackIconControl, IconPacks.Avalonia", throwOnError: false);
        if (genericIconType is not null)
        {
            Resources[genericIconType] = new ControlTheme(genericIconType)
            {
                Setters = { new Setter(TemplatedControl.TemplateProperty, Resources["SkyPackIconTemplate"]) }
            };
        }
    }
}
