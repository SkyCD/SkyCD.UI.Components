using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using SkyCD.UI.Controls.Selectors.MultiSelectDropdown;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class MultiSelectDropdownOpenListTests
{
    [AvaloniaFact]
    public void KeyboardSelectionKeepsOpenListUnfiltered()
    {
        var options = CreateOptions();
        var dropdown = CreateDropdown(options);
        var elsewhere = new Button();
        var window = new Window
        {
            Width = 400,
            Height = 400,
            Content = new StackPanel { Children = { dropdown, elsewhere } }
        };
        window.Show();

        try
        {
            var search = dropdown.FindControl<TextBox>("InlineSearchTextBox")!;
            var popup = dropdown.FindControl<Popup>("DropdownPopup")!;
            var list = dropdown.FindControl<ListBox>("ItemsListBox")!;
            search.Focus();
            Dispatcher.UIThread.RunJobs();

            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);

            RaiseKey(search, Key.Down);
            RaiseKey(search, Key.Space);
            Assert.True(options[0].IsSelected);
            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);
            Assert.Equal(string.Empty, search.Text);

            RaiseKey(search, Key.Down);
            RaiseKey(search, Key.Space);
            Assert.True(options[1].IsSelected);
            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);
            Assert.Equal(string.Empty, search.Text);

            popup.IsOpen = false;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("Name, Dimensions", search.Text);

            elsewhere.Focus();
            Dispatcher.UIThread.RunJobs();
            search.Focus();
            Dispatcher.UIThread.RunJobs();
            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);
            Assert.Equal(string.Empty, search.Text);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SelectingOptionsKeepsOpenListUnfiltered()
    {
        var options = CreateOptions();
        var dropdown = CreateDropdown(options);
        var window = new Window { Width = 400, Height = 400, Content = dropdown };
        window.Show();

        try
        {
            var search = dropdown.FindControl<TextBox>("InlineSearchTextBox")!;
            var popup = dropdown.FindControl<Popup>("DropdownPopup")!;
            var list = dropdown.FindControl<ListBox>("ItemsListBox")!;
            search.Focus();
            Dispatcher.UIThread.RunJobs();

            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);

            options[0].IsSelected = true;
            options[1].IsSelected = true;
            Dispatcher.UIThread.RunJobs();

            Assert.True(popup.IsOpen);
            Assert.Equal(4, list.ItemCount);
            Assert.Equal(string.Empty, search.Text);
        }
        finally
        {
            window.Close();
        }
    }

    private static List<MultiSelectOptionItem> CreateOptions() =>
    [
        new() { Label = "Name" },
        new() { Label = "Dimensions" },
        new() { Label = "Camera" },
        new() { Label = "License" }
    ];

    private static MultiSelectDropdown CreateDropdown(IEnumerable<MultiSelectOptionItem> options) => new()
    {
        ItemsSource = options,
        PlaceholderText = "Select columns"
    };

    private static void RaiseKey(Control target, Key key)
    {
        target.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
        Dispatcher.UIThread.RunJobs();
    }
}