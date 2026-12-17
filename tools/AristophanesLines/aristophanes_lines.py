"""Finds the Greek line each speech of the 1912 English Aristophanes starts at. See README.md.

    py -3 aristophanes_lines.py sheets  --volumes DIR --library classicacodex.db --out DIR
    py -3 aristophanes_lines.py build   --volumes DIR --library classicacodex.db
    py -3 aristophanes_lines.py score   --volumes DIR --library classicacodex.db

DIR holds 8688-8.txt and 8689-8.txt, which the Aristophanes step of setup leaves in its folder. The library is opened
read-only and has to hold the Perseus Greek.
"""
import argparse, collections, difflib, math, os, re, sqlite3, sys, unicodedata

HERE = os.path.dirname(os.path.abspath(__file__))
TABLE = os.path.join(HERE, "..", "..", "src", "ClassicaCodex.Core", "Aristophanes", "AristophanesLines.tsv")

PLAYS = {  # the TLG's number for the play: the volume it is in, and its heading there
    "001": ("8688-8.txt", "THE ACHARNIANS"), "002": ("8688-8.txt", "THE KNIGHTS"), "004": ("8689-8.txt", "THE WASPS"),
    "005": ("8688-8.txt", "PEACE"), "007": ("8688-8.txt", "LYSISTRATA"), "008": ("8689-8.txt", "THE THESMOPHORIAZUSAE"),
    "009": ("8689-8.txt", "THE FROGS"), "010": ("8689-8.txt", "THE ECCLESIAZUSAE"), "011": ("8689-8.txt", "PLUTUS"),
}
BIRDS = {"006": ("8689-8.txt", "THE BIRDS")}  # Perseus has numbered this one, so it is what the method is scored on

LONG_WORDS, LONG_LINES = 70, 7  # a speech this long is read sentence by sentence
STEP = 4  # and starts a new passage where the Greek has moved on this many lines


# ---- the English -------------------------------------------------------------------------------------------------
# AthenianSocietyLoader cuts the text up the same way. A change here needs the same one there.

CAPITAL, CAPITALS = r"[A-Z\xC0-\xDE]", r"[A-Z\xC0-\xDE'\-]"
NOTE = re.compile(r"\s?\[(?:\d+|\*+|\w)\]")
DIRECTION = re.compile(r"\(_[^()]*\)|\[_[^\[\]]*\]?")
DIRECTION_ALONE = re.compile(r"\s*\[?_[^_]*_\]?\s*")
NAME = re.compile(rf"((?:{CAPITAL}{CAPITALS}*|OF|AND|THE|A)(?:[ ,]+(?:{CAPITAL}{CAPITALS}*))*)"
                  r"(\s*\((?:[^()]|\([^()]*\))*\))?\.(\s*\((?:_[^()]*)\)\.?)?\s+")
BARE_NAME = re.compile(rf"((?:{CAPITAL}{CAPITALS}+)(?: (?:or|OF|{CAPITAL}{CAPITALS}+))*)(\s*\(_[^)]*\))?\.?(?:\s+|$)")
NOTED_NAME = re.compile(rf"^((?:{CAPITALS}+ ?)+)(\.?)\[\d+\]")


def english(volumes, play):
    """[(speaker, or None where it goes on with the speech before, the words spoken)]"""
    file, heading = {**PLAYS, **BIRDS}[play]
    with open(os.path.join(volumes, file), encoding="latin-1", newline="") as f:
        text = f.read().replace("\r\n", "\n")
    end = text.index(f'FINIS OF "{heading}"')
    start = text.index(f"\n{heading}\n", text.rindex("\nSCENE", 0, end)) + len(heading) + 2

    out = []
    for p in (p.strip("\n") for p in re.split(r"\n\s*\n", text[start:end])):
        if (p.strip() in ("", "or", "The Women's Festival", "Women In Council") or re.fullmatch(r"[\s*]+", p)
                or p.startswith("[* Transcriber") or DIRECTION_ALONE.fullmatch(p)):
            continue
        p = NOTED_NAME.sub(r"\1\2", p)
        name = NAME.match(p) or BARE_NAME.match(p)
        if name and len(name.group(1)) > 2:
            out.append((re.sub(r"^(A|AN|THE) ", "", name.group(1)).replace("--", "-"), p[name.end():]))
        elif out and not out[-1][1].strip():
            out[-1] = (out[-1][0], p)  # a name alone on its line
        else:
            out.append((None, p))
    return [(s, DIRECTION.sub(" ", NOTE.sub("", t)).split()) for s, t in out]


def sentences(words):
    """Where in the speech its sentences start."""
    starts = [0]
    for i in range(1, len(words)):
        if (re.search(r"[.!?]$", words[i - 1].rstrip("\"')_")) and re.match(r"[\"'(_]*[A-Z\xC0-\xDE0-9]", words[i])
                and i - starts[-1] >= 4):
            starts.append(i)
    return starts


# ---- the Greek ---------------------------------------------------------------------------------------------------

def nodes(library, edition):
    con = sqlite3.connect("file:" + library.replace("\\", "/") + "?mode=ro", uri=True)
    rows = con.execute("SELECT t.CitationRef, t.Text, t.NodeKind FROM TextNodes t JOIN Editions e ON e.EditionId = t.EditionId "
                       "WHERE e.CtsUrn = ? ORDER BY t.SortOrder", (edition,)).fetchall()
    con.close()
    if not rows:
        sys.exit(f"{edition} is not in this library.")
    return [(ref.replace(f"urn:cts:greekLit:{edition}.", ""), text, kind) for ref, text, kind in rows]


def greek(library, play):
    """[(speaker, [(line, text)])]"""
    out = []
    for ref, text, kind in nodes(library, f"tlg0019.tlg{play}.perseus-grc2"):
        if kind == "speaker":
            out.append((text.strip(), []))
        elif kind == "line":
            if not out:
                out.append(("", []))
            out[-1][1].append((ref, text))
    return [t for t in out if t[1]]


# ---- matching: in order, by how long a speech is, who speaks it, and the proper names in it -----------------------

LATIN = dict(zip("αβγδεζηθικλμνξοπρστυφχψως", "a b g d e z e th i c l m n x o p r s t y ph ch ps o s".split()))
MOVES = [(1, 1, 0.0), (1, 0, 5.5), (0, 1, 5.5), (2, 1, 4.0), (1, 2, 4.0), (2, 2, 5.0), (3, 1, 6.5), (1, 3, 5.0), (3, 2, 7.5), (2, 3, 7.0)]


def bare(w):
    return "".join(c for c in unicodedata.normalize("NFD", w.lower()) if not unicodedata.combining(c))


def latin(w):
    b = bare(w)
    if "̔" in unicodedata.normalize("NFD", w[:3]) and b[:1] in "αεηιουω":
        b = "h" + b
    r = "".join(LATIN.get(c, c) for c in b)
    for a, z in (("gg", "ng"), ("gc", "nc"), ("gch", "nch"), ("ai", "ae"), ("oi", "oe"), ("ou", "u"), ("ei", "i")):
        r = r.replace(a, z)
    return r


def names(text, spell=lambda w: w):
    stems = (re.sub(r"[^a-z]", "", bare(spell(w)).replace("k", "c").replace("æ", "ae")) for w in re.findall(r"[^\W\d_]+", text) if w[0].isupper())
    return {s[:5] for s in stems if len(s) >= 4}


def match(G, E, rounds=6):
    """[(Greek speech, how many, English speech, how many)], who meets whom, and the speaker of each English paragraph."""
    gl = [sum(len(t) for _, t in lines) for _, lines in G]
    el = [len(" ".join(w)) + 1 for _, w in E]
    ratio = sum(el) / sum(gl)
    gn = [set().union(*(names(t, latin) for _, t in lines)) for _, lines in G]
    en = [names(" ".join(w)) for _, w in E]
    seen = collections.Counter(x for n in gn for x in n)
    pair, met, who = None, collections.Counter(), []
    for s, _ in E:
        who.append(s or (who[-1] if who else None))

    def speakers(i, j):
        return 0.0 if pair is None else min(6.0, -2.0 * math.log((pair[(G[i][0], who[j])] + 0.05) / (met[who[j]] + 1.0)))

    n, m = len(G), len(E)
    band = max(60, abs(n - m) + 60)
    for _ in range(rounds):
        best = [[1e18] * (m + 1) for _ in range(n + 1)]
        back = [[None] * (m + 1) for _ in range(n + 1)]
        best[0][0] = 0
        for i in range(n + 1):
            for j in range(max(0, int(i * m / n) - band), min(m, int(i * m / n) + band) + 1):
                if best[i][j] >= 1e18:
                    continue
                for di, dj, cost in MOVES:
                    if i + di > n or j + dj > m:
                        continue
                    if dj > 1 and all(E[k][0] is None for k in range(j + (1 if di else 0), j + dj)):
                        cost = 0.3 * (dj - 1) + (2.0 if di > 1 else 0)
                    if di == 0 and E[j][0] is None:
                        cost = 0.3
                    c = best[i][j] + cost
                    if di and dj:
                        c += 2.2 * math.log((sum(el[j:j + dj]) + 8) / (sum(gl[i:i + di]) * ratio + 8)) ** 2
                        both = set().union(*gn[i:i + di]) & set().union(*en[j:j + dj])
                        c -= sum(5.0 if seen[x] < 6 else 2.5 if seen[x] < 25 else 1.0 for x in sorted(both))
                        c += speakers(i, j)
                        if di > 1 and dj > 1:
                            c += speakers(i + di - 1, j + dj - 1)
                        elif di > 1:
                            c += 0.5 * min(speakers(i + k, j) for k in range(1, di))
                        elif dj > 1 and E[j + dj - 1][0] is not None:
                            c += 0.5 * speakers(i, j + dj - 1)
                    if c < best[i + di][j + dj]:
                        best[i + di][j + dj] = c
                        back[i + di][j + dj] = (di, dj)
        i, j, path = n, m, []
        while i or j:
            di, dj = back[i][j]
            path.append((i - di, di, j - dj, dj))
            i, j = i - di, j - dj
        path.reverse()
        pair, met = collections.Counter(), collections.Counter()
        for g, di, e, dj in path:
            if (di, dj) == (1, 1):
                pair[(G[g][0], who[e])] += 1
                met[who[e]] += 1
    return path, pair, who


# ---- what has to be read -----------------------------------------------------------------------------------------

def doubtful(G, E, path, pair, who):
    """For each step of the path, whether it needs reading: the matcher was unsure there, or the speech is long."""
    total = collections.Counter()
    for (_, e), n in pair.items():
        total[e] += n
    gl = [sum(len(t) for _, t in lines) for _, lines in G]
    el = [len(" ".join(w)) for _, w in E]
    ratio = sum(el) / sum(gl)
    flags = [False] * len(path)

    def around(k, before, after):
        for x in range(max(0, k - before), min(len(path), k + after + 1)):
            flags[x] = True

    for k, (g, di, e, dj) in enumerate(path):
        if (di, dj) != (1, 1):
            around(k, 3, 3)
            continue
        if total[who[e]] > 2 and pair[(G[g][0], who[e])] < max(2, 0.12 * total[who[e]]):
            around(k, 1, 1)
        if abs(math.log((el[e] + 12) / (gl[g] * ratio + 12))) > 1.0:
            around(k, 2, 2)
        if E[e][0] is None or (len(E[e][1]) >= LONG_WORDS and len(G[g][1]) >= LONG_LINES):
            flags[k] = True
    return flags


def sheet(G, E, path, flags):
    blocks, k = [], 0
    while k < len(path):
        if not flags[k]:
            k += 1
            continue
        a = k
        while k < len(path) and flags[k]:
            k += 1
        rows = [f"### BLOCK {len(blocks) + 1}", "GREEK"]
        for speaker, lines in G[path[a][0]:path[k - 1][0] + path[k - 1][1]]:
            rows += [f"[{speaker}]"] + [f"{ref}  {text}" for ref, text in lines]
        rows.append("ENGLISH")
        for j in range(path[a][2], path[k - 1][2] + path[k - 1][3]):
            speaker, words = E[j]
            starts = sentences(words) if len(words) >= 45 else [0]
            for start, end in zip(starts, starts[1:] + [len(words)]):
                head = "" if start else f"[{speaker}] " if speaker else "[same speaker] "
                rows.append(f"{j}.{start}  {head}{' '.join(words[start:end])}")
        blocks.append("\n".join(rows))
    return "\n\n".join(blocks)


def read(play):
    """{paragraph: [(word, line or None)]}: the answers in read/, one for each row of the sheets."""
    out = collections.defaultdict(list)
    with open(os.path.join(HERE, "read", f"{play}.tsv"), encoding="utf-8") as f:
        for row in f:
            if row.strip() and not row.startswith("#"):
                unit, line = row.split("\t")[:2]
                paragraph, word = unit.split(".")
                line = line.strip().lstrip("?")
                out[int(paragraph)].append((int(word), None if line == "-" else line))
    return out


# ---- the table ---------------------------------------------------------------------------------------------------

def placed(volumes, library, play):
    """[(paragraph, word, Greek line or None)], and the Greek lines in order."""
    G, E = greek(library, play), english(volumes, play)
    path, pair, who = match(G, E)
    flags, answers = doubtful(G, E, path, pair, who), read(play)
    lines = [ref for _, part in G for ref, _ in part]
    at = {ref: i for i, ref in enumerate(lines)}

    start, unread = {}, []
    for (g, di, e, dj), flag in zip(path, flags):
        for j in range(e, e + dj):
            if flag and j not in answers:
                unread.append(j)
            elif (di, dj) == (1, 1):
                start[j] = G[g][1][0][0]
    if unread:
        sys.exit(f"{play}: paragraphs {unread} need reading. Make the sheets again.")

    out = []
    for j, (_, words) in enumerate(E):
        if not words:
            out.append((j, 0, None))
        elif j not in answers:
            out.append((j, 0, start[j]))
        else:
            last = None
            for word, line in answers[j]:
                if word == 0:
                    out.append((j, 0, line))
                elif last is None and line:
                    out[-1] = (j, 0, line)  # it opened with words the Greek has not got
                elif line and at[line] >= last + STEP:
                    out.append((j, word, line))
                else:
                    continue
                last = at[line] if line else None
    return E, out, lines


def table(volumes, library, play):
    """The rows of the play: paragraph, word, the word itself, and a reference used only once."""
    E, places, lines = placed(volumes, library, play)
    theirs, used, last, rows = set(lines), set(), lines[0], []
    for j, word, line in places:
        if not E[j][1]:
            rows.append((j, 0, "", "-"))
            continue
        line = last = line or last  # words of the translator's own go beside the line before them
        if line in used:
            stem, letter = re.fullmatch(r"(.*?\d)([a-z]?)", line).groups()
            line = next(stem + c for c in "bcdefghijklmnopqrstuvwxyz" if c > letter and stem + c not in theirs | used)
        used.add(line)
        rows.append((j, word, E[j][1][word], line))
    return rows


def score(volumes, library):
    """The Birds: where this puts each passage, against the line Perseus gives the same words of the same translation."""
    E, places, _ = placed(volumes, library, "006")
    norm = lambda t: re.findall(r"[a-z]+", t.lower())
    number = lambda ref: int(re.findall(r"\d+", ref)[-1])
    theirs = [(ref, i, w) for ref, t, kind in nodes(library, "tlg0019.tlg006.perseus-eng2") if kind == "line" for i, w in enumerate(norm(t))]
    ours = [(j, i, w) for j, (_, words) in enumerate(E) for i, word in enumerate(words) for w in norm(word)]
    same = {}
    for a, b, size in difflib.SequenceMatcher(None, [w for *_, w in ours], [w for *_, w in theirs], autojunk=False).get_matching_blocks():
        for k in range(size):
            same.setdefault(ours[a + k][:2], theirs[b + k][:2])
    off = collections.Counter()
    for j, word, line in places:
        hit = next((same[(j, w)] for w in range(word, word + 4) if (j, w) in same), None)
        if line and hit and hit[1] <= 3:  # where Perseus's passage starts here too
            off[abs(number(hit[0]) - number(line))] += 1
            if number(hit[0]) != number(line):
                print(f"   ours {line}, Perseus {hit[0]}: {' '.join(E[j][1][word:word + 12])}")
    print(f"{sum(off.values())} passages compared; lines apart: {dict(sorted(off.items()))}")


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("command", choices=("sheets", "build", "score"))
    parser.add_argument("--volumes", required=True)
    parser.add_argument("--library", required=True)
    parser.add_argument("--out")
    args = parser.parse_args()

    if args.command == "score":
        score(args.volumes, args.library)
    elif args.command == "sheets":
        os.makedirs(args.out or "sheets", exist_ok=True)
        for play in {**PLAYS, **BIRDS}:
            G, E = greek(args.library, play), english(args.volumes, play)
            path, pair, who = match(G, E)
            with open(os.path.join(args.out or "sheets", f"{play}.txt"), "w", encoding="utf-8", newline="\n") as f:
                f.write(sheet(G, E, path, doubtful(G, E, path, pair, who)))
    else:
        lines = []  # written once they are all there: the app's build takes the table in as it stands
        for play in PLAYS:
            rows = table(args.volumes, args.library, play)
            lines += ["\t".join((play, *map(str, row))) + "\n" for row in rows]
            print(play, PLAYS[play][1], len(rows), "passages", flush=True)
        with open(args.out or TABLE, "w", encoding="utf-8", newline="\n") as f:
            f.writelines(lines)
