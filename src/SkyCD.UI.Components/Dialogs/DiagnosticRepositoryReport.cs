using System;

namespace SkyCD.UI.Dialogs;

/// <summary>Provides the GitHub repository and report data for the dialog's review and related-issue actions.</summary>
/// <param name="RepositoryUrl">The browsable URL of a GitHub repository.</param>
/// <param name="IssueTitle">The title to prefill on the issue form.</param>
/// <param name="GetIssueBody">Supplies the current reviewed report when Review is clicked.</param>
/// <param name="RelatedIssuesQuery">The query to use in the repository's issue search.</param>
/// <param name="ReviewText">The Review button label.</param>
/// <param name="FindRelatedText">The Find Related button label.</param>
/// <param name="LaunchFailedText">The feedback shown if the browser cannot open.</param>
public sealed record DiagnosticRepositoryReport(
    Uri RepositoryUrl,
    string IssueTitle,
    Func<string> GetIssueBody,
    string RelatedIssuesQuery,
    string ReviewText = "Review report…",
    string FindRelatedText = "Find related issues",
    string LaunchFailedText = "Could not open the browser.")
{
    internal Uri CreateReviewUri() => BuildIssueUri("/issues/new",
        $"title={Uri.EscapeDataString(IssueTitle)}&body={Uri.EscapeDataString(GetIssueBody())}");

    internal Uri CreateRelatedIssuesUri() => BuildIssueUri("/issues", $"q={Uri.EscapeDataString(RelatedIssuesQuery)}");

    private Uri BuildIssueUri(string path, string query)
    {
        if (!RepositoryUrl.IsAbsoluteUri || RepositoryUrl.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException("The repository URL must be an absolute HTTP or HTTPS address.", nameof(RepositoryUrl));
        }

        return new Uri(RepositoryUrl.GetLeftPart(UriPartial.Path).TrimEnd('/') + path + "?" + query);
    }
}
