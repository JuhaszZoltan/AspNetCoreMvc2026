# ASP.NET Core MVC

Jegyzet és feladatgyűjtemény a szerveroldali webfejlesztéshez: teljes webalkalmazás ASP.NET Core MVC-vel és Entity Framework Core-ral, az első oldaltól az adatbázison, az űrlapokon, a bejelentkezésen és az automatikus teszteken át a közzétételig. Egyetlen alkalmazás, egy kitalált kézművesház weboldala nő fejezetről fejezetre.

A jegyzet két részből áll. Az **I. rész** a tanórák anyaga: egy működő, tesztelt, közzétehető alkalmazás. A **II. rész** ugyanezt az alkalmazást viszi tovább oda, ahol egy munkahelyi projekt tart; annak szól, aki fejlesztőként ASP.NET-es csapathoz szeretne csatlakozni.

**Verzió:** [0.34.1](https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/tag/v0.34.1) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

**Legfrissebb verzió:** <https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/latest> (a jegyzet PDF-ben, a feladatok fájljai és a mintaprogramok egy-egy zipben)

## I. rész: az első oldaltól a közzétételig

[aspnet-mvc-notes.md](aspnet-mvc-notes.md)

| Fejezet | Téma | Állapot |
|---|---|---|
| 01 | Az első oldalak: controller, nézet, layout | lektorálásra vár |
| 02 | Útvonalak, paraméterek, nézetmodell | lektorálásra vár |
| 03 | Adatbázis kódból: EF Core | lektorálásra vár |
| 04 | Űrlapok: létrehozás, szerkesztés, törlés | lektorálásra vár |
| 05 | Validáció | lektorálásra vár |
| 06 | Kereshető, lapozható lista | lektorálásra vár |
| 07 | JavaScript az oldalban | lektorálásra vár |
| 08 | Rétegek, hibakezelés, naplózás | lektorálásra vár |
| 09 | Bejelentkezés és jogosultság | lektorálásra vár |
| 10 | Egy funkció az elejétől a végéig: jelentkezés | lektorálásra vár |
| 11 | Automatikus tesztek | lektorálásra vár |
| 12 | Teljesítmény és közzététel | lektorálásra vár |
| A–D függelék | Régen így, most így; hibaelhárítás; MySQL és MariaDB; puska | lektorálásra vár |

## II. rész: ami a munkahelyen vár

[aspnet-mvc-notes-part-2.md](aspnet-mvc-notes-part-2.md)

| Fejezet | Téma | Szint | Állapot |
|---|---|---|---|
| 13 | Repository és unit of work | junior | lektorálásra vár |
| 14 | API-ra épülő nézetek, TypeScripttel | junior | lektorálásra vár |
| 15 | A kérés útja belülről: middleware, szűrők, beállítások | junior | lektorálásra vár |
| 16 | Csapatban dolgozni: pull request, code review, GitHub Actions | junior | lektorálásra vár |
| 17 | SQL és EF Core mélyebben | junior–medior | lektorálásra vár |
| 18 | Fájlok: feltöltés, tárolás, export | junior | lektorálásra vár |
| 19 | Biztonság | medior | lektorálásra vár |
| 20 | Háttérmunka és e-mail | medior | lektorálásra vár |
| 21 | Külső szolgáltatások | medior | lektorálásra vár |
| 22 | Élő oldal: SignalR | medior | lektorálásra vár |
| 23 | Docker és kiadás | medior | lektorálásra vár |
| 24 | Üzemeltetés | medior–senior | lektorálásra vár |
| 25 | Webáruház: kosár és rendelés | junior–medior | lektorálásra vár |
| 26 | Fizetés | medior | lektorálásra vár |
| 27 | PDF és térkép | junior–medior | lektorálásra vár |
| 28 | Törlés, archívum, visszaállítás | medior | lektorálásra vár |
| 29 | Ügyviteli űrlapok | medior | lektorálásra vár |
| 30 | Jóváhagyás, import, irányítópult | medior | lektorálásra vár |
| 31 | Nyilvános oldal: keresők, kapcsolati űrlap, két nyelv | medior | lektorálásra vár |
| 32 | Fórum | junior–medior | lektorálásra vár |
| 33 | Üzenetváltás: privát beszélgetés, azonnal | medior | lektorálásra vár |
| 34 | Architektúra | senior | lektorálásra vár |
| 35 | Funkciókapcsoló és több bérlő | senior | lektorálásra vár |
| 36 | Régi rendszer átvétele | senior | lektorálásra vár |
| E–G függelék | TypeScript C#-osoknak; interjúra készülve; merre tovább? | | lektorálásra vár |

A jegyzet párja az [ASP.NET Core Web API](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) jegyzet. Ott a szerver JSON-t küld, itt kész HTML-oldalt. A kettő egymás nélkül is használható. A technikusi vizsga gyakorlati feladataihoz a Web API-jegyzet való, mert ott REST API kell; a szerveroldali renderelést a programtanterv kéri.

## Mappaszerkezet

```text
AspNetCoreMvc2026/
├── aspnet-mvc-notes.md         I. rész (a forrás, ebből készül a PDF)
├── aspnet-mvc-notes-part-2.md  II. rész
├── img/
│   ├── school-logo.png         az iskola logója a fedőlaphoz
│   └── web_*.png               képernyőképek a mintaalkalmazásról
├── data/                       a 03., a 17., a 26. és a 36. fejezet fájljai (kitalált adatok)
│   └── README.md               melyik fájl melyik feladathoz kell
├── samples/                    a fejezetek végállapota, magyarázó megjegyzésekkel (CH01 … CH36)
│   └── README.md               melyik mappa mi, és hogyan indul
├── tools/
│   ├── build.sh                a két PDF újraépítése
│   ├── release.sh              a kiadás csatolt fájljai: a két PDF, a feladatok és a minták zipje
│   └── pdf/                    Markdown → HTML (pandoc) → PDF (Chromium): szkriptek és stíluslapok
├── CHANGELOG.md
├── LICENSE                     CC BY-NC-SA 4.0, teljes szöveg
└── README.md
```

A `<!-- pdf-… -->` megjegyzések csak a PDF-építést vezérlik, a Markdown nézetben nem látszanak.

## A feladatok kipróbálása

A kész programok fejezetenként a [`samples`](samples) mappában vannak, az indításukat a [samples/README.md](samples/README.md) írja le.

Kell hozzá: Visual Studio 2026 az *ASP.NET and web development* munkacsomaggal, .NET 10 SDK, és a Visual Studióval települő SQL Server LocalDB. MySQL-lel vagy MariaDB-vel (XAMPP) is megoldható, az eltéréseket a C függelék írja le. A II. rész 23. fejezetéhez Docker, a 36.-hoz a .NET Framework sablonjai is kellenek. Node.js nem: a TypeScript fordítója NuGet-csomagból jön.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) betűtípus.

```sh
sh tools/build.sh
```

Az eredmény az `aspnet-mvc-notes.pdf` és az `aspnet-mvc-notes-part-2.pdf`, amelyeket a `.gitignore` kihagy a repóból.

## Verziószámozás

A verziószám a [Semantic Versioning](https://semver.org/lang/hu/) szerkezetét követi (MAJOR.MINOR.PATCH), egy jegyzetre alkalmazva:

- **MAJOR:** az 1.0 akkor jelenik meg, amikor mindkét rész minden fejezete és függeléke lektorált. Utána akkor nő, ha a jegyzet felépítése alapjaiban változik.
- **MINOR:** az 1.0 előtt az elkészült fejezetek száma (tizenkét fejezet: 0.12, harminchat: 0.36); utána új fejezet vagy feladat, illetve olyan átrendezés, amely megváltoztatja a feladatok számozását.
- **PATCH:** javítás, pontosítás, tördelés, új feladat és átszámozás nélkül.

A változások részletei a [CHANGELOG.md](CHANGELOG.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült [Mosh Hamedani](https://codewithmosh.com/) leckéi nyomán.

Készült az [NMSZC Szent-Györgyi Albert Technikum](https://szentgyorgyi-nmszc.hu/) számára.

## Licenc

[Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). Szabadon felhasználható és átdolgozható nem kereskedelmi célra, a szerző megnevezésével, és az átdolgozás is csak ugyanezzel a licenccel adható tovább. A teljes szöveg a [LICENSE](LICENSE) fájlban van.
