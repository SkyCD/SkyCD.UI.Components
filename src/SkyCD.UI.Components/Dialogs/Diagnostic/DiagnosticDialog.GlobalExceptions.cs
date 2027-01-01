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
    public static IDisposable EnableGlobalUIExceptionsHandling(
        string title = "Application error",
        string heading = "An unexpected error occurred.",
        string introduction = "The application encountered an error while processing a UI action.",
        string errorTypeLabel = "Error type",
        string detailsName = "Diagnostic report",
        Uri? repositoryUrl = null, string? issueTitle = null,
        string reviewText = "Review report…",
        string saveText = "Save diagnostics…",
        string closeText = "Close",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.",
        string zipFileTypeText = "ZIP archive", string rootCauseTypeLabel = "Root cause type",
        string errorCodeLabel = "HRESULT", string stackFramesLabel = "Stack frames",
        string rootCauseCodeLabel = "Root cause HRESULT", string rootCauseStackFramesLabel = "Root cause stack frames")
    {
        Dispatcher.UIThread.VerifyAccess();
        ApplicationModalWindow.Initialize();
        return new GlobalExceptionRegistration(exception =>
        {
            var dialog = new DiagnosticDialog(
                title: title,
                heading: heading,
                introduction: introduction,
                repositoryUrl: repositoryUrl,
                issueTitle: issueTitle,
                reviewText: reviewText,
                saveText: saveText,
                closeText: closeText,
                savedText: savedText,
                saveFailedText: saveFailedText,
                detailsName: detailsName,
                errorTypeLabel: errorTypeLabel,
                rootCauseTypeLabel: rootCauseTypeLabel,
                zipFileTypeText: zipFileTypeText,
                errorCodeLabel: errorCodeLabel,
                stackFramesLabel: stackFramesLabel,
                rootCauseCodeLabel: rootCauseCodeLabel,
                rootCauseStackFramesLabel: rootCauseStackFramesLabel);
            dialog.AddReportData(exception);
            return dialog;
        });
    }

    private sealed class GlobalExceptionRegistration : IDisposable
    {
        private readonly Func<Exception, DiagnosticDialog> createDialog;
        private bool showing;

        public GlobalExceptionRegistration(Func<Exception, DiagnosticDialog> createDialog)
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
                var dialog = createDialog(args.Exception);
                Dispatcher.UIThread.Post(() => _ = ShowAsync(dialog, owner));
                args.Handled = true;
                return;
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
