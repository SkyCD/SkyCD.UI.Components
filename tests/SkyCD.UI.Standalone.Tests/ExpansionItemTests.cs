using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkyCD.UI.Controls.Disclosure;
using Xunit;

namespace SkyCD.UI.Standalone.Tests;

public sealed class ExpansionItemTests
{
    [AvaloniaFact]
    public async Task ContentAnimatesBetweenCollapsedAndExpanded()
    {
        var disclosure = new ExpansionItem
        {
            Header = "Advanced settings",
            Content = new Border { Width = 200, Height = 120 }
        };
        var window = new Window { Width = 320, Height = 400, Content = disclosure };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            var presenter = Assert.Single(
                disclosure.GetVisualDescendants().OfType<ContentPresenter>(),
                control => control.Name == "PART_ContentPresenter" &&
                          ReferenceEquals(control.Content, disclosure.Content));

            Assert.IsType<ExpansionItemTransition>(disclosure.ContentTransition);
            Assert.True(presenter.ClipToBounds);
            Assert.False(presenter.IsVisible);
            Assert.Equal(0, presenter.Height);

            disclosure.IsExpanded = true;
            Assert.InRange(await WaitForAnimatedHeightAsync(presenter), 1, 119);
            await WaitUntilAsync(() => double.IsNaN(presenter.Height));
            Assert.True(presenter.IsVisible);
            Assert.Equal(120, presenter.Bounds.Height);

            disclosure.IsExpanded = false;
            Assert.InRange(await WaitForAnimatedHeightAsync(presenter), 1, 119);
            await WaitUntilAsync(() => !presenter.IsVisible);
            Assert.Equal(0, presenter.Height);
        }
        finally
        {
            window.Close();
        }
    }

    private static async Task<double> WaitForAnimatedHeightAsync(ContentPresenter presenter)
    {
        for (var attempt = 0; attempt < 40; attempt++)
        {
            Tick();
            var height = presenter.Height;
            if (height > 0 && height < 120)
            {
                return height;
            }

            await Task.Delay(16);
        }

        throw new Xunit.Sdk.XunitException("The content height never entered the animated range.");
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 80; attempt++)
        {
            Tick();
            if (condition())
            {
                return;
            }

            await Task.Delay(16);
        }

        Assert.True(condition(), "The content transition did not complete.");
    }

    private static void Tick()
    {
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }
}
