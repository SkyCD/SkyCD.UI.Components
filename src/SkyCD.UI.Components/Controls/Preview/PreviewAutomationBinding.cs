using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using SkyCD.UI.Controls.Lists;

namespace SkyCD.UI.Controls.Preview;

/// <summary>Builds screen-reader names from an entry name and a caller-overridable format.</summary>
public static class PreviewAutomationBinding
{
    public static MultiBinding CreateThumbnailName() => Create(new Binding("Name"), new Binding(), "Thumbnail of {0}");

    public static MultiBinding CreatePreviewImageName() => Create(new Binding("Name"), new Binding(), "Preview image of {0}");

    internal static MultiBinding CreateThumbnailName(BrowserItemsView owner) =>
        Create(new Binding("Name"), new Binding(nameof(owner.ThumbnailNameFormat)) { Source = owner }, "Thumbnail of {0}");

    internal static MultiBinding Create(Binding name, Binding format, string fallbackFormat) => new()
    {
        Bindings = { name, format },
        Converter = new TemplateConverter(fallbackFormat)
    };

    private sealed class TemplateConverter(string fallbackFormat) : IMultiValueConverter
    {
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            var name = values.Count > 0 ? values[0] as string : null;
            var format = values.Count > 1 ? values[1] as string : null;
            return string.Format(culture, format ?? fallbackFormat, name ?? string.Empty);
        }
    }
}
