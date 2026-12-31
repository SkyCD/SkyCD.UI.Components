using System;
using System.Collections.Generic;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;
using SkyCD.UI.Controls.Grids;
using SkyCD.UI.Controls.Lists;
using SkyCD.UI.Controls.Tree;
using Xunit;

namespace SkyCD.UI.Standalone.Tests.VirtualFileDragDrop;

public sealed class ItemFileDragSourceTests
{
    [AvaloniaTheory]
    [InlineData(BrowserViewMode.Details, "DetailsGrid")]
    [InlineData(BrowserViewMode.List, "ListModeListBox")]
    [InlineData(BrowserViewMode.Tiles, "IconGridListBox")]
    [InlineData(BrowserViewMode.SmallIcons, "IconGridListBox")]
    [InlineData(BrowserViewMode.LargeIcons, "IconGridListBox")]
    public void BrowserReportsTheItemUnderThePressInEveryMode(BrowserViewMode mode, string listName)
    {
        var item = new NamedItem("Drag me");
        var browser = new BrowserItemsView { ItemsSource = new[] { new NamedItem("Other"), item }, ViewMode = mode };
        VirtualFileDragRequestedEventArgs<object>? request = null;
        browser.VirtualFileDragRequested += (sender, e) =>
        {
            Assert.Same(browser, sender);
            request = e;
        };
        var window = Show(browser);
        try
        {
            var list = Assert.IsAssignableFrom<ListBox>(browser.FindControl<ListBox>(listName));
            DragFrom(window, list, item);

            Assert.Same(item, request?.Item);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TreeReportsThePressedNodeAndStopsTrackingWhenUnsubscribed()
    {
        var node = new Node();
        var tree = new VirtualizingTreeView
        {
            Roots = [node],
            ItemTemplate = new FuncDataTemplate<Node>((_, _) => new TextBlock { Text = "Drag me" })
        };
        var window = Show(tree);
        try
        {
            var requests = 0;
            tree.VirtualFileDragRequested += OnDragRequested;
            DragFrom(window, tree, node);
            tree.VirtualFileDragRequested -= OnDragRequested;
            DragFrom(window, tree, node);

            Assert.Equal(1, requests);

            void OnDragRequested(object? sender, VirtualFileDragRequestedEventArgs<IVirtualizingTreeNode> request)
            {
                Assert.Same(tree, sender);
                Assert.Same(node, request.Item);
                requests++;
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void GridReservesTheGestureForRowReorderingWhenEnabled(bool reorder)
    {
        var item = new NamedItem("Drag me");
        var grid = new SkyGrid
        {
            ItemsSource = new[] { item, new NamedItem("Other") },
            ItemTemplate = new FuncDataTemplate<NamedItem>((row, _) => new TextBlock { Text = row!.Name }),
            CanReorderRows = reorder
        };
        var window = Show(grid);
        try
        {
            var requests = 0;
            grid.VirtualFileDragRequested += (sender, request) =>
            {
                Assert.Same(grid, sender);
                Assert.Same(item, request.Item);
                requests++;
            };

            DragFrom(window, grid, item);

            Assert.Equal(reorder ? 0 : 1, requests);
        }
        finally
        {
            window.Close();
        }
    }

    private static void DragFrom(Window window, ListBox list, object item)
    {
        var row = Assert.IsAssignableFrom<ListBoxItem>(list.ContainerFromItem(item));
        var origin = row.TranslatePoint(new Point(row.Bounds.Width / 2, row.Bounds.Height / 2), window)!.Value;
        var end = new Point(origin.X + 8, origin.Y);
        window.MouseDown(origin, MouseButton.Left);
        window.MouseMove(end, RawInputModifiers.LeftMouseButton);
        window.MouseUp(end, MouseButton.Left);
    }

    private static Window Show(Control content)
    {
        var window = new Window { Width = 480, Height = 360, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private sealed record NamedItem(string Name)
    {
        public string DisplayName => Name;
    }

    private sealed class Node : IVirtualizingTreeNode
    {
        public string Name => "Drag me";
        public IReadOnlyList<IVirtualizingTreeNode> Children => [];
        public bool IsExpanded { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged { add { } remove { } }
    }
}
