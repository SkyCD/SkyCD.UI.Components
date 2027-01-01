using System;

namespace SkyCD.UI.Dialogs;

/// <summary>Allows the host to customize the prefilled GitHub issue.</summary>
public sealed class ConfigureIssueEventArgs(string title, string body) : EventArgs
{
    public string Title { get; set; } = title;
    public string Body { get; set; } = body;
}
