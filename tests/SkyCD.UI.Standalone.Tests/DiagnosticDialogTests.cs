using System;
using System.Collections.Generic;
using System.Linq;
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
using SkyCD.UI.Controls.Diagnostics;
using SkyCD.UI.Dialogs;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class DiagnosticDialogTests
{
    [AvaloniaFact]
    public async Task DiagnosticDialogUsesTheConfiguredRepositoryForItsBuiltInActions()
    {
        var details = new DiagnosticDetailsView(
            name: "Report",
            details: [new(Label: "Application", Value: "Example")]);
        var opened = new List<Uri>();
        var reportBody = "Initial report";
        var dialog = new DiagnosticDialog(
            title: "System error",
            heading: "Could not continue",
            introduction: "Review the report.",
            details: details,
            repositoryUrl: new Uri("https://github.example/org/product/"),
            issueTitle: "Error & warning",
            getIssueBody: () => reportBody,
            relatedIssuesQuery: "label:diagnostics #42",
            reviewText: "Open report",
            findRelatedText: "Find reports",
            closeText: "Dismiss")
        {
            LaunchUriAsync = uri =>
            {
                opened.Add(uri);
                return Task.FromResult(true);
            }
        };
        var owner = new Window();
        owner.Show();
        try
        {
            var result = dialog.ShowDialog(owner);
            Dispatcher.UIThread.RunJobs();
            var value = Assert.Single(details.GetVisualDescendants().OfType<SelectableTextBlock>());
            Assert.Equal("Example", value.Text);
            Assert.Equal("Application", Assert.IsType<TextBlock>(AutomationProperties.GetLabeledBy(value)).Text);
            var actions = dialog.FindControl<WrapPanel>("Actions")!.Children.OfType<Button>()
                .Where(button => button.IsEffectivelyVisible).ToArray();
            Assert.Equal(new[] { "Open report", "Find reports", "Dismiss" }, actions.Select(button => button.Content));
            Assert.All(actions, button => Assert.Contains("text-action", button.Classes));
            Assert.Empty(opened);

            reportBody = "Reviewed report\nFollow fixes: yes";
            Invoke(actions[0]);
            Assert.Equal("https://github.example/org/product/issues/new?title=Error%20%26%20warning" +
                "&body=Reviewed%20report%0AFollow%20fixes%3A%20yes", Assert.Single(opened).AbsoluteUri);

            Invoke(actions[1]);
            Assert.Equal("https://github.example/org/product/issues?q=label%3Adiagnostics%20%2342", opened[1].AbsoluteUri);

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
    public void RepositoryActionsCanBeConfiguredIndependently()
    {
        var dialog = new DiagnosticDialog(
            title: "System error",
            heading: "Could not continue",
            introduction: "Search for a related issue.",
            details: new TextBlock { Text = "Error details" },
            repositoryUrl: new Uri("https://github.example/org/product/"),
            relatedIssuesQuery: "diagnostics");
        dialog.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var actions = dialog.FindControl<WrapPanel>("Actions")!.Children.OfType<Button>()
                .Where(button => button.IsEffectivelyVisible);
            Assert.Equal(new[] { "Find related issues", "Close" }, actions.Select(button => button.Content));
        }
        finally
        {
            dialog.Close();
        }
    }

    [AvaloniaFact]
    public void EmbeddedDetailsCanSelectRows()
    {
        var details = new DiagnosticDetailsView(
            name: "Issues",
            details: [
                new(Label: "Warning", Value: "Skipped item"),
                new(Label: "Error", Value: "Read failed")
            ],
            selectRows: true);
        var window = new Window { Content = details };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var list = Assert.Single(details.GetVisualDescendants().OfType<ListBox>());
            Assert.Equal("Issues", AutomationProperties.GetName(list));
            list.SelectedItems!.Add(list.Items[0]);
            list.SelectedItems.Add(list.Items[1]);
            Assert.Equal(2, list.SelectedItems.Count);
        }
        finally
        {
            window.Close();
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
            Assert.Contains("Error type: InvalidOperationException", text);
            Assert.DoesNotContain(text, value => value?.Contains("Private detail", StringComparison.Ordinal) == true);
            dialog.Close();
        }
        finally
        {
            owner.Close();
        }
    }

    [AvaloniaFact]
    public void GlobalHandlerShowsOnlyAcceptedExceptionsAndCanBeDisposed()
    {
        var recoverable = new InvalidOperationException("Recoverable test exception");
        DiagnosticDialog? shown = null;
        var owner = new Window();
        owner.Show();
        using var registration = DiagnosticDialog.EnableGlobalUIExceptionsHandling(
            createDialog: exception => ReferenceEquals(exception, recoverable)
                ? shown = new DiagnosticDialog(
                    title: "Test", heading: "Operation failed", introduction: "Details",
                    details: new TextBlock { Text = "Redacted report" })
                : null);
        try
        {
            Dispatcher.UIThread.Post(() => throw recoverable);
            Dispatcher.UIThread.RunJobs();
            Assert.True(shown?.IsVisible);
            shown!.Close();
            Dispatcher.UIThread.RunJobs();

            var rejected = new ArgumentException("Unhandled test exception");
            Dispatcher.UIThread.Post(() => throw rejected);
            Assert.Same(rejected, Assert.Throws<ArgumentException>(() => Dispatcher.UIThread.RunJobs()));

            registration.Dispose();
            Dispatcher.UIThread.Post(() => throw recoverable);
            Assert.Same(recoverable, Assert.Throws<InvalidOperationException>(() => Dispatcher.UIThread.RunJobs()));
        }
        finally
        {
            shown?.Close();
            owner.Close();
        }
    }

    private static void Invoke(Button button)
    {
        var peer = ControlAutomationPeer.CreatePeerForElement(button);
        Assert.IsAssignableFrom<IInvokeProvider>(peer.GetProvider<IInvokeProvider>()).Invoke();
        Dispatcher.UIThread.RunJobs();
    }
}
