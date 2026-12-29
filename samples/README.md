# Mintaprogramok

A jegyzet mintaalkalmazása fejezetenként, a fejezet végi állapotban, magyarázó megjegyzésekkel. A megjegyzések elején a szám a jegyzet szakaszára utal (például `7.3:`). Kétféleképpen használd:

- **Elakadtál?** Vesd össze a sajátoddal azt az egy fájlt, amelyik nem működik.
- **Kihagytál egy fejezetet?** Másold ki az előző fejezet mappáját, és onnan folytasd.

A „Gyakorló feladatok”-hoz szándékosan nincs megoldás: ezek mutatják meg, hogy egyedül is megy.

## Melyik mappa mi?

| Mappa | Mivel bővült? | Tesztek |
|---|---|---|
| [`CH01`](CH01) | első oldalak, közös keret | – |
| [`CH02`](CH02) | útvonalak, szűrés, nézetmodell | – |
| [`CH03`](CH03) | adatbázis, migráció, kezdőadatok | – |
| [`CH04`](CH04) | létrehozás, szerkesztés, törlés | – |
| [`CH05`](CH05) | ellenőrzés a szerveren és a böngészőben | – |
| [`CH06`](CH06) | keresés, rendezés, lapozás | – |
| [`CH07`](CH07) | JavaScript: frissülő lista, javaslatok | – |
| [`CH08`](CH08) | szolgáltatásréteg, hibaoldalak, naplózás, ütközésfigyelés | – |
| [`CH09`](CH09) | belépés, szerepkörök, Admin terület | – |
| [`CH10`](CH10) | jelentkezés, zárolás | – |
| [`CH11`](CH11) | tesztprojekt | igen |
| [`CH12`](CH12) | gyorsítás, közzététel; az I. rész vége | igen |
| [`CH13`](CH13) | repository és unit of work | igen |
| [`CH14`](CH14) | API-ra épülő nézetek TypeScripttel, partneroldal (`WorkshopPartner`) | igen |
| [`CH16`](CH16) | 15–16. fejezet: middleware, szűrő, beállítások; ismétlés egy hét múlva, build-szerver | igen |
| [`CH18`](CH18) | 17–18. fejezet: indexek, módosítási napló, kimutatás; képfeltöltés, CSV | igen |
| [`CH20`](CH20) | 19–20. fejezet: saját foglalkozás, kétlépcsős és Google-belépés; kimenő levelek, emlékeztető | igen |
| [`CH21`](CH21) | euróár, gyorsítótár, fizetési visszajelzés | igen |
| [`CH22`](CH22) | élő szabad helyek SignalR-rel | igen |
| [`CH23`](CH23) | Docker, böngészős teszt | igen |
| [`CH24`](CH24) | állapotjelzés, nyomkövetés, mentés és visszaállítás | igen |
| [`CH25`](CH25) | webáruház: kosár, rendelés | igen |
| [`CH26`](CH26) | fizetés próbaszolgáltatóval és PayPallal | igen |
| [`CH27`](CH27) | PDF-visszaigazolás, átvevőpontok a térképen | igen |
| [`CH28`](CH28) | archívum, visszaállítás, temporal table | igen |
| [`CH29`](CH29) | anyagrendelés tételekkel, címkék, több lépéses űrlap | igen |
| [`CH30`](CH30) | jóváhagyás, tömeges művelet, import, irányítópult | igen |
| [`CH31`](CH31) | beszédes címek, kapcsolati űrlap, magyar és angol felület | igen |
| [`CH32`](CH32) | fórum: részek, témák, formázott hozzászólások, bejelentés | igen |
| [`CH33`](CH33) | privát üzenetváltás SignalR-rel | igen |
| [`CH34`](CH34) | várólista külön szeletben, szerkezeti tesztek, döntési napló (`docs/adr`) | igen |
| [`CH35`](CH35) | funkciókapcsoló; külön alkalmazás több bérlővel (`HousesWeb`) | igen |
| [`CH36`](CH36) | a régi rendszer átvétele; a teljes jegyzet végállapota | igen |
| [`APPENDIX-C-MYSQL`](APPENDIX-C-MYSQL) | C függelék: a `CH12` alkalmazása MySQL-lel vagy MariaDB-vel (XAMPP) | – |

A 15., a 17. és a 19. fejezetnek nincs külön mappája: a rákövetkező fejezet mappája az ő kódjukat is tartalmazza.

## Indítás

1. Nyisd meg a mappában lévő `WorkshopWeb.slnx` fájlt a Visual Studióban.
2. A 3. fejezettől: *Package Manager Console*, `Update-Database` (a `CH36`-ban `Update-Database -Context ApplicationDbContext`). A kezdőadatok is ekkor kerülnek a táblákba.
3. A 9. fejezettől add meg az első munkatárs belépési adatait: jobb gomb a projekten, *Manage User Secrets*, `Staff:Email` és `Staff:Password`. A munkatársat az első indítás veszi fel.
4. Indítsd el a `https` profillal: a `WorkshopWeb` a <https://localhost:7170>, a `WorkshopPartner` a <https://localhost:7145> címen indul.

A kapcsolati szövegek LocalDB-re mutatnak (`(localdb)\MSSQLLocalDB`), az `APPENDIX-C-MYSQL` mappában a XAMPP alapbeállítására (3306-os port, `root`, jelszó nélkül). A csomagok a 10.0.16-os verzióval mennek; a *NuGet* ablak *Updates* fülén bátran frissítsd őket a legfrissebb 10.0.x-re.

## Titkok

Mindegyik a *Manage User Secrets* ablakba való, nem az `appsettings.json`-ba. Mindegyik elhagyható: az oldal nélkülük is elindul, csak az adott funkció hiányzik (az első nélkül nem lesz munkatárs, aki az Admin területre belép).

| Kulcs | Mettől? | Érték |
|---|---|---|
| `Staff:Email`, `Staff:Password` | 9. | az első munkatárs; a jelszó legalább 8 karakter, számjeggyel |
| `Google:ClientId`, `Google:ClientSecret` | 19. | belépés Google-fiókkal (19.4) |
| `External:PaymentSecret` | 21. | a fizetési visszajelzés aláírásához: `proba-titok-fejleszteshez` |
| `Payments:ApiKey` | 26. | a próbaszolgáltatóhoz: `proba-kulcs` |
| `Map:GoogleKey` | 27. | Google Maps Embed-kulcs; nélküle a térkép helyén hivatkozás látszik |
| `Legacy:Url`, `ConnectionStrings:Legacy` | 36. | a régi oldal és az adatbázisa (36.2) |

## Tudnivalók

- **Közös adatbázis.** Minden mappa ugyanazt a `WorkshopWeb` adatbázist használja. Ha egy korábbi fejezetre lépsz vissza, előtte add ki a `Drop-Database` parancsot, utána az `Update-Database`-t.
- **A tesztek adatbázisa** a `WorkshopWebTests`, minden mappában ugyanaz: két mappa tesztjeit ne futtasd egyszerre. A `HousesWeb` tesztjeinek saját adatbázisuk van.
- **TypeScript (14. fejezettől).** A fordító NuGet-csomag, Node.js nem kell hozzá. A `wwwroot/dist` mappát az első fordítás hozza létre.
- **Fizetés (26. fejezettől).** A próbaszolgáltatót külön indítsd el, a fejezet mappájából: `dotnet run tools/test-pay.cs`.
- **Docker (23. fejezettől).** Az `.env.example` másolata legyen `.env`, a jelszavakat cseréld le benne.
- **Böngészős teszt (23. fejezettől).** Az első futás előtt egyszer: `pwsh WorkshopWeb.Tests/bin/Debug/net10.0/playwright.ps1 install chromium`.
- **Több bérlő (35. fejezettől).** A `HousesWeb` magától létrehozza az adatbázisát, amikor Development környezetben elindul. Két címe van: <https://korong.dev.localhost:7180> és <https://bagoly.dev.localhost:7180>.
- **Könyvtárak.** A `wwwroot/lib` mappában csak a használt fájlok maradtak meg. A Bootstrap, a jQuery, a jQuery Validation, a SignalR és a Chart.js MIT licencű, a Leaflet BSD-2; a licencük a mappájukban van. A többi fájlra a jegyzet licence érvényes ([CC BY-NC-SA 4.0](../LICENSE)).
