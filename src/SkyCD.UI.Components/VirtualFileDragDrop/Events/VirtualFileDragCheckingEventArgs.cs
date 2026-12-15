using System;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Events;

public sealed class VirtualFileDragCheckingEventArgs(
    IVirtualFileDragItem item, VirtualFileDropTargetStatus targetStatus) : EventArgs
{
    public IVirtualFileDragItem Item { get; } = item;
    public VirtualFileDropTargetStatus TargetStatus { get; } = targetStatus;
    public bool Cancel { get; set; }
}
