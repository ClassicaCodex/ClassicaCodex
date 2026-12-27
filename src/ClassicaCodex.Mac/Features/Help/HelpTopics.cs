namespace ClassicaCodex.Mac.Features.Help;

/// <summary>
/// The help text: the Windows HelpForm's topics, all of them, said the way the
/// Mac app does things - ⌘ for Ctrl, Option for Alt, the Finder, the menu bar
/// where Windows has a toolbar button, the keychain where Windows has a file.
///
/// It deliberately describes what the app actually does - including the places
/// where results are approximate - so a new user isn't left guessing whether
/// something is broken or simply working as well as the source data allows.
///
/// The format is the Windows one, because that is where the text comes from
/// and where it will keep changing: blank lines between blocks, and three
/// spaces of indent for each level under a heading. HelpWindow turns that
/// outline into headings, paragraphs and lists rather than showing it as a
/// block of indented plain text. The tokens in percent signs are the folders
/// this Mac actually uses, filled in when a topic is shown.
/// </summary>
internal static class HelpTopics
{
    public static readonly (string Title, string Body)[] All =
    {
        ("Getting started", """
Classica Codex reads the Perseus Digital Library - the Greek and Latin classics, their English translations, dictionaries, and the linguistic data that makes searching them work properly - plus several optional collections that extend it further:

   Post-Classical Greek - Greek writing from after the classical period into late antiquity.
   Latin Church Fathers (CSEL) - the critical editions of Augustine, Ambrose, Jerome, Cyprian and their contemporaries, from the volumes out of copyright.
   Patrologia Latina - Migne's collection, Tertullian to the twelfth century, and much the largest thing here. A 19th-century reprint rather than a critical edition: where a work appears in both, CSEL is the text scholars cite and this is the wider net. Both can sit side by side, and the same work simply gains a second edition in the edition menu.
   Renaissance English - Shakespeare and the other writers who reworked classical material in English.
   Political Theory - Bodin's Six Books of the Commonwealth in French, Latin and English. One work rather than a corpus, and worth having because the French of 1577 and the Latin of 1586 are both Bodin: putting his own two versions side by side in the reader is a comparison you cannot usually make.
   Medieval Nordic manuscripts - see Manuscripts and editorial notes.

Everything starts in Setup - File > Setup…, or Setup at the foot of the sidebar's Tools list. It asks how you'd like to set things up:

Guided Setup (recommended)
   One step at a time: first the database (where your library, tags, and bookmarks live), then each data source in turn, then the word index - plain language throughout, no file paths or repository URLs on screen. Every step after the database is optional; clicking Next without running one just moves on, so you can go straight through to Finish having only set up the database, then come back for the rest whenever you like.

   On a genuine first run the Mac opens on Choose your library instead. Open Library… takes a library you already have - one copied from a PC opens exactly as it is, with nothing to download again - and Create a New Library… asks where the new file should go and then opens Setup on it.

Advanced Setup
   Everything on one screen instead: every data source as its own row with its own destination folder, downloaded and ingested independently, in whatever order suits. Already have the repositories downloaded yourself? Point straight at those folders instead of fetching them again - same result, no second copy.

Both do the exact same underlying work; Guided Setup just does it one thing at a time with plain-language explanations and lets you skip whatever you don't need yet.

Whichever you use, once the texts are in, build the word index (its own step in Guided Setup, its own section in Advanced Setup). This is what makes searching fast - without it, every search scans the whole corpus once per word form. It takes a few minutes and can be rerun at any time.

Downloads are large and take a while. Run one at a time and let each finish.
"""),

        ("Reading texts", """
Pick an author in the library on the left, then a work beneath it. The original-language text loads on the left page, its translation on the right, and the toolbar above them names the work, its author and the author's dates.

Two editions of the same thing
   The menu at the top of each page lists every edition of that work you have. Where a work has several translations, you can switch between translators freely - the other pane stays where it is. The original-language side can carry more than one edition too, when a later collection added an alternate older edition of a work Perseus already had (a couple of Sophocles' plays, among others) - each entry in the menu names which.

   Which of them a work opens on is yours to set. the Default collection menu under General in Settings picks a collection, and any work carried by more than one opens on that collection's edition - Perseus and First1KGreek both have the Agamemnon, CSEL and Patrologia Latina share a good deal of Augustine. It is a preference, not a filter: the other editions stay in the menu in the same order, and only which one is already selected changes. Works that collection doesn't have open exactly as before, so a preference set once needs no maintenance as the library grows.

Collate Editions
   Where a work is held by two collections, Collate Editions in the Tools menu shows what the two editions disagree about. It is the one thing here that needs more than one collection to exist at all: a single corpus gives you one printing of a text and no way to know what it settled.

   Comparing two editions character by character reports almost every line as different, which is worse than no comparison because it looks like evidence. So differences are graded, and each passage is filed under the first kind that explains it:

      punctuation - spacing, case, brackets, the elision mark. Editorial brackets count here on purpose: one editor bracketing a word another prints plainly disagrees about the word's standing, not about whether the word is there.
      spelling - Greek accents and breathings, final sigma, Latin u/v and i/j, the ae digraph however it is written. Conventions editors differ on without changing which word is printed.
      line division - the same words broken across two lines at a different point, usually one edition hyphenating a word at a line end.
      THE WORDS - the editions print something different. This is the only one that is a reading, and the view opens on it.

   The counts above the list say whether a pairing is worth reading before you read any of it. On the Aeschylus pairings in a full library, roughly a fifth of shared lines differ in the words and the rest is typography.

   A work with more than two editions offers every pairing of them, and two editions from the same collection pair like any other — Perseus alone carries two editions of Ajax and of a dozen Plutarch works, which are two independent printings of one text and exactly what this is for. Where the collection names do not tell two pairings apart, the CTS version identifier is added.

   Some pairs cannot be collated, and the window says so rather than inventing a result. Two editions that divide a work differently can still collide on plain numbers - both label their passages 1, 2, 3 - so they look aligned and then disagree at every one. Where that happens the collation is refused with the reason.

   Export... writes what you are looking at to CSV, tab-separated text, or Excel — and right-clicking the list does the same, plus copying rows to the clipboard. The file carries the filter you had applied, both editions with their CTS identifiers, the counts, and any warning shown above the table. That matters more here than in most exports: four columns of Greek with no note of which two editions produced them, or that 89% of the lines differed, is a file that will be misread later.

   Nothing here says which reading is right. That is not a question the app can answer and it does not pretend to.

Scrolling and selection are synced between the two pages, by citation: a line of the original brings up the passage of the translation with the same number, or the section it falls in. Many translations are numbered less finely than the original, one section to thirty lines or more, so within a long section you may have to scroll the translation yourself; the original stays where it is while you do. A few translations are numbered in a way of their own, Cicero's letters among them, and those two pages do not follow each other. The chain-link button in the toolbar turns the link off, and so does View > Link the Two Pages, for reading the two at different places. Your choice is remembered.

Hover any line to see its citation reference.

Marks at the end of a line
   ?  an inquiry has been started from this passage
   #  it carries at least one tag
   ★  it is bookmarked
   “  a later author quotes it (see Quoted By, below)
   §  LSJ or Lewis & Short cites it (see Cited in the Dictionaries, below)

   All three appear together, in that order, on a line that has all three. A line tagged five times still shows one #: the mark says there is something recorded here, not how much.

   They are drawn, not stored - copying, exporting or searching a line gives you the text and nothing else, the same way an athetized line is shown in italic rather than by putting brackets into the words. Three plain characters rather than icons, in the accent colour - the same three the Windows app draws, so a line marked on either machine reads the same on both.

   The fourth, “, is not yours: it comes from the quotation links that ship with the app, and comes last. Nor is the fifth, §, which comes from the dictionaries' own citations.

Cited in the Dictionaries
   A line LSJ or Lewis & Short cites carries a § at its end. Right-click it and choose Cited in the Dictionaries to see the entries that cite it: the headword, the sense it is cited under, and the words the entry prints before the citation - usually the phrase it quotes and the meaning it gives it - with the whole entry a click further. Read down the list and it is a lexicographer's commentary on the line.

   The citations are the dictionaries' own, as the Perseus Digital Library marked them up. Each is matched to a line by its reference, and the dictionaries and the library's editions number many works differently: of 40 matched citations read against the passages they open, 37 opened the one the dictionary quotes, and the other three a section or chapter away, where the edition divides the text differently. Where the dictionary cites a chapter, the chapter's first line is the one marked. Citations to works your library does not hold, or numbers no edition in it follows (Plautus by act, scene and line; Aristotle by Bekker page where the edition has none), mark nothing.

   The dictionaries loaded before this version kept no citations. Run the Dictionaries step in Setup again to get them.

Quoted By
   A line later authors quote carries a “ at its end. Right-click it and choose Quoted By to see the quoting passages, earliest author first: each quoter's wording set against the edition's, with the words that differ marked, and Go to Passage to read the quotation where it stands. Back returns to the line.

   In the quoting passage the quoted words are underlined. Click them to go to the line they quote, or use Go to Quoted Passage on the right-click menu.

   The links were found by machine and nobody has checked them. Testimonia finds an author named beside a word of citing, then the line sharing at least two four-word runs with the words around the name: in each of two development samples of 40 of its citations, 37 were genuine. Afterlives matches Latin quotations of the classics by shared rare words and runs of words, named or not, and only its high-rated quotations ship: a second AI judged 35 of a sample of 40 genuine. Expect roughly one link in ten to be wrong. Each quoter says which search found it and how strongly.

   A link shows only where your library holds both passages. No text ships with the links - every word shown comes from your own library - and where your copy of a passage reads differently from the one a link was found in, the quoted words are found again by matching, and the window says so.

   They are per edition, not per work. A passage bookmarked in the Greek does not show a star opposite it in the translation, because that is a different passage with its own annotations - even though both sides carry the same citation reference. And because tags and bookmarks are recorded against that reference rather than an internal id, the marks come back after a corpus is re-ingested, along with the annotations they stand for.

   Marks added from the right-click menu appear at once. Deleting a tag or bookmark from the Tags or Bookmarks window clears its mark when that window closes.

Right-click (or Control-click) a line for:
   Copy Passage - the line's text on its own
   Start Inquiry from This Passage - begin with your own observation and a small question
   Tag This Line - file it under a name you choose
   Bookmark This Line - save it with a note
   Find Echoes - look for passages elsewhere that share rare wording
   Find Cross-Language Echo - the same idea across languages (see Translate)
   Reception History - the same, split into earlier and later authors
   Quoted By - the later passages that quote this line, on a line marked “
   Cited in the Dictionaries - the LSJ and Lewis & Short entries that cite this line, on a line marked §
   Go to Quoted Passage - the earlier line this passage quotes, on a passage with underlined words
   Fictional Ancient Reactions - the argument a work's first audiences might have had, staged and labelled as fiction, for the works that have one
   Translate - look up, generate, or listen to an English rendering of the line
   Word Study - look the words up properly
   Editor's Notes - the edition's apparatus for the line (see Manuscripts and editorial notes)
   Export - write the passage out to a file
   Read Aloud - hear the line in a macOS voice (see Translate)
   Show - which kinds of line the page shows, where an edition has more than one: speakers, stage directions, headings
   Citations in the Margin - each passage's reference beside it, on both pages

The library lists every author alphabetically. The Filter authors box at the top of the sidebar filters it by author name as you type - with a few thousand authors loaded, typing three letters beats scrolling. Clearing the box brings them all back, and ⌘L jumps to it. The switch above the box turns the sidebar between the library and the list of tools; ⌘1 and ⌘2 do the same.

Showing one collection at a time
   The funnel icon beside that box opens a list of the collections you have installed. Tick one or more and the tree narrows to them; leave them all unticked and you see everything. Hovering the icon says which state it is in, and it takes the accent colour while it is narrowing anything, since a filter you have forgotten you set looks exactly like a library that has lost half its contents.

   Works are filtered as well as authors, so an author only appears while one of their works does. That matters where an author is in more than one collection: Ambrose has works in both the Church Fathers and the Patrologia Latina, and narrowing to one shows him with just that collection's works beneath him rather than all of them.

   The list is built from what is actually in your library rather than from what could have been installed, so it is right even if you have since deleted the downloaded files. It only appears once you have more than one collection - with a single one there is nothing to choose between.

Favourites
   Right-click a work and choose Add to Favourites to mark it with a star. The star button beside the filter box then narrows the tree to favourites only, and authors with nothing favourited drop out rather than showing empty.

   A shortlist of the dozen texts you actually return to, out of a corpus of several thousand. Favourites are stored against the work's CTS URN rather than an internal number, so they survive a corpus being re-ingested - the same way tags, bookmarks and your reading position do.

Right-click a work in the library on the left for:
   View Details - everything known about the work and its editions
   Translate This Myself - the workbench, one passage at a time
   Create Translation - renders a whole work at once rather than a single line, see Translate
   Core Vocabulary - which words the work is made of, ranked by how much of it they account for
   Fictional Ancient Reactions - the staged debate, where the work has one
   Attribution - whether the work is accepted as its author's, disputed, or not by them at all
   Research - the Research Bench for the work
   Add to Favourites - mark it with a star, and filter the tree to favourites

View Details
   The catalogue entry for the work and each edition of it you have loaded - CTS URNs, language, translator, line counts - and, read straight from each edition's source file, the publication details its TEI header carries: who edited it, which printed edition it was digitised from, the publisher and year, and the licence.

   That printed source line is usually the one worth having. "Homer, Homeri Opera, David B. Monro, Thomas W. Allen, Oxford, Clarendon Press, 1920" tells you exactly which text you're reading, which matters before quoting it anywhere.

   This is read from the file each time you ask rather than stored in the library, so it needs the corpus files still to be where setup put them. If you've since deleted them the reader carries on working perfectly and this view simply says the header isn't available for that edition.

Back and Forward
   The two arrows at the left of the toolbar retrace where you have been. Ten things in this app end in "jump to it" - a search result, a concordance line, an echo, a place on the map, a figure in the myth network - and following one used to cost you the passage you were reading. ⌘[ and ⌘] do the same, as in Safari, and both are in the Go menu.

   This is a record of the current session only, and is not kept when the app closes. Where you left off, which is remembered, is a separate thing.

Go to Citation
   ⌘G, in the Go menu, opens a passage from a citation: an edition's identifier, a space and a reference, which is what the Atlas of Ancient Myth and the reports built from this library copy when you click one of their references - tlg0020.tlg001.perseus-grc2 457. If the clipboard holds a citation it is filled in already, and the line it names is shown beneath it before you press Return.

   A work's identifier will do in place of an edition's (tlg0020.tlg001 457), and so will a whole CTS URN (urn:cts:greekLit:tlg0020.tlg001.perseus-grc2:457). A range opens at its first line. If the citation names an edition your library does not have, the same work is searched in the edition it does have, and the window says so, since the two may be numbered differently. A museum object the Atlas cites, artifact:London E 163, opens in the Art and Archaeology browser.

   References as books print them work too: Thuc. 2.40.1, Pl. Resp. 514a, Verg. Aen. 4.1, Cic. Off. 1.22, or the names written out, Plato, Republic 514a. The abbreviations are the ones LSJ and Lewis & Short use, and the longer forms most books use instead: Thuc. as well as LSJ's Th., Resp. as well as R. Paste a whole footnote and every reference in it is listed with its line; Return opens the one chosen and moves to the next, and the window stays open until you close it. A number alone after a reference is in the same work (Hdt. 1.1, 5.3), id. is the same author and ibid. the same work, and an orator is cited by speech (Dem. 18.169). A footnote's line is looked for in the Greek or Latin before any translation, and opens in a translation only where the original is numbered differently.

Keyboard shortcuts
   Escape closes any window you are looking at - a results list, a map, a comparison - and so does ⌘W, as in any Mac app. Escape deliberately does nothing in Setup or while a corpus is being ingested, where it would abandon work halfway rather than dismiss a view.

   In the reader: ⌘F opens Search, ⌘G opens a copied citation, ⌘L jumps to the author filter (switching the sidebar to the library if it is showing the tools), ⌘? opens this help, and ⌘[ and ⌘] walk back and forward through the passages you have jumped to - the same keys Safari uses, for the same reason.

   ⇧⌘C copies the selected passage and ⌘E exports it. ⌘+, ⌘- and ⌘0 make the text bigger, smaller and its usual size again. ⌥⌘S hides and shows the sidebar, ⌘1 and ⌘2 switch it between the library and the tools, and ⇧⌘T shows every tool at once. Every command is in the menu bar with its key beside it, which is the place to look for one not listed here.

   In the translation workbench: ⌘Return saves the passage and moves to the next one, ⌘S saves without moving, ⌘G opens the Go to list, and Option-Left and Option-Right move a passage at a time. None of these are unmodified keys, because Return has to keep making a new line in your translation and Escape has to stay available to the text box rather than discarding what you have half written.

Where you left off
   The app reopens the last passage you were reading. It is remembered as the work's CTS URN and the citation reference rather than as an internal identifier, so it still points at the same passage after a corpus is re-ingested - and if that work or line is no longer there, the app simply opens as it always did rather than complaining.

   Only clicking a line updates it. Jumping to a search result or a tagged passage moves the reader without changing where you left off, so following a reference doesn't cost you your place.

   If reopening a long work at launch feels slow, turn off "Reopen the passage I was last reading" under General in Settings. Your place is still recorded either way, so switching it back on picks up where you were rather than starting over.

View Preface
   Some translations carry a translator's preface or similar front matter. It has nothing on the original side to line up against, so it's kept out of the reader rather than sitting at the top of the text looking like the first line of the work. Where an edition has one, "View Preface…" appears on that page's right-click menu.

And if, patient reader, you would step beyond the words and meet your fate... return to the main window and press ⌃⇧F12 - Control, Shift and F12, with fn if your keyboard asks for it. The bronze is drawn. The thunder answers. Tread carefully: the oracle has warned you.
"""),

        ("Translate", """
Right-click a line and choose Translate, just above Word Study.

Ingested Translation
   If a translation edition of the work is loaded in the translation pane, this looks up the same passage in it automatically - the same citation matching Export's bilingual mode already uses, so it still lines up correctly even where the translation divides its text more coarsely than the original.

AI Translation
   An optional online-assisted part of Classica Codex. Two providers, side by side, since they trade off differently rather than one simply being better:

   Claude (Anthropic)
      Costs money - there's no free tier, though a single passage runs a small fraction of a cent. Doesn't train on what you send it. Needs its own developer account and API key, separate from a claude.ai login or a Claude Pro/Max subscription even if you already have one.

   Gemini (Google)
      Genuinely free - no payment method, no expiration, through Google AI Studio. The tradeoff: Google's free tier may use what you send it to improve their models, so this one isn't private the way Claude's API is. Worth knowing before choosing it for anything you'd rather not have looked at.

   Whichever you pick needs an internet connection. Nothing is sent until you click a button, and by default the app asks you to confirm every single time before it does. That confirmation also covers Research Bench Gemini calls and can be turned off from AI Translation Settings, in the Tools menu, once you're comfortable with it - it's a preference, not a one-time warning. Crossref publication discovery and live artifact images are separate online lookups described in Research Bench and Places Map below.

   Keys are kept in your login keychain, under "Classica Codex" in Keychain Access - where macOS keeps every other app's passwords - rather than in a file. Another account on the same Mac can't read them.

Read Aloud
   In the same window, above AI Translation, and straight from a line's right-click menu, with Stop Reading beside it while it speaks. Speaks the selected passage using whatever voices macOS already has installed - completely offline, nothing sent anywhere, no key needed. Greek is transliterated phonetically first: macOS has voices for modern Greek but none for the ancient language, so Greek is read through Latin letters. Latin and English are read as-is.

   The voices are the Mac's own, from System Settings > Accessibility > Spoken Content > System voice > Manage Voices. This app can't add voices macOS doesn't already have - add one there and it will appear here.

Core Vocabulary (right-click a work, or the Tools menu)
   Every headword in the work, ranked by how many of its running words that headword accounts for, with a running total beside it. The line at the top is the useful one: learn the top so-many headwords and you can read half the work, so-many more and you reach four fifths.

   This is the standard apparatus of learning a classical language, and it is the thing to look at before starting a text rather than after. A work is rarely hard because its grammar is exotic; it is hard because every third word is unknown, and a few hundred headwords carry most of any Greek or Latin author.

   Counted from the text itself rather than from the word index. The index records each word once per line - it answers which lines contain a word, not how many times - so a frequency list built on it would be reporting line counts as word counts. That also means this is unaffected by the word index being out of date.

   Where a form could belong to more than one headword, its occurrences count towards every candidate rather than being split or assigned to a guess, and those rows say so. The running total still counts each word of the text once, so it stays a true share and cannot climb past everything. Forms with no lemma data at all are counted in the total but can never be covered by the list, and the figure at the bottom says what share of the work those are - on a work with thin lemma data the running total stops well short of everything, which is the honest answer rather than a flattering one.

Where should I start? (Go and Help menus)
   In the Go menu and the Help menu, and on the welcome page. A short list of works worth translating first, ordered roughly as they are taught, with a sentence on why each one. Only works actually in your library are shown. Picking one and clicking Translate This opens it straight in the workbench.

   It also names the ones to save for later - Aeschylus, Pindar, Sophocles and Thucydides in Greek, Tacitus, Persius and Lucretius in Latin. Greek choral lyric and Latin satire are genuinely difficult for professional scholars and the text itself is often uncertain. Starting there tells you nothing about whether you can learn the language, and nothing else in the app gives any sign that one text is ten times harder than another.

Translate This Myself (right-click a work in the library; in the Tools menu it is Translate It Yourself)
   A workbench for translating a text yourself, one passage at a time. It shows the passage, a list of its words, and your own translation box side by side.

   Whole Passage lays out every word of the passage in order with its dictionary headword and its grammatical form, so you can see how the sentence is put together and write a first attempt of your own rather than jumping straight to the AI button. Where a form could be more than one word - common in Greek - it uses the words around it to decide. A masculine accusative article in front of a form rules out a preposition; an adjective takes its gender and number from the noun beside it. That settles most of what a word cannot settle alone. Where nothing agrees, the alternatives are listed rather than one being chosen for you.

   The neighbours narrow the possibilities rather than choosing among them, and what is shown is what all the surviving readings agree on. So context adds detail where it genuinely settles something, and stays quiet where it doesn't.

   It also claims only what a form actually determines. The genitive plural article is the same word in all three genders, and every neuter nominative is also an accusative, so those forms are shown as "article: genitive plural" and "adjective: neuter plural" rather than picking a gender or case the word itself cannot tell you.

   It shows no dictionary meanings, on purpose. LSJ and Lewis & Short mix definitions with manuscript notes and grammatical cross-references, and no reliable way was found to tell them apart automatically - a wrong meaning presented to someone still learning is worse than none. Click a word on the left for its full entry, where an apparatus note is at least visible as one.

   Word Study opens the passage in the full word study window with whichever word you had selected already chosen, and its occurrences narrowed to the work you are translating - how this author uses the word here, rather than a corpus-wide count that stops at the result limit. Choose Texts widens or narrows that to any set of works you like.

   Alphabet opens the letters of whatever language you are translating from, with the breathings, accents and iota subscript that sit on them. It is not a translation aid - it is for the step before, when you cannot yet read the script well enough to look a word up at all.

   Your own translations of the passage before and after are shown greyed above and below the box you type in, read-only so they can't be edited by accident. They are there for consistency as much as context: what goes wrong in a translation built over weeks is usually rendering the same word one way here and another way later, and this is the only place you would notice.

   The passage before and after the current one are shown dimmed around it. Citation references cut across sentences all the time in verse - a relative pronoun at the end of one passage often resolves in the next - so translating a clause with half of it off screen is how you end up confidently wrong.

   Go to jumps straight to any passage, and doubles as the progress view: every passage is listed with its citation reference, a tick once you have translated it, and enough text to recognise it by.

   The word list is every word of the passage in the order it appears, repeats included - it is meant to be walked alongside the sentence, so it has to match the sentence.

   Click any word to see its dictionary headword, its grammatical parse - case, tense, mood, voice - and the LSJ or Lewis and Short entry. All of it is looked up from the lemma and lexicon data you have loaded, not generated, so it is the same information a printed commentary would give.

   AI Translate Passage asks Gemini for a rendering of the whole passage. AI Translate Word asks what the selected word means in this particular line - which sense is in play and what it is doing in the sentence, the part a lexicon entry can't tell you. Both appear in the reference panel, never in your box: an answer that arrives already typed stops being something to weigh and becomes the answer. Both send text over the internet and are labelled as AI-generated where they appear.

   Check against picks which existing translation to measure yourself against, when the work has more than one. Nothing in the data records which original a translation was made from, so the app infers it from shared citation references and marks its best guess as "lines up with this text" - a default to change, not a decision made for you.

   If the work has two or more original-language editions, you are asked once which you are translating from. That choice decides the citation references every passage is filed under, so it can't be changed later without orphaning work already done.

   Compare published shows the chosen translation of the same passage, and stays disabled until you have written something - the button says which of the two reasons applies. Reading someone else's rendering first is the one thing that quietly removes the point of doing this at all.

   Each passage saves as you move on, so a work can be picked at over months. Reopening starts at the first passage you haven't done. Your translation is named when you begin and appears as its own edition everywhere - the reader, Compare Translations, search, and export.

Create Translation (right-click a work in the library, or the Tools menu)
   Translates an entire work, not one passage, into a new translation edition saved permanently to your library. This is the answer to how much of the Renaissance and Post-Classical Greek collections have no English translation at all.

   Gemini only, since this is bulk optional content generation rather than core reading. A long work means many requests over several minutes; progress saves after every batch, so closing the window - or hitting the free tier's daily limit - never loses what's already done. Reopen it later and it picks up where it stopped.

   A part-finished translation is a normal thing to have, so the edition menu says so: an AI translation that doesn't yet cover its whole source reads "INCOMPLETE: 412 of 965 lines translated". If Gemini made it, reopen Create Translation on that work to carry on. The note only appears on AI translations - a published translation divides the text differently from the original by choice, and counting its lines against the original's would say nothing useful.

   Many works that had no English in the library, and passages of others, already have an AI translation, made in advance, to install rather than make: see Classica Codex AI translations.

Find Cross-Language Echo (right-click a line)
   Find Echoes, described under Analysis tools, works by shared rare words - which by definition can't connect a Greek original to an English translation of something else. This fills exactly that gap: a shared image or idea across languages, where the wording has nothing in common.

   It compares against one work you choose, not the whole library, and it uses an AI provider, so the same caveats as AI Translation apply. Treat what it finds as candidates worth reading, not conclusions.
"""),

        ("Searching", """
Click Search in the toolbar, or press ⌘F, to open the search window. It stays open beside the reader rather than blocking it, so you can double-click a result, read it in context, and come straight back to the list.

Results are shown with the matched words highlighted. Double-click one to open it in the reader; right-click for Copy to Clipboard, or Export All Passages to write the whole result set to a document.

Match
   Whole words only - the default. The word itself, so "arm" no longer finds "arma", and every word you type has to be there. With the word index built (in Setup) it also matches through the spelling: accents and breathings, all three shapes of sigma, and both halves of Latin u/v and i/j. So μηνιν typed without accents finds the accented form, "iustitia" also finds editions printing "justitia", and a line pasted straight out of the reader finds itself. Without the index it still rejects substrings, but only finds the spelling you typed.
   Anywhere in the line - matches the letters you typed wherever they appear, so "arm" also finds "arma" and "harm". The one to reach for when hunting a stem or a fragment. It compares against the text as printed, so unlike whole words it cannot see past an accent the edition uses and you didn't type, or past u/v and i/j - "iustitia" finds a third of what is there. It is also much slower, since it reads every line rather than seeking an index.
   All words, any order - every word you typed must appear somewhere in the line, as substrings rather than whole words. Whole words only already requires all of them, so this is the one to use when the words themselves need to match loosely.

Narrowing
   Language - Greek, Latin, English, or any combination.
   Text - originals, translations, or both. Not the same as language: an English original and an English translation of a Greek text are both "English" and are not the same thing.
   Author and Era - one author, or a broad period.
   Tagged and Bookmarked - search only inside your own tagged passages, or only ones you've bookmarked.
   Collections - which of the downloaded collections to look in. Tick any number of them; leave them all unticked to search everything. This is a different question from Language: the Church Fathers and the classical Latin texts are both Latin, and "search only the Church Fathers" cannot be asked any other way. The button says how many are selected, and only appears once you have more than one collection.

Clear Filters resets the narrowing without clearing what you typed.

Every passage, or one row per document
   The Show box beside the results switches between the two. By passage is the default and lists every matching line. By document lists each work once with the number of matches in it - which is the better question when you want to know where a word is concentrated rather than read each occurrence.

   Double-click a document to list its matches; switch Show back to see every document again.

   The document list and the match total are counted across the whole library, not across the passages that fitted on screen. A search stops laying out passages at a limit, and the status line says when it has - but the counts beside it are of everything, so "5,634 matches across 878 documents by 231 authors" means that and not "of the ones we had room for". Opening one of those documents goes back for its own matches, so a work past the limit still lists in full.

Recent searches
   Every search you run is remembered, with its filters, and listed in the Recent box - most recent first, the last ten kept. There is nothing to save and nothing to tidy up.

   Pick one and it loads and runs straight away. Running the same search again moves it back to the top rather than listing it twice, so the list stays a record of what you have actually been doing.

   Each entry records the author by name and the era by its label, not by internal identifiers - so it still means the same thing after a corpus has been re-ingested, and if it names an author you no longer have loaded it simply finds nothing rather than quietly matching somebody else.

Era dates are the same rough consensus estimates the Timeline uses, which is why the periods are broad. An author counts as being in a period if their dates overlap it at all, so someone who straddles a boundary appears under both rather than falling between them.

Long searches stop at a limit rather than returning everything - a very common word can match tens of thousands of lines. When that happens the results say so plainly ("showing 500 of 5000+"), so a truncated list is never mistaken for a complete one. Narrow the search to see the rest.

A note on inflection: this search matches letters, not dictionary headwords - it does not expand a Greek verb into all its inflected forms. For that, use Word Study on a word in the reader, which does exactly that and lists every occurrence of the headword across the library.

Morphology Search (Tools menu)
   Searches by grammatical form instead of by word - every aorist optative, every genitive absolute, every superlative adjective. Where Word Study answers "what is this word doing?", this answers "where else does the language do this?". Pick the categories you care about and leave the rest as Any.

   This is a Greek feature in practice. Greek lemma data carries positional grammatical tags that this search is built around; the Latin data uses a coarser, differently-shaped vocabulary, so most combinations will find nothing on the Latin side. The form says so on screen rather than just returning an empty list.

   Choose Texts narrows the search to any set of works, the same picker Word Study uses. It matters more here: a pattern like every aorist optative matches tens of thousands of lines, the search stops at its result limit in author order, and what comes back is therefore the start of the alphabet rather than a sample of the corpus. Narrowing the scope is the only way to ask the question about a text you actually care about.

   In that picker, the Show box switches between all texts, the ones you have chosen, and the ones you have not. Picking through a couple of thousand works takes several rounds of filtering, and by the end there is no other way to see what you have accumulated - every choice you made is off screen the moment the filter moves on.
"""),

        ("Tags and the Myth Network", """
A tag is any label you attach to lines - a god, a hero, a place, a theme. Tag lines by hand from the reader's right-click menu, or in bulk:

Auto-Tag (inside Myth Network)
   Type a name, add any alternate spellings translators might use (Athene, Pallas, Minerva), and search the whole corpus at once. Every match is listed with its passage so you can uncheck anything wrong before committing - a name search on a proper noun does over-match sometimes, and won't catch a figure referred to only by epithet.

The Myth Network
   Tags become nodes; two tags are linked when they occur together. Circle size is how often you've used a tag, line thickness how strongly two co-occur.

   A tag naming an Olympian, a king, a hero, a place or an object gets a portrait inside its node - a hundred and fifteen are included. The match is on the tag's own text, so a tag called Zeus finds Zeus; anything else keeps the plain coloured node. Portraits appear only on nodes big enough to show one, which means tags you've used half a dozen times or more - below that a face is a smudge, and those are the tags you least need to pick out anyway. The category shape stays as a ring around the portrait, so it still tells you gods from kings.

   To add your own or replace one, put a PNG in a "Figures" folder beside your database file, named for the tag. Those take precedence over the ones shipped with the app.

   Co-occurrence has two settings. "Same work" links tags appearing anywhere in the same text - a weak signal once encyclopedic sources are loaded, since those mention nearly everyone. "Same passage" requires them to actually appear near each other, which is usually what you want. The window sets how near.

   Click a node for its passages; click a line between two nodes to see exactly which passages connect them.

   Shapes lets you give each tag category its own shape - gods as circles, heroes as squares, places as triangles.

   Right-click a node to see related artifacts from the Art & Archaeology collection, if you've loaded it.

Bookmarks (toolbar, ⇧⌘B)
   Everything you've bookmarked, newest first, with your note beneath each. Double-click one to jump to it.

   Bookmarks and tags are pinned to a passage's citation reference, not to a position in the file, so re-ingesting a corpus doesn't disturb them. If a text is ever removed or re-ingested with different citation references, any bookmark on a passage that isn't currently in the library goes quiet rather than being deleted - the window says how many are in that state, and they come back on their own if that text is loaded again.

Compare Sources
   From the Tag Browser - the Tags button in the toolbar - pick a tag and then two or more works it appears in, and read them in side-by-side columns - Hesiod, Aeschylus, and Ovid on Prometheus all at once.
"""),

        ("Word Study and dictionaries", """
Right-click a line and choose Word Study, then click any word in it.

Occurrences start scoped to the work you are reading, because the corpus-wide count for a common word runs to thousands of lines, stops at the result limit, and tells you only that the word is common. Choose Texts picks any set of works instead - one text, a trilogy, an author's whole output, or everything. The list is filterable, since a full corpus runs to thousands of works. Right-click it to select or unselect everything the filter is currently showing, which is the quick way to take an author's whole output: type their name, right-click, select all shown.

You'll get the dictionary headwords that form could come from (sometimes more than one - that ambiguity is real and worth seeing rather than having it guessed away), the full paradigm of attested forms, the dictionary entry itself, and every occurrence across the corpus.

Dictionary entries come from Liddell-Scott-Jones for Greek and Lewis & Short for Latin. Load them from Setup if you haven't.

Each entry keeps its citations where the dictionary printed them, set back in a smaller, fainter face so the definition reads first. A citation in the accent colour opens a passage of your library: hover it to see the line, click it to go there - the window stays open for the next one, and Back in the reader returns to where you were. A citation in grey names a work or a numbering your library does not have, and is shown as printed. Dictionaries loaded before this version kept no citations; run the Dictionaries step in Setup again to add them.
"""),

        ("Analysis tools", """
Concordance
   A keyword-in-context view: every occurrence of a word lined up with what comes before and after, so patterns of usage are visible at a glance.

   Of a word, not of a stem: it matches whole words through the word index, so it reads past accents, lunate sigma and u/v the way the search window's default does, and the keyword column shows the word as that edition prints it. For every inflected form of a headword instead, use Word Study, which asks the lemma data rather than guessing from spelling.

Stylometry
   Compares writing style using Burrows's Delta, a standard authorship-attribution measure based on how often each author reaches for common function words. Runs on original-language texts, since it's comparing the actual words an author wrote.

   Delta measures how similar two texts are in their word-frequency profile. That is not the same as measuring who wrote them, and on a corpus where everything is the same genre the two come apart more than you might expect. The controls are there to let you find out whether a result is about the text or about the settings.

   How text is counted
      Fold accents merges differently-accented forms of the same letters. It removes inconsistent accentuation between editions, at the cost of merging genuinely distinct words. Most frequent words sets how many features Delta compares on; Burrows used 150, and anything much below 100 gets unstable.

   Which works to compare against
      Skip fragment collections and indices keeps out things that are not single compositions - a Fragmenta is an anthology assembled by a modern editor out of quotations spanning centuries, and an index is a word list. Neither has an authorial style, and both distort what normal looks like for everything else.

      Minimum length drops works too short to measure reliably. Below roughly 2,500 tokens, word frequencies are noisy enough that a text's Delta says more about its length than its author.

      Sample size splits every work into equal-size random word samples, so nothing is compared against a text much longer or shorter than itself. Without it, longer texts systematically look more like everything - this is the single largest confound in the method. Remainder words are discarded, which is reported after a run.

   Save run and Run whole author
      A single Delta figure is close to meaningless alone; the useful question is always comparative. Run whole author computes and saves every work by one author at the current settings, which gives you a reference distribution to read an individual result against. Compare Runs then shows where each work sits in it.

   Reading the results honestly
      Vary a setting and re-run. If a work's position moves, the position was about the setting.

      Check the length confound before believing a ranking. If a measure correlates with token count, the ranking is measuring how much text there is. Four separate measures turned out to be doing exactly that, so the Validation window now computes the correlation on every run rather than leaving it on a tab someone has to remember to open.

      Depth to first outsider - how far down a work's neighbour list you get before another author appears - is shown because watching it move is instructive, but it is not reliable for attribution. In testing it varied by up to 20 ranks for a single work on a 500-token change in sample size. Delta floor, the distance to the nearest neighbour, is more stable.

      Replicate at more than one sample size before believing anything. In the work this feature was built for, the single most promising result turned out to be an artifact of which words happened to fall into one sample.

The validation bench
   Three windows that exist to attack a result rather than produce one. They open from each other: Validate settings on the Stylometry window, then Test parameter stability and Perturbation series from there.

   Validation - can these settings recover known texts?
      Hides one work at a time and asks whether the method puts it back with its own author. Reports margin - mean Delta to other authors minus mean Delta to its own - along with the correlation between margin and text length, which is the thing to read first. On a same-genre pool recovery saturates at 100% and tells you nothing; the correlation is what says whether a ranking is about style or about size.

   Stability - does the result survive a change of settings?
      Runs the validation across a grid of sample sizes, feature counts and accent settings. Every cell carries a 95% band, because on a corpus of twenty works the spread across forty configurations can sit entirely inside the estimation error of any one of them. If the bands overlap, the ordering is noise and the summary says so rather than naming a best cell.

   Perturbation - how much disturbance before the method stops recognising it?
      Replaces a chosen percentage of a work's words with another author's and measures what happens to the margin. Replace mode holds the token count constant, so length cannot move while composition does.

      Always run the same-author control, which is on by default. A falling curve alone cannot tell disturbance by another author's style from disturbance as such - injecting a work's OWN author moves the margin the other way, and the two curves diverging is the evidence. If the control falls too, something is wrong with the experiment rather than interesting about the text.

      Run every work by this author sweeps the whole author and reports two things a single series cannot. The first is whether any work responds unusually once the part of its response that is predictable from its baseline margin has been fitted out - works with more margin to lose lose more of it, so a ranking on the raw drop mostly rediscovers which work has the least. The second is detection power: how large a contamination this method could find on this corpus at all, as the probability of correctly ranking a contaminated work above a clean one. Read that before believing a null result. On the Greek tragic corpus nothing below about a third of a play is reliably detectable, which bounds what any negative finding there can mean.

      Save experiment stores a run in the library with its seed, its exact pool and every setting, so it can be reloaded and re-run. Load puts all of that back on the controls; if the pool has changed since, the status line says so, because a margin is a property of the comparison rather than of the text and is not comparable across pools.

   Right-click any results table to copy it or export to CSV, tab-separated text, or Excel. The export carries full precision rather than the rounded figures on screen, plus the seed and settings as a header, so the numbers cannot be separated from what produced them.

   docs/stylometry-notes.md in the repository is the longer write-up: what the tool found, what it got wrong, and why the authorship question it was built for came back unanswered. Six candidate findings appear there; five of them dissolved on checking, and how each one dissolved is the most useful part.

Find Echoes
   Looks for passages sharing unusually rare words with the one you started from. Rare-word overlap is a much stronger signal of allusion than shared common words - two authors both using "and" means nothing. These are candidates worth a human look, not proof of borrowing.

   It only compares like with like: original against original, translation against translation. It can't spot an echo between a Greek original and an English translation of something else, since those aren't the same words.

Reception History
   The same search, sorted into authors who wrote earlier than your passage (who may have influenced it) and later (who may be echoing it). Authors whose dates aren't on record can't be placed and are listed separately.

Timeline
   Every dated author in your library on a chronological axis. Dates are rough consensus estimates, not settled fact. Click an author for their works.

Compare Translations
   Two or more translations of the same work in side-by-side columns - three English Agamemnons at once, each independently scrollable. This is the one to reach for when the question is how translators differ; Compare Sources (from the Tag Browser) is for how different authors treat the same subject.

Places Map
   A map of the ancient world built from your own place tags. Click a place to see every passage that mentions it. Tick "Show all known places" to see the places the app can locate even where you haven't tagged anything there yet.

   The catalog holds two hundred places, sorted into cities, sanctuaries, battlefields, regions and islands, and rivers and seas. Each has its own pin colour, and the row of toggles above the map switches a kind off - two hundred names at Mediterranean scale is more than can be read at once, and most of the time you want one sort of thing. Names are drawn only where they fit, in order of how often you have tagged the place, so the ones you use win the space and more appear as you zoom in. Every pin is always drawn, whether or not it has room for a name.

   The categories are the reason you would look a place up rather than a gazetteer's ontology, and a few are arguable: Salamis is an island and a battle, Rhodes an island and a city on it, Delphi a sanctuary and a polis. Each takes the sense a classical text most often points at. Nothing is ever hidden from the map by that choice - only its colour and which toggle hides it.

   Real coastlines come from the optional World Map Data setup step; without it the map still works, just with rougher built-in shapes. If the Art & Archaeology collection is loaded, objects found at a place appear alongside its passages - descriptions are stored locally, while the photographs load from Perseus's own server as you view them, so that part needs a connection.
"""),

        ("Research Bench", """
Research Bench turns a work you have been reading or translating into a durable research workspace. Right-click the work in the library and choose Research…, or choose Research Bench… in the Research menu. Everything in the bench belongs to that work, while a work may have several independent projects.

The basic structure
   A project is the broad inquiry or working theory. Give it a useful name, record its scope in the project notes, and keep its status current rather than replacing it when your judgment changes.

   Status is active, on hold, concluded, or archived, and it takes effect as soon as you choose it. Archiving is not deletion: the questions, evidence and log are all kept, the Archive button becomes Restore, and the Show list above the project list decides which statuses you are looking at - Current, meaning everything except archived, being the default. A project opened directly from a passage inquiry appears whatever its status, so following a note never leads to an empty window.

   Questions break the project into things that can actually be answered. Evidence may be linked to one question or kept at project level. Reorder questions to match the investigation rather than the order in which they occurred to you.

   Evidence records what you have, where it came from, and what you currently think it does. Source text, provenance, canonical reference, stable identifier, relationship, review judgment, and your interpretation are separate fields deliberately. A quotation is not an argument, and an AI interpretation is not your judgment.

Starting from one passage
   Right-click a passage on either page and choose Start Inquiry from This Passage. The first screen stays deliberately small: the excerpt and citation are fixed in view, while you write what caught your attention and draft a question in your own words.

   Read closely, Compare, and Research are directions rather than conclusions. Read closely keeps attention on language and form; Compare suggests placing the passage beside another text, translation, genre, or reception; Research opens a larger path. The note is saved by the edition's CTS identity and citation, so it survives a corpus re-ingest.

   AI appears only after you choose Research. If requested, Gemini receives this one passage, its author/work/citation, and the two notes visible in the form - not the rest of the corpus, the Research Bench, or the database. Suggestions remain outside your draft until you select one, and anything copied into the question box stays editable.

   Turn this into a Research Bench project appears only after your observation and question have been saved. Promotion creates a normal project, an initial research question, and a manual primary-text evidence record carrying the excerpt, CTS references, and your note. The original inquiry remains linked to the project so reopening the passage can take you back to it.

Starting without a question
   Let AI Suggest a New Project is for the point where a work interests you but you do not yet know what to ask about it. It combines the work's attribution record, existing project titles, a bounded sample of its locally ingested original-language text, and optional Crossref publication metadata. Gemini proposes several established-debate, corpus-question, or explicitly novel-theory blueprints.

   Inspect a proposal before creating it. Each blueprint shows a central question, rival hypotheses, planned experiments, falsification criteria, locally keyed passages, and publications to investigate. Choosing one creates a normal project that you can rewrite or reject; it does not create conclusions or pretend that a suggested analysis has already run.

   Crossref receives only the scholarly search terms shown at the top of the window. It returns bibliographic metadata and, where a publisher deposited one, an abstract. Those publications enter the Reading Queue as unreviewed leads. A title or DOI is never treated as evidence of what its author argues. If Crossref is unavailable, project discovery continues from the local corpus alone.

   Gemini receives the context named in the confirmation dialog: project titles, attribution information, retrieved metadata, and a bounded corpus sample with opaque passage keys. Returned publication and passage keys are checked locally; invented keys are discarded. Prompt provenance and a fingerprint of the corpus sample are stored with accepted AI hypotheses and experiments.

Gathering evidence
   New evidence creates a manual record. Use a stable CTS or DOI identity where possible and record enough provenance that you could find the material again after re-ingesting the corpus or moving a source file.

   Attach saved stylometry run connects a real saved result to the project. Open this saved run in Stylometry returns to the normal analysis window with that run loaded, so the evidence can be checked against its pool and settings.

   AI: Find relevant corpus passages and AI: Challenge the working theory send the project context and a bounded original-language edition to Gemini. Returned citations must resolve against that exact local edition before anything is offered to you.

   What comes back is shown for review before it is kept: each candidate with its reference, relationship, the model's confidence and rationale, and the local corpus text the citation resolved to. Tick the ones worth having and only those are saved; Discard all writes nothing at all, not to the evidence register and not to the research log. What you keep is stored as an uncertain AI candidate carrying the local passage text, model, prompt, corpus fingerprint and generated time - never as accepted evidence, and never without your having said so.

   The Project audit points out missing references, unreviewed candidates, unsupported findings, and other traceability gaps. It checks the state of your record; it does not decide whether an argument is true.

Reading Queue and source work
   Project > Reading queue & passage notebook is upstream of evidence. Add a corpus passage, queue an existing source, or create an external reading. Record why it matters, the exact quotation or passage, and your reading notes in their separate boxes. Mark it Reviewed only after reading it, then Promote to evidence when it genuinely belongs in the argument.

   Project > Import RIS / BibTeX bibliography imports structured citations without flattening their fields. Bibliography & Zotero export writes RIS or BibTeX for another reference manager; the Zotero route requires Zotero's local integration to be available.

   Source files & page notes attaches a local PDF to evidence without putting the PDF inside the database. Classica Codex records its path, size, modification time, and SHA-256 fingerprint so replacement or disappearance is visible. Page annotations retain the page number, exact quotation, note, and review judgment.

   The Scholarly claims matrix records propositions attributed to scholars separately from the publications themselves. Name the claimant, transcribe or summarize the claim responsibly, provide an exact locator, link its source, and record your verification and stance. An imported citation does not become a scholarly claim automatically.

Testing explanations
   Project > Hypothesis Lab keeps rival explanations side by side. A hypothesis needs a testable statement, not merely a topic. The assessment matrix records whether each reviewed source supports, contradicts, contextualizes, or fails to discriminate between the alternatives, with strength and researcher notes kept explicit.

   Falsification experiments state the expected outcome and what result would count against the linked explanation before running anything. Open method tool sends a planned Stylometry, Corpus Investigator, Parallel Studio, Bibliography, or Reading Queue experiment to the appropriate normal workflow. Changing an experiment to Completed is a human action; an AI suggestion never marks itself complete.

   AI challenge asks Gemini for rival hypotheses and discriminating tests. Check only the proposals worth retaining. Accepted proposals preserve their AI origin but remain candidates, not facts.

Echoes and close reading
   Saved same-language and cross-language echo searches appear under Echo investigations. Each investigation retains the source passage, search method, settings, target passages, scores, AI provenance where applicable, and your pending, accepted, or rejected disposition.

   Parallel Passage Studio opens a saved pair for close reading. Classify the kind of connection, possible direction, motifs, and your own parallel note. AI may suggest shared features, differences, lexical observations, alternative explanations, and verification tasks, but its reading is stored separately from your classification.

   Intertextual Atlas visualizes reviewed passage relationships as a network. Its lines aggregate saved passage-level records; click a node or edge to inspect the underlying pairs rather than treating the picture as independent evidence.

   Corpus Investigator begins with a reviewed parallel and asks Gemini to find locally resolved passages that might confirm, complicate, or falsify it across a chosen corpus scope. Candidates stay pending until you inspect them.

Findings, synthesis, and export
   Project > Synthesis & findings is where evidence becomes a proposition. Link only evidence you have weighed and state its role for that particular finding. Project-level and finding-level relationships may differ because one source can matter in different ways to different claims.

   AI synthesis drafts a labelled candidate from the saved record. It is stored beside, never in place of, the researcher conclusion. Rewrite or reject it; changing a finding's status is always a human judgment.

   Export the research dossier to Markdown when you need a portable record. It includes questions, evidence and provenance, bibliography, claims, findings, hypotheses, experiments, echoes, and unresolved audit concerns so an argument does not become separated from how it was produced.

Reproducibility and history
   Corpus snapshots freeze the identities, editions, attribution judgments, counts, and ordered-text hashes behind a project. Compare a later snapshot before treating two runs as directly comparable.

   Research log is an append-only account of project changes. Removing a question or evidence item does not erase the human-readable history of what happened. Archiving a project is recoverable and is the normal way to put finished or abandoned work aside.

The governing rule throughout the bench is simple: AI and automated searches may propose where to look, but the human researcher decides what was read, what was verified, what counts as evidence, and what the evidence warrants.
"""),

        ("Exporting passages", """
There are two exports, for two different shapes of thing.

A run of lines from one work
   Right-click any line in the reader and choose Export…, or select it and press ⌘E (File > Export Passage…).

Scope
   A set number of lines from that point, everything to the end of the work, or the entire work from its beginning.

Options
   Show citation refs - the [1.1] markers, on or off
   Combine into one continuous passage - merge the lines into flowing text instead of one line per entry
   Include both original and translation - a bilingual document

Formats: plain text, Word (.docx), or PDF.

Every translation exported this way carries the edition it came from - "trans. Samuel Butler", "trans. Gemini (AI-generated)", or your own name if it is your workbench translation. Exported text outlives the application that produced it, and whether a rendering is a published translation, your own, or a machine's has to travel with it: that is the point at which text stops being something you are reading and becomes something you are pasting into an essay.

About bilingual export: the two editions are matched by citation reference, which is the only thing they genuinely share. Where a translation is divided more coarsely than the original - an English chapter covering a dozen Latin sections - it's matched to the section it covers and shown once. Introductions and cast lists that exist only in the translation are still included. The status line tells you how many lines actually paired.

A set of passages gathered from across the library
   Right-click anywhere in a results list and choose Export All Passages. Available wherever the app gathers passages from more than one work: the Tag Browser, Concordance, Word Study, Intertextual Echoes, Reception History, Auto-Tag, Morphology, Places Map, and Bookmarks.

   It exports the whole list, not the row you clicked - that's what the word "All" is doing there. It can give each line's author, work and reference, but not which edition the line comes from. A single passage already has its own export, from the reader.

Options
   Show citation refs - as above
   Show author and work - on by default here, since a set spanning twenty authors is unreadable without it
   Group by work, with headings - sorts by author and work and puts a heading over each. Turn it off to keep the list's own order, which for a concordance or an echo result is itself meaningful
   Include translations where available - pairs each passage with its counterpart edition, by citation ref, the same way bilingual export does. Passages whose work has no second edition loaded simply appear on their own; the status line says how many paired.

These documents always use a font that covers both Greek and Latin script, because a set gathered from across the library routinely contains both.
"""),

        ("Appearance and settings", """
Text size
   The Aa button in the toolbar sets how large Greek, Latin and English are drawn, in the reader and the translation workbench alike; Bigger Text, Smaller Text and Default Text Size in the View menu do the same on ⌘+, ⌘- and ⌘0. Polytonic Greek is the reason it exists: breathings, accents and iota subscript are what you need to see in order to look a word up at all, and at a small size on a high-resolution display they are a few pixels each.

   The two sizes are linked by default, because text at two different sizes in adjacent pages reads as a mistake rather than a setting. Untick "Keep the two the same size" if you want the Greek larger while keeping more English on screen. The pages follow the sliders as you drag.

Appearance
   The appearance button in the toolbar, or View > Appearance: Follow macOS, Parchment (light) or Lamplight (dark). Following macOS changes with the system - at sunset, if your Mac is set to Auto. Neither is maximum contrast, deliberately: Parchment is ink on paper rather than pure black on pure white, and Lamplight is warm greys rather than white on black - maximum contrast is harder to read for long stretches, which rather defeats the point. Your choice is remembered.

Your library
   Where the library, tags, and bookmarks are stored: one file. File > Open Library… switches to another, and File > New Library… starts an empty one wherever you choose and goes straight on into Setup - so separate libraries are simply separate files. A library copied from a PC opens as it is: the Mac brings its structure up to date the same way the Windows app does, and nothing has to be downloaded again. You're only asked for this on a first run, or if the file has been moved or deleted.
"""),

        ("Where your data lives", """
The library is a single SQLite file. By default:

   %DATABASE%

It holds everything you create - tags, bookmarks - alongside the ingested texts. Copying that one file backs up the lot, and Time Machine includes it with everything else. A copy anywhere else - another folder, another Mac, a PC - opens with File > Open Library…, which is also how to move it.

Downloaded source repositories default to:

   %DOWNLOADS%

and that folder can be chosen - the Download Folder step in Guided Setup, or the Download Folder button in Advanced Setup. A full set is about nine gigabytes, most of it the Greek and Latin lemma data, so it is worth putting somewhere with room - an external drive is fine - rather than on a startup disk that is nearly full.

Choosing a different folder decides where future downloads go. It does not move anything you have already fetched: those files stay where they are, and you can copy them across by hand or simply download them again.

Those are mostly working copies of public data. Deleting them costs nothing but the time to fetch them again; your tags and bookmarks live in the database, not in those folders. Two things in there are not re-fetchable, though: the Medieval Nordic manuscript files you saved by hand, and the work divisions you confirmed for them.

Preferences (appearance, category shapes, database and download locations, where the window was) sit in small files in:

   %PREFERENCES%

To open any of these in the Finder, choose Go > Go to Folder… (⇧⌘G) and paste the path. Folders inside ~/Library are otherwise hidden in the Finder.

None of the texts, dictionaries, or linguistic data belong to this app - see About for the full attribution and licensing.
"""),

        ("Manuscripts and editorial notes", """
Most of the library is printed editions - a text an editor settled long ago, with the manuscript evidence behind it out of sight. The Medieval Nordic material is different: those are transcriptions of particular manuscripts, made word by word from the parchment, and they carry the editor's working notes with them.

Reading levels
   Menota transcribes at up to three levels. Facsimile follows the page letter for letter, abbreviation marks and all. Diplomatic expands the abbreviations but keeps the scribe's own spelling. Normalised regularises spelling to a standard Old Norse orthography.

   The app reads one level per manuscript, chosen for whichever one covers nearly every word, and records it with the edition. Mixing them would produce a text belonging to no scribe and no dictionary, and nothing downstream could tell.

   This matters for Stylometry above all. Comparing a diplomatic text with a normalised one measures the scribes' spelling habits, not the authors' style - so the Menota survey reports each manuscript's level before anything is imported, and says which are safe to compare.

Editor's Notes
   The apparatus - right-click a line and choose Editor's Notes. Two kinds of entry appear here:

   A manuscript variant is a reading from another manuscript - the adopted reading, the alternative, and the witness it comes from. AM 63 fol's Heimskringla is collated against AM 18 fol throughout, and each of its 4,157 variants names that witness. Where a variant has no adopted reading, the other manuscript has text this one lacks.

   An editor's note is a comment: a ligature, a correction the scribe made, a worn passage, a leaf missing from the manuscript. Where the file names the editor responsible, that name appears too.

   Either can be read for the current line or for the whole edition. These are kept out of the text rather than read as part of it - a variant from another manuscript is not a word of this one, and reading them together would silently corrupt word counts, search, and every frequency measure built on them.

Citations
   A manuscript line is cited by leaf and line - "69r.2" is the second line of folio 69 recto. Menota also marks the pages of printed editions in the same files, and those are deliberately not used for citation: "161.11" would mean page 161 of a book published in 1931, which looks exactly like a folio you could find and is not one.

   Verse is cited by line number instead, because that is how verse is cited.

One file, several works
   A manuscript is a physical object that happens to contain whatever was bound into it, not a book with one author. The import shows what it found in each file and lets you merge divisions into a single work, split them, retitle them, or leave them out, before anything is written. Those decisions are saved beside the manuscript and reused next time.
"""),

        ("Medieval French", """
Five hundred texts of French as it was written between the ninth century and the fifteenth, from the Base de Français Médiéval at the ENS de Lyon. The *Chanson de Roland*, all four of Chrétien de Troyes's romances, *Aucassin et Nicolette*, the *Queste del saint Graal*, the *Roman de Renart*, Marie de France, Rutebeuf, Villon, and 281 fabliaux. Setup no longer offers it. The corpus is published one text at a time, and 500 separate downloads took far too long, so the step is withheld until there is a better way to provide the texts. A library that installed them before keeps every one, and what follows still describes them.

Two readings
   Most of these texts arrive twice, and the edition menu switches between them.

   The scribe's reading is what is on the parchment: abbreviations left unexpanded, and words run together where the manuscript runs them together — the opening of the fabliau *Aloul* is "Leflabeld'aloul", because that is how it is written. The editor's reading is "Le flabel d'Aloul".

   This matters for Stylometry for the same reason it matters in the Nordic and German collections: comparing a scribe's reading with an editor's measures the transcription, not the writing.

Citations
   Verse is cited by line and prose by section, which is how these texts are cited in print. A few of the prose texts number nothing, and those passages are numbered in order and shown in brackets so the number is visibly ours rather than the edition's.

Word Study
   Twenty-three of the texts carry their own word-by-word annotation — headword and part of speech for every word — so Word Study answers on those with no further download. The rest have no lemma data and Word Study will say so. There is no separate Old French lemma project to install.

   The headwords are the corpus's own, including its convention of marking a reconstructed form with an asterisk.

What is not here
   Six texts are marked by the corpus itself as not redistributable, and the import skips them and says how many. They are downloaded first, because the marking is inside the file and there is no way to know before reading it.

Terms
   Not one licence. 211 texts are Licence Ouverte 2.0, which asks only for attribution. The 281 fabliaux and 8 others are CC BY-NC-SA, which is noncommercial and share-alike — and among those 8 are the *Serments de Strasbourg* and the *Séquence de sainte Eulalie*, the two oldest texts in the French language. The README lists which is which.
"""),

        ("The Pyramid Texts", """
The oldest religious literature that survives anywhere: spells carved into the burial chambers of six pyramids at Saqqara between about 2350 and 2200 BC, so that the dead king might eat, breathe, rise and cross the sky. 519 spells in 3,089 passages, from Unas — whose pyramid is the first with any writing in it at all — through Teti, Pepi I, Merenre and Pepi II to Queen Neith. Install it from Setup; it is a 1 MB download.

Two scripts, not two spellings
   Each pyramid arrives twice, and the edition menu switches between them: "Egyptian (hieroglyphs)" is the signs on the wall, "Egyptian (transliteration)" is the Latin-letter convention Egyptologists read them in.

   This is a different thing from the two readings in the French, German and Nordic collections, which are two spellings of one script. Neither of these is a normalisation of the other, and you want both — the signs cannot be searched for, and the transliteration cannot be looked at.

Six pyramids, not six books
   These monuments share spells: §16a is in Unas and in Teti and in Pepi. Each is filed as its own work because each is a monument with its own selection and arrangement, which is how Egyptology cites them. It also means they are not independent texts, which is why neither reading is offered to Stylometry — a distance between Unas and Teti would measure how many spells the two pyramids have in common and report it as a distance between authors.

Citations
   By spell and section, which is how these are cited: Pyr. 23.16a. The numbering is Sethe's, and the spells Sethe did not number carry Allen's. Where one section holds more than one sentence a position is added, so 23.16b.1 and 23.16b.2 are the two halves of §16b.

Word Study
   Every word is parsed and carries its dictionary headword, so Word Study answers with no second download. The headwords are the treebank's own, in the Tübingen transliteration.

There is no translation
   The treebank carries the signs, the transliteration and a complete grammatical parse, and no rendering into any modern language. Faulkner's translation and Allen's are both in copyright and there is no free one to pair with this, so if you do not read Egyptian you get the apparatus and not the sense.

Boxes where a sign should be
   About one passage in five shows a small empty box. Unicode added four thousand more hieroglyphs in 2023, 1.35% of the signs here are among them, and the hieroglyph font that ships with macOS has not caught up with all of them. Nothing is wrong with the text — installing a font with wider coverage, such as Aegyptus or NewGardiner (double-click it to add it with Font Book), fills them in.
"""),

        ("Egyptian texts (Thesaurus Linguae Aegyptiae)", """
About 3,500 Egyptian texts in 62,000 passages from the Thesaurus Linguae Aegyptiae, the Berlin and Leipzig academies' dictionary of Ancient Egyptian, as its database stood in January 2018, in Simon Schweitzer's TEI conversion (AED-TEI). Install it from Setup; it is a 75 MB download.

What is in it
   The Book of the Dead from 24 papyri, the Papyrus of Nu and the Turin papyrus with over a hundred spells each. The medical papyri, Ebers and Edwin Smith among them, with the spells said over the remedies. The Bremner-Rhind papyrus, with the songs of Isis and Nephthys and the book of overthrowing Apophis, and the other late funerary and temple books. The literature, from Sinuhe and the Shipwrecked Sailor to the love songs of Chester Beatty I. And letters, papyrus archives, stelae, historical inscriptions and rock inscriptions.

Three readings
   Every document arrives in transliteration, with the TLA's German translation in the second pane. The literary, medical, funerary and temple papyri also arrive in hieroglyphs, in the edition menu as "Egyptian (hieroglyphs)". Where a sign group has no Unicode character it is shown by its Gardiner codes in angle brackets, ⟨D58-X1-N37A⟩, and as a box where the TLA gave none.

Citations
   One work is one document - a papyrus, a stela, a letter - and its texts are numbered within it. A Book of the Dead papyrus is cited by spell: 125.12 is the twelfth sentence of spell 125, the Judgement of the Dead; a second copy of a spell in the same papyrus is 28-2, and a hymn copied alongside the spells is T1. Everything else is numbered in the order of the texts' titles. The TLA's own title for each text ("Tb 125", "Eb 185") is in the margin.

Word Study
   Every word points at its entry in the TLA dictionary, so Word Study gives the headword and its German meaning, with the Wörterbuch reference.

What is not here
   The tomb inscriptions, and the Amarna and Ramesside monuments. The conversion keeps which wall a text is on but not whose tomb or temple it is, so they could only have arrived as hundreds of works called "West wall". The TLA's own Pyramid Texts are left out because the library has them already, parsed, from Universal Dependencies. And 26 texts whose files in the release are not well-formed XML are skipped and counted.

Terms
   CC BY-SA 4.0, from the TLA's contributors: Burkhard Backes, Susanne Beck, Anke Blöbaum, Angela Böhme, Marc Brose, Adelheid Burkhardt, Roberto A. Díaz Hernández, Peter Dils, Roland Enmarch, Frank Feder, Heinz Felber, Silke Grallert, Stefan Grunert, Ingelore Hafemann, Anne Herzberg, John M. Iskander, Ines Köhler, Maxim Kupreyev, Renata Landgrafova, Verena Lepper, Lutz Popko, Alexander Schütze, Simon Schweitzer, Stephan Seidlmayer, Gunnar Sperveslage, Susanne Töpfer, Doris Topmann and Anja Weber.
"""),

        ("Curse tablets", """
About 840 Greek and Latin curse tablets - defixiones, the lead sheets on which people bound a rival's tongue, a thief's body or a charioteer's horses, and buried in graves, dropped down wells or threw into sacred springs. Install them from Setup; the step fetches about 870 small files.

What is in it
   Every curse tablet found in Attica, 486 of them, from the Inscriptiones Graecae's volume of Attic defixiones (IG II/III³ 8, 1, edited by Jaime Curbera), each with an English translation by Curbera and a German one by Klaus Hallof. The Greek tablets of Sicily that have a text, from Selinous, Kamarina, Gela and elsewhere, from I.Sicily. And the Latin tablets of the Roman provinces from the Epigraphic Database Heidelberg: Bath and Uley under Britannia, the Mainz tablets under Germania superior, and Spain, Pannonia, Raetia, Africa and the rest.

How it is laid out
   One work per region - Attica, Sicily, or a Roman province, and two where a province has tablets in both Greek and Latin - because a tablet is a few lines long. A passage is a line of a tablet, cited tablet and line: 125.6 is line 6 of IG II/III³ 8, 1, 125, and the tablet's own citation is in the margin. Where a tablet's faces or fragments each start again at line 1 the face is added, so 12.2.1 is the first line of the second fragment of HD000012. The translations are cited the same way and sit beside the lines they translate.

The brackets
   The texts are printed in the Leiden conventions epigraphers use: [restored], [- - -] for a loss of unknown length, one dot per lost letter where it is counted, a dot under a letter whose reading is uncertain, abbreviations expanded in round brackets, ⟦erased⟧, {superfluous}, ⟨omitted by the writer⟩, and (!) where the editor confirms an odd reading is what the tablet has. Words broken across lines end the first line with a hyphen.

What is not here
   Translations for the Heidelberg tablets: the database never made them. The Bath and Uley tablets are in Roman Inscriptions of Britain with English translations, but only as web pages, and are not fetched here. The curse tablets of the Greek East - Cyprus, Syria, Egypt - are not in any openly licensed source.

Terms
   The Inscriptiones Graecae and I.Sicily are CC BY 4.0; the Heidelberg database is CC BY-SA 4.0.
"""),

        ("Magical papyri", """
The working papers of ancient magicians: handbooks of spells, spells written out for one client, and amulets folded small and worn. About 150 Greek papyri and about 350 Coptic spells. Install them from Setup.

What is in it
   The Greek papyri are papyri.info's: every papyrus that the Digital Corpus of Literary Papyri, or the documentary databank, tags as magic and that has an edited text. Among them are PGM I complete - the Berlin papyrus with the rite for gaining a divine assistant, 347 lines in five columns - PGM VIII, LXII and Va, most of the Supplementum Magicum, the magical formularies from Oxyrhynchus, amulets against fever and scorpions, Christian amulets made of psalm verses, and a spell to bring down the horses of the Blue faction at the races. The Coptic texts are the Kyprianos database's, from the Würzburg Coptic Magical Papyri project: curses, love spells, healing and protection, invocations and divination, each with the project's English translation.

How it is laid out
   One work per papyrus or spell. The Greek ones are filed under the Papyri Graecae Magicae, the Supplementum Magicum, or the other papyri and amulets; the Coptic ones by what they were for - curses, love and favour, healing and protection, and the rest. A passage is a line, cited column and line where a papyrus has columns, so 3.12 is line 12 of the third column with "col. iii" in the margin. A Coptic text is cited by page or side and line, and its English is cited the same way, so each piece of the translation sits beside the line it begins on. A translation follows the sense rather than the line, so a piece can hold the end of one line and the start of the next.

The text
   The Greek is printed in the Leiden conventions, as for the curse tablets: [restored], [- - -] for a loss, a dot under an uncertain letter, (expanded) abbreviations. Where the papyrus misspells a word the regularised spelling is printed, so that searching finds it; where the edition gives several scholars' readings, the one it prints is the one you see. The Coptic is Kyprianos's transcription, with the scribe's abbreviation strokes and corrections.

What is not here
   The great handbooks - PGM IV, the Paris papyrus with the "Mithras Liturgy", PGM V, VII and the Leiden XII and XIII - have no open digital text anywhere: papyri.info holds their records with an empty edition. The Greek papyri have no translations. The Demotic magical papyri are not in any open source with text.

Terms
   papyri.info's texts are CC BY 3.0, with attribution to the Digital Corpus of Literary Papyri and the Duke Databank of Documentary Papyri. The Kyprianos database is made available under the Open Database License, and its contents under the Database Contents License: credit the Coptic Magical Papyri project (Würzburg) when you use it, and anything you publish that adapts the database must be offered under the same licence.
"""),

        ("The Hebrew Bible", """
The whole Hebrew Bible — Torah, Prophets and Writings, 39 books and 23,213 verses — in the text of the Leningrad Codex, the oldest complete manuscript of it, copied in 1008, with the translation the Jewish Publication Society published in 1917 beside it. Install it from Setup; it is about 23 MB in 41 downloads.

Right to left
   Hebrew is drawn from the right edge of the pane, in a font that has the vowel points and the accents — Times New Roman, which every Mac has, unless a font made for pointed Hebrew such as SBL Hebrew or Ezra SIL is installed. The English pane beside it reads left to right as usual.

What the brackets mean
   Where the consonants the scribe wrote and the reading the Masoretes marked in the margin differ, both are shown, as printed Bibles show them: the written form in parentheses, unpointed because its vowels belong to the other, and the reading in brackets after it. Both can be looked up.

Citations
   By chapter and verse, in the Hebrew numbering: the Psalm headings are verse 1, Malachi has three chapters and Joel four. The 1917 translation follows the same numbering, which is why it is the one paired with this. Where it divides a verse differently — the Ten Commandments in Exodus 20 and Deuteronomy 5, and Numbers 25.19 — it is put back on the Hebrew's numbers as it is installed, so both panes say the same thing at the same reference.

Word Study
   Every word is parsed and carries its entry in Strong's dictionary, which is installed with it. Strong's ends each entry with the words the King James Version uses for the headword, and they are labelled as that. Search folds the final letters into their ordinary forms and treats words joined by a maqaf as two words, so a search typed without final forms or vowels still finds the word.

Terms
   The Hebrew text and the 1917 translation are in the public domain. The parsing and the dictionary's encoding are the Open Scriptures Hebrew Bible project's, under CC BY 4.0, which asks for credit and nothing more.
"""),

        ("Early English Books: devils, spirits and angels", """
Twenty-one English books printed between 1572 and 1681 on devils, spirits, angels, witches and ghosts, transcribed by the Text Creation Partnership from Early English Books Online. Install it from Setup; it is about 20 MB, one book at a time.

What is in it
   James VI's Daemonologie (1597). Reginald Scot's Discovery of Witchcraft (1665), with the catalogue of the names, shapes and powers of devils that Scot translated from Weyer. Thomas Heywood's Hierarchie of the Blessed Angells (1635), a book for each of the nine orders. Paradise Lost in the ten books of 1667 and the twelve of 1674, and Paradise Regain'd. Marlowe's Doctor Faustus in both its texts, the A-text of 1604 and the B-text of 1616. Agrippa's Three Books of Occult Philosophy and the Fourth Book with the Heptameron and the Arbatel. The record of John Dee's conversations with angels (1659). Burton's Anatomy of Melancholy (1621). Lavater on ghosts, Gifford and Perkins on witches, Glanvill's Saducismus Triumphatus, Henry More, and Thomas Browne's Religio Medici.

As printed
   Each book is a transcription of one printing, in its own spelling — long s, u for v, i for j — and filed under that printing's date. The two editions of Paradise Lost are two works, because their books are divided differently and a reference to one is not a reference to the other. Where the microfilm could not be read the transcribers wrote a bullet for each lost letter and 〈◊〉 for a lost word, and those stay in the text. Words the printer broke at the end of a line are joined.

Citations
   Verse by book and line (Paradise Lost 1.1), prose by book, chapter and paragraph, plays by line with the speakers between. The line numbers are counted, not printed, except where the printing numbered its own lines.

Terms
   Public domain: the transcriptions are released under CC0, free to reuse for any purpose, commercial included. The Partnership asks to be credited, and does not require it.
"""),

        ("Pseudepigrapha: Enoch, Solomon, Jubilees", """
The books outside the Bible that tell where angels and demons came from. Install it from Setup; it is about 4 MB in some 120 small downloads.

What is in it
   1 Enoch in R. H. Charles's translation of 1917: the two hundred Watchers who came down on Mount Hermon, the giants they fathered, and the evil spirits that came out of the giants. The Testament of Solomon, in which Solomon binds demon after demon with a ring and makes each tell its name and the angel that defeats it, in McCown's Greek (1922) and Conybeare's English (1898). The Testaments of the Twelve Patriarchs in Greek and in Charles's English, with Beliar and the seven spirits of deceit. Jubilees in Charles's English, with Mastema. The Greek Apocalypse of Moses; the Latin Life of Adam and Eve in Meyer's edition (1878), in which Satan tells Adam that he fell for refusing to worship him; and 2 Enoch in Morfill's English.

1 Enoch sits beside the Greek
   The library already has the Greek fragments of 1 Enoch from First1KGreek. Charles's English is filed as their translation, so chapters 1 to 32, where the Greek survives, read side by side; the rest of the book survives only in Ethiopic and is in English alone.

Two numberings in the Testament of Solomon
   Conybeare translated a single Paris manuscript and numbered it in 130 sections of his own, which do not match McCown's chapters. His English is cited §1 to §130 so that neither numbering pretends to be the other, and the two panes do not scroll together.

Jubilees has no original-language pane
   Jubilees was written in Hebrew, but what survives whole is the Ethiopic. The Hebrew in the second pane is Salomo Rubin's retranslation from the Ethiopic, made in 1870, and is filed as a translation for that reason.

Terms
   The English translations are in the public domain. The Greek texts are the Online Critical Pseudepigrapha's encodings of public-domain editions, under CC BY 4.0; its other texts, which rest on modern editions, and its recent English versions are not installed.
"""),

        ("Rabbinic texts: Mishnah, Talmud, Targum and midrash", """
The core of rabbinic literature, with the texts in which the demons and angels of the Hebrew Bible's readers live. Install it from Setup; it is about 140 MB. A library that installed the smaller version of this step shows it as unfinished, and running it again adds the rest.

What is in it
   The Mishnah, all 63 tractates. The Tosefta, 61 tractates. The Babylonian Talmud, all 37. The Jerusalem Talmud, all 39. The 15 minor tractates, Avot de-Rabbi Natan among them. The Targumim: Onkelos, Jonathan on the Prophets, Pseudo-Jonathan, the Jerusalem Targum, and the Targumim to the Writings. Pirkei de-Rabbi Eliezer, and eight tracts of Eisenstein's Otzar Midrashim: the Alphabet of Ben Sira, where Lilith is, Hekhalot, the Metatron texts, the Book of Raziel, Eden and Gehinnom, and the midrashim on King Solomon.

Citations
   The Babylonian Talmud by folio, side and segment, as it is cited: Berakhot 6a.10. The Mishnah by chapter and mishnah, 1.1. The Tosefta by chapter and halakhah. The Jerusalem Talmud by chapter, halakhah and segment, 1.1.1, which is Sefaria's division and not the Venice folio. The Targumim by chapter and verse, as in the Bible. The midrashim by chapter and paragraph, and the Otzar tracts by part and paragraph.

Two Hebrew editions
   The Mishnah comes in the printed text and, for 61 tractates, in Codex Kaufmann, and the Tosefta in the Vilna text and, for 33 tractates, Lieberman's edition of Codex Vienna. Choose between them in the edition menu. The Tosefta's English follows the Vilna numbering, which Lieberman's does not always share, so read it beside the Vilna text.

Translations
   The Mishnah in Joshua Kulp's English and, for 61 tractates, Lazarus Goldschmidt's German of 1929. The Jerusalem Talmud in Heinrich Guggenheimer's English, with his notes left out. The minor tractates in A. Cohen's English, all but the second recension of Avot de-Rabbi Natan. Goldschmidt's German is beside every tractate of the Babylonian Talmud, but English only beside Berakhot, Hagigah, Sukkah, Megillah and Makkot: the complete modern English is non-commercial, and is left out for that reason. Sefaria's community English of the Tosefta is included for the 32 tractates where it reaches at least half the text. The Targumim have English only where a free one exists: Etheridge on Pseudo-Jonathan and the Jerusalem Targum, Pauli on Isaiah, Ginsburg on Ecclesiastes, and Sefaria's community English on Ezekiel and Jonah.

What is not here
   The great midrashim. Midrash Rabbah, Sifra, the Mekhilta and the Zohar have open English, but Sefaria gives no licence for most of their Hebrew and Aramaic, so they wait until that is settled. Word Study has no dictionary for rabbinic Hebrew or Aramaic; search finds these texts by the form of the word.

Terms
   The Babylonian Talmud is the Vilna edition as transcribed on Hebrew Wikisource, CC BY-SA. Guggenheimer's Jerusalem Talmud, Kulp's Mishnah, Lieberman's Tosefta and Cohen's minor tractates are CC BY. Everything else is in the public domain or CC0. Each file's licence is checked as it is read, and a version Sefaria has relicensed is skipped and reported rather than installed.
"""),

        ("The Quran", """
The Quran in Arabic, all 114 suras and 6,236 verses, with Marmaduke Pickthall's English translation of 1930 beside it. Install it from Setup; it is about 6 MB in three downloads.

What is in it
   Each sura is a work of its own, listed in order with its name and what the name means: Sura 2: Al-Baqarah (The Cow). Among much else, Iblis who refused to bow to Adam (2, 7, 15, 17, 18, 20, 38), Harut and Marut, the two angels of Babylon (2.102), the jinn who listened to the Quran (72, and 46.29-32), Solomon's jinn (27, 34), and the angels who take souls and keep the record.

Two spellings of the Arabic
   The Tanzil Project publishes the text twice, and both are here. The Uthmani script is the spelling of the Madina mushaf, the printed Quran most readers use, with every vowel and recitation mark. The other spells the same words as modern Arabic does. The edition list calls them Arabic (Uthmani script) and Arabic (modern spelling). They are the same text, word for word.

   Arabic reads from right to left and is shown that way, in a font with the Quran's marks — Amiri Quran or Scheherazade New if either is installed, since they are made for it, and otherwise Geeza Pro, which every Mac has. The basmala, "In the name of God, the Merciful, the Compassionate", heads every sura but the ninth, as the mushaf prints it; in the first sura it is the first verse.

Search
   Search ignores the vowel signs and the recitation marks, and treats the forms of alef as one letter and the dotted and undotted final yeh as one. A word typed in modern spelling is always found in the modern-spelling text. Nine words in ten are spelled the same in the Uthmani text once the marks are set aside; the tenth is spelled the Uthmani way, most often with a long a written only as a small alef above the line, so that al-kitab, the book, is al-ktb there, or with the vocative ya written into its noun. To read a verse found that way in the Uthmani script, choose that edition in the edition list.

Citations
   By sura and verse, as the Quran is cited everywhere: 2.255 is the Throne Verse. Pickthall follows the same numbering.

Terms
   Tanzil's text is under CC BY 3.0, on condition that it is copied only unaltered and that its copyright notice goes with it. It is installed exactly as published, and the notice is shown under Availability in each sura's Work Details; it asks that anything published from it name the Tanzil Project and link to tanzil.net. Pickthall's translation is in the public domain. It comes from Project Gutenberg's file of three translations side by side; the other two, Yusuf Ali's and Shakir's, are not installed, because neither is clearly free to republish.
"""),

        ("Aquinas: Summa Theologiae, First Part", """
The First Part of Thomas Aquinas's Summa Theologiae, written between 1265 and 1268, in the English translation by the Fathers of the English Dominican Province. Install it from Setup; it is a 3 MB download.

What is in it
   All 119 questions and 584 articles: God, the Trinity, creation, the angels, the six days, man, and the government of the world. The treatise on the angels is questions 50 to 64 — their substance, their knowledge, their will, their creation, and in 63 and 64 the sin and punishment of the ones who fell. Questions 106 to 114 are the angels acting on the world: how one enlightens another, their orders and hierarchies, the guardian angels, and the assaults of the demons.

Citations
   As the Summa is cited everywhere, by question, article and part. Every article argues the same way: objections, "On the contrary", "I answer that", and a reply to each objection. So 50.1.ob1 is the first objection of question 50, article 1; 50.1.sc is On the contrary; 50.1.co is the body of the article, and a second paragraph of it is 50.1.co.2; 50.1.ad1 is the reply to the first objection. A question's own introduction is 50.pr.1, and its title 50.head.

   The Gutenberg text numbers eight articles wrongly in their headings — the ninth article of question 19 is labelled Art. 8 — and the ordinal word beside each, which is always right, is what places them.

English only
   There is no Latin pane. Aquinas's Latin is in the public domain, but the digital Latin texts of the Summa are not: the standard one reserves all rights, the Latin Wikisource text is a copy of it, and the one openly licensed transcription is unchecked OCR.

Terms
   Public domain. The translation was first published between 1911 and 1925; this is its revised text in the American printing of 1947, from Project Gutenberg.
"""),

        ("Pseudo-Dionysius the Areopagite", """
The works of the Greek writer of about 500 AD who wrote as Dionysius the Areopagite, Paul's convert at Athens, in John Parker's English translation (1897 and 1899). Install it from Setup; it is under 1 MB.

What is in it
   On the Heavenly Hierarchy, the book that first puts the angels in nine orders and three triads — seraphim, cherubim and thrones; dominions, powers and authorities; principalities, archangels and angels. The later lists of the angelic choirs go back to it: Gregory the Great's, Aquinas's in the Summa, Dante's in Paradiso 28. With it On the Ecclesiastical Hierarchy, On Divine Names, the Mystic Theology, and the letters.

Citations
   By chapter and section, in Parker's numbering, which is the usual one: Heavenly Hierarchy 7.2 is chapter 7, section 2, and a second paragraph of that section is 7.2.2. A chapter or letter Parker did not divide is its own section 1 — the chapter that names the nine orders, Heavenly Hierarchy 6, is a single paragraph, 6.1. The dedication before a chapter's first section is section 0. Each chapter's heading carries the line that says what it is about.

What is left out
   Parker's footnotes, his introductions to each work, his note on Titus between Letters 8 and 9, and the liturgy he printed with the letters, a later one attributed to Dionysius and not one of these works. Parker believed the author was Paul's convert himself; the library files the works under the name scholars use now.

English only
   The Greek is not in the library's Greek collections, and the only open text of it is rough OCR of Migne that is missing the Heavenly Hierarchy's first chapter.

Terms
   Public domain. The text was transcribed by Roger Pearse, who placed his transcription in the public domain ("copy freely", at tertullian.org); the Christian Classics Ethereal Library's copy, which Setup downloads, is the same text.
"""),

        ("The Goetia", """
The Goetia, the first book of the Lesser Key of Solomon, in the edition of S. L. MacGregor Mathers and Aleister Crowley published in 1904, as L. W. de Laurence reprinted it in 1916. Install it from Setup; it is a single small download.

What is in it
   The seventy-two spirits King Solomon bound and shut in a vessel of brass, each with its rank, the shape it takes, what it can do and how many legions it commands — Bael, Paimon, Beleth, Asmoday, Belial and the rest. Then the art of calling them: Mathers's definition of magic, the observations on days and hours, the list of the spirits by rank, the circle, the triangle, the hexagram, pentagram and ring of Solomon, the vessel of brass, the conjurations, the constraint, the curses, the welcome and the licence to depart. And Crowley's additions: the Greek invocation, preface and Preliminary Invocation that open the book, his essay "The Initiated Interpretation of Ceremonial Magic", and his mock-archaic English of the conjurations at its end.

   Most of the spirits come from Johann Weyer's catalogue of 1577, which Reginald Scot put into English in the Discovery of Witchcraft. That is in the early English books, and the two can be read side by side, spirit by spirit.

Citations
   The spirits by number, as they are always cited: Goetia 1 is Bael, 72 is Andromalius. The rest of the art, Crowley's preface and his conjurations by section and paragraph in the book's order, with each section's title as its heading; Crowley's essay by paragraph. The Greek invocation before the preface has no heading and is section 1 of the preface. A footnote follows the passage or heading its marker was in, cited with .n1, .n2 — 9.n1 is the note on Paimon.

About this text
   It is Project Gutenberg's transcription of de Laurence's 1916 reprint of the 1904 book, proofread by the Distributed Proofreaders against page images. Small capitals are typed as ordinary words: the book prints BAEL and LUCIFER, the text has Bael and Lucifer. De Laurence's title page and copyright notice, the transcriber's notes, and the seals and figures, which are pictures, are not included. The library used Wikisource's copy before: an unproofread copy of the same reprint, with misreadings such as "bath" for "hath", which seemed to descend from a transcription released for non-commercial use only.

Terms
   Public domain in the United States, where both printings appeared before 1931, and in the United Kingdom: Mathers died in 1918, de Laurence in 1936 and Crowley in 1947. De Laurence's notice that the volume is protected by copyright no longer has force.
"""),

        ("Athanasius: Life of Antony", """
Athanasius of Alexandria's Life of Antony, the first desert hermit, written about 360, in the English of the Rev. H. Ellershaw from the Nicene and Post-Nicene Fathers (1892). Install it from Setup; it comes as the whole Athanasius volume, about 6 MB, of which only the Life is read.

What is in it
   Antony's life from his boyhood to his death at a hundred and five: the devil's first temptations, the night in the tomb when demons beat him senseless, the demons who come through the walls as lions, bears, leopards, bulls, serpents, asps, scorpions and wolves, the long sermon to the monks on the tricks of demons and how to tell them from angels, the exorcisms, and his visions of the soul's passage after death. Every later saint tormented by devils, painted or written, descends from it.

Citations
   By the 94 sections every edition uses; the letter to the monks abroad that comes first is the preface (pr). The editor's table of contents supplies a heading before each group of sections. The Life is filed under Athanasius, beside his Greek works from First1KGreek, so a Greek text added later will read beside it.

Terms
   Ellershaw's translation is in the public domain. The transcription is the Christian Classics Ethereal Library's, which asks to be contacted before its texts are republished or used commercially; for a book that will be sold, ask the CCEL or quote from the 1892 printing. Ellershaw's footnotes are not included. English only: the Greek is not in the library.
"""),

        ("The Arabian Nights", """
The Thousand Nights and a Night in the translation of Richard Burton (1885), all ten volumes and all 1,001 nights, and the third volume of his Supplemental Nights (1887), which holds Aladdin, Ali Baba and the other tales Antoine Galland added to the Nights in French. Install it from Setup; it is about 15 MB in twelve downloads.

What is in it
   Shahrazad's frame story and every tale she tells, from the Trader and the Jinni and the Fisherman and the Jinni to Ma'aruf the Cobbler. The jinn, ifrits and marids of the Quran's world are everywhere: the Ifrit shut in a brass jar under Solomon's seal, the jinni who keeps a woman in a casket at the bottom of the sea, the City of Brass, the slave of the ring and the slave of the lamp.

Citations
   The Nights by night and paragraph: 3.12 is the twelfth paragraph of the Third Night, wherever the volumes break, and 3.head is the night's own opening line. The titles of the tales are headings within the nights. Burton gives the First Night no heading; it begins with the first tale, and the frame story before it is night 0. The Supplemental tales mostly have no nights, and are cited by tale, in the order the volume prints them, and paragraph.

What is left out
   Burton's prefaces, indexes, appendices and Terminal Essay, Clouston's variants and analogues, the illustrations, and Burton's 5,000 footnotes, which are an anthropology of his own, often prurient and frequently racist. Verse is kept, a line to each "/".

About the translation
   Burton wrote in a deliberately archaic English and did not soften the tales' sex or violence. The text is Project Gutenberg's transcription of the Burton Club's American reprint.

Terms
   Public domain: Burton died in 1890.
"""),

        ("Aristophanes in English", """
Nine plays of Aristophanes in the prose translation the Athenian Society printed in London in 1912: the Acharnians, Knights, Wasps, Peace, Lysistrata, Thesmophoriazusae, Frogs, Ecclesiazusae and Wealth. Install it from Setup; it is about 1.2 MB in two downloads.

Why these nine
   Perseus publishes all eleven plays in Greek and has English for two of them, the Clouds in Hickie's translation and the Birds in this same one of 1912. The other nine had no English here beyond the few passages the AI translations cite.

Reading it beside the Greek
   Each play is another edition of the work Perseus made, in the edition menu as "trans. The Athenian Society (1912)". Open the Greek on one page and the English on the other and they keep together. If the Greek is not in your library, the English is there without it, and the Greek joins it when you install Perseus.

Citations
   By the line of the Perseus Greek where a speech starts: 52, or 69b for the second part of a verse that two speakers share. In some choral odes Perseus numbers the ode as well, and 2.342 is line 342, in its second ode. A long speech is in several passages. Where the translator made two speeches of what is one in the Greek, the second has the next letter.

Where the line numbers come from
   The translation is prose and the book has no line numbers. A program matched its speeches to the Greek by their order, length, speakers and proper names. Where it was unsure, and inside the long speeches, an AI (Claude) read the English against the Greek and placed it. Tried on the Birds, which Perseus has numbered itself, this put 713 of 718 passages on the same line as Perseus and the other five within two lines of it. No classicist has checked the numbers.

About the translation
   The book calls it the first literal and complete one in English, and it does not soften Aristophanes's jokes about sex and excrement. Its translator is not named. Speakers sometimes differ from the Greek page's, because the translator worked from another edition. A few obvious misprints in speakers' names are corrected, and the rest of the text is as Project Gutenberg's Distributed Proofreaders transcribed it.

What is left out
   The introductions and footnotes, the cast lists, and the Clouds and the Birds, which Perseus has.

Terms
   Public domain: published in 1912, with no translator named.
"""),

        ("Classica Codex AI translations", """
English for texts that had none in the library, made by AI and labelled as such: 607 whole works in Latin, Greek and Middle High German, about 23 million words of English, and about 14,600 lines of cited passages from 414 more works in twelve languages. Install it from Setup after the collections it translates; it is about 60 MB.

What is in it
   The whole works are 287 in Latin, nearly all from the Patrologia Latina and CSEL; 197 in Greek, nearly all from Post-Classical Greek Texts (First1KGreek); and 123 in Middle High German, from ReM. Among them are Galen's main treatises on drugs and several of his commentaries on Hippocrates, Greek commentaries on Aristotle, the ancient and medieval notes (scholia) on Euripides, Sophocles and Pindar, the catenae (chains of comments by the Church Fathers) on most of the New Testament, the Lives of the Desert Fathers (Vitae Patrum), Zonaras's Epitome of Histories, the letters of Leo the Great and of the senator Symmachus, the Mozarabic Missal and Herbort von Fritzlar's romance of Troy.
   We chose them because we could find no complete English translation by a person. A closer search has since found one for 54 of them. For 320 more, people have translated part of the work, or the sources it was made from. The translation's Work Details say what we found (right-click the work in the library and choose View Details; it is under Printed source). A search is not proof, and others may yet turn out to have English.
   Each whole work gives English for every line the library has of it. That is not always all of the work: some of the Latin and Greek texts have gaps, and ReM has only extracts or a fragment of some German works. Where we found a large gap, the Work Details say so.
   The cited passages are those that two websites, the Atlas of Ancient Myth and Magic in the Ancient Texts, and a study of demons and angels quote or cite, and that had no English in the library: Greek and Latin from Perseus, First1KGreek, CSEL and the Patrologia Latina; the sagas, the Eddic poems and Snorri's Edda from Menota; the Middle High German of ReM; the chansons de geste; the Pyramid Texts and the TLA's Egyptian texts; Dante; the curse tablets and magical papyri; and some of the rabbinic texts and pseudepigrapha. Only the cited passages are translated, so most of these cover only part of a work.

How they were made
   Claude (Anthropic) translated from the original as the library holds it, a line of English for each line of the original, without consulting a published translation. A whole work was translated about 1,200 words at a time, with the lines translated just before and a glossary of the work so far. The German came out weakest at first, so a newer Claude model read all of it a second time against the original, and about 5,000 lines were changed.
   A second AI, Codex (OpenAI), checked them against the original. It read every cited passage, but only samples of the whole works, about 3% of their words. In those samples it found about one major error in every 5,600 words of Latin and Greek. Its German samples leaned on the weakest texts; allowing for that, the rate there is about one in every 4,400. The errors it found were corrected, but Codex did not read the rest, which will hold errors at about those rates, or more than twice as many by a stricter count. Throughout, the objections that held up were corrected, and readings that could go either way went into the translators' notes. No specialist has reviewed any of it. Read them as working versions, not as authoritative translations.

How they are labelled
   Each is a translation of its work like any other, beside the original line for line under the same references, and in the edition menu as "trans. Claude (AI-generated)". Its Work Details say that it is AI-generated and that no specialist has reviewed it, and those of a whole work add that a second AI checked it only in samples. A passage exported from the reader carries the label with it. A line in a list of results, on screen or saved with Export All Passages, does not: open it in the reader to see whose translation it is. These translations belong to no collection, so Search finds them whichever collections you tick. Most cited-passage translations cover only some of their work, and the edition menu marks those INCOMPLETE with how many lines they have. That is by design, not a download that stopped.

How they differ from Create Translation
   Create Translation asks Gemini for a translation of a work you choose, with your own key, and keeps it in your library alone, checked by nobody. These were made in advance and checked by a second AI, the whole works only in samples, with every decision on its objections recorded, and they are the same for everyone who installs them. They are shared in a public repository, so a correction made there can reach every library: run the Setup step again and it brings in new translations and corrections, changing only the lines that changed, and takes out any that were withdrawn. Setup cannot tell that a newer version is out, so the step stays ticked. This page describes version 1.6, of 26 December 2026.

The texts come first
   A translation is filed beside its original, so it arrives only if that text is already in your library. One whose text is not there is skipped and noted in the log, and the step is ticked all the same. Install that collection, then run the Setup step again, and those translations come in.

Terms
   Each translation carries a licence its source allows, and the credit that licence asks for is in its Work Details. Most are CC BY-SA 4.0; those made from the magical papyri, the Online Critical Pseudepigrapha and the Otzar Midrashim are CC BY 4.0. The repository, github.com/ClassicaCodex/ai-translations, lists every translation in catalogue.csv. It also has the translators' briefs, every review decision, what we found of existing English, and the notes on doubtful readings.
"""),

        ("Medieval Hands", """
In the Tools menu, and in the sidebar's Tools list under Analysis. Every other collection in this library arrives already transcribed, with the step where somebody looked at a manuscript and decided what it said left out. This window is that step: 194,808 lines from 313 medieval manuscripts, each one photographed and set beside a transcription of it.

What is in it
   Seventh to sixteenth century, in Latin, French, Castilian, Middle Dutch, Italian, Catalan, Occitan and four more; in Caroline, Textualis, Cursiva, Hybrida, Semitextualis, Praegothica, Humanistica, Uncial and four others. Charters, treatises, narratives, poetry. It comes from CATMuS-Medieval, which gathered it from about forty transcription projects.

   The transcriptions are diplomatic: abbreviations stay as the scribe wrote them, so a line reads "ꝯcessisse" and not "concessisse", and "nr̃e" and not "nostre". That is the point of having it.

Why it is not in the reader
   CATMuS shuffles its lines and records no page or line number, so the lines of a manuscript cannot be put back into the order they were written in. Loading them as an edition would produce a text whose every line was genuine and whose order was invented - and it would then be read, searched, cited and bookmarked as though the order meant something. Here they are specimens of a hand, which is what they are.

The two downloads
   Transcriptions are a few megabytes for the whole corpus and come from Setup's Medieval Manuscript Hands step. Nothing is saved to your download folder; the text goes straight into the library.

   Photographs are the other 24.7 GB, so they are fetched one manuscript at a time from inside the window, which shows each one's size before you agree to it. A manuscript is 30 MB on average, the smallest under a megabyte and the largest 1.15 GB. Once fetched they are on your computer and the window needs no connection at all.

Searching
   Type a word and the search folds it the way the rest of the app folds words, so "nre" finds a line the scribe wrote as "nr̃e", and "stet" finds "ſtet". Tick "Exactly as written" to search the transcription character for character instead, which is how to ask where a particular abbreviation sign appears - the Tironian et, ꝯ for con-, ꝑ for per-.

Zoom
   A CATMuS photograph is one line cut from a page: about 4,772 pixels wide and 170 tall. Fit the height is the default and scrolls sideways, which is how a line is read. Fit the width shows the whole line at once. 200% magnifies without smoothing, so what you see is the pixels the ink landed on.

See the pages
   CATMuS holds lines, not pages, and no pictures at all beyond them - every one of its images is a strip of text. The pages themselves belong to the library that holds the book, and where that library publishes them, this button shows them: the ruling, the columns, the rubrics, the decorated initials, the marginalia, and whatever illumination the manuscript has.

   Nothing is downloaded. Each leaf is fetched from the library's own server as you look at it and kept only while it is on screen, the same way the Places Map handles Perseus's photographs. The credit and the conditions of use shown at the bottom of that window are read from the library's own record, not assumed, because they differ from library to library.

   It works for 121 of the 313 manuscripts, and the panel under the list says which. That is not a limit of the idea but of what can be looked up: the Bibliothèque nationale de France holds half of CATMuS and its search has to be asked by shelfmark and then checked, which is done once and shipped rather than guessed at while you wait. Munich, Oxford, the British Library, KBR, the Escorial and Vienna all publish their manuscripts too, and none of them can be asked for one by shelfmark yet.

Terms
   Most of the transcriptions are CC-BY 4.0. The manuscripts from the Towards General Castilian HTR project are CC-BY-NC-SA 4.0 instead, and the window says which is which beneath the manuscript you have selected. The photographs are a separate matter again: they remain under the terms of the library that holds the manuscript, and those vary by library and are not recorded in the dataset. Check with the holding library before republishing one.
"""),

        ("The Antikythera Mechanism", """
The first of the Instruments, in the menu bar and in the sidebar's Tools list. It opens a card describing the Antikythera mechanism - a Greek astronomical calculator built around 100 BC and pulled off a shipwreck in 1901 - and a button on that card opens a working simulation of it in your browser.

It is a diversion rather than a research tool, and it is here because the machine belongs to the same world as the texts. Cicero describes one like it twice, in De Re Publica and in De Natura Deorum, and both passages are in this library.

What you get
   Drag a crank and forty-one wheels turn at the ratios their tooth counts demand - more than survive, because the reconstruction supplies the gears the ratios require but the bronze does not have. The front dial shows the Sun and Moon against the Egyptian calendar and the zodiac, with six rings of planets in the middle. The back shows the nineteen-year calendar spiral and the eclipse spiral, with the fifty-one eclipse predictions that are inscribed on the original. A third view shows the gearing itself.

How honest it is
   Deliberately. Four of the twelve zodiac names are actually on the bronze, three of the twelve month names, and twenty of the fifty-one eclipse glyphs. The page letters attested text brighter than the text we supply, draws reconstructed wheels dimmer than counted ones and hypothetical wheels as outlines, and leaves the two wheels nobody can explain connected to nothing. The card lists every source it was built from.

It works offline
   The page carries everything it needs and asks the network for nothing. It ships inside the app, and opening it hands it to whatever browser you normally use.

"""),

        ("Ptolemy's Cosmos", """
Beside the mechanism in the Instruments menu. It opens a card describing Ptolemy's model of the heavens - the one set out in the Almagest at Alexandria around AD 150 - and a button on that card opens a working planetarium of it in your browser.

The two belong together. One is the machine that computed the heavens and the other is the theory that explained them, and Cicero draws exactly that distinction in De Re Publica: between a solid star-globe of the old kind and a sphere with the motions of the Sun, the Moon and the five wandering stars in it. Both passages are on these shelves.

What you get
   The Earth at the centre, and each planet riding a small circle whose centre rides a large one. Three views: one planet at a time with the whole machine showing - deferent, epicycle, equant, apse line; the zodiac with trails, where a planet stops, turns back on itself for weeks and then goes on; and the ordering of the spheres. Press Run, or press Next retrograde to jump to the moment a planet turns.

The numbers are Ptolemy's
   Every epicycle radius, eccentricity, apogee and mean motion comes from his own tables, to the six sexagesimal places he wrote them in, and the page prints each one in his notation beside the decimal it became. Nothing is exaggerated to make the loops bigger: the retrograde you see is the one his parameters produce. The engine reproduces his own worked example for Mars, from Toomer's Appendix A, to within one second of arc.

How wrong it is, and why
   In Ptolemy's own lifetime the model places the planets within a degree or two. Today it is out by seven to twelve degrees, and most of that is not his geometry - he has precession at one degree a century where the truth is nearer 1.38, so after nineteen centuries his whole frame has slipped. A further 1.15 degrees is there before any model error at all, because his equinox observations ran about 28 hours late; and since every planet in the system is tied to the Sun, that one observational error reaches all of them. The page will subtract it for you.

The equant
   The device that makes the model work and the one every critic attacked. The epicycle's centre rides the deferent but moves uniformly only as seen from a third point, the equant, which is not the centre of the circle. From the Maragha astronomers to Copernicus, that was the scandal for a thousand years.

Where it comes from
   The card names every source: Toomer's translation over Heiberg's Greek, the standard commentaries, and the working references the parameters were read in and the modern theory they are graded against. Each online source carries a link.

It works offline
   Like the mechanism, the page carries everything it needs and asks the network for nothing.

"""),

        ("Ptolemy's Harmony", """
The last of the Instruments. It opens a card describing Greek harmonic science, and a button on that card opens a working monochord in your browser.

It makes sound - the only one of the three that does
   That is why the card in front of it says so before it says anything else, and why the page itself opens silent and stays silent until you press a button on it marked "Turn the sound on". If you are somewhere a sudden note would be unwelcome, you can open it, read all of it and work the monochord without a sound: the ratios, the table and the diagram all run in silence. Somewhere you can listen, turn it on - a page about music you cannot hear is half a page.

It completes the set
   The mechanism computed the heavens, the Almagest explained them, and the Harmonics is by the same author as the second. It is the one of the three you listen to rather than look at.

What you get
   A monochord: one string with a bridge you can drag. The pitch rises as the sounding length falls - the octave at half the string, the fifth at two thirds - which is the discovery itself, that an interval is a ratio of two small whole numbers. Then twenty divisions of the tetrachord, from Archytas in the fourth century BC to Ptolemy, each one playable; the two that differ only in the order of their intervals, side by side; and the small intervals left over when two routes to the same note miss each other.

What is worth hearing
   The enharmonic genus, whose two lowest steps are quarter-tones - it sounds nothing like a scale, and Greek writers were already complaining in Ptolemy's day that singers could no longer manage it. And the beating: hold the open string, drag slowly through the fifth, and the two notes wobble against each other until, at exactly 3:2, the wobble stops. Headphones are worth it.

The ratios are the ones they wrote
   Every division is required to multiply out to exactly 4:3, which is what a tetrachord is, so a mistyped ratio fails a check rather than simply sounding - and it would simply sound, because almost any ratio near the right one sounds like music. One row cannot be played at all: how the Pythagorean enharmonic divided its pyknon is not recorded anywhere, so it is shown undivided rather than invented.

It works offline
   Like the other two, the page carries everything it needs and asks the network for nothing. It carries no recordings either - every note is built from its ratio at the moment it sounds.
"""),

        ("When something looks wrong", """
A few things the app reports about itself, and what they actually mean.

"Out of date - N of M lines indexed"
   In Setup, under Tools, open Word Index. The word index is built from the texts, and nothing rebuilds it automatically when a new corpus is ingested afterward - so this is telling you a source was added since the last build and its lines won't turn up in lemma-aware search yet. Rebuilding is safe at any time and always starts from scratch.

"N file(s) were skipped"
   After a setup step. A corpus is tens of thousands of files and a few failing to parse is ordinary - the rest ingested normally. What it means concretely is that the works in those particular files won't be in your library. The first several are listed, and the full list goes to:

      %SKIPPED_LOG%

Something went wrong with that action
   An error that wasn't anticipated anywhere more specific. Your library, tags, and bookmarks aren't touched by these - the app keeps running and the rest of the session is fine. Details go to:

      %ERRORS_LOG%

Search finds nothing for a word you can see on screen
   Usually the lemma data for that language hasn't been loaded, or the word index hasn't been built since that text was ingested. Both are steps in Setup. Failing that, try the word exactly as it appears - accents and breathings are ignored when matching, but a word split across a line break isn't one word as far as the text is concerned.

A translation pane that says the edition has no text
   The edition was catalogued but its source file didn't parse. Re-running that corpus's setup step will retry it.

Reporting it
   None of the above, or one of them that keeps happening? "Found a problem? Report it on GitHub", at the bottom of this window, opens the issue tracker in your browser. It stays there whichever topic you are reading.

   What makes a report worth answering is usually one file. Most faults are already written down:

      %ERRORS_LOG%

   That is the same folder the messages above name, and the log holds what the dialog showed plus where in the app it happened. In the Finder, Go > Go to Folder… (⇧⌘G) takes the path as it is written here. Attach the log, say what you were doing at the time, and include the version number from About Classica Codex, in the Help menu.

   Nothing is sent anywhere by the app itself. Opening the page and attaching the log are both yours to do, so nothing leaves this machine unless you choose to send it - the log is written locally whether or not you ever report anything.
""")
    };
}
