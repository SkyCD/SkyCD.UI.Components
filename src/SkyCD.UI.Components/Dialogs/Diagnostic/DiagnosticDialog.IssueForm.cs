using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SkyCD.UI.Dialogs;

public sealed partial class DiagnosticDialog
{
    /// <summary>Raised after building the default issue title and body, before opening the form.</summary>
    public event EventHandler<ConfigureIssueEventArgs>? ConfigureIssue;

    /// <summary>Raised before opening the issue form with the platform launcher.</summary>
    public event EventHandler<LaunchUriRequestedEventArgs>? LaunchUriRequested;

    private async Task OpenIssueFormAsync(Uri repositoryUrl, string issueTitle)
    {
        try
        {
            var issue = new ConfigureIssueEventArgs(
                title: issueTitle,
                body: string.Join(Environment.NewLine, reportFields.Select(field => $"{field.Key}: {field.Value}")));
            ConfigureIssue?.Invoke(this, issue);

            if (!repositoryUrl.IsAbsoluteUri || repositoryUrl.Scheme is not ("http" or "https"))
            {
                throw new ArgumentException("The repository URL must be an absolute HTTP or HTTPS address.", nameof(repositoryUrl));
            }

            var uri = new Uri(repositoryUrl.GetLeftPart(UriPartial.Path).TrimEnd('/') +
                $"/issues/new?title={Uri.EscapeDataString(issue.Title)}&body={Uri.EscapeDataString(issue.Body)}");
            var launch = new LaunchUriRequestedEventArgs(uri);
            LaunchUriRequested?.Invoke(this, launch);
            if (!launch.Handled && !await Launcher.LaunchUriAsync(uri))
            {
                Trace.TraceWarning("Could not open the diagnostic issue form.");
            }
        }
        catch (Exception exception)
        {
            Trace.TraceError("Could not open the diagnostic issue form: {0}", exception.GetType().Name);
        }
    }
}
