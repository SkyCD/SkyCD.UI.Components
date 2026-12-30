using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IconPacks.Avalonia.Lucide;
using SkyCD.UI.Controls.Toolbars;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class ToolbarConfiguratorTests
{
    [AvaloniaFact]
    public void CollectionsAndLabelsExposeStandaloneDefaults()
    {
        var configurator = new ToolbarConfigurator();
        var availableSeparator = ToolbarConfiguratorItem.Separator("Divider");
        var configuredSeparator = ToolbarConfiguratorItem.Separator("Divider");
        configurator.AvailableButtons.Add(availableSeparator);
        configurator.ConfiguredButtons.Add(configuredSeparator);

        Assert.DoesNotContain(configurator.AvailableButtons, item => !item.IsSeparator);
        Assert.Same(availableSeparator, configurator.AvailableButtons[0]);
        Assert.Same(configuredSeparator, configurator.ConfiguredButtons[0]);
        Assert.True(availableSeparator.IsSeparator);
        Assert.True(configuredSeparator.IsSeparator);
        Assert.False(availableSeparator.IsInToolbar);
        Assert.Equal("Commands", configurator.AvailableHeader);
        Assert.Equal("Toolbar buttons", configurator.ConfiguredHeader);
        Assert.Equal("Add", configurator.AddText);
        Assert.Equal("Remove", configurator.RemoveText);
        Assert.Equal("Add separator", configurator.AddSeparatorText);
        Assert.Equal("Move up", configurator.MoveUpText);
        Assert.Equal("Move down", configurator.MoveDownText);
        Assert.Equal("Reset", configurator.ResetText);
        Assert.Equal("Separator", configurator.SeparatorText);
        Assert.Equal("Separator", ToolbarConfiguratorItem.Separator().Label);
    }

    [AvaloniaFact]
    public void ActionsAddRemoveSeparateReorderAndRequestReset()
    {
        var configurator = new ToolbarConfigurator();
        var keyboard = Item("keyboard", "Keyboard", "Input");
        var mouse = Item("mouse", "Mouse", "Input");
        var availableSeparator = ToolbarConfiguratorItem.Separator("Divider");
        configurator.AvailableButtons.Add(keyboard);
        configurator.AvailableButtons.Add(mouse);
        configurator.AvailableButtons.Add(availableSeparator);
        var window = Show(configurator);
        try
        {
            var availableList = configurator.FindControl<ListBox>("AvailableList")!;
            var configuredList = configurator.FindControl<ListBox>("ConfiguredList")!;
            var add = configurator.FindControl<Button>("AddButton")!;
            var remove = configurator.FindControl<Button>("RemoveButton")!;
            var addSeparator = configurator.FindControl<Button>("AddSeparatorButton")!;
            var moveUp = configurator.FindControl<Button>("MoveUpButton")!;
            var moveDown = configurator.FindControl<Button>("MoveDownButton")!;
            var reset = configurator.FindControl<Button>("ResetButton")!;

            Assert.False(add.IsEffectivelyEnabled);
            Assert.False(remove.IsEffectivelyEnabled);
            Assert.False(addSeparator.IsEffectivelyEnabled);
            Assert.False(moveUp.IsEffectivelyEnabled);
            Assert.False(moveDown.IsEffectivelyEnabled);
            Assert.True(reset.IsEffectivelyEnabled);

            availableList.SelectedItem = keyboard;
            Pump();
            Assert.True(add.IsEffectivelyEnabled);
            Click(add);
            Assert.Same(keyboard, Assert.Single(configurator.ConfiguredButtons));
            Assert.Same(keyboard, configuredList.SelectedItem);
            Assert.True(keyboard.IsInToolbar);
            Assert.False(add.IsEffectivelyEnabled);
            Assert.True(remove.IsEffectivelyEnabled);
            Assert.True(addSeparator.IsEffectivelyEnabled);
            Assert.False(moveUp.IsEffectivelyEnabled);
            Assert.False(moveDown.IsEffectivelyEnabled);

            availableList.SelectedItem = mouse;
            Pump();
            Assert.True(add.IsEffectivelyEnabled);
            Assert.True(add.Focus());
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
            Pump();
            Assert.Equal([keyboard, mouse], configurator.ConfiguredButtons);
            Assert.Same(mouse, configuredList.SelectedItem);
            Assert.False(add.IsEffectivelyEnabled);

            availableList.SelectedItem = availableSeparator;
            Pump();
            Assert.True(add.IsEffectivelyEnabled);
            Click(add);
            Assert.Equal(3, configurator.ConfiguredButtons.Count);
            var addedSeparator = configurator.ConfiguredButtons[2];
            Assert.True(addedSeparator.IsSeparator);
            Assert.NotSame(availableSeparator, addedSeparator);
            Assert.Equal("Divider", addedSeparator.Label);
            Assert.Same(addedSeparator, configuredList.SelectedItem);
            Assert.False(availableSeparator.IsInToolbar);

            configurator.SeparatorText = "Bar";
            configuredList.SelectedIndex = 0;
            Pump();
            Click(addSeparator);
            Assert.Equal(4, configurator.ConfiguredButtons.Count);
            var insertedSeparator = configurator.ConfiguredButtons[1];
            Assert.True(insertedSeparator.IsSeparator);
            Assert.Equal("Bar", insertedSeparator.Label);
            Assert.Same(insertedSeparator, configuredList.SelectedItem);

            Click(moveUp);
            Assert.Equal(0, configurator.ConfiguredButtons.IndexOf(insertedSeparator));
            Assert.Same(insertedSeparator, configuredList.SelectedItem);
            Assert.False(moveUp.IsEffectivelyEnabled);
            Assert.True(moveDown.IsEffectivelyEnabled);
            Click(moveDown);
            Assert.Equal(1, configurator.ConfiguredButtons.IndexOf(insertedSeparator));
            Assert.Same(insertedSeparator, configuredList.SelectedItem);

            configuredList.SelectedIndex = 0;
            Pump();
            Click(remove);
            Assert.Equal(3, configurator.ConfiguredButtons.Count);
            Assert.DoesNotContain(keyboard, configurator.ConfiguredButtons);
            Assert.False(keyboard.IsInToolbar);
            Assert.Same(insertedSeparator, configuredList.SelectedItem);
            Assert.True(remove.IsEffectivelyEnabled);

            var resetRequests = 0;
            configurator.ResetRequested += (_, _) => resetRequests++;
            Click(reset);
            Assert.Equal(1, resetRequests);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void MatchingIdsDisableDuplicateAddsAndDoubleTapAddsCommand()
    {
        var configurator = new ToolbarConfigurator();
        var keyboard = Item("keyboard", "Keyboard", "Input");
        var mouse = Item("mouse", "Mouse", "Input");
        configurator.AvailableButtons.Add(keyboard);
        configurator.AvailableButtons.Add(mouse);
        configurator.ConfiguredButtons.Add(Item("KEYBOARD", "Keyboard", "Input"));
        var window = Show(configurator);
        try
        {
            var availableList = configurator.FindControl<ListBox>("AvailableList")!;
            var add = configurator.FindControl<Button>("AddButton")!;
            Assert.True(keyboard.IsInToolbar);
            Assert.False(mouse.IsInToolbar);

            availableList.SelectedItem = keyboard;
            Pump();
            Assert.False(add.IsEffectivelyEnabled);

            availableList.SelectedItem = mouse;
            Pump();
            Assert.True(add.IsEffectivelyEnabled);
            var row = Assert.IsType<ListBoxItem>(availableList.ContainerFromIndex(1));
            var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
            var pointerArgs = new PointerReleasedEventArgs(
                row, pointer, row, new Point(0, 0), 0,
                new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
                KeyModifiers.None, MouseButton.Left);
            row.RaiseEvent(new TappedEventArgs(InputElement.DoubleTappedEvent, pointerArgs));
            Pump();

            Assert.Equal(2, configurator.ConfiguredButtons.Count);
            Assert.Same(mouse, configurator.ConfiguredButtons[1]);
            Assert.True(mouse.IsInToolbar);
            Assert.Same(mouse, configurator.FindControl<ListBox>("ConfiguredList")!.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DragInsertsReordersCancelsAndRemovesEntries()
    {
        var configurator = new ToolbarConfigurator();
        var find = Item("find", "Find", "Catalog");
        var open = Item("open", "Open", "File");
        var refresh = Item("refresh", "Refresh", "File");
        configurator.AvailableButtons.Add(find);
        configurator.AvailableButtons.Add(open);
        configurator.AvailableButtons.Add(refresh);
        configurator.ConfiguredButtons.Add(find);
        configurator.ConfiguredButtons.Add(ToolbarConfiguratorItem.Separator("Divider"));
        var window = Show(configurator);
        try
        {
            var availableList = configurator.FindControl<ListBox>("AvailableList")!;
            var configuredList = configurator.FindControl<ListBox>("ConfiguredList")!;
            var insertion = configurator.FindControl<Border>("InsertionMarker")!;
            var removal = configurator.FindControl<Border>("RemovalMarker")!;
            var preview = configurator.FindControl<Border>("DragPreview")!;

            var openPoint = ListRowPoint(availableList, 1, window, 0.5);
            var beforeFirst = ListRowPoint(configuredList, 0, window, 0.25);
            window.MouseDown(openPoint, MouseButton.Left);
            window.MouseMove(beforeFirst, RawInputModifiers.LeftMouseButton);
            Assert.True(insertion.IsVisible);
            Assert.True(preview.IsVisible);
            Assert.Equal(2, configurator.ConfiguredButtons.Count);
            window.MouseUp(beforeFirst, MouseButton.Left);
            Pump();

            Assert.Equal("open", configurator.ConfiguredButtons[0].Id);
            Assert.Same(open, configuredList.SelectedItem);
            Assert.False(insertion.IsVisible);
            Assert.False(preview.IsVisible);
            Assert.True(open.IsInToolbar);

            var afterLast = ListRowPoint(configuredList, 2, window, 0.75);
            window.MouseDown(ListRowPoint(configuredList, 0, window, 0.5), MouseButton.Left);
            window.MouseMove(afterLast, RawInputModifiers.LeftMouseButton);
            Assert.True(insertion.IsVisible);
            window.MouseUp(afterLast, MouseButton.Left);
            Pump();
            Assert.Equal("open", configurator.ConfiguredButtons[^1].Id);
            Assert.Same(open, configuredList.SelectedItem);

            var findPoint = ListRowPoint(configuredList, 0, window, 0.5);
            var availableFirst = ListRowPoint(availableList, 0, window, 0.5);
            window.MouseDown(findPoint, MouseButton.Left);
            window.MouseMove(availableFirst, RawInputModifiers.LeftMouseButton);
            Assert.True(removal.IsVisible);
            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            window.MouseUp(availableFirst, MouseButton.Left);
            Pump();
            Assert.False(removal.IsVisible);
            Assert.Equal(3, configurator.ConfiguredButtons.Count);
            Assert.Contains(find, configurator.ConfiguredButtons);

            window.MouseDown(findPoint, MouseButton.Left);
            window.MouseMove(availableFirst, RawInputModifiers.LeftMouseButton);
            Assert.True(removal.IsVisible);
            window.MouseUp(availableFirst, MouseButton.Left);
            Pump();
            Assert.False(removal.IsVisible);
            Assert.Equal(2, configurator.ConfiguredButtons.Count);
            Assert.DoesNotContain(find, configurator.ConfiguredButtons);
            Assert.False(find.IsInToolbar);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DragRequestsDescribeTheEditAndLeaveTheLayoutUnchangedWhenDeclined()
    {
        var configurator = new ToolbarConfigurator();
        var find = Item("find", "Find", "Catalog");
        var open = Item("open", "Open", "File");
        var divider = ToolbarConfiguratorItem.Separator("Divider");
        configurator.AvailableButtons.AddRange([find, open]);
        configurator.ConfiguredButtons.AddRange([find, divider]);
        var requests = new List<ToolbarDropRequestedEventArgs>();
        configurator.DropRequested += (_, request) =>
        {
            Assert.Equal([find, divider], configurator.ConfiguredButtons);
            requests.Add(request);
        };

        var window = Show(configurator);
        try
        {
            var available = configurator.FindControl<ListBox>("AvailableList")!;
            var configured = configurator.FindControl<ListBox>("ConfiguredList")!;
            var openPoint = ListRowPoint(available, 1, window, 0.5);
            var findPoint = ListRowPoint(configured, 0, window, 0.5);
            var afterDivider = ListRowPoint(configured, 1, window, 0.75);

            window.MouseDown(openPoint, MouseButton.Left);
            window.MouseMove(afterDivider, RawInputModifiers.LeftMouseButton);
            Assert.Empty(requests);
            window.MouseUp(afterDivider, MouseButton.Left);
            Pump();

            Drag(findPoint, afterDivider);
            Drag(findPoint, openPoint);

            window.MouseDown(findPoint, MouseButton.Left);
            window.MouseMove(openPoint, RawInputModifiers.LeftMouseButton);
            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            window.MouseUp(openPoint, MouseButton.Left);

            Assert.Collection(requests,
                request => AssertRequest(request, open, null, 2),
                request => AssertRequest(request, find, 0, 1),
                request => AssertRequest(request, find, 0, null));
            Assert.Equal([find, divider], configurator.ConfiguredButtons);
            Assert.False(configurator.FindControl<Border>("DragPreview")!.IsVisible);
        }
        finally
        {
            window.Close();
        }

        void Drag(Point from, Point to)
        {
            window.MouseDown(from, MouseButton.Left);
            window.MouseMove(to, RawInputModifiers.LeftMouseButton);
            window.MouseUp(to, MouseButton.Left);
            Pump();
        }
    }

    private static void AssertRequest(ToolbarDropRequestedEventArgs request, ToolbarConfiguratorItem item,
        int? sourceIndex, int? targetIndex)
    {
        Assert.Same(item, request.Item);
        Assert.Equal(sourceIndex, request.SourceIndex);
        Assert.Equal(targetIndex, request.TargetIndex);
        Assert.False(request.Accepted);
    }

    [AvaloniaFact]
    public void LabelsDriveHeadersButtonNamesTooltipsAndAccessibility()
    {
        var configurator = new ToolbarConfigurator
        {
            AvailableHeader = "Available",
            ConfiguredHeader = "Chosen",
            AddText = "Add one",
            RemoveText = "Take out",
            AddSeparatorText = "Add divider",
            MoveUpText = "Up",
            MoveDownText = "Down",
            ResetText = "Restore",
            SeparatorText = "Divider"
        };
        var find = Item("find", "Find", "Catalog");
        configurator.AvailableButtons.Add(find);
        configurator.ConfiguredButtons.Add(find);
        var window = Show(configurator);
        try
        {
            var availableList = configurator.FindControl<ListBox>("AvailableList")!;
            var configuredList = configurator.FindControl<ListBox>("ConfiguredList")!;
            var texts = configurator.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text).ToList();
            Assert.Contains("Available", texts);
            Assert.Contains("Chosen", texts);
            Assert.Equal("Available", ReadName(availableList));
            Assert.Equal("Chosen", ReadName(configuredList));

            AssertAction(configurator, "AddButton", "Add one", PackIconLucideKind.Plus);
            AssertAction(configurator, "MoveUpButton", "Up", PackIconLucideKind.ArrowUp);
            AssertAction(configurator, "MoveDownButton", "Down", PackIconLucideKind.ArrowDown);
            AssertAction(configurator, "AddSeparatorButton", "Add divider", PackIconLucideKind.SeparatorVertical);
            AssertAction(configurator, "ResetButton", "Restore", PackIconLucideKind.RotateCcw);

            var remove = configurator.FindControl<Button>("RemoveButton")!;
            var removeName = configurator.RemoveText;
            Assert.Equal(removeName, ReadName(remove));
            Assert.Equal(removeName, ToolTip.GetTip(remove));
            Assert.True(ToolTip.GetShowOnDisabled(remove));
            Assert.Equal(32, remove.Bounds.Width);
            Assert.IsType<Panel>(remove.Content);

            var add = configurator.FindControl<Button>("AddButton")!;
            availableList.SelectedItem = find;
            Pump();
            Assert.False(add.IsEffectivelyEnabled);
            configuredList.SelectedIndex = 0;
            Click(configurator.FindControl<Button>("AddSeparatorButton")!);
            var separatorRow = Assert.IsType<ListBoxItem>(configuredList.ContainerFromIndex(1));
            Assert.Equal("Divider", ReadName(separatorRow));
            Assert.Equal("Find", ReadName(Assert.IsType<ListBoxItem>(configuredList.ContainerFromIndex(0))));
            Assert.Equal("Find", ReadName(availableList.ContainerFromIndex(0)!));
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertAction(ToolbarConfigurator configurator, string buttonName, string label, PackIconLucideKind kind)
    {
        var button = configurator.FindControl<Button>(buttonName)!;
        var icon = Assert.IsType<PackIconLucide>(button.Content);
        Assert.Equal(kind, icon.Kind);
        Assert.Equal(32, button.Bounds.Width);
        Assert.Equal(label, ReadName(button));
        Assert.Equal(label, ToolTip.GetTip(button));
        Assert.True(ToolTip.GetShowOnDisabled(button));
    }

    private static ToolbarConfiguratorItem Item(string id, string label, string category) => new()
    {
        Id = id,
        Label = label,
        Category = category
    };

    private static Window Show(ToolbarConfigurator configurator)
    {
        var window = new Window { Width = 720, Height = 360, Content = configurator };
        window.Show();
        Pump();
        return window;
    }

    private static void Pump() => Dispatcher.UIThread.RunJobs();

    private static void Click(Button button)
    {
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Pump();
    }

    private static Point ListRowPoint(ListBox list, int index, Window window, double fraction) =>
        RowPoint(Assert.IsType<ListBoxItem>(list.ContainerFromIndex(index)), window, fraction);

    private static Point RowPoint(ListBoxItem row, Window window, double fraction) =>
        row.TranslatePoint(new Point(row.Bounds.Width / 2, row.Bounds.Height * fraction), window)!.Value;

    private static string ReadName(Control control) => ControlAutomationPeer.CreatePeerForElement(control).GetName();
}
