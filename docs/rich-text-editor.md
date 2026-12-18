# RichTextEditor

A compact rich-text editor with a formatting toolbar. It edits bold, italic, underline, strikeout and bullet lists,
supports undo and redo, and reads and writes RTF through the `SkyCD.Formatting.Rtf` document model.

Namespace: `SkyCD.UI.Controls.RichText`

![RichTextEditor](images/rich-text-editor.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `RtfText` | `string?` | Editor content as RTF text. Plain text is also accepted when setting the content. |
| `IsReadOnly` | `bool` | Prevents editing while keeping selection and copy available. |
| `BoldText` | `string` | Toolbar label and accessible name for bold. |
| `ItalicText` | `string` | Toolbar label and accessible name for italic. |
| `UnderlineText` | `string` | Toolbar label and accessible name for underline. |
| `StrikeoutText` | `string` | Toolbar label and accessible name for strikeout. |
| `BulletsText` | `string` | Toolbar label and accessible name for bullet lists. |
| `UndoText` | `string` | Toolbar label and accessible name for undo. |
| `RedoText` | `string` | Toolbar label and accessible name for redo. |

### Methods

| Method | Description |
| --- | --- |
| `BuildDocument()` | Returns the current content as a `RichTextDocument`. |
| `ToggleBold()` | Toggles bold on the selection or insertion point. |
| `ToggleItalic()` | Toggles italic on the selection or insertion point. |
| `ToggleUnderline()` | Toggles underline on the selection or insertion point. |
| `ToggleStrikeout()` | Toggles strikeout on the selection or insertion point. |
| `ToggleBullet()` | Toggles bulleted list formatting for the current paragraph. |
| `Undo()` | Reverts the last edit. |
| `Redo()` | Reapplies the last undone edit. |
| `SelectAll()` | Selects all editor content. |

The inner text box is named `EditorTextBox`; toolbar buttons are named `BoldButton`, `BulletButton`, `UndoButton`
and so on.

## Usage

```xml
<richtext:RichTextEditor RtfText="{Binding ReleaseNotesRtf}"
                         Width="340"
                         Height="190" />
```

```csharp
using SkyCD.UI.Controls.RichText;

var editor = new RichTextEditor
{
    RtfText = "Release notes\n- Faster catalog import\n- Fixed preview sizing",
    Width = 340,
    Height = 190
};

editor.ToggleBold();
var document = editor.BuildDocument();
var rtf = document.ToRtf();
var plain = document.ToPlainText();
```

## Formatting toolbar

The toolbar exposes bold, italic, underline, strikeout, bullets, undo and redo. Each button toggles the matching
method, so the same actions work from keyboard shortcuts or a host command. Selection formatting is stored as spans
with `RichFormatFlags` (`Bold`, `Italic`, `Underline`, `Strikeout`), and bullet paragraphs keep their `IsBullet` flag.

## RTF model

`SkyCD.Formatting.Rtf` provides the document types used by the editor:

| Type | Purpose |
| --- | --- |
| `RichTextDocument` | Paragraph collection with `FromPlainText`, `FromRtf`, `FromRtfOrPlainText`, `ToPlainText`, `ToRtf`, `Clone` and `Normalize`. |
| `RichTextParagraph` | One paragraph with `Spans`, `IsBullet`, `PlainText` and `HasFormatting`. |
| `RichTextSpan` | A run of text with `Bold`, `Italic`, `Underline`, `Strikeout` and `HasFormatting`. |
| `RtfReader` | Reads RTF with `Read` and `TryRead`. |
| `RtfWriter` | Writes a document with `Write`. |

Malformed RTF passed to `RtfReader.Read` throws `InvalidRtfFormatException`, which carries a `Details` message;
`TryRead` returns `false` instead. `FromRtfOrPlainText` falls back to plain text when the input is not valid RTF,
which is useful for legacy records.
