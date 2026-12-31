using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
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
    public async Task DiagnosticDialogProvidesButtonsForConfiguredCommandsAndClosesOnEscape()
    {
        var details = new DiagnosticDetailsView("Report", [new("Application", "Example")]);
        var command = new RecordingCommand();
        var dialog = new DiagnosticDialog("System error", "Could not continue", "Review the report.", details,
            new DiagnosticDialogActions(Review: new("Open report", command), CloseText: "Dismiss"));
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
            Assert.Equal(new[] { "Open report", "Dismiss" }, actions.Select(button => button.Content));
            Assert.All(actions, button => Assert.Contains("text-action", button.Classes));
            Assert.Null(command.ExecutedWith);
            var peer = ControlAutomationPeer.CreatePeerForElement(actions[0]);
            Assert.IsAssignableFrom<IInvokeProvider>(peer.GetProvider<IInvokeProvider>()).Invoke();
            Dispatcher.UIThread.RunJobs();
            Assert.Same(dialog, command.ExecutedWith);
            command.Disable();
            Assert.False(actions[0].IsEffectivelyEnabled);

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
    public void EmbeddedDetailsCanSelectRows()
    {
        var details = new DiagnosticDetailsView("Issues", [new("Warning", "Skipped item"), new("Error", "Read failed")],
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

    private sealed class RecordingCommand : ICommand
    {
        private bool enabled = true;

        public event EventHandler? CanExecuteChanged;
        public object? ExecutedWith { get; private set; }

        public bool CanExecute(object? parameter) => enabled;

        public void Execute(object? parameter) => ExecutedWith = parameter;

        public void Disable()
        {
            enabled = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
