using System;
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
using SkyCD.UI.Controls.Preview;
using SkyCD.UI.Controls.RichText;
using SkyCD.UI.Controls.Toolbars;
using SkyCD.UI.Components.Localization;
using SkyCD.UI.Localization;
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
        Assert.NotSame(typeof(RichTextEditor).Assembly, typeof(LocalizationService).Assembly);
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

    [Fact]
    public void StandaloneCatalogProvidesCommonLabelsWithoutPluginOptionsCopy()
    {
        var localizer = new LocalizationService();
        ComponentTranslations.Register(localizer);
        var culture = CultureInfo.GetCultureInfo("en");

        Assert.Equal("Cancel", localizer.Get(UiKeys.Cancel, culture));
        const string appKey = "core.window.plugins.repository_hint";
        Assert.Equal(appKey, localizer.Get(appKey, culture));
        const string catalogKey = "core.dialog.catalog_password.title";
        Assert.Equal(catalogKey, localizer.Get(catalogKey, culture));
        Assert.Equal("Atšaukti", localizer.Get(UiKeys.Cancel, CultureInfo.GetCultureInfo("lt")));
        Assert.Equal("Thumbnail of {0}", localizer.Get(PreviewKeys.ThumbnailAutomation, culture));
        Assert.Equal("core.window.general.comments_label", localizer.Get("core.window.general.comments_label", culture));
        Assert.Null(typeof(RichTextEditor).Assembly.GetType("SkyCD.UI.Icons.ProviderBrandIcon"));
    }

    private sealed class StandaloneApplication : Application
    {
        public override void Initialize()
        {
            ComponentTranslations.Register(LocalizationService.Current);
            Styles.Add(new SimpleTheme());
            Styles.Add(new SkyCdComponentStyles());
        }
    }
}
