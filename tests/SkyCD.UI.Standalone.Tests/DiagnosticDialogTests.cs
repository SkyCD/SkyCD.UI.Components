using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkyCD.UI.Controls.Progress;
using SkyCD.UI.Dialogs;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class DiagnosticDialogTests
{
    [AvaloniaFact]
    public async Task DiagnosticDialogUsesTheConfiguredRepositoryForItsBuiltInActions()
    {
        var opened = new List<Uri>();
        var reportBody = "Initial report";
        var dialog = new DiagnosticDialog(
            title: "System error",
            heading: "Could not continue",
            introduction: "Review the report.",
            repositoryUrl: new Uri("https://github.example/org/product/"),
            issueTitle: "Error & warning",
            reviewText: "Open report",
            closeText: "Dismiss");
        dialog.ConfigureIssue += (_, issue) => issue.Body = reportBody;
        dialog.LaunchUriRequested += (_, launch) =>
        {
            opened.Add(launch.Uri);
            launch.Handled = true;
        };
        dialog.AddReportData(label: "Application", value: "Example");
        var owner = new Window();
        owner.Show();
        try
        {
            var result = dialog.ShowDialog(owner);
            Dispatcher.UIThread.RunJobs();
            var value = Assert.Single(dialog.GetVisualDescendants().OfType<SelectableTextBlock>());
            Assert.Equal("Example", value.Text);
            Assert.Equal("Application", Assert.IsType<TextBlock>(AutomationProperties.GetLabeledBy(value)).Text);
            var actions = dialog.FindControl<WrapPanel>("Actions")!.Children.OfType<Button>()
                .Where(button => button.IsEffectivelyVisible).ToArray();
            Assert.Equal(new[] { "Open report", "Save diagnostics…", "Dismiss" }, actions.Select(button => button.Content));
            Assert.All(actions, button => Assert.Contains("text-action", button.Classes));
            Assert.Empty(opened);

            reportBody = "Reviewed report\nFollow fixes: yes";
            Invoke(actions[0]);
            Assert.Equal("https://github.example/org/product/issues/new?title=Error%20%26%20warning" +
                "&body=Reviewed%20report%0AFollow%20fixes%3A%20yes", Assert.Single(opened).AbsoluteUri);

            dialog.ShowFeedback("Report saved.");
            var feedback = dialog.FindControl<TextBlock>("Feedback")!;
            Assert.Equal("Report saved.", feedback.Text);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(feedback));

            dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            Dispatcher.UIThread.RunJobs();
            Assert.True(result.IsCompleted);
            await result;
        }
        finally
        {
            dialog.Close();
            owner.Close();
        }
    }

    [AvaloniaFact]
    public void ReportDataOverloadsAppendRowsToAnOpenDialog()
    {
        var dialog = new DiagnosticDialog(title: "Test", heading: "Operation failed", introduction: "Details",
            errorTypeLabel: "Klaidos tipas", rootCauseTypeLabel: "Pirminės klaidos tipas",
            errorCodeLabel: "Klaidos kodas", stackFramesLabel: "Rietuvės kadrai");
        dialog.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var save = dialog.FindControl<Button>("SaveButton")!;
            Assert.False(save.IsEffectivelyVisible);

            dialog.AddReportData(label: "Application", value: "Example");
            dialog.AddReportData(Record.Exception(ThrowReportException)!);
            dialog.AddReportData(new List<KeyValuePair<string, string>> { new("Operation", "Import") });
            dialog.AddReportData(Enumerable.Repeat(new KeyValuePair<string, string>("Version", "1.0"), 1));
            Dispatcher.UIThread.RunJobs();

            Assert.True(save.IsEffectivelyVisible);
            var labels = dialog.GetVisualDescendants().OfType<SelectableTextBlock>()
                .Select(block => Assert.IsType<TextBlock>(AutomationProperties.GetLabeledBy(block)).Text);
            Assert.Contains("Klaidos tipas", labels);
            Assert.Contains("Pirminės klaidos tipas", labels);
            Assert.Contains("Klaidos kodas", labels);
            Assert.Contains("Rietuvės kadrai", labels);
            var values = dialog.GetVisualDescendants().OfType<SelectableTextBlock>().Select(block => block.Text).ToArray();
            Assert.Equal(new[] { "Example", "InvalidOperationException", "0x80131509" }, values.Take(3));
            Assert.Contains(nameof(ThrowReportException), values[3]);
            Assert.Equal(new[] { "ArgumentException", "0x80070057", "Import", "1.0" }, values.Skip(4));
            Assert.DoesNotContain(values, value => value?.Contains("Private", StringComparison.Ordinal) == true);
        }
        finally
        {
            dialog.Close();
        }
    }

    [AvaloniaFact]
    public void DialogShowsTheFirstReportFieldWhenTheReportOverflows()
    {
        var dialog = new DiagnosticDialog(
            title: "Test", heading: "Operation failed", introduction: "Details");
        dialog.AddReportData(Enumerable.Range(1, 100).Select(index =>
            new KeyValuePair<string, string>($"Field {index}", "Value")));
        dialog.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var viewer = Assert.Single(dialog.GetVisualDescendants().OfType<OperationLogViewer>());
            Assert.False(viewer.AutoScrollToEnd);
            Assert.True(viewer.ScrollHost.Extent.Height > viewer.ScrollHost.Viewport.Height);
            Assert.Equal(0, viewer.ScrollHost.Offset.Y);
        }
        finally
        {
            dialog.Close();
        }
    }

    [AvaloniaFact]
    public void ParameterlessGlobalHandlerShowsOnlyRedactedDetailsForUnhandledExceptions()
    {
        var owner = new Window();
        owner.Show();
        using var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling();
        try
        {
            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    throw new InvalidOperationException("Caught by the app");
                }
                catch (InvalidOperationException)
                {
                }
            });
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(owner.OwnedWindows);

            Dispatcher.UIThread.Post(() => throw new InvalidOperationException("Private detail"));
            Dispatcher.UIThread.RunJobs();
            var dialog = Assert.IsType<DiagnosticDialog>(Assert.Single(owner.OwnedWindows));
            var text = dialog.GetVisualDescendants().OfType<TextBlock>().Select(block => block.Text).ToArray();
            Assert.Contains("Error type", text);
            Assert.Contains("InvalidOperationException", text);
            Assert.DoesNotContain(text, value => value?.Contains("Private detail", StringComparison.Ordinal) == true);
            dialog.Close();
        }
        finally
        {
            owner.Close();
        }
    }

    [AvaloniaFact]
    public void GlobalHandlerUsesNamedDialogSettingsAndCanBeDisposed()
    {
        var owner = new Window();
        owner.Show();
        using var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling(
            title: "Programos klaida",
            heading: "Įvyko klaida",
            introduction: "Peržiūrėkite ataskaitą.",
            errorTypeLabel: "Klaidos tipas",
            detailsName: "Ataskaita",
            repositoryUrl: new Uri("https://github.example/org/product"),
            issueTitle: "Programos klaida",
            reviewText: "Atverti formą",
            saveText: "Išsaugoti ZIP",
            closeText: "Uždaryti");
        var failure = new InvalidOperationException("Private detail");
        try
        {
            Dispatcher.UIThread.Post(() => throw failure);
            Dispatcher.UIThread.RunJobs();
            var dialog = Assert.IsType<DiagnosticDialog>(Assert.Single(owner.OwnedWindows));
            Assert.Equal("Programos klaida", dialog.Title);
            var view = Assert.Single(dialog.GetVisualDescendants().OfType<OperationLogViewer>());
            var scroll = Assert.Single(view.GetVisualDescendants().OfType<ScrollViewer>());
            Assert.Equal("Ataskaita", AutomationProperties.GetName(scroll));
            var text = view.GetVisualDescendants().OfType<TextBlock>().Select(block => block.Text).ToArray();
            Assert.Contains("Klaidos tipas", text);
            var actions = dialog.FindControl<WrapPanel>("Actions")!.Children.OfType<Button>()
                .Where(button => button.IsEffectivelyVisible).ToArray();
            Assert.Equal(new[] { "Atverti formą", "Išsaugoti ZIP", "Uždaryti" },
                actions.Select(button => button.Content));

            Uri? opened = null;
            dialog.LaunchUriRequested += (_, launch) =>
            {
                opened = launch.Uri;
                launch.Handled = true;
            };
            Invoke(actions[0]);
            Assert.Equal("https://github.example/org/product/issues/new", opened?.GetLeftPart(UriPartial.Path));
            var query = Uri.UnescapeDataString(opened!.Query);
            Assert.Contains("title=Programos klaida", query);
            Assert.Contains("body=Klaidos tipas: InvalidOperationException", query);
            Assert.Contains("HRESULT: 0x80131509", query);
            Assert.Contains("Stack frames:", query);
            Assert.DoesNotContain("Private detail", query);
            dialog.Close();

            registration.Dispose();
            Dispatcher.UIThread.Post(() => throw failure);
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(() => Dispatcher.UIThread.RunJobs()));
        }
        finally
        {
            owner.Close();
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowReportException() =>
        throw new InvalidOperationException("Private detail", new ArgumentException("Private cause"));

    private static void Invoke(Button button)
    {
        var peer = ControlAutomationPeer.CreatePeerForElement(button);
        Assert.IsAssignableFrom<IInvokeProvider>(peer.GetProvider<IInvokeProvider>()).Invoke();
        Dispatcher.UIThread.RunJobs();
    }
}
