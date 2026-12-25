# ASP.NET Core MVC

Jegyzet és feladatgyűjtemény a szerveroldali webfejlesztéshez: teljes webalkalmazás ASP.NET Core MVC-vel és Entity Framework Core-ral, az első oldaltól az adatbázison, az űrlapokon, a bejelentkezésen és az automatikus teszteken át a közzétételig. Egyetlen alkalmazás, egy kitalált kézművesház weboldala nő fejezetről fejezetre.

**Verzió:** [0.12](https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/tag/v0.12) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

**Legfrissebb verzió:** <https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/latest> (a jegyzet PDF-ben, a feladatok fájljai egy zipben)

## Jegyzet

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
| Függelék | Régen így, most így; hibaelhárítás; MySQL és MariaDB; puska | lektorálásra vár |

A jegyzet párja az [ASP.NET Core Web API](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) jegyzet. Ott a szerver JSON-t küld, itt kész HTML-oldalt. A kettő egymás nélkül is használható. A technikusi vizsga gyakorlati feladataihoz a Web API-jegyzet való, mert ott REST API kell; a szerveroldali renderelést a programtanterv kéri.

## Mappaszerkezet

```text
AspNetCoreMvc2026/
├── aspnet-mvc-notes.md       a jegyzet (a forrás, ebből készül a PDF)
├── img/
│   ├── school-logo.png       az iskola logója a fedőlaphoz
│   └── web_*.png             képernyőképek a mintaalkalmazásról
├── data/                     a 03. fejezet kezdőadatai (kitalált adatok)
│   └── README.md             melyik fájl melyik feladathoz kell
├── tools/
│   ├── build.sh              a PDF újraépítése
│   ├── release.sh            a kiadás csatolt fájljai: a PDF és a feladatok zipje
│   └── pdf/                  Markdown → HTML (pandoc) → PDF (Chromium): szkriptek és stíluslapok
├── CHANGELOG.md
├── LICENSE                   CC BY-NC-SA 4.0, teljes szöveg
└── README.md
```

A `<!-- pdf-… -->` megjegyzések csak a PDF-építést vezérlik, a Markdown nézetben nem látszanak.

## A feladatok kipróbálása

Kell hozzá: Visual Studio 2026 az *ASP.NET and web development* munkacsomaggal, .NET 10 SDK, és a Visual Studióval települő SQL Server LocalDB. MySQL-lel vagy MariaDB-vel (XAMPP) is megoldható, az eltéréseket a C függelék írja le.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) betűtípus.

```sh
sh tools/build.sh
```

Az eredmény az `aspnet-mvc-notes.pdf`, amelyet a `.gitignore` kihagy a repóból.

## Verziószámozás

A verziószám a [Semantic Versioning](https://semver.org/lang/hu/) szerkezetét követi (MAJOR.MINOR.PATCH), egy jegyzetre alkalmazva:

- **MAJOR:** az 1.0 akkor jelenik meg, amikor mind a tizenkét fejezet és a függelék lektorált. Utána akkor nő, ha a jegyzet felépítése alapjaiban változik.
- **MINOR:** az 1.0 előtt az elkészült fejezetek száma (tizenkét fejezet: 0.12); utána új fejezet vagy feladat, illetve olyan átrendezés, amely megváltoztatja a feladatok számozását.
- **PATCH:** javítás, pontosítás, tördelés, új feladat és átszámozás nélkül.

A változások részletei a [CHANGELOG.md](CHANGELOG.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült [Mosh Hamedani](https://codewithmosh.com/) leckéi nyomán.

Készült az [NMSZC Szent-Györgyi Albert Technikum](https://szentgyorgyi-nmszc.hu/) számára.

## Licenc

[Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). Szabadon felhasználható és átdolgozható nem kereskedelmi célra, a szerző megnevezésével, és az átdolgozás is csak ugyanezzel a licenccel adható tovább. A teljes szöveg a [LICENSE](LICENSE) fájlban van.
