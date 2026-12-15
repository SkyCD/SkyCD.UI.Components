using System;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Exceptions;

public sealed class InvalidVirtualFileNameException(string fileName)
    : ArgumentException($"The virtual file name '{fileName}' is invalid.", nameof(fileName));
