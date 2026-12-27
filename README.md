# Classica Codex

A desktop reader and research tool for the [Perseus Digital Library](http://www.perseus.tufts.edu/) — the Greek and Latin classics (plus optional Post-Classical Greek and the Renaissance authors who reworked the classics in English), their translations, dictionaries, and the linguistic data that makes searching them work properly. Also, Menota documents can be manually added, and the Reference Corpus of Middle High German, the Old French chansons de geste, Dante's annotated Commedia, the Egyptian Pyramid Texts, the Thesaurus Linguae Aegyptiae's Egyptian texts, some 840 Greek and Latin curse tablets and 500 Greek and Coptic magical papyri each install from the setup wizard. All of them are new and still a bit experimental. Alongside them is **Medieval Hands**: 313 manuscripts from CATMuS-Medieval, each line photographed beside its transcription, in its own window rather than the reading library.

Everything is fetched once and kept in a database on your own machine, so after
setup the reading, the searching and the research all happen locally — no tab,
no waiting on a server. Two things still reach out, and only when you go looking
for them: the Places Map fetches an object's photographs live from Perseus when
you click a place that has any, because the catalogue is downloaded but the
images never are; and the optional AI features send what you select to Anthropic
or Google, and your search terms to Crossref. Leave both alone and the app opens
no connection at all. The classical core is 159 authors and 1,221 works; with
every optional collection installed it comes to about 850 authors, 9,700 works
and 4.5 million lines, with 446,000 dictionary entries and a million inflected
forms alongside them.

Built as a personal project, for reading and researching the classics more closely than a browser tab really allows.

Why did it start as a Windows Forms application? 
This was just my personal preference for development. 
Since 3.17.0, Windows runs the same app as the Mac, so there is one interface everywhere. The classic Windows Forms app is still in the repository, but it is no longer the download.

## Download

The latest Windows release is on the
[Releases page](https://github.com/ClassicaCodex/ClassicaCodex/releases/latest):
`win-x64` for most PCs, `win-arm64` for Windows on Arm. Extract it, run
`Classica Codex.exe`, and the setup wizard does the rest — see
[Getting started](#getting-started) for what to expect, including the Windows
security warning you'll hit on first run.

If you used the classic Windows app, 3.17.0 opens on your library at the
passage you left, with your settings — see
[Coming from the classic Windows app](#coming-from-the-classic-windows-app).

The Mac version is in preview:
[Classica Codex for Mac 3.16.3](https://github.com/ClassicaCodex/ClassicaCodex/releases/tag/mac-v3.16.3).
There is a disk image for Apple silicon and one for Intel. Open the one for
your Mac and drag the app into Applications — see [On a Mac](#on-a-mac).

## Read the original beside the translation

Both panes scroll together, by citation: line 500 of the Greek brings up the
passage of the translation it is in. Switch the linking off to read them at
different places. The library tree on the left is every author you've installed.
It reopens on the passage you were last reading.

<img width="900" alt="Plato's Critias in Classica Codex 3.17.0 on Windows: the Greek on the left, R. G. Bury's translation on the right, and the library in the sidebar" src="docs/images/reading-side-by-side.png" />

## Click a word and get the answer, not a search box

The thing that actually slows reading down is meeting a word and not being sure
what part of speech it is or what headword to look up. Right-click any line for
this: the words in it, the dictionary headwords the form could belong to,
the full Lewis & Short or LSJ entry, every attested form of the word, and every
other place it occurs in the library.

Where a form is genuinely ambiguous it says so and shows all the candidates,
rather than picking one and being quietly wrong — `nostra` is ablative feminine
singular and nominative neuter plural, and you get both. For Latin verse it also
scans the line and marks the syllables the metre settles.

**If you set up a Latin library before 3.7.2, re-run the Latin Lemma Data step**
(about six minutes). Until 3.7.2 the full Latin parse was read out of the source
files and then discarded, so Latin words showed only a part of speech — no case,
number, tense or mood — and a Latin morphology search could not match one.

<img width="900" alt="Word Study on Aeneid 6.851: the word regere selected and marked by the metre as elided, rego offered as its headword with the Lewis and Short entry showing, 104 attested forms, and occurrences across every text" src="docs/images/word-study.png" />

## Know what vocabulary a work actually needs

Every headword in a work, ranked by how much of the text it accounts for, with a
running total — so you can see that the top 415 words get you through half the
*Aeneid* and the top 2,179 get you to four fifths. Counted from the text in
front of you rather than from a general frequency list, and honest about the
share it cannot cover: a form that could belong to more than one headword is
marked, because its count is an upper bound.

<img width="800" alt="Core vocabulary for Virgil's Aeneid: 63,674 running words from 13,959 headwords, the top 415 reading half the work and the top 2,179 four fifths, ranked by frequency with a running total" src="docs/images/core-vocabulary.png" />

## Search the whole library at once

By word or phrase, narrowed by author, language, era, collection, or your own
tags. The default whole-word search matches past the spelling as well as the
word: accents and breathings, all three shapes of sigma, and both halves of
Latin u/v and i/j — so an unaccented Greek word finds the accented form, and
`iustitia` finds the editions that print `justitia` too. Counts are of the
whole library rather than of the page, so "how often, and where" is a question
it can actually answer. Results export, and the last ten searches are kept with
all their filters.

<img width="900" alt="Searching the library for uirtus in Latin: 5,767 matches across 878 documents, shown one row per document with Cassiodorus, Hilary of Poitiers and Lactantius at the top" src="docs/images/search.png" />

## Concordance

Every occurrence of a word in its context, aligned down the middle — the printed
concordance's one genuinely irreplaceable trick, which is that you can read down
the column and see the shape of a word's use. The keyword column shows the word
as each edition prints it, so searching `uirtus` lines up `virtus`, `uirtus` and
`Virtus` together rather than making you pick one.

<img width="900" alt="A keyword-in-context concordance for uirtus: 5,900 lines in 913 works by 251 authors, with left context, the word as each edition prints it, right context and source in aligned columns" src="docs/images/concordance.png" />

## Find where a line is reused

Give it a passage and it ranks the rest of the library by shared rare words.
Not proof of borrowing — candidates worth a human look, and it says so on the
window. Asked about *Aeneid* 6.851 it turns up Proba's *Cento Vergilianus*
rebuilding the line almost verbatim, along with Lucretius, Cicero and Livy.

There is a cross-language version of the same idea, for finding where a Latin or
English passage is reworking a Greek original, and a Reception Tracker that
sorts the hits by whether their author came before or after.

<img width="900" alt="Intertextual echoes of Aeneid 6.851, ranked by shared rare words: James I's Basilikon Doron, Augustine's City of God and the Historia Augusta share five, and Proba's Cento rebuilds the line a little further down" src="docs/images/intertextual-echoes.png" />

## See who quoted a line

Quotations in later authors are the indirect tradition: the testimonia a
critical edition prints, and the evidence for who read what. A line that later
authors quote carries a “ at its end. Right-click it and choose **Quoted By…**:
the quoting passages, earliest author first, each with the quoter's wording set
against the edition's and the words that differ marked, and a jump to the
quoting passage that Back returns from. In the quoting passage the quoted words
are underlined, and clicking them goes back to the line.

<img width="900" alt="Quoted By for Terence, Andria 68 (obsequium amicos, veritas odium parit): twelve quoting passages in Lactantius, Jerome and later writers, each with the quoter's words above the edition's and the search that found it" src="docs/images/quoted-by.png" />

**Where the links come from.** Two machine searches, run over the library, and
checked by no one:

- **Testimonia** looks for an author named beside a word of citing (*ut ait
  Vergilius*, ὡς Πλάτων φησίν), then for the named author's passage that shares
  at least two four-word runs with the 30 words either side of the name. Greek
  and Latin; most of its 18,583 links are the Fathers quoting scripture, then
  Homer, Plato and the rest. In each of two development samples of 40 of its
  citations, 37 were genuine. Those samples judged the citation; the line it was
  matched to was spot-checked, not sampled.
- **Afterlives** matches Latin quotations of the classics in the Patrologia and
  CSEL by shared rare words and by runs of consecutive words, whether or not the
  source is named. Only the 4,135 quotations it rated high are shipped (5,225
  links, since some span two lines). A second AI, Codex, read a fresh random
  sample of 40 of them and judged 35 genuine. Its low-rated rows, right about a
  third of the time, are left out.

So expect roughly one link in ten to be wrong. The window opens by saying so,
and each quoter says which search found it and how strongly: the number of
shared four-word runs, or Afterlives' score and which of its searches found the
passage, and whether the quoter is a cento built from Virgil or early-modern
Latin that Migne prints under an ancient name. Recall is far from complete:
Testimonia finds a quotation only where its author is named, and Afterlives
only in Latin.

Together they mark 10,341 lines in 640 editions, quoted from 20,466 passages,
wherever your library holds both ends. What ships inside the app is a table of
edition URNs, citation references and character positions, about 600 KB, and
no text: every word the window shows comes from your own library. Where your
copy of a passage reads differently from the one a link was found in, the
quoted words are found again by matching them, and the window says so.
`tools/QuotationLinks` rebuilds the table from the two searches' output.

## Follow the dictionaries' citations

For a classicist the citations are what LSJ and Lewis & Short are for: an entry
says what a word means by showing where it is used. Word Study now shows every
citation where the dictionary printed it, set back in a smaller, fainter face so
the definition still reads first. A citation in the accent colour opens a
passage of your library: hover it to see the line, click it to go there, and
Back in the reader returns to where you were. A citation the library cannot
open is shown as plain text.

From the other side, a line LSJ or Lewis & Short cites carries a § at its end.
Right-click it and choose **Cited in the Dictionaries…** for the entries that
cite it: the headword, the sense it is cited under, and the words the entry
prints before the citation — usually the phrase it quotes and the meaning it
gives it — with the whole entry a click further. Read down the list and it is a
lexicographer's commentary on the line.

**If you set up the dictionaries before this version, run the Dictionaries step
in Setup again** (about two and a half minutes). Until now the citations were thrown away when
the dictionaries were read, so an older library has none to show. The step now
replaces both dictionaries when it runs again, rather than adding a second copy.

**How many open.** The citations are the dictionaries' own, as the Perseus
Digital Library marked them up with CTS URNs; each is matched to a passage by
its reference, in the edition the reader would open the work in, never a
translation. Measured with `tools/LexiconCitations` against a full library:

| | LSJ | Lewis & Short |
|---|---:|---:|
| Citations | 579,070 | 380,656 |
| Naming a passage the app can use | 420,131 (72.6%) | 224,865 (59.1%) |
| Opening a passage of the library | **298,457 (51.5%)** | **186,946 (49.1%)** |
| …of those naming a passage | 71.0% | 83.1% |
| Lines marked § | 128,241 in 882 editions | 77,784 in 165 editions |

The rest are papyri and inscriptions, which have no CTS URN; works the library
does not hold (62,392 LSJ citations, 21,670 Lewis & Short); and works it holds
but numbers differently from the dictionary (59,282 and 16,249) — Aristotle by
Bekker page in editions that number by book and chapter, Athenaeus by
Casaubon's pages, Philo by Mangey's. Lewis & Short's figures are for its 2023
revision; the dictionary step also loads the older file beside it, and the
window lists an entry found in both once.

The two sides number many works differently, so a reference is tried as it
stands, with the paragraph number the library adds to prose, as a chapter the
edition divides into sections, against the Stephanus and Bekker ranges the
edition records, as Cicero's chapter-and-section where his sections run
straight through, and one level down for editions that keep a book above the
satires (Juvenal) or a volume above the book (one of Livy's). Some of
Perseus's URNs are wrong in ways that repeat, and are corrected or left
unlinked: Lewis & Short's Odes of Horace carry the Carmen Saeculare's URN and
are moved to the Odes; its Vulgate carries the Septuagint's and the Greek New
Testament's, its Pliny Hardouin's chapters, and its Plautus and Terence count
lines within each scene, so those stay plain text.

**How often the line is the right one.** Of every opened citation that quotes
at least two words, the passage it opens (or the line either side, or the
chapter it cites) holds at least half of them for 92.0% in LSJ and 88.5% in
Lewis & Short — a floor, since the dictionaries abridge and adapt what they
quote. Claude read a random sample of 40 opened citations against their
passages: 37 opened the passage the dictionary quotes, and the other three a
section or chapter away, where the library's edition divides the text
differently from the dictionary's (Cicero's *Brutus* 210 for 211, Valerius
Maximus 2.4.4 for 2.4.5, Tacitus' *Annals* 12.69 for 12.70). Where the
dictionary cites a chapter, the chapter's first line is the one opened and
marked. A second model has not read a sample yet.

## And the rest

<details>
<summary>Timeline, stylometry, myth networks, a translation workbench, dark mode</summary>

**Timeline** — the authors across time; click one to see what they wrote.

<img width="800" alt="The author timeline: 292 dated authors, earliest first, with Homer chosen and his Epigrams, Iliad and Odyssey listed beside it" src="docs/images/timeline.png" />

**Stylometric analysis** — authorial fingerprints with Burrows's Delta, saved
runs and batch comparison. Built as a hobby, with a
[long note on what it can and cannot tell you](#notes-on-the-stylometry-tool);
if it's useful to your research I'd like to hear about it.

<img width="700" alt="Stylometry on Euripides' Rhesus: Burrows's Delta against 1,179 Greek works, its nearest samples from Euripides' Alcestis, Helen and Hippolytus and then Aeschylus's Prometheus Bound, with its word-frequency fingerprint below" src="docs/images/stylometry.png" />

**Myth Network** — a graph of which figures and places co-occur, built from your
own tags as you read rather than from a fixed dataset. Good for finding rabbit
holes, and for writers as much as researchers.

<img width="700" alt="The Myth Network for ten tags - Achilles, Hector, Odysseus, Penelope, Ithaca, Aeneas, Dido, Carthage, Troy and Athena - linked by the passages they share, with the passages behind Achilles and Hector listed beside it" src="docs/images/myth-network.png" />

**Translate it yourself** — a workbench for working through a text a passage at
a time, with the passages either side for context and every word clickable. AI
help sits beside your work rather than in it, and the published translation
stays out of reach until you've written something.

<img width="700" alt="The translation workbench on Odyssey 1.3: the Greek with the lines either side, a crib giving each word's headword and parse, your own translation of the line before, and the published one held back until you write" src="docs/images/translation-workbench.png" />

**Fictional Ancient Reactions** — right-click a work and read the argument its
first audiences might have had about it, laid out like a group chat you are
not in. Most of the speakers are invented — a charcoal-burner from Acharnae, a
retired chorus-trainer, a rower who came back from Sicily — and the window
says so before anything else is readable.

The real ones are handled differently. Where an ancient critic's view on a
work actually survives, they appear under their own name with a *real person*
badge, and every line they are given carries the reference it is paraphrased
from: Aristotle on the *Medea*'s ending, Quintilian ranking Vergil second to
Homer, Augustine on weeping for Dido at school. Where your library has that
text, the reference is a link and you can go and read it. The program checks
those rules on every build — nobody may speak before the work was written or
outside their own lifetime, and no real person may be given a view without a
citation — so the constraint is enforced rather than remembered.

It is a way into the argument, not evidence, and it is deliberately kept apart
Thirteen debates ship, on the *Iliad*, the *Odyssey*, the *Clouds* twice (the
evening it came third, and what the play did to Socrates over the following
eight centuries), the *Frogs*, the *Medea*, *Oedipus Tyrannus*, Herodotus,
Thucydides, the *Republic*, the *Aeneid*, the *Metamorphoses*, and Cicero —
who appears as a critic in two of the others and is put on trial in his own.
Herodotus gets to defend himself out of his own text; Aristotle takes the
*Republic* apart from inside the Academy; Augustine explains what the *Aeneid*
did to him at school.

You can add your own as JSON in a `Reactions` folder beside the program — see
[docs/reactions-packs.md](docs/reactions-packs.md).

**Dark mode**, with a parchment light theme and separate artwork for each.

<img width="700" alt="Dark mode: the opening of the Aeneid in Latin beside Theodore C. Williams's translation, with the library in the sidebar" src="docs/images/dark-mode.png" />

</details>


## Features

- **Read** the original alongside a translation, for any work in the Perseus corpus
- **Search that reads past the spelling** — accents and breathings, all three shapes of sigma, and both halves of Latin u/v and i/j, so one query reaches every edition's way of printing a word. For every *inflected form* of a headword, Word Study asks the lemma data
- **Morphology search** — find every line matching a specific grammatical form (case, tense, mood, voice…), not just a specific word
- **Tag** people, places, and themes across every author at once, and browse everything tagged with a given name (with **Auto-Tag** to suggest matches for a name automatically), and **bookmark** individual lines with your own notes
- **Myth Network** — a graph of which figures and places co-occur, built from your own tags as you read, not a fixed dataset
- **Places Map** — an actual map of the ancient world, 220 places filterable by kind; click one to see every passage that mentions it
- **Medieval Hands** — 194,808 lines from 313 medieval manuscripts, each line photographed and set beside a diplomatic transcription of it, filterable by language, century and script. Every other collection here arrives already transcribed, with the step where somebody looked at parchment and decided what it said left out; this is that step. Search folds the marks scribes wrote over their letters, so "nre" finds `nr̃e`, or match the transcription character for character to ask where a particular abbreviation sign appears. For 121 of the manuscripts it will also show you the **pages** — the ruling, the rubrics, the decorated initials, the marginalia — fetched live from the library that holds the book, never downloaded, with that library's own credit and conditions shown beside them
- **Word Study** — dictionary definitions (LSJ for Greek, Lewis & Short for Latin) and every attested form of a word, the entries' citations opening the passages they cite
- **Cited in the Dictionaries** — the LSJ and Lewis & Short entries that cite a line, on a line marked § (see [Follow the dictionaries' citations](#follow-the-dictionaries-citations))
- **Core Vocabulary** — every headword in a work ranked by how much of the text it accounts for, with a running total: learn the top N and you can read half of it. Counted from the text itself, and honest about the share it can't cover
- **Where should I start?** — a short curated list of works that are reasonable to translate first, filtered to what's in your library, and a plain warning about the ones that aren't
- **Timeline** of authors and works across time
- **Stylometry** — authorial "fingerprints" using Burrows's Delta, with saved runs and batch comparison across an author's whole output
- **Validation bench** — leave-one-out validation, a parameter-stability grid, and controlled perturbation with synthetic contamination and same-author controls. Reports how much contamination the method could detect at all, which is what a null result needs to mean anything. Experiments save with their seed and pool; every table exports to CSV, text or Excel. See [Notes on Burrows's Delta](docs/stylometry-notes.md) for what it can and cannot tell you
- **Concordance** (KWIC) search across the whole library
- **Echo Finder** and **Reception Tracker** — find intertextual echoes, and track how a passage gets reused by later authors
- **Quoted By** — the later passages that quote a line, with each quoter's wording set against the edition's, and a link back from every quotation to the line it quotes. Machine-found links that ship with the app (see [See who quoted a line](#see-who-quoted-a-line))
- **Cross-Language Echo** — the same idea across languages, for finding where a Latin (or English) passage is reworking a Greek original, or vice versa
- **Compare** two passages, or two translations of the same work, side by side
- **Translate it yourself** — a workbench for working through a text one passage at a time, with the passage before and after shown for context, every word clickable for its dictionary headword, grammatical parse and LSJ or Lewis & Short entry, and an alphabet reference for a script you don't read yet. Your translation becomes an edition like any other. AI help is available per word or per passage, but always appears beside your work rather than in it, and the published translation stays out of reach until you've written something
- **AI-assisted translation** — translate a single passage on demand, or an entire work at once, using Claude or Gemini. Off by default and opt-in per use — nothing is sent anywhere unless you ask for it, and the app works completely offline without it
- **Read Aloud** — hands a passage to whatever speech voice Windows already has. There is no ancient Greek or Latin voice to be had, so this is an approximation and says so: Greek is transliterated into Latin letters first, because a stock voice reads polytonic script by naming each character one at a time, and Latin goes through as it stands and comes back with an English accent. Useful for hearing the shape of a line, not for pronunciation. Fully offline — nothing leaves the machine
- **Export** passages to plain text, Word, or PDF, citations intact — and a translation exported from the reader carries the edition it came from, so a published rendering, your own, and an AI's are not confused once the text has left the app. A list of results saved with Export All Passages does not name the edition each line comes from
- **Latin Church Fathers (CSEL)** — the critical editions of Augustine, Ambrose, Jerome, Cyprian and their contemporaries, from the volumes old enough to be out of copyright
- **Patrologia Latina** — Migne's collection of Latin Christian writing, Tertullian to the twelfth century, and much the largest thing the app can install. A 19th-century reprint rather than a critical edition, and the setup step says so: where a work appears in both, CSEL is the text a scholar cites and this is the wider net. Both sit side by side, the same work gaining a second edition rather than being overwritten
- **Political theory** — Bodin's *Six Books of the Commonwealth* in the French of 1577, the Latin of 1586 he made himself, and Knolles's English of 1606. One work rather than a corpus, and the rare case where an author's own translation of his own book can be read against the original
- **Search or browse one collection at a time** — with several collections installed, "search only the Church Fathers" is a question the language filter cannot answer, since they and the classical Latin texts are both Latin. Both the search window and the library tree narrow to any number of collections, and the tree filters works as well as authors, so an author in two collections shows only the works you asked for
- **Collate two editions of one work** — where the library holds a text twice, whether from two collections or two editions in one, see what the editors disagreed about. Differences are graded rather than counted: punctuation, spelling, line division, and — the only one that is a reading — the words. Measured against a full library, about a fifth of the shared lines in the Aeschylus pairings differ in the words and the rest is typography, which is exactly why an ungraded diff would be useless. Exports to CSV, text or Excel with both editions, the counts and any caution written above the table
- **Marks in the margin of the line** — a `?`, `#` or `★` at the end of a passage says an inquiry has been started from it, that it carries a tag, or that it is bookmarked. Drawn rather than stored, so copying or exporting the line still gives you only the text
- **A default collection** — overlap between collections is normal: Perseus and First1KGreek both carry the Agamemnon, CSEL and Patrologia Latina share a good deal of Augustine. Pick which one a work opens on and it applies everywhere, rather than the choice falling to whichever edition happens to sort first. A preference and not a filter — the other editions stay in the dropdown, only the selection changes
- **Results by document** — switch the search between every matching passage and one row per work with its match count, for when the question is where a word is concentrated rather than what each occurrence says
- **Recent searches** — the last ten searches you ran, with every filter, recorded automatically; nothing to save and nothing to tidy up
- **Favorites** — star the works you actually return to and filter the library to them; stored against the work's CTS URN, so they survive a corpus re-ingest
- **Back and Forward** — retrace where you've been. Ten features here end in "jump to it"; following a reference no longer costs you your place
- **Go to Citation** — Ctrl+G opens the passage a citation names: an edition's identifier and a reference, `tlg0020.tlg001.perseus-grc2 457`, which is what the Atlas of Ancient Myth and the reports built from this library copy when you click a reference, or a reference as books print it, `Thuc. 2.40.1` or `Pl. Resp. 514a`. Paste a whole footnote and each reference in it is listed with its line, to open one after another. The abbreviations come from LSJ and Lewis & Short, whose 550,000 or so linked citations show which work each one names. Whatever citation is on the clipboard is filled in, with its line shown before you open it
- **Keyboard shortcuts** — Escape closes any window you're looking at, Ctrl+F searches, Alt+Left and Alt+Right navigate; the workbench saves and advances on Ctrl+Enter
- **Adjustable text size** — Greek, Latin and English, linked by default. Polytonic diacritics are what you need to see to look a word up, and they're a few pixels each at a small size
- **Linked panes, or not** — original and translation scroll together by citation, so each shows the passage the other is at; switch it off to read them at different places
- **Picks up where you left off** — reopens the passage you were last reading, and can be turned off if you'd rather it didn't
- **Medieval Nordic manuscripts** — Old Norse, Icelandic, Swedish and Danish texts from the [Medieval Nordic Text Archive](https://www.menota.org), transcribed word by word from the parchment rather than edited into a printed text: Heimskringla, Laxdœla saga, the Codex Wormianus, the Old Norwegian homily book, Vǫluspá in the Codex Regius. A manuscript is a physical object containing whatever was bound into it, so the import shows you what it found in each file and lets you merge, split, retitle or drop works before anything is written
- **Editor's Notes** — the apparatus of those manuscripts, kept beside the text rather than read as part of it. Manuscript variants carry the adopted reading, the alternative and the witness it came from; editorial notes carry ligatures, scribal corrections, worn passages and missing leaves. A variant collated from another manuscript is not a word of this one, and reading the two together would quietly corrupt every word count and frequency measure built on the text
- **Fictional Ancient Reactions** — a staged debate about a work, read like a group chat, with period-appropriate critics arguing about what their own age actually cared about. Clearly labelled as fiction everywhere it appears. Invented speakers stand in for the audiences who left nothing in writing; real critics appear under their own name only where their view survives, carry a badge saying so, and every line they speak carries the ancient reference it paraphrases — which is a link into your own library wherever you have the text. The anachronism and citation rules are enforced by tests, not by good intentions. Kept separate from the stylometry and attribution tools on purpose
- **The Antikythera mechanism** — the **Instruments** menu opens a working simulation of the Greek astronomical calculator pulled off a shipwreck in 1901, as a self-contained page in your browser. Drag the crank and some forty gears turn at the ratios their tooth counts demand, driving the Sun, the Moon and its phase, the Egyptian calendar and zodiac, the Metonic and Saros spirals, and the six planetary rings of the 2021 reconstruction. It draws the difference between evidence and inference rather than smoothing it over: attested lettering brighter than the text we supply, counted wheels solid, reconstructed wheels dimmer, hypothesis as outlines, and the two wheels nobody can explain left connected to nothing. A diversion rather than a research tool, and here because Cicero describes one of these twice — in *De Re Publica* and *De Natura Deorum*, both of which are in this library
- **Ptolemy's Cosmos** — the button beside the bronze dial opens the model of the heavens set out in the *Almagest* at Alexandria around AD 150, turning at the rates his own tables give. The Earth at the centre, each planet riding an epicycle whose centre rides a deferent, and between them the thing that broke every earlier model: retrograde motion, where a planet stops, turns back on itself for weeks and then goes on. Every epicycle radius, eccentricity, apogee and mean motion is his, to the six sexagesimal places he wrote them in, and the page prints each one in his notation beside the decimal it became. It also says how wrong the model is and why — including the 1.15° that is not model error at all but his equinox observations running some 28 hours late
- **Ptolemy's Harmony** — the third of that set, and the only part of this application that makes a sound. A monochord you can drag a bridge along, where the pitch rises as the sounding length falls, and twenty divisions of the tetrachord from Archytas in the fourth century BC to Ptolemy, each one playable. The enharmonic genus is the reason to turn the sound on: its two lowest steps are quarter-tones, and it sounds nothing like a scale. Every note is synthesised from its exact whole-number ratio as it sounds — there are no recordings, because a recording would fix the tuning at whatever its maker believed. **It warns you before it plays anything**, and the page stays silent until you ask it twice, so it can be read and worked through in a quiet room without a note
- **Dark mode**, with a parchment light theme, and separate artwork for each

## Getting started

Download the ZIP from [Releases](https://github.com/ClassicaCodex/ClassicaCodex/releases/latest), extract all of it, and run `Classica Codex.exe`. Nothing to install, and no developer tools needed: the app carries its own copy of .NET. It needs Windows 10 or later.

Windows will almost certainly stop you the first time with a blue "Windows protected your PC" box. That's SmartScreen, and it appears because the app isn't code-signed. Signing it wouldn't help: since 2024 even an EV certificate no longer buys an automatic SmartScreen pass, so a new release from a small project gets warned about either way until enough people have downloaded it. Click **More info**, then **Run anyway**. Windows remembers, and won't ask again.

Extract the whole archive before running it, not just the `.exe`. The app is a folder of files, and the executable won't start without the rest of them beside it, so running it from inside the ZIP doesn't work. Put the folder anywhere you can write to, such as your Documents. There is no installer, so to keep it to hand, right-click `Classica Codex.exe` and choose **Pin to Start**.

### Coming from the classic Windows app

Up to 3.16.1 the Windows download was the classic app, `ClassicaCodex.UI.exe`. From 3.17.0 it is the app the Mac and Linux run. The tools are all there, set out differently: the sidebar holds the library and, under **Tools**, every tool the classic toolbar had, and **View → All Tools…** (Ctrl+Shift+T) shows them all at once.

There is nothing to migrate. The new app keeps its settings in `%LOCALAPPDATA%\ClassicaCodex`, the classic app's own folder, so it opens on your library at the passage you left, with your AI keys, text sizes, download folder and light or dark theme. The library is the same file and is not copied.

The keys are the ones you know: **F1** for Help, **Alt+Left** and **Alt+Right** for Back and Forward, **Ctrl+F** to search. The classic app keeps working if you keep its folder, and the two can sit side by side; close one before setting up or updating a library in the other.

### On a Mac

Download the disk image for your Mac from the [Mac release](https://github.com/ClassicaCodex/ClassicaCodex/releases/tag/mac-v3.16.3) — `arm64` for Apple silicon, `x64` for Intel — open it, and drag **Classica Codex** into Applications. It needs macOS 12 or later and carries its own copy of .NET, so there is nothing else to install.

The app is notarised by Apple, so it opens like any other app. The first time, macOS asks whether you want to open an app downloaded from the internet; click **Open**.

The first window asks for a library. A library built on Windows is one `.db` file, and the Mac opens it as it is: copy it across and choose **Open Library…**. Otherwise choose **Create a New Library…**, and the same setup as on Windows, described below, fills it. The library and settings are kept in `~/Library/Application Support/ClassicaCodex`.

On first launch the app asks for a library: choose **Create a New Library…** and
setup opens. **Guided Setup** takes it one step at a time, in
plain language, with no file paths or repository URLs on screen. **Advanced Setup**,
which puts every data source on one screen for pointing at files you already
have, is available afterwards from **File → Setup**.

Take what you want and skip the rest. **If you add a collection later, rebuild
the word index afterwards** — ingesting does not update it, and until it is
rebuilt the new texts will not appear in searches. The word-index step says so
when it is out of date.

Budget **two to three hours** with everything selected, most of it unattended.
You also need room: about 11 GB of downloads plus a library that reaches roughly
4.5 GB. Both locations are yours to choose — the first two numbered steps of Guided
Setup ask where the library file and the downloads should go, so neither has to
sit on your system drive. The largest downloads arrive as a git clone into your
temporary folder and are then written out file by file into the folder you
chose, so the biggest step needs room in two places at once: about 3.6 GB in the
folder you picked, and on the drive holding `%TEMP%` the compressed clone it is
extracted from. Leave the downloads where they default to and that is the same
drive twice. `%TEMP%` itself is not currently movable.

<img width="700" alt="Guided Setup on the Ancient Greek Texts step, already loaded, with every step listed down the side and a tick against each one installed" src="docs/images/guided-setup.png" />

### What to expect the first time

**Full setup takes two to three hours**, most of it unattended, and skipping what you don't want makes it shorter. The wizard downloads several corpora, parses them, ingests them into SQLite, and then builds the word index that makes search fast. The three slowest steps say so themselves as you reach them: the Greek lemma data is 3.6 GB and around an hour on its own, the word index about fifteen minutes on a full library, the Latin lemma data about six minutes — so an hour is what the longest single step costs, not the whole job. A slower connection will take longer.

It is probably not stuck. Progress is reported at each stage, but individual stages — ingestion especially — can sit on one line for several minutes at a time. Leave it running until you get resolution.

The first step is the database — where your library, tags, and bookmarks will live. Everything after that (the texts, dictionaries, lemma data, map data, and the word index that makes search fast) can be done in whatever order suits. Any step can be skipped and picked up later from the same wizard, so there's no need to do it all in one sitting.

The Medieval Nordic manuscripts are the one source the wizard can't fetch for you: Menota publishes one XML file per manuscript through a catalogue rather than as an archive, so that step opens the catalogue and points at a folder for you to save into. Skipping it costs you nothing else.

## Data sources & licensing

Classica Codex doesn't own or bundle any of the texts, dictionaries, or linguistic data it reads — none of it ships in this repository. All of it is fetched by the setup wizard from the following open projects — except the Medieval Nordic manuscripts, which Menota publishes one file at a time and which you download yourself — each under its own license:

| Source | Provides | License |
|---|---|---|
| [PerseusDL/canonical-greekLit](https://github.com/PerseusDL/canonical-greekLit) & [canonical-latinLit](https://github.com/PerseusDL/canonical-latinLit) | The Greek and Latin texts themselves | CC BY-SA 4.0 |
| [PerseusDL/lexica](https://github.com/PerseusDL/lexica) | LSJ (Greek) and Lewis & Short (Latin) dictionaries | CC BY-SA 4.0 |
| [gcelano/LemmatizedAncientGreekXML](https://github.com/gcelano/LemmatizedAncientGreekXML) | Greek word-form → headword mapping | **CC BY-NC 4.0** |
| [lascivaroma/latin-lemmatized-texts](https://github.com/lascivaroma/latin-lemmatized-texts) | Latin word-form → headword mapping | CC BY-SA 4.0 |
| [Natural Earth](https://www.naturalearthdata.com/) (`ne_110m_land.geojson`) | Coastline for the Places Map | Public domain |
| [perseus-aa/json](https://github.com/perseus-aa/json) | Art & Archaeology catalog data (vases, coins, sites…) for the Places Map and Myth Network | Perseus terms; catalog only — images are always loaded live from Perseus, never downloaded |
| [Princeton WordNet](https://wordnet.princeton.edu) | English word-form → headword mapping and definitions, for search and Word Study on translations | WordNet License (permissive, free for any use) |
| [PerseusDL/canonical-engLit](https://github.com/PerseusDL/canonical-engLit) | Renaissance & Early Modern English texts — Shakespeare, Holinshed, Hakluyt, Sidney, James I — optional. Perseus splits this collection into freely redistributable texts and ones that aren't, and only the first are imported; see [What Marlowe isn't here](#what-marlowe-isnt-here) | CC BY-SA 4.0 |
| [OpenGreekAndLatin/First1KGreek](https://github.com/OpenGreekAndLatin/First1KGreek) | Post-Classical Greek texts extending the corpus into late antiquity, optional | CC BY-SA 4.0, declared per file; two of the Gospel of Mark files carry other terms — a Sahidic Coptic text marked academic use only, and an INTF Greek text under CC BY-SA 3.0 |
| [OpenGreekAndLatin/csel-dev](https://github.com/OpenGreekAndLatin/csel-dev) | Corpus Scriptorum Ecclesiasticorum Latinorum — critical editions of the Latin Church Fathers, optional | CC BY-SA 4.0, declared per file in the TEI headers rather than at the repository root |
| [OpenGreekAndLatin/patrologia_latina-dev](https://github.com/OpenGreekAndLatin/patrologia_latina-dev) | Migne's Patrologia Latina — Latin Christian writing to the twelfth century, optional. A reprint rather than a critical edition; most of it is still under provisional reference numbers the publishing project intends to replace | CC BY-SA 4.0, declared per file |
| [PerseusDL/canonical-pdlpsci](https://github.com/PerseusDL/canonical-pdlpsci) | Jean Bodin's *Six Books of the Commonwealth* in French, Latin and English, optional | CC BY-SA 4.0 |
| [Medieval Nordic Text Archive](https://www.menota.org) | Old Norse, Icelandic, Swedish and Danish manuscript transcriptions, optional — downloaded individually from Menota's catalogue, one file per manuscript, since there's no archive to fetch | CC BY-SA 4.0 |
| [Reference Corpus of Middle High German](https://linguistics.rub.de/rem/) (ReM) | German written between 1050 and 1350, transcribed from the manuscripts — 406 texts, optional. One 27 MB download from Zenodo. Each text arrives twice, spelled as the scribe wrote it and in normalised form, and you switch between them in the edition dropdown. A second, larger download carries ReM's own annotation — word-form → headword, part of speech and grammar — so this is the one collection that brings its own lemma data instead of needing a separate project's | CC BY-SA 4.0 |
| [Base de Français Médiéval](http://bfm.ens-lyon.fr) (BFM, ENS de Lyon / UMR 5317 IHRIM) | French written between the ninth century and the fifteenth — the *Chanson de Roland*, all four of Chrétien de Troyes's romances, *Aucassin et Nicolette*, the *Queste del saint Graal*, the *Roman de Renart*, Marie de France, Rutebeuf, Villon, and 281 fabliaux. 500 texts, about 220 MB fetched one text at a time because that is how they are published. **No longer offered by setup:** 500 separate downloads took far too long, so the step is withheld until there is a better way to provide the texts. A library that installed them keeps them, and the rest of this row describes them. Most arrive twice, letter for letter as the scribe wrote them — abbreviations unexpanded, words run together where the manuscript runs them together — and in a modern editor's reading. 23 carry their own word-by-word annotation, so Word Study answers on those with no further download. Six texts the corpus marks as not redistributable are skipped | **Two licences, by text.** 211 are Licence Ouverte 2.0 (attribution only); the 281 fabliaux and 8 others are **CC BY-NC-SA** — noncommercial and share-alike — and among those 8 are the *Serments de Strasbourg* and the *Séquence de sainte Eulalie*, the two oldest texts in French |
| [Geste](https://github.com/Jean-Baptiste-Camps/Geste) (Jean-Baptiste Camps, École nationale des chartes) | The Old French chansons de geste — Floovant, Otinel in five manuscripts, Garin le Lorrain in ten, Aspremont, Huon de Bordeaux — 33 texts in Old French, Anglo-Norman and Walloon, optional. One 6 MB download. Nineteen arrive twice, letter for letter as the scribe wrote them and in a modern reading, and every word carries its dictionary headword and grammar, so Word Study works with no second download | Texts: CC Public Domain Mark 1.0; encoding and annotation: CC BY-SA 4.0 (declared in each TEI header rather than in a licence file) |
| [UD_Italian-Old](https://github.com/UniversalDependencies/UD_Italian-Old) | Dante's *Commedia* — all 14,233 lines, every word parsed and mapped to its headword, optional. 2.4 MB. Cited by canto and line, so a reference here resolves in any printed edition. **A critical edition (Petrocchi), not a manuscript transcription** — there is no scribe's spelling and no second reading, unlike the Norse, German and French collections. It is one poem rather than a corpus because the large Old Italian corpora, OVI and Corpus Taurinense, cannot be downloaded at all | CC BY-SA 4.0 |
| [UD_Egyptian-PC](https://github.com/UniversalDependencies/UD_Egyptian-PC) | The **Pyramid Texts** — 519 spells in 3,089 passages from the burial chambers of six pyramids at Saqqara, c. 2350–2200 BC, optional. 1 MB. Each pyramid arrives twice, in hieroglyphs and in Egyptological transliteration, and every word is parsed and carries its headword, so Word Study answers with no second download. Cited by spell and section (Pyr. 23.16a), Sethe's numbering. **No translation** — the treebank has none and Faulkner's and Allen's are both in copyright. About one passage in five shows a box for a sign, because Unicode added 4,000 hieroglyphs in 2023 and no Windows font has them yet | CC BY-SA 4.0 |
| [AED-TEI](https://github.com/simondschweitzer/aed-tei) | **Egyptian texts from the Thesaurus Linguae Aegyptiae** (January 2018 snapshot, TEI conversion by Simon Schweitzer), optional. 75 MB. About 3,500 texts in 62,000 passages: the **Book of the Dead** from 24 papyri, the medical papyri (Ebers, Edwin Smith) with their spells, the Bremner-Rhind papyrus and other late funerary and temple books, the literature, letters, archives, stelae and rock inscriptions. Transliteration with the TLA's **German translation**, hieroglyphs for the literary, medical and funerary papyri, and Word Study through the TLA dictionary. Book of the Dead cited by spell (125.12). The tomb inscriptions are left out because the conversion keeps the wall a text is on but not whose tomb | CC BY-SA 4.0 |
| [Inscriptiones Graecae II/III³ 8, 1](https://telota.bbaw.de/ig/) | **Curse tablets from Attica**, optional: all 486 Attic defixiones (ed. Jaime Curbera), each with English (Curbera) and German (Klaus Hallof) translations line for line. Fetched one tablet at a time from the BBAW's API. Part of the curse tablets step | CC BY 4.0 |
| [I.Sicily](https://github.com/ISicily/ISicily) | **Curse tablets from Sicily**, optional: the Greek defixiones with a text, from Selinous, Kamarina, Gela and elsewhere. Pinned to a commit. Part of the curse tablets step | CC BY 4.0 |
| [Epigraphic Database Heidelberg](https://edh.ub.uni-heidelberg.de/data) | **Latin curse tablets of the Roman provinces**, optional: the 311 inscriptions of type defixio, filed by province (Bath and Uley under Britannia, Mainz under Germania superior). No translations. Pinned to a commit of the frozen open-data repository, which stops at HD079999; the four later tablets come from the database's own EpiDoc dump. Part of the curse tablets step | CC BY-SA 4.0 |
| [papyri.info](https://github.com/papyri/idp.data) | **Greek magical papyri**, optional: the 152 papyri that the Digital Corpus of Literary Papyri or the HGV tags as magic and that have an edited text - PGM I complete, most of the Supplementum Magicum, the Oxyrhynchus formularies, amulets and curses. EpiDoc, fetched one file at a time from a pinned commit. No translations. Part of the magical papyri step | CC BY 3.0 |
| [Kyprianos](https://www.coptic-magic.phil.uni-wuerzburg.de/index.php/kyprianos-help-page/) | **Coptic magical texts**, optional: 353 spells from the Würzburg Coptic Magical Papyri project, each with its English translation, from the database's export of its texts. Part of the magical papyri step | ODbL 1.0 (contents DbCL 1.0) |
| [Open Scriptures Hebrew Bible](https://github.com/openscriptures/morphhb) & [Hebrew Lexicon](https://github.com/openscriptures/HebrewLexicon); the JPS translation of 1917 from [Sefaria](https://www.sefaria.org) | The **Hebrew Bible** — 39 books, 23,213 verses, in the Westminster Leningrad Codex (the Leningrad Codex of 1008 CE), optional. About 23 MB in 41 downloads. Every word is parsed and keyed to Strong's dictionary, which is installed with it, so Word Study answers on the Hebrew. Drawn right to left, with the vowel points and accents. The 1917 Jewish Publication Society translation sits beside it on the same chapter-and-verse numbers; where it divides a verse differently (the Ten Commandments in Exodus 20 and Deuteronomy 5, Numbers 25.19) it is put back on the Hebrew's numbers as it is installed | Hebrew text, the 1917 translation and Strong's text: public domain. Morphology, lemmas and the lexicon's encoding: CC BY 4.0 |
| [EEBO-TCP](https://www.textpartnership.net/pages/eebo-tcp.html) (Text Creation Partnership, one GitHub repository per book) | **Early English books on devils, spirits and angels**, 1572–1681, optional — 21 books, about 20 MB: James VI's *Daemonologie*, Scot's *Discovery of Witchcraft*, Heywood's *Hierarchie of the Blessed Angells*, *Paradise Lost* (1667 and 1674) and *Paradise Regain'd*, **Marlowe's *Doctor Faustus* in both the 1604 and 1616 texts**, Agrippa, John Dee's angel conversations, Burton, Lavater, Gifford, Perkins, Glanvill, Henry More and Thomas Browne. Transcriptions of particular printings in their own spelling | Public domain; CC0 1.0, commercial use included |
| [Online Critical Pseudepigrapha](https://github.com/OnlineCriticalPseudepigrapha/Online-Critical-Pseudepigrapha), [English Wikisource](https://en.wikisource.org), [Sefaria](https://www.sefaria.org) | **Pseudepigrapha**, optional, about 4 MB: 1 Enoch in Charles's English (1917), filed beside the library's Greek fragments; the Testament of Solomon in McCown's Greek and Conybeare's English (cited by Conybeare's own §1–§130); the Testaments of the Twelve Patriarchs in Greek and Charles's English; Jubilees in Charles's English, with Rubin's Hebrew retranslation of 1870; the Greek Apocalypse of Moses; the Latin Life of Adam and Eve in Meyer's edition (1878); 2 Enoch in Morfill's English | English translations: public domain. Greek and Latin: CC BY 4.0 (OCP's encodings of public-domain editions). Rubin's Hebrew: CC BY-SA |
| [Sefaria](https://www.sefaria.org) export | **Rabbinic texts**, optional, about 140 MB in about 630 files: the Mishnah, all 63 tractates, in the printed Hebrew and for 61 of them Codex Kaufmann, with Joshua Kulp's English and, for 61, Lazarus Goldschmidt's German (1929); the Tosefta, 61 tractates, in the Vilna text and for 33 of them Lieberman's edition of Codex Vienna, with Sefaria's community English where it reaches at least half a tractate; the Jerusalem Talmud, all 39 tractates, in Heinrich Guggenheimer's edition and English; the Babylonian Talmud, all 37 tractates (Vilna text, cited by folio: Berakhot 6a.10) with Goldschmidt's German, and English for the five that have a free one, Berakhot, Hagigah, Sukkah, Megillah and Makkot; the 15 minor tractates, 14 of them in A. Cohen's English; the Targumim, Onkelos, Jonathan, Pseudo-Jonathan, the Jerusalem Targum and the Targumim to the Writings; Pirkei de-Rabbi Eliezer with Friedlander's English (1916); and eight tracts of Eisenstein's Otzar Midrashim. Midrash Rabbah, Sifra and the Zohar are not here because Sefaria gives no licence for most of their Hebrew and Aramaic. The versions are chosen by `tools/RabbinicCatalogue`, and each file's licence is checked again as it is read | Per text, as each file states it: CC BY-SA (the Babylonian Talmud), CC BY (Kulp, Guggenheimer, Lieberman, Cohen), CC0 (Sefaria's community English, and Daf Shevui on Sukkah and Megillah), public domain (the rest). The complete modern English of the Babylonian Talmud is CC BY-NC and is not taken |
| [Tanzil](https://tanzil.net); Pickthall from [Project Gutenberg](https://www.gutenberg.org/ebooks/16955) | **The Quran**, optional, about 6 MB: all 114 suras, one work each, in Arabic twice — the Uthmani script of the Madina mushaf and the same text in modern spelling — with Marmaduke Pickthall's English (1930) beside them, cited by sura and verse (2.255). Drawn right to left; search ignores the vowel and recitation marks and folds the forms of alef, so a word typed in modern spelling always finds the modern-spelling text, and the Uthmani about nine times in ten. The Arabic is installed exactly as Tanzil publishes it, with its notice | Tanzil text: CC BY 3.0, verbatim copies only, with the notice and a link to tanzil.net. Pickthall: public domain |
| [Project Gutenberg #17611](https://www.gutenberg.org/ebooks/17611) | **Aquinas, *Summa Theologiae*, First Part**, optional, about 3 MB: all 119 questions and 584 articles in the English Dominican translation (revised 1920–22, American printing 1947), with the treatise on the angels (qq. 50–64) and the angels and demons at work in the world (qq. 106–114). Cited by question, article and part — 50.1.ob1, 50.1.sc, 50.1.co, 50.1.ad1. English only: no digital Latin text of the Summa is openly licensed | Public domain |
| [Christian Classics Ethereal Library](https://www.ccel.org/ccel/dionysius/works) | **Pseudo-Dionysius the Areopagite**, optional, under 1 MB: *On the Heavenly Hierarchy* — the nine orders of angels in three triads, the source of the later lists of the choirs — with *On the Ecclesiastical Hierarchy*, *On Divine Names*, the *Mystic Theology* and the letters, in John Parker's English (1897–99), cited by chapter and section in Parker's numbering. English only, without Parker's footnotes | Public domain: Roger Pearse's transcription, dedicated to the public domain |
| [Project Gutenberg](https://www.gutenberg.org/ebooks/72679) | **The Goetia** of Mathers and Crowley (1904), optional, about 160 KB, from Gutenberg's proofread transcription of de Laurence's 1916 reprint: the seventy-two spirits of the Lesser Key of Solomon, cited by number (Goetia 1 is Bael), the art of conjuring them by section and paragraph, and Crowley's preface, invocation, essay and mock-archaic conjurations. Footnotes follow the passage they belong to. The seals are images and are not included | Public domain |
| [Christian Classics Ethereal Library](https://www.ccel.org/ccel/schaff/npnf204) | **Athanasius, *Life of Antony***, optional: the first desert hermit and his demons, in H. Ellershaw's English (1892), cited by the 94 sections and filed beside Athanasius's Greek works. English only | Translation public domain. The CCEL asks to be contacted before its transcriptions are republished or used commercially; quote from the 1892 printing for anything sold |
| [Project Gutenberg](https://www.gutenberg.org/ebooks/51252) | **The Arabian Nights** in Burton's translation, optional, about 15 MB: all ten volumes and 1,001 nights (1885), cited by night and paragraph, with the third volume of the Supplemental Nights (1887), Aladdin and Ali Baba among them, cited by tale and paragraph. Burton's footnotes and Terminal Essay are left out | Public domain |
| [Project Gutenberg](https://www.gutenberg.org/ebooks/8689) | **Aristophanes in English**, optional, about 1.2 MB: the nine plays Perseus has only in Greek — *Acharnians*, *Knights*, *Wasps*, *Peace*, *Lysistrata*, *Thesmophoriazusae*, *Frogs*, *Ecclesiazusae* and *Wealth* — in the unnamed translator's prose of The Athenian Society's *The Eleven Comedies* (London, 1912), filed beside the Greek and cited by its lines. The book has no line numbers: these were matched by a program and, where it was unsure, by an AI reading the English against the Greek; no classicist has checked them. Introductions and footnotes are left out | Public domain |
| [ClassicaCodex/ai-translations](https://github.com/ClassicaCodex/ai-translations) | **Classica Codex AI translations**, optional, about 60 MB: English for texts that had none in the library — 607 whole works in Latin, Greek and Middle High German, every line the library has of each (about 23 million words of English), chosen because we could find no complete English translation by a person (a closer search has since found one for 54 of them, and the app names it in the work's details), and about 14,600 lines from 414 more works in twelve languages, the passages cited by two websites, the [Atlas of Ancient Myth](https://skirnirstudios.com/atlas-of-ancient-myth/) and [Magic in the Ancient Texts](https://skirnirstudios.com/magic-in-the-ancient-texts/), and by a study of demons and angels. Made by Claude, checked against the original by a second AI (Codex) — every cited passage, but the whole works only in samples, about 3% of their words — **reviewed by no specialist**, and labelled "trans. Claude (AI-generated)" in the reader. Each is filed line for line beside a text from one of the collections above, so it arrives only if that collection is installed; the rest are skipped and noted | CC BY-SA 4.0, or CC BY 4.0 for those made from papyri.info, the Online Critical Pseudepigrapha and the Otzar Midrashim |
| [CATMuS-Medieval](https://huggingface.co/datasets/CATMuS/medieval) | 194,808 lines from 313 medieval manuscripts, 7th–16th century, each photographed and transcribed beside itself — for the Medieval Hands window, optional. The transcriptions are a few megabytes and come from the wizard; the line photographs are 24.7 GB and are fetched one manuscript at a time, each one's size shown first. Not part of the reading library: CATMuS shuffles its lines and records no page numbers, so a manuscript here is a set of specimens rather than something to read through | Mostly CC BY 4.0, but **not all of it**: the Towards General Castilian HTR manuscripts are CC BY-NC-SA 4.0, and the window says which is which. The photographs are a third case again — they stay under the terms of the library holding the manuscript, which vary and aren't recorded in the dataset |

The Greek lemma data is not the only entry above marked **noncommercial** — part of CATMuS is too, and so are 289 of the 500 BFM texts, in a library that installed them before setup stopped offering them. The Medieval Hands window names the licence beside whichever manuscript is selected rather than leaving it to a table; the BFM texts carry theirs per text, as the table above says. The Greek lemma data is the one that constrains the project as a whole — it can't be sold, and because it's woven into the search and Word Study features, that restriction carries over to the whole project as distributed. Which is fine: Classica Codex is a free personal tool, and it's going to stay that way regardless. (WordNet's license, despite doing a similar job for English, doesn't carry the same restriction — it's permissive and doesn't add a second constraint on top of the Greek lemma data's.)

The AI features are a separate case from all of the above: not a bundled dataset, just an optional connection to a third-party API (Anthropic's Claude or Google's Gemini) that you supply your own key for. Translation is the obvious one, but the research side uses it too — proposing projects, challenging a hypothesis, drafting a synthesis, glossing a word, reading a passage against its parallels. All of it is off until you enter a key, every send is a button you press, and unless you turn the confirmation off each one tells you what is about to leave. Project discovery also queries Crossref (api.crossref.org) for publication metadata, sending only the search terms shown in the editable box. None of it is required to use the app.

The Quoted By links are the one thing that ships inside the app, and they carry no text: a table of edition URNs, citation references and character positions, found by the Testimonia and Afterlives searches over the texts above. The words the Quoted By window shows are read from your own library. See [See who quoted a line](#see-who-quoted-a-line).

### What Marlowe isn't here

The Renaissance collection is the one place where what you get is noticeably less than the repository contains, and it's worth saying plainly rather than letting you find out by looking for *Doctor Faustus*.

Perseus divides that collection into texts that can be redistributed freely and texts that can't — the New Variorum Shakespeare and other 19th and 20th-century scholarly editions still in copyright. The split is marked in the folder layout, and Classica Codex imports only the first kind. Of 96 files, 66 are imported and 30 are not.

**Every one of Marlowe's own works is on the wrong side of that line.** All sixteen files — *Tamburlaine* both parts, *Doctor Faustus* in both the A and B texts, *Edward II*, *The Jew of Malta*, *Dido*, *The Massacre at Paris*, *Hero and Leander*, the Ovid and Lucan translations, *The Passionate Shepherd* — are in the restricted half. None of them are imported, and no setting will import them.

One Marlowe file is freely licensed, and it isn't by Marlowe: the *Faust Book*, the anonymous English translation of the German *Historia von D. Johann Fausten* that he used as his source for *Doctor Faustus*. Perseus files it under his name because that's what it's a source for, and the import follows Perseus's filing, so the library lists it under Christopher Marlowe. It's a genuine text and worth reading next to the play — but the play isn't here, and the attribution is Perseus's rather than a claim about who wrote it.

Shakespeare, Holinshed, Hakluyt, Sidney, James I, Wilson and Peacham are all imported in full; Shakespeare alone is 43 works. What's missing is Marlowe.

***Doctor Faustus* itself is available from a different step.** The Early English Books step installs both of its texts, the A-text of 1604 and the B-text of 1616, as the Text Creation Partnership transcribed them from the printed quartos — under CC0, so with no restriction at all. They are filed under the same Christopher Marlowe as the *Faust Book*, so the play and its source sit together. The rest of Marlowe's work is still not here.

## Platform

One app runs on Windows, the Mac and Linux. It lives in [`src/ClassicaCodex.Mac`](src/ClassicaCodex.Mac/README.md), a name left over from when it was only the Mac's, and is built on [Avalonia](https://avaloniaui.net/) over the shared `ClassicaCodex.Core`, `ClassicaCodex.Data` and `ClassicaCodex.Ingestion` libraries. A library built on one system opens on the others. It has been the Windows download since 3.17.0 — see [On Windows](src/ClassicaCodex.Mac/README.md#on-windows) for building the zip — and the Mac release is a preview: see [On a Mac](#on-a-mac). On Linux it is a preview you build yourself for now: see [On Linux](src/ClassicaCodex.Mac/README.md#on-linux).

The classic Windows app, built on WinForms, is in [`src/ClassicaCodex.UI`](src/ClassicaCodex.UI). It was the Windows download up to 3.16.1. It still builds and its tests still run, and `scripts/publish-classic-release.ps1` builds it the way its releases were. [`WINDOWS-PARITY.md`](src/ClassicaCodex.Mac/WINDOWS-PARITY.md) goes through it window by window against the new app.

### Building from source

Not necessary to use the app — the release ZIP is self-contained. If you want to build it anyway, you'll need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Clone the repo and either open `ClassicaCodex.sln` in Visual Studio 2026 or later, or run `dotnet build` from the command line, and `dotnet run --project src/ClassicaCodex.Mac` starts the app. `src\ClassicaCodex.Mac\packaging\build-windows.ps1` makes the Windows zip, and `scripts/publish-release.ps1` makes both release zips from a clean tree. Everything after that is the same setup wizard.

### Checking display scaling

If you change anything about how a window of the classic WinForms app is laid out, run this at more than one display scaling:

```
dotnet run --project tools/DisplayScalingAudit -c Release
```

It opens every window that takes no arguments and reports any caption without room to draw, naming the report for the scaling it finds. Set the scaling in Settings → System → Display → Scale and run it once at each, then compare: the 100% report is the baseline, and what matters is anything new above it.

This exists because until 3.6.2 the scaling did nothing at all, and that survived six releases — at 100% a broken scale factor and a correct one are the same number, so no test could see it and no amount of care at 100% would have found it.

## License

The code in this repository is [MIT licensed](LICENSE). That covers the application itself, not the data it downloads at setup — see [Data sources & licensing](#data-sources--licensing) above for those.

## Notes on the stylometry tool

The stylometry feature was built to work on a real disputed-authorship question
— the *Rhesus* transmitted under Euripides' name — and the write-up of what came
of that is in [docs/stylometry-notes.md](docs/stylometry-notes.md).

The short version, because it matters for anyone using the feature:

- It surfaced four genuine corpus bugs, now fixed. The largest: the TEI parser
  was ingesting critical apparatus as running text, so editors' surnames and
  manuscript sigla were being counted as Greek vocabulary. About 17,000
  characters of First1KGreek's *Agamemnon* were apparatus — and Perseus files
  carry the same material as inline notes.
- **Depth to first outsider does not work as an attribution measure.** It varied
  by up to 20 ranks for a single work on a 500-token change in sample size. It
  is a rank position, and rank positions track text length however you correct
  for them.
- **Delta floor is more robust** and shows no length effect, but the one
  promising result it produced failed to replicate at a different sample size.
- It did not answer the authorship question, and the write-up says so.

Delta measures similarity of word-frequency profile. On a same-genre corpus that
comes apart from authorship more than is comfortable. The tool includes a
stability comparison and a length-confound test because both are needed before
any ranking should be believed, and a validation bench because those two were
not enough — four separate measures turned out to be reading text length or
baseline margin rather than style, each caught by checking rather than by
suspecting.

## Status

Version 3.21.0, which adds English for nine plays of Aristophanes and lets Go to Citation read a whole footnote; 3.20.1 took the medieval French texts out of Setup. Since 3.17.0 the Windows download is the app the Mac and Linux run; up to 3.16.1 it was the classic WinForms app.

Version 1 was a reader. Version 2 made it a searchable, taggable,
cross-referenced library and added the translation workbench. Version 3 adds the
Medieval Nordic manuscript reader and its editorial apparatus — a different kind
of text from the printed editions the rest of the library holds, and the first
material here where the manuscript evidence is visible rather than settled.

3.4.0 came out of an audit rather than a plan, and its largest finding is that
a good deal of the Latin corpus was never being ingested. Perseus catalogues
each folder in a file naming what is inside it; 65 of `canonical-latinLit`'s 399
work folders and six of its author folders carry no such file, and the ingest
passed over them without recording anything. 197 edition files went nowhere
while setup reported success — Bede's *Historia ecclesiastica*, Cato's *De agri
cultura*, Apicius, Sidonius, Augustine's letters, the whole Appendix Vergiliana,
Petronius' fragments, Livy's *Periochae* and four of the six Livy editions
Perseus carries. The Greek corpus catalogues everything, which is why this took
a while to notice. A folder without a catalogue is now rebuilt from the files in
it, and the Latin corpus ingests 684 of its 687 edition files. The three it
still refuses are malformed XML in the Perseus source — one undeclared entity
and two stray end tags — and setup names them now instead of letting them
vanish. **If you have a Latin library, re-run that setup step.**

A second route to the same hole, found separately: each setup step decided
whether it had already run by asking whether the library held any author in its
namespace, and a namespace is shared. Once CSEL and the Patrologia Latina
existed, installing either one answered for classical Latin, the step was
skipped, and Virgil never arrived. Steps now ask about their own collection.

The same audit found the *Satyricon* missing a fifth of its prose — Petronius
quotes verse inside his narrative, and the parser took the poems and dropped
what surrounded them — and 1,679 editor's notes keyed to citations no passage
answered to. Both are fixed and both were measured, before and after, against
the corpus rather than against a test case. The word index also stopped storing
itself twice, which cut the index roughly in half, and
the hexameter scanner reached the surface: Word Study now says what the metre
makes of the word you picked, which for Latin is the only thing that can, since
no edition prints the vowel lengths that tell a nominative from an ablative.

3.3.0 spends what 3.2.0 bought. Holding seven collections means holding some
works twice, and two independent printings of one text are the raw material of a
collation — so the app now compares them and says where their editors disagreed.
The whole difficulty is that a byte-for-byte comparison calls almost every line
different, which is worse than no comparison because it looks like evidence. So
differences are graded: punctuation, spelling, line division, and — the only one
that is a reading — the words. Measured across this library that is the
difference between "58% of lines differ" and "19% do", and the 19% are real
variants. Every collation exports to CSV, text or Excel with its counts and its
cautions attached.

3.3.1 extends that to the rest of the result screens. Twelve of them could
already export their passages as prose — plain text, Word, PDF, for quoting —
and four could export a table. The two had never been laid over each other, so
bookmarks could be written as a document but not as rows, and the stylometry
screen that produces the actual result could not be exported at all, though
every bench built to check that result could.

3.2.0 takes the library from three collections to seven — CSEL, the Patrologia
Latina, and Bodin — and then deals with the consequence of that, which is that
collections overlap. Two of them can hold the same work, and once that is true
the app has to answer questions it never had to before: which collection am I
searching, which one does this work open on, which collection is this passage
even from. Search, the library tree and the recent-search list all narrow by
collection now, and a default collection settles which edition opens.

The overlap also exposed a text the reader could not show at all. First1KGreek
carries the notes published alongside the Septuagint Isaiah as a separate
edition, and a gap in how CTS version identifiers were read left it classified
as neither original nor translation — so it was ingested, indexed, returned by
searches, and impossible to open. Three thousand lines you could read in a
results list and nowhere else.

3.1.0 adds a validation bench for the stylometry: leave-one-out validation, a
parameter-stability grid, and controlled perturbation with synthetic
contamination. It exists because the stylometry was producing results faster
than it could check them, and everything it has produced since has been
negative. Five candidate findings dissolved under it; the sixth is a bound on
the method itself — on this corpus Burrows's Delta cannot reliably detect a
second hand contributing less than about a third of a play. A null result is
worth little without that number, so the bench now computes it on every sweep.

A positive control decides whether that null is about the method or about the
bench: Plato against Homer separates at AUC 0.94, so the instrument works and
the tragic result is a fact about Greek tragedy. It also caught a bug that made
the method look weaker than it is — the hardest kind to notice in a project
whose every result so far had been negative.

The contamination is synthetic and drawn from a whole corpus, which is an
idealised donor rather than a real interpolation. That was recorded as an
unquantified caveat and is now measured: drawing each mixture from a single
donor work leaves the mean effect the same and raises the variance 1.43 times,
moving detection from AUC 0.76 to 0.74. The idealisation buys precision, not
power. Both modes are on the form.

Experiments save to the library with their seed, exact pool and settings, and
reload complete enough to re-run. Any results table right-clicks to CSV,
tab-separated text or Excel, at full precision and with the settings in the
header.

The places map grew from 100 places to 200 — the second hundred harvested from
the Getty records Perseus embeds in its English Herodotus — and gained a kind
per place: cities, sanctuaries, battlefields, regions and islands, rivers and
seas, each with its own pin colour and each switchable off. Two hundred names
at Mediterranean scale is more than can be read at once, so labels are now
placed only where they fit, in order of how often you have tagged the place.
Every pin still draws: the pin is what you click.

Submenus are themed properly for the first time. The theme walk stopped at the
top level of a context menu, so every submenu in the app kept the system
default — dark ink on a dark surface, invisible in dark mode and findable only
by knowing it was there.

Three older bugs surfaced while testing all this: saved searches were missing
from databases created fresh rather than upgraded, a schema-initialisation path
no test covered, and two copies of the place catalog resolving differently per
project. All fixed, and there is now a test that asks SQLite what a new database
actually contains rather than trusting a list.

3.0.1 was a corpus-accuracy release. Speech attributions were being dropped from
every play in the library — 42,448 of them in the Greek alone, and every Terence
comedy and Shakespeare play besides — along with list entries, colophons and the
Greek Anthology's poet attributions. Plato's attributions had the opposite
problem: they were being counted as vocabulary, so Gorgias read as 4.1% "ΣΩ." by
word count. Text nodes now record what kind of thing they are, which lets the
reader show a play's speakers while the word counts and the stylometry ignore
them.

Re-ingesting is what applies this to an existing library — the text that was
dropped was never stored, so a migration cannot recover it. Citation references
are unchanged, so annotations, bookmarks and tags survive re-ingesting intact.

The schema has moved through thirty-eight migrations. Existing databases upgrade in
place on first launch — annotations, bookmarks and tags are carried forward.

## Release history

Only the current release is published for download — it is always at
[the releases page](https://github.com/ClassicaCodex/ClassicaCodex/releases/latest).
Notes for every past version are in [`release-notes/`](release-notes/), newest
first. Those are historical: the download links and checksums in them refer to
the versions they describe, not to the current one.

## Questions, ideas, and things that break

- **[Discussions](https://github.com/ClassicaCodex/ClassicaCodex/discussions)** —
  questions about using it, and anything you want it to do that it doesn't.
  **[Ideas](https://github.com/ClassicaCodex/ClassicaCodex/discussions/categories/ideas)**
  is the right category for a feature you'd like; if you work with a corpus this
  doesn't carry yet, say so there.
- **[Issues](https://github.com/ClassicaCodex/ClassicaCodex/issues)** — something
  broken. The version, what you were doing, and what you expected instead is
  plenty; a screenshot helps if it's visual.

One person maintains this, so answers won't always be quick, but everything gets
read. Reports about the corpus are especially welcome — if a text you know well
looks wrong, truncated, or missing, that is worth telling me about, because it is
exactly the kind of thing that hides in a library this size.

Built for my own reading, and shared in case it's useful to someone else doing
the same thing.

