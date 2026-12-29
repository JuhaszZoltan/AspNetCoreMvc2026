#!/bin/sh
# A kiadás csatolt fájljai a release mappába: a két PDF, a feladatok fájljai és a mintaprogramok egy-egy zipben.
# A zipek a legutóbbi commitból készülnek, ezért commit után futtasd.
# használat: sh tools/release.sh 0.30.0
set -e
cd "$(dirname "$0")/.."
VERSION="$1"
[ -n "$VERSION" ] || { echo "használat: sh tools/release.sh <verzió>" >&2; exit 1; }
# a PDF hivatkozásai a kiadás címkéjére mutatnak
NOTES_REF="v$VERSION" sh tools/build.sh
rm -rf release && mkdir release
cp aspnet-mvc-notes.pdf "release/AspNetCoreMvcNotesPartOne2026ByJZv$VERSION.pdf"
cp aspnet-mvc-notes-part-2.pdf "release/AspNetCoreMvcNotesPartTwo2026ByJZv$VERSION.pdf"
git archive --format=zip -o "release/AspNetCoreMvcFiles2026ByJZv$VERSION.zip" HEAD data
git archive --format=zip -o "release/AspNetCoreMvcSamples2026ByJZv$VERSION.zip" HEAD samples
ls -l release
