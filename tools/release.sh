#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a két PDF és a feladatok fájljai egy zipben.
# A zip a legutóbbi commitból készül, ezért commit után futtasd.
# használat: sh tools/release.sh 0.30.0
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
sh tools/build.sh
rm -rf release && mkdir release
cp aspnet-mvc-notes.pdf "release/AspNetCoreMvcNotesPartOne2026ByJZv$VERSION.pdf"
cp aspnet-mvc-notes-part-2.pdf "release/AspNetCoreMvcNotesPartTwo2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/AspNetCoreMvcFiles2026ByJZv$VERSION.zip" HEAD data
ls -l release
