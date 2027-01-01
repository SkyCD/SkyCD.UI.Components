using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using SkyCD.UI.Controls.Diagnostics;
using SkyCD.UI.Controls.Progress;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content with built-in review, export and dismissal actions.</summary>
public sealed partial class DiagnosticDialog : Window
{
    internal Func<Uri, Task<bool>> LaunchUriAsync { get; set; }

    public DiagnosticDialog(string title, string heading, string introduction, IEnumerable<DiagnosticDetail> details,
        Uri? repositoryUrl = null, string? issueTitle = null, Func<string>? getIssueBody = null,
        string? relatedIssuesQuery = null, FilePickerSaveOptions? pickerOptions = null,
        string reviewText = "Review report…",
        string findRelatedText = "Find related issues", string saveText = "Save diagnostics…",
        string closeText = "Close", string launchFailedText = "Could not open the browser.",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.",
        string detailsName = "Diagnostic report")
    {
        LaunchUriAsync = uri => Launcher.LaunchUriAsync(uri);
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        var reportFields = details.ToArray();
        var viewer = new OperationLogViewer
        {
            AutoScrollToEnd = false,
            ItemsSource = reportFields,
            ItemTemplate = new FuncDataTemplate<DiagnosticDetail>((field, _) => CreateReportRow(field))
        };
        viewer.ScrollHost.Focusable = true;
        AutomationProperties.SetName(viewer.ScrollHost, detailsName);
        Details.Content = viewer;

        ConfigureLink(ReviewButton, reviewText, repositoryUrl is null || getIssueBody is null
            ? null
            : () => BuildIssueUri(repositoryUrl, "/issues/new",
                $"title={Uri.EscapeDataString(issueTitle ?? heading)}&body={Uri.EscapeDataString(getIssueBody())}"),
            launchFailedText);
        ConfigureLink(RelatedButton, findRelatedText, repositoryUrl is null || relatedIssuesQuery is null
            ? null
            : () => BuildIssueUri(repositoryUrl, "/issues", $"q={Uri.EscapeDataString(relatedIssuesQuery)}"),
            launchFailedText);

        SaveButton.IsVisible = reportFields.Length > 0;
        if (reportFields.Length > 0)
        {
            var options = pickerOptions ?? new FilePickerSaveOptions
            {
                Title = saveText,
                SuggestedFileName = "diagnostics.zip",
                DefaultExtension = "zip",
                FileTypeChoices = [new FilePickerFileType("ZIP archive") { Patterns = ["*.zip"] }]
            };
            SaveButton.Content = saveText;
            SaveButton.Click += async (_, _) => await SaveReportAsync(options, reportFields, savedText, saveFailedText);
        }

        CloseButton.Content = closeText;
        CloseButton.Click += (_, _) => Close();
    }

    private static Grid CreateReportRow(DiagnosticDetail field)
    {
        var label = new TextBlock
        {
            Text = field.Label,
            FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap
        };
        var value = new SelectableTextBlock { Text = field.Value, TextWrapping = TextWrapping.Wrap };
        AutomationProperties.SetLabeledBy(value, label);
        Grid.SetColumn(value, 1);

        var row = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,2*"),
            Children = { label, value }
        };
        row[!Grid.ColumnSpacingProperty] = new DynamicResourceExtension("SkySpaceMd");
        row[!MarginProperty] = new DynamicResourceExtension("SkyInsetXs");
        return row;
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

    private static async Task<ReadOnlyMemory<byte>> CreateDetailsArchiveAsync(DiagnosticDetail[] fields)
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            await using var entry = archive.CreateEntry("report.json").Open();
            await JsonSerializer.SerializeAsync(entry, fields);
        }

        return buffer.ToArray();
    }

    private async Task SaveReportAsync(FilePickerSaveOptions pickerOptions, DiagnosticDetail[] reportFields,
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

                var report = await CreateDetailsArchiveAsync(reportFields);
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
