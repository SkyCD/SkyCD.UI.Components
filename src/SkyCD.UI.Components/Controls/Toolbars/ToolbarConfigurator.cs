using System;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SkyCD.UI.Controls.Toolbars;

/// <summary>
/// Edits a toolbar layout with two lists: commands that are available and buttons that are configured.
/// Commands can be added, removed, reordered and reset through the action buttons or by drag and drop.
/// </summary>
public sealed partial class ToolbarConfigurator : UserControl
{
    public static readonly StyledProperty<string> AvailableHeaderProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(AvailableHeader), "Commands");

    public static readonly StyledProperty<string> ConfiguredHeaderProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(ConfiguredHeader), "Toolbar buttons");

    public static readonly StyledProperty<string> AddTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(AddText), "Add");

    public static readonly StyledProperty<string> RemoveTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(RemoveText), "Remove");

    public static readonly StyledProperty<string> AddSeparatorTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(AddSeparatorText), "Add separator");

    public static readonly StyledProperty<string> MoveUpTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(MoveUpText), "Move up");

    public static readonly StyledProperty<string> MoveDownTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(MoveDownText), "Move down");

    public static readonly StyledProperty<string> ResetTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(ResetText), "Reset");

    public static readonly StyledProperty<string> SeparatorTextProperty =
        AvaloniaProperty.Register<ToolbarConfigurator, string>(nameof(SeparatorText), "Separator");

    public ToolbarConfigurator()
    {
        AvailableButtons = [];
        ConfiguredButtons = [];
        InitializeComponent();
        AvailableButtons.CollectionChanged += OnAvailableButtonsChanged;
        ConfiguredButtons.CollectionChanged += OnConfiguredButtonsChanged;
        InitializeDrag();
        UpdateActions();
    }

    public AvaloniaList<ToolbarConfiguratorItem> AvailableButtons { get; }

    public AvaloniaList<ToolbarConfiguratorItem> ConfiguredButtons { get; }

    public string AvailableHeader
    {
        get => GetValue(AvailableHeaderProperty);
        set => SetValue(AvailableHeaderProperty, value);
    }

    public string ConfiguredHeader
    {
        get => GetValue(ConfiguredHeaderProperty);
        set => SetValue(ConfiguredHeaderProperty, value);
    }

    public string AddText
    {
        get => GetValue(AddTextProperty);
        set => SetValue(AddTextProperty, value);
    }

    public string RemoveText
    {
        get => GetValue(RemoveTextProperty);
        set => SetValue(RemoveTextProperty, value);
    }

    public string AddSeparatorText
    {
        get => GetValue(AddSeparatorTextProperty);
        set => SetValue(AddSeparatorTextProperty, value);
    }

    public string MoveUpText
    {
        get => GetValue(MoveUpTextProperty);
        set => SetValue(MoveUpTextProperty, value);
    }

    public string MoveDownText
    {
        get => GetValue(MoveDownTextProperty);
        set => SetValue(MoveDownTextProperty, value);
    }

    public string ResetText
    {
        get => GetValue(ResetTextProperty);
        set => SetValue(ResetTextProperty, value);
    }

    public string SeparatorText
    {
        get => GetValue(SeparatorTextProperty);
        set => SetValue(SeparatorTextProperty, value);
    }

    /// <summary>
    /// Raised when Reset is clicked. The host restores its own default layout, because defaults depend
    /// on the sections and plugins the host offers.
    /// </summary>
    public event EventHandler? ResetRequested;

    /// <summary>
    /// Raised for a valid drag-and-drop gesture before the configured list changes.
    /// Subscribers own the edit and can decline it by leaving the list unchanged.
    /// Without a subscriber, the configurator applies the drop itself.
    /// </summary>
    public event EventHandler<ToolbarDropRequestedEventArgs>? DropRequested;

    private void OnAvailableButtonsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        RefreshAvailability();
        UpdateActions();
    }

    private void OnConfiguredButtonsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        SyncConfiguredSelection(e);
        RefreshAvailability();
        UpdateActions();
    }

    private void SyncConfiguredSelection(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (ConfiguredList.SelectedItem is ToolbarConfiguratorItem selected && ConfiguredButtons.Contains(selected))
        {
            return;
        }

        if (ConfiguredButtons.Count == 0)
        {
            ConfiguredList.SelectedIndex = -1;
            return;
        }

        if (e.Action is System.Collections.Specialized.NotifyCollectionChangedAction.Add
                or System.Collections.Specialized.NotifyCollectionChangedAction.Replace
            && e.NewStartingIndex >= 0)
        {
            ConfiguredList.SelectedIndex = Math.Min(e.NewStartingIndex, ConfiguredButtons.Count - 1);
            return;
        }

        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove && e.OldStartingIndex >= 0)
        {
            ConfiguredList.SelectedIndex = Math.Min(e.OldStartingIndex, ConfiguredButtons.Count - 1);
            return;
        }

        ConfiguredList.SelectedIndex = 0;
    }

    private void RefreshAvailability()
    {
        foreach (var available in AvailableButtons)
        {
            available.IsInToolbar = !available.IsSeparator && IsConfigured(available);
        }
    }

    private bool IsConfigured(ToolbarConfiguratorItem item)
    {
        foreach (var entry in ConfiguredButtons)
        {
            if (Matches(entry, item))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Matches(ToolbarConfiguratorItem entry, ToolbarConfiguratorItem item) =>
        !entry.IsSeparator && !item.IsSeparator
        && (ReferenceEquals(entry, item)
            || (!string.IsNullOrEmpty(entry.Id)
                && string.Equals(entry.Id, item.Id, StringComparison.OrdinalIgnoreCase)));

    private void OnListSelectionChanged(object? sender, SelectionChangedEventArgs e) => UpdateActions();

    private void OnAvailableDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (e.Source is Visual source
            && source.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext is ToolbarConfiguratorItem item)
        {
            AvailableList.SelectedItem = item;
        }

        AddSelected();
    }

    private void OnAddClicked(object? sender, RoutedEventArgs e) => AddSelected();

    private void OnRemoveClicked(object? sender, RoutedEventArgs e)
    {
        if (ConfiguredList.SelectedItem is ToolbarConfiguratorItem item)
        {
            RemoveConfiguredItem(item);
        }
    }

    private void OnAddSeparatorClicked(object? sender, RoutedEventArgs e)
    {
        if (ConfiguredButtons.Count == 0)
        {
            return;
        }

        var separator = ToolbarConfiguratorItem.Separator(SeparatorText);
        ConfiguredButtons.Insert(InsertionIndex, separator);
        ConfiguredList.SelectedItem = separator;
        RefreshAvailability();
        UpdateActions();
    }

    private void OnMoveUpClicked(object? sender, RoutedEventArgs e) => MoveSelectedBy(-1);

    private void OnMoveDownClicked(object? sender, RoutedEventArgs e) => MoveSelectedBy(1);

    private void OnResetClicked(object? sender, RoutedEventArgs e)
        => ResetRequested?.Invoke(this, EventArgs.Empty);

    private void AddSelected()
    {
        if (AvailableList.SelectedItem is ToolbarConfiguratorItem item
            && (item.IsSeparator || !IsConfigured(item)))
        {
            InsertAvailableItem(item, InsertionIndex);
        }
    }

    private void InsertAvailableItem(ToolbarConfiguratorItem item, int index)
    {
        if (!item.IsSeparator && IsConfigured(item))
        {
            return;
        }

        index = Math.Clamp(index, 0, ConfiguredButtons.Count);
        var entry = item.IsSeparator
            ? ToolbarConfiguratorItem.Separator(string.IsNullOrWhiteSpace(item.Label) ? SeparatorText : item.Label)
            : item;
        ConfiguredButtons.Insert(index, entry);
        ConfiguredList.SelectedIndex = index;
        RefreshAvailability();
        UpdateActions();
    }

    private void RemoveConfiguredItem(ToolbarConfiguratorItem entry)
    {
        var index = ConfiguredButtons.IndexOf(entry);
        if (index < 0)
        {
            return;
        }

        ConfiguredButtons.RemoveAt(index);
        ConfiguredList.SelectedIndex = ConfiguredButtons.Count == 0
            ? -1
            : Math.Min(index, ConfiguredButtons.Count - 1);
        RefreshAvailability();
        UpdateActions();
    }

    private void MoveSelectedBy(int offset)
    {
        if (ConfiguredList.SelectedItem is not ToolbarConfiguratorItem selected)
        {
            return;
        }

        var index = ConfiguredButtons.IndexOf(selected);
        MoveConfiguredItem(selected, index + offset);
    }

    private void MoveConfiguredItem(ToolbarConfiguratorItem entry, int target)
    {
        var index = ConfiguredButtons.IndexOf(entry);
        if (index < 0 || target < 0 || target >= ConfiguredButtons.Count || index == target)
        {
            return;
        }

        ConfiguredButtons.Move(index, target);
        ConfiguredList.SelectedItem = entry;
        RefreshAvailability();
        UpdateActions();
    }

    private int InsertionIndex
    {
        get
        {
            var index = ConfiguredList.SelectedItem is ToolbarConfiguratorItem selected
                ? ConfiguredButtons.IndexOf(selected)
                : -1;
            return index < 0 ? ConfiguredButtons.Count : index + 1;
        }
    }

    private void UpdateActions()
    {
        var available = AvailableList.SelectedItem as ToolbarConfiguratorItem;
        AddButton.IsEnabled = available is not null && (available.IsSeparator || !IsConfigured(available));
        RemoveButton.IsEnabled = ConfiguredList.SelectedItem is ToolbarConfiguratorItem;
        AddSeparatorButton.IsEnabled = ConfiguredButtons.Count > 0;
        var selectedIndex = ConfiguredList.SelectedItem is ToolbarConfiguratorItem configured
            ? ConfiguredButtons.IndexOf(configured)
            : -1;
        MoveUpButton.IsEnabled = selectedIndex > 0;
        MoveDownButton.IsEnabled = selectedIndex >= 0 && selectedIndex < ConfiguredButtons.Count - 1;
    }
}
