# QuestionDialog

An application-modal prompt window with configurable buttons, an optional icon, expandable details and localizable
button labels.

Namespace: `SkyCD.UI.Dialogs`

![QuestionDialog](images/question-dialog.png)

## API

### Static methods

| Method | Description |
| --- | --- |
| `AskAsync(string title, string question, QuestionButtons buttons = YesNo, IReadOnlyList<string>? details = null, QuestionIcon icon = None, string? actionLabel = null)` | Shows a dialog with a built-in icon and returns the chosen `QuestionResult`. |
| `AskAsync(string title, string question, string icon, QuestionButtons buttons = YesNo, IReadOnlyList<string>? details = null, string? actionLabel = null)` | Same, with a Unicode emoji icon rendered through Twemoji. |

### Instance methods

| Method | Description |
| --- | --- |
| `ShowModalAsync()` | Shows this dialog instance modally and returns the chosen `QuestionResult`. |

### Constructors

| Constructor | Description |
| --- | --- |
| `QuestionDialog(string title, string question, QuestionButtons buttons = YesNo, IReadOnlyList<string>? details = null, QuestionIcon icon = None, string? actionLabel = null)` | Creates a dialog with a built-in icon. |
| `QuestionDialog(string title, string question, string icon, QuestionButtons buttons = YesNo, IReadOnlyList<string>? details = null, string? actionLabel = null)` | Creates a dialog with an emoji icon. |

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `OkText` | `string` | `OK` | Label for the OK button. |
| `YesText` | `string` | `Yes` | Label for Yes. |
| `NoText` | `string` | `No` | Label for No. |
| `CancelText` | `string` | `Cancel` | Label for Cancel. |
| `SaveText` | `string` | `Save` | Label for Save. |
| `DiscardText` | `string` | `Discard` | Label for Discard. |
| `SaveAnywayText` | `string` | `Yes, Save` | Label for Save anyway. |
| `DoNotSaveText` | `string` | `No, Do Not Save` | Label for Do not save. |
| `DetailsAutomationName` | `string` | `Details` | Automation label for the details section. |

## QuestionButtons

`Ok`, `OkCancel`, `YesNo`, `YesNoCancel`, `SaveDiscardCancel`, `SaveAnywayCancel`.

## QuestionResult

`Cancel`, `Ok`, `Yes`, `No`, `Save`, `Discard`.

## QuestionIcon

`None`, `Information`, `Question`, `Warning`, `Error`.

## Usage

```csharp
using SkyCD.UI.Dialogs;

QuestionResult answer = await QuestionDialog.AskAsync(
    "Remove entries",
    "Delete the selected items?",
    QuestionButtons.YesNoCancel,
    details: ["This cannot be undone.", "3 items will be removed."],
    icon: QuestionIcon.Warning);

if (answer == QuestionResult.Yes)
{
    DeleteSelected();
}
```

```csharp
var dialog = new QuestionDialog(
    "Unsaved changes",
    "Save changes before closing?",
    QuestionButtons.SaveDiscardCancel,
    ["Bullet list formatting changed"],
    QuestionIcon.Warning)
{
    Width = 380,
    YesText = "Save",
    NoText = "No"
};
QuestionResult result = await dialog.ShowModalAsync();
```

## Button sets and defaults

Each `QuestionButtons` value selects which buttons are shown and which `QuestionResult` each returns. The first button
is the default for Enter and the cancel button is triggered by Escape, except for `SaveAnywayCancel` and for
`OkCancel` with a custom `actionLabel`, where the safe second button is the default. For `YesNo`, Escape maps to
`QuestionResult.No`; other sets map Escape to `Cancel`. Pass `details` to add a collapsible list of reasons and
`actionLabel` to relabel the OK button of an `OkCancel` prompt.

## Emoji icon

Overloads that accept a `string icon` render a Unicode emoji as the message icon, using Twemoji artwork. The
`QuestionIcon` overloads use the built-in vector icons instead.

## Localization

Instance properties such as `YesText`, `NoText` and `SaveText` are plain values with English defaults. Set them on a
`QuestionDialog` instance before calling `ShowModalAsync` when the host language differs. The window carries the
`question-dialog` style class so host styles can restyle it.
