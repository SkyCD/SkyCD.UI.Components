using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content with built-in review, export and dismissal actions.</summary>
public sealed partial class DiagnosticDialog : Window
{
    private readonly ObservableCollection<KeyValuePair<string, string>> reportFields = [];

    internal Func<Uri, Task<bool>> LaunchUriAsync { get; set; }

    public DiagnosticDialog(string title, string heading, string introduction,
        Uri? repositoryUrl = null, string? issueTitle = null, Func<string>? getIssueBody = null,
        FilePickerSaveOptions? pickerOptions = null, string reviewText = "Review report…",
        string saveText = "Save diagnostics…",
        string closeText = "Close", string launchFailedText = "Could not open the browser.",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.",
        string detailsName = "Diagnostic report")
    {
        LaunchUriAsync = uri => Launcher.LaunchUriAsync(uri);
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.ItemsSource = reportFields;
        Details.ScrollHost.Focusable = true;
        AutomationProperties.SetName(Details.ScrollHost, detailsName);

        ConfigureLink(ReviewButton, reviewText, repositoryUrl is null || getIssueBody is null
            ? null
            : () => BuildIssueUri(repositoryUrl, "/issues/new",
                $"title={Uri.EscapeDataString(issueTitle ?? heading)}&body={Uri.EscapeDataString(getIssueBody())}"),
            launchFailedText);
        var options = pickerOptions ?? new FilePickerSaveOptions
        {
            Title = saveText,
            SuggestedFileName = "diagnostics.zip",
            DefaultExtension = "zip",
            FileTypeChoices = [new FilePickerFileType("ZIP archive") { Patterns = ["*.zip"] }]
        };
        SaveButton.IsVisible = false;
        SaveButton.Content = saveText;
        SaveButton.Click += async (_, _) => await SaveReportAsync(options, savedText, saveFailedText);

        CloseButton.Content = closeText;
        CloseButton.Click += (_, _) => Close();
    }

    /// <summary>Adds a label and value to the displayed report and ZIP export.</summary>
    public void AddReportData(string label, string value)
    {
        reportFields.Add(new KeyValuePair<string, string>(label, value));
        SaveButton.IsVisible = true;
    }

    /// <summary>Adds the exception type and, when present, the root cause type.</summary>
    public void AddReportData(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        AddReportData(label: "Error type", value: exception.GetType().Name);
        var cause = exception.GetBaseException();
        if (!ReferenceEquals(cause, exception))
        {
            AddReportData(label: "Root cause type", value: cause.GetType().Name);
        }
    }

    /// <summary>Adds labeled report rows in their original order.</summary>
    public void AddReportData(List<KeyValuePair<string, string>> data) =>
        AddReportData((IEnumerable<KeyValuePair<string, string>>)data);

    /// <summary>Adds labeled report rows in enumeration order.</summary>
    public void AddReportData(IEnumerable<KeyValuePair<string, string>> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var field in data)
        {
            AddReportData(label: field.Key, value: field.Value);
        }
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

    private static async Task<ReadOnlyMemory<byte>> CreateDetailsArchiveAsync(KeyValuePair<string, string>[] fields)
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            await using var entry = archive.CreateEntry("report.json").Open();
            await JsonSerializer.SerializeAsync(entry, fields.Select(field => new { Label = field.Key, field.Value }));
        }

        return buffer.ToArray();
    }

    private async Task SaveReportAsync(FilePickerSaveOptions pickerOptions,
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

                var report = await CreateDetailsArchiveAsync(reportFields.ToArray());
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
