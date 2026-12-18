# Wizard

Installer-style wizard chrome that walks through pages with Back, Next and Cancel buttons, plus a ready-made
`WizardWindow` dialog.

Namespace: `SkyCD.UI.Controls.Wizards`

![Wizard](images/wizard.png)

## API

### WizardWindow

`WizardWindow` is a `Window` with default size 620 by 440, minimum size 480 by 360, centered on its owner. Its
`Wizard` property exposes the hosted `WizardView`, and these members forward to it:

| Member | Description |
| --- | --- |
| `Pages` | `AvaloniaList<WizardPage>` of steps. Also the markup content property. |
| `CurrentPage` | Page currently displayed. |
| `CurrentStep` | Step identifier of the current page. |
| `Wizard` | The `WizardView` filling the window. |
| `Navigating` | Raised before moving; cancel or replace the target. |
| `PageChanged` | Raised after another page becomes current. |
| `FindPage(string step)` | Returns the page registered for a step, or `null`. |
| `GoToStep(string step)` | Shows a step without raising `Navigating`. |
| `GoToPage(WizardPage page)` | Shows a page without raising `Navigating`. |

### WizardView

Use `WizardView` directly when the wizard lives inside another surface. It adds:

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BackText` | `string` | `< _Back` | Back button label. |
| `NextText` | `string` | `_Next >` | Next button label. |
| `CancelText` | `string` | `Cancel` | Cancel button label. |
| `CloseText` | `string` | `Close` | Close button label on the last page. |

It exposes the same `Pages`, `CurrentPage`, `CurrentStep`, `Navigating`, `PageChanged`, `FindPage`, `GoToStep` and
`GoToPage` members. Back and Next buttons are named `BackButton` and `NextButton`.

### WizardPage

| Property | Type | Description |
| --- | --- | --- |
| `Step` | `string?` | Identifier other pages navigate to. Defaults to the 1-based position in the wizard. |
| `NextStep` | `string?` | Step reached by Next. Defaults to the following page, or finishing on the last page. |
| `Image` | `IImage?` | Artwork shown in the left panel. |
| `ImageOverlay` | `object?` | Container drawn on top of `Image` in the left panel. |
| `Header` | `object?` | Content shown above the page content on the right. |
| `NextButtonText` | `string?` | Overrides the Next button label on this page. |
| `BackButtonText` | `string?` | Overrides the Back button label on this page. |
| `ShowNextButton` | `bool` | Shows or hides Next. Default is `true`. |
| `ShowBackButton` | `bool` | Shows or hides Back. Default is `true`. |

`WizardPage` is a `ContentControl`; its `Content` is the page body.

### WizardProgressPage

A `WizardPage` for long-running work, with Back and Next hidden so the caller decides when to move on.

| Property | Type | Description |
| --- | --- | --- |
| `Title` | `string?` | Progress heading. |
| `StatusText` | `string?` | Status line below the bar. |
| `Value` | `double` | Current progress value. |
| `Minimum` | `double` | Minimum progress value. |
| `Maximum` | `double` | Maximum progress value. Default is `100`. |
| `IsIndeterminate` | `bool` | Shows indeterminate progress. |
| `ProgressAutomationName` | `string` | Automation label for the bar. Default is `Progress`. |

### Events and exceptions

| Type | Members |
| --- | --- |
| `WizardNavigatingEventArgs` | `CurrentPage`, `TargetPage` (settable), `Direction`, and `Cancel` from `CancelEventArgs`. |
| `WizardPageChangedEventArgs` | `Page` (new page) and `PreviousPage`. |
| `WizardNavigationDirection` | `Forward`, `Backward`. |
| `WizardStepNotFoundException` | Thrown by `GoToStep` when no page declares the step; `Step` holds the identifier. |

## Usage

```csharp
using SkyCD.UI.Controls.Wizards;

var wizard = new WizardWindow { Title = "Add folder", Width = 440, Height = 330 };
wizard.Pages.Add(new WizardPage
{
    Step = "pick",
    Header = "Choose a folder",
    Content = new FolderPicker()
});
wizard.Pages.Add(new WizardPage
{
    Step = "options",
    NextStep = "scan",
    Header = "Import options",
    Content = optionsPanel
});
wizard.Pages.Add(new WizardProgressPage { Step = "scan", Title = "Reading files" });

wizard.Navigating += (_, e) =>
{
    if (e.Direction == WizardNavigationDirection.Backward && IsImportRunning)
    {
        e.Cancel = true;
    }
};
wizard.PageChanged += (_, e) => System.Diagnostics.Debug.WriteLine($"Now at {e.Page.Step}");
await wizard.ShowDialog(owner);
wizard.GoToStep("scan");
```

## Navigation flow

Next moves to `NextStep` when set, otherwise to the following page, and on the last page closes the hosting window.
Back returns to the previous page. Cancel closes the window. `Navigating` fires before each user move; set
`Cancel = true` to stay on the page or replace `TargetPage` to redirect it. `PageChanged` fires after the new page is
shown. Programmatic `GoToPage` and `GoToStep` skip `Navigating`, and `GoToStep` throws `WizardStepNotFoundException`
for an unknown step.

## Pages and progress

Place shared artwork in `WizardPage.Image` and add badges or text over it with `ImageOverlay`. For work that takes
time, add a `WizardProgressPage`, update `Value`, `StatusText` and `IsIndeterminate` from the operation, and call
`GoToStep` or close the window when the work finishes.
