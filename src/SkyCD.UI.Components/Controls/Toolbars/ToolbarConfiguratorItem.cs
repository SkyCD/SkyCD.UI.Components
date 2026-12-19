using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace SkyCD.UI.Controls.Toolbars;

/// <summary>
/// One entry in a <see cref="ToolbarConfigurator"/> list: a command button or a separator.
/// Both the available and configured collections use this type.
/// </summary>
public sealed class ToolbarConfiguratorItem : INotifyPropertyChanged
{
    private bool isInToolbar;

    public string? Id { get; init; }

    public string Label { get; init; } = string.Empty;

    public string? Category { get; init; }

    public IImage? Icon { get; init; }

    public bool IsSeparator { get; init; }

    /// <summary>
    /// For an item in <see cref="ToolbarConfigurator.AvailableButtons"/>, tells whether a matching
    /// command is already present in <see cref="ToolbarConfigurator.ConfiguredButtons"/>. Maintained by the control.
    /// </summary>
    public bool IsInToolbar
    {
        get => isInToolbar;
        internal set
        {
            if (isInToolbar == value)
            {
                return;
            }

            isInToolbar = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public static ToolbarConfiguratorItem Separator(string label = "Separator") => new()
    {
        IsSeparator = true,
        Label = label
    };

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
