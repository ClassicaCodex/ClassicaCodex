# Classica Codex for Android tablets and phones

This is the Mac front end running on Android, as `src/ClassicaCodex.iOS` runs it on
an iPad. It is being made ready for Google Play as version 1.0 and has not been
published. Nearly all of its testing was in Google's emulators. It has been set up
and read on one real device.

It holds little code of its own. `ClassicaCodex.Android.csproj` compiles every file
in `src/ClassicaCodex.Mac` where it is, and the touch layer from the iOS project:
`PageHost.cs`, `PageWindow.cs`, `CardScroller.cs`, `TouchGestures.cs`,
`TouchTargets.cs`, `TouchWords.cs`, `TouchNames.cs`, `AiReports.cs` and the narrow
layout in `Shell`. A change to any of those reaches Android too, but a new file there
has to be added to this project by name. The iOS README explains them. What this
project adds:

| File | What it does |
|---|---|
| `AndroidApp.cs` | Starts before any screen: makes the Documents folder and puts the bundled files where the shared code looks. |
| `MainActivity.cs` | The one screen. Keeps the Back button from Avalonia, which took it for Escape as well. |
| `MobileApp.cs` | Starts the app and connects the files below. Decides what Back does, and names Android's fonts. |
| `OpenMenus.cs` | Lets Back close an open menu before anything else. |
| `DeviceFolders.cs` | Where the app keeps its files: `files/Documents`, laid out as on an iPad. |
| `LibraryFolderProvider.cs` | Shows that folder in the Files app as Classica Codex. |
| `BundledFiles.cs` | Copies the notices and Figures out of the package, once for each install. |
| `DeviceShell.cs` | Opens links in the browser and folders in the Files app. |
| `DeviceKeystore.cs` | Keeps the API keys, encrypted with a key held by Android's Keystore. |
| `DeviceSpeech.cs` | Read Aloud through the device's own voices, offline ones only. |
| `DeviceScreen.cs` | Knows which long steps are running, and keeps the screen on for them. |
| `WorkService.cs` | Keeps those steps going with the app off the screen, under a notification. |
| `DeviceMail.cs` | Opens an email with a report of something an AI wrote. |
| `Tools/icon.swift` | Draws the launcher icon from the iPad's. |
| `Tools/release.sh` | Builds and signs the bundle and the package for other people. |

The C# namespace is `ClassicaCodex.Droid`, because one called `ClassicaCodex.Android`
would hide Android's own.

A screen whose short side is under 600 points is called a phone, and anything else a
tablet. `SystemWords.Android.cs`, in the Mac project, rewords what the iPad says.

## Things that were not obvious

- **Fonts.** Android answers a font name it does not know with its sans serif, so a
  list of names ends at the first one missing. `MobileApp.UseAndroidFonts` gives one
  name for each face. `serif` is Noto Serif, which has polytonic Greek.
  Even "serif, serif" comes out sans serif, so join faces with `ScriptFonts.Join`.
- **Margins.** Android reports its bars before Avalonia knows the screen's density,
  so the first answer is too large. `PageHost` asks again when the page has its size.
- **The strips behind the clock and the Home bar.** Android 15 gives an app the whole
  screen and an earlier one has to be asked, or it colours the strips itself and
  reports every control to a screen reader too high, by the height of the top one.
  Avalonia asks by calling the bars translucent, which Android answers with a grey
  over each, so `MainActivity.ClearBars` takes that off again.
- **Back.** The button sends a key and a swipe does not, so test both. With nothing
  left to close, the app steps aside as it does for Home. Letting Android end the
  screen lost the reader's place.
- **The paper texture** has to be fitted to its tile. It was drawn in screen pixels,
  which left bare strips at any density but 2.
- **Long steps.** Setup, the word index and a whole translation run under a foreground
  service, so they go on with the app off the screen, the screen off, or the app
  swiped away. Android shows the notification for one about ten seconds late, and
  drops it if it is posted before the reader has allowed notifications, so
  `MainActivity` posts it again once they have. Android 15 ends this kind of service
  after six hours in a day with the app off the screen. Some makers stop background
  apps whatever the app does.
- **Reporting AI text.** Google Play wants apps that write with AI to let the reader
  report what was written without leaving the app. The Report button is on any page
  that has had an answer from Gemini, and in the line menu of an AI translation. The
  iPad compiles the same files, and has no button because it does not call
  `AiReports.Install`.
- **Voices.** Google's are named by codes such as `en-us-x-iol-local`, and the first
  in the list is Albanian. Until the reader chooses one, the app uses the device's
  own, or an English one if that needs a connection.
- **LibGit2** is left out. Its Linux files were being packed and cannot run here.

## Building it

The project is not in `ClassicaCodex.sln`, because it needs the .NET Android
workload. It uses the private SDK that the iOS project uses, and the Android SDK in
`~/Library/Android/sdk`.

The iOS and Android workloads move together. Always give the version: without one,
installing Android also moved the iOS tools to a release whose builds need a scene
manifest the iPad app does not have.

```bash
export DOTNET_ROOT="$HOME/.dotnet-mobile" DOTNET_MULTILEVEL_LOOKUP=0 PATH="$HOME/.dotnet-mobile:$PATH"
```

```bash
dotnet workload install ios android --version 10.0.403
```

```bash
dotnet build src/ClassicaCodex.Android -c Release -r android-arm64 -p:AndroidSdkDirectory="$HOME/Library/Android/sdk" -p:JavaSdkDirectory="$(/usr/libexec/java_home)"
```

Install the Release package. A Debug one leaves the code out and expects the build
tools to send it separately, so it does not work when installed by hand:

```bash
~/Library/Android/sdk/platform-tools/adb install -r src/ClassicaCodex.Android/bin/Release/net10.0-android36.0/android-arm64/com.skirnirstudios.classicacodex-Signed.apk
```

It is signed with the development key, so it cannot be updated by a released copy, or
the other way round: uninstall one first, which removes its library.

### For release

```bash
CC_ANDROID_SIGNING="/path/to/the/upload/key/folder" src/ClassicaCodex.Android/Tools/release.sh
```

The folder holds `upload-key.p12` and `upload-key-password.txt`, and stays out of Git.
The script writes a bundle for Google Play and a package to install by hand, both for
arm64 and x86, to `release/android`. Raise `ApplicationVersion` in the project for
every upload, and `ApplicationDisplayVersion` for a version readers will see.

## What was tested

On December 15, 2026, in Android 16 emulators on a Mac: a 2560 × 1600 tablet with
4 GB of memory and a 1080 × 2400 phone with 2 GB.

On both:

- Quick Start from an empty library, in under 13 minutes: 160 authors, 1,178 works,
  1,185,221 passages. An emulator has the Mac's processor, so expect a real device to
  take longer. It uses about 2.2 GB of space. The most memory seen was 614 MB
- The Iliad in Greek and in translation, the library tree, the author filter with the
  on-screen keyboard, and a line's menu by touch and hold
- Installing a newer build over an older one, which kept the library
- No errors in the app's own log

On the tablet: both orientations, Search, returning to the same line after Home and
after Back, a PDF and text export, and Show in Files.

On the phone: dark mode, landscape, Word Study's offer to fetch its data, and
switching between Original and Translation after a line is tapped, in the Iliad and
the Agamemnon.

The package is 115 MB, and its native libraries are aligned for 16 KB pages.

On December 16, 2026, on an AYN Thor, a handheld with Android 13 and a screen of
832 × 468 points, held sideways: it installs, opens in under two seconds, and shows
the welcome page, All Tools, the sidebar and Settings, light and dark. Back, the
on-screen keyboard, and leaving the app and returning all work.

Quick Start there took under 11 minutes on Wi-Fi and power, with no more than 585 MB
of memory seen, and the same 160 authors and 1,178 works. With the library, in light
only: the Iliad and the Aeneid, the author filter, a line's menu, a search and a
result opened from it, Back to Search, Cited in the Dictionaries, the inquiry window,
Word Study's offer, and reopening at the same line after the app was stopped. Sideways,
the on-screen keyboard covers the list being filtered until it is put away.

On December 17, 2026, on a new Android 16 phone emulator with 2 GB of memory:

- Quick Start finished in under nine minutes with the app left, the battery unplugged,
  the screen off and the phone forced into its deepest sleep. The notice that it had
  ended opened the finished page
- Choose Collections: the AI translations and the Latin lemma data, the second with the
  app swiped away and reopened part way
- Every tool in the list opened without a fault. Morphology Search, Compare Saved Runs,
  Medieval Hands and the Research Bench are wider than a phone and scroll sideways
- Read Aloud, a place on the map and its passages, and a bibliography imported from
  Downloads
- Made-up text saved as an API key: it was stored encrypted and was there after a restart
- Reporting a line of an AI translation, as far as Gmail opening. Nothing was sent
- The reader kept its place with the app swiped away and reopened

The signed release package, installed on that phone with nothing of the app on it, set
itself up with Quick Start in about nine minutes. A newer one installed over it kept
the library and the place. With Latin Lemma Data added, Word Study gave the forms and
the dictionary entry of a word in the Aeneid.

On the tablet: the Iliad, Search, Concordance, the Places Map with the coastlines
added, and the Timeline. Android once said the app was not responding there, half a
minute after the tablet had started, with two emulators running and a library being
set up in the other. The trace had the app waiting for Android itself. Later starts
there took two to four seconds without a fault.

## What was not tested

- Any Android before 13, and the x86 package, which this Mac cannot run
- A phone held upright, or a tablet, that is not an emulator
- AI requests, which need a real key, and so the Report button on their answers
- A report as it looks in an email app with an account
- A screen reader itself. Its names for the buttons and rows were read from Android

## What is left

- With a page open, Android is still told about the controls on the page behind it, so
  a screen reader may step through both
- The Google Play record, its forms and the first upload to its internal test track.
  The pictures for it are in `docs/google-play`
- The privacy and support pages speak only of the iPad
