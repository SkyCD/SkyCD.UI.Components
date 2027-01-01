using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;

namespace SkyCD.UI.Dialogs;

public sealed partial class DiagnosticDialog
{
    /// <summary>Shows a redacted error dialog for unhandled UI dispatcher exceptions.</summary>
    /// <returns>A registration that removes the handler when disposed.</returns>
    public static IDisposable EnableGlobalUIExceptionsHandling() =>
        EnableGlobalUIExceptionsHandling(createDialog: exception => new DiagnosticDialog(
            title: "Application error",
            heading: "An unexpected error occurred.",
            introduction: "The application encountered an error while processing a UI action.",
            details: new TextBlock { Text = $"Error type: {exception.GetType().Name}" }));

    /// <summary>Shows diagnostics for recoverable exceptions that reach the UI dispatcher.</summary>
    /// <param name="createDialog">
    /// Return a fresh dialog when the application can safely continue after the exception.
    /// Return null to leave the exception unhandled.
    /// </param>
    /// <returns>A registration that removes the handler when disposed.</returns>
    public static IDisposable EnableGlobalUIExceptionsHandling(Func<Exception, DiagnosticDialog?> createDialog)
    {
        ArgumentNullException.ThrowIfNull(createDialog);
        Dispatcher.UIThread.VerifyAccess();
        ApplicationModalWindow.Initialize();
        return new GlobalExceptionRegistration(createDialog);
    }

    private sealed class GlobalExceptionRegistration : IDisposable
    {
        private readonly Func<Exception, DiagnosticDialog?> createDialog;
        private bool showing;

        public GlobalExceptionRegistration(Func<Exception, DiagnosticDialog?> createDialog)
        {
            this.createDialog = createDialog;
            Dispatcher.UIThread.UnhandledException += OnUnhandledException;
        }

        public void Dispose() => Dispatcher.UIThread.UnhandledException -= OnUnhandledException;

        private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs args)
        {
            if (args.Handled || showing || ApplicationModalWindow.FindOwner() is not { IsVisible: true } owner)
            {
                return;
            }

            showing = true;
            try
            {
                if (createDialog(args.Exception) is { } dialog)
                {
                    Dispatcher.UIThread.Post(() => _ = ShowAsync(dialog, owner));
                    args.Handled = true;
                    return;
                }
            }
            catch (Exception exception)
            {
                Trace.TraceError("Could not prepare the UI exception dialog: {0}", exception.GetType().Name);
            }

            showing = false;
        }

        private async Task ShowAsync(DiagnosticDialog dialog, Window owner)
        {
            try
            {
                if (owner.IsVisible)
                {
                    await dialog.ShowDialog(owner);
                }
            }
            catch (Exception exception)
            {
                Trace.TraceError("Could not show the UI exception dialog: {0}", exception.GetType().Name);
            }
            finally
            {
                showing = false;
            }
        }
    }
}
