# Classica Codex for iPad and iPhone

This is the Mac front end running on an iPad or an iPhone. It is a test of whether a mobile
version is practical, not a product. It has been tested in the simulator and
installed on one real iPad.

It holds almost no code of its own. `ClassicaCodex.iOS.csproj` compiles every
file in `src/ClassicaCodex.Mac` where it is, so a change there reaches the iPad and the iPhone.
What it adds is what a device with no windows needs:

| File | What it does |
|---|---|
| `GlobalUsings.cs` | Sends `Window` and `TopLevel` to `PageWindow` for every shared file. This is why the 83 tool windows needed no changes. |
| `PageWindow.cs` | Offers the members of `Window` that the shared code uses. |
| `PageHost.cs` | The app's one view. Shows a tool as a full-screen page and a dialog as a card, and keeps both clear of the status bar. A jump to a passage brings the reader over the tool, which stays as it was, with a way back floating over the reader. A tool too wide for the screen scrolls sideways. |
| `WindowButtons.cs` | Finds the room the system's red, yellow and green buttons take in the corner of a window, on iPadOS 26 and later. `PageHost` moves a tool's Back past them and keeps a dialog below them. `Shell/MainWindow.Phone.cs` moves the toolbar past them, or below them in a window under about 440 points, and gives the sidebar a strip for them. |
| `TouchGestures.cs` | Selects the line under a long-press, because the line menu acts on the selected line. |
| `TouchTargets.cs` | Makes every control big enough for a finger, as styles added after the theme. |
| `TouchWords.cs` | Rewords the interface for a finger as it is shown, using `SystemWords.ForTouch`. |
| `Assets.xcassets` | The app icon, drawn by Codex from the Mac's `app-icon-1024.png`. The art runs to all four edges with no transparency and nothing important in the corners, because iOS cuts the rounded corners itself. `AppIcon` in the project file names it. |
| `Shell/MainWindow.axaml` | The Mac's main window with a page for its root, and 44-point toolbar buttons. |
| `MobileApp.cs`, `AppDelegate.cs` | Start the app, connect the two files below, settle the download folder and open the library in its Documents folder. |
| `DeviceShell.cs` | Opens links in the browser and folders in the Files app. A Mac does this by starting `open`, and iOS does not let an app start a process. |
| `DeviceKeychain.cs` | Keeps the API keys in the iOS keychain. |
| `DeviceSpeech.cs` | Read Aloud through the iPad's own voices, as a Mac starts `say`. |
| `PrivacyInfo.xcprivacy` | The privacy manifest Apple requires. It holds what the .NET runtime needs and declares that nothing is collected. |
| `DeviceScreen.cs` | Keeps the screen on during a setup step, because iOS suspends an app when the screen locks. |

On a first run the app offers Quick Start, which installs the Greek and Latin
classics, the dictionaries and the word index in one go, using about 2 GB, and
opens the Iliad. Everything else is under Setup. The arcade is off, the file
controls a device has no use for are hidden, and Harmony stays off the tool lists
until it has a public page. Saving an API key asks permission first, naming the
company, because a key is what lets anything be sent there.

The Mac code knows about the iPad in a few places:

- `Features/Research/ResearchFeature.cs` named `Avalonia.Controls.Window` in full,
  where an alias cannot reach it, and now does not.
- `MacDataFolder` keeps an iPad's downloads in `Documents/ClassicaCodexData`,
  whatever was saved before. The top of the app's container is read-only on a real
  iPad, though not in the simulator, and the container's path changes when the app
  is updated, so a saved path goes stale. The folder is left out of iCloud backups,
  and so is the library itself (`MobileApp.KeepLibraryOutOfBackups`): it is mostly
  texts Setup can fetch again, and Apple's storage rules keep those out.
- `MacShell.OpenInstead`, `Keychain.StoreInstead` and `SetupRunner.StayAwake` are
  filled in by `MobileApp`, because those files are also compiled for the Mac and
  cannot name the iOS SDK.
- `SetupRunner` fetches a step that clones through `GitHubArchiveFetchService`, in
  `ClassicaCodex.Ingestion`, because LibGit2 has no iOS library. It reads GitHub's
  archive of a repository as it arrives, and writes the same files by the same rules.
- `SystemWords` has a short table of what would be untrue on an iPad. Everything
  else there reads as it does on Linux. `ForTouch` also sees every line of every
  text in the reader, so it holds whole phrases of the interface and never a bare
  "click", which a translation can use.
- `MainWindow.OpenWorkAsync` brings the reader forward on a device, because a tool
  covers it and a jump would otherwise look as if nothing had happened.
- `SetupDataSourceCatalog.OnDevice`, which `MacDataFolder.OnDevice` reads and
  writes, leaves out Menota's Review & Import on an iPad. Download & Install does
  the whole step there, and a manuscript the app has no plan for is left out.

## On an iPhone

`UIDeviceFamily` in `Info.plist` lists the iPhone as well as the iPad. A build for
an iPad-only version must take the iPhone out again and delete
`obj/Release/net10.0-ios/ios-arm64/AppManifest.plist` first, because an
incremental build keeps the one it made before.

- `Shell/MainWindow.Phone.cs`, in this project, lays out the reader. Narrower than
  700 points the library is a page of its own with Done, and the reader shows one
  page at a time under an Original/Translation switch, with Bookmarks, Tags, Text
  Size and Appearance under More. A large iPhone on its side is wider than that and
  shows both pages. The same layout serves an iPad in a narrow Split View. The page
  switched to opens where the other was, matched by citation in
  `Shell/ReaderPageMatch.cs` in the Mac project, where the Mac tests reach it. A
  title, heading or speaker's name stands for the passage below it, so the top of
  one page opens the top of the other. A line chosen on one page is chosen on the
  hidden one by citation too, and pages side by side keep together the same way.
  `Shell/PassagePairing.cs`, beside it, says which passage goes with which where
  the two editions are cut up differently.
- `ReaderPane.OpenAt` lays a page out before it scrolls, as one that was hidden has
  nothing yet to scroll. Turning a phone changes what is at the top of both pages,
  which `PagesAreRearranging` keeps from counting as scrolling.
- `Common/Compact.cs`, in the Mac project, holds the rule the tools follow: compact
  on an iPhone at any width, and on an iPad narrower than 600 points. Search, Help,
  Setup's choice, Choose Collections, Quick Start, Concordance, Word Study, Tags,
  Compare Translations, Collate Editions, Create Translation, Translate It
  Yourself, Export Passage, Alphabet, Timeline, Places Map, Myth Network and All
  Tools rearrange for it.
- The three that draw give the drawing the screen, and what sat in a column
  beside it takes its place when tapped, with a way back: an author's works in
  the Timeline, a place's passages in the Places Map, a tag's passages in the
  Myth Network. The Timeline's names take 130 points rather than 220 and its
  axis marks fewer years. The Places Map opens at three times the whole map on
  the Aegean, keeps the kinds of place behind a button under the zoom buttons,
  and keeps a place's objects behind a link so its passages have the room. The
  Myth Network keeps its settings and legend behind a button beside Shapes.
- Every other tool keeps its desktop layout and scrolls sideways, as on a small
  iPad. That includes Stylometry and the research tools.
- A drawing that runs into an exception leaves the whole screen undrawn, and the
  app looks frozen, because the error handler marks the exception handled. A
  hand-drawn chart must draw at any width: `Math.Clamp` throws when its upper
  bound falls below its lower one, as it did in the Timeline on an iPhone.
- `SystemWords.ForThisDevice` says iPhone and iOS on a phone where the text was
  written for the iPad.

## Building it

The project is not in `ClassicaCodex.sln`, because building it needs the .NET iOS
workload and that would break the build for anyone without it. The workload
cannot be installed into the system .NET without an administrator password, so
this was built with a private copy of the SDK in `~/.dotnet-mobile`:

```bash
export DOTNET_ROOT="$HOME/.dotnet-mobile" DOTNET_MULTILEVEL_LOOKUP=0 PATH="$HOME/.dotnet-mobile:$PATH"
```

```bash
dotnet workload install ios
```

```bash
dotnet build src/ClassicaCodex.iOS
```

The app is built to `bin/Debug/net10.0-ios/iossimulator-arm64/ClassicaCodex.Mac.app`.

Delete `bin` and `obj` in this folder after a package or target framework
changes, for example after merging `main`. An incremental build can keep the old
native code beside the new DLL, and the app then quits at launch with `Failed to
load AOT module ... doesn't match assembly` in the system log.

The workload asks for Xcode 27.1 exactly, so `ValidateXcodeVersion` is off in the
project for the sake of Xcode 27.2. On November 7, 2026 the private SDK was 10.0.403
(runtime 10.0.14, a security release) with iOS workload 27.1.10018, the newest
Microsoft had published; there was no workload for Xcode 27.2 yet. Apple does not
look at the workload. Its rule since April 28, 2026 is only that an upload is built
with Xcode 26 or later against the iOS 26 SDK or later, which Xcode 27.2 meets. When
a workload for the installed Xcode appears, update to it and turn the check back on.

## Giving it a library

The app reads `classicacodex.db` from its Documents folder, and shows the
no-library page if the file is not there. Create a New Library makes that file
without asking where, because the app would not find one anywhere else, and goes
on to Setup.

To test with a full library instead, in the simulator, run the app once so it has
a folder, and then clone a library into it. On APFS a clone takes no extra disk
until one of the copies changes, and the app can only write to its own copy:

```bash
cp -c ~/Documents/classicacodex.db "$(xcrun simctl get_app_container booted com.skirnirstudios.classicacodex data)/Documents/"
```

## Putting it on a real iPad

The iPad needs Developer Mode on and to be paired with the Mac. A team
provisioning profile that includes the iPad is enough to sign the app. The
signing details go on the command line, so nobody's identity is in the project.
This is a full ahead-of-time build and takes about 10 minutes:

```bash
dotnet build src/ClassicaCodex.iOS -c Release -r ios-arm64 "-p:CodesignKey=Apple Development" "-p:CodesignProvision=iOS Team Provisioning Profile: *"
```

Find the iPad's identifier, and then install the app and copy a library to it.
Over a home network the 3.4 GB library took about 10 minutes:

```bash
xcrun devicectl list devices
```

```bash
xcrun devicectl device install app --device <identifier> src/ClassicaCodex.iOS/bin/Release/net10.0-ios/ios-arm64/ClassicaCodex.Mac.app
```

```bash
xcrun devicectl device copy to --device <identifier> --domain-type appDataContainer --domain-identifier com.skirnirstudios.classicacodex --source ~/Documents/classicacodex.db --destination Documents/classicacodex.db --user mobile
```

## What was tested

On a real iPad Pro 13-inch (M4), the app installs, opens a full library and stays
running. A throwaway copy of the app, running the same code, also showed this on
that iPad:

- The download folder moving to Documents, off a bad path saved by an earlier
  build, and its exclusion from backups
- Saving, reading, replacing and removing a key in the keychain
- World Map, The Arabian Nights and Aquinas in Setup, downloaded and ingested
- All 11 steps that clone, followed by the word index, from an empty library in
  about 31 minutes, on a home connection. That is 8.8 GB of downloads and a 2.9 GB
  library of 3,747 works and 2.15 million passages. The app had 4.9 GB of memory
  available to it, and never less than 4.4 GB. Edition by edition, the six main
  collections match a library built on a desktop
- An error in an action going to the log, with the app still running
- A link handed to iOS, which accepted it, and the Files app reported as reachable
- By hand: a jump from Search, the API key link, an export saved to iCloud Drive,
  and real Gemini requests: Let AI Suggest a New Project, Translate on one passage,
  and Create Translation on a short work

Everything below was tested in the iPad simulator, against a full library of
3.4 GB:

- Opening the library, the library tree, and the reader in both orientations and
  both themes
- Touch scrolling, and a long-press for the line menu
- Word Study, with the parse, the LSJ entry and the occurrences
- Search across the whole library
- Dialogs, tested with Bookmark, and typing Latin and pasting Greek into a text box
- The API key links opening Safari, and Show in Files opening the Files app
- A key saved in Settings surviving a reinstall, and then being removed
- Steps run from Advanced Setup, and from Guided Setup starting with no library:
  Create a New Library, install a step, and the work appears in the library
- A first run from an empty app: Quick Start took about 10 minutes in a debug build
- The on-screen keyboard, with a dialog staying clear of it in landscape
- The permission question for AI, refused and allowed
- A double-tap on a search result, the passage highlighted in the reader, and the
  way back to the results as they were
- Long-press menus in Search, swiping a table, and exporting passages
- The Myth Network's portraits, bundled as they are: the iOS build otherwise
  runs PNGs through Apple's pngcrush, whose output Skia cannot draw
- Git and the archive fetch compared on four real repositories, on a Mac: all
  2,568 files identical, and the archive about ten times faster
- Greek, Arabic, Hebrew, Egyptian hieroglyphs and cuneiform, all with the
  system's own fonts
- Text sizes from 11 to 28 points, in Greek, English and wrapped cuneiform
- The Menota step from an empty folder: Download & Install fetched the 91
  manuscripts and the entity table, and imported them all with the plans that
  come with the app, with nothing to review
- Menota's medieval marks drawn with Junicode, which comes with the app
  (`BundledFonts`), in a diplomatic text in the reader. Without it, 7% of Menota's
  lines showed boxes for the private-use characters no system font draws. Medieval
  Hands now sets its transcriptions in the same Junicode, which a test checks; it
  has not been looked at on screen

In the iPhone simulators, an iPhone 17 Pro with a small library and an iPhone 17
Pro Max with the full one:

- The reader in portrait, with the Original/Translation switch, and on its side
  with both pages; the library as a page of its own
- Search for a word across the whole library, every row showing the match
- Word Study on a line of the Aeneid, with the metre, the Lewis & Short entry and
  the occurrences, the page no wider than the screen
- The Concordance, with the tapped line's source and citation below the results
- Help, Setup's choice, Choose Collections, Export Passage, Alphabet and All Tools
- The same windows on an 11-inch iPad, unchanged

In a window on the 11-inch iPad simulator, on iPadOS 26.5, from the smallest the
system allows (375 by 486 points) to one about 1,025 by 740: Library,
Back and Forward, the Library/Tools switch, a tool's Back and a dialog, all clear of
the window buttons. Nothing earlier or later than 26.5 has been tried in a window.

A sweep opens every window it can reach, in both orientations of an 11-inch iPad.
It reached 79 of the 82 window classes with no crashes, and none took more than
0.7 seconds. Controls under 30 points fell from 377 of 1,058 to under a tenth. The
sweep mostly opens windows and looks at them, and it fills the research windows
from a blank project, so it says little about using them. It is not in the
repository.

## What does not work yet

- **A word wider than a pane splits across two lines.** This happens at the largest
  text sizes with the sidebar open on a smaller iPad.
- **Most tools have been opened and not used.** A tool laid out for a desktop
  window fits now, but few of the buttons inside have been pressed. Five windows
  need a live session to reach, and the translation workbench needs a translation
  under way.
- **Typing on iOS's own Greek keyboard has not been tried.** Search ignores
  accents, so it should not need polytonic input, but nobody has checked.
- **A setup step stops if the app leaves the screen.** The screen is kept on while
  one runs, but iOS suspends an app that is switched away from, and a step does
  not resume. It has to be run again.
- **Ptolemy's Harmony is not on iPad.** The pages in `src/ClassicaCodex.UI/Pages` are
  not bundled, because another app cannot read a file inside this one. Antikythera
  and Ptolemy's Cosmos open from the studio's site instead, so they need the
  internet. Harmony has no public page yet. When it has, add its address to
  `ProjectLinks` and pass it to the card, as `AntikytheraCard` does.
- **The widest tools scroll sideways on an iPhone.** Stylometry and the research
  tools were built for a desktop window and work on a phone only by scrolling.
- **Only an M4 iPad has run Setup.** A smaller iPad has less memory and a slower
  processor, and nobody has tried one.
- **The downloads stay on the device after they are installed**, which leaves
  8.8 GB beside the library. Whether Setup still needs them has not been checked.
