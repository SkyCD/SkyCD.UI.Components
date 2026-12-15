using System;

namespace SkyCD.UI.Components.VirtualFileDragDrop;

public sealed class VirtualFileDragUnavailableException(Exception? inner = null)
    : InvalidOperationException("Virtual-file drag and drop is unavailable.", inner);
