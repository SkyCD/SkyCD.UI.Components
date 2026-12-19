using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace SkyCD.UI.Controls.Grids;

public partial class SkyGrid
{
    public static readonly StyledProperty<bool> CanReorderRowsProperty =
        AvaloniaProperty.Register<SkyGrid, bool>(nameof(CanReorderRows));

    /// <summary>Enables mouse row reordering. The host remains responsible for moving and persisting items.</summary>
    public bool CanReorderRows
    {
        get => GetValue(CanReorderRowsProperty);
        set => SetValue(CanReorderRowsProperty, value);
    }

    /// <summary>Raised on a valid drop only; the grid never mutates its items.</summary>
    public event EventHandler<RowReorderRequestedEventArgs>? RowReorderRequested;

    private ListBoxItem? reorderRow;
    private IPointer? reorderPointer;
    private Point reorderStart;
    private bool reordering;
    private Window? reorderWindow;
    private AdornerLayer? reorderLayer;
    private Canvas? reorderOverlay;
    private Border? reorderPreview;
    private Border? reorderIndicator;

    private void InitializeRowReordering()
    {
        AddHandler(PointerPressedEvent, BeginRowReorder, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerMovedEvent, MoveRowReorder, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, CompleteRowReorder, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, _) => CancelRowReorder(), RoutingStrategies.Direct | RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape && reorderRow is not null)
            {
                CancelRowReorder();
                e.Handled = true;
            }
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    private ListBoxItem? OwnRow(Visual? visual)
    {
        var row = visual as ListBoxItem ?? visual?.FindAncestorOfType<ListBoxItem>();
        return row is not null && ReferenceEquals(row.FindAncestorOfType<SkyGrid>(), this) &&
            IndexFromContainer(row) >= 0 ? row : null;
    }

    private void BeginRowReorder(object? sender, PointerPressedEventArgs e)
    {
        if (!CanReorderRows || e.Pointer.Type != PointerType.Mouse ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || e.Source is not Visual source)
        {
            return;
        }

        var row = OwnRow(source);
        if (row is null)
        {
            return;
        }

        for (Visual? node = source; node is not null && node != row; node = node.GetVisualParent())
        {
            if (node is Button or TextBox or ComboBox or NumericUpDown or Slider)
            {
                return;
            }
        }

        CancelRowReorder();
        reorderRow = row;
        reorderPointer = e.Pointer;
        reorderStart = e.GetPosition(this);
        reorderWindow = TopLevel.GetTopLevel(this) as Window;
        if (reorderWindow is not null)
        {
            reorderWindow.Deactivated += OnReorderWindowDeactivated;
        }
    }

    private void OnReorderWindowDeactivated(object? sender, EventArgs e) => CancelRowReorder();

    private void MoveRowReorder(object? sender, PointerEventArgs e)
    {
        if (reorderRow is null || !ReferenceEquals(reorderPointer, e.Pointer))
        {
            return;
        }

        var point = e.GetPosition(this);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || OwnRow(reorderRow) is null)
        {
            CancelRowReorder();
            return;
        }

        if (!reordering)
        {
            if (Math.Abs(point.X - reorderStart.X) < 4 && Math.Abs(point.Y - reorderStart.Y) < 4)
            {
                return;
            }

            reordering = true;
            e.Pointer.Capture(this);
            CreateReorderOverlay();
        }

        UpdateReorderOverlay(point);
        e.Handled = true;
    }

    private (int Index, double Y) ReorderTarget(Point point)
    {
        if (!new Rect(Bounds.Size).Contains(point) || OwnRow(reorderRow) is null)
        {
            return (-1, 0);
        }

        // Hit testing excludes the non-interactive overlay and rejects headers, blank space and other grids.
        var row = OwnRow(this.InputHitTest(point) as Visual);
        if (row is null || row.TranslatePoint(default, this) is not { } origin)
        {
            return (-1, 0);
        }

        var after = point.Y >= origin.Y + row.Bounds.Height / 2;
        var insertion = IndexFromContainer(row) + (after ? 1 : 0);
        var source = IndexFromContainer(reorderRow!);
        return (insertion > source ? insertion - 1 : insertion, origin.Y + (after ? row.Bounds.Height : 0));
    }

    private void CompleteRowReorder(object? sender, PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(reorderPointer, e.Pointer))
        {
            return;
        }

        var source = reorderRow is null ? -1 : IndexFromContainer(reorderRow);
        var target = reordering && e.InitialPressMouseButton == MouseButton.Left
            ? ReorderTarget(e.GetPosition(this)).Index : -1;
        var wasReordering = reordering;
        CancelRowReorder();
        if (wasReordering)
        {
            e.Handled = true;
        }

        if (CanReorderRows && source >= 0 && target >= 0 && source != target)
        {
            RowReorderRequested?.Invoke(this, new RowReorderRequestedEventArgs(source, target));
        }
    }

    private void CreateReorderOverlay()
    {
        reorderLayer = AdornerLayer.GetAdornerLayer(this);
        if (reorderLayer is null || reorderRow is null)
        {
            return;
        }

        var brush = this.TryFindResource("ThemeAccentBrush", ActualThemeVariant, out var accent) && accent is IBrush value
            ? value : Brushes.Gray;
        reorderPreview = new Border
        {
            Width = reorderRow.Bounds.Width,
            Height = reorderRow.Bounds.Height,
            Opacity = 0.7,
            Background = new VisualBrush(reorderRow)
        };
        reorderIndicator = new Border { Height = 2, Width = Bounds.Width, Background = brush };
        reorderOverlay = new Canvas { IsHitTestVisible = false, Children = { reorderPreview, reorderIndicator } };
        AdornerLayer.SetAdornedElement(reorderOverlay, this);
        reorderLayer.Children.Add(reorderOverlay);
    }

    private void UpdateReorderOverlay(Point point)
    {
        if (reorderPreview is null || reorderIndicator is null)
        {
            return;
        }

        Canvas.SetLeft(reorderPreview, 0);
        Canvas.SetTop(reorderPreview, point.Y - reorderRow!.Bounds.Height / 2);
        var target = ReorderTarget(point);
        reorderIndicator.IsVisible = target.Index >= 0 && target.Index != IndexFromContainer(reorderRow!);
        Canvas.SetTop(reorderIndicator, target.Y - 1);
    }

    private void CancelRowReorder()
    {
        var pointer = reorderPointer;
        reorderPointer = null;
        reorderRow = null;
        reordering = false;
        if (reorderWindow is not null)
        {
            reorderWindow.Deactivated -= OnReorderWindowDeactivated;
            reorderWindow = null;
        }

        if (reorderOverlay is not null)
        {
            reorderLayer?.Children.Remove(reorderOverlay);
        }

        reorderLayer = null;
        reorderOverlay = null;
        reorderPreview = null;
        reorderIndicator = null;
        if (ReferenceEquals(pointer?.Captured, this))
        {
            pointer.Capture(null);
        }
    }
}
