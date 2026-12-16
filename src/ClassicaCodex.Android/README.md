# Classica Codex for Android tablets and phones

This is the Mac front end running on Android, as `src/ClassicaCodex.iOS` runs it on
an iPad. It is a proof of concept, not a product. Nearly all of its testing was in
Google's emulators. It has been set up and read on one real device.

It holds little code of its own. `ClassicaCodex.Android.csproj` compiles every file
in `src/ClassicaCodex.Mac` where it is, and the touch layer from the iOS project:
`PageHost.cs`, `PageWindow.cs`, `TouchGestures.cs`, `TouchTargets.cs`,
`TouchWords.cs` and the narrow layout in `Shell`. A change to any of those reaches
Android too. The iOS README explains them. What this project adds:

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
| `DeviceScreen.cs` | Keeps the screen on during a setup step. |
| `Tools/icon.swift` | Draws the launcher icon from the iPad's. |

The C# namespace is `ClassicaCodex.Droid`, because one called `ClassicaCodex.Android`
would hide Android's own.

A screen whose short side is under 600 points is called a phone, and anything else a
tablet. `SystemWords.Android.cs`, in the Mac project, rewords what the iPad says.

## Things that were not obvious

- **Fonts.** Android answers a font name it does not know with its sans serif, so a
  list of names ends at the first one missing. `MobileApp.UseAndroidFonts` gives one
  name for each face. `serif` is Noto Serif, which has polytonic Greek.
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

It is signed with the development key. A copy for other people needs a real one.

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

## What was not tested

- Any Android before 13, and the x86 package
- A phone held upright, or a tablet, that is not an emulator
- Read Aloud, saving an API key, AI requests, importing a file and the maps
- Choose Collections, beyond opening it
- Android ending the app during setup, or rebuilding its screen while the app runs,
  which loses the reader's place

## What is left

- Setup stops if Android ends the app. Long steps, such as the hour for Greek Lemma
  Data, need a foreground service.
- A release key, a Google Play listing, its data safety form and its AI content rules.
