using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform;
using SkyCD.UI.Controls.Wizards;
using SkyCD.UI.Dialogs;
using Avalonia.Threading;
using Avalonia.Themes.Simple;
using Avalonia.VisualTree;
using SkyCD.UI.Controls.Disclosure;
using SkyCD.UI.Controls.Grids;
using SkyCD.UI.Controls.Inputs;
using SkyCD.UI.Controls.Lists;
using SkyCD.UI.Controls.Preview;
using SkyCD.UI.Controls.RichText;
using SkyCD.UI.Controls.Toolbars;
using SkyCD.UI.Styles;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(SkyCD.UI.Standalone.Tests.StandaloneControlsTests))]

namespace SkyCD.UI.Standalone.Tests;

public sealed class StandaloneControlsTests
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<StandaloneApplication>().UseHeadless(new AvaloniaHeadlessPlatformOptions());

    [AvaloniaFact]
    public void LibraryThemeSupportsControlsWithoutDesktopAssets()
    {
        Assert.Equal("SkyCD.UI.Components", typeof(RichTextEditor).Assembly.GetName().Name);
        Assert.Equal("SkyCD.UI.Components", typeof(SkyCdComponentStyles).Assembly.GetName().Name);
        Assert.False(File.Exists(Path.Combine(AppContext.BaseDirectory, "SkyCD.App.dll")));
        Assert.False(File.Exists(Path.Combine(AppContext.BaseDirectory, "SkyCD.Presentation.dll")));
        Assert.False(File.Exists(Path.Combine(AppContext.BaseDirectory, "SkyCD.SDK.dll")));
        Assert.False(AssetLoader.Exists(new Uri("avares://SkyCD.UI.Components/Assets/skycd.ico")));

        var question = new QuestionDialog("Example", "Continue?");
        var wizard = new WizardWindow();
        Assert.Null(question.Icon);
        Assert.Null(wizard.Icon);

        var content = new TextBlock { Text = "Example content" };
        var disclosure = new ExpansionItem { Header = "Advanced settings", Content = content };
        var panel = new StackPanel
        {
            Children = { disclosure, new FolderPicker(), new ClassicToolbar(), new RichTextEditor(), new MediaPreviewPane() }
        };
        var window = new Window { Width = 480, Height = 540, Content = panel };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();

            var header = Assert.Single(disclosure.GetVisualDescendants().OfType<ToggleButton>());
            Assert.Equal(4, header.Padding.Left);
            Assert.Contains(header.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "Advanced settings");
            Assert.Null(ToolTip.GetTip(header));
            Assert.DoesNotContain(content, disclosure.GetVisualDescendants().Where(control => control.IsEffectivelyVisible));

            Assert.True(header.Focus());
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
            Dispatcher.UIThread.RunJobs();

            Assert.True(disclosure.IsExpanded);
            Assert.Contains(content, disclosure.GetVisualDescendants().Where(control => control.IsEffectivelyVisible));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SkyGridKeepsInvalidEditorOutlineOnHoverAndFocus()
    {
        var grid = new SkyGrid
        {
            ItemsSource = new[] { "Value" },
            ItemTemplate = new FuncDataTemplate<string>((value, _) => new TextBox
            {
                Text = value,
                Classes = { "grid-editor", "invalid" }
            })
        };
        var otherField = new TextBox();
        var window = new Window
        {
            Content = new StackPanel { Children = { otherField, grid } }
        };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var editor = Assert.Single(grid.GetVisualDescendants().OfType<TextBox>());
            var outline = Assert.Single(editor.GetVisualDescendants().OfType<Border>(),
                border => border.Name == "border");
            Assert.True(editor.TryFindResource("SkyErrorForeground", editor.ActualThemeVariant, out var errorBrush));
            Assert.True(otherField.Focus());
            Assert.Equal(errorBrush, outline.BorderBrush);

            var hoverPoint = editor.TranslatePoint(new Point(editor.Bounds.Width / 2, editor.Bounds.Height / 2), window);
            Assert.NotNull(hoverPoint);
            window.MouseMove(hoverPoint.Value, RawInputModifiers.None);
            Assert.True(editor.IsPointerOver);
            Assert.Equal(errorBrush, outline.BorderBrush);

            Assert.True(editor.Focus());
            Assert.Equal(errorBrush, outline.BorderBrush);

            editor.Classes.Remove("invalid");
            Assert.True(editor.TryFindResource("ThemeAccentBrush", editor.ActualThemeVariant, out var accentBrush));
            Assert.Equal(accentBrush, outline.BorderBrush);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task ContentDialogSkipsTheContentFactoryWithoutAnOwner()
    {
        await ContentDialog.ShowAsync("Example", 480, 360,
            _ => throw new InvalidOperationException("The dialog has no owner."));
    }

    [AvaloniaFact]
    public async Task ContentDialogDisablesOwnerUntilTheContentClosesIt()
    {
        var owner = new Window();
        owner.Show();
        try
        {
            Action? close = null;
            var shown = ContentDialog.ShowAsync("Example", 480, 360, dismiss =>
            {
                close = dismiss;
                return new TextBlock { Text = "Example" };
            });

            Dispatcher.UIThread.RunJobs();
            Assert.NotNull(close);
            Assert.False(owner.IsEnabled);
            close();
            await shown;
            Assert.True(owner.IsEnabled);
        }
        finally
        {
            owner.Close();
        }
    }

    [AvaloniaFact]
    public void DialogLabelsProvideEnglishDefaultsAndAcceptOverrides()
    {
        Assert.False(File.Exists(Path.Combine(AppContext.BaseDirectory, "SkyCD.UI.Localization.dll")));

        var question = new QuestionDialog("Example", "Continue?");
        var actions = question.FindControl<Panel>("Actions");
        Assert.NotNull(actions);
        var buttons = actions.Children.OfType<Button>().ToArray();
        Assert.Equal("Yes", buttons[0].Content);
        Assert.Equal("No", buttons[1].Content);

        question.YesText = "Proceed";
        question.NoText = "Go back";
        Assert.Equal("Proceed", buttons[0].Content);
        Assert.Equal("Go back", buttons[1].Content);
    }

    [AvaloniaFact]
    public void SkyGridPublishesAndAppliesMultipleSelection()
    {
        var items = new[] { new NamedRow("Alpha"), new NamedRow("Beta"), new NamedRow("Gamma") };
        var grid = new SkyGrid { ItemsSource = items, SelectionMode = SelectionMode.Multiple };
        var window = ShowInWindow(grid);
        try
        {
            grid.Selection!.Select(0);
            grid.Selection.Select(2);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { items[0], items[2] }, grid.SelectedItemsSource!.Cast<NamedRow>());

            grid.SelectedItemsSource = new List<object> { items[1] };
            Dispatcher.UIThread.RunJobs();
            var selected = Assert.Single(grid.SelectedItems!.Cast<NamedRow>());
            Assert.Same(items[1], selected);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SkyGridSelectAllAndTypeToSelectFollowItsAttributes()
    {
        var items = new[] { new NamedRow("Alpha"), new NamedRow("Beta"), new NamedRow("Charlie") };
        var grid = new SkyGrid
        {
            ItemsSource = items,
            SelectionMode = SelectionMode.Multiple,
            TypeToSelect = true
        };
        var window = ShowInWindow(grid);
        try
        {
            var firstRow = (ListBoxItem)grid.ContainerFromIndex(0)!;
            Assert.True(firstRow.Focus());
            window.KeyTextInput("c");
            Dispatcher.UIThread.RunJobs();
            Assert.Same(items[2], grid.SelectedItem);

            window.KeyPress(Key.A, RawInputModifiers.Control, PhysicalKey.A, string.Empty);
            window.KeyRelease(Key.A, RawInputModifiers.Control, PhysicalKey.A, string.Empty);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(items.Length, grid.SelectedItems!.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SkyGridClassStylesReachGeneratedRows()
    {
        var details = new SkyGrid
        {
            Classes = { "details" },
            ItemsSource = new[] { new NamedRow("Arrival.mkv") }
        };
        var window = ShowInWindow(details);
        try
        {
            Dispatcher.UIThread.RunJobs();
            var row = Assert.IsType<ListBoxItem>(details.ContainerFromIndex(0));
            Assert.Equal("Arrival.mkv", Avalonia.Automation.AutomationProperties.GetName(row));
        }
        finally
        {
            window.Close();
        }

        var nonTab = new SkyGrid
        {
            Classes = { "details" },
            RowIsTabStop = false,
            ItemsSource = new[] { new NamedRow("Beta") }
        };
        window = ShowInWindow(nonTab);
        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.False(Assert.IsType<ListBoxItem>(nonTab.ContainerFromIndex(0)).IsTabStop);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SkyGridBuildsPropertyRowsHeadersAndDescriptionRow()
    {
        var grid = new SkyGrid
        {
            PropertyHeader = "Property",
            ValueHeader = "Value",
            DescriptionRowHeader = "Description",
            PropertiesData = new Dictionary<string, object?>
            {
                ["Format"] = "JPEG",
                ["Dimensions"] = "1920 x 1080",
                ["Description"] = "Catalog cover image"
            }
        };
        var window = ShowInWindow(grid);
        try
        {
            var rows = grid.ItemsSource!.Cast<PropertiesRow>().ToList();
            Assert.Equal(3, rows.Count);
            Assert.True(rows[2].IsDescriptionRow);
            Assert.False(rows[0].IsDescriptionRow);

            var headerTexts = grid.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text).ToList();
            Assert.Contains("Property", headerTexts);
            Assert.Contains("Value", headerTexts);

            var rowTexts = grid.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text).ToList();
            Assert.Contains("Format", rowTexts);
            Assert.Contains("JPEG", rowTexts);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void SkyGridEditValueInPlaceRequestsTheEditorAndNavigatesRows()
    {
        var grid = new SkyGrid
        {
            EditValueInPlace = true,
            RowIsTabStop = false,
            ValueCellTemplate = new FuncDataTemplate<PropertiesRow>((row, _) => new TextBox { Text = row.Value }),
            PropertiesData = new Dictionary<string, object?>
            {
                ["Format"] = "JPEG",
                ["Dimensions"] = "1920 x 1080"
            }
        };
        var window = ShowInWindow(grid);
        try
        {
            object? requested = null;
            grid.ValueCellEditRequested += (_, args) => requested = args.Item;

            var firstRow = (ListBoxItem)grid.ContainerFromIndex(0)!;
            Assert.True(firstRow.Focus());
            Dispatcher.UIThread.RunJobs();
            var firstItem = Assert.IsType<PropertiesRow>(requested);
            Assert.Equal("Format", firstItem.Key);

            Assert.NotNull(grid.FindValueEditor(firstItem));
            Assert.True(grid.MoveEdit(firstItem, 1));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("Dimensions", Assert.IsType<PropertiesRow>(grid.SelectedItem).Key);
            Assert.False(grid.MoveEdit(grid.SelectedItem!, 1));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void BrowserItemsViewHostsTheUnifiedGridInDetailsMode()
    {
        var items = new[] { new NamedRow("Alpha"), new NamedRow("Beta") };
        var view = new BrowserItemsView { ItemsSource = items };
        var window = ShowInWindow(view);
        try
        {
            var grid = Assert.Single(view.GetVisualDescendants().OfType<SkyGrid>());
            Assert.True(grid.IsVisible);
            Assert.Contains("details", grid.Classes);
            Assert.Same(items, grid.ItemsSource);

            grid.Selection!.Select(1);
            Dispatcher.UIThread.RunJobs();
            Assert.Same(items[1], view.SelectedItem);

            view.ViewMode = BrowserViewMode.List;
            Dispatcher.UIThread.RunJobs();
            Assert.False(grid.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window ShowInWindow(Control content)
    {
        var window = new Window { Width = 480, Height = 360, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private sealed record NamedRow(string Name);

    private sealed class StandaloneApplication : Application
    {
        public override void Initialize()
        {
            Styles.Add(new SimpleTheme());
            Styles.Add(new SkyCdComponentStyles());
        }
    }
}
