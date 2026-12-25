#!/bin/sh
# A jegyzet PDF-jének elkészítése.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh aspnet-mvc-notes.md \
  "ASP.NET Core MVC" "Jegyzet és feladatgyűjtemény: weboldal a szerverről" "ASP.NET Core MVC"
echo "kész: aspnet-mvc-notes.pdf"
