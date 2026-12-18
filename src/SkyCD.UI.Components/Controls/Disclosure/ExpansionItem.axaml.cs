using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace SkyCD.UI.Controls.Disclosure;

/// <summary>A full-row disclosure with a rotating chevron, animated content and optional action tooltip.</summary>
public partial class ExpansionItem : Expander
{
    public static readonly StyledProperty<string?> ToggleToolTipProperty =
        AvaloniaProperty.Register<ExpansionItem, string?>(nameof(ToggleToolTip));

    public ExpansionItem()
    {
        InitializeComponent();
        ContentTransition = new ExpansionItemTransition();
    }

    public string? ToggleToolTip
    {
        get => GetValue(ToggleToolTipProperty);
        set => SetValue(ToggleToolTipProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        var content = e.NameScope.Find<ContentPresenter>("PART_ContentPresenter");
        if (content is not null)
        {
            content.Height = IsExpanded ? double.NaN : 0;
            content.IsVisible = IsExpanded;
        }
    }
}
