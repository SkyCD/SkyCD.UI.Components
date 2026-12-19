using System;

namespace SkyCD.UI.Controls.Grids;

/// <summary>A requested move; TargetIndex is the final index after removing the source row.</summary>
public sealed class RowReorderRequestedEventArgs(int sourceIndex, int targetIndex) : EventArgs
{
    public int SourceIndex { get; } = sourceIndex;
    public int TargetIndex { get; } = targetIndex;
}
