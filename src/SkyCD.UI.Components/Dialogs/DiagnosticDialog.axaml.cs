using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content with built-in review, export and dismissal actions.</summary>
public sealed partial class DiagnosticDialog : Window
{
    public DiagnosticDialog(string title, string heading, string introduction,
        Uri? repositoryUrl = null, string? issueTitle = null, string reviewText = "Review report…",
        string saveText = "Save diagnostics…", string closeText = "Close",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.",
        string detailsName = "Diagnostic report", string errorTypeLabel = "Error type",
        string rootCauseTypeLabel = "Root cause type", string zipFileTypeText = "ZIP archive",
        string errorCodeLabel = "HRESULT", string stackFramesLabel = "Stack frames",
        string rootCauseCodeLabel = "Root cause HRESULT", string rootCauseStackFramesLabel = "Root cause stack frames")
    {
        this.errorTypeLabel = errorTypeLabel;
        this.rootCauseTypeLabel = rootCauseTypeLabel;
        this.errorCodeLabel = errorCodeLabel;
        this.stackFramesLabel = stackFramesLabel;
        this.rootCauseCodeLabel = rootCauseCodeLabel;
        this.rootCauseStackFramesLabel = rootCauseStackFramesLabel;
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.ItemsSource = reportFields;
        Details.ScrollHost.Focusable = true;
        AutomationProperties.SetName(Details.ScrollHost, detailsName);

        ReviewButton.IsVisible = repositoryUrl is not null;
        if (repositoryUrl is not null)
        {
            ReviewButton.Content = reviewText;
            ReviewButton.Click += async (_, _) => await OpenIssueFormAsync(repositoryUrl, issueTitle ?? heading);
        }

        var options = new FilePickerSaveOptions
        {
            Title = saveText,
            SuggestedFileName = "diagnostics.zip",
            DefaultExtension = "zip",
            FileTypeChoices = [new FilePickerFileType(zipFileTypeText) { Patterns = ["*.zip"] }]
        };
        SaveButton.IsVisible = false;
        SaveButton.Content = saveText;
        SaveButton.Click += async (_, _) => await SaveReportAsync(options, savedText, saveFailedText);

        CloseButton.Content = closeText;
        CloseButton.Click += (_, _) => Close();
    }

    /// <summary>Shows feedback for a host action in an accessible live region.</summary>
    public void ShowFeedback(string message) => Feedback.Text = message;
}
