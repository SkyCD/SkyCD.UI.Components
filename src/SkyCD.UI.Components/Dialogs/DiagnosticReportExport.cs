using System;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace SkyCD.UI.Dialogs;

/// <summary>Supplies the file picker options and report bytes for the built-in Save action.</summary>
public sealed record DiagnosticReportExport(
    FilePickerSaveOptions PickerOptions,
    Func<Task<ReadOnlyMemory<byte>>> GetReportAsync,
    string Text = "Save diagnostics…",
    string SavedText = "Diagnostics saved.",
    string FailedText = "Could not save diagnostics.");
