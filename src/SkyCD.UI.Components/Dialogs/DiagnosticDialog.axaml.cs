using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content with built-in review, export and dismissal actions.</summary>
public sealed partial class DiagnosticDialog : Window
{
    internal Func<Uri, Task<bool>> LaunchUriAsync { get; set; }

    public DiagnosticDialog(string title, string heading, string introduction, Control details,
        Uri? repositoryUrl = null, string? issueTitle = null, Func<string>? getIssueBody = null,
        string? relatedIssuesQuery = null, FilePickerSaveOptions? pickerOptions = null,
        Func<Task<ReadOnlyMemory<byte>>>? getReportAsync = null, string reviewText = "Review report…",
        string findRelatedText = "Find related issues", string saveText = "Save diagnostics…",
        string closeText = "Close", string launchFailedText = "Could not open the browser.",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.")
    {
        LaunchUriAsync = uri => Launcher.LaunchUriAsync(uri);
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.Content = details;

        ConfigureLink(ReviewButton, reviewText, repositoryUrl is null || getIssueBody is null
            ? null
            : () => BuildIssueUri(repositoryUrl, "/issues/new",
                $"title={Uri.EscapeDataString(issueTitle ?? heading)}&body={Uri.EscapeDataString(getIssueBody())}"),
            launchFailedText);
        ConfigureLink(RelatedButton, findRelatedText, repositoryUrl is null || relatedIssuesQuery is null
            ? null
            : () => BuildIssueUri(repositoryUrl, "/issues", $"q={Uri.EscapeDataString(relatedIssuesQuery)}"),
            launchFailedText);

        SaveButton.IsVisible = pickerOptions is not null && getReportAsync is not null;
        if (pickerOptions is not null && getReportAsync is not null)
        {
            SaveButton.Content = saveText;
            SaveButton.Click += async (_, _) => await SaveReportAsync(pickerOptions, getReportAsync, savedText, saveFailedText);
        }

        CloseButton.Content = closeText;
        CloseButton.Click += (_, _) => Close();
    }

    private void ConfigureLink(Button button, string text, Func<Uri>? createUri, string failedText)
    {
        button.IsVisible = createUri is not null;
        if (createUri is not null)
        {
            button.Content = text;
            button.Click += async (_, _) => await OpenRepositoryPageAsync(createUri, failedText);
        }
    }

    private static Uri BuildIssueUri(Uri repositoryUrl, string path, string query)
    {
        if (!repositoryUrl.IsAbsoluteUri || repositoryUrl.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException("The repository URL must be an absolute HTTP or HTTPS address.", nameof(repositoryUrl));
        }

        return new Uri(repositoryUrl.GetLeftPart(UriPartial.Path).TrimEnd('/') + path + "?" + query);
    }

    private async Task OpenRepositoryPageAsync(Func<Uri> createUri, string failedText)
    {
        try
        {
            if (await LaunchUriAsync(createUri()))
            {
                return;
            }
        }
        catch (Exception)
        {
            // A failed launcher or invalid repository URL is shown as dialog feedback.
        }

        ShowFeedback(failedText);
    }

    private async Task SaveReportAsync(FilePickerSaveOptions pickerOptions, Func<Task<ReadOnlyMemory<byte>>> getReportAsync,
        string savedText, string failedText)
    {
        SaveButton.IsEnabled = false;
        try
        {
            using (var file = await ModalStoragePicker.SaveFileAsync(this, pickerOptions))
            {
                if (file is null)
                {
                    return;
                }

                var report = await getReportAsync();
                await using var stream = await file.OpenWriteAsync();
                stream.SetLength(0);
                await stream.WriteAsync(report);
            }

            ShowFeedback(savedText);
        }
        catch (Exception)
        {
            ShowFeedback(failedText);
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }

    /// <summary>Shows feedback for a host action in an accessible live region.</summary>
    public void ShowFeedback(string message) => Feedback.Text = message;
}
