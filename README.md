[![License](https://img.shields.io/github/license/SkyCD/SkyCD.UI.Components?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/tag/SkyCD/SkyCD.UI.Components?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.UI.Components/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.UI.Components/package.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.UI.Components/actions/workflows/package.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.UI.Components?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.UI.Components)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.UI.Components%2Fmain%2Fsrc%2FSkyCD.UI.Components%2FSkyCD.UI.Components.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.UI.Components

SkyCD.UI.Components is a set of ready-made desktop window parts: confirm prompts, multi-step wizards, labeled form fields, file
and folder pickers, detail tables, toolbars, status bars, progress logs and a rich-text editor. It also carries the shared
spacing, color and typography values those parts read, so a window built in one place looks like one built in another. The parts
target the [Avalonia](https://github.com/AvaloniaUI/Avalonia) framework, so one code base renders on all three desktop systems.

## Why this library?

- It stands alone: the project takes its packages from `src/SkyCD.UI.Components/SkyCD.UI.Components.csproj` and
  declares no project reference, so nothing here depends on a host application or a plugin SDK.
- No base theme of its own: the library references no `Avalonia.Themes.*` package, unlike the test project, which adds
  `Avalonia.Themes.Simple` just to have one, so the host picks the theme and these styles layer on it.
- Wording belongs to the caller: each control exposes its labels as properties with an English default, such as
  `QuestionDialog.YesText`, `WizardView.NextText` and `PathPickerBase.BrowseText`, and references no translation
  service or embedded catalog. The prompt window is tagged `Classes="question-dialog"` so a host style can restyle it.
- Platform behavior is chosen at run time: `VirtualFileDragDrop.StartAsync` selects the Windows, macOS or X11 path per
  call, and those backends are `internal`, visible only to the tests.

## Installation

### From NuGet.org

```sh
dotnet add package SkyCD.UI.Components
```

The package is published through NuGet.org Trusted Publishing.

### From source

```powershell
git clone https://github.com/SkyCD/SkyCD.UI.Components && cd SkyCD.UI.Components
dotnet restore SkyCD.UI.Components.slnx --locked-mode
dotnet pack src/SkyCD.UI.Components -c Release -o artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-local
```

Building needs the current .NET SDK and access to NuGet.org for all dependencies.
The package ships one assembly and carries the control sources and four style dictionaries under `source/`.

## Usage

Load the component styles once, after a base theme, then use the types under `SkyCD.UI.Controls.*` and `SkyCD.UI.Dialogs`.
Declare `xmlns:ui="using:SkyCD.UI.Styles"` on the application element.

```xml
<Application.Styles>
    <SimpleTheme />
    <ui:SkyCdComponentStyles />
</Application.Styles>
```

```csharp
using Avalonia.Controls;
using SkyCD.UI.Dialogs;

QuestionResult answer = await QuestionDialog.AskAsync("Remove entries", "Delete the selected items?",
    QuestionButtons.YesNoCancel, details: ["This cannot be undone."], icon: QuestionIcon.Warning);

await ContentDialog.ShowAsync("Preview", 480, 360, close =>
{
    var done = new Button { Content = "Close" };
    done.Click += (_, _) => close();
    return done;
});

var wizard = new WizardWindow { Title = "Add folder" };
wizard.Pages.Add(new WizardPage { Step = "pick", Header = "Choose a folder", Content = new FolderPicker() });
wizard.Pages.Add(new WizardProgressPage { Step = "scan", Title = "Reading files" });
wizard.Navigating += (_, e) => e.Cancel = e.Direction == WizardNavigationDirection.Backward;
wizard.GoToStep("scan");
```

Dialogs are application-modal: other windows are disabled while one is open, a close attempt is canceled, and a dialog with no
visible owner centers on the screen, which is why `ContentDialog.ShowAsync` skips its content factory when none is visible.
`GoToStep` throws `WizardStepNotFoundException` for a step no page declares. Controls resolve the 159 distinct `Sky*` keys of
`Styles/DesignTokens.axaml` through dynamic lookups, so a theme must be loaded and the host is an Avalonia application.
`VirtualFileDragDrop.StartAsync` needs the UI thread, allows one active drag per instance and throws
`VirtualFileDragUnavailableException` when no backend applies. No window sets an `Icon`; the package ships no desktop asset.

## Components

| Component | Preview | Description |
| --- | --- | --- |
| [SplitActionButton](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/split-action-button.md) | [![SplitActionButton demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/split-action-button.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/split-action-button.md) | A two-part action button with a primary command and an optional split secondary command. |
| [ExpansionItem](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/expansion-item.md) | [![ExpansionItem demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/expansion-item.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/expansion-item.md) | A collapsible section that reveals its content when expanded, with a localized toggle tooltip. |
| [ClassicToolbar](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/classic-toolbar.md) | [![ClassicToolbar demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/classic-toolbar.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/classic-toolbar.md) | A desktop toolbar with buttons, separators, checkable toggles and dock dragging. |
| [ToolbarConfigurator](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/toolbar-configurator.md) | [![ToolbarConfigurator demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/toolbar-configurator.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/toolbar-configurator.md) | A two-list toolbar editor for choosing, ordering and separating toolbar buttons. |
| [StatusBar](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/status-bar.md) | [![StatusBar demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/status-bar.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/status-bar.md) | A window footer with status text, progress, MCP and network indicators. |
| [Wizard](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/wizard.md) | [![Wizard demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/wizard.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/wizard.md) | Installer-style wizard pages with Back, Next and Cancel navigation, progress pages and an optional dialog window. |
| [LabeledInput](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-input.md) | [![LabeledInput demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/labeled-input.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-input.md) | A labeled field wrapper with validation state, tooltip and an optional inline action control. |
| [LabeledTextBox](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-text-box.md) | [![LabeledTextBox demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/labeled-text-box.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-text-box.md) | A text box with a built-in label, tooltip and validation state. |
| [LabeledSelect](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-select.md) | [![LabeledSelect demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/labeled-select.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/labeled-select.md) | A labeled dropdown with search input, grouped options, multi-select and a clear button. |
| [MultiSelectDropdown](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/multi-select-dropdown.md) | [![MultiSelectDropdown demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/multi-select-dropdown.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/multi-select-dropdown.md) | A filterable multi-select dropdown that also works as a searchable icon picker. |
| [RadioChoiceGroup](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/radio-choice-group.md) | [![RadioChoiceGroup demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/radio-choice-group.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/radio-choice-group.md) | A labeled vertical group of radio buttons with exclusive selection. |
| [NumericUpDownControl](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/numeric-up-down.md) | [![NumericUpDownControl demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/numeric-up-down.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/numeric-up-down.md) | A numeric input with spinner stepping, range limits and arrow key support. |
| [SearchTextBox](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/search-text-box.md) | [![SearchTextBox demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/search-text-box.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/search-text-box.md) | A text box with a search icon for filtering lists and catalogs. |
| [ColorPaletteDropdownControl](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/color-palette-dropdown.md) | [![ColorPaletteDropdownControl demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/color-palette-dropdown.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/color-palette-dropdown.md) | A dropdown color picker with a saturation/value square, hue bar and hex input. |
| [FilePicker](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/file-picker.md) | [![FilePicker demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/file-picker.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/file-picker.md) | An editable file path field with native browsing and existence validation. |
| [FolderPicker](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/folder-picker.md) | [![FolderPicker demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/folder-picker.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/folder-picker.md) | An editable folder path field with native browsing and shared validation feedback. |
| [StarRatingControl](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/star-rating.md) | [![StarRatingControl demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/star-rating.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/star-rating.md) | A five-star rating control with hover preview, keyboard stepping and localizable text. |
| [RichTextEditor](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/rich-text-editor.md) | [![RichTextEditor demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/rich-text-editor.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/rich-text-editor.md) | A rich-text editor for bold, italic, underline, strikeout and bullets with undo and RTF read/write. |
| [SkyGrid](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/sky-grid.md) | [![SkyGrid demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/sky-grid.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/sky-grid.md) | A compact table that switches between a details list and an editable property table by attribute. |
| [BrowserItemsView](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/browser-items-view.md) | [![BrowserItemsView demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/browser-items-view.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/browser-items-view.md) | A browser-style item view with tiles, icons, list and details layouts, column controls and inline rename. |
| [VirtualizingWrapPanel](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/virtualizing-wrap-panel.md) | [![VirtualizingWrapPanel demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/virtualizing-wrap-panel.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/virtualizing-wrap-panel.md) | A virtualizing panel that wraps items and reflows them as the available size changes. |
| [OperationLogViewer](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/operation-log-viewer.md) | [![OperationLogViewer demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/operation-log-viewer.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/operation-log-viewer.md) | A log panel with timestamped severity rows plus Copy and Clear actions. |
| [AsyncThumbnailImage](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/async-thumbnail-image.md) | [![AsyncThumbnailImage demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/async-thumbnail-image.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/async-thumbnail-image.md) | An image that loads thumbnails asynchronously for visible items and cancels stale requests. |
| [MediaPreviewPane](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/media-preview-pane.md) | [![MediaPreviewPane demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/media-preview-pane.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/media-preview-pane.md) | A preview and metadata surface for images, text previews, availability states and typed fields. |
| [CircularProgress](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/circular-progress.md) | [![CircularProgress demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/circular-progress.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/circular-progress.md) | A ring-shaped progress indicator driven by a value, minimum and maximum. |
| [TreeViewFocus](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/tree-view-focus.md) | [![TreeViewFocus demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/tree-view-focus.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/tree-view-focus.md) | Helper methods that find and focus TreeView items, including virtualized ones. |
| [ContentDialog](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/content-dialog.md) | [![ContentDialog demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/content-dialog.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/content-dialog.md) | Shows caller-provided content in an application-modal window with a close callback. |
| [QuestionDialog](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/question-dialog.md) | [![QuestionDialog demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/question-dialog.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/question-dialog.md) | An application-modal prompt with configurable buttons, icons, details and localized labels. |
| [ModalStoragePicker](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/modal-storage-picker.md) | [![ModalStoragePicker demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/modal-storage-picker.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/modal-storage-picker.md) | Wraps native file and folder pickers so the owning window stays unavailable while they are open. |
| [VirtualFileDragDrop](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/virtual-file-drag-drop.md) | [![VirtualFileDragDrop demo](https://raw.githubusercontent.com/SkyCD/SkyCD.UI.Components/main/.github/images/virtual-file-drag-drop.gif)](https://github.com/SkyCD/SkyCD.UI.Components/blob/main/docs/virtual-file-drag-drop.md) | Exports virtual files from a window by writing content only when a drop target accepts the file. |

## Testing & Quality

```sh
dotnet restore SkyCD.UI.Components.slnx --locked-mode
dotnet format SkyCD.UI.Components.slnx --verify-no-changes --no-restore --verbosity minimal
dotnet test SkyCD.UI.Components.slnx -c Release --no-restore
dotnet pack src/SkyCD.UI.Components -c Release --no-build -o artifacts
test "$GITHUB_REF_NAME" = "v$(dotnet msbuild src/SkyCD.UI.Components -getProperty:PackageVersion)"
```

`.github/workflows/package.yml` ("Components package") runs those steps on Linux, Windows and macOS ARM64 runners for pull requests, pushes to
`main` and `v*` tags, and installs the .NET SDK version it pins (there is no `global.json`). The last command runs only on a tag,
then `publish` pushes `artifacts/*.nupkg` to NuGet.org using Trusted Publishing. There is no SBOM or license-scan step.
`Directory.Build.props` sets `RestorePackagesWithLockFile`, both projects commit a `packages.lock.json`, and the `SkyCD.UI.Sounds`
reference is pinned to one exact release.

One test in `tests/SkyCD.UI.Standalone.Tests` asserts that `SkyCD.App.dll`, `SkyCD.Presentation.dll`
and `SkyCD.SDK.dll` are absent from the output folder, which is how the standalone claim in the first section is
enforced. `tests/SkyCD.UI.Standalone.Tests` holds 36 test methods: 21 `[AvaloniaFact]`, 14 `[Fact]` and one `[Theory]` with 8 `[InlineData]`
cases, three of them skipping unless the runner is Windows or macOS. `Avalonia.Headless.XUnit` drives the controls without a
display server, xunit.v3 3.2.2 runs them, `Nullable` is enabled in both projects, and `ImplicitUsings` and
`TreatWarningsAsErrors` are set nowhere.

## Contributing

- Report a bug at https://github.com/SkyCD/SkyCD.UI.Components/issues/new with the package version, the operating system
  and a minimal repro; app-level symptoms belong in https://github.com/SkyCD/SkyCD/issues.
- Open an issue first when none covers the change, then branch from `main` as `<issue>-<short-slug>`. Commit messages
  begin with the issue number, for example `[24] Keep the shared dialog spacing`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, list the commands you ran, and pass
  `dotnet format SkyCD.UI.Components.slnx --verify-no-changes`.
- New NuGet dependencies must pass the SkyCD license gate (GPL, LGPL, AGPL, SSPL-1.0 and CC-BY-NC are rejected):
  https://github.com/SkyCD/SkyCD/blob/main/docs/legal/dependency-policy.md.

BSD-2-Clause, see `LICENSE`.

## Third-party licenses

| Component | Role here | License | Upstream |
| --- | --- | --- | --- |
| [Avalonia](https://github.com/AvaloniaUI/Avalonia) | the UI framework, with Avalonia.Skia as the Skia backend | MIT | AvaloniaUI/Avalonia |
| [Skia](https://github.com/google/skia) | native engine inside `libSkiaSharp`, through SkiaSharp | BSD-3-Clause | google/skia |
| [IconPacks.Avalonia](https://github.com/MahApps/IconPacks.Avalonia) | the `PackIconLucide` control wrapper (Core, Lucide) | MIT | MahApps/IconPacks.Avalonia |
| [Lucide](https://github.com/lucide-icons/lucide) | icon path data compiled into `IconPacks.Avalonia.Lucide.dll` | ISC; MIT for Feather-derived icons | lucide-icons/lucide |
| [Twemoji](https://github.com/twitter/twemoji) | emoji artwork for dialog icons, via `SkyCD.Lookup.Twemoji` | CC BY 4.0 | twitter/twemoji |

The three `SkyCD.*` packages are first-party and get no row. `IconPacks.Avalonia.Lucide` declares MIT in its nuspec for its wrapper
code, while the icon paths it embeds come from [Lucide](https://github.com/lucide-icons/lucide), whose `LICENSE` is ISC plus an MIT
grant for the Feather-derived icons listed there. Skia's BSD notice sits in the SkiaSharp native-assets `THIRD-PARTY-NOTICES.txt`.
