using Avalonia.Controls;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content and actions in the shared SkyCD dialog layout.</summary>
public sealed partial class DiagnosticDialog : Window
{
    public DiagnosticDialog(string title, string heading, string introduction, Control details, params Button[] actions)
    {
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.Content = details;
        foreach (var action in actions)
        {
            action.Classes.Add("text-action");
            Actions.Children.Add(action);
        }
    }

    /// <summary>Shows feedback for a host action in an accessible live region.</summary>
    public void ShowFeedback(string message) => Feedback.Text = message;
}
