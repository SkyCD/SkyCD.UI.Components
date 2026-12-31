using Avalonia.Controls;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays host-provided diagnostic content and actions in the shared SkyCD dialog layout.</summary>
public sealed partial class DiagnosticDialog : Window
{
    public DiagnosticDialog(string title, string heading, string introduction, Control details,
        DiagnosticDialogActions? actions = null)
    {
        InitializeComponent();
        Title = title;
        Heading.Text = heading;
        Introduction.Text = introduction;
        Details.Content = details;
        ConfigureAction(ReviewButton, actions?.Review);
        ConfigureAction(SaveButton, actions?.Save);
        ConfigureAction(RelatedButton, actions?.FindRelated);
        CloseButton.Content = actions?.CloseText ?? "Close";
        CloseButton.Click += (_, _) => Close();
    }

    private void ConfigureAction(Button button, DiagnosticDialogAction? action)
    {
        button.IsVisible = action is not null;
        if (action is not null)
        {
            button.Content = action.Text;
            button.CommandParameter = this;
            button.Command = action.Command;
        }
    }

    /// <summary>Shows feedback for a host action in an accessible live region.</summary>
    public void ShowFeedback(string message) => Feedback.Text = message;
}
