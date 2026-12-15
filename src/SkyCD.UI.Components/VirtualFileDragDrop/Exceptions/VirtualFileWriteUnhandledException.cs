using System;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Exceptions;

public sealed class VirtualFileWriteUnhandledException(string itemId)
    : InvalidOperationException($"No subscriber accepted the write request for virtual file '{itemId}'.");
