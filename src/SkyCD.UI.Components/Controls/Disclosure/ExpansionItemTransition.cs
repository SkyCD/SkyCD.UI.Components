using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace SkyCD.UI.Controls.Disclosure;

/// <summary>Animates the disclosure content between zero height and its measured height.</summary>
internal sealed class ExpansionItemTransition : IPageTransition
{
    private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(300);
    private static readonly Easing Easing = new SplineEasing
    {
        X1 = 0.25,
        Y1 = 0.8,
        X2 = 0.5,
        Y2 = 1
    };

    public async Task Start(Visual? from, Visual? to, bool forward, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (to is Layoutable expanding)
        {
            await ExpandAsync(expanding, cancellationToken);
        }
        else if (from is Layoutable collapsing)
        {
            await CollapseAsync(collapsing, cancellationToken);
        }
    }

    private static async Task ExpandAsync(Layoutable content, CancellationToken cancellationToken)
    {
        var start = content.IsVisible && content.Bounds.Height > 0 ? content.Bounds.Height : 0;
        content.IsVisible = true;

        content.Height = double.NaN;
        content.Measure(new Size(ResolveWidth(content), double.PositiveInfinity));
        var target = content.DesiredSize.Height;

        if (target <= 0)
        {
            content.Height = 0;
            return;
        }

        content.Height = start;
        await AnimateHeightAsync(content, start, target, cancellationToken);

        if (!cancellationToken.IsCancellationRequested)
        {
            content.Height = double.NaN;
        }
    }

    private static async Task CollapseAsync(Layoutable content, CancellationToken cancellationToken)
    {
        var start = content.Bounds.Height > 0 ? content.Bounds.Height : content.Height;
        if (double.IsNaN(start) || start <= 0)
        {
            content.IsVisible = false;
            content.Height = 0;
            return;
        }

        content.Height = start;
        await AnimateHeightAsync(content, start, 0, cancellationToken);

        if (!cancellationToken.IsCancellationRequested)
        {
            content.IsVisible = false;
            content.Height = 0;
        }
    }

    private static async Task AnimateHeightAsync(
        Layoutable content,
        double from,
        double to,
        CancellationToken cancellationToken)
    {
        var animation = new Animation
        {
            Duration = Duration,
            Easing = Easing,
            FillMode = FillMode.Forward,
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0d),
                    Setters = { new Setter(Layoutable.HeightProperty, from) }
                },
                new KeyFrame
                {
                    Cue = new Cue(1d),
                    Setters = { new Setter(Layoutable.HeightProperty, to) }
                }
            }
        };

        await animation.RunAsync(content, cancellationToken);
    }

    private static double ResolveWidth(Layoutable content)
    {
        if (content.Bounds.Width > 0)
        {
            return content.Bounds.Width;
        }

        if (content.GetVisualParent() is Layoutable parent && parent.Bounds.Width > 0)
        {
            return parent.Bounds.Width;
        }

        return double.PositiveInfinity;
    }
}
