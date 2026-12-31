using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using SkyCD.UI.Components.VirtualFileDragDrop.Behaviors;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;
using SkyCD.UI.Controls.Grids;

namespace SkyCD.UI.Components.VirtualFileDragDrop;

internal sealed class ItemFileDragSource<T> where T : class
{
    private readonly Control owner;
    private readonly Func<ListBox?> getList;
    private VirtualFileDragBehavior<T>? behavior;
    private EventHandler<VirtualFileDragRequestedEventArgs<T>>? requested;

    public ItemFileDragSource(Control owner, Func<ListBox?> getList)
    {
        this.owner = owner;
        this.getList = getList;
        owner.AttachedToVisualTree += (_, _) => Attach();
        owner.DetachedFromVisualTree += (_, _) => Detach();
    }

    public event EventHandler<VirtualFileDragRequestedEventArgs<T>> Requested
    {
        add
        {
            requested += value;
            Attach();
        }
        remove
        {
            requested -= value;
            if (requested is null)
                Detach();
        }
    }

    private void Attach()
    {
        if (behavior is null && requested is not null && TopLevel.GetTopLevel(owner) is Window window)
        {
            behavior = new VirtualFileDragBehavior<T>(window, owner, ResolveItem);
            behavior.DragRequested += OnDragRequested;
        }
    }

    private void Detach()
    {
        if (behavior is not { } attached)
            return;

        behavior = null;
        attached.DragRequested -= OnDragRequested;
        attached.Dispose();
    }

    private void OnDragRequested(object? sender, VirtualFileDragRequestedEventArgs<T> request)
    {
        if (EqualityComparer<T>.Default.Equals(request.Item, ResolveItem(request.Press)))
            requested?.Invoke(owner, request);
    }

    private T? ResolveItem(PointerPressedEventArgs press)
    {
        if (getList() is not { } list || list is SkyGrid { CanReorderRows: true })
            return null;

        for (var visual = press.Source as Visual; visual is not null && visual is not ListBox;
             visual = visual.GetVisualParent())
        {
            if (visual is ListBoxItem row)
            {
                return ReferenceEquals(ItemsControl.ItemsControlFromItemContainer(row), list)
                    ? list.ItemFromContainer(row) as T
                    : null;
            }
        }

        return null;
    }
}
