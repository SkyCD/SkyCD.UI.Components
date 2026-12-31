using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using SkyCD.UI.Controls.Tree;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class VirtualizingTreeViewTests
{
    [AvaloniaFact]
    public void ArrowKeysNavigateAndCollapsingAnAncestorRestoresSelectionAndFocus()
    {
        var leaf = new Node("Leaf");
        var branch = new Node("Branch", leaf);
        var root = new Node("Root", branch);
        var tree = CreateTree([root]);
        var window = Show(tree);
        try
        {
            tree.SelectedItem = root;
            tree.FocusNode(root);

            Press(Key.Right);
            Assert.True(root.IsExpanded);
            Assert.Same(root, tree.SelectedItem);

            Press(Key.Right);
            AssertFocused(branch);

            Press(Key.Left);
            AssertFocused(root);

            Press(Key.Right);
            Press(Key.Right);
            Press(Key.Right);
            AssertFocused(leaf);

            root.IsExpanded = false;
            Dispatcher.UIThread.RunJobs();
            AssertFocused(root);
            Assert.Equal(1, tree.ItemCount);
        }
        finally
        {
            window.Close();
        }

        void Press(Key key)
        {
            var focused = Assert.IsType<VirtualizingTreeItem>(window.FocusManager?.GetFocusedElement());
            focused.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
            Dispatcher.UIThread.RunJobs();
        }

        void AssertFocused(Node node)
        {
            Assert.Same(node, tree.SelectedItem);
            Assert.Same(tree.ContainerFromItem(node), window.FocusManager?.GetFocusedElement());
        }
    }

    [AvaloniaFact]
    public void AutomationExposesTreeRolesExpansionAndSiblingPositionsAfterCollectionChanges()
    {
        var first = new Node("First");
        var second = new Node("Second");
        var root = new Node("Root", first, second);
        var tree = CreateTree([root, new Node("Other root")]);
        var window = Show(tree);
        try
        {
            Assert.Equal(AutomationControlType.Tree,
                ControlAutomationPeer.CreatePeerForElement(tree).GetAutomationControlType());

            var rootRow = Assert.IsType<VirtualizingTreeItem>(tree.ContainerFromItem(root));
            var rootPeer = ControlAutomationPeer.CreatePeerForElement(rootRow);
            Assert.Equal(AutomationControlType.TreeItem, rootPeer.GetAutomationControlType());
            Assert.Equal("Root", rootPeer.GetName());
            var rootExpansion = Assert.IsAssignableFrom<IExpandCollapseProvider>(rootPeer);
            Assert.Equal(ExpandCollapseState.Collapsed, rootExpansion.ExpandCollapseState);

            rootExpansion.Expand();
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(ExpandCollapseState.Expanded, rootExpansion.ExpandCollapseState);
            var secondRow = Assert.IsType<VirtualizingTreeItem>(tree.ContainerFromItem(second));
            Assert.Equal(16, secondRow.Indent.Left);
            Assert.Equal(2, AutomationProperties.GetPositionInSet(secondRow));
            Assert.Equal(2, AutomationProperties.GetSizeOfSet(secondRow));
            var secondPeer = ControlAutomationPeer.CreatePeerForElement(secondRow);
            Assert.Equal(ExpandCollapseState.LeafNode,
                Assert.IsAssignableFrom<IExpandCollapseProvider>(secondPeer).ExpandCollapseState);

            root.Children.Remove(first);
            Dispatcher.UIThread.RunJobs();
            Assert.Same(secondRow, tree.ContainerFromItem(second));
            Assert.Equal(1, AutomationProperties.GetPositionInSet(secondRow));
            Assert.Equal(1, AutomationProperties.GetSizeOfSet(secondRow));

            rootExpansion.Collapse();
            Dispatcher.UIThread.RunJobs();
            Assert.Null(tree.ContainerFromItem(second));
            Assert.Equal(ExpandCollapseState.Collapsed, rootExpansion.ExpandCollapseState);

            root.Children.Clear();
            Assert.Equal(ExpandCollapseState.LeafNode, rootExpansion.ExpandCollapseState);
        }
        finally
        {
            window.Close();
        }
    }

    private static VirtualizingTreeView CreateTree(IReadOnlyList<Node> roots) => new()
    {
        Roots = roots,
        IndentStep = 16,
        ItemTemplate = new FuncDataTemplate<Node>((node, _) => new TextBlock { Text = node?.Name })
    };

    private static Window Show(VirtualizingTreeView tree)
    {
        var window = new Window { Width = 320, Height = 240, Content = tree };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private sealed class Node(string name, params Node[] children) : IVirtualizingTreeNode
    {
        private bool isExpanded;

        public event PropertyChangedEventHandler? PropertyChanged;
        public string Name { get; } = name;
        public ObservableCollection<Node> Children { get; } = new(children);
        IReadOnlyList<IVirtualizingTreeNode> IVirtualizingTreeNode.Children => Children;

        public bool IsExpanded
        {
            get => isExpanded;
            set
            {
                if (isExpanded != value)
                {
                    isExpanded = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
                }
            }
        }
    }
}
