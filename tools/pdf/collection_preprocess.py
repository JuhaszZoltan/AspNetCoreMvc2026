"""A feladatgyűjtemény .md-jét PDF-hez készíti elő (build_collection.sh hívja).
- <!-- pdf-svg-begin: útvonal --> ... <!-- pdf-svg-end -->  → az egész régió helyett a megadott SVG-kép
  (a .md-ben szöveges drótváz marad, a PDF-ben ábra lesz)
- <!-- pdf-only ... -->  → a megjegyzés tartalma csak a PDF-ben jelenik meg
- <!-- pdf-page-break -->  → új oldal a PDF-ben (a .md-ben nem látszik)
- <!-- pdf-cover-begin --> ... <!-- pdf-cover-end -->  → fedőlap (::: {.cover}, külön oldalon)
- a "**Szint:**" vagy "**Megoldható:**" kezdetű sor (a kiegészítők feladatfeje) .meta jelölést kap
- a "| **Becsült idő** |" táblázatsort elhagyja: az időbecslés a tanárnak szól, a .md-ben marad, a diák-PDF-be nem kerül
- a ①–⑨ jelekből (a képernyőképek jelmagyarázata) <span class="callout">n</span> lesz, kódblokkon kívül
- az első "# " sort (a dokumentum címe) elhagyja, mert a PDF-ben a címblokk váltja ki
- logikai blokkokra bont, és mindegyiket ::: {.keep} divbe teszi (CSS: break-inside: avoid),
  hogy táblázat, lista vagy összetartozó szöveg ne törjön két oldalra.
  Új blokk kezdődik: címsornál (#, ##, ###), "**Valami:**" kezdetű sornál, "> **" kezdetű dobozsornál,
  "---" elválasztónál, és ábra (<p class="figure">) vagy jelmagyarázat (①… sor) után az első más sornál
  (így a képernyőkép felirata, képe és jelmagyarázata egy blokk, a lista folytatása már nem). A címsor a következő blokkal együtt marad, és ez a blokk (.head)
  nem maradhat az oldal alján a következő blokk nélkül (CSS: break-after: avoid).
Használat: python3 collection_preprocess.py <be.md> <ki.md>"""
import re, sys
src, dst = sys.argv[1], sys.argv[2]
s = open(src, encoding="utf-8").read()
s = re.sub(r'\A# .*\n', '', s)
s = re.sub(r'(?m)^\| \*\*Becsült idő\*\* \|.*\n', '', s)
# a feladat fejsora (szint, pont, legkorábbi fejezet): .meta jelölést kap, hogy a CSS a leírással egy oldalon tartsa
s = re.sub(r'(?m)^(\*\*(?:Szint|Megoldható):\*\* .*)$', r'[\1]{.meta}', s)
s, n = re.subn(r'<!-- pdf-svg-begin: (\S+) -->.*?<!-- pdf-svg-end -->', r'![UI-vázlat](\1)', s, flags=re.S)
s = re.sub(r'<!-- pdf-only\n(.*?)\n-->', r'\1', s, flags=re.S)
PAGE_BREAK = '<div class="page-break"></div>'
s = s.replace('<!-- pdf-page-break -->', PAGE_BREAK)
s = s.replace('<!-- pdf-cover-begin -->', '::: {.cover}').replace('<!-- pdf-cover-end -->', ':::')

CIRCLED = "①②③④⑤⑥⑦⑧⑨"
def is_figure_part(line):
    return line.startswith('<p class="figure">') or (line[:1] in CIRCLED and line[:1] != "")

def callouts(text):
    out, fence = [], False
    for line in text.split("\n"):
        if line.lstrip("> ").startswith("```"):
            fence = not fence
        if not fence:
            line = re.sub(f"[{CIRCLED}]", lambda m: f'<span class="callout">{CIRCLED.index(m.group(0)) + 1}</span>', line)
        out.append(line)
    return "\n".join(out)

def keep_blocks(text):
    lines = text.split("\n")
    chunks, cur, fence = [], [], False
    prev = [""]   # az utolsó nem üres sor
    def is_start(line):
        after_figure = is_figure_part(prev[0]) and line.strip() != "" and not is_figure_part(line)
        return (re.match(r"#{1,3} ", line) or re.match(r"\*\*[^*]+:\*\*", line) or after_figure
                or line.startswith("> **") or line.strip() in ("---", PAGE_BREAK))
    def only_headings(c):
        return all(l.strip() == "" or l.startswith("#") for l in c)
    for line in lines:
        if line.lstrip("> ").startswith("```"):
            fence = not fence
        if not fence and is_start(line) and cur and not (only_headings(cur) and not line.startswith("#") and line.strip() != "---"):
            chunks.append(cur); cur = []
        cur.append(line)
        if line.strip() and not fence:
            prev[0] = line
    if cur: chunks.append(cur)
    out = []
    for c in chunks:
        body = "\n".join(c).strip("\n")
        if not body: continue
        if body.strip() in ("---", PAGE_BREAK) or body.startswith("# ") or body.startswith("::: {.cover}"):
            out.append(body)          # elválasztó, oldaltörés és fejezetcím (új oldal) blokk nélkül
        elif "<!-- pdf-breakable -->" in body:
            # hosszú, táblázatos referencia-blokk: a táblázat sorai között törhet (a fejléc ismétlődik)
            out.append("::: {.flow}\n" + body.replace("<!-- pdf-breakable -->\n", "") + "\n:::")
        elif body.startswith("**Képernyőkép:**"):
            # felirat + kép + jelmagyarázat: egy oldalon marad (CSS: .figure-block)
            out.append("::: {.keep .figure-block}\n" + body + "\n:::")
        else:
            out.append("::: {.keep}\n" + body + "\n:::")
    # a fejezetcím úgyis új oldalon kezdődik: az előtte álló elválasztó csak zavarná a tördelést
    out = [b for i, b in enumerate(out)
           if not (b.strip() == "---" and i + 1 < len(out) and out[i + 1].startswith("# "))]
    # címsoros blokk (.head): ne maradjon egyedül az oldal alján, ha utána még tartalmi blokk jön
    for i in range(len(out) - 1):
        # csak rövid feladatfej (## cím + Cél): hosszú blokknál a tiltás a következő blokk belsejébe tolná a törést
        if out[i].startswith("::: {.keep}\n## ") and len(out[i]) < 700 and out[i + 1].startswith("::: {.keep}"):
            out[i] = out[i].replace("::: {.keep}", "::: {.keep .head}", 1)
    return "\n\n".join(out) + "\n"

s = keep_blocks(s)
s = callouts(s)
open(dst, "w", encoding="utf-8").write(s)
print(f"{n} ábra cserélve", file=sys.stderr)
