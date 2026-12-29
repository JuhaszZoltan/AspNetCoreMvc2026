# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [0.36] – 2026-12-29

Két új fejezet, amelyet vizsgaremekhez is gyakran kérnek: fórum és privát üzenetváltás. Mindkettő elkezdhető az I. rész után.

### Hozzáadva

- 32. fejezet: fórum: részek és témák, hozzászólás idézéssel, formázott szöveg XSS nélkül (Markdown és tisztítás), szerkesztés, törlés, bejelentés, olvasatlan témák.
- 33. fejezet: üzenetváltás két felhasználó között: adatbázisban tárolt beszélgetés, azonnali kézbesítés SignalR-rel, ismételhető küldés, „Látta”, „gépel…”, letiltás.
- `samples/CH32` és `samples/CH33`: a két új fejezet végállapota.
- F függelék: három új interjúkérdés.

### Módosítva

- Az architektúra a 32. helyett a 34., a funkciókapcsoló és a több bérlő a 33. helyett a 35., a régi rendszer átvétele a 34. helyett a 36. fejezet. A mintáik mappája is velük mozdult (`CH34`, `CH35`, `CH36`), és a fórum meg az üzenetváltás ezekben is benne van.

### Javítva

- 14.2 és a minták: a `.gitignore` sora `**/wwwroot/dist/`. A `**/` nélkül a projekt mappájában lévő lefordított fájlok bekerültek a verziókezelésbe.

## [0.34.1] – 2026-12-29

Kész programok a fejezetekhez, és hivatkozások a feladatok fájljaira.

### Hozzáadva

- `samples` mappa: az alkalmazás a fejezetek végén, magyarázó megjegyzésekkel; mind a 31 állapot külön megnyitható. A C függelék MySQL-es változata is megvan. A README.md az indítást és a szükséges beállításokat írja le.
- Minden fejezet táblázatában **Mintakód** sor: hol van a fejezet végállapota, és honnan indulsz.
- A kiadásnál külön zip a mintaprogramokkal.

### Módosítva

- A `data` mappa fájljainak neve hivatkozás (3.2, 3.4, 17.1, 26.1, 34.1 feladat).
- PDF: a hivatkozások a kiadás saját változatára mutatnak.

## [0.34] – 2026-12-28

A II. rész négy új fejezete: az irodai munka és a nyilvános oldal gyakori feladatai, valamint a több ügyfelet kiszolgáló alkalmazás.

### Hozzáadva

- 29. fejezet: ügyviteli űrlapok: rendelés tételekkel, egymástól függő legördülők, címkék jelölőnégyzetekkel, több lépéses űrlap.
- 30. fejezet: jóváhagyási folyamat, tömeges művelet, árlista betöltése CSV-ből és Excelből előnézettel, irányítópult diagrammal.
- 31. fejezet: beszédes cím, keresőknek szánt adatok, oldaltérkép; kapcsolati űrlap levélszemét ellen védve; magyar és angol felület.
- 33. fejezet: funkciókapcsoló; több bérlő egy alkalmazásban.
- F függelék: hat új interjúkérdés.

### Módosítva

- Az architektúra a 29. helyett a 32., a régi rendszer átvétele a 30. helyett a 34. fejezet.
- `data/ch30-legacy`: az új neve `data/legacy-vouchers`.

### Javítva

- 27. fejezet: a böngészős tesztre a 23.5 hivatkozik.
- C függelék: a MySQL- és MariaDB-változatban a kódolás is szerepel (`CharSet=utf8mb4`), mert egy `latin1` szerver az `ő` és az `ű` betűt szó nélkül lecseréli.
- PDF: a JSON-részletek nem jelennek meg pirossal.
- PDF: a másik részre és a `data` fájljaira mutató hivatkozások a GitHubra visznek; eddig nem nyíltak meg.

## [0.30] – 2026-12-25

A jegyzet második része: tizennyolc új fejezet és három függelék arról, ami a munkahelyen vár. Lektorálásra vár az egész.

### Hozzáadva

- **II. rész** külön fájlban, az I. rész alkalmazásának folytatása.
  - 13–15. fejezet: repository és unit of work; API-ra épülő nézetek TypeScripttel; middleware, szűrők, beállítások.
  - 16–18. fejezet: pull request, code review, GitHub Actions; indexek, lekérdezési tervek, nagy adatmennyiség; feltöltés, tárolás, export.
  - 19–22. fejezet: biztonság; háttérmunka és e-mail; külső szolgáltatások hibatűréssel; élő oldal SignalR-rel.
  - 23–24. fejezet: Docker és kiadás; üzemeltetés.
  - 25–28. fejezet: webáruház: kosár sütiben, összevonás belépéskor, rendelés; fizetés próbaszolgáltatóval, a PayPal és a Google Pay menete; visszaigazolás PDF-ben, átvevőpontok térképen; törlés, archívum, visszaállítás.
  - 29–30. fejezet: architektúra; egy régi MVC 5-ös alkalmazás átvétele.
  - E–G függelék: TypeScript C#-osoknak, interjúra készülve, merre tovább.
- I. rész: **Elmélet** dobozok az MVC mintáról és rokonairól, a modell fajtáiról, az állapotmentes HTTP-ről, az ellenőrzés szintjeiről, a függőséginjektálásról, a jogosultságról, a tranzakcióról és a tesztekről.
- I. rész: doboz arról, hogyan használd tanuláshoz az AI-t.
- `data`: nagy adathalmaz a 17., próba-fizetőszolgáltató a 26., és egy régi alkalmazás kódrészlete adatbázissal a 30. fejezethez.

### Javítva

- 7.3: a javaslatok lekérése hibás válasznál nem dob kivételt.
- 9.1: magyar hibaüzenet az ékezetes betűt tartalmazó e-mail-címre is.
- 3.1: a parancsok száma egyezik a táblázattal.
- PDF: a hosszú lépések a kódblokkok között törhetnek, ezért kevesebb a félig üres oldal.

## [0.12] – 2026-12-25

Az első kiadás: mind a tizenkét fejezet és a függelék kész, lektorálásra vár.

### Hozzáadva

- 01–02. fejezet: az MVC-projekt, controller, nézet, layout; útvonalak, paraméterek, nézetmodell, részleges nézet.
- 03–06. fejezet: adatbázis kódból (EF Core, migráció, kezdőadatok), űrlapok, validáció magyar üzenetekkel, kereshető, rendezhető, lapozható lista.
- 07–08. fejezet: JavaScript az oldalban (`fetch`, részleges HTML, JSON); szolgáltatásréteg, hibaoldalak, naplózás, két szerkesztő ütközése.
- 09–10. fejezet: regisztráció, belépés, szerepkörök, admin terület; jelentkezés a foglalkozásokra, tranzakcióval és zárolással.
- 11–12. fejezet: automatikus tesztek xUnittal; teljesítmény, gyorsítótár, közzététel, ellenőrzőlista az átadás előtt.
- Függelék: a régi ASP.NET MVC és a mai megfelelői, hibaelhárítás, MySQL és MariaDB, puska.
- `data`: a 03. fejezet két kezdőadat-fájlja, a kiadás mellől egy zipben is letölthető.

[0.36]: https://github.com/JuhaszZoltan/AspNetCoreMvc2026/compare/v0.34.1...v0.36
[0.34.1]: https://github.com/JuhaszZoltan/AspNetCoreMvc2026/compare/v0.34...v0.34.1
[0.34]: https://github.com/JuhaszZoltan/AspNetCoreMvc2026/compare/v0.30...v0.34
[0.30]: https://github.com/JuhaszZoltan/AspNetCoreMvc2026/compare/v0.12...v0.30
[0.12]: https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/tag/v0.12
