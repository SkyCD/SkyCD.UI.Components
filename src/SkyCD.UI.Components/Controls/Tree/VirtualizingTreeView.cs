using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SkyCD.UI.Components.VirtualFileDragDrop;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;

namespace SkyCD.UI.Controls.Tree;

/// <summary>Displays the visible nodes of a tree in a virtualized list.</summary>
/// <remarks>Set <see cref="Roots"/> for the data and ItemTemplate for the row content.</remarks>
public sealed class VirtualizingTreeView : ListBox
{
    public static readonly StyledProperty<IReadOnlyList<IVirtualizingTreeNode>?> RootsProperty =
        AvaloniaProperty.Register<VirtualizingTreeView, IReadOnlyList<IVirtualizingTreeNode>?>(nameof(Roots));

    public static readonly StyledProperty<double> IndentStepProperty =
        AvaloniaProperty.Register<VirtualizingTreeView, double>(nameof(IndentStep));

    private readonly AvaloniaList<IVirtualizingTreeNode> rows = new();
    private Dictionary<IVirtualizingTreeNode, (IVirtualizingTreeNode? Parent, int Depth, int Position, int SiblingCount)> hierarchy = new();
    private INotifyCollectionChanged? observedRoots;
    private bool updatingSubtree;

    protected override System.Type StyleKeyOverride => typeof(ListBox);

    private readonly ItemFileDragSource<IVirtualizingTreeNode> fileDragSource;

    /// <summary>Subscribing enables virtual-file drag requests for the pressed node.</summary>
    public event EventHandler<VirtualFileDragRequestedEventArgs<IVirtualizingTreeNode>> VirtualFileDragRequested
    {
        add => fileDragSource.Requested += value;
        remove => fileDragSource.Requested -= value;
    }

    public VirtualizingTreeView()
    {
        fileDragSource = new(this, () => this);
        ItemsSource = rows;
        AddHandler(KeyDownEvent, OnTreeKeyDown, RoutingStrategies.Tunnel);
    }

    public IReadOnlyList<IVirtualizingTreeNode>? Roots
    {
        get => GetValue(RootsProperty);
        set => SetValue(RootsProperty, value);
    }

    public double IndentStep
    {
        get => GetValue(IndentStepProperty);
        set => SetValue(IndentStepProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RootsProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                ObserveRoots();
            }
            else
            {
                RefreshRows();
            }
        }
        else if (change.Property == IndentStepProperty)
        {
            UpdateRealizedRows();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        foreach (var node in hierarchy.Keys)
        {
            Subscribe(node);
        }

        ObserveRoots();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopObserving();
        base.OnDetachedFromVisualTree(e);
    }

    private void ObserveRoots()
    {
        if (observedRoots is not null)
        {
            observedRoots.CollectionChanged -= OnNodesChanged;
        }

        observedRoots = Roots as INotifyCollectionChanged;
        if (observedRoots is not null)
        {
            observedRoots.CollectionChanged += OnNodesChanged;
        }

        RefreshRows();
    }

    private void StopObserving()
    {
        if (observedRoots is not null)
        {
            observedRoots.CollectionChanged -= OnNodesChanged;
            observedRoots = null;
        }

        foreach (var node in hierarchy.Keys)
        {
            Unsubscribe(node);
        }
    }

    private void OnNodesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (!updatingSubtree)
        {
            RefreshRows();
        }
    }

    private void OnNodeChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!updatingSubtree && (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(IVirtualizingTreeNode.IsExpanded)))
        {
            RefreshRows();
        }
    }

    private void RefreshRows()
    {
        var observeNodes = this.IsAttachedToVisualTree();
        var next = new List<IVirtualizingTreeNode>();
        var nextHierarchy = new Dictionary<IVirtualizingTreeNode, (IVirtualizingTreeNode? Parent, int Depth, int Position, int SiblingCount)>();
        Append(Roots ?? [], null, 0);

        if (SelectedItem is IVirtualizingTreeNode selected && !nextHierarchy.ContainsKey(selected))
        {
            var hadFocus = IsKeyboardFocusWithin;
            var parent = hierarchy.GetValueOrDefault(selected).Parent;
            while (parent is not null && !nextHierarchy.ContainsKey(parent))
            {
                parent = hierarchy.GetValueOrDefault(parent).Parent;
            }

            if (parent is not null)
            {
                SetCurrentValue(SelectedItemProperty, parent);
                if (hadFocus)
                {
                    FocusNode(parent);
                }
            }
        }

        foreach (var node in hierarchy.Keys)
        {
            if (observeNodes && !nextHierarchy.ContainsKey(node))
            {
                Unsubscribe(node);
            }
        }

        hierarchy = nextHierarchy;

        // Preserve the containers and selection for the unchanged part of the tree.
        var start = 0;
        var oldEnd = rows.Count;
        var newEnd = next.Count;
        while (start < oldEnd && start < newEnd && rows[start] == next[start])
        {
            start++;
        }

        while (oldEnd > start && newEnd > start && rows[oldEnd - 1] == next[newEnd - 1])
        {
            oldEnd--;
            newEnd--;
        }

        rows.RemoveRange(start, oldEnd - start);
        rows.InsertRange(start, next.GetRange(start, newEnd - start));
        UpdateRealizedRows();

        void Append(IReadOnlyList<IVirtualizingTreeNode> nodes, IVirtualizingTreeNode? parent, int depth)
        {
            for (var index = 0; index < nodes.Count; index++)
            {
                var node = nodes[index];
                next.Add(node);
                nextHierarchy.Add(node, (parent, depth, index + 1, nodes.Count));
                if (observeNodes && !hierarchy.ContainsKey(node))
                {
                    Subscribe(node);
                }

                if (node.IsExpanded)
                {
                    Append(node.Children, node, depth + 1);
                }
            }
        }
    }

    private void Subscribe(IVirtualizingTreeNode node)
    {
        node.PropertyChanged += OnNodeChanged;
        if (node.Children is INotifyCollectionChanged children)
        {
            children.CollectionChanged += OnNodesChanged;
        }
    }

    private void Unsubscribe(IVirtualizingTreeNode node)
    {
        node.PropertyChanged -= OnNodeChanged;
        if (node.Children is INotifyCollectionChanged children)
        {
            children.CollectionChanged -= OnNodesChanged;
        }
    }

    public VirtualizingTreeItem? RealizeNode(IVirtualizingTreeNode node)
    {
        var index = rows.IndexOf(node);
        if (index < 0)
        {
            return null;
        }

        ScrollIntoView(index);
        return ContainerFromIndex(index) as VirtualizingTreeItem;
    }

    public void FocusNode(IVirtualizingTreeNode? node)
    {
        if (node is null || RealizeNode(node)?.Focus() != true)
        {
            Focus();
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new VirtualizingTreeItem();

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        UpdateRow(container, item);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        ((VirtualizingTreeItem)container).SetNode(null);
        base.ClearContainerForItemOverride(container);
    }

    private void UpdateRealizedRows()
    {
        foreach (var row in GetRealizedContainers())
        {
            UpdateRow(row, row.DataContext);
        }
    }

    private void UpdateRow(Control container, object? item)
    {
        if (container is VirtualizingTreeItem row && item is IVirtualizingTreeNode node &&
            hierarchy.TryGetValue(node, out var location))
        {
            row.SetNode(node);
            row.Indent = new Thickness(location.Depth * IndentStep, 0, 0, 0);
            AutomationProperties.SetPositionInSet(row, location.Position);
            AutomationProperties.SetSizeOfSet(row, location.SiblingCount);
        }
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new TreeAutomationPeer(this);

    private void OnTreeKeyDown(object? sender, KeyEventArgs e)
    {
        if (SelectedItem is not IVirtualizingTreeNode node ||
            e.Source is Visual source && source.FindAncestorOfType<TextBox>(includeSelf: true) is not null)
        {
            return;
        }

        var expands = e.Key switch
        {
            Key.Right or Key.Add or Key.Multiply => true,
            Key.Left or Key.Subtract or Key.Divide => false,
            Key.Enter => !node.IsExpanded,
            _ => (bool?)null
        };

        if (expands is not { } expanded || e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Control))
        {
            return;
        }

        if (e.Key is Key.Multiply or Key.Divide ||
            (e.KeyModifiers == KeyModifiers.Control && e.Key is Key.Left or Key.Right or Key.Enter))
        {
            ExpandSubtree(node, expanded);
            e.Handled = true;
            return;
        }

        if (e.Key is Key.Enter or Key.Add or Key.Subtract)
        {
            if (node.Children.Count > 0)
            {
                node.IsExpanded = expanded;
                e.Handled = true;
            }

            return;
        }

        var target = node;
        if (e.Key == Key.Left)
        {
            if (node.IsExpanded && node.Children.Count > 0)
            {
                node.IsExpanded = false;
            }
            else
            {
                target = hierarchy.GetValueOrDefault(node).Parent ?? node;
            }
        }
        else if (node.Children.Count > 0)
        {
            if (node.IsExpanded)
            {
                target = node.Children[0];
            }
            else
            {
                node.IsExpanded = true;
            }
        }

        if (target != node)
        {
            SetCurrentValue(SelectedItemProperty, target);
            FocusNode(target);
        }

        e.Handled = true;
    }

    private void ExpandSubtree(IVirtualizingTreeNode root, bool expanded)
    {
        var pending = new Stack<IVirtualizingTreeNode>();
        pending.Push(root);
        updatingSubtree = true;
        try
        {
            while (pending.TryPop(out var node))
            {
                if (node.Children.Count > 0)
                {
                    node.IsExpanded = expanded;
                    foreach (var child in node.Children)
                    {
                        pending.Push(child);
                    }
                }
            }
        }
        finally
        {
            updatingSubtree = false;
            RefreshRows();
        }
    }

    private sealed class TreeAutomationPeer(VirtualizingTreeView owner) : ListBoxAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Tree;
    }
}
