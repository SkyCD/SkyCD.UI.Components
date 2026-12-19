using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkyCD.UI.Controls.Grids;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class SkyGridRowReorderingTests
{
    [AvaloniaTheory]
    [InlineData(0, 2, true, 2)]
    [InlineData(2, 0, false, 0)]
    [InlineData(0, 2, false, 1)]
    [InlineData(1, 1, true, -1)]
    public void DropRequestsFinalIndexWithoutMutating(int source, int target, bool after, int expected)
    {
        var (window, grid) = ShowGrid();
        try
        {
            RowReorderRequestedEventArgs? request = null;
            grid.RowReorderRequested += (_, e) => request = e;
            var start = RowPoint(window, grid, source, false);
            var end = RowPoint(window, grid, target, after);
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(new Point(start.X + 5, start.Y), RawInputModifiers.LeftMouseButton);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            Assert.Null(request);
            Assert.Contains(window.GetVisualDescendants().OfType<Canvas>(), c => !c.IsHitTestVisible);
            window.MouseUp(end, MouseButton.Left);
            if (expected < 0)
            {
                Assert.Null(request);
            }
            else
            {
                Assert.NotNull(request);
                Assert.Equal(source, request.SourceIndex);
                Assert.Equal(expected, request.TargetIndex);
            }

            Assert.Equal(new[] { "One", "Two", "Three" }, grid.ItemsSource!.Cast<string>());
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData("disabled")]
    [InlineData("disable-during")]
    [InlineData("escape")]
    [InlineData("outside")]
    [InlineData("detach")]
    [InlineData("capture")]
    [InlineData("click")]
    public void CancelledGesturesDoNotRequestMove(string mode)
    {
        var (window, grid) = ShowGrid();
        try
        {
            var requests = 0;
            grid.RowReorderRequested += (_, _) => requests++;
            if (mode == "disabled")
            {
                grid.CanReorderRows = false;
            }

            var start = RowPoint(window, grid, 0, false);
            var end = RowPoint(window, grid, 2, true);
            window.MouseDown(start, MouseButton.Left);
            if (mode != "click")
            {
                window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            }

            switch (mode)
            {
                case "disable-during": grid.CanReorderRows = false; break;
                case "escape": window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null); break;
                case "outside": end = new Point(-10, -10); break;
                case "detach": window.Content = null; break;
                case "capture":
                    grid.RaiseEvent(new PointerCaptureLostEventArgs(grid, new Pointer(1, PointerType.Mouse, true)));
                    break;
                case "click": end = start; break;
            }

            window.MouseUp(end, MouseButton.Left);
            Assert.Equal(0, requests);
            Assert.DoesNotContain(window.GetVisualDescendants().OfType<Canvas>(), c => !c.IsHitTestVisible);
            if (mode is "click" or "disabled")
            {
                Assert.Equal(0, grid.SelectedIndex);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void InteractiveCellsDoNotStartReordering(bool editor)
    {
        var (window, grid) = ShowGrid(editor ? new FuncDataTemplate<string>((s, _) => new TextBox { Text = s }) :
            new FuncDataTemplate<string>((s, _) => new Button { Content = s }));
        try
        {
            var requests = 0;
            grid.RowReorderRequested += (_, _) => requests++;
            var start = RowPoint(window, grid, 0, false);
            var end = RowPoint(window, grid, 2, true);
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left);
            Assert.Equal(0, requests);
            Assert.DoesNotContain(window.GetVisualDescendants().OfType<Canvas>(), c => !c.IsHitTestVisible);
        }
        finally
        {
            window.Close();
        }
    }

    private static (Window Window, SkyGrid Grid) ShowGrid(IDataTemplate? template = null)
    {
        Assert.False(new SkyGrid().CanReorderRows);
        var grid = new SkyGrid
        {
            CanReorderRows = true,
            ItemsSource = new[] { "One", "Two", "Three" },
            ItemTemplate = template ?? new FuncDataTemplate<string>((s, _) => new TextBlock { Text = s })
        };
        var window = new Window { Width = 400, Height = 300, Content = grid };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (window, grid);
    }

    private static Point RowPoint(Window window, SkyGrid grid, int index, bool after)
    {
        var row = (ListBoxItem)grid.ContainerFromIndex(index)!;
        return row.TranslatePoint(new Point(row.Bounds.Width / 2, row.Bounds.Height * (after ? 0.75 : 0.25)), window)!.Value;
    }
}
