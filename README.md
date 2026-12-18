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

<table>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/split-action-button.md"><b>SplitActionButton</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/split-action-button.md"><img src=".github/images/split-action-button.gif" alt="SplitActionButton" width="160" align="middle" /></a></p>
A two-part action button with a primary command and an optional split secondary command.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/expansion-item.md"><b>ExpansionItem</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/expansion-item.md"><img src=".github/images/expansion-item.gif" alt="ExpansionItem" width="160" align="middle" /></a></p>
A collapsible section that reveals its content when expanded, with a localized toggle tooltip.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/classic-toolbar.md"><b>ClassicToolbar</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/classic-toolbar.md"><img src=".github/images/classic-toolbar.gif" alt="ClassicToolbar" width="160" align="middle" /></a></p>
A desktop toolbar with buttons, separators, checkable toggles and dock dragging.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/status-bar.md"><b>StatusBar</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/status-bar.md"><img src=".github/images/status-bar.gif" alt="StatusBar" width="160" align="middle" /></a></p>
A window footer with status text, progress, MCP and network indicators.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/wizard.md"><b>Wizard</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/wizard.md"><img src=".github/images/wizard.gif" alt="Wizard" width="160" align="middle" /></a></p>
Installer-style wizard pages with Back, Next and Cancel navigation, progress pages and an optional dialog window.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/labeled-input.md"><b>LabeledInput</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/labeled-input.md"><img src=".github/images/labeled-input.gif" alt="LabeledInput" width="160" align="middle" /></a></p>
A labeled field wrapper with validation state, tooltip and an optional inline action control.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/labeled-text-box.md"><b>LabeledTextBox</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/labeled-text-box.md"><img src=".github/images/labeled-text-box.gif" alt="LabeledTextBox" width="160" align="middle" /></a></p>
A text box with a built-in label, tooltip and validation state.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/labeled-select.md"><b>LabeledSelect</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/labeled-select.md"><img src=".github/images/labeled-select.gif" alt="LabeledSelect" width="160" align="middle" /></a></p>
A labeled dropdown with search input, grouped options, multi-select and a clear button.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/multi-select-dropdown.md"><b>MultiSelectDropdown</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/multi-select-dropdown.md"><img src=".github/images/multi-select-dropdown.gif" alt="MultiSelectDropdown" width="160" align="middle" /></a></p>
A filterable multi-select dropdown that also works as a searchable icon picker.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/radio-choice-group.md"><b>RadioChoiceGroup</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/radio-choice-group.md"><img src=".github/images/radio-choice-group.gif" alt="RadioChoiceGroup" width="160" align="middle" /></a></p>
A labeled vertical group of radio buttons with exclusive selection.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/sky-numeric-up-down.md"><b>SkyNumericUpDown</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/sky-numeric-up-down.md"><img src=".github/images/sky-numeric-up-down.gif" alt="SkyNumericUpDown" width="160" align="middle" /></a></p>
A numeric input with spinner stepping, range limits and arrow key support.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/search-text-box.md"><b>SearchTextBox</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/search-text-box.md"><img src=".github/images/search-text-box.gif" alt="SearchTextBox" width="160" align="middle" /></a></p>
A text box with a search icon for filtering lists and catalogs.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/color-palette-dropdown.md"><b>ColorPaletteDropdownControl</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/color-palette-dropdown.md"><img src=".github/images/color-palette-dropdown.gif" alt="ColorPaletteDropdownControl" width="160" align="middle" /></a></p>
A dropdown color picker with a saturation/value square, hue bar and hex input.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/file-picker.md"><b>FilePicker</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/file-picker.md"><img src=".github/images/file-picker.gif" alt="FilePicker" width="160" align="middle" /></a></p>
An editable file path field with native browsing and existence validation.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/folder-picker.md"><b>FolderPicker</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/folder-picker.md"><img src=".github/images/folder-picker.gif" alt="FolderPicker" width="160" align="middle" /></a></p>
An editable folder path field with native browsing and shared validation feedback.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/star-rating.md"><b>StarRatingControl</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/star-rating.md"><img src=".github/images/star-rating.gif" alt="StarRatingControl" width="160" align="middle" /></a></p>
A five-star rating control with hover preview, keyboard stepping and localizable text.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/rich-text-editor.md"><b>RichTextEditor</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/rich-text-editor.md"><img src=".github/images/rich-text-editor.gif" alt="RichTextEditor" width="160" align="middle" /></a></p>
A rich-text editor for bold, italic, underline, strikeout and bullets with undo and RTF read/write.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/sky-grid.md"><b>SkyGrid</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/sky-grid.md"><img src=".github/images/sky-grid.gif" alt="SkyGrid" width="160" align="middle" /></a></p>
A compact table with a fixed header, virtualized rows, inline editors and validation classes.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/details-list-view.md"><b>DetailsListView</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/details-list-view.md"><img src=".github/images/details-list-view.gif" alt="DetailsListView" width="160" align="middle" /></a></p>
A selectable list with a caller-supplied header and row template for details panes.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/browser-items-view.md"><b>BrowserItemsView</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/browser-items-view.md"><img src=".github/images/browser-items-view.gif" alt="BrowserItemsView" width="160" align="middle" /></a></p>
A browser-style item view with tiles, icons, list and details layouts, column controls and inline rename.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/virtualizing-wrap-panel.md"><b>VirtualizingWrapPanel</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/virtualizing-wrap-panel.md"><img src=".github/images/virtualizing-wrap-panel.gif" alt="VirtualizingWrapPanel" width="160" align="middle" /></a></p>
A virtualizing panel that wraps items and reflows them as the available size changes.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/properties-list.md"><b>PropertiesList</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/properties-list.md"><img src=".github/images/properties-list.gif" alt="PropertiesList" width="160" align="middle" /></a></p>
A two-column property table with hints, copy support and optional in-place value editing.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/operation-log-viewer.md"><b>OperationLogViewer</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/operation-log-viewer.md"><img src=".github/images/operation-log-viewer.gif" alt="OperationLogViewer" width="160" align="middle" /></a></p>
A log panel with timestamped severity rows plus Copy and Clear actions.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/async-thumbnail-image.md"><b>AsyncThumbnailImage</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/async-thumbnail-image.md"><img src=".github/images/async-thumbnail-image.gif" alt="AsyncThumbnailImage" width="160" align="middle" /></a></p>
An image that loads thumbnails asynchronously for visible items and cancels stale requests.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/media-preview-pane.md"><b>MediaPreviewPane</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/media-preview-pane.md"><img src=".github/images/media-preview-pane.gif" alt="MediaPreviewPane" width="160" align="middle" /></a></p>
A preview and metadata surface for images, text previews, availability states and typed fields.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/circular-progress.md"><b>CircularProgress</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/circular-progress.md"><img src=".github/images/circular-progress.gif" alt="CircularProgress" width="160" align="middle" /></a></p>
A ring-shaped progress indicator driven by a value, minimum and maximum.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/tree-view-focus.md"><b>TreeViewFocus</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/tree-view-focus.md"><img src=".github/images/tree-view-focus.gif" alt="TreeViewFocus" width="160" align="middle" /></a></p>
Helper methods that find and focus TreeView items, including virtualized ones.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/content-dialog.md"><b>ContentDialog</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/content-dialog.md"><img src=".github/images/content-dialog.gif" alt="ContentDialog" width="160" align="middle" /></a></p>
Shows caller-provided content in an application-modal window with a close callback.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/question-dialog.md"><b>QuestionDialog</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/question-dialog.md"><img src=".github/images/question-dialog.gif" alt="QuestionDialog" width="160" align="middle" /></a></p>
An application-modal prompt with configurable buttons, icons, details and localized labels.
</td>
<td width="33%" valign="top">
<p align="center"><a href="docs/modal-storage-picker.md"><b>ModalStoragePicker</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/modal-storage-picker.md"><img src=".github/images/modal-storage-picker.gif" alt="ModalStoragePicker" width="160" align="middle" /></a></p>
Wraps native file and folder pickers so the owning window stays unavailable while they are open.
</td>
</tr>
<tr>
<td width="33%" valign="top">
<p align="center"><a href="docs/virtual-file-drag-drop.md"><b>VirtualFileDragDrop</b></a></p>
<p align="center"><img src=".github/images/component-spacer.png" alt="" width="1" height="120" align="middle" /><a href="docs/virtual-file-drag-drop.md"><img src=".github/images/virtual-file-drag-drop.gif" alt="VirtualFileDragDrop" width="160" align="middle" /></a></p>
Exports virtual files from a window by writing content only when a drop target accepts the file.
</td>
</tr>
</table>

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
