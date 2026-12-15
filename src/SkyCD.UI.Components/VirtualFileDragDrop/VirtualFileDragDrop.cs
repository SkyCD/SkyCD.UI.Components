using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;
using SkyCD.UI.Components.VirtualFileDragDrop.Exceptions;
using SkyCD.UI.Components.VirtualFileDragDrop.Platforms.Windows;
using SkyCD.UI.Components.VirtualFileDragDrop.Platforms.MacOS;
using SkyCD.UI.Components.VirtualFileDragDrop.Platforms.X11;

namespace SkyCD.UI.Components.VirtualFileDragDrop;

/// <summary>Starts virtual file exports and custom-format drags from an Avalonia window.</summary>
public sealed class VirtualFileDragDrop
{
    private bool active;

    public event EventHandler<VirtualFileDragCheckingEventArgs>? CanDrop;
    public event VirtualFileWriteRequestedHandler? WriteRequested;
    public event EventHandler<VirtualFileDragCompletedEventArgs>? Completed;

    /// <summary>
    /// Starts a virtual file drag. Supply custom data to run an Avalonia data drag instead.
    /// </summary>
    public async Task StartAsync(Window window, PointerPressedEventArgs press, IVirtualFileDragItem item,
        DataTransfer? customData = null, CancellationToken cancellationToken = default)
    {
        Dispatcher.UIThread.VerifyAccess();
        if (active)
            throw new InvalidOperationException("This component already has an active drag.");

        active = true;
        var outcome = VirtualFileDragOutcome.Cancelled;
        Exception? error = null;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var allowed = CheckDrop(item, VirtualFileDropTargetStatus.Unknown);
            var handle = window.TryGetPlatformHandle();
            if (customData is not null)
            {
                var effect = await DragDrop.DoDragDropAsync(press, customData,
                    allowed ? DragDropEffects.Copy : DragDropEffects.None);
                outcome = effect == DragDropEffects.None ? VirtualFileDragOutcome.Cancelled : VirtualFileDragOutcome.Completed;
            }
            else if (OperatingSystem.IsLinux() && handle?.HandleDescriptor == "XID")
            {
                if (allowed && !LinuxDirectSaveDrag.IsValidName(item.FileName))
                    throw new InvalidVirtualFileNameException(item.FileName);

                press.Pointer.Capture(null);
                Func<string, Task>? save = allowed ? path => WriteDestinationAsync(item, path, cancellationToken) : null;
                if (await new LinuxDirectSaveDrag(item.FileName, save, accepted => CheckTarget(item, accepted))
                        .RunAsync(window.PlatformImpl))
                    outcome = VirtualFileDragOutcome.Completed;
            }
            else if (!allowed)
            {
                await DragDrop.DoDragDropAsync(press, new DataTransfer(), DragDropEffects.None);
            }
            else if (OperatingSystem.IsWindows())
            {
                if (!WindowsVirtualFileDrag.IsValidName(item.FileName))
                    throw new InvalidVirtualFileNameException(item.FileName);

                press.Pointer.Capture(null);
                using var drag = new WindowsVirtualFileDrag(item.FileName,
                    path => WriteAsync(item, path, cancellationToken), accepted => CheckTarget(item, accepted));
                if (drag.Run())
                    outcome = VirtualFileDragOutcome.Completed;
            }
            else if (OperatingSystem.IsMacOS() && handle?.HandleDescriptor == "NSWindow")
            {
                if (!MacFilePromiseDrag.IsValidName(item.FileName))
                    throw new InvalidVirtualFileNameException(item.FileName);

                press.Pointer.Capture(null);
                if (await new MacFilePromiseDrag(item.FileName,
                    path => WriteDestinationAsync(item, path, cancellationToken)).RunAsync(handle.Handle))
                    outcome = VirtualFileDragOutcome.Completed;
            }
            else
            {
                await DragDrop.DoDragDropAsync(press, new DataTransfer(), DragDropEffects.None);
                throw new VirtualFileDragUnavailableException();
            }
        }
        catch (OperationCanceledException)
        {
            outcome = VirtualFileDragOutcome.Cancelled;
        }
        catch (Exception ex)
        {
            outcome = VirtualFileDragOutcome.Failed;
            error = ex;
            throw;
        }
        finally
        {
            active = false;
            Completed?.Invoke(this, new(item, outcome, error));
        }
    }

    private bool CheckTarget(IVirtualFileDragItem item, bool accepted) =>
        CheckDrop(item, accepted ? VirtualFileDropTargetStatus.Accepted : VirtualFileDropTargetStatus.Rejected);

    private bool CheckDrop(IVirtualFileDragItem item, VirtualFileDropTargetStatus status)
    {
        if (CanDrop is not { } handlers)
            return true;

        var args = new VirtualFileDragCheckingEventArgs(item, status);
        foreach (EventHandler<VirtualFileDragCheckingEventArgs> handler in handlers.GetInvocationList())
        {
            handler(this, args);
            if (args.Cancel)
                return false;
        }

        return true;
    }

    private async Task WriteDestinationAsync(IVirtualFileDragItem item, string destination, CancellationToken cancellationToken)
    {
        var path = Path.Combine(Path.GetDirectoryName(destination)!, $".virtual-file-drop-{Guid.NewGuid():N}");
        try
        {
            await WriteAsync(item, path, cancellationToken);
            File.Move(path, destination, overwrite: false);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private async Task WriteAsync(IVirtualFileDragItem item, string path, CancellationToken cancellationToken)
    {
        await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 64 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        await DispatchWriteAsync(new(item, target, cancellationToken));
    }

    internal async Task DispatchWriteAsync(VirtualFileWriteRequest request)
    {
        request.CancellationToken.ThrowIfCancellationRequested();
        if (WriteRequested is { } handlers)
        {
            foreach (VirtualFileWriteRequestedHandler handler in handlers.GetInvocationList())
            {
                if (handler(request) is { } write)
                {
                    await write;
                    request.CancellationToken.ThrowIfCancellationRequested();
                    return;
                }
            }
        }

        throw new VirtualFileWriteUnhandledException(request.Item.Id);
    }
}
