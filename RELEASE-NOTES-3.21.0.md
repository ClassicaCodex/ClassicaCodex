# Classica Codex 3.21.0

English for the nine plays of Aristophanes that Perseus has only in Greek, Go to
Citation for whole footnotes, and a reader whose two pages stay on the same
passage.

**[Download for Windows](https://github.com/ClassicaCodex/ClassicaCodex/releases/latest)** —
`win-x64` for most PCs, `win-arm64` for Windows on Arm (not yet tried on an Arm
PC). Extract all of it and run `Classica Codex.exe`. Windows will show a blue
"Windows protected your PC" box on first run because the app isn't
code-signed; click More info, then Run anyway.

## If you already have a library

Two of the changes below reach your library only through Setup:

- **For Aristophanes,** run "Aristophanes in English: the nine plays Perseus has
  only in Greek".
- **For the corrected Homer,** run "Ancient Greek Texts" again, which downloads
  and reads all of those texts afresh. Your tags and bookmarks stay where they
  are.

Then run "Build Word Index" again. Until you do, an ordinary search finds nothing
in the texts you have just installed. After "Ancient Greek Texts", that is every
text in that step, not only Homer.

## Aristophanes in English

Perseus has English for two of the eleven plays, the *Clouds* and the *Birds*.
The other nine had none here beyond a few cited passages. A new Setup step adds
the *Acharnians*, *Knights*, *Wasps*, *Peace*, *Lysistrata*,
*Thesmophoriazusae*, *Frogs*, *Ecclesiazusae* and *Wealth* in the prose
translation the Athenian Society printed in 1912, now in the public domain. It
is about 1.2 MB, from Project Gutenberg.

- **Each play opens beside its Greek,** cited by the Greek line each speech
  starts at. Introductions, cast lists and footnotes are left out.
- **The line numbers are ours, not the book's,** which has none. A program
  matched the speeches to the Greek, and an AI (Claude) read the English against
  the Greek where that was unsure. Tried the same way on the *Birds*, which
  Perseus has numbered, 713 of 718 passages land on the same line and the other
  five within two. No classicist has checked them.
- **It is as frank about sex as Aristophanes is.**

## Go to Citation reads footnotes

Go to Citation (Ctrl+G) took only the citations that the Atlas of Ancient Myth
and the reports copy. It now takes references as books print them.

- **One reference,** such as `Thuc. 2.40.1`, `Pl. Resp. 514a` or
  `Cic. Off. 1, 7, 22`, shows its line, and Return opens it.
- **A whole footnote,** such as
  `Thuc. 2.40.1; cf. Hdt. 1.1, 5.3 and Pl. Resp. 514a–517a`, is listed reference
  by reference, each with its line. Return opens the one chosen and moves to the
  next. The window now stays open until you close it.
- **It knows** the abbreviations LSJ and Lewis & Short use and the longer forms
  modern books prefer, *id.* and *ibid.*, Stephanus and Bekker pages, and orators
  cited by speech.

Of 117 references tried against a full library, 107 opened the passage expected,
and five more opened it in an English translation. The last five opened the right
work at another passage, because the edition is numbered differently: Plautus and
Terence, Diogenes Laertius, and some page ranges in Plato and Aristotle.

## The reader

- **The two pages stay together.** They were paired row by row, so Greek verse
  beside prose English drifted apart: at *Iliad* 9.189 the translation was still
  at the start of the poem. They are now paired by citation. A translation in
  long paragraphs can still be some lines off.
- **A jump stops at the right passage.** Opening a search result, a citation or
  the last place you read sometimes left the passage off the page.
- **A jump highlights the passage on both pages,** as clicking a line already
  did.
- **Greek no longer reads from right to left.** One stray Arabic or Hebrew
  character could turn a whole edition around. 106 editions were affected in a
  library with the collections installed, most of them Galen, and a few of them
  English or German translations.
- **A work opens on a complete translation.** Where an AI translation covers only
  the passages other authors cite, and a complete translation in the same
  language is installed, the complete one now opens first.

## Murray's Homer

Murray's *Iliad* and *Odyssey* had lost the space after many commas and full
stops: "perish,because". About 3,800 are put back. The 18 that remain are in
the source files. See the top of these notes for how to get the corrected text.

## Also changed

- **Setup and Help describe the AI translations as they are now.** The set has
  grown to 314 whole Latin and Greek works, about 10.7 million words of English,
  beside the cited passages, and the download is about 32 MB. If you installed it
  before 7 December 2026, run "Classica Codex AI translations of texts with no
  published English" again to get the rest, and the word index after it.

## Known

- Some references do not open: biblical books in the Septuagint and the Vulgate,
  and authors that neither the dictionaries abbreviate nor your library holds.
- *Wealth* 128 has no English beside it, because Perseus numbers that line `NaN`.

## On the Mac and Linux

The Mac preview is still 3.16.3. It shares this app, so these changes reach it
with its next release.

2,038 tests, zero warnings.

The downloads are not code-signed, so if you would rather check one than trust it:

```
SHA-256  f719089f833bb742f63e25f803fb61d401cf926b4efa38357257c0ded887f091  ClassicaCodex-v3.21.0-win-x64.zip
SHA-256  4d2dc83134d76b5dc46702ff18edb5185d29bd67b57a5da920a94ec2137f336e  ClassicaCodex-v3.21.0-win-arm64.zip
```
