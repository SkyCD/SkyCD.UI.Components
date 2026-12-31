using System;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content with built-in review, export and dismissal actions.</summary>
public sealed partial class DiagnosticDialog : Window
{
    private Func<Uri, Task<bool>> launchUriAsync;

    public DiagnosticDialog(string title, string heading, string introduction, Control details,
        DiagnosticDialogActions? actions = null)
        : this(title, heading, introduction, details, actions, null)
    {
    }

    internal DiagnosticDialog(string title, string heading, string introduction, Control details,
        DiagnosticDialogActions? actions, Func<Uri, Task<bool>>? launchUriAsync)
    {
        this.launchUriAsync = launchUriAsync ?? (uri => Launcher.LaunchUriAsync(uri));
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.Content = details;

        var repository = actions?.Repository;
        ReviewButton.IsVisible = RelatedButton.IsVisible = repository is not null;
        if (repository is not null)
        {
            ReviewButton.Content = repository.ReviewText;
            ReviewButton.Click += async (_, _) => await OpenRepositoryPageAsync(repository.CreateReviewUri,
                repository.LaunchFailedText);
            RelatedButton.Content = repository.FindRelatedText;
            RelatedButton.Click += async (_, _) => await OpenRepositoryPageAsync(repository.CreateRelatedIssuesUri,
                repository.LaunchFailedText);
        }

        var export = actions?.Export;
        SaveButton.IsVisible = export is not null;
        if (export is not null)
        {
            SaveButton.Content = export.Text;
            SaveButton.Click += async (_, _) => await SaveReportAsync(export);
        }

        CloseButton.Content = actions?.CloseText ?? "Close";
        CloseButton.Click += (_, _) => Close();
    }

    private async Task OpenRepositoryPageAsync(Func<Uri> createUri, string failedText)
    {
        try
        {
            if (await launchUriAsync(createUri()))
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

    private async Task SaveReportAsync(DiagnosticReportExport export)
    {
        SaveButton.IsEnabled = false;
        try
        {
            using (var file = await ModalStoragePicker.SaveFileAsync(this, export.PickerOptions))
            {
                if (file is null)
                {
                    return;
                }

                var report = await export.GetReportAsync();
                await using var stream = await file.OpenWriteAsync();
                stream.SetLength(0);
                await stream.WriteAsync(report);
            }

            ShowFeedback(export.SavedText);
        }
        catch (Exception)
        {
            ShowFeedback(export.FailedText);
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }

    /// <summary>Shows feedback for a host action in an accessible live region.</summary>
    public void ShowFeedback(string message) => Feedback.Text = message;
}
