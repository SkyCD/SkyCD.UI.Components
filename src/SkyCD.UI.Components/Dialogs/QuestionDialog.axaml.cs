using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SkyCD.UI.Dialogs;

/// <summary>Displays a question using the shared SkyCD dialog layout.</summary>
public partial class QuestionDialog : Window
{
    public static readonly StyledProperty<string> DetailsAutomationNameProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(DetailsAutomationName), "Details");

    public string DetailsAutomationName
    {
        get => GetValue(DetailsAutomationNameProperty);
        set => SetValue(DetailsAutomationNameProperty, value);
    }

    public static readonly StyledProperty<string> OkTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(OkText), "OK");

    public string OkText
    {
        get => GetValue(OkTextProperty);
        set => SetValue(OkTextProperty, value);
    }

    public static readonly StyledProperty<string> YesTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(YesText), "Yes");

    public string YesText
    {
        get => GetValue(YesTextProperty);
        set => SetValue(YesTextProperty, value);
    }

    public static readonly StyledProperty<string> NoTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(NoText), "No");

    public string NoText
    {
        get => GetValue(NoTextProperty);
        set => SetValue(NoTextProperty, value);
    }

    public static readonly StyledProperty<string> CancelTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(CancelText), "Cancel");

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public static readonly StyledProperty<string> SaveTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(SaveText), "Save");

    public string SaveText
    {
        get => GetValue(SaveTextProperty);
        set => SetValue(SaveTextProperty, value);
    }

    public static readonly StyledProperty<string> DiscardTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(DiscardText), "Discard");

    public string DiscardText
    {
        get => GetValue(DiscardTextProperty);
        set => SetValue(DiscardTextProperty, value);
    }

    public static readonly StyledProperty<string> SaveAnywayTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(SaveAnywayText), "Yes, Save");

    public string SaveAnywayText
    {
        get => GetValue(SaveAnywayTextProperty);
        set => SetValue(SaveAnywayTextProperty, value);
    }

    public static readonly StyledProperty<string> DoNotSaveTextProperty =
        AvaloniaProperty.Register<QuestionDialog, string>(nameof(DoNotSaveText), "No, Do Not Save");

    public string DoNotSaveText
    {
        get => GetValue(DoNotSaveTextProperty);
        set => SetValue(DoNotSaveTextProperty, value);
    }

    private QuestionResult result = QuestionResult.Cancel;

    public QuestionDialog(string title, string question, QuestionButtons buttons = QuestionButtons.YesNo,
        IReadOnlyList<string>? details = null, QuestionIcon icon = QuestionIcon.None, string? actionLabel = null)
        : this(title, question, buttons, details, QuestionIconArtwork.Load(icon), actionLabel, preferNegative: false)
    {
    }

    /// <summary>Displays a Unicode emoji rendered by Twemoji beside the message.</summary>
    public QuestionDialog(string title, string question, string icon, QuestionButtons buttons = QuestionButtons.YesNo,
        IReadOnlyList<string>? details = null, string? actionLabel = null)
        : this(title, question, buttons, details, QuestionIconArtwork.Load(icon), actionLabel, preferNegative: false)
    {
    }

    internal QuestionDialog(string title, string question, QuestionButtons questionButtons,
        IReadOnlyList<string>? details, IImage? icon, string? actionLabel, bool preferNegative)
    {
        InitializeComponent();
        Title = title;
        QuestionText.Text = question;
        MessageIcon.Source = icon;
        MessageIcon.IsVisible = MessageIcon.Source is not null;
        DetailsBorder.IsVisible = details is { Count: > 0 };
        DetailsList.ItemsSource = details;

        var ok = (QuestionResult.Ok, OkTextProperty);
        var yes = (QuestionResult.Yes, YesTextProperty);
        var no = (QuestionResult.No, NoTextProperty);
        var cancel = (QuestionResult.Cancel, CancelTextProperty);

        (QuestionResult Result, StyledProperty<string> Label)[] buttons = questionButtons switch
        {
            QuestionButtons.Ok => [ok],
            QuestionButtons.OkCancel => [ok, cancel],
            QuestionButtons.YesNo => [yes, no],
            QuestionButtons.YesNoCancel => [yes, no, cancel],
            QuestionButtons.SaveDiscardCancel =>
                [(QuestionResult.Save, SaveTextProperty), (QuestionResult.Discard, DiscardTextProperty), cancel],
            QuestionButtons.SaveAnywayCancel =>
                [(QuestionResult.Save, SaveAnywayTextProperty), (QuestionResult.Cancel, DoNotSaveTextProperty)],
            _ => throw new ArgumentOutOfRangeException(nameof(questionButtons))
        };

        var hasCustomAction = questionButtons == QuestionButtons.OkCancel && actionLabel is not null;
        var safeDefault = hasCustomAction || questionButtons == QuestionButtons.SaveAnywayCancel;
        var defaultResult = buttons[safeDefault ? 1 : 0].Result;
        var cancelResult = questionButtons == QuestionButtons.YesNo ? QuestionResult.No : QuestionResult.Cancel;
        AddHandler(KeyDownEvent, (_, args) =>
        {
            if (!preferNegative && args.Key is (Key.Enter or Key.Escape) && args.KeyModifiers == KeyModifiers.None)
            {
                args.Handled = true;
                Complete(args.Key == Key.Enter ? defaultResult : cancelResult);
            }
        }, RoutingStrategies.Tunnel);
        foreach (var (result, label) in buttons)
        {
            var button = new Button
            {
                IsDefault = !preferNegative && result == defaultResult,
                IsCancel = result == cancelResult
            };
            if (hasCustomAction && result == QuestionResult.Ok)
            {
                button.Content = actionLabel;
            }
            else
            {
                button.Bind(ContentControl.ContentProperty, this.GetObservable(label));
            }

            if (preferNegative && result == QuestionResult.No)
            {
                Opened += (_, _) => button.Focus();
            }

            button.Click += (_, _) => Complete(result);
            Actions.Children.Add(button);
        }
    }

    public static Task<QuestionResult> AskAsync(string title, string question, QuestionButtons buttons = QuestionButtons.YesNo,
        IReadOnlyList<string>? details = null, QuestionIcon icon = QuestionIcon.None, string? actionLabel = null) =>
        new QuestionDialog(title, question, buttons, details, icon, actionLabel).ShowModalAsync();

    /// <summary>Shows an application-modal message with a Unicode emoji icon.</summary>
    public static Task<QuestionResult> AskAsync(string title, string question, string icon,
        QuestionButtons buttons = QuestionButtons.YesNo, IReadOnlyList<string>? details = null, string? actionLabel = null) =>
        new QuestionDialog(title, question, icon, buttons, details, actionLabel).ShowModalAsync();

    public Task<QuestionResult> ShowModalAsync() =>
        ApplicationModalWindow.ShowAsync(this, () => result);

    private void Complete(QuestionResult choice)
    {
        result = choice;
        Close(choice);
    }
}
