using System.Linq;
using System.Threading.Tasks;
using Avalonia.Automation;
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
    public async Task DiagnosticDialogHostsCopyableFieldsAndCallerActions()
    {
        var details = new DiagnosticDetailsView("Report", [new("Application", "Example")]);
        var close = new Button { Content = "Close", IsCancel = true };
        var dialog = new DiagnosticDialog("System error", "Could not continue", "Review the report.", details, close);
        close.Click += (_, _) => dialog.Close();
        var owner = new Window();
        owner.Show();
        try
        {
            var result = dialog.ShowDialog(owner);
            Dispatcher.UIThread.RunJobs();
            var value = Assert.Single(details.GetVisualDescendants().OfType<SelectableTextBlock>());
            Assert.Equal("Example", value.Text);
            Assert.Equal("Application", Assert.IsType<TextBlock>(AutomationProperties.GetLabeledBy(value)).Text);
            Assert.Contains("text-action", close.Classes);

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
}
