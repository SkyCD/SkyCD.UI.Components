using System;

namespace SkyCD.UI.Controls.Toolbars;

/// <summary>A requested insertion, move or removal in the configured toolbar.</summary>
public sealed class ToolbarDropRequestedEventArgs : EventArgs
{
    internal ToolbarDropRequestedEventArgs(ToolbarConfiguratorItem item, int? sourceIndex, int? targetIndex)
    {
        Item = item;
        SourceIndex = sourceIndex;
        TargetIndex = targetIndex;
    }

    public ToolbarConfiguratorItem Item { get; }

    /// <summary>The index in the configured toolbar, or null when the item comes from available commands.</summary>
    public int? SourceIndex { get; }

    /// <summary>The final index in the configured toolbar, or null for a removal.</summary>
    public int? TargetIndex { get; }

    /// <summary>Set after applying the requested edit so the control updates the configured list selection.</summary>
    public bool Accepted { get; set; }
}
