using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SkyCD.UI.Components.VirtualFileDragDrop;
using SkyCD.UI.Components.VirtualFileDragDrop.Behaviors;
using Xunit;
using DragComponent = SkyCD.UI.Components.VirtualFileDragDrop.VirtualFileDragDrop;

namespace SkyCD.UI.Standalone.Tests.VirtualFileDragDrop;

public sealed class VirtualFileDragBehaviorTests
{
    private static readonly Point Start = new(20, 20);
    private static readonly Point BelowThreshold = new(25, 20);
    private static readonly Point BeyondThreshold = new(26, 20);

    [AvaloniaTheory]
    [InlineData("click")]
    [InlineData("release")]
    [InlineData("deactivation")]
    [InlineData("editor")]
    [InlineData("detach")]
    [InlineData("button-up")]
    public void CancelledGesturesDoNotRequestDrag(string mode)
    {
        var source = new Border { Background = Brushes.Transparent, Child = mode == "editor" ? new TextBox() : null };
        var window = ShowWindow(source);
        try
        {
            using var behavior = new VirtualFileDragBehavior<DragItem>(window, source, _ => new DragItem());
            var requests = 0;
            behavior.DragRequested += (_, _) => requests++;

            window.MouseDown(Start, MouseButton.Left);
            window.MouseMove(BelowThreshold, RawInputModifiers.LeftMouseButton);
            switch (mode)
            {
                case "click":
                case "release":
                    window.MouseUp(BelowThreshold, MouseButton.Left);
                    break;
                case "deactivation":
                    Deactivate(window);
                    break;
                case "detach":
                    window.Content = null;
                    break;
                case "button-up":
                    window.MouseMove(BeyondThreshold, RawInputModifiers.None);
                    break;
            }

            if (mode != "click")
                window.MouseMove(BeyondThreshold, RawInputModifiers.LeftMouseButton);

            Assert.Equal(0, requests);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData("decline")]
    [InlineData("unavailable")]
    [InlineData("release")]
    [InlineData("deactivation")]
    public async Task HostCanDeclineAndPendingPreparationCanBeCancelled(string mode)
    {
        var source = new Border { Background = Brushes.Transparent };
        var window = ShowWindow(source);
        try
        {
            using var behavior = new VirtualFileDragBehavior<DragItem>(window, source, _ => new DragItem());
            var ready = new TaskCompletionSource<bool>();
            Task? accepted = null;
            var token = CancellationToken.None;
            var starts = 0;
            var requests = 0;
            var handled = false;
            source.AddHandler(InputElement.PointerMovedEvent, (_, e) => handled = e.Handled,
                RoutingStrategies.Tunnel, handledEventsToo: true);
            behavior.DragRequested += (_, request) =>
            {
                requests++;
                if (mode == "decline")
                    return;

                accepted = request.AcceptAsync(cancellationToken =>
                {
                    token = cancellationToken;
                    return ready.Task;
                }, () =>
                {
                    starts++;
                    return Task.CompletedTask;
                });
            };

            window.MouseDown(Start, MouseButton.Left);
            window.MouseMove(BeyondThreshold, RawInputModifiers.LeftMouseButton);
            Assert.Equal(1, requests);
            Assert.Equal(mode != "decline", handled);
            window.MouseMove(new Point(40, 20), RawInputModifiers.LeftMouseButton);
            Assert.Equal(1, requests);

            if (mode == "release")
                window.MouseUp(BeyondThreshold, MouseButton.Left);
            if (mode == "deactivation")
                Deactivate(window);

            Assert.Equal(mode is "release" or "deactivation", token.IsCancellationRequested);
            ready.SetResult(mode != "unavailable");
            if (accepted is not null)
                await accepted;
            Assert.Equal(0, starts);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task AcceptedGesturePassesOriginalPressAndStreamsThroughDropWriter()
    {
        var source = new Border { Background = Brushes.Transparent };
        var window = ShowWindow(source);
        try
        {
            var item = new DragItem();
            using var behavior = new VirtualFileDragBehavior<DragItem>(window, source, _ => item);
            var component = new DragComponent();
            using var target = new MemoryStream();
            var content = new byte[] { 1, 2, 3 };
            component.WriteRequested += request =>
            {
                Assert.Same(item, request.Item);
                return request.Stream.WriteAsync(content, request.CancellationToken).AsTask();
            };

            PointerPressedEventArgs? press = null;
            source.AddHandler(InputElement.PointerPressedEvent, (_, e) => press = e, RoutingStrategies.Tunnel);
            Task? drag = null;
            behavior.DragRequested += (_, request) =>
            {
                Assert.NotNull(press);
                Assert.Same(press, request.Press);
                Assert.Same(item, request.Item);
                drag = request.AcceptAsync(_ => Task.FromResult(true),
                    () => component.DispatchWriteAsync(new(request.Item, target, CancellationToken.None)));
            };

            window.MouseDown(Start, MouseButton.Left);
            window.MouseMove(BelowThreshold, RawInputModifiers.LeftMouseButton);
            Assert.Null(drag);
            Assert.Empty(target.ToArray());
            window.MouseMove(BeyondThreshold, RawInputModifiers.LeftMouseButton);

            Assert.NotNull(drag);
            await drag;
            Assert.Equal(content, target.ToArray());
        }
        finally
        {
            window.Close();
        }
    }

    // Headless windows do not send a native deactivation notification.
    private static void Deactivate(Window window) =>
        typeof(WindowBase).GetMethod("HandleDeactivated", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(window, null);

    private static Window ShowWindow(Control source)
    {
        var window = new Window { Width = 400, Height = 300, Content = source };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private sealed class DragItem : IVirtualFileDragItem
    {
        public string Id => "item";
        public string FileName => "item.txt";
    }
}
