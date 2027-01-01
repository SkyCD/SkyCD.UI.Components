using System;

namespace SkyCD.UI.Dialogs;

/// <summary>Allows the host to handle opening a URI.</summary>
public sealed class LaunchUriRequestedEventArgs(Uri uri) : EventArgs
{
    public Uri Uri { get; } = uri;

    /// <summary>Set to true to take responsibility for opening the URI and reporting any failure.</summary>
    public bool Handled { get; set; }
}
