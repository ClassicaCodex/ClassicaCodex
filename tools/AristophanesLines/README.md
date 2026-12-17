# AristophanesLines

Makes `src/ClassicaCodex.Core/Aristophanes/AristophanesLines.tsv`, the table that gives the 1912 English of nine plays of Aristophanes the line numbers of the Perseus Greek.

The translation is *The Eleven Comedies* (The Athenian Society, London, 1912; the translator isn't named), from Project Gutenberg's ebooks 8688 and 8689. It is prose with no line numbers, so without the table the two pages of the reader couldn't keep together. The app downloads the text; only the table ships with it.

## The table

One row for each passage of the English, tab-separated:

| play | paragraph | word | first word | Greek line |
|---|---|---|---|---|
| `009` | `42` | `0` | `As` | `52` |

- *Paragraph* counts the play's spoken paragraphs from 0, and *word* counts words into the paragraph. It isn't 0 where a long speech is cut into several passages.
- *First word* is a check. If a word isn't where the table says, the app refuses the text and doesn't file it under the wrong lines.
- *Greek line* is the line the passage starts at, as the Perseus Greek cites it. A second passage starting on the same line takes the next free letter (`142b`).

## How the lines were found

1. `build` matches the speeches of the two texts by their order, length, speakers and proper names.
2. Where that left a doubt, and for every speech of 70 words or more over 7 or more lines of Greek, Claude read the English against the Greek sentence by sentence and wrote down the line each sentence starts at. That was 1,511 paragraphs of the nine plays, with 14 sentences marked unsure. The answers are in `read/`, one file for each play: the paragraph and word, then the line, with `?` in front where it was unsure. `build` takes them before its own matches.
3. A long speech starts a new passage where the Greek has moved on four lines or more.

`sheets` writes the pages that were read. No classicist has checked the result.

## How good it is

Perseus has the same translation of the *Birds*, numbered by hand. Done the same way, without looking at those numbers, the *Birds* came out with 713 of its 718 passages on the line Perseus gives, four one line away and one two lines away. `score` prints this. The *Birds* is here only for that: the app doesn't install it.

Two gaps are in the sources. The 1912 text leaves out *Frogs* 580-582, and the Perseus Greek numbers *Wealth* 128 `NaN`, so no passage can point to it.

## Running it

Python 3, with nothing to install. `DIR` holds `8688-8.txt` and `8689-8.txt`, which the Aristophanes step of setup leaves in its folder. The library is opened read-only and needs the Perseus Greek.

    py -3 aristophanes_lines.py build --volumes DIR --library classicacodex.db
    py -3 aristophanes_lines.py score --volumes DIR --library classicacodex.db

`AthenianSocietyLoader` cuts the text into paragraphs the same way the script does. A change to one needs the same change in the other, then a new table.
