using Avalonia.Markup.Xaml;
using SkyCD.UI.Dialogs;

namespace SkyCD.UI.Styles;

/// <summary>Default styles and resources for the reusable controls.</summary>
public partial class SkyCdComponentStyles : Avalonia.Styling.Styles
{
    public SkyCdComponentStyles()
    {
        ApplicationModalWindow.Initialize();
        AvaloniaXamlLoader.Load(this);
    }
}
