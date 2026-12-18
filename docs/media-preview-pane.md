# MediaPreviewPane

A details and preview surface for catalog entries. It shows an entry name, a status line, a preview image or bounded
text, a state message, and a list of typed metadata fields, without knowing which media type produced them.

Namespace: `SkyCD.UI.Controls.Preview`

![MediaPreviewPane](images/media-preview-pane.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `EntryName` | `string?` | Name of the selected entry shown in the header. |
| `StatusText` | `string?` | Short availability label, for example `Cached` or `Out of date`. |
| `PreviewImage` | `IImage?` | Resolved preview image. |
| `PreviewText` | `string?` | Bounded text preview used when no image is shown. |
| `State` | `MediaPreviewState` | Current availability state, which selects which surface is visible. |
| `StateMessage` | `string?` | Explanation shown in place of a preview when there is nothing to display. |
| `Fields` | `IEnumerable?` | Metadata rows, typically `MediaPreviewFieldRow` values. |
| `FieldsHeader` | `string` | Heading above the fields. Default is `Details`. |
| `CopyValueText` | `string` | Accessible label for copying a field value. Default is `Copy`. |
| `IsBusy` | `bool` | Whether a loading indicator is shown. |
| `IsPreviewImageShown` | `bool` | Whether the image surface is currently visible. |
| `IsPreviewTextShown` | `bool` | Whether the text surface is currently visible. |
| `IsStateMessageShown` | `bool` | Whether the state message is currently visible. |
| `AreFieldsShown` | `bool` | Whether the fields section is currently visible. |
| `PreviewAutomationName` | `string?` | Screen-reader name of the preview image, including the entry it belongs to. |
| `EntryNameAutomation` | `string` | Automation label for the entry name. Default is `Selected item`. |
| `StateAutomation` | `string` | Automation label for preview availability. Default is `Preview availability`. |
| `PreviewTextAutomation` | `string` | Automation name format for preview text. Default is `Preview text of {0}`. |
| `LoadingAutomation` | `string` | Automation label for the loading indicator. Default is `Loading...`. |
| `FieldsAutomation` | `string` | Automation label for the fields section. Default is `Preview fields`. |

## MediaPreviewState

`NoSelection`, `Loading`, `Ready`, `Stale`, `Unavailable`, `Unsupported`, `Failed`, `MissingArtifact` and `TooLarge`.

## MediaPreviewFieldRow

`MediaPreviewFieldRow(string Label, string Value, string? Hint, bool IsStale, bool IsUserEdited, bool IsFailed = false,
bool IsCopyable = true)` describes one metadata row. `Key` defaults to `Label`. `HasHint` reports whether the row
carries a hint.

## Usage

```csharp
using SkyCD.UI.Controls.Preview;

var pane = new MediaPreviewPane
{
    EntryName = "cover.png",
    StatusText = "Cached",
    PreviewImage = coverBitmap,
    State = MediaPreviewState.Ready,
    Fields = new[]
    {
        new MediaPreviewFieldRow("Dimensions", "1920 x 1080", "From EXIF", IsStale: false, IsUserEdited: false),
        new MediaPreviewFieldRow("Format", "JPEG", null, IsStale: false, IsUserEdited: false),
        new MediaPreviewFieldRow("Camera", "Canon EOS R6", "User edited", IsStale: false, IsUserEdited: true,
            IsCopyable: false)
    }
};
```

## States and loading

Set `State = MediaPreviewState.Loading` while resolving data. The pane shows its loading indicator, which is also
driven directly by `IsBusy`. When data is ready, assign `PreviewImage` or `PreviewText` along with `Fields` and set
`Ready`. For an unavailable entry, set `StateMessage` to explain the situation and leave the preview empty. `Stale`
marks values that come from an outdated record while still displaying them.

## Metadata fields

Each row carries its own presentation flags: `IsStale` marks old values, `IsUserEdited` marks annotations, `IsFailed`
marks extraction failures and `Hint` explains provenance. Rows with `IsCopyable` offer a copy action whose accessible
name comes from `CopyValueText`. Use the automation name properties to localize screen-reader text.

## Screen-reader names

`PreviewAutomationBinding.CreatePreviewImageName()` and `PreviewAutomationBinding.CreateThumbnailName()` build
`MultiBinding` values that combine an entry's `Name` with a caller-overridable format, so a host can localize the
default messages with the same naming convention used across the library.
