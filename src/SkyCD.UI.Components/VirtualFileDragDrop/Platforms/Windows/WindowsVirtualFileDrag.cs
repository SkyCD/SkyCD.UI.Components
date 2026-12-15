using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Platforms.Windows;

/// <summary>Offers an Explorer virtual file with contents supplied only during the drop.</summary>
[SupportedOSPlatform("windows")]
internal sealed class WindowsVirtualFileDrag(string fileName, Func<string, Task> download, Func<bool, bool>? canDrop = null) : IDisposable
{
    internal const int FormatUnavailable = unchecked((int)0x80040064);
    private const int DragDropSDoDrop = 0x00040100;
    private const int DragDropSCancel = 0x00040101;
    private const int DragDropSUseDefaultCursors = 0x00040102;
    private const int LeftButton = 1;
    private const int Copy = 1;
    private const uint ShareDenyNone = 0x40;
    private string? stagedPath;

    internal static bool IsValidName(string name) =>
        name.Length is > 0 and < 260 && name is not "." and not ".." &&
        name[^1] is not '.' and not ' ' && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    public bool Run()
    {
        var source = new DropSource(canDrop);
        var data = new WindowsVirtualFileData(fileName, source, DownloadFile);
        Marshal.ThrowExceptionForHR(OleInitialize(IntPtr.Zero));
        try
        {
            var hr = DoDragDrop(data, source, Copy, out var effect);
            if ((data.Failure ?? source.Failure) is { } failure)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(failure);
            }

            Marshal.ThrowExceptionForHR(hr);
            return hr == DragDropSDoDrop && effect != 0;
        }
        finally
        {
            OleUninitialize();
        }
    }

    internal IntPtr DownloadFile()
    {
        if (stagedPath is null)
        {
            stagedPath = Path.Combine(Path.GetTempPath(), $"skycd-drop-{Guid.NewGuid():N}");
            var task = download(stagedPath);
            if (!task.IsCompleted)
            {
                var frame = new DispatcherFrame();
                task.GetAwaiter().OnCompleted(() => frame.Continue = false);
                Dispatcher.UIThread.PushFrame(frame);
            }

            task.GetAwaiter().GetResult();
        }

        // Explorer can request another independent stream for the same virtual file.
        Marshal.ThrowExceptionForHR(
            SHCreateStreamOnFileEx(stagedPath, ShareDenyNone, 0, false, IntPtr.Zero, out var stream));
        return stream;
    }

    public void Dispose()
    {
        if (stagedPath is { } path)
        {
            // This drag source is synchronous. The target finishes reading the stream
            // before DoDragDrop returns and the caller disposes the source.
            File.Delete(path);
            stagedPath = null;
        }
    }

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern int OleInitialize(IntPtr reserved);

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern void OleUninitialize();

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern int DoDragDrop(
        [MarshalAs(UnmanagedType.Interface)] IDataObject data,
        [MarshalAs(UnmanagedType.Interface)] IWindowsVirtualFileDropSource source,
        int allowedEffects, out int effect);

    [DllImport("shlwapi.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern int SHCreateStreamOnFileEx(string path, uint mode, uint attributes,
        [MarshalAs(UnmanagedType.Bool)] bool create, IntPtr template, out IntPtr stream);

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.None)]
    internal sealed class DropSource(Func<bool, bool>? canDrop = null) : IWindowsVirtualFileDropSource
    {
        public bool Dropping { get; private set; }
        public Exception? Failure { get; private set; }
        private bool allowed = true;

        public int QueryContinueDrag(bool escapePressed, int keyState)
        {
            if (escapePressed || Failure is not null || (!allowed && (keyState & LeftButton) == 0))
            {
                Dropping = false;
                return DragDropSCancel;
            }

            Dropping = (keyState & LeftButton) == 0;
            return Dropping ? DragDropSDoDrop : 0;
        }

        public int GiveFeedback(int effect)
        {
            try
            {
                allowed = canDrop?.Invoke(effect != 0) ?? true;
                if (!allowed && effect != 0)
                {
                    SetCursor(LoadCursor(IntPtr.Zero, (IntPtr)32648)); // IDC_NO
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Failure = ex;
            }

            return DragDropSUseDefaultCursors;
        }

        [DllImport("user32.dll", EntryPoint = "LoadCursorW")]
        private static extern IntPtr LoadCursor(IntPtr instance, IntPtr cursor);

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr SetCursor(IntPtr cursor);
    }
}
