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

### From the SkyCD NuGet feed

```powershell
dotnet nuget add source https://nuget.pkg.github.com/SkyCD/index.json --name skycd
dotnet add package SkyCD.UI.Components --version 0.1.0-alpha.16
```

GitHub Packages needs a token with the `read:packages` scope even for public packages, and `packageSourceMapping` should map
`SkyCD.UI.Components` plus the three SkyCD packages it needs to that source, the way `NuGet.Config` here does. Every published
version so far is a prerelease.

### From source

```powershell
git clone https://github.com/SkyCD/SkyCD.UI.Components && cd SkyCD.UI.Components
dotnet restore SkyCD.UI.Components.slnx --locked-mode
dotnet pack src/SkyCD.UI.Components -c Release -o artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-local
```

Building needs the current .NET SDK and reach to both feeds in `NuGet.Config`, because three dependencies come from GitHub
Packages. The package ships one assembly and carries the control sources and four style dictionaries under `source/`.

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

### [SplitActionButton](docs/split-action-button.md)

![SplitActionButton](.github/images/split-action-button.gif)

A two-part action button with a primary command and an optional split secondary command.

### [ExpansionItem](docs/expansion-item.md)

![ExpansionItem](.github/images/expansion-item.gif)

A collapsible section that reveals its content when expanded, with a localized toggle tooltip.

### [ClassicToolbar](docs/classic-toolbar.md)

![ClassicToolbar](.github/images/classic-toolbar.gif)

A desktop toolbar with buttons, separators, checkable toggles and dock dragging.

### [StatusBar](docs/status-bar.md)

![StatusBar](.github/images/status-bar.gif)

A window footer with status text, progress, MCP and network indicators.

### [Wizard](docs/wizard.md)

![Wizard](.github/images/wizard.gif)

Installer-style wizard pages with Back, Next and Cancel navigation, progress pages and an optional dialog window.

### [LabeledInput](docs/labeled-input.md)

![LabeledInput](.github/images/labeled-input.gif)

A labeled field wrapper with validation state, tooltip and an optional inline action control.

### [LabeledTextBox](docs/labeled-text-box.md)

![LabeledTextBox](.github/images/labeled-text-box.gif)

A text box with a built-in label, tooltip and validation state.

### [LabeledSelect](docs/labeled-select.md)

![LabeledSelect](.github/images/labeled-select.gif)

A labeled dropdown with search input, grouped options, multi-select and a clear button.

### [MultiSelectDropdown](docs/multi-select-dropdown.md)

![MultiSelectDropdown](.github/images/multi-select-dropdown.gif)

A filterable multi-select dropdown that also works as a searchable icon picker.

### [RadioChoiceGroup](docs/radio-choice-group.md)

![RadioChoiceGroup](.github/images/radio-choice-group.gif)

A labeled vertical group of radio buttons with exclusive selection.

### [SkyNumericUpDown](docs/sky-numeric-up-down.md)

![SkyNumericUpDown](.github/images/sky-numeric-up-down.gif)

A numeric input with spinner stepping, range limits and arrow key support.

### [SearchTextBox](docs/search-text-box.md)

![SearchTextBox](.github/images/search-text-box.gif)

A text box with a search icon for filtering lists and catalogs.

### [ColorPaletteDropdownControl](docs/color-palette-dropdown.md)

![ColorPaletteDropdownControl](.github/images/color-palette-dropdown.gif)

A dropdown color picker with a saturation/value square, hue bar and hex input.

### [FilePicker](docs/file-picker.md)

![FilePicker](.github/images/file-picker.gif)

An editable file path field with native browsing and existence validation.

### [FolderPicker](docs/folder-picker.md)

![FolderPicker](.github/images/folder-picker.gif)

An editable folder path field with native browsing and shared validation feedback.

### [StarRatingControl](docs/star-rating.md)

![StarRatingControl](.github/images/star-rating.gif)

A five-star rating control with hover preview, keyboard stepping and localizable text.

### [RichTextEditor](docs/rich-text-editor.md)

![RichTextEditor](.github/images/rich-text-editor.gif)

A rich-text editor for bold, italic, underline, strikeout and bullets with undo and RTF read/write.

### [SkyGrid](docs/sky-grid.md)

![SkyGrid](.github/images/sky-grid.gif)

A compact table with a fixed header, virtualized rows, inline editors and validation classes.

### [DetailsListView](docs/details-list-view.md)

![DetailsListView](.github/images/details-list-view.gif)

A selectable list with a caller-supplied header and row template for details panes.

### [BrowserItemsView](docs/browser-items-view.md)

![BrowserItemsView](.github/images/browser-items-view.gif)

A browser-style item view with tiles, icons, list and details layouts, column controls and inline rename.

### [VirtualizingWrapPanel](docs/virtualizing-wrap-panel.md)

![VirtualizingWrapPanel](.github/images/virtualizing-wrap-panel.gif)

A virtualizing panel that wraps items and reflows them as the available size changes.

### [PropertiesList](docs/properties-list.md)

![PropertiesList](.github/images/properties-list.gif)

A two-column property table with hints, copy support and optional in-place value editing.

### [OperationLogViewer](docs/operation-log-viewer.md)

![OperationLogViewer](.github/images/operation-log-viewer.gif)

A log panel with timestamped severity rows plus Copy and Clear actions.

### [AsyncThumbnailImage](docs/async-thumbnail-image.md)

![AsyncThumbnailImage](.github/images/async-thumbnail-image.gif)

An image that loads thumbnails asynchronously for visible items and cancels stale requests.

### [MediaPreviewPane](docs/media-preview-pane.md)

![MediaPreviewPane](.github/images/media-preview-pane.gif)

A preview and metadata surface for images, text previews, availability states and typed fields.

### [CircularProgress](docs/circular-progress.md)

![CircularProgress](.github/images/circular-progress.gif)

A ring-shaped progress indicator driven by a value, minimum and maximum.

### [TreeViewFocus](docs/tree-view-focus.md)

![TreeViewFocus](.github/images/tree-view-focus.gif)

Helper methods that find and focus TreeView items, including virtualized ones.

### [ContentDialog](docs/content-dialog.md)

![ContentDialog](.github/images/content-dialog.gif)

Shows caller-provided content in an application-modal window with a close callback.

### [QuestionDialog](docs/question-dialog.md)

![QuestionDialog](.github/images/question-dialog.gif)

An application-modal prompt with configurable buttons, icons, details and localized labels.

### [ModalStoragePicker](docs/modal-storage-picker.md)

![ModalStoragePicker](.github/images/modal-storage-picker.gif)

Wraps native file and folder pickers so the owning window stays unavailable while they are open.

### [VirtualFileDragDrop](docs/virtual-file-drag-drop.md)

![VirtualFileDragDrop](.github/images/virtual-file-drag-drop.gif)

Exports virtual files from a window by writing content only when a drop target accepts the file.

## Testing & Quality

```sh
dotnet restore SkyCD.UI.Components.slnx --locked-mode
dotnet format SkyCD.UI.Components.slnx --verify-no-changes --no-restore --verbosity minimal
dotnet test SkyCD.UI.Components.slnx -c Release --no-restore
dotnet pack src/SkyCD.UI.Components -c Release --no-build -o artifacts
test "$GITHUB_REF_NAME" = "v$(dotnet msbuild src/SkyCD.UI.Components -getProperty:PackageVersion)"
```

`.github/workflows/package.yml` ("Components package") runs those steps on one `ubuntu-latest` runner for pull requests, pushes to
`main` and `v*` tags, and installs the .NET SDK version it pins (there is no `global.json`). The last command runs only on a tag,
then `publish` pushes `artifacts/*.nupkg` to the SkyCD feed with `--skip-duplicate`. There is no SBOM or license-scan step.
`Directory.Build.props` sets `RestorePackagesWithLockFile`, both projects commit a `packages.lock.json`, and the `SkyCD.UI.Sounds`
reference is pinned to one exact release.

One test in `tests/SkyCD.UI.Standalone.Tests` asserts that `SkyCD.App.dll`, `SkyCD.Presentation.dll`
and `SkyCD.SDK.dll` are absent from the output folder, which is how the standalone claim in the first section is
enforced. `tests/SkyCD.UI.Standalone.Tests` holds 22 test methods: 7 `[AvaloniaFact]`, 14 `[Fact]` and one `[Theory]` with 8 `[InlineData]`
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
