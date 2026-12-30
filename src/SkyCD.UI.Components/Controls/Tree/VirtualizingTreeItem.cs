using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace SkyCD.UI.Controls.Tree;

public sealed class VirtualizingTreeItem : ListBoxItem
{
    public static readonly StyledProperty<Thickness> IndentProperty =
        AvaloniaProperty.Register<VirtualizingTreeItem, Thickness>(nameof(Indent));

    private static readonly StyledProperty<ExpandCollapseState> ExpansionStateProperty =
        AvaloniaProperty.Register<VirtualizingTreeItem, ExpandCollapseState>(
            "ExpansionState", ExpandCollapseState.LeafNode);

    private IVirtualizingTreeNode? node;

    protected override Type StyleKeyOverride => typeof(ListBoxItem);

    public VirtualizingTreeItem() => DoubleTapped += OnRowDoubleTapped;

    internal void SetNode(IVirtualizingTreeNode? item)
    {
        node = item;
        SetValue(ExpansionStateProperty, item switch
        {
            null or { Children.Count: 0 } => ExpandCollapseState.LeafNode,
            { IsExpanded: true } => ExpandCollapseState.Expanded,
            _ => ExpandCollapseState.Collapsed
        });
    }

    public Thickness Indent
    {
        get => GetValue(IndentProperty);
        set => SetValue(IndentProperty, value);
    }

    private void OnRowDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (node is not { Children.Count: > 0 } || e.Source is not Visual source)
        {
            return;
        }

        // Buttons and text editors in the item template own their pointer gestures.
        for (var current = source; current is not null && current != this; current = current.GetVisualParent())
        {
            if (current is Button or TextBox)
            {
                return;
            }
        }

        node.IsExpanded = !node.IsExpanded;
        e.Handled = true;
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new VirtualizingTreeItemAutomationPeer(this);

    private sealed class VirtualizingTreeItemAutomationPeer : ListItemAutomationPeer, IExpandCollapseProvider
    {
        private readonly VirtualizingTreeItem owner;
        private ExpandCollapseState lastState;

        public VirtualizingTreeItemAutomationPeer(VirtualizingTreeItem owner) : base(owner)
        {
            this.owner = owner;
            lastState = ExpandCollapseState;
            owner.PropertyChanged += OnOwnerPropertyChanged;
        }

        public ExpandCollapseState ExpandCollapseState => owner.GetValue(ExpansionStateProperty);

        public bool ShowsMenu => false;

        public void Collapse() => SetExpanded(false);

        public void Expand() => SetExpanded(true);

        private void SetExpanded(bool expanded)
        {
            EnsureEnabled();
            if (owner.node is { Children.Count: > 0 } node)
            {
                node.IsExpanded = expanded;
            }
        }

        private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property != ExpansionStateProperty)
            {
                return;
            }

            var state = ExpandCollapseState;
            if (state != lastState)
            {
                var oldState = lastState;
                lastState = state;
                RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, oldState, state);
            }
        }

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.TreeItem;
    }
}
