using System.Collections.Generic;
using System.ComponentModel;

namespace SkyCD.UI.Controls.Tree;

/// <summary>A node in a <see cref="VirtualizingTreeView"/>.</summary>
/// <remarks>
/// Each node instance belongs to one location in the tree. Keep the children collection instance
/// stable and implement <see cref="System.Collections.Specialized.INotifyCollectionChanged"/>
/// on it if its contents can change.
/// </remarks>
public interface IVirtualizingTreeNode : INotifyPropertyChanged
{
    IReadOnlyList<IVirtualizingTreeNode> Children { get; }

    /// <summary>Gets or sets the expansion state. Raise PropertyChanged when this changes.</summary>
    bool IsExpanded { get; set; }
}
