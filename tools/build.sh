#!/bin/sh
# A jegyzet két részének PDF-je.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh aspnet-mvc-notes.md \
  "ASP.NET Core MVC" "Jegyzet és feladatgyűjtemény: weboldal a szerverről" "ASP.NET Core MVC"
sh tools/pdf/build_collection.sh aspnet-mvc-notes-part-2.md \
  "ASP.NET Core MVC" "II. rész: ami a munkahelyen vár" "ASP.NET Core MVC, II. rész"
echo "kész: aspnet-mvc-notes.pdf, aspnet-mvc-notes-part-2.pdf"
