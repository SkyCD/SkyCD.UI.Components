using System;

namespace SkyCD.UI.Controls.Grids;

/// <summary>Raised by <see cref="SkyGrid"/> when a row asks to edit its value cell in place.</summary>
public sealed class PropertiesValueEditRequestedEventArgs(object item) : EventArgs
{
    /// <summary>The row item whose value cell should enter edit mode.</summary>
    public object Item { get; } = item;
}