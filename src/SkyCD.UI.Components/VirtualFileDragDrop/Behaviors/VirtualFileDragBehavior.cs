using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Behaviors;

/// <summary>Recognizes mouse drag gestures on an opt-in source within an Avalonia window.</summary>
public sealed class VirtualFileDragBehavior<T> : IDisposable where T : class
{
    private const double DragThreshold = 6;
    private readonly Window window;
    private readonly Control source;
    private readonly Func<PointerPressedEventArgs, T?> resolveItem;
    private (PointerPressedEventArgs Press, Point Origin, T Item)? pending;
    private CancellationTokenSource? preparation;
    private bool active;
    private bool disposed;

    public VirtualFileDragBehavior(Window window, Control source, Func<PointerPressedEventArgs, T?> resolveItem)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(resolveItem);
        this.window = window;
        this.source = source;
        this.resolveItem = resolveItem;

        source.AddHandler(InputElement.PointerPressedEvent, OnPressed, RoutingStrategies.Tunnel);
        window.AddHandler(InputElement.PointerMovedEvent, OnMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.AddHandler(InputElement.PointerReleasedEvent, OnReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
        window.Deactivated += CancelGesture;
        window.Closed += OnClosed;
        source.DetachedFromVisualTree += CancelGesture;
    }

    /// <summary>Raised after crossing the movement threshold. Leave the request unaccepted to decline it.</summary>
    public event EventHandler<VirtualFileDragRequestedEventArgs<T>>? DragRequested;

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        if (active || e.Pointer.Type != PointerType.Mouse ||
            e.GetCurrentPoint(window).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed)
        {
            return;
        }

        pending = null;
        for (var visual = e.Source as Visual; visual is not null; visual = visual.GetVisualParent())
        {
            if (visual is TextBox or Button or ComboBox or NumericUpDown or Slider or ScrollBar)
                return;
            if (ReferenceEquals(visual, source))
                break;
        }

        if (resolveItem(e) is { } item)
            pending = (e, e.GetPosition(window), item);
    }

    private void OnMoved(object? sender, PointerEventArgs e)
    {
        if (pending is not { } gesture || !ReferenceEquals(gesture.Press.Pointer, e.Pointer))
            return;

        if (!e.GetCurrentPoint(window).Properties.IsLeftButtonPressed)
        {
            pending = null;
            return;
        }

        var distance = e.GetPosition(window) - gesture.Origin;
        if (Math.Abs(distance.X) < DragThreshold && Math.Abs(distance.Y) < DragThreshold)
            return;

        pending = null;
        var request = new VirtualFileDragRequestedEventArgs<T>(gesture.Item, gesture.Press, (prepare, start) =>
        {
            if (disposed)
                return Task.CompletedTask;

            e.Handled = true;
            return RunAsync(prepare, start);
        });

        try
        {
            DragRequested?.Invoke(this, request);
        }
        finally
        {
            request.Close();
        }
    }

    private async Task RunAsync(Func<CancellationToken, Task<bool>> prepare, Func<Task> start)
    {
        active = true;
        try
        {
            using (var cancellation = new CancellationTokenSource())
            {
                preparation = cancellation;
                try
                {
                    if (!await prepare(cancellation.Token) || cancellation.IsCancellationRequested)
                        return;
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
                {
                    return;
                }
                finally
                {
                    preparation = null;
                }
            }

            // Native drag startup can release pointer capture or deactivate the window.
            await start();
        }
        finally
        {
            active = false;
        }
    }

    private void OnReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Mouse &&
            e.GetCurrentPoint(window).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased)
        {
            CancelGesture(sender, e);
        }
    }

    private void CancelGesture(object? sender, EventArgs e)
    {
        pending = null;
        preparation?.Cancel();
    }

    private void OnClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        source.RemoveHandler(InputElement.PointerPressedEvent, OnPressed);
        window.RemoveHandler(InputElement.PointerMovedEvent, OnMoved);
        window.RemoveHandler(InputElement.PointerReleasedEvent, OnReleased);
        window.Deactivated -= CancelGesture;
        window.Closed -= OnClosed;
        source.DetachedFromVisualTree -= CancelGesture;
        CancelGesture(null, EventArgs.Empty);
    }
}
