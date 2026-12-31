using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkyCD.UI.Components.VirtualFileDragDrop;
using SkyCD.UI.Components.VirtualFileDragDrop.Events;
using SkyCD.UI.Controls.Lists;

namespace SkyCD.UI.Controls.Grids;

/// <summary>
/// A compact, selectable table with a fixed header and virtualized rows. Optional attributes turn it into a
/// details list (type-ahead selection, events) or an editable key/value property table.
/// </summary>
public partial class SkyGrid : ListBox
{
    private const string ValueCellClass = "value-cell";
    private const double DefaultPropertyColumnWidth = 183;

    private readonly SelectionSyncGuard selectionSync = new();
    private readonly AvaloniaList<PropertiesRow> propertiesRows = [];
    private ScrollViewer? rowsScrollViewer;
    private ScrollViewer? headerScrollViewer;
    private Border? headerSpacer;
    private ContentPresenter? headerContent;
    private Control? autoPropertyHeader;
    private IDataTemplate? autoPropertyTemplate;
    private bool ownsItemsSource;
    private bool pointerPressed;
    private bool suppressEditOnFocus;
    private string typeToSelectBuffer = string.Empty;
    private DateTime lastTypeToSelectTime = DateTime.MinValue;

    public static readonly StyledProperty<Control?> HeaderProperty =
        AvaloniaProperty.Register<SkyGrid, Control?>(nameof(Header));

    public static readonly StyledProperty<IList?> SelectedItemsSourceProperty =
        AvaloniaProperty.Register<SkyGrid, IList?>(nameof(SelectedItemsSource),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> TypeToSelectProperty =
        AvaloniaProperty.Register<SkyGrid, bool>(nameof(TypeToSelect));

    public static readonly StyledProperty<bool> RowIsTabStopProperty =
        AvaloniaProperty.Register<SkyGrid, bool>(nameof(RowIsTabStop), true);

    public static readonly StyledProperty<IReadOnlyDictionary<string, object?>?> PropertiesDataProperty =
        AvaloniaProperty.Register<SkyGrid, IReadOnlyDictionary<string, object?>?>(nameof(PropertiesData));

    public static readonly StyledProperty<string?> PropertyHeaderProperty =
        AvaloniaProperty.Register<SkyGrid, string?>(nameof(PropertyHeader));

    public static readonly StyledProperty<string?> ValueHeaderProperty =
        AvaloniaProperty.Register<SkyGrid, string?>(nameof(ValueHeader));

    public static readonly StyledProperty<IDataTemplate?> PropertyCellTemplateProperty =
        AvaloniaProperty.Register<SkyGrid, IDataTemplate?>(nameof(PropertyCellTemplate));

    public static readonly StyledProperty<IDataTemplate?> ValueCellTemplateProperty =
        AvaloniaProperty.Register<SkyGrid, IDataTemplate?>(nameof(ValueCellTemplate));

    public static readonly StyledProperty<bool> EditValueInPlaceProperty =
        AvaloniaProperty.Register<SkyGrid, bool>(nameof(EditValueInPlace));

    /// <summary>
    /// Key of the single description row in <see cref="PropertiesData"/>; null when this grid has none. The
    /// dialog sets its localized header, so the richer value surface follows the active language.
    /// </summary>
    public static readonly StyledProperty<string?> DescriptionRowHeaderProperty =
        AvaloniaProperty.Register<SkyGrid, string?>(nameof(DescriptionRowHeader));

    private readonly ItemFileDragSource<object> fileDragSource;

    /// <summary>Subscribing enables virtual-file drag requests for the pressed row when row reordering is disabled.</summary>
    public event EventHandler<VirtualFileDragRequestedEventArgs<object>> VirtualFileDragRequested
    {
        add => fileDragSource.Requested += value;
        remove => fileDragSource.Requested -= value;
    }

    public SkyGrid()
    {
        fileDragSource = new(this, () => this);
        AvaloniaXamlLoader.Load(this);
        AddHandler(GotFocusEvent, OnGridGotFocus, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(KeyDownEvent, OnGridKeyDown, RoutingStrategies.Bubble);
        AddHandler(TextInputEvent, OnGridTextInput, RoutingStrategies.Bubble);
        AddHandler(PointerPressedEvent, OnGridPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, OnGridPointerReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, OnGridPointerReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        SelectionChanged += (_, _) =>
        {
            selectionSync.TryRun(PublishSelection);
            RowSelectionChanged?.Invoke(this, EventArgs.Empty);
        };
        InitializeRowReordering();
        UpdateRowClasses();
    }

    protected override Type StyleKeyOverride => typeof(ListBox);

    /// <summary>Raised when a row asks to edit its value cell; the host owns the editor lifecycle.</summary>
    public event EventHandler<PropertiesValueEditRequestedEventArgs>? ValueCellEditRequested;

    /// <summary>Raised after the grid selection changes, so the host can commit an editor left behind.</summary>
    public event EventHandler? RowSelectionChanged;

    public Control? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Two-way mirror of the selected rows, for hosts that bind a multiple selection.</summary>
    public IList? SelectedItemsSource
    {
        get => GetValue(SelectedItemsSourceProperty);
        set => SetValue(SelectedItemsSourceProperty, value);
    }

    /// <summary>Selects the row whose item <c>Name</c> starts with the typed text, like a details list.</summary>
    public bool TypeToSelect
    {
        get => GetValue(TypeToSelectProperty);
        set => SetValue(TypeToSelectProperty, value);
    }

    /// <summary>Whether rows participate in tab navigation. Default is <c>true</c>.</summary>
    public bool RowIsTabStop
    {
        get => GetValue(RowIsTabStopProperty);
        set => SetValue(RowIsTabStopProperty, value);
    }

    public IReadOnlyDictionary<string, object?>? PropertiesData
    {
        get => GetValue(PropertiesDataProperty);
        set => SetValue(PropertiesDataProperty, value);
    }

    public string? PropertyHeader
    {
        get => GetValue(PropertyHeaderProperty);
        set => SetValue(PropertyHeaderProperty, value);
    }

    public string? ValueHeader
    {
        get => GetValue(ValueHeaderProperty);
        set => SetValue(ValueHeaderProperty, value);
    }

    public IDataTemplate? PropertyCellTemplate
    {
        get => GetValue(PropertyCellTemplateProperty);
        set => SetValue(PropertyCellTemplateProperty, value);
    }

    public IDataTemplate? ValueCellTemplate
    {
        get => GetValue(ValueCellTemplateProperty);
        set => SetValue(ValueCellTemplateProperty, value);
    }

    /// <summary>Lets the value cell edit in place: a click on the cell or keyboard focus on its row opens the editor.</summary>
    public bool EditValueInPlace
    {
        get => GetValue(EditValueInPlaceProperty);
        set => SetValue(EditValueInPlaceProperty, value);
    }

    public string? DescriptionRowHeader
    {
        get => GetValue(DescriptionRowHeaderProperty);
        set => SetValue(DescriptionRowHeaderProperty, value);
    }

    /// <summary>The visible in-place editor of <paramref name="item"/>, or null when its row is not realized.</summary>
    public TextBox? FindValueEditor(object item) =>
        FindRow(item)?.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(editor => editor.IsEffectivelyVisible);

    /// <summary>
    /// Selects the row of <paramref name="item"/> and gives it keyboard focus. With
    /// <paramref name="startEditing"/> the focused row opens its in-place editor.
    /// </summary>
    public void FocusRow(object item, bool startEditing = true)
    {
        ScrollIntoView(item);
        Dispatcher.UIThread.Post(() =>
        {
            if (FindRow(item) is { } row)
            {
                suppressEditOnFocus = !startEditing;
                try
                {
                    SelectedItem = item;
                    row.Focus();
                }
                finally
                {
                    suppressEditOnFocus = false;
                }
            }
        }, DispatcherPriority.Loaded);
    }

    /// <summary>
    /// Moves keyboard focus and in-place editing to the row <paramref name="direction"/> steps from
    /// <paramref name="item"/>. Returns false at the first or last row so the host can let Tab leave the grid.
    /// </summary>
    public bool MoveEdit(object item, int direction)
    {
        var items = ItemsSource?.Cast<object?>().ToList() ?? [];
        var index = items.IndexOf(item);
        var target = index < 0 ? -1 : index + direction;
        if (target < 0 || target >= items.Count || items[target] is not { } next)
        {
            return false;
        }

        FocusRow(next);
        return true;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UnhookScrollViewer();
        rowsScrollViewer = e.NameScope.Find<ScrollViewer>("PART_ScrollViewer");
        headerScrollViewer = e.NameScope.Find<ScrollViewer>("PART_HeaderScrollViewer");
        headerSpacer = e.NameScope.Find<Border>("PART_HeaderSpacer");
        headerContent = e.NameScope.Find<ContentPresenter>("PART_HeaderContent");
        if (rowsScrollViewer is not null)
        {
            rowsScrollViewer.PropertyChanged += OnRowsScrollViewerPropertyChanged;
            rowsScrollViewer.ScrollChanged += OnRowsScrollViewerScrollChanged;
        }

        UpdateHeaderLayout();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelRowReorder();
        base.OnDetachedFromVisualTree(e);
        UnhookScrollViewer();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == CanReorderRowsProperty && !CanReorderRows) || change.Property == ItemsSourceProperty)
        {
            CancelRowReorder();
        }

        if (change.Property == SelectedItemsSourceProperty)
        {
            if (SelectedItemsSource is { } list)
            {
                selectionSync.TryRun(
                    () => ListBoxSelectionSynchronization.Apply(this, null, list));
            }
        }
        else if (change.Property == PropertiesDataProperty || change.Property == DescriptionRowHeaderProperty)
        {
            RebuildPropertyRows();
        }
        else if (change.Property == HeaderProperty && change.NewValue is not null)
        {
            if (!ReferenceEquals(change.NewValue, autoPropertyHeader))
            {
                autoPropertyHeader = null;
            }
        }
        else if (change.Property == RowIsTabStopProperty || change.Property == EditValueInPlaceProperty)
        {
            UpdateRowClasses();
        }
    }

    private void UpdateRowClasses()
    {
        Classes.Set("non-tab-rows", !RowIsTabStop);
        Classes.Set("editable-rows", EditValueInPlace);
    }

    private void OnRowsScrollViewerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ScrollViewer.OffsetProperty ||
            e.Property == ScrollViewer.ExtentProperty ||
            e.Property == ScrollViewer.ViewportProperty)
        {
            UpdateHeaderLayout();
        }
    }

    private void OnRowsScrollViewerScrollChanged(object? sender, ScrollChangedEventArgs e) =>
        UpdateHeaderLayout();

    private void UpdateHeaderLayout()
    {
        if (rowsScrollViewer is null)
        {
            return;
        }

        if (headerContent is not null && rowsScrollViewer.Extent.Width > 0)
        {
            headerContent.Width = rowsScrollViewer.Extent.Width;
        }

        if (headerScrollViewer is not null && rowsScrollViewer.Extent.Width > rowsScrollViewer.Viewport.Width)
        {
            headerScrollViewer.Offset = new Vector(rowsScrollViewer.Offset.X, 0);
        }

        if (headerSpacer is not null)
        {
            var isVerticalScrollBarVisible = rowsScrollViewer.Extent.Height > rowsScrollViewer.Viewport.Height;
            var scrollBars = rowsScrollViewer.GetVisualDescendants().OfType<ScrollBar>().ToList();
            var verticalScrollBar = scrollBars.FirstOrDefault(scrollBar => scrollBar.Orientation == Orientation.Vertical);
            var scrollBarWidth = verticalScrollBar?.Bounds.Width ?? 14;
            headerSpacer.Width = isVerticalScrollBarVisible ? Math.Max(10, scrollBarWidth) : 0;
        }
    }

    private void UnhookScrollViewer()
    {
        if (rowsScrollViewer is null)
        {
            return;
        }

        rowsScrollViewer.PropertyChanged -= OnRowsScrollViewerPropertyChanged;
        rowsScrollViewer.ScrollChanged -= OnRowsScrollViewerScrollChanged;
        rowsScrollViewer = null;
        headerScrollViewer = null;
        headerSpacer = null;
        headerContent = null;
    }

    private void OnGridGotFocus(object? sender, FocusChangedEventArgs args)
    {
        if (args.NewFocusedElement is not Visual source)
        {
            return;
        }

        if ((source as ListBoxItem ?? source.FindAncestorOfType<ListBoxItem>()) is { } row)
        {
            // Focus may move directly into a cell editor that handles its own click.
            var index = IndexFromContainer(row);
            if (index >= 0)
            {
                SetCurrentValue(SelectedIndexProperty, index);
            }

            if (EditValueInPlace && !pointerPressed && !suppressEditOnFocus && row.DataContext is { } item)
            {
                RequestValueEdit(item);
            }

            return;
        }

        if (ReferenceEquals(source, this) && EditValueInPlace)
        {
            // Tabbing into the grid from outside starts at the selected row, or the first one.
            if (SelectedItem is { } selected)
            {
                FocusRow(selected);
            }
            else if (ItemsSource?.Cast<object?>().FirstOrDefault() is { } first)
            {
                FocusRow(first);
            }
        }
    }

    private void OnGridPointerReleased(object? sender, PointerReleasedEventArgs e) => pointerPressed = false;

    private void OnGridPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        pointerPressed = true;
        if (!EditValueInPlace || e.Source is not Visual source)
        {
            return;
        }

        var inValueCell = false;
        Visual? node = source;
        while (node is not null and not ListBoxItem)
        {
            // A click inside the open editor is caret placement, not a new edit request.
            if (node is TextBox)
            {
                return;
            }

            inValueCell |= node is Border border && border.Classes.Contains(ValueCellClass);
            node = node.GetVisualParent();
        }

        if (inValueCell && node is ListBoxItem { DataContext: { } item })
        {
            RequestValueEdit(item);
        }
    }

    private void OnGridKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.A && e.KeyModifiers.HasFlag(KeyModifiers.Control) &&
            SelectionMode != SelectionMode.Single && ItemsSource is IEnumerable items)
        {
            var list = items.Cast<object>().ToList();
            Selection?.SelectAll();
            selectionSync.TryRun(() =>
            {
                SelectedItem = list.LastOrDefault();
                SelectedItemsSource = list;
            });
            e.Handled = true;
        }
    }

    private void OnGridTextInput(object? sender, TextInputEventArgs e)
    {
        if (!TypeToSelect || string.IsNullOrEmpty(e.Text) || char.IsControl(e.Text[0]) || e.Source is TextBox)
        {
            return;
        }

        if (ItemsSource is null)
        {
            return;
        }

        var items = ItemsSource.Cast<object>().ToList();
        if (items.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;
        if ((now - lastTypeToSelectTime).TotalMilliseconds > 1000)
        {
            typeToSelectBuffer = string.Empty;
        }

        lastTypeToSelectTime = now;
        typeToSelectBuffer += e.Text;

        var currentIdx = SelectedIndex;
        var matchIdx = -1;

        if (typeToSelectBuffer.Length > 1 && typeToSelectBuffer.All(c => char.ToUpperInvariant(c) == char.ToUpperInvariant(typeToSelectBuffer[0])))
        {
            var queryChar = typeToSelectBuffer[0].ToString();
            for (var i = 1; i <= items.Count; i++)
            {
                var checkIdx = (currentIdx + i) % items.Count;
                var name = GetItemName(items[checkIdx]);
                if (name.StartsWith(queryChar, StringComparison.CurrentCultureIgnoreCase))
                {
                    matchIdx = checkIdx;
                    break;
                }
            }
        }
        else
        {
            for (var i = 0; i < items.Count; i++)
            {
                var name = GetItemName(items[i]);
                if (name.StartsWith(typeToSelectBuffer, StringComparison.CurrentCultureIgnoreCase))
                {
                    matchIdx = i;
                    break;
                }
            }
        }

        if (matchIdx >= 0)
        {
            var matchedItem = items[matchIdx];
            selectionSync.TryRun(() =>
            {
                SelectedIndex = matchIdx;
                SelectedItemsSource = new List<object> { matchedItem };
            });

            ScrollIntoView(matchedItem);
            e.Handled = true;
        }
    }

    private void PublishSelection()
    {
        if (SelectedItemsSource is null && SelectionMode == SelectionMode.Single)
        {
            return;
        }

        SelectedItemsSource = SelectedItems?.Cast<object>().ToList();
    }

    private static string GetItemName(object? item)
    {
        if (item is null)
        {
            return string.Empty;
        }

        var prop = item.GetType().GetProperty("Name");
        if (prop != null)
        {
            var val = prop.GetValue(item)?.ToString();
            if (!string.IsNullOrEmpty(val))
            {
                return val;
            }
        }

        return item.ToString() ?? string.Empty;
    }

    private void RequestValueEdit(object item) =>
        ValueCellEditRequested?.Invoke(this, new PropertiesValueEditRequestedEventArgs(item));

    private ListBoxItem? FindRow(object item) =>
        this.GetVisualDescendants().OfType<ListBoxItem>()
            .FirstOrDefault(row => ReferenceEquals(row.DataContext, item));

    private void RebuildPropertyRows()
    {
        propertiesRows.Clear();
        if (PropertiesData is { Count: > 0 } data)
        {
            var descriptionHeader = DescriptionRowHeader;
            foreach (var (key, value) in data)
            {
                var isDescriptionRow = descriptionHeader is not null && string.Equals(key, descriptionHeader, StringComparison.Ordinal);
                propertiesRows.Add(new PropertiesRow(key, value?.ToString() ?? string.Empty, isDescriptionRow));
            }

            ownsItemsSource = true;
            ItemsSource = propertiesRows;
            EnsurePropertySurface();
        }
        else if (ownsItemsSource)
        {
            ownsItemsSource = false;
            ItemsSource = null;
            if (ReferenceEquals(Header, autoPropertyHeader))
            {
                Header = null;
            }

            if (ReferenceEquals(ItemTemplate, autoPropertyTemplate))
            {
                ItemTemplate = null;
            }

            autoPropertyHeader = null;
            autoPropertyTemplate = null;
        }
    }

    private void EnsurePropertySurface()
    {
        if (Header is null)
        {
            autoPropertyHeader = BuildDefaultPropertyHeader();
            Header = (Control)autoPropertyHeader;
        }

        if (ItemTemplate is null)
        {
            autoPropertyTemplate = BuildDefaultPropertyItemTemplate();
            ItemTemplate = autoPropertyTemplate;
        }
    }

    private Control BuildDefaultPropertyHeader()
    {
        var grid = new Grid
        {
            UseLayoutRounding = false,
            ColumnDefinitions = BuildDefaultPropertyColumns()
        };

        grid.Children.Add(BuildDefaultHeaderCell(nameof(PropertyHeader), last: false));
        var valueCell = BuildDefaultHeaderCell(nameof(ValueHeader), last: true);
        Grid.SetColumn(valueCell, 1);
        grid.Children.Add(valueCell);
        return grid;
    }

    private Border BuildDefaultHeaderCell(string headerProperty, bool last)
    {
        var border = new Border { Classes = { "grid-cell", "heading" } };
        if (last)
        {
            border.Classes.Add("last");
        }

        var text = new TextBlock();
        text.Bind(TextBlock.TextProperty, new Binding(headerProperty) { Source = this });
        border.Child = text;
        return border;
    }

    private IDataTemplate BuildDefaultPropertyItemTemplate() =>
        new FuncDataTemplate<object?>((_, _) =>
        {
            var grid = new Grid
            {
                UseLayoutRounding = false,
                ColumnDefinitions = BuildDefaultPropertyColumns()
            };

            grid.Children.Add(BuildDefaultCell("grid-cell", nameof(PropertyCellTemplate), DefaultPropertyCellTemplate));
            var valueCell = BuildDefaultCell("grid-cell last value-cell", nameof(ValueCellTemplate), DefaultValueCellTemplate);
            Grid.SetColumn(valueCell, 1);
            grid.Children.Add(valueCell);
            return grid;
        });

    private Border BuildDefaultCell(string classes, string templateProperty, IDataTemplate fallback)
    {
        var border = new Border();
        foreach (var name in classes.Split(' '))
        {
            border.Classes.Add(name);
        }

        var presenter = new ContentPresenter();
        presenter.Bind(ContentPresenter.ContentProperty, new Binding());
        presenter.Bind(ContentPresenter.ContentTemplateProperty,
            new Binding(templateProperty) { Source = this, TargetNullValue = fallback });
        border.Child = presenter;
        return border;
    }

    private static ColumnDefinitions BuildDefaultPropertyColumns() => new()
    {
        new ColumnDefinition(new GridLength(DefaultPropertyColumnWidth)),
        new ColumnDefinition(new GridLength(1, GridUnitType.Star))
    };

    private static readonly IDataTemplate DefaultPropertyCellTemplate =
        new FuncDataTemplate<object?>((item, _) => new TextBlock
        {
            Text = (item as PropertiesRow)?.Key,
            TextWrapping = TextWrapping.Wrap
        });

    private static readonly IDataTemplate DefaultValueCellTemplate =
        new FuncDataTemplate<object?>((item, _) => new TextBlock
        {
            Text = (item as PropertiesRow)?.Value,
            TextWrapping = TextWrapping.Wrap
        });
}