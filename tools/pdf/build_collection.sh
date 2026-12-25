#!/bin/sh
# használat: build_collection.sh <gyujtemeny.md> "<cím>" "<alcím>" "<lábléc>"
# Markdown -> HTML (pandoc, a képek beágyazva) -> PDF (Chromium/Playwright, build_pdf.js)
# Előfeldolgozás: collection_preprocess.py (drótváz → SVG, pdf-only blokkok, címsor elhagyása).
set -e
export LC_ALL=C.UTF-8 LANG=C.UTF-8
DIR=$(cd "$(dirname "$0")" && pwd)
IN="$1"; OUT="${IN%.md}.pdf"; SRC="${IN%.md}.tmp.md"; TMP="${IN%.md}.tmp.html"
python3 "$DIR/collection_preprocess.py" "$IN" "$SRC"
pandoc "$SRC" -s --embed-resources --resource-path="$(dirname "$IN")" \
  --css "$DIR/test_sheet.css" --css "$DIR/task_collection.css" --css "$DIR/notes.css" --css "$DIR/aspnet-mvc.css" \
  --metadata title="$2" --metadata subtitle="$3" --metadata lang=hu -o "$TMP"
node "$DIR/build_pdf.js" "$TMP" "$OUT" "$4"
rm -f "$SRC" "$TMP"
