using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace SkyCD.UI.Dialogs;

public sealed partial class DiagnosticDialog
{
    private readonly ObservableCollection<KeyValuePair<string, string>> reportFields = [];

    private readonly string errorTypeLabel;
    private readonly string rootCauseTypeLabel;
    private readonly string errorCodeLabel;
    private readonly string stackFramesLabel;
    private readonly string rootCauseCodeLabel;
    private readonly string rootCauseStackFramesLabel;

    /// <summary>Adds a label and value to the displayed report and ZIP export.</summary>
    public void AddReportData(string label, string value)
    {
        reportFields.Add(new KeyValuePair<string, string>(label, value));
        SaveButton.IsVisible = true;
    }

    /// <summary>Adds the type, HRESULT, and managed stack frame names for the exception and its root cause.</summary>
    public void AddReportData(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        AddExceptionFields(exception, errorTypeLabel, errorCodeLabel, stackFramesLabel);
        var cause = exception.GetBaseException();
        if (!ReferenceEquals(cause, exception))
        {
            AddExceptionFields(cause, rootCauseTypeLabel, rootCauseCodeLabel, rootCauseStackFramesLabel);
        }
    }

    /// <summary>Adds labeled report rows in their original order.</summary>
    public void AddReportData(List<KeyValuePair<string, string>> data) =>
        AddReportData((IEnumerable<KeyValuePair<string, string>>)data);

    /// <summary>Adds labeled report rows in enumeration order.</summary>
    public void AddReportData(IEnumerable<KeyValuePair<string, string>> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var field in data)
        {
            AddReportData(label: field.Key, value: field.Value);
        }
    }

    private void AddExceptionFields(Exception exception, string typeLabel, string codeLabel, string framesLabel)
    {
        AddReportData(label: typeLabel, value: exception.GetType().Name);
        AddReportData(label: codeLabel, value: $"0x{exception.HResult:X8}");

        var frames = new StackTrace(exception, fNeedFileInfo: false).GetFrames()
            .Select(frame => frame.GetMethod())
            .OfType<MethodBase>()
            .Take(12)
            .Select(method => method.DeclaringType is { } type ? $"{type.FullName}.{method.Name}" : method.Name);
        var stack = string.Join(Environment.NewLine, frames);
        if (stack.Length > 0)
        {
            AddReportData(label: framesLabel, value: stack);
        }
    }
}
