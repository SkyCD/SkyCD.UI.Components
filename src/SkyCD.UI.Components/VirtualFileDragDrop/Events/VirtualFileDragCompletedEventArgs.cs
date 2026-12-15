using System;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Events;

public sealed class VirtualFileDragCompletedEventArgs(
    IVirtualFileDragItem item, VirtualFileDragOutcome outcome, Exception? error) : EventArgs
{
    public IVirtualFileDragItem Item { get; } = item;
    public VirtualFileDragOutcome Outcome { get; } = outcome;
    public Exception? Error { get; } = error;
}
