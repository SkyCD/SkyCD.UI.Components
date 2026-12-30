using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SkyCD.UI.Controls.Toolbars;

public sealed partial class ToolbarConfigurator
{
    private const double DragThreshold = 4;
    private const double DragPreviewPointerOffset = 14;
    private IPointer? dragPointer;
    private Point dragStart;
    private ToolbarConfiguratorItem? dragItem;
    private bool dragFromConfigured;
    private TopLevel? attachedTopLevel;
    private Window? attachedWindow;

    private void InitializeDrag()
    {
        AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
        AddHandler(PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);
        PointerCaptureLost += (_, e) =>
        {
            if (ReferenceEquals(dragPointer, e.Pointer))
            {
                EndDrag();
            }
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachTopLevel();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EndDrag();
        DetachTopLevel();
        base.OnDetachedFromVisualTree(e);
    }

    private void AttachTopLevel()
    {
        DetachTopLevel();
        if (TopLevel.GetTopLevel(this) is not { } topLevel)
        {
            return;
        }

        attachedTopLevel = topLevel;
        topLevel.AddHandler(KeyDownEvent, OnTopLevelKeyDown, RoutingStrategies.Tunnel);
        if (topLevel is Window window)
        {
            attachedWindow = window;
            window.Deactivated += OnWindowDeactivated;
        }
    }

    private void DetachTopLevel()
    {
        if (attachedTopLevel is not null)
        {
            attachedTopLevel.RemoveHandler(KeyDownEvent, OnTopLevelKeyDown);
        }

        if (attachedWindow is not null)
        {
            attachedWindow.Deactivated -= OnWindowDeactivated;
        }

        attachedTopLevel = null;
        attachedWindow = null;
    }

    private void OnTopLevelKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && dragPointer?.Captured == this)
        {
            EndDrag();
            e.Handled = true;
        }
    }

    private void OnWindowDeactivated(object? sender, EventArgs e) => EndDrag();

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (dragPointer is not null
            || e.Pointer.Type != PointerType.Mouse
            || e.GetCurrentPoint(this).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed
            || e.Source is not Visual source
            || source.FindAncestorOfType<Button>(includeSelf: true) is not null
            || source.FindAncestorOfType<ScrollBar>(includeSelf: true) is not null
            || source.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext is not ToolbarConfiguratorItem item)
        {
            return;
        }

        var row = source.FindAncestorOfType<ListBoxItem>(includeSelf: true)!;
        var list = row.FindAncestorOfType<ListBox>();
        if (list == AvailableList)
        {
            if (item.IsInToolbar)
            {
                return;
            }
        }
        else if (list != ConfiguredList)
        {
            return;
        }

        dragItem = item;
        dragFromConfigured = list == ConfiguredList;
        dragPointer = e.Pointer;
        dragStart = e.GetPosition(this);
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!ReferenceEquals(dragPointer, e.Pointer))
        {
            return;
        }

        if (e.Pointer.Captured != this)
        {
            var delta = e.GetPosition(this) - dragStart;
            if (Math.Max(Math.Abs(delta.X), Math.Abs(delta.Y)) < DragThreshold)
            {
                return;
            }

            e.Pointer.Capture(this);
            ShowDragPreview();
        }

        MoveDragPreview(e);
        var drop = GetDrop(e);
        RemovalMarker.IsVisible = drop is { Remove: true };
        InsertionMarker.IsVisible = drop is { Remove: false };
        if (drop is { Remove: false } insertion)
        {
            var bounds = ConfiguredList.Bounds;
            var height = InsertionMarker.Height;
            InsertionMarker.Width = bounds.Width;
            Canvas.SetTop(InsertionMarker, Math.Clamp(insertion.Edge - height / 2, 0, Math.Max(0, bounds.Height - height)));
        }

        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(dragPointer, e.Pointer) || e.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        var wasDragging = e.Pointer.Captured == this;
        var request = wasDragging && GetDrop(e) is { } drop && dragItem is { } item
            ? new ToolbarDropRequestedEventArgs(
                item, dragFromConfigured ? ConfiguredButtons.IndexOf(item) : null, drop.Remove ? null : drop.Index)
            : null;

        EndDrag();
        e.Handled = wasDragging;

        if (request is not null)
        {
            RequestDrop(request);
        }
    }

    private void RequestDrop(ToolbarDropRequestedEventArgs request)
    {
        if (DropRequested is { } handler)
        {
            handler(this, request);
            if (request.Accepted)
            {
                ConfiguredList.SelectedIndex = Math.Min(
                    request.TargetIndex ?? request.SourceIndex!.Value, ConfiguredButtons.Count - 1);
            }

            return;
        }

        if (request.TargetIndex is not { } targetIndex)
        {
            RemoveConfiguredItem(request.Item);
        }
        else if (request.SourceIndex.HasValue)
        {
            MoveConfiguredItem(request.Item, targetIndex);
        }
        else
        {
            InsertAvailableItem(request.Item, targetIndex);
        }
    }

    private (bool Remove, int Index, double Edge)? GetDrop(PointerEventArgs e)
    {
        if (dragItem is not { } item)
        {
            return null;
        }

        var sourceIndex = dragFromConfigured ? ConfiguredButtons.IndexOf(item) : -1;
        if (dragFromConfigured && sourceIndex < 0)
        {
            return null;
        }

        if (sourceIndex >= 0 && HitList(AvailableList, e) is not null)
        {
            return (true, -1, 0);
        }

        if ((!dragFromConfigured && item.IsInToolbar) || HitList(ConfiguredList, e) is not { } hit)
        {
            return null;
        }

        var row = hit.FindAncestorOfType<ListBoxItem>(includeSelf: true);
        var index = ConfiguredButtons.Count;
        var edge = 0d;
        if (row is not null && ConfiguredList.IndexFromContainer(row) is var rowIndex && rowIndex >= 0)
        {
            var after = e.GetPosition(row).Y >= row.Bounds.Height / 2;
            index = rowIndex + (after ? 1 : 0);
            edge = GetRowEdge(row, after);
        }
        else if (index > 0 && ConfiguredList.ContainerFromIndex(index - 1) is ListBoxItem last)
        {
            edge = GetRowEdge(last, after: true);
        }
        else if (index > 0)
        {
            return null;
        }

        // Moving an existing entry shifts insertion points after it one slot to the left.
        if (sourceIndex >= 0 && index > sourceIndex)
        {
            index--;
        }

        return index == sourceIndex ? null : (false, index, edge);
    }

    private static Visual? HitList(ListBox list, PointerEventArgs e)
    {
        var position = e.GetPosition(list);
        return new Rect(list.Bounds.Size).Contains(position)
            && list.InputHitTest(position) is Visual hit
            && hit.FindAncestorOfType<ScrollBar>(includeSelf: true) is null
            ? hit
            : null;
    }

    private double GetRowEdge(ListBoxItem row, bool after) =>
        row.TranslatePoint(new Point(0, after ? row.Bounds.Height : 0), ConfiguredList)?.Y ?? 0;

    private void ShowDragPreview()
    {
        if (dragItem is not { } item)
        {
            return;
        }

        DragPreview.Width = dragFromConfigured ? ConfiguredList.Bounds.Width : AvailableList.Bounds.Width;
        DragPreviewLabel.Text = item.IsSeparator && string.IsNullOrWhiteSpace(item.Label)
            ? SeparatorText
            : item.Label;
        DragPreviewIcon.Source = item.Icon;
        DragPreviewIcon.IsVisible = item.Icon is not null;
        DragPreview.IsVisible = true;
    }

    private void MoveDragPreview(PointerEventArgs e)
    {
        var position = e.GetPosition(DragOverlay);
        var bounds = DragOverlay.Bounds.Size;
        DragPreview.MaxWidth = bounds.Width;
        DragPreview.Measure(bounds);
        var size = DragPreview.DesiredSize;
        Canvas.SetLeft(DragPreview, Math.Clamp(
            position.X + DragPreviewPointerOffset, 0, Math.Max(0, bounds.Width - size.Width)));
        Canvas.SetTop(DragPreview, GetDragPreviewCoordinate(position.Y, size.Height, bounds.Height));
    }

    private static double GetDragPreviewCoordinate(double pointer, double previewSize, double availableSize)
    {
        var afterPointer = pointer + DragPreviewPointerOffset;
        var coordinate = afterPointer + previewSize <= availableSize
            ? afterPointer
            : pointer - DragPreviewPointerOffset - previewSize;
        return Math.Clamp(coordinate, 0, Math.Max(0, availableSize - previewSize));
    }

    private void EndDrag()
    {
        var pointer = dragPointer;
        dragPointer = null;
        dragItem = null;
        dragFromConfigured = false;
        RemovalMarker.IsVisible = false;
        InsertionMarker.IsVisible = false;
        DragPreview.IsVisible = false;
        if (pointer?.Captured == this)
        {
            pointer.Capture(null);
        }
    }
}
