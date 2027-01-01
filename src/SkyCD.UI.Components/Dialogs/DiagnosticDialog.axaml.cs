using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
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

    private readonly string errorTypeLabel;
    private readonly string rootCauseTypeLabel;
    private readonly string errorCodeLabel;
    private readonly string stackFramesLabel;
    private readonly string rootCauseCodeLabel;
    private readonly string rootCauseStackFramesLabel;

    /// <summary>Raised after building the default issue title and body, before opening the form.</summary>
    public event EventHandler<ConfigureIssueEventArgs>? ConfigureIssue;

    /// <summary>Raised before opening the issue form with the platform launcher.</summary>
    public event EventHandler<LaunchUriRequestedEventArgs>? LaunchUriRequested;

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

    /// <summary>Adds a label and value to the displayed report and ZIP export.</summary>
    public void AddReportData(string label, string value)
    {
        reportFields.Add(new KeyValuePair<string, string>(label, value));
        SaveButton.IsVisible = true;
    }

    /// <summary>Adds the type, HRESULT, and managed stack frame names for the exception and its root cause.</summary>
    public void AddReportData(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        AddExceptionFields(exception, errorTypeLabel, errorCodeLabel, stackFramesLabel);
        var cause = exception.GetBaseException();
        if (!ReferenceEquals(cause, exception))
        {
            AddExceptionFields(cause, rootCauseTypeLabel, rootCauseCodeLabel, rootCauseStackFramesLabel);
        }
    }

    private void AddExceptionFields(Exception exception, string typeLabel, string codeLabel, string framesLabel)
    {
        AddReportData(label: typeLabel, value: exception.GetType().Name);
        AddReportData(label: codeLabel, value: $"0x{exception.HResult:X8}");

        var frames = new StackTrace(exception, fNeedFileInfo: false).GetFrames()
            .Select(frame => frame.GetMethod())
            .OfType<MethodBase>()
            .Take(12)
            .Select(method => method.DeclaringType is { } type ? $"{type.FullName}.{method.Name}" : method.Name);
        var stack = string.Join(Environment.NewLine, frames);
        if (stack.Length > 0)
        {
            AddReportData(label: framesLabel, value: stack);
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
