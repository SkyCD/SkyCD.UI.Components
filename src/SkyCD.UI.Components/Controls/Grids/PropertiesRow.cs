namespace SkyCD.UI.Controls.Grids;

/// <summary>
/// One rendered key/value row. <paramref name="IsDescriptionRow"/> marks the entry's description so its value
/// cell can host the richer description surface while keeping the plain key/value text.
/// </summary>
public sealed record PropertiesRow(
    string Key, string Value, bool IsDescriptionRow = false, string? Hint = null, bool IsCopyable = false, bool IsIconRow = false)
{
    public bool HasHint => !string.IsNullOrEmpty(Hint);
    public bool IsTextRow => !IsDescriptionRow && !IsIconRow;
}