using System.Windows.Input;

namespace SkyCD.UI.Dialogs;

/// <summary>Supplies a label and command for a built-in diagnostic action.</summary>
/// <param name="Text">The button label.</param>
/// <param name="Command">The command receives the diagnostic dialog as its parameter.</param>
public sealed record DiagnosticDialogAction(string Text, ICommand Command);
