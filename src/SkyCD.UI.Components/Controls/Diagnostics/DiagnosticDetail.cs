namespace SkyCD.UI.Controls.Diagnostics;

/// <summary>A labeled value displayed in a diagnostics report.</summary>
public sealed record DiagnosticDetail(string Label, string Value)
{
    public override string ToString() => $"{Label}: {Value}";
}
