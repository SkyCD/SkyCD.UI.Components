using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Input;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Events;

/// <summary>A drag gesture recognized for the item resolved at pointer press.</summary>
public sealed class VirtualFileDragRequestedEventArgs<T> : EventArgs where T : class
{
    private Func<Func<CancellationToken, Task<bool>>, Func<Task>, Task>? accept;

    internal VirtualFileDragRequestedEventArgs(T item, PointerPressedEventArgs press,
        Func<Func<CancellationToken, Task<bool>>, Func<Task>, Task> accept)
    {
        Item = item;
        Press = press;
        this.accept = accept;
    }

    public T Item { get; }

    public PointerPressedEventArgs Press { get; }

    /// <summary>
    /// Accepts the request. Call during event dispatch, before awaiting other work.
    /// Release or deactivation cancels preparation. The start callback runs only if preparation
    /// returns true while the gesture is still pending. Await the returned task to observe failures.
    /// </summary>
    public Task AcceptAsync(Func<CancellationToken, Task<bool>> prepare, Func<Task> start)
    {
        ArgumentNullException.ThrowIfNull(prepare);
        ArgumentNullException.ThrowIfNull(start);

        var handler = accept ?? throw new InvalidOperationException("The drag request is no longer available.");
        accept = null;
        return handler(prepare, start);
    }

    internal void Close() => accept = null;
}
