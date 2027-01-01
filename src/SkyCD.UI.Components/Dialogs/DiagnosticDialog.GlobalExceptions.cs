using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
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
        Uri? repositoryUrl = null, string? issueTitle = null, string? relatedIssuesQuery = null,
        FilePickerSaveOptions? pickerOptions = null, string reviewText = "Review report…",
        string findRelatedText = "Find related issues", string saveText = "Save diagnostics…",
        string closeText = "Close", string launchFailedText = "Could not open the browser.",
        string savedText = "Diagnostics saved.", string saveFailedText = "Could not save diagnostics.")
    {
        Dispatcher.UIThread.VerifyAccess();
        ApplicationModalWindow.Initialize();
        return new GlobalExceptionRegistration(exception =>
        {
            var errorType = exception.GetType().Name;
            return new DiagnosticDialog(
                title: title,
                heading: heading,
                introduction: introduction,
                details: [new(Label: errorTypeLabel, Value: errorType)],
                repositoryUrl: repositoryUrl,
                issueTitle: issueTitle,
                getIssueBody: () => $"{errorTypeLabel}: {errorType}",
                relatedIssuesQuery: relatedIssuesQuery,
                pickerOptions: pickerOptions,
                reviewText: reviewText,
                findRelatedText: findRelatedText,
                saveText: saveText,
                closeText: closeText,
                launchFailedText: launchFailedText,
                savedText: savedText,
                saveFailedText: saveFailedText,
                detailsName: detailsName);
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
