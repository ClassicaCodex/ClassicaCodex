# The Mac front end: how it is built, and how a Windows window comes across

`src/ClassicaCodex.Mac` is an [Avalonia](https://avaloniaui.net/) 12 front end
for macOS over the same libraries the Windows app uses. Everything that knows
what a passage, an edition or a lemma is lives in `ClassicaCodex.Core`,
`ClassicaCodex.Data` and `ClassicaCodex.Ingestion`, which target plain
`net10.0`; this project draws the windows.

## Building and running

```
dotnet build ClassicaCodex.Mac.slnf          # the Mac app, the shared libraries and their tests
dotnet run --project src/ClassicaCodex.Mac   # on a Mac
dotnet test tests/ClassicaCodex.Mac.Tests    # headless: runs on any OS
```

`ClassicaCodex.Mac.slnf` leaves out the WinForms projects, which do not build
on macOS. The Windows solution includes the Mac projects, so Visual Studio on
Windows builds them too - which means a change to a shared file that would
break the Mac breaks the Windows build first.

### A library to develop against

`tools/MacSampleLibrary` builds a small library with the setup wizard's own
ingestion code from sparse clones of Perseus and the lemma and dictionary
repositories - a few authors, both dictionaries, lemma data for those
authors. See the comment at the top of its `Program.cs` for the clone and the
command.

### Screenshots

The tests run the real app on Avalonia's headless platform with Skia
drawing, so a test can photograph a window exactly as it renders:

```
CC_SAMPLE_LIBRARY=/path/to/sample.db CC_SCREENSHOT_DIR=/tmp/shots dotnet test tests/ClassicaCodex.Mac.Tests
```

`CC_MAC_LOOK=1` (set by the tests) draws the unified title bar on a machine
that is not a Mac. Without `CC_SAMPLE_LIBRARY` the tests that need a library
return early; without `CC_SCREENSHOT_DIR` nothing is written.

## The layout of the project

| Folder | What is in it |
|---|---|
| `Shell/` | The main window: sidebar, reader panes, toolbar, menu bar, welcome page, tool gallery |
| `Features/<Name>/` | One folder per tool. Each has a `<Name>Feature.cs` with static entry points the shell calls |
| `Common/` | Shared building blocks: `FeatureWindow`, `Alert`, `TextPrompt`, `Files`, `ClipboardText`, `TableExport`, `Art`, `Glyphs` |
| `Platform/` | What differs by system: `Keychain`, `SecretService` and `WindowsKeyFile` behind `TranslationSettings` (API keys), `SpeechService` and `WindowsVoices`, `ScriptFonts`, `MacShell`, `SystemWords` |
| `Shared/` | Shims that let shared Windows files compile here (`WindowsShims.cs`) |
| `Theme/` | `Palette.axaml` (colours, fonts), `Styles.axaml` (classes), `Glyphs.axaml` (icons) |
| `Assets/Art/` | The Mac's painted artwork, and `ART-BRIEF.md`, the brief it is made to |

### Files compiled from the Windows folder

Some files in `src/ClassicaCodex.UI` are plain logic - no WinForms, no
`System.Drawing` - and the Mac compiles them where they are rather than
copying them: the reading position, linked panes, text size, node-kind
visibility, edition labels, which edition opens in which pane and what its
menu offers, the setup catalogue. They keep their
`ClassicaCodex.UI` namespace. The list is in `ClassicaCodex.Mac.csproj`.

A feature that needs another such file links it from a `.props` file in its
own folder (`Features/Stylometry/Stylometry.props`), which the project imports
by wildcard:

```xml
<Project>
  <ItemGroup>
    <Compile Include="$(MSBuildThisFileDirectory)..\..\..\ClassicaCodex.UI\Something.cs" Link="Shared\Something.cs" />
  </ItemGroup>
</Project>
```

Only a file with no Windows types in it. If one ever gains a `Form` or a
`Color`, the Mac build breaks, which is the point.

## Porting a Windows window

Read the Windows form first, all of it. The comments in this codebase carry
the reasons behind the behaviour - why a filter gives way to a jump, why a
count is an upper bound, why a line is italic - and a port that keeps the
behaviour and drops the reason will lose the behaviour the next time someone
touches it.

**Keep:** every control's purpose, every message and caveat (the windows are
careful to say what a result is not - "not proof of borrowing", "an upper
bound", "fiction"), every guard, every export. The repositories and services
the form calls are the same ones; call them the same way.

**Change:** what only existed because of WinForms - owner-drawing, DPI
arithmetic, row splitting, theme walks over the control tree. Avalonia does
those, and the code that did them goes.

**Make it a Mac window:** ⌘ shortcuts, sheets of controls rather than rows of
buttons where it helps, the palette's colours, the system font for chrome and
the reading fonts for text.

### Entry points

The shell never constructs a feature's window itself; it calls the static
methods in `Features/<Name>/<Name>Feature.cs`, whose signatures are fixed:
they are what the menus, the toolbar and the context menus are wired to.
Replace the body, keep the signature.

### Windows

Derive tool windows from `Common/FeatureWindow`. It gives:

- `OnNavigate(workId, textNodeId)` and `OnOpenWork(workId)` - the same two
  callbacks the Windows forms receive. Set them from the `IReaderHost`:
  `OnNavigate = host.NavigateToPassageAsync`.
- Escape and ⌘W close it.
- `ShowErrorAsync`, `ShowInfoAsync`.

Tool windows open modeless beside the reader (`window.Show(host.Window)`), so
the reader stays usable and a jump to a result is visible at once. A window
the Windows app keeps alive between openings (Search) does the same here.
Prompts and confirmations are modal (`await window.ShowDialog(host.Window)`).

Building controls in C#, as the Windows forms do, is the norm here; XAML is
fine where a layout is large and static. No MVVM framework.

Two things that differ from WinForms and have caught ports out:

- `TextBox.TextChanged` can arrive after the code that set the text has
  returned. A "has unsaved changes" flag set from it comes back on right
  after a load or a save. Compare the fields with what was last saved instead.
- An exception that escapes a click handler is caught by `CrashLog`, which
  logs it and shows the same "Something went wrong with that action" message
  as the Windows CrashReporter. That message is a safety net, not a design:
  catch the failures you expect and say what went wrong (`ShowErrorAsync`).

### The host

`Shell/IReaderHost` is what a feature may ask of the main window: navigate,
open a work, the open work, the work selected in the library, an author's
name, refresh the passage marks, reload the library or the open work.
`PassageContext` is a right-clicked passage with its edition, the edition
opposite it, which side it came from, and the pane's font.

### Look

Colours and brushes are resources, never literals:

| Key | Use |
|---|---|
| `Cc.Window`, `Cc.Page`, `Cc.PageHeader`, `Cc.Card`, `Cc.Panel` | Surfaces |
| `Cc.Ink`, `Cc.InkMuted`, `Cc.InkFaint` | Text |
| `Cc.Accent`, `Cc.AccentStrong`, `Cc.AccentSoft`, `Cc.OnAccent` | The bronze accent |
| `Cc.Rule`, `Cc.RuleStrong` | Borders and dividers |
| `Cc.Selection`, `Cc.SelectionInk`, `Cc.Hover` | Selection and hover |
| `Cc.Raised` | The chosen half of a switch, on `Cc.Hover` |
| `Cc.Gold`, `Cc.Verdigris`, `Cc.Lapis`, `Cc.Danger`, `Cc.Link` | Accents for charts, warnings, links |
| `Cc.SourceFont`, `Cc.TranslationFont`, `Cc.DisplayFont`, `Cc.MonoFont` | Font families |

In code: `control.Bind(Property, control.GetResourceObservable("Cc.Ink"))`
so the colour follows the appearance when it changes.

Style classes in `Theme/Styles.axaml`: text `display h1 h2 h3 section caption
muted faint warning source translation mono`; borders `page card panel notice
rule vrule`; buttons `toolbar accent link tile`; `TextBox.search`;
`ComboBox.edition`; `ListBox.reader`.

Icons: `Glyphs.Icon("Search")` or `{StaticResource Glyph.Search}`; the names
are in `Theme/Glyphs.axaml`. Painted tiles: `Art.Tile(tileKey, glyph, size)`,
which draws a medallion until Codex's painting for that key arrives.

### Dialogs, files, export

- `Alert.Info / Warn / Error / Confirm / Show` for MessageBox.
- `TextPrompt.Ask` for a line of text.
- `Files.SaveAsync / OpenAsync / FolderAsync` return plain paths.
- `ClipboardText.SetAsync(control, text)`.
- `TableExport.Attach(control, name, rows, selectedRows, notes)` gives any
  table the Windows right-click: copy, CSV, tab-separated, Excel - written by
  the same rules as Windows' `ResultExport`.

### macOS specifics

- API keys: `Platform.TranslationSettings` (same shape as Windows'; keys in
  the login keychain).
- Read Aloud: `Platform.SpeechService` (same shape as Windows'; uses `say`).
- Fonts for cuneiform, hieroglyphs, Hebrew, Arabic: `Platform.ScriptFonts`.
- Opening a URL, a file or a folder: `Platform.MacShell`.

### Linux specifics

The front end runs on Linux too, so a Mac word in the interface needs a Linux
one. Write the text the Mac way and pass it through `SystemWords.Say`, adding
the phrase to the table in `Platform/SystemWords.cs` if it is new: ⌘, the
Finder and the keychain are all there. The Help goes through the same table,
and `LinuxTests` fails on any Mac word left in a topic.

Keys are the same chords with Ctrl: test for `Meta` or `Control`, as
`PassageResults.IsCommand` does, not `Meta` alone. A key added to the menu bar
needs nothing more, since `BindMenuKey` also binds it on the window, where the
menu that a window draws won't answer it.

A system feature that has no Linux equivalent everyone has goes through
`SystemTools.Find`, and a missing tool turns off that feature alone.

### Windows specifics

`SystemWords` has a Windows column as well, so a new phrase needs both.
`WindowsTests` fails on any Mac or Linux word in the Windows column or left in
a Help topic.

Windows calls that need guarding are in classes marked
`[SupportedOSPlatform("windows")]`, `WindowsKeyFile` and `WindowsVoices`, which
are only reached behind `OperatingSystem.IsWindows()`. The analyzer enforces
it, so a call outside a guard is a build warning.

`%LOCALAPPDATA%\ClassicaCodex` is the classic app's folder too, so this app
reads and writes that app's files. Anything it writes there has to mean the
same to the classic app, which is still installed beside it. `WindowsTests`
compiles the classic `TranslationSettings` in to test the key file against it,
and `packaging/windows/smoke-test.ps1` runs the released classic app before,
during and after. On a Windows development machine the tests stay out of that
folder by way of `PreferencesFolder.UseInstead`.

[WINDOWS-PARITY.md](WINDOWS-PARITY.md) lists what the classic app does that
this one doesn't yet.

### Tests

One file per feature in `tests/ClassicaCodex.Mac.Tests/Features/`, with
`[AvaloniaFact]` tests that open the window against the sample library, drive
it, assert on what it shows, and call `Screens.Save(window, "name")`. A test
that writes to the library copies it first.

No test reaches the login keychain or the keyring of whoever runs it: `TestApp`
sets `Keychain.StoreInstead` to a store in memory before any test does. A run
starts with no API key, so a test that saves one clears it afterwards, and a
test that sets `StoreInstead` puts back what was there, never `null`. The one
test of a real keyring runs only where `CC_EXPECT_KEYRING` is set, as it is in
the Linux workflow.

Builds have zero warnings, and stay that way.
