# ASP.NET Core MVC

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school">
<img src="img/school-logo.png" alt="logó">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
<p class="cover-title">ASP.NET Core MVC</p>
<p class="cover-sub">Jegyzet és feladatgyűjtemény: weboldal a szerverről</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Készült [Mosh Hamedani](https://codewithmosh.com/) leckéi nyomán

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről: célok és elvek

**Mi a cél?** Aki végigdolgozza, meg tud írni egy teljes webalkalmazást, amelynek az oldalait a szerver állítja össze: adatbázisból dolgozik, űrlapokat fogad, ellenőrzi az adatokat, beléptet, jogosultságot kezel, és ki is lehet tenni egy szerverre.

**Mire épít?** A C#-ra (osztály, tulajdonság, `List<T>`, LINQ), az SQL alapjaira, valamint a HTML-re, a CSS-re és a Bootstrapre. JavaScript csak a 07. fejezetben kell, ott is kevés. Webes keretrendszert nem kell ismerned: a kérés útjától indulunk.

**Hogyan épül fel?** Egyetlen alkalmazás nő az elejétől a végéig: egy kitalált kézművesház, a **Korong** weboldala. Az első fejezetben néhány foglalkozást sorol fel egy listából, a végén belépett látogatók jelentkeznek a foglalkozásokra, a munkatársak pedig egy külön felületen szerkesztik őket. Minden lépés után van mit megnézni a böngészőben.

**Mi a kapcsolata a Web API-jegyzettel?** Az [ASP.NET Core Web API](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) jegyzet szervere JSON-t küld, és az oldalt a böngészőben futó JavaScript rakja össze. Itt a szerver kész HTML-t küld. A két jegyzet egymás nélkül is használható. Ahol ugyanaz a téma ott részletesebb (REST, DTO, JWT, integrációs tesztek), ott hivatkozunk rá. Annak a 10. fejezete az MVC rövid bemutatása; ez a jegyzet ugyanazt az elejéről, lépésenként építi fel.

**Mire jó a vizsgán?** A programtanterv a backend tantárgyban kéri a szerveroldali renderelést, az MVC-t és az űrlapok kezelését. A technikusi vizsga gyakorlati részei viszont REST API-t kérnek: a helyszíni backend-feladat néhány végpontos REST API (KKK 8.4.5), és a vizsgaremekben is RESTful szerver- és kliensoldali komponens kell (KKK 8.4.2). MVC-felület a vizsgaremekben ezért csak kiegészítés lehet, például belső admin oldal. A REST-részhez a Web API-jegyzet való.

**Van folytatása?** Igen, a [II. rész](aspnet-mvc-notes-part-2.md) ugyanezt az alkalmazást viszi tovább oda, ahol egy munkahelyi projekt tart: API-ra épülő oldalak, csapatmunka, biztonság, háttérmunka, Docker, üzemeltetés, architektúra. A vizsgához nem kell.

**Milyen eszközökkel?** Visual Studio 2026, .NET 10, SQL Server (a Visual Studióval települő LocalDB) és az Entity Framework Core. A kinézetet a sablonnal érkező Bootstrap adja.

**Elnevezés.** Az azonosítók angolok, a felhasználónak szóló szövegek magyarok. A címekben kisbetűs, többes számú főnevek állnak: `/workshops`.

<!-- pdf-page-break -->

## Fejezetek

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

## Hogyan használd?

Egy feladat felépítése:

1. **Cél**: mit tud majd az oldal.
2. **Oldalak**: melyik cím mit mutat.
3. **Új elem**: amit ebben a feladatban tanulsz.
4. **Működés**: lépésről lépésre, mit csinálj.
5. **Ellenőrizd**: mit csinálj a böngészőben, és mit kell látnod. Ha minden sor stimmel, kész vagy.
6. **Továbbfejlesztési lehetőségek**: ötletek, ha maradt időd.

A **Jó tudni** dobozok gyakorlati tanácsok. Az **Elmélet** dobozok a minták és a fogalmak hátterét adják, a **Háttér** dobozok olvasnivalók: ezek nélkül is megoldod a feladatot, de az Elméletből érted meg, **miért** így csináljuk. A fejezetek végén a **Mi a hiba?** kérdések kódolvasást gyakoroltatnak: előbb tippelj, utána próbáld ki. A **Gyakorló feladatok** önálló munkára valók.

> **AI-val vagy nélküle?** Egy csevegő a jegyzet minden feladatát megoldja helyetted. Épp ezért nem ér semmit, ha megoldja: a feladat nem azért van, hogy kész legyen, hanem hogy **te** meg tudd csinálni. Használd inkább így:
>
> 1. **Előbb te.** Fél órát egyedül. Írd le, mit vársz, és mi történik helyette.
> 2. **Magyarázatot kérj, ne megoldást.** „Miért `null` itt a `Model`?” jó kérdés. „Írd meg a controllert” nem az.
> 3. **Csak azt tartsd meg, amit értesz.** Ha egy sort nem tudsz elmondani a melletted ülőnek, töröld ki.
> 4. **Másnap még egyszer,** üres fájlból, segítség nélkül. Ha megy, a tiéd. Ha nem, most derült ki, és nem a vizsgán.

**Elakadtál, vagy kihagytál egy fejezetet?** A [`samples`](samples) mappában minden fejezet végállapota megvan, magyarázó megjegyzésekkel. A [`data`](data) mappában a kezdőadatok vannak. A [legfrissebb kiadásnál](https://github.com/JuhaszZoltan/AspNetCoreMvc2026/releases/latest) mindkettő zipben is letölthető. A minta adatokban a foglalkozások dátuma a futtatás napjához igazodik, ezért nálad más dátumok lesznek. A nevek és az adatok kitaláltak. A kódrészletekben a `// …` és az `@* … *@` jel a változatlanul maradó részt jelöli.

---

# 01 – Az első oldalak: controller, nézet, layout

| | |
|---|---|
| **Témakör** | a kérés útja; az MVC minta; az MVC-projekt felépítése; controller, action, nézet; Razor: `@model`, kifejezés, `@if`, `@foreach`; layout; tag helper; `NotFound()`; magyar dátum- és számformátum |
| **Előfeltétel** | C#: osztály, `List<T>`, LINQ (`OrderBy`, `FirstOrDefault`); HTML és Bootstrap-alapok |
| **Emlékeztető** | Bootstrap: [Tables](https://getbootstrap.com/docs/5.3/content/tables/), [Badges](https://getbootstrap.com/docs/5.3/components/badge/), [Navbar](https://getbootstrap.com/docs/5.3/components/navbar/); MDN: [A HTTP áttekintése](https://developer.mozilla.org/docs/Web/HTTP/Guides/Overview) |
| **Becsült idő** | 1 hét (kb. 4 óra) |
| **Mintakód** | [`samples/CH01`](samples/CH01): a fejezet végi állapot |

Beírsz egy címet a böngészőbe, és megjelenik egy oldal. A kettő között a böngésző egy **kérést** (request) küldött a szervernek, a szerver pedig egy **választ** (response) adott vissza, benne a HTML-lel. Ebben a jegyzetben a szervert írod meg: azt a programot, amelyik a kéréshez elkészíti az oldalt.

A fejezet végére áll a Korong Kézművesház weboldalának váza: kezdőlap, a foglalkozások listája és egy-egy foglalkozás adatlapja. Az adatok most még egy C#-listában vannak, adatbázis a 03. fejezettől lesz.

**Olvasnivaló a fejezethez:** [Overview of ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/overview?view=aspnetcore-10.0) és [Razor syntax reference](https://learn.microsoft.com/aspnet/core/mvc/views/razor?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 1.1 Az MVC-projekt

**Cél:** új projekt a sablonból, és tudd, melyik mappában mi van.

> **Új elem: az MVC minta**
>
> A program három részre oszlik, mindegyiknek egy dolga van:
>
> - **Model** (modell): az adat és a rá vonatkozó szabályok, például egy foglalkozás osztálya. Semmit nem tud arról, hogyan jelenik meg.
> - **View** (nézet): a `.cshtml` fájl, amely az adatból HTML-t készít. Csak megjelenít, nem számol és nem ment.
> - **Controller** (vezérlő): fogadja a kérést, előkészíti az adatot, és kiválasztja a nézetet.
>
> A controller metódusait, amelyekhez cím tartozik, **action**nek hívjuk.

**Működés:**

1. Visual Studio 2026: *Create a new project*, a sablon az **ASP.NET Core Web App (Model-View-Controller)** (C#). A projekt neve `WorkshopWeb`, a *Place solution and project in the same directory* legyen bepipálva.
2. A következő ablakban *Framework*: **.NET 10.0 (Long Term Support)**, *Authentication type*: *None*, a *Configure for HTTPS* maradjon bepipálva.
3. Indítsd el (*https*). A sablon két oldalt hoz: *Home* és *Privacy*.
4. Nézd meg a *Solution Explorer*ben, mi hol van:

| Mappa, fájl | Mi van benne? |
|---|---|
| `Controllers` | a controllerek: most egy, a `HomeController` |
| `Models` | az adatosztályok |
| `Views` | controllerenként egy mappa, benne actionönként egy nézet |
| `Views/Shared` | amit több oldal használ: a `_Layout.cshtml` a közös keret (menü, lábléc) |
| `Views/_ViewImports.cshtml` | a minden nézetben érvényes `@using` sorok |
| `wwwroot` | a böngészőnek változtatás nélkül kiadott fájlok: CSS, JavaScript, kép; a `lib` mappában a Bootstrap és a jQuery |
| `appsettings.json` | beállítások; ide kerül majd az adatbázis címe |
| `Program.cs` | innen indul az alkalmazás: szolgáltatások, a kérés feldolgozásának lépései, útvonalak |

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` cím | a sablon kezdőlapja, „Welcome” |
| A `/home/privacy` cím | a *Privacy* oldal |
| A `/home/nincs` cím | 404: a böngésző saját hibaoldala |

> **Elmélet: miért három rész?**
>
> Az alapelv neve a **felelősségek szétválasztása** (*separation of concerns*): ami más okból változik, legyen külön. A kinézetet a grafikus miatt írod át, a szabályt a megrendelő miatt, az útvonalat a keresők miatt. Ha mindez egy fájlban van, mindhárom változtatás ugyanott okozhat hibát.
>
> A minta régebbi a webnél: 1979-ben asztali programokhoz írták le. Ott a nézet élőben figyelte a modellt, és magától frissült. A weben erre alapból nincs mód: a kérés bejön, a válasz kimegy, és a kapcsolatnak vége (a kivétel a II. rész 22. fejezete). A webes MVC ezért egyirányú: **kérés → controller → modell → nézet → válasz**.

---

## 1.2 A kérés útja: egy saját oldal

**Cél:** a `/workshops/next` címen a következő foglalkozás címe, leírása, kezdése és ára.

> **Új elem: a címből metódus lesz**
>
> A `Program.cs` végén ez a minta mondja meg, melyik cím melyik actionhöz tartozik:
>
> ```csharp
> app.MapControllerRoute(
>     name: "default",
>     pattern: "{controller=Home}/{action=Index}/{id?}")
>     .WithStaticAssets();
> ```
>
> A cím első része a controller neve (a `Controller` végződés nélkül), a második az action neve, a harmadik egy elhagyható `id`. Ami hiányzik, az az egyenlőségjel utáni alapérték:
>
> | Cím | Controller | Action | `id` |
> |---|---|---|---|
> | `/` | `HomeController` | `Index` | nincs |
> | `/workshops` | `WorkshopsController` | `Index` | nincs |
> | `/workshops/next` | `WorkshopsController` | `Next` | nincs |
> | `/workshops/details/3` | `WorkshopsController` | `Details` | 3 |
>
> A kis- és nagybetű a címben nem számít.

> **Új elem: action és nézet**
>
> A `return View(workshop);` a modellt átadja a nézetnek. Melyiknek? A `Views` mappában a controller nevével egyező mappában az action nevével egyező fájlnak: itt a `Views/Workshops/Next.cshtml`-nek.
>
> A nézet HTML, amelybe `@` jellel írsz C#-ot:
>
> - az első sorban a `@model Workshop` megmondja, milyen típusú adatot vár;
> - a `Model` tulajdonság maga az adat, amelyet a controller átadott;
> - a `@Model.Title` kiírja az értéket;
> - a `@{ … }` blokkban utasítások állnak, kiírás nélkül;
> - a `@if` ágában újra HTML jön.

**Működés:**

1. Új osztály a `Models` mappában:

   ```csharp
   namespace WorkshopWeb.Models;

   public class Workshop
   {
       public int Id { get; set; }
       public string Title { get; set; } = "";
       public string Description { get; set; } = "";
       public DateTime StartsAt { get; set; }
       public decimal DurationHours { get; set; }
       public int Capacity { get; set; }
       public int Price { get; set; }
       public bool IsForBeginners { get; set; }
   }
   ```

2. Új mappa: `Data`, benne a `SampleData` osztály. Az első elem után vedd fel a többit is a táblázatból. A leírást te találd ki.

   ```csharp
   using WorkshopWeb.Models;

   namespace WorkshopWeb.Data;

   public static class SampleData
   {
       public static List<Workshop> Workshops { get; } =
       [
           new Workshop
           {
               Id = 1, Title = "Korongozás kezdőknek",
               Description = "Az első saját tálad a fazekaskorongon.",
               StartsAt = DateTime.Today.AddDays(3).AddHours(17),
               DurationHours = 2.5m, Capacity = 8, Price = 9500,
               IsForBeginners = true
           },
           // …
       ];
   }
   ```

   | `Id` | `Title` | nap, óra | `DurationHours` | `Capacity` | `Price` | kezdőknek |
   |---|---|---|---|---|---|---|
   | 1 | Korongozás kezdőknek | +3, 17 | 2,5 | 8 | 9500 | igen |
   | 2 | Bögre festése | +5, 10 | 1,5 | 12 | 6500 | igen |
   | 3 | Szövés kereten | +7, 17 | 2 | 10 | 7500 | igen |
   | 4 | Madáretető építése | +13, 9 | 4 | 6 | 12500 | nem |
   | 5 | Könyvkötés | +8, 17 | 3,5 | 8 | 9500 | nem |
   | 6 | Nemezelés gyerekeknek | +4, 10 | 1,5 | 12 | 4500 | igen |

3. Jobb kattintás a `Controllers` mappán, *Add → Controller…*, *MVC Controller - Empty*, név: `WorkshopsController`. A tartalma:

   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using WorkshopWeb.Data;
   using WorkshopWeb.Models;

   namespace WorkshopWeb.Controllers;

   public class WorkshopsController : Controller
   {
       // GET: /workshops/next
       public IActionResult Next()
       {
           Workshop workshop = SampleData.Workshops
               .OrderBy(w => w.StartsAt)
               .First();
           return View(workshop);
       }
   }
   ```

4. Jobb kattintás a `Next` metódus nevén, *Add View…*, *Razor View - Empty*, név: `Next.cshtml`. A Visual Studio a `Views/Workshops` mappát is létrehozza.

   ```cshtml
   @model Workshop
   @{
       ViewData["Title"] = "A következő foglalkozás";
   }

   <h1>A következő foglalkozás</h1>
   <h2>@Model.Title</h2>
   <p>@Model.Description</p>
   <p>
       Kezdés: @Model.StartsAt.ToString("yyyy. MM. dd. HH:mm"),
       ár: @Model.Price Ft
   </p>
   @if (Model.IsForBeginners)
   {
       <p><strong>Kezdőknek is ajánljuk.</strong></p>
   }
   ```

5. Nézd meg az oldal forrását (Ctrl + U). Az `@` jeles részek eltűntek: a böngésző már csak a kész HTML-t kapja. Az ékezetes betűk egy része `&#xE1;` alakban áll: a kiírt értékekben a Razor minden nem angol betűt így kódol, és a böngésző helyesen jeleníti meg.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/workshops/next` cím | Korongozás kezdőknek, a mai naphoz képest három nappal későbbi dátum, 17:00, „ár: 9500 Ft”, „Kezdőknek is ajánljuk.” |
| A `/WORKSHOPS/NEXT` cím | ugyanaz az oldal |
| A 6-os foglalkozásnál a `+4` nap átírása `+1`-re, újraindítás | Nemezelés gyerekeknek (utána írd vissza) |
| A `Price` értékét 0-ra írod át | „ár: 0 Ft”: a nézet azt írja ki, ami a modellben van |

> **Elmélet: megállapodás beállítás helyett**
>
> Sehol nem írtad le, hogy a `/workshops/next` címhez a `WorkshopsController` `Next` metódusa és a `Views/Workshops/Next.cshtml` tartozik. A **nevük** köti össze őket. Ez a *convention over configuration*: ha követed a megállapodást, nincs mit beállítani, és egy idegen MVC-projektben is azonnal tudod, mit hol keress. Az ára, hogy egy elgépelt név nem fordítási hiba, hanem futás közbeni 404 vagy *The view 'Next' was not found* kivétel.

**Továbbfejlesztési lehetőségek:**

- Ha a foglalkozás a következő 24 órán belül kezdődik, jelenjen meg egy piros „Hamarosan kezdődik!” sor.

---

## 1.3 Lista táblázatban

**Cél:** a `/workshops` oldal táblázatban mutatja az összes foglalkozást, kezdés szerint rendezve.

> **Új elem: `@foreach` a nézetben**
>
> A modell lista is lehet: `@model List<Workshop>`. A `@foreach` kapcsos zárójelei között HTML áll, ez ismétlődik minden elemre. A C#-kód és a HTML szabadon egymásba ágyazható:
>
> ```cshtml
> @foreach (Workshop workshop in Model)
> {
>     <tr>
>         <td>@workshop.Title</td>
>     </tr>
> }
> ```
>
> Ha a kifejezésben szóköz vagy művelet van, zárójel kell köré: az `@price * 2` a `9500 * 2` szöveget írja ki, az `@(price * 2)` a 19000-et. Zárójel kell akkor is, ha közvetlenül betű követi: `@(price)Ft`.

**Működés:**

1. Az új action a controller elejére:

   ```csharp
   // GET: /workshops
   public IActionResult Index()
   {
       List<Workshop> workshops = SampleData.Workshops
           .OrderBy(w => w.StartsAt)
           .ToList();
       return View(workshops);
   }
   ```

2. A nézet (`Views/Workshops/Index.cshtml`):

   ```cshtml
   @model List<Workshop>
   @{
       ViewData["Title"] = "Foglalkozások";
   }

   <h1>Foglalkozások</h1>
   <p>Összesen @Model.Count foglalkozás.</p>

   <table class="table table-striped">
       <thead>
           <tr>
               <th>Cím</th>
               <th>Kezdés</th>
               <th class="text-end">Hossz (óra)</th>
               <th class="text-end">Ár (Ft)</th>
           </tr>
       </thead>
   ```

   A táblázat törzsében minden foglalkozás egy sor:

   ```cshtml
       <tbody>
           @foreach (Workshop workshop in Model)
           {
               <tr>
                   <td>
                       @workshop.Title
                       @if (workshop.IsForBeginners)
                       {
                           <span class="badge text-bg-success">kezdőknek</span>
                       }
                   </td>
                   <td>@workshop.StartsAt.ToString("yyyy. MM. dd. HH:mm")</td>
                   <td class="text-end">@workshop.DurationHours</td>
                   <td class="text-end">@workshop.Price.ToString("N0")</td>
               </tr>
           }
       </tbody>
   </table>
   ```

3. Nézd meg a számokat: a hosszban tizedesvessző vagy tizedespont van? Ez a gép nyelvi beállításától függ, és egy külföldi szerveren más lenne, mint nálad. Rögzítsd a magyar formátumot a `Program.cs`-ben, a `UseRouting` elé:

   ```csharp
   // Magyar dátum- és számformátum, a gép beállításától függetlenül.
   app.UseRequestLocalization("hu-HU");
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/workshops` cím | „Összesen 6 foglalkozás.”; a sorrend: Korongozás kezdőknek, Nemezelés gyerekeknek, Bögre festése, Szövés kereten, Könyvkötés, Madáretető építése |
| A Könyvkötés sora | hossz: 3,5 (vesszővel); ár: 9 500 (szóközzel tagolva); nincs jelvény |
| A `/workshops/index` cím | ugyanaz az oldal: az `Index` az alapértelmezett action |

**Továbbfejlesztési lehetőségek:**

- A 10 000 Ft fölötti árak félkövérek legyenek.
- A táblázat alá: a legolcsóbb foglalkozás címe és ára (LINQ: `MinBy`).

---

## 1.4 Az adatlap és a link

**Cél:** a lista címei linkek; a `/workshops/details/3` oldal egy foglalkozás minden adatát mutatja. Ha nincs ilyen azonosító, a válasz 404.

> **Új elem: paraméter a címből és a `NotFound()`**
>
> Az action paramétere a címből kap értéket, név szerint: a minta harmadik része `id`, ezért a `Details(int id)` paramétere is `id`. A `/workshops/details/3` címnél az `id` értéke 3.
>
> A felhasználó bármit beírhat a címsorba, ezért a keresett elem hiányozhat. Ilyenkor a `NotFound()` 404-es státuszkódú választ ad. Az `IActionResult` visszatérési típusba a nézet és a 404 is belefér.

> **Új elem: tag helper**
>
> Az `asp-` kezdetű attribútumokból a szerver készít valódi HTML-t. Az `<a>` elemnél a címet rakja össze:
>
> ```cshtml
> <a asp-action="Details" asp-route-id="@workshop.Id">@workshop.Title</a>
> ```
>
> A böngészőbe ez érkezik: `<a href="/workshops/details/3">Szövés kereten</a>`. Az `asp-controller` elhagyható, ha a mostani controllerre mutat. Kézzel írt `href` is működne, de az nem követi, ha az útvonalak mintája megváltozik.

**Működés:**

1. Az action:

   ```csharp
   // GET: /workshops/details/3
   public IActionResult Details(int id)
   {
       Workshop? workshop = SampleData.Workshops
           .FirstOrDefault(w => w.Id == id);
       if (workshop is null)
       {
           return NotFound();
       }
       return View(workshop);
   }
   ```

2. A nézet (`Views/Workshops/Details.cshtml`):

   ```cshtml
   @model Workshop
   @{
       ViewData["Title"] = Model.Title;
   }

   <h1>@Model.Title</h1>
   <p class="lead">@Model.Description</p>

   <dl class="row">
       <dt class="col-sm-3">Kezdés</dt>
       <dd class="col-sm-9">@Model.StartsAt.ToString("yyyy. MM. dd. HH:mm")</dd>
       <dt class="col-sm-3">Vége</dt>
       <dd class="col-sm-9">@Model.StartsAt.AddHours((double)Model.DurationHours).ToString("HH:mm")</dd>
       <dt class="col-sm-3">Férőhely</dt>
       <dd class="col-sm-9">@Model.Capacity fő</dd>
       <dt class="col-sm-3">Ár</dt>
       <dd class="col-sm-9">@Model.Price.ToString("N0") Ft</dd>
   </dl>

   <a asp-action="Index">Vissza a foglalkozásokhoz</a>
   ```

3. A lista nézetében a `@workshop.Title` helyére a doboz linkje kerül.
4. A linkek most `/Workshops/Details/3` alakúak. Kisbetűsek lesznek, ha a `Program.cs`-ben az `AddControllersWithViews` alá beírod:

   ```csharp
   builder.Services.AddRouting(options => options.LowercaseUrls = true);
   ```

**Képernyőkép:** a foglalkozások listája.

<p class="figure"><img class="shot" src="img/web_list.png" alt="Foglalkozások táblázat hat sorral, kezdőknek jelvényekkel" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A listában: Szövés kereten | `/workshops/details/3`; vége: 19:00, férőhely: 10 fő, ár: 7 500 Ft; a böngészőfül szövege a foglalkozás címével kezdődik |
| *Vissza a foglalkozásokhoz* | `/workshops` |
| A `/workshops/details/99` cím | 404 |
| A `/workshops/details/abc` és a `/workshops/details` cím | 404: ha az `id` nem szám vagy hiányzik, az `int` paraméter értéke 0, és nincs 0-s foglalkozás |

---

## 1.5 A közös keret

**Cél:** minden oldalon a kézművesház neve, magyar menü és lábléc; saját kezdőlap.

> **Új elem: a layout**
>
> A `Views/Shared/_Layout.cshtml` a teljes oldal váza: `<head>`, menü, lábléc. A nézet, amelyet az action kiválaszt, a `@RenderBody()` helyére kerül. A `Views/_ViewStart.cshtml` mondja meg, hogy minden nézet ezt a layoutot használja.
>
> A nézet a `ViewData["Title"]`-lel üzen a layoutnak: a nézet beírja, a layout `<title>` eleme kiolvassa.

**Működés:**

1. A `_Layout.cshtml`-ben:
   - `<html lang="hu">`: a képernyőolvasó és a böngésző fordítója ebből tudja a nyelvet;
   - `<title>@ViewData["Title"] – Korong Kézművesház</title>`;
   - a márkanév (`navbar-brand`) szövege: `Korong Kézművesház`;
   - a *Home* felirata `Kezdőlap`, a *Privacy* menüpontból legyen `Foglalkozások` (`asp-controller="Workshops"`, `asp-action="Index"`);
   - a lábléc: `&copy; @DateTime.Today.Year Korong Kézművesház`, mellette az `Adatvédelem` link.
2. A `Views/Home/Index.cshtml`:

   ```cshtml
   @{
       ViewData["Title"] = "Kezdőlap";
   }

   <h1>Korong Kézművesház</h1>
   <p class="lead">Kerámia, textil, fa és papír: tanulj meg valamit a két kezeddel.</p>
   <p>
       <a class="btn btn-primary" asp-controller="Workshops" asp-action="Index">Foglalkozások</a>
   </p>
   ```

3. A `Views/Home/Privacy.cshtml` is legyen magyar: cím és egy mondat arról, mire használjátok a jelentkezők adatait.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` cím | a saját kezdőlap; a böngészőfülön „Kezdőlap – Korong Kézművesház” |
| A gomb és a menüpont | mindkettő a `/workshops` oldalra visz |
| Bármelyik oldal alja | az idei évszám és az *Adatvédelem* link |
| Szűkítsd a böngészőablakot telefon szélességűre | a menü egy gomb mögé kerül |

> **Háttér: ki rakja össze az oldalt?**
>
> A kilencvenes években szinte minden dinamikus oldalt a szerver állított össze. A 2010-es években elterjedtek a böngészőben futó keretrendszerek: a szerver csak adatot ad, az oldalt a JavaScript építi fel. Ma mindkettő él egymás mellett. Az adminisztrációs felületek, űrlapos rendszerek és tartalmi oldalak gyakran szerveroldaliak, mert kevesebb kód kell hozzájuk, és az első válaszban már ott a kész tartalom. A térképek, szerkesztők és csevegők inkább kliensoldaliak. Sok alkalmazás vegyes: a 07. fejezetben a Korong is az lesz.

> **Elmélet: az MVC rokonai**
>
> Más projektekben ezekkel is találkozol:
>
> | Minta | Ki fogadja a felhasználót? | Hol jellemző? |
> |---|---|---|
> | MVC | a controller, egy osztály sok oldalhoz | weboldalak |
> | Razor Pages | maga az oldal, saját kódfájllal | az ASP.NET Core másik oldalas megoldása; kevés, önálló űrlaphoz egyszerűbb |
> | MVVM | a nézet, amely kétirányú kötéssel kapcsolódik a nézetmodellhez | WPF, .NET MAUI |

---

## Mi a hiba?

Előbb gondold végig, mi történik, utána próbáld ki, és javítsd ki.

**A)** A nézet a `Views/Workshop` mappába került. A `/workshops/next` címen:

```text
InvalidOperationException: The view 'Next' was not found. The following
locations were searched:
/Views/Workshops/Next.cshtml
/Views/Shared/Next.cshtml
```

**B)** Az `Index` action vége: `return View(workshops.First());`, a nézet nem változott.

```text
InvalidOperationException: The model item passed into the
ViewDataDictionary is of type 'WorkshopWeb.Models.Workshop', but this
ViewDataDictionary instance requires a model item of type
'System.Collections.Generic.List`1[WorkshopWeb.Models.Workshop]'.
```

**C)** A `Details` action vége: `return View();`. A fordító nem szól, az oldal mégis `NullReferenceException` hibával áll le.

**D)** A `SampleData` listája üres. Melyik oldal működik, és melyik áll le ezzel: `Sequence contains no elements`? Mi a különbség a `First` és a `FirstOrDefault` között?

**E)** Az új controller osztálya: `public class Workshops : Controller`. És ha így szerepel: `private IActionResult Next()`? (Az egyik működik.)

**F)** A nézetben: `<p>Ár: @Model.Price * 2 Ft két főnek</p>`. Mi jelenik meg?

## Gyakorló feladatok

1. **Nyitvatartás.** Új osztály (`OpeningHours`: nap, nyitvatartás), és a `/home/opening` oldalon egy táblázat hét sorral. A mai nap sora legyen kiemelve (`table-warning`).
2. **Oktatók.** `InstructorsController` listával és adatlappal: név, bemutatkozás, mióta tanít. Az oldal kerüljön be a menübe.
3. **Más téma.** A `wwwroot/css/site.css`-ben állíts be saját színt a menü hátterének. Ha kész témát szeretnél, a [Bootswatch](https://bootswatch.com/) oldalról letöltött `bootstrap.min.css`-t tedd a `wwwroot/css` mappába más néven, és a layoutban arra hivatkozz: az eredeti így megmarad.
4. **Saját oldal.** Tervezz egy hasonló alkalmazást más témában (sportklub, könyvesbolt, állatmenhely): egy modell, lista, adatlap, magyar layout. A következő fejezetek után mindig bővítsd azt is.

> **Vizsgaszemmel.** A programtanterv backend témaköre a szerveroldali rendereléssel, a kontrollerekkel és az URL-paraméterekkel kezdődik. A kérés útját mondd el saját szavaiddal: cím, útvonal, controller, action, modell, nézet, HTML.

---

# 02 – Útvonalak, paraméterek, nézetmodell

| | |
|---|---|
| **Témakör** | az action visszatérési értékei; paraméter az útvonalból és a query stringből, elhagyható paraméter; attribútumos útvonal, megszorítás; `ViewData`, `ViewBag`, modell; nézetmodell; részleges nézet |
| **Előfeltétel** | 01. fejezet |
| **Emlékeztető** | Bootstrap: [Cards](https://getbootstrap.com/docs/5.3/components/card/), [Grid](https://getbootstrap.com/docs/5.3/layout/grid/) |
| **Becsült idő** | 1 hét (kb. 4 óra) |
| **Mintakód** | [`samples/CH02`](samples/CH02): a fejezet végi állapot; innen indulsz: [`CH01`](samples/CH01) |

Az első fejezetben minden címhez egy action, minden actionhöz egy nézet és egy modell tartozott. Most ezeket lazítod: egy action többféle választ is adhat, egy oldal több paramétert is fogadhat, egy nézetet több action is használhat, és egy nézet többféle adatot is megjeleníthet.

**Olvasnivaló a fejezethez:** [Routing to controller actions](https://learn.microsoft.com/aspnet/core/mvc/controllers/routing?view=aspnetcore-10.0) és [Views in ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/views/overview?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 2.1 Mit adhat vissza egy action?

**Cél:** egy próbacontrolleren nézd meg, milyen válasz lesz a különböző visszatérési értékekből.

> **Új elem: az action eredményei**
>
> A `Controller` osztály metódusai készítik el a választ. Mindegyik belefér az `IActionResult` visszatérési típusba.
>
> | Metódus | Státuszkód | Mire jó? |
> |---|---|---|
> | `View(model)` | 200 | HTML a nézetből |
> | `Content("…")` | 200 | sima szöveg |
> | `Json(adat)` | 200 | JSON a böngészőben futó JavaScriptnek (07. fejezet) |
> | `File(bájtok, típus, név)` | 200 | letöltés |
> | `RedirectToAction("Index")` | 302 | átirányítás: a böngésző új kérést küld a kapott címre |
> | `NotFound()` | 404 | nincs ilyen elem |
> | `BadRequest()` | 400 | hibás kérés |

**Működés:**

1. Új controller: `ResultsController`. A nyíl (`=>`) itt a `{ return …; }` rövid alakja.

   ```csharp
   public class ResultsController : Controller
   {
       public IActionResult Text() => Content("Szia, világ!");

       public IActionResult Data() => Json(SampleData.Workshops.First());

       public IActionResult Missing() => NotFound();

       public IActionResult Go() => RedirectToAction("Index", "Workshops");

       public IActionResult Calendar() => File(
           "BEGIN:VCALENDAR"u8.ToArray(), "text/calendar", "korong.ics");
   }
   ```

   Az `u8` végződés a szövegből UTF-8 bájtokat készít, mert a `File` bájttömböt vár.
2. Nyisd meg a böngésző fejlesztői eszközeit (F12), a *Network* lapot, és kérd le sorban az öt címet.
3. A `WorkshopsController` `Next` actionje ne saját nézetet adjon, hanem irányítson át a következő foglalkozás adatlapjára. A `Next.cshtml` törölhető.

   ```csharp
   return RedirectToAction(nameof(Details), new { id = workshop.Id });
   ```

   A `nameof(Details)` ugyanaz, mint a `"Details"` szöveg, de ha átnevezed a metódust, a fordító szól.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/results/text` | a szöveg, HTML nélkül; `Content-Type: text/plain; charset=utf-8` |
| `/results/data` | az első foglalkozás JSON-ként; a nevek kisbetűvel kezdődnek (`startsAt`) |
| `/results/missing` | 404 |
| `/results/go` | két kérés a *Network* lapon: `302`, `Location: /workshops`, majd a `/workshops` 200-zal |
| `/results/calendar` | letöltődik a `korong.ics` |
| `/workshops/next` | `302`, és a böngésző címsorában `/workshops/details/1` |

**Továbbfejlesztési lehetőségek:**

- A naptárfájlba kerüljön bele egy foglalkozás kezdése és vége, hogy a telefon naptára megnyissa. Keress rá az *iCalendar VEVENT* formátumra.

---

## 2.2 Paraméterek a query stringből

**Cél:** a lista szűrhető a címből: `/workshops?maxPrice=7000&beginners=true`.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/workshops` | minden foglalkozás |
| `/workshops?maxPrice=7000` | a legfeljebb 7000 Ft-osak |
| `/workshops?beginners=true` | a kezdőknek ajánlottak |

> **Új elem: honnan jön a paraméter értéke?**
>
> Az ASP.NET Core minden action-paraméterhez név szerint keres értéket: először az űrlap mezői között, aztán az útvonalban, végül a kérdőjel utáni részben, a **query stringben**. A talált szöveget a paraméter típusára alakítja. Ezt **modellkötésnek** (model binding) hívjuk.
>
> Ha nem talál értéket, vagy nem alakítható át, az action akkor is lefut:
>
> | Paraméter | Ha nincs érték |
> |---|---|
> | `int id` | 0 |
> | `int? maxPrice` | `null` |
> | `bool beginners = false` | a megadott alapérték |
> | `string? search` | `null` |
>
> Ha egy érték elhagyható, `int?` legyen a típus: a 0 érvényes szám is lehet, a `null` viszont egyértelműen azt jelenti, hogy nem adtak meg semmit.

**Működés:**

1. Az `Index` action:

   ```csharp
   // GET: /workshops?maxPrice=7000&beginners=true
   public IActionResult Index(int? maxPrice, bool beginners = false)
   {
       IEnumerable<Workshop> workshops = SampleData.Workshops;
       if (maxPrice is not null)
       {
           workshops = workshops.Where(w => w.Price <= maxPrice);
       }
       if (beginners)
       {
           workshops = workshops.Where(w => w.IsForBeginners);
       }
       return View(workshops.OrderBy(w => w.StartsAt).ToList());
   }
   ```

2. A lista fölé linkek. Az `asp-route-` utáni név a paraméter neve; ha nincs az útvonal mintájában, a query stringbe kerül:

   ```cshtml
   <p>
       <a asp-action="Index">Mind</a> ·
       <a asp-action="Index" asp-route-beginners="true">Kezdőknek</a> ·
       <a asp-action="Index" asp-route-maxPrice="7000">Legfeljebb 7 000 Ft</a>
   </p>
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Legfeljebb 7 000 Ft* | a cím `/workshops?maxPrice=7000`; 2 foglalkozás: Nemezelés gyerekeknek, Bögre festése |
| *Kezdőknek* | 4 foglalkozás |
| A `/workshops?maxPrice=9500` cím | 5 foglalkozás: a pontosan 9500 Ft-osak is benne vannak |
| A `/workshops?maxPrice=olcso` cím | mind a 6: az `olcso` nem szám, ezért a `maxPrice` értéke `null` |
| A `/workshops?maxprice=7000&BEGINNERS=true` cím | 2 foglalkozás: a paraméternévben sem számít a kis- és nagybetű |

**Továbbfejlesztési lehetőségek:**

- `sort` paraméter: `price` esetén ár szerint, egyébként kezdés szerint rendezzen.

---

## 2.3 Saját útvonal

**Cél:** a `/workshops/calendar/2027/1` cím egy hónap foglalkozásait mutatja.

> **Új elem: attribútumos útvonal és megszorítás**
>
> Ha egy cím nem illik a közös mintába, az action fölé írhatod a saját útvonalát:
>
> ```csharp
> [Route("workshops/calendar/{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
> ```
>
> A kapcsos zárójelben a paraméter neve áll, utána kettősponttal a **megszorítás** (constraint): az `int` csak egész számot enged, a `range(1,12)` csak az 1 és 12 közöttit. Ha a cím nem felel meg, az útvonal nem illeszkedik, és a válasz 404; az actionnek már nem kell ellenőriznie.
>
> Amelyik action saját útvonalat kap, azt a közös minta már nem éri el: a `/workshops/calendar` cím 404.

> **Új elem: `ViewData` és `ViewBag`**
>
> A nézet egy modellt kap. Ami ezen felül kell neki, például egy cím, az a `ViewData` szótárba kerülhet: `ViewData["Heading"] = "…"`. A `ViewBag.Heading` ugyanezt a tárolót éri el, más írásmóddal.
>
> Mindkettőnek ugyanaz a hátránya: a fordító nem ellenőrzi. Ha a nézetben elírod a nevet (`ViewBag.Headnig`), nincs hibaüzenet, csak üres hely az oldalon. Az elírt `@Model.Titel` viszont le sem fordul. Ezért a lényeges adat mindig a modellbe kerüljön, a `ViewData` csak apróságokra való.

**Működés:**

1. Új action a `WorkshopsController`-ben. Nem kell hozzá új nézet: a `View` első paramétere megmondhatja, melyik nézetet használja.

   ```csharp
   // GET: /workshops/calendar/2027/1
   [Route("workshops/calendar/{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
   public IActionResult Calendar(int year, int month)
   {
       List<Workshop> workshops = SampleData.Workshops
           .Where(w => w.StartsAt.Year == year && w.StartsAt.Month == month)
           .OrderBy(w => w.StartsAt)
           .ToList();
       DateTime firstDay = new(year, month, 1);
       ViewData["Heading"] = $"Foglalkozások: {firstDay:yyyy. MMMM}";
       return View("Index", workshops);
   }
   ```

2. Az `Index` actionbe is kell egy `ViewData["Heading"] = "Foglalkozások";` sor, mert a két action közös nézetet használ. Az `Index.cshtml` eleje:

   ```cshtml
   @model List<Workshop>
   @{
       ViewData["Title"] = ViewData["Heading"];
   }

   <h1>@ViewData["Heading"]</h1>
   ```

3. A szűrőlinkek mellé:

   ```cshtml
   <a asp-action="Calendar" asp-route-year="@DateTime.Today.Year"
      asp-route-month="@DateTime.Today.Month">Ebben a hónapban</a>
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Ebben a hónapban* | a cím `/workshops/calendar/«év»/«hónap»`, például `/workshops/calendar/2026/12`; az oldal címe „Foglalkozások: 2026. december”; csak a hónap foglalkozásai |
| Írd át a hónapot a következőre | a következő hónap foglalkozásai, kiírt magyar hónapnévvel |
| `/workshops/calendar/2027/13` | 404: a hónap nincs 1 és 12 között |
| `/workshops/calendar/0/1` | 404. Az év tartománya nélkül kivétel lenne: a `DateTime` nem ismeri a 0. évet |
| `/workshops/calendar/2027/jan` | 404: nem szám |
| `/workshops/calendar` | 404: az útvonal két értéket vár |

**Továbbfejlesztési lehetőségek:**

- Az oldal tetején *Előző hónap* és *Következő hónap* link. Számolj `firstDay.AddMonths(1)`-gyel, így december után is jó lesz az évszám.

---

## 2.4 Nézetmodell

**Cél:** a kezdőlap egyszerre mutatja a következő foglalkozást, a foglalkozások számát, a legalacsonyabb árat és három kezdőknek ajánlott foglalkozást.

> **Új elem: nézetmodell (view model)**
>
> Egy nézetnek egy modellje van. Ha az oldalnak többféle adat kell, készíts neki egy saját osztályt, amely pontosan azt tartalmazza, amit megjelenít. Ez a **nézetmodell**.
>
> Miben más, mint a `Workshop`? A `Workshop` egy valódi dolgot ír le, és később az adatbázis egy táblája lesz. A nézetmodell egy oldalhoz tartozik: ha az oldal változik, vele változik. A `ViewModels` mappába kerülnek, a nevük `ViewModel`-re végződik.

**Működés:**

1. Új mappa: `ViewModels`, benne:

   ```csharp
   using WorkshopWeb.Models;

   namespace WorkshopWeb.ViewModels;

   public class HomeViewModel
   {
       public Workshop? NextWorkshop { get; set; }
       public int WorkshopCount { get; set; }
       public int CheapestPrice { get; set; }
       public List<Workshop> ForBeginners { get; set; } = [];
   }
   ```

2. A `_ViewImports.cshtml`-be: `@using WorkshopWeb.ViewModels`. Így egyik nézetben sem kell kiírni a névteret.
3. A `HomeController` `Index` actionje:

   ```csharp
   public IActionResult Index()
   {
       List<Workshop> workshops = SampleData.Workshops
           .OrderBy(w => w.StartsAt)
           .ToList();
       HomeViewModel model = new()
       {
           NextWorkshop = workshops.FirstOrDefault(),
           WorkshopCount = workshops.Count,
           CheapestPrice = workshops.Min(w => w.Price),
           ForBeginners = workshops
               .Where(w => w.IsForBeginners)
               .Take(3)
               .ToList()
       };
       return View(model);
   }
   ```

4. A kezdőlap nézetének első sora `@model HomeViewModel`, a bevezető alá pedig:

   ```cshtml
   <p>
       Most @Model.WorkshopCount foglalkozás közül választhatsz, már
       @Model.CheapestPrice.ToString("N0") Ft-tól.
   </p>
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` cím | „Most 6 foglalkozás közül választhatsz, már 4 500 Ft-tól.” |
| A Nemezelés ára a `SampleData`-ban 5500, újraindítás | „már 5 500 Ft-tól” (utána írd vissza) |

> **Elmélet: melyik modell?**
>
> A „modell” szó háromfélét is jelenthet, és a leírások ritkán mondják meg, melyiket:
>
> | Jelentés | Példa | Hol? |
> |---|---|---|
> | az üzleti adat és szabályai | `Workshop`, később a szolgáltatások is | 3., 8. fejezet |
> | amit a nézet megkap (`@model`) | `HomeViewModel` | 2.4 |
> | amit az űrlap küld | `WorkshopFormViewModel` | 4.1 |

> **Elmélet: miért ne legyen elég egyetlen osztály?**
>
> Ugyanaz a foglalkozás a II. rész végére négy alakban is létezik, és elsőre ismétlésnek tűnik:
>
> | Alak | Mihez igazodik? | Mitől változik? |
> |---|---|---|
> | entitás (`Workshop`, 3.) | az adatbázis táblájához | új oszlop |
> | nézetmodell (2.4) | egy oldalhoz | új doboz az oldalon |
> | űrlapmodell (4.1) | egy űrlaphoz | új mező, új ellenőrzés |
> | DTO (II. rész, 14.1) | egy API szerződéséhez | csak ha a kliensekkel megbeszélted |
>
> Az ismétlés ára néhány sor másolás. Az egyetlen közös osztály ára az, hogy bármelyik változás mind a négy helyet érinti: egy belső oszlopból nyilvános adat lesz, vagy az űrlapon át átírhatóvá válik, amit soha nem akartál. A **vékony controller** dolga éppen az, hogy ezek között fordítson.

---

## 2.5 Részleges nézet

**Cél:** egy foglalkozás kártyája egyszer legyen megírva, és a kezdőlapon négyszer jelenjen meg.

> **Új elem: részleges nézet (partial view)**
>
> Olyan nézet, amely az oldalnak csak egy darabja: nincs layoutja, és másik nézetből hívod. A neve megállapodás szerint aláhúzással kezdődik. Amit több controller nézetei használnak, az a `Views/Shared` mappába kerül.
>
> ```cshtml
> <partial name="_WorkshopCard" model="Model.NextWorkshop" />
> ```
>
> A `model` attribútum a részleges nézet modellje, `@` jel nélkül.

**Működés:**

1. `Views/Shared/_WorkshopCard.cshtml`:

   ```cshtml
   @model Workshop

   <div class="card h-100">
       <div class="card-body">
           <h3 class="card-title h5">
               <a asp-controller="Workshops" asp-action="Details" asp-route-id="@Model.Id">@Model.Title</a>
           </h3>
           <p class="card-text">@Model.Description</p>
       </div>
       <div class="card-footer text-muted">
           @Model.StartsAt.ToString("yyyy. MM. dd. HH:mm") · @Model.Price.ToString("N0") Ft
       </div>
   </div>
   ```

   Itt az `asp-controller` is kell: a kártya a `HomeController` oldalán is megjelenik, és nélküle a link a `/home/details/1` címre mutatna.
2. A kezdőlap alja:

   ```cshtml
   @if (Model.NextWorkshop is not null)
   {
       <h2 class="h4">A következő</h2>
       <partial name="_WorkshopCard" model="Model.NextWorkshop" />
   }

   <h2 class="h4 mt-4">Kezdőknek ajánljuk</h2>
   <div class="row g-3">
       @foreach (Workshop workshop in Model.ForBeginners)
       {
           <div class="col-md-4">
               <partial name="_WorkshopCard" model="workshop" />
           </div>
       }
   </div>
   ```

**Képernyőkép:** a kezdőlap.

<p class="figure"><img class="shot" src="img/web_home.png" alt="Kezdőlap: a következő foglalkozás kártyája, alatta három kezdőknek ajánlott kártya" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` cím | „A következő” alatt a Korongozás kezdőknek; „Kezdőknek ajánljuk” alatt három kártya egy sorban |
| Bármelyik kártya címe | a foglalkozás adatlapja |
| A `_WorkshopCard` láblécében az ár elé írd: `Ár:` | mind a négy kártyán megváltozik |
| Szűk ablak | a kártyák egymás alá kerülnek |

**Továbbfejlesztési lehetőségek:**

- A `/workshops` oldal is kártyákkal jelenítse meg a foglalkozásokat, táblázat helyett.

---

## Mi a hiba?

**A)** A controllerben `ViewBag.Heading = "Kedvenceink";`, a nézetben `<h1>@ViewBag.Headnig</h1>`. Mi látszik az oldalon, és mit ír a fordító?

**B)** Az action paraméterének neve `workshopId`, a link: `asp-route-id="@workshop.Id"`. Mi történik kattintáskor? Két javítás is van.

**C)** A `HomeViewModel` összeállításakor üres a lista. Melyik sor áll le hibával, és melyik nem? (`FirstOrDefault`, `Count`, `Min`, `Take`)

**D)** A `Calendar` útvonalában `{month:int}` áll, a `range` nélkül. Mit ad a `/workshops/calendar/2027/13` cím?

**E)** A `_WorkshopCard` nézet a `Views/Workshops` mappában van. A `/workshops` oldalon működik, a kezdőlapon nem. Miért?

**F)** Az egyik foglalkozás leírása: `<b>Akció!</b> Csak ma`. Félkövér lesz az oldalon? Próbáld ki a `@Html.Raw(Model.Description)` változatot is, és gondold végig, miért veszélyes, ha a leírást egy idegen is szerkesztheti.

## Gyakorló feladatok

1. **Nap szerint.** `/workshops/day/2027-01-07`: az adott nap foglalkozásai. A paraméter típusa `DateOnly`, a megszorítás `datetime`.
2. **Hosszú és rövid.** A `/workshops` oldal fogadjon `maxHours` paramétert is (`decimal?`). Mit kell írni a címbe a két és fél órához, és miért?
3. **Oktató oldala.** Az 1. fejezet 2. gyakorló feladatában készült oktató adatlapja mutassa az általa tartott foglalkozásokat is. Készíts hozzá nézetmodellt.
4. **Lábléc.** A lábléc kerüljön a `_Footer.cshtml` részleges nézetbe, a menü a `_Navbar.cshtml`-be. A `_Layout.cshtml` ettől rövid és áttekinthető lesz.

> **Vizsgaszemmel.** Tudd elmondani, miért nem adjuk át egyszerűen az adatbázis-osztályt a nézetnek. Röviden: a nézetmodell pontosan annyit tartalmaz, amennyi az oldalhoz kell, az oldal változása nem érinti az adatbázist, és űrlapnál a felhasználó nem írhat át olyan mezőt, amelyet nem szántál neki (04. fejezet).

---

# 03 – Adatbázis kódból: EF Core

| | |
|---|---|
| **Témakör** | az Entity Framework Core szerepe; entitás, `DbContext`, kapcsolati szöveg; code-first és migráció; kezdőadatok; aszinkron lekérdezés; `IQueryable`; idegen kulcs, navigáció, `Include`; migráció javítása meglévő adatokhoz; összesítés nézetmodellbe |
| **Előfeltétel** | 01–02. fejezet; SQL: tábla, elsődleges és idegen kulcs, `JOIN`; LINQ |
| **Emlékeztető** | a dependency injection és az `async`/`await` részletesebben: [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026), 2. és 3. fejezet |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH03`](samples/CH03): a fejezet végi állapot; innen indulsz: [`CH02`](samples/CH02) |

Eddig a foglalkozások egy C#-listában voltak: újraindításkor minden visszaállt, új foglalkozást pedig csak a kód átírásával lehetett felvenni. Most adatbázisba kerülnek. A táblákat nem kézzel hozod létre, hanem a C#-osztályokból: ezt hívják **code-first** megközelítésnek.

**Olvasnivaló a fejezethez:** [Migrations overview](https://learn.microsoft.com/ef/core/managing-schemas/migrations/) és [Loading related data](https://learn.microsoft.com/ef/core/querying/related-data/) (Microsoft Learn, angolul).

---

## 3.1 Az első migráció

**Cél:** a `Workshop` osztályból tábla lesz egy új adatbázisban.

> **Új elem: Entity Framework Core**
>
> Az **EF Core** a C#-osztályok és a táblák között fordít (ORM, object-relational mapper):
>
> - egy **entitás** (`Workshop`) egy tábla egy sora;
> - a `DbSet<Workshop> Workshops` maga a tábla;
> - a **context** (`DbContext`) a kapcsolat az adatbázissal: rajta keresztül kérdezel le és mentesz.
>
> A LINQ-lekérdezéseidből az EF Core SQL-t készít, a kapott sorokból pedig objektumokat.

> **Új elem: migráció**
>
> A **migráció** egy C#-fájl, amely leírja, mit kell változtatni az adatbázison, hogy megfeleljen az osztályaidnak. Két parancs kell hozzá a *Package Manager Console*-ban (*Tools → NuGet Package Manager*), a másik kettő visszalépéshez való:
>
> | Parancs | Mit csinál? |
> |---|---|
> | `Add-Migration InitialCreate` | összeveti az osztályokat az előző állapottal, és a `Migrations` mappába írja a különbséget; az adatbázishoz nem nyúl |
> | `Update-Database` | lefuttatja a még nem alkalmazott migrációkat; ha nincs adatbázis, létrehozza |
> | `Remove-Migration` | törli az utolsó, még nem alkalmazott migrációt |
> | `Drop-Database` | törli az egész adatbázist |
>
> Az adatbázis egy külön táblában (`__EFMigrationsHistory`) tartja nyilván, melyik migráció futott már le.

**Működés:**

1. Jobb kattintás a projekten, *Manage NuGet Packages…*, és telepíts két csomagot: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`. Mindkettőnél a verziólista legfelső, `10.0.` kezdetű elemét válaszd, ne a 11-est: a csomag főverziója egyezzen a .NET verziójával.
2. A `Workshop` osztály kapjon korlátokat. Nélkülük a szövegek `nvarchar(max)`, a `decimal` pedig `decimal(18,2)` típusú oszlop lenne. A `[Precision(3, 1)]` összesen 3 számjegyet jelent, ebből 1 a tizedesvessző után: legfeljebb 99,9.

   ```csharp
   using System.ComponentModel.DataAnnotations;
   using Microsoft.EntityFrameworkCore;

   namespace WorkshopWeb.Models;

   public class Workshop
   {
       public int Id { get; set; }

       [MaxLength(100)]
       public string Title { get; set; } = "";

       [MaxLength(1000)]
       public string Description { get; set; } = "";

       public DateTime StartsAt { get; set; }

       [Precision(3, 1)]
       public decimal DurationHours { get; set; }

       public int Capacity { get; set; }
       public int Price { get; set; }
       public bool IsForBeginners { get; set; }
   }
   ```

   Az `Id` nevű `int` tulajdonságból magától lesz elsődleges kulcs, az értékét az adatbázis adja.
3. A context a `Data` mappába kerül:

   ```csharp
   using Microsoft.EntityFrameworkCore;
   using WorkshopWeb.Models;

   namespace WorkshopWeb.Data;

   public class ApplicationDbContext(
       DbContextOptions<ApplicationDbContext> options) : DbContext(options)
   {
       public DbSet<Workshop> Workshops { get; set; }
   }
   ```

4. Az `appsettings.json` elejére a kapcsolati szöveg (connection string). Az adatbázis még nem létezik, a neve `WorkshopWeb` lesz:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=WorkshopWeb;Trusted_Connection=True"
   },
   ```

5. A `Program.cs`-ben add a contextet a szolgáltatásokhoz, az `AddRouting` sora után:

   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options => options
       .UseSqlServer(
           builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

6. Add ki az `Add-Migration InitialCreate` parancsot. Nézd meg a létrejött fájlt: az `Up` metódus végrehajtja a változást, a `Down` visszavonja.
7. `Update-Database`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A migrációs fájl `Up` metódusa | `CreateTable`, benne `Title`: `nvarchar(100)`, `DurationHours`: `decimal(3,1)`, `Id`: `SqlServer:Identity` |
| `Update-Database` | az utolsó sor: `Done.` |
| *View → SQL Server Object Explorer*, a LocalDB adatbázisai | megjelent a `WorkshopWeb`, benne a `Workshops` és a `__EFMigrationsHistory` tábla |
| A `/workshops` oldal | a régi hat foglalkozás: a controller még a listából dolgozik |

> **Jó tudni:** ha egy tulajdonság típusát vagy hosszát megváltoztatod, új migráció kell. Ha még csak kísérletezel, és az utolsó migráció nem futott le, a `Remove-Migration` után készíts újat. A migrációs fájlok a projekt részei: kerüljenek be a Git-repóba.

---

## 3.2 Kezdőadatok

**Cél:** a frissen létrehozott adatbázisban legyen 14 foglalkozás.

> **Új elem: `UseSeeding`**
>
> A `UseSeeding`-nek átadott metódus minden `Update-Database` végén lefut. Ezért először meg kell néznie, van-e már adat, különben minden alkalommal újra beszúrná ugyanazt.
>
> ```csharp
> if (context.Workshops.Any())
> {
>     return;
> }
> context.Workshops.AddRange(…);
> context.SaveChanges();
> ```
>
> Az `AddRange` csak a contextbe teszi az objektumokat, a `SaveChanges` küldi el az `INSERT` utasításokat. Az `Id`-t nem adod meg: az adatbázis osztja ki.

**Működés:**

1. Hozd létre a `Data/SeedData.cs` fájlt, és másold bele a jegyzet `data` mappájából a [`seed-data-1.cs`](data/seed-data-1.cs) tartalmát. Nézd át: a dátumok a mai naphoz képest értendők, és az utolsó foglalkozás (Üvegfestés) szándékosan 14 nappal ezelőtti.
2. A `Program.cs`-ben a regisztráció kiegészül:

   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options => options
       .UseSqlServer(
           builder.Configuration.GetConnectionString("DefaultConnection"))
       .UseSeeding((context, _) =>
           SeedData.Fill((ApplicationDbContext)context)));
   ```

3. `Update-Database`. Új migráció nincs, a kezdőadatok mégis bekerülnek.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *SQL Server Object Explorer*, a `Workshops` táblán jobb kattintás, *View Data* | 14 sor, `Id`: 1–14 |
| Még egy `Update-Database` | továbbra is 14 sor |

> **Jó tudni:** a `UseSeeding`-nek van aszinkron párja, a `UseAsyncSeeding`. Az `Update-Database` a szinkron változatot hívja, ezért itt elég az. Ha egyszer a programból indítod a migrációt `MigrateAsync`-kal, az aszinkront is meg kell adnod, különben a kezdőadatok kimaradnak.

> **Figyeld meg:** a dátumok a feltöltés napján eldőlnek, és az adatbázisban már nem változnak. Két hét múlva minden foglalkozás a múltban lesz. Ilyenkor `Drop-Database`, `Update-Database`, és friss adataid vannak.

---

## 3.3 A controller az adatbázisból olvas

**Cél:** minden oldal az adatbázisból dolgozik, a múltbeli foglalkozások nem jelennek meg a listában.

> **Új elem: a context a controllerben**
>
> A controller nem hozza létre a contextet, hanem kéri: felveszi a konstruktora paraméterei közé, és a keretrendszer adja át. Ez a **dependency injection** (függőségek átadása). Azért kap contextet, mert a `Program.cs`-ben az `AddDbContext` regisztrálta. Minden kérés saját contextet kap, amely a kérés végén lezárul.
>
> ```csharp
> public class WorkshopsController(ApplicationDbContext context) : Controller
> ```

> **Új elem: aszinkron lekérdezés**
>
> Az adatbázisra várni kell. Az `await` addig felszabadítja a szálat, hogy a szerver közben más kéréseket szolgálhasson ki. A metódus ettől `async Task<IActionResult>`, az EF Core hívásai pedig `Async` végűek: `ToListAsync`, `FirstOrDefaultAsync`, `CountAsync`, `MinAsync`. Mindegyikhez kell a `using Microsoft.EntityFrameworkCore;`.

> **Új elem: `IQueryable`**
>
> Az `IQueryable<Workshop>` még nem adat, hanem egy lekérdezés leírása. A `Where` és az `OrderBy` csak bővíti; az SQL akkor készül el és fut le, amikor `ToListAsync`-ot vagy hasonlót hívsz. Így a feltételek darabonként összerakhatók, és mind a `WHERE` részbe kerül: csak a szükséges sorok jönnek át.

**Működés:**

1. A `WorkshopsController` fejléce a dobozban lévő sor lesz, az `Index` pedig:

   ```csharp
   // GET: /workshops?maxPrice=7000&beginners=true
   public async Task<IActionResult> Index(int? maxPrice, bool beginners = false)
   {
       IQueryable<Workshop> query = context.Workshops
           .Where(w => w.StartsAt >= DateTime.Now);
       if (maxPrice is not null)
       {
           query = query.Where(w => w.Price <= maxPrice);
       }
       if (beginners)
       {
           query = query.Where(w => w.IsForBeginners);
       }
       List<Workshop> workshops = await query
           .OrderBy(w => w.StartsAt)
           .ToListAsync();
       ViewData["Heading"] = "Foglalkozások";
       return View(workshops);
   }
   ```

2. A `Details`-ben `await context.Workshops.FirstOrDefaultAsync(w => w.Id == id)`. Itt ne szűrj a dátumra: egy régi foglalkozás linkje is működjön.
3. A `Next` a legközelebbi jövőbeli foglalkozásra irányít át. Ha nincs ilyen, a listára.
4. A `Calendar`-ban a hónapot dátumhatárokkal szűrd: `w.StartsAt >= firstDay && w.StartsAt < firstDay.AddMonths(1)`. A múltbeliek itt látszanak, a naptár az egész hónapot mutatja.
5. A `HomeController` is megkapja a contextet. A közös részt egyszer írod le, és négyszer használod:

   ```csharp
   public async Task<IActionResult> Index()
   {
       IQueryable<Workshop> upcoming = context.Workshops
           .Where(w => w.StartsAt >= DateTime.Now)
           .OrderBy(w => w.StartsAt);
       HomeViewModel model = new()
       {
           NextWorkshop = await upcoming.FirstOrDefaultAsync(),
           WorkshopCount = await upcoming.CountAsync(),
           CheapestPrice = await upcoming.MinAsync(w => (int?)w.Price),
           ForBeginners = await upcoming
               .Where(w => w.IsForBeginners)
               .Take(3)
               .ToListAsync()
       };
       return View(model);
   }
   ```

   A `HomeViewModel`-ben a `CheapestPrice` típusa `int?` lesz: üres táblánál nincs legkisebb érték, és a `MinAsync` egy sima `int`-tel kivételt dobna.
6. A kezdőlapon kezeld azt az esetet is, amikor nincs egyetlen közelgő foglalkozás sem:

   ```cshtml
   @if (Model.NextWorkshop is null)
   {
       <p>Most nincs meghirdetett foglalkozás. Nézz vissza később!</p>
   }
   else
   {
       <p>
           Most @Model.WorkshopCount foglalkozás közül választhatsz, már
           @Model.CheapestPrice?.ToString("N0") Ft-tól.
       </p>
       @* a „következő” kártya, mint eddig *@
   }
   ```

7. A `SampleData` osztályra és a 2.1-ben készült próbacontrollerre már nincs szükség, töröld őket.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/` cím | „Most 13 foglalkozás közül választhatsz, már 2 500 Ft-tól.” |
| A `/workshops` cím | 13 foglalkozás; az első a Korongozás kezdőknek, az utolsó az Ékszerdoboz; az Üvegfestés nincs köztük |
| `/workshops?maxPrice=7000` | 6 foglalkozás |
| `/workshops?maxPrice=7000&beginners=true` | 5 foglalkozás |
| `/workshops/details/14` | az Üvegfestés adatlapja, múltbeli dátummal |
| Írj át egy címet az adatbázisban (*View Data*), és frissítsd az oldalt | az új cím látszik, újraindítás nélkül |

> **Figyeld meg a konzolablakban** a lefutó SQL-t. A `maxPrice=7000` kérésnél:
>
> ```sql
> SELECT [w].[Id], …, [w].[Title]
> FROM [Workshops] AS [w]
> WHERE [w].[StartsAt] >= GETDATE() AND [w].[Price] <= @maxPrice
> ORDER BY [w].[StartsAt]
> ```
>
> A C#-feltételekből `WHERE` lett, a `DateTime.Now`-ból `GETDATE()`, a 7000 pedig paraméterként megy át, ezért SQL-injekcióra sincs mód. Szokj rá, hogy új lekérdezés után megnézed az SQL-t.

---

## 3.4 Új tábla meglévő adatok mellé

**Cél:** minden foglalkozásnak legyen kategóriája, és a listában ez is látszódjon.

> **Új elem: kapcsolat két entitás között**
>
> Egy kategóriához sok foglalkozás tartozik. A C#-ban:
>
> ```csharp
> public class Category
> {
>     public int Id { get; set; }
>
>     [MaxLength(50)]
>     public string Name { get; set; } = "";
>
>     public List<Workshop> Workshops { get; set; } = [];
> }
> ```
>
> A `Workshop` két új tagot kap:
>
> ```csharp
> public int CategoryId { get; set; }
> public Category Category { get; set; } = null!;
> ```
>
> A `CategoryId` az idegen kulcs oszlopa. A `Category` és a `Workshops` **navigáció**: nem oszlop, hanem út a másik objektumhoz. A `= null!` a fordítónak szól: az értéket az EF Core adja majd, ne figyelmeztessen miatta.

> **Új elem: `HasData` és `OnDelete`**
>
> A kategóriák ritkán változó törzsadatok. Az ilyeneket az `OnModelCreating` metódusban is megadhatod; ezek a **migrációba** kerülnek, ezért az azonosítójukat te írod be. Ugyanitt mondható meg, mi történjen törléskor:
>
> ```csharp
> protected override void OnModelCreating(ModelBuilder modelBuilder)
> {
>     modelBuilder.Entity<Category>().HasData(
>         new Category { Id = 1, Name = "Kerámia" },
>         new Category { Id = 2, Name = "Textil" },
>         new Category { Id = 3, Name = "Fa" },
>         new Category { Id = 4, Name = "Papír" },
>         new Category { Id = 5, Name = "Üveg" });
>
>     // Amíg van foglalkozás a kategóriában, a kategória nem törölhető.
>     modelBuilder.Entity<Workshop>()
>         .HasOne(w => w.Category)
>         .WithMany(c => c.Workshops)
>         .OnDelete(DeleteBehavior.Restrict);
> }
> ```
>
> Az utolsó utasítás nélkül az alapértelmezés a `Cascade` lenne: a kategóriával együtt minden foglalkozása is törlődne.

**Működés:**

1. Készítsd el a `Category` osztályt, bővítsd a `Workshop`-ot, és a contextbe vedd fel: `public DbSet<Category> Categories { get; set; }`, valamint az `OnModelCreating` metódust.
2. `Add-Migration AddCategory`, majd `Update-Database`. Hibát kapsz:

   ```text
   The ALTER TABLE statement conflicted with the FOREIGN KEY constraint
   "FK_Workshops_Categories_CategoryId". The conflict occurred in database
   "WorkshopWeb", table "dbo.Categories", column 'Id'.
   ```

3. Mi történt? A migráció elején ez áll:

   ```csharp
   migrationBuilder.AddColumn<int>(
       name: "CategoryId",
       table: "Workshops",
       type: "int",
       nullable: false,
       defaultValue: 0);
   ```

   A 14 meglévő sor 0-s kategóriát kapna, ilyen kategória viszont nincs, ezért az idegen kulcs nem jöhet létre. Az EF Core az egész migrációt visszavonta: az adatbázis olyan, mint előtte.
4. Írd át a `defaultValue` értékét 1-re, és add ki újra az `Update-Database` parancsot. Most minden foglalkozás a Kerámia kategóriába került. Egy éles rendszerben innen a szerkesztőfelületen lehetne besorolni őket.
5. Fejlesztés közben egyszerűbb az út: másold a `SeedData.cs` fájlba a [`seed-data-2.cs`](data/seed-data-2.cs) tartalmát (ebben már kategória is van), majd `Drop-Database` és `Update-Database`.
6. A lista `Index` lekérdezésébe és a másik két oldaléba is kerüljön be az `Include`, a nézetekbe pedig a kategória neve:

   ```csharp
   IQueryable<Workshop> query = context.Workshops
       .Include(w => w.Category)
       .Where(w => w.StartsAt >= DateTime.Now);
   ```

   ```cshtml
   <td>@workshop.Category.Name</td>
   ```

> **Új elem: `Include`**
>
> Az EF Core csak azt tölti be, amit kérsz: `Include` nélkül a `Category` navigáció `null`. Az `Include(w => w.Category)` hatására az SQL-be `INNER JOIN` kerül, és a foglalkozásokkal együtt a kategóriájuk is megérkezik. A név szándékosan erről szól: „vedd hozzá a kapcsolódó adatot is”.

**Képernyőkép:** a lista az adatbázisból, kategóriákkal.

<p class="figure"><img class="shot" src="img/web_list_db.png" alt="Foglalkozások táblázat 13 sorral, kategória oszloppal" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `Update-Database` a javítás előtt | a fenti hiba; a `Categories` tábla nem jött létre |
| Javítás után, a 4. lépés végén a `Workshops` tábla | mind a 14 sorban `CategoryId = 1` |
| Az 5. lépés után a `/workshops` oldal | Bögre festése: Kerámia, Szövés kereten: Textil, Fakanál faragása: Fa, Könyvkötés: Papír |
| `/workshops/details/14` | kategória: Üveg |
| Vedd ki a `Details`-ből az `Include` sort | `NullReferenceException` a nézet `@Model.Category.Name` sora miatt (utána írd vissza) |
| A *SQL Server Object Explorer*ben próbálj törölni egy kategóriát, amelyben van foglalkozás | az adatbázis nem engedi |

---

## 3.5 Összesítés egy lekérdezéssel

**Cél:** a `/categories` oldal kategóriánként mutatja a közelgő foglalkozások számát és a legolcsóbb árat.

> **Új elem: `Select` nézetmodellbe**
>
> Ehhez az oldalhoz nem kellenek a foglalkozások, csak két szám kategóriánként. A `Select`-tel rögtön a nézetmodellt kéred, és a számolást az adatbázis végzi. `Include` ilyenkor nem kell: a `Select`-ben a navigáció közvetlenül használható.

**Működés:**

1. Nézetmodell:

   ```csharp
   public class CategoryListItem
   {
       public string Name { get; set; } = "";
       public int WorkshopCount { get; set; }
       public int? CheapestPrice { get; set; }
   }
   ```

2. Új controller (`CategoriesController`), a context ugyanúgy érkezik, mint eddig:

   ```csharp
   // GET: /categories
   public async Task<IActionResult> Index()
   {
       List<CategoryListItem> categories = await context.Categories
           .OrderBy(c => c.Name)
           .Select(c => new CategoryListItem
           {
               Name = c.Name,
               WorkshopCount = c.Workshops
                   .Count(w => w.StartsAt >= DateTime.Now),
               CheapestPrice = c.Workshops
                   .Where(w => w.StartsAt >= DateTime.Now)
                   .Min(w => (int?)w.Price)
           })
           .ToListAsync();
       return View(categories);
   }
   ```

3. A nézet egy háromoszlopos táblázat. Ahol nincs ár, ott gondolatjel álljon:

   ```cshtml
   <td class="text-end">@(category.CheapestPrice?.ToString("N0") ?? "–")</td>
   ```

4. Vedd fel a menübe: *Kategóriák*.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/categories` cím | Fa 3, 9 000 · Kerámia 3, 6 500 · Papír 3, 2 500 · Textil 4, 4 500 · Üveg 0, – |
| A konzolablakban a lekérdezések száma | egyetlen `SELECT`, benne két al-lekérdezés; nem kategóriánként egy |

**Továbbfejlesztési lehetőségek:**

- A kategória neve legyen link: `/workshops?categoryId=2`. Az `Index` action kapjon egy új, elhagyható paramétert.

> **Háttér: code-first vagy database-first?**
>
> Kétféleképpen lehet elindulni. Ha új alkalmazás készül, és az adatbázist csak ez az alkalmazás használja, a code-first kényelmes: a szerkezet a kóddal együtt változik, és a Git története is őrzi. Ha az adatbázis már létezik, vagy más rendszerek is használják, a database-first a jobb: az EF Core a `Scaffold-DbContext` paranccsal elkészíti az osztályokat a meglévő táblákból. A munkahelyeken mindkettővel találkozni fogsz. A vizsgafeladatokban gyakori, hogy SQL-fájlt vagy kész adatbázist kapsz: ennek a menete a Web API-jegyzet 3. fejezetében van.

---

## Mi a hiba?

**A)** `List<Workshop> workshops = context.Workshops.ToListAsync();` – a program nem fordul le: `Cannot implicitly convert type 'System.Threading.Tasks.Task<…>' to '…List<…>'`.

**B)** `return View(context.Workshops.Include(w => w.Category));`, a nézet modellje `List<Workshop>`. Miért áll le az oldal, ha a lekérdezés helyes?

**C)** A controllerben van egy `private static bool IsCheap(Workshop w)` metódus, a lekérdezés: `context.Workshops.Where(w => IsCheap(w))`.

```text
InvalidOperationException: The LINQ expression 'DbSet<Workshop>()
.Where(w => WorkshopsController.IsCheap(w))' could not be translated.
```

**D)** `(await context.Workshops.ToListAsync()).Where(w => w.Price <= 7000)`. Az eredmény jó. Mit látsz az SQL-ben, és miért baj ez százezer sornál?

**E)** A [`seed-data-2.cs`](data/seed-data-2.cs) egyik foglalkozásánál kimarad a `CategoryId`. A fordító nem szól. Mi történik az `Update-Database` végén?

**F)** Az `Update-Database` után módosítottad a `SeedData` egyik árát, de az oldalon a régi ár látszik, hiába adod ki újra a parancsot. Miért?

## Gyakorló feladatok

1. **Oktató az adatbázisban.** Az `Instructor` entitás (név, bemutatkozás) és a kapcsolata a foglalkozással: egy oktató több foglalkozást tart. Írd meg a migrációt úgy, hogy a meglévő foglalkozásokhoz is tartozzon oktató. A `SeedData` foglalkozásait is egészítsd ki, különben a következő `Drop-Database` után a feltöltés idegenkulcs-hibával áll le.
2. **Kategória adatlapja.** `/categories/details/2`: a kategória neve és a közelgő foglalkozásai (`Include(c => c.Workshops)`). Próbáld ki azt is, hogyan lehet az `Include`-on belül szűrni.
3. **Statisztika.** `/home/stats`: hány óra foglalkozás lesz a következő 30 napban, mennyi az átlagár, melyik kategória átlagára a legmagasabb. Egyszerre legfeljebb négy lekérdezés fusson.
4. **Saját alkalmazás.** Vidd adatbázisba az 1. fejezetben elkezdett saját alkalmazásodat: legalább két entitás kapcsolattal, kezdőadatokkal, két migrációval.

> **Vizsgaszemmel.** A migrációk története is mutatja a munkádat. Beszélő neveket adj (`AddCategory`, ne `Migration2`), és ne szerkeszd át azt, ami már lefutott mások gépén: a javításhoz új migráció kell.

---

# 04 – Űrlapok: létrehozás, szerkesztés, törlés

| | |
|---|---|
| **Témakör** | `GET` és `POST` action; modellkötés űrlapból; űrlap tag helperek; lenyíló lista; űrlapmodell; Post/Redirect/Get, `TempData`; antiforgery token; közös űrlap részleges nézetben; törlés megerősítéssel; a generált controller |
| **Előfeltétel** | 01–03. fejezet; HTML-űrlap (`form`, `label`, `input`, `select`) |
| **Emlékeztető** | Bootstrap: [Form controls](https://getbootstrap.com/docs/5.3/forms/form-control/), [Select](https://getbootstrap.com/docs/5.3/forms/select/); MDN: [`form`](https://developer.mozilla.org/docs/Web/HTML/Reference/Elements/form) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH04`](samples/CH04): a fejezet végi állapot; innen indulsz: [`CH03`](samples/CH03) |

Eddig az oldalak csak mutattak. Most az adat visszafelé is elindul: a felhasználó kitölt egy űrlapot, és abból új sor lesz az adatbázisban. A fejezet végére a foglalkozásokat a böngészőből lehet felvenni, módosítani és törölni.

Egyelőre bárki szerkeszthet. Belépés és jogosultság a 09. fejezetben jön, a magyar hibaüzenetek a következőben.

**Olvasnivaló a fejezethez:** [Tag Helpers in forms](https://learn.microsoft.com/aspnet/core/mvc/views/working-with-forms?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 4.1 Az űrlap

**Cél:** a `/workshops/create` oldalon egy kitölthető űrlap, a kategóriák lenyíló listával.

**Oldalak:**

| Metódus | Cím | Mit csinál? |
|---|---|---|
| `GET` | `/workshops/create` | kiadja az üres űrlapot |
| `POST` | `/workshops/create` | fogadja a kitöltöttet (4.2) |

> **Új elem: űrlapmodell**
>
> Az űrlapnak saját nézetmodellje van, nem a `Workshop` entitás. Három oka van:
>
> - **Más a tartalma.** Az űrlapnak kell a kategóriák listája, a `Workshop`-ban viszont nincs ilyen.
> - **Üres is lehet.** Az új űrlapon még nincs ár, ezért itt `int?` a típus. Az adatbázisban az ár mindig kitöltött, ott `int`.
> - **Biztonság.** A modellkötés minden olyan tulajdonságot kitölt, amelyhez érkezik azonos nevű mező. Ha az entitást fogadnád, egy ügyeskedő saját mezőt is hozzáírhatna az űrlaphoz (`Id`, később például `IsPaid`). Ez az **overposting**. Ami nincs az űrlapmodellben, azt nem tudja átírni.

> **Új elem: az űrlap tag helperei**
>
> Az `asp-for` egy tulajdonsághoz köti a mezőt:
>
> | A nézetben | Ami a böngészőbe kerül |
> |---|---|
> | `<label asp-for="Price">` | a felirat a `[Display(Name = "Ár (Ft)")]` attribútumból |
> | `<input asp-for="Price">` | `name="Price"`, `id="Price"`, a mostani érték, és a típusnak megfelelő `type` |
> | `<textarea asp-for="Description">` | többsoros mező, benne a szöveg |
> | `<select asp-for="CategoryId" asp-items="…">` | `option` elemek; a tulajdonság értéke van kiválasztva |
>
> A `type` a C#-típusból következik: `string`: `text`, `int`: `number`, `bool`: `checkbox`, `DateTime`: `datetime-local`. A `decimal` `text` lenne, ezért ott mi írjuk ki: `type="number"`.

**Működés:**

1. Az űrlapmodell (`ViewModels/WorkshopFormViewModel.cs`):

   ```csharp
   using System.ComponentModel.DataAnnotations;
   using Microsoft.AspNetCore.Mvc.Rendering;

   namespace WorkshopWeb.ViewModels;

   public class WorkshopFormViewModel
   {
       [Required]
       [Display(Name = "Cím")]
       public string? Title { get; set; }

       // Description („Leírás”), int? CategoryId („Kategória”): ugyanígy …

       [Required]
       [Display(Name = "Kezdés")]
       public DateTime? StartsAt { get; set; }

       [Required]
       [Display(Name = "Hossz (óra)")]
       public decimal? DurationHours { get; set; }

       // int? Capacity („Férőhely”), int? Price („Ár (Ft)”): ugyanígy …

       [Display(Name = "Kezdőknek is ajánljuk")]
       public bool IsForBeginners { get; set; }

       // A lenyíló lista elemei: nem az űrlapból jönnek, mi töltjük fel.
       public List<SelectListItem> Categories { get; set; } = [];
   }
   ```

2. A `WorkshopsController`-be egy segédmetódus a kategóriákhoz, és a `GET` action. A `SelectListItem` első adata a felirat, a második az érték. A kezdést előre kitöltjük egy valószínű időponttal.

   ```csharp
   // GET: /workshops/create
   public async Task<IActionResult> Create()
   {
       WorkshopFormViewModel form = new()
       {
           StartsAt = DateTime.Today.AddDays(7).AddHours(17),
           Categories = await LoadCategoriesAsync()
       };
       return View(form);
   }

   private async Task<List<SelectListItem>> LoadCategoriesAsync()
   {
       return await context.Categories
           .OrderBy(c => c.Name)
           .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
           .ToListAsync();
   }
   ```

3. Az űrlap mezői rögtön részleges nézetbe kerülnek, mert a szerkesztésnél ugyanezek kellenek. `Views/Workshops/_WorkshopForm.cshtml`:

   ```cshtml
   @model WorkshopFormViewModel

   <div asp-validation-summary="All" class="text-danger"></div>

   <div class="mb-3">
       <label asp-for="Title" class="form-label"></label>
       <input asp-for="Title" class="form-control" />
   </div>
   <div class="mb-3">
       <label asp-for="Description" class="form-label"></label>
       <textarea asp-for="Description" class="form-control" rows="3"></textarea>
   </div>
   <div class="row">
       <div class="col-sm-6 mb-3">
           <label asp-for="CategoryId" class="form-label"></label>
           <select asp-for="CategoryId" asp-items="Model.Categories" class="form-select">
               <option value="">– válassz –</option>
           </select>
       </div>
       <div class="col-sm-6 mb-3">
           <label asp-for="StartsAt" class="form-label"></label>
           <input asp-for="StartsAt" asp-format="{0:yyyy-MM-ddTHH:mm}" class="form-control" />
       </div>
   </div>
   ```

   Az `asp-format` nélkül a kezdés mezőjében másodpercek is megjelennének.
4. Alá egy háromoszlopos sorba a számok, végül a jelölőnégyzet:

   ```cshtml
   <div class="row">
       <div class="col-sm-4 mb-3">
           <label asp-for="DurationHours" class="form-label"></label>
           <input asp-for="DurationHours" type="number" step="0.5" class="form-control" />
       </div>
       @* Capacity és Price: ugyanígy, type és step nélkül *@
   </div>
   <div class="form-check mb-3">
       <input asp-for="IsForBeginners" class="form-check-input" />
       <label asp-for="IsForBeginners" class="form-check-label"></label>
   </div>
   ```

5. A `Create.cshtml` csak a keret:

   ```cshtml
   @model WorkshopFormViewModel
   @{
       ViewData["Title"] = "Új foglalkozás";
   }

   <h1>Új foglalkozás</h1>

   <form asp-action="Create" class="col-lg-8">
       <partial name="_WorkshopForm" />
       <button type="submit" class="btn btn-primary">Mentés</button>
       <a asp-action="Index" class="btn btn-link">Mégse</a>
   </form>
   ```

6. A lista oldalára kerüljön egy *Új foglalkozás* gomb (`btn btn-success btn-sm`).

**Képernyőkép:** a kitöltött űrlap.

<p class="figure"><img class="shot" src="img/web_form.png" alt="Új foglalkozás űrlap kitöltve: cím, leírás, kategória, kezdés, hossz, férőhely, ár" width="520"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Új foglalkozás* gomb | az űrlap; a kezdés egy héttel későbbre, 17:00-ra van beállítva |
| A kategória lenyíló listája | „– válassz –”, Fa, Kerámia, Papír, Textil, Üveg |
| F12, *Elements*: az ár mezője | `<input … type="number" id="Price" name="Price" …>` |
| A form nyitó eleme | `action="/workshops/create" method="post"`, pedig a nézetben egyiket sem írtad ki |

---

## 4.2 Mentés és átirányítás

**Cél:** a kitöltött űrlapból új sor lesz. Mentés után a foglalkozás adatlapja jelenik meg, a tetején egy zöld üzenettel.

> **Új elem: `POST` action és `ModelState`**
>
> Két action tartozik ugyanahhoz a címhez: a sima a `GET`, a `[HttpPost]` jelölésű a `POST` kérést kapja. A paramétere az űrlapmodell: a modellkötés létrehozza, és a beérkezett mezőkből név szerint kitölti.
>
> Közben ellenőriz is, az eredmény a `ModelState`-be kerül. A `ModelState.IsValid` akkor hamis, ha egy `[Required]` mező üres, vagy egy érték nem alakítható a megfelelő típusra. Ilyenkor ugyanazt a nézetet adod vissza a **beküldött** modellel, így a mezők megtartják, amit a felhasználó beírt.

> **Új elem: Post/Redirect/Get és `TempData`**
>
> Sikeres mentés után átirányítasz. Ha közvetlenül nézetet adnál vissza, a böngészőben a `POST` kérés maradna az utolsó: a frissítés (F5) újra elküldené, és kétszer mentenél. Átirányítás után a frissítés már csak egy ártalmatlan `GET`.
>
> Az átirányítás új kérés, ezért a `ViewData` tartalma elveszne. A `TempData` a következő kérésig megőrzi, amit beleírsz, utána törli: pont jó egy „Elmentve” üzenethez.

> **Elmélet: a HTTP nem emlékszik**
>
> A szerver a választ elküldi, és elfelejti a látogatót. A következő kérésnél **új** controller-példány készül, új contexttel: amit egy mezőbe (`private int counter;`) tettél, az odalett. Ez az **állapotmentesség**. Előnye, hogy bármelyik szerver bármelyik kérést ki tudja szolgálni. Ha valaminek két kérés között is meg kell maradnia, neked kell eldöntened, **hol**:
>
> | Hol? | Meddig él? | Mire jó? |
> |---|---|---|
> | a címben | amíg a link él | szűrő, oldalszám (6. fejezet) |
> | rejtett mezőben | egy űrlap útja | azonosító; a felhasználó **átírhatja** |
> | `TempData` | az első kiolvasásig | „Elmentve” |
> | sütiben | amíg le nem jár | belépés (9. fejezet) |
> | *Session* | alapból húsz perc tétlenségig, a szerver memóriájában | kosár; több szervernél közös tároló kell hozzá |
> | adatbázisban | amíg nem törlöd | minden, ami fontos |
>
> A HTTP két ígéretet is vár a metódusoktól. A **biztonságos** (*safe*) kérés nem változtat semmin: ilyen a `GET`, ezért töltheti elő a böngésző, és járhatja be a kereső. Az **idempotens** kérés kétszer elküldve ugyanazt eredményezi, mint egyszer: ilyen a `PUT` és a `DELETE`. A `POST` egyik sem, ezért kérdez rá a böngésző az újraküldésére, és ezért kell utána átirányítani.

> **Új elem: antiforgery token**
>
> Egy idegen oldalon is lehet űrlap, amely a te címedre küld `POST` kérést, és a látogató böngészője a te oldaladhoz tartozó sütiket is mellékeli hozzá (CSRF, cross-site request forgery). Ezért a `<form>` tag helper egy rejtett mezőt is tesz az űrlapba (`__RequestVerificationToken`), a szerver pedig csak azt a kérést fogadja el, amelyikben ez ott van, és illik a böngészőnek adott sütihez.
>
> Az ellenőrzést bekapcsolhatod actionönként a `[ValidateAntiForgeryToken]` attribútummal, vagy egyszer, az egész alkalmazásra. Mi az utóbbit választjuk, mert így nem lehet kifelejteni.

**Működés:**

1. A `Program.cs`-ben (`using Microsoft.AspNetCore.Mvc;`):

   ```csharp
   builder.Services.AddControllersWithViews(options =>
       options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
   ```

2. A `POST` action. Hibánál a kategóriákat újra be kell tölteni, mert azok nem jönnek vissza az űrlappal.

   ```csharp
   // POST: /workshops/create
   [HttpPost]
   public async Task<IActionResult> Create(WorkshopFormViewModel form)
   {
       if (!ModelState.IsValid)
       {
           form.Categories = await LoadCategoriesAsync();
           return View(form);
       }
       Workshop workshop = new();
       CopyForm(form, workshop);
       context.Workshops.Add(workshop);
       await context.SaveChangesAsync();
       TempData["Message"] = "A foglalkozás felkerült a listára.";
       return RedirectToAction(nameof(Details), new { id = workshop.Id });
   }
   ```

   A `SaveChangesAsync` után a `workshop.Id` már az adatbázistól kapott azonosító.
3. A `CopyForm` az űrlapmodellből az entitásba másol. A `!` és a `.Value` itt biztonságos: a `[Required]` miatt ide csak kitöltött értékkel jutunk.

   ```csharp
   private static void CopyForm(WorkshopFormViewModel form, Workshop workshop)
   {
       workshop.Title = form.Title!;
       workshop.Description = form.Description!;
       workshop.CategoryId = form.CategoryId!.Value;
       // … a többi ugyanígy
       workshop.IsForBeginners = form.IsForBeginners;
   }
   ```

4. Az üzenet a layoutba kerül, a `@RenderBody()` elé, így minden oldalon működik:

   ```cshtml
   @if (TempData["Message"] is string message)
   {
       <div class="alert alert-success">@message</div>
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Mentés* üresen | marad az űrlap, fölötte hat angol üzenet: „The Cím field is required.” és társai |
| Csak a címet és a kategóriát töltöd ki, *Mentés* | négy üzenet; a cím és a kiválasztott kategória megmaradt |
| Gyertyaöntés, Üveg, 2,5 óra, 8 fő, 5900 Ft, kezdőknek, leírással | az adatlap: zöld „A foglalkozás felkerült a listára.”, 5 900 Ft, Üveg |
| F5 | az adatlap újratöltődik, az üzenet eltűnik, nem jött létre második foglalkozás |
| F12, *Network*: a mentés | `POST /workshops/create`: 302, utána `GET /workshops/details/15` (nálad más szám lehet) |
| F12, *Elements*: töröld ki a `__RequestVerificationToken` mezőt, *Mentés* | 400 |

> **Jó tudni:** miért jó a tizedesvessző? A `type="number"` mezőben a böngésző a saját nyelve szerint mutatja a számot (2,5), de mindig ponttal küldi el (2.5). A magyarra állított szerver a pontot nem értené. A tag helper ezért egy `__Invariant` nevű rejtett mezőt is tesz mellé, amely jelzi: ez a szám nyelvtől független alakban jön. Ha a mezőt kézzel írod, tag helper nélkül, erre neked kell figyelned.

---

## 4.3 Szerkesztés

**Cél:** az adatlapról a *Módosítás* gomb a kitöltött űrlapra visz, a mentés pedig a meglévő sort írja át.

**Működés:**

1. A `GET` action betölti a foglalkozást, és az adatait az űrlapmodellbe másolja:

   ```csharp
   // GET: /workshops/edit/3
   public async Task<IActionResult> Edit(int id)
   {
       Workshop? workshop = await context.Workshops.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       WorkshopFormViewModel form = new()
       {
           Title = workshop.Title,
           Description = workshop.Description,
           // … a többi tulajdonság ugyanígy
           Categories = await LoadCategoriesAsync()
       };
       return View(form);
   }
   ```

   A `FindAsync` az elsődleges kulcs szerint keres. `Include` nem használható vele, de itt nem is kell.
2. A `POST` action. A paraméterei közül az `id` az útvonalból jön, a `form` a mezőkből:

   ```csharp
   // POST: /workshops/edit/3
   [HttpPost]
   public async Task<IActionResult> Edit(int id, WorkshopFormViewModel form)
   {
       Workshop? workshop = await context.Workshops.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       if (!ModelState.IsValid)
       {
           form.Categories = await LoadCategoriesAsync();
           return View(form);
       }
       CopyForm(form, workshop);
       await context.SaveChangesAsync();
       TempData["Message"] = "A módosítást elmentettük.";
       return RedirectToAction(nameof(Details), new { id });
   }
   ```

   Itt nincs `Add` és `Update` sem. A context figyeli az általa betöltött objektumokat (change tracking), és a `SaveChangesAsync` csak a megváltozott oszlopokra küld `UPDATE` utasítást.
3. Az `Edit.cshtml` a `Create.cshtml` párja: más a cím és az `asp-action`, a `_WorkshopForm` ugyanaz.
4. Az adatlapra két gomb:

   ```cshtml
   <p>
       <a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-primary">Módosítás</a>
       <a asp-action="Delete" asp-route-id="@Model.Id" class="btn btn-outline-danger">Törlés</a>
   </p>
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A Gyertyaöntés adatlapján *Módosítás* | minden mező a mentett értékkel jelenik meg, a jelölőnégyzet be van pipálva |
| Ár: 6200, a pipa ki, *Mentés* | az adatlap: „A módosítást elmentettük.”, 6 200 Ft; a listában nincs mellette a „kezdőknek” jelvény |
| A konzolablakban az `UPDATE` | csak az `IsForBeginners` és a `Price` oszlop szerepel benne |
| Ürítsd ki a címet, *Mentés* | marad az űrlap, a hibaüzenettel |
| `/workshops/edit/99` | 404 |

---

## 4.4 Törlés

**Cél:** a *Törlés* gomb előbb rákérdez, és csak a megerősítés után töröl.

> **Új elem: miért nem elég egy link?**
>
> A link `GET` kérést küld, a `GET` pedig megállapodás szerint nem változtathat semmin. A böngészők és a keresőrobotok bátran követik a linkeket: egy törlő linkkel egy robot az összes foglalkozást törölné. A törlés ezért `POST` űrlap, saját tokennel.
>
> A `GET` és a `POST` action paramétere itt ugyanaz (`int id`), két egyforma fejlécű metódus viszont nem lehet egy osztályban. A második neve ezért más, de az `[ActionName("Delete")]` miatt a címe mégis `/workshops/delete/3`.

**Működés:**

1. A két action:

   ```csharp
   // GET: /workshops/delete/3
   public async Task<IActionResult> Delete(int id)
   {
       Workshop? workshop = await context.Workshops.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       return View(workshop);
   }

   // POST: /workshops/delete/3
   [HttpPost]
   [ActionName("Delete")]
   public async Task<IActionResult> DeleteConfirmed(int id)
   {
       Workshop? workshop = await context.Workshops.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       context.Workshops.Remove(workshop);
       await context.SaveChangesAsync();
       TempData["Message"] = $"Törölve: {workshop.Title}.";
       return RedirectToAction(nameof(Index));
   }
   ```

2. A `Delete.cshtml`:

   ```cshtml
   @model Workshop
   @{
       ViewData["Title"] = "Törlés";
   }

   <h1>Biztosan törlöd?</h1>
   <p><strong>@Model.Title</strong>, @Model.StartsAt.ToString("yyyy. MM. dd. HH:mm")</p>

   <form asp-action="Delete">
       <button type="submit" class="btn btn-danger">Törlés</button>
       <a asp-action="Details" asp-route-id="@Model.Id" class="btn btn-link">Mégse</a>
   </form>
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A Gyertyaöntés adatlapján *Törlés* | „Biztosan törlöd?”, a cím és az időpont |
| *Mégse* | vissza az adatlapra |
| *Törlés*, a megerősítő oldalon is *Törlés* | a lista: „Törölve: Gyertyaöntés.”, „Összesen 13 foglalkozás.” |
| A böngésző *Vissza* gombja, és újra *Törlés* | 404: ez a foglalkozás már nincs meg |

---

## 4.5 Amit a Visual Studio generál

**Cél:** készíttesd el ugyanezt a Visual Studióval, és nézd át kritikusan, mit kaptál.

> **Új elem: scaffolding**
>
> A *Controllers* mappán: *Add → Controller…*, *MVC Controller with views, using Entity Framework*. Megadod az entitást és a contextet, és kész a controller mind a hét actionnel, valamint öt nézet. Tanuláshoz és gyors vázhoz jó, készen átvenni nem érdemes.

**Működés:**

1. Commitolj, vagy dolgozz a projekt másolatán.
2. Generálj controllert a `Workshop` entitáshoz, a neve `GeneratedController` legyen. Közben a Visual Studio egy új NuGet-csomagot is telepít.
3. Hasonlítsd össze a sajátoddal, majd próbáld ki a `/generated/create` oldalt:

| Amit látsz | Miért baj? | Nálunk hogyan van? |
|---|---|---|
| A `POST` action paramétere a `Workshop` entitás, `[Bind("Id,Title,…")]` listával | az overposting ellen kézzel karbantartott névlista véd, és az `Id` is benne van | űrlapmodell |
| A kategória listájában 1, 2, 3, 4, 5 áll | `new SelectList(_context.Categories, "Id", "Id")`: a felirat is az azonosító | a felirat a `Name` |
| A hossz mezőjébe `2,5`-öt írva: „The field DurationHours must be a number.”, `2.5`-öt írva: „The value '2.5' is not valid…” | szöveges mező: a böngészőbeli ellenőrzés pontot vár, a magyarra állított szerver vesszőt | `type="number"` |
| Egész számmal, mindent kitöltve sem ment, és nincs hibaüzenet | a `Category` navigáció nem lehet `null`, ezért a `ModelState` hibás; az üzenet olyan mezőhöz tartozna, amely nincs az oldalon | az űrlapmodellben nincs navigáció |
| A feliratok angolok, a tulajdonságok nevei | nincs `[Display]` | `[Display(Name = "…")]` |

4. Hogyan derül ki, mi a rejtett hiba? Tegyél töréspontot a `POST` action elejére, és nézd meg a `ModelState` tartalmát; vagy a nézetben az `asp-validation-summary="ModelOnly"` értékét írd át `All`-ra.
5. Töröld a generált fájlokat, vagy dobd el a másolatot.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A generált űrlap, hossz: 2, minden más kitöltve, *Create* | az űrlap üzenet nélkül visszajön, a listában nincs új elem |
| Ugyanez `asp-validation-summary="All"` mellett | „The Category field is required.” |

---

## Mi a hiba?

**A)** Hibás kitöltés után az űrlap visszajön, de a kategórialistában csak a „– válassz –” van. Melyik sor hiányzik a `POST` actionből?

**B)** Mentés után az oldal `return View("Details", workshop);` sorral készül el. Elsőre minden jónak látszik. Mi történik F5-re?

**C)** Az `<input name="Ar">` mező kézzel készült, az űrlapmodellben a tulajdonság neve `Price`. Mit kap a szerver?

**D)** A törlés az adatlapon: `<a href="/workshops/deleteconfirmed/3">Törlés</a>`, a controllerben nincs `[HttpPost]`. Működik. Mi vele a két baj?

**E)** Az `Edit` `POST` actionjében valaki új objektumot készít: `Workshop workshop = new(); CopyForm(form, workshop); context.Workshops.Add(workshop);`. Mi lesz az eredmény?

**F)** Az űrlap `<form action="/workshops/create" method="post">` alakban, tag helper nélkül készült. A mentés 400-zal tér vissza. Miért? (Próbáld ki: kerül-e bele token, ha az `action` ki van írva?)

## Gyakorló feladatok

1. **Kategóriák szerkesztése.** `/categories/create`, `/categories/edit/2` és törlés. Ha a kategóriában van foglalkozás, ne az adatbázis hibája jelenjen meg, hanem egy üzenet: „A kategóriában még van foglalkozás, ezért nem törölhető.” Próbáld ki az Üveg kategóriával is: a `/categories` oldal 0 foglalkozást ír mellé, mégsem törölhető. Miért?
2. **Másolat.** Az adatlapon egy *Másolat* gomb: a `/workshops/create?copyFrom=3` űrlapja a 3-as foglalkozás adataival jelenik meg, a kezdés egy héttel későbbi. Csak a *Mentés* után jön létre új foglalkozás.
3. **Kapcsolati űrlap.** `/home/contact`: név, e-mail-cím, üzenet. Mentsd egy `Message` táblába. Hol jelenjen meg a „Köszönjük, hamarosan válaszolunk” szöveg, hogy F5-re se menjen el újra az üzenet?
4. **Saját alkalmazás.** Készítsd el a saját alkalmazásod teljes űrlapkészletét (létrehozás, szerkesztés, törlés).

> **Vizsgaszemmel.** A `GET` és `POST` különbségét, a Post/Redirect/Get mintát és az antiforgery token szerepét jó, ha egy-két mondatban el tudod mondani. Mutasd is meg a *Network* lapon: `POST`, 302, `GET`.

---

# 05 – Validáció

| | |
|---|---|
| **Témakör** | validációs attribútumok, magyar hibaüzenet; mezőnkénti és összefoglaló hibakiírás; a típusátalakítás üzenetei; `ModelState.AddModelError`; saját attribútum; `IValidatableObject`; ellenőrzés a böngészőben |
| **Előfeltétel** | 04. fejezet |
| **Emlékeztető** | MDN: [Client-side form validation](https://developer.mozilla.org/docs/Learn_web_development/Extensions/Forms/Form_validation) |
| **Becsült idő** | 1 hét (kb. 4 óra) |
| **Mintakód** | [`samples/CH05`](samples/CH05): a fejezet végi állapot; innen indulsz: [`CH04`](samples/CH04) |

Az űrlap most is visszautasítja az üres mezőt, de angolul, és mást nem ellenőriz: felvehető −5 fős, 2020-ban kezdődő, 0,3 órás foglalkozás is. A fejezetben négyféle szabályt írsz:

| Milyen szabály? | Példa | Hová kerül? |
|---|---|---|
| egy mezőre vonatkozik | az ár 0 és 100 000 Ft között | attribútum (5.1, 5.3) |
| több mezőt hasonlít össze | kezdés + hossz: legkésőbb 21:00-ig | `IValidatableObject` (5.3) |
| az adatbázis kell hozzá | van-e ilyen kategória | a controllerben, `AddModelError` (5.2) |
| attól függ, mit csinálunk éppen | új foglalkozás nem lehet a múltban, a régi viszont szerkeszthető | a controllerben, `AddModelError` (5.2) |

**Olvasnivaló a fejezethez:** [Model validation in ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/models/validation?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 5.1 Magyar üzenetek, mezőnként

**Cél:** minden hibás mező alatt a saját, magyar hibaüzenete jelenik meg.

> **Új elem: validációs attribútumok**
>
> Az űrlapmodell tulajdonságai fölé írod őket, az `ErrorMessage` a megjelenő szöveg:
>
> | Attribútum | Mit ellenőriz? |
> |---|---|
> | `[Required]` | nem maradhat üresen |
> | `[StringLength(100, MinimumLength = 3)]` | a szöveg hossza |
> | `[Range(1, 50)]` | a szám a két határ között van (a határok is jók) |
> | `[EmailAddress]`, `[Phone]`, `[Url]` | a szöveg formája |
> | `[RegularExpression("…")]` | a szöveg illik a mintára |
> | `[Compare("Password")]` | megegyezik egy másik mezővel |
>
> Az üres mezőt csak a `[Required]` utasítja el, a többi attribútum átengedi. Így egy nem kötelező mezőre is tehetsz `[Range]`-et.

> **Új elem: hibakiírás a nézetben**
>
> - `<span asp-validation-for="Price">`: az adott mező hibája;
> - `<div asp-validation-summary="ModelOnly">`: azok a hibák, amelyek nem tartoznak mezőhöz.
>
> Az `All` érték minden hibát kiír egy helyen. Mezőnkénti üzenetek mellett ez kétszer mutatná ugyanazt, ezért most `ModelOnly` lesz belőle.

**Működés:**

1. A `WorkshopFormViewModel` attribútumai. A megfogalmazást válaszd úgy, hogy a felhasználó tudja, mit tegyen.

   ```csharp
   [Required(ErrorMessage = "A cím megadása kötelező.")]
   [StringLength(100, MinimumLength = 3,
       ErrorMessage = "A cím 3 és 100 karakter közötti legyen.")]
   [Display(Name = "Cím")]
   public string? Title { get; set; }
   ```

   | Tulajdonság | Szabály | Üzenet |
   |---|---|---|
   | `Description` | kötelező; legfeljebb 1000 karakter | „A leírás megadása kötelező.”; „A leírás legfeljebb 1000 karakter.” |
   | `CategoryId` | kötelező | „Válassz kategóriát.” |
   | `StartsAt` | kötelező | „A kezdés megadása kötelező.” |
   | `DurationHours` | kötelező; 0,5–12 | „A hossz megadása kötelező.”; „A hossz 0,5 és 12 óra között lehet.” |
   | `Capacity` | kötelező; 1–50 | „A férőhelyek száma kötelező.”; „A férőhely 1 és 50 között lehet.” |
   | `Price` | kötelező; 0–100 000 | „Az ár megadása kötelező.”; „Az ár 0 és 100 000 Ft között lehet.” |

   A hossz határainál a C#-ban tizedespont áll, akkor is, ha a szövegben vessző: `[Range(0.5, 12, ErrorMessage = "A hossz 0,5 és 12 óra között lehet.")]`.

   A hosszúságok egyezzenek az entitás `[MaxLength]` értékeivel, különben az adatbázis utasítja el a mentést, hibaoldallal.
2. A `_WorkshopForm.cshtml`-ben a fejléc összefoglalója:

   ```cshtml
   <div asp-validation-summary="ModelOnly" class="alert alert-danger"></div>
   ```

   és minden mező alá egy `span`:

   ```cshtml
   <input asp-for="Title" class="form-control" />
   <span asp-validation-for="Title" class="text-danger"></span>
   ```

3. Marad egyféle angol üzenet: ha az ár mezőbe `99999999999` kerül, az nem fér el egy `int`-ben, ezért már az átalakítás sem sikerül. Ezeket a szövegeket a `Program.cs`-ben lehet lecserélni (`using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;`):

   ```csharp
   builder.Services.AddControllersWithViews(options =>
   {
       options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

       // A típusátalakítás hibaüzenetei magyarul.
       DefaultModelBindingMessageProvider messages =
           options.ModelBindingMessageProvider;
       messages.SetAttemptedValueIsInvalidAccessor(
           (value, name) => $"{name}: „{value}” nem megfelelő érték.");
       messages.SetValueMustBeANumberAccessor(
           name => $"{name}: számot adj meg.");
       messages.SetValueMustNotBeNullAccessor(
           _ => "A mező kitöltése kötelező.");
   });
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Üres űrlap, *Mentés* | hat magyar üzenet, mindegyik a saját mezője alatt; a kezdésnél nincs, mert az ki volt töltve |
| Cím: `ab`, férőhely: 51 | „A cím 3 és 100 karakter közötti legyen.”, „A férőhely 1 és 50 között lehet.” |
| Férőhely: 50, ár: 0 | ezekre a mezőkre nincs hibaüzenet |
| Ár: 99999999999 | „Ár (Ft): „99999999999” nem megfelelő érték.” |

---

## 5.2 Szabályok a controllerben

**Cél:** ne lehessen nem létező kategóriát, múltbeli új foglalkozást és ugyanolyan című, ugyanakkor kezdődő második foglalkozást menteni.

> **Új elem: `ModelState.AddModelError`**
>
> A saját ellenőrzésed eredményét is a `ModelState`-be írhatod: az első paraméter a mező neve, a második az üzenet. Ettől a `ModelState.IsValid` hamis lesz, és az üzenet a mező alatt jelenik meg. Ha a mezőnév üres szöveg (`""`), a hiba az egész űrlapé: az összefoglalóba kerül.

**Működés:**

1. Miért ellenőrzünk olyat, amit a felhasználó nem is választhat? Nyisd meg az űrlapot, F12, *Elements*, és az egyik kategória `value` értékét írd át 99-re. Mentéskor az adatbázis idegenkulcs-hibája jön, 500-as válasszal. A böngészőből érkező adatban soha nem bízhatsz: a lenyíló lista kényelem, nem védelem.
2. A közös ellenőrzések:

   ```csharp
   private async Task CheckAgainstDatabaseAsync(
       WorkshopFormViewModel form, int? ownId = null)
   {
       if (form.CategoryId is not null
           && !await context.Categories.AnyAsync(c => c.Id == form.CategoryId))
       {
           ModelState.AddModelError(nameof(form.CategoryId),
               "Nincs ilyen kategória.");
       }
       if (await context.Workshops.AnyAsync(w => w.Title == form.Title
           && w.StartsAt == form.StartsAt && w.Id != ownId))
       {
           ModelState.AddModelError("",
               "Ugyanezzel a címmel és kezdéssel már van foglalkozás.");
       }
   }
   ```

   Az `ownId` szerkesztéskor kell: a foglalkozás ne ütközzön saját magával.
3. A `Create` `POST` actionjének eleje:

   ```csharp
   if (form.StartsAt < DateTime.Now)
   {
       ModelState.AddModelError(nameof(form.StartsAt),
           "Új foglalkozás nem kezdődhet a múltban.");
   }
   await CheckAgainstDatabaseAsync(form);
   if (!ModelState.IsValid)
   ```

   Ha a kezdés üres, a `form.StartsAt < DateTime.Now` értéke hamis, így nem jön rá két üzenet.
4. Az `Edit` `POST` actionjében csak a közös ellenőrzés kell, a saját azonosítóval: `await CheckAgainstDatabaseAsync(form, id);`. A dátumot itt nem nézzük, mert egy lezajlott foglalkozás leírását is ki lehessen javítani.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kategória átírása 99-re, *Mentés* | „Nincs ilyen kategória.” a lista alatt, nincs hibaoldal |
| Új foglalkozás 2020-as kezdéssel | „Új foglalkozás nem kezdődhet a múltban.” |
| Gyertyaöntés kétszer, ugyanazzal a kezdéssel | másodszorra piros sáv az űrlap tetején: „Ugyanezzel a címmel és kezdéssel már van foglalkozás.” |
| A Gyertyaöntés árának módosítása | elmentve |
| Az Üvegfestés (`/workshops/edit/14`) árának módosítása | elmentve, pedig a múltban van |

---

## 5.3 Saját szabály

**Cél:** a hossz csak egész vagy fél óra lehet, és a foglalkozásnak 21:00-ig be kell fejeződnie.

> **Új elem: saját attribútum**
>
> Ha egy mezőre vonatkozó szabályra nincs kész attribútum, írhatsz sajátot: a `ValidationAttribute` leszármazottja, amely az `IsValid` metódust írja felül. Máshol is használható, és a kód magyarázza önmagát: `[HalfHours]`.

> **Új elem: `IValidatableObject`**
>
> Ha a szabályhoz több mező kell, az űrlapmodell valósítsa meg az `IValidatableObject` interfészt. A `Validate` metódus minden hibához egy `ValidationResult`-ot ad vissza: az üzenetet és azoknak a mezőknek a nevét, amelyek alatt meg kell jelennie. A `yield return` ad vissza egy elemet a sorozatból.

**Működés:**

1. Új mappa: `Validation`, benne:

   ```csharp
   using System.ComponentModel.DataAnnotations;

   namespace WorkshopWeb.Validation;

   public class HalfHoursAttribute : ValidationAttribute
   {
       public HalfHoursAttribute()
           : base("Csak egész vagy fél óra adható meg, például 1,5.")
       {
       }

       public override bool IsValid(object? value)
       {
           // Az üres mező nem ennek az attribútumnak a dolga, hanem a [Required]-é.
           return value is not decimal hours || hours % 0.5m == 0;
       }
   }
   ```

   A `DurationHours` fölé kerüljön oda: `[HalfHours]`.
2. Az űrlapmodell:

   ```csharp
   public class WorkshopFormViewModel : IValidatableObject
   {
       private static readonly TimeOnly ClosingTime = new(21, 0);

       // … a tulajdonságok

       public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
       {
           DateTime start = StartsAt!.Value;
           DateTime end = start.AddHours((double)DurationHours!.Value);
           if (end > start.Date.Add(ClosingTime.ToTimeSpan()))
           {
               yield return new ValidationResult(
                   $"A ház 21:00-kor zár, ez a foglalkozás {end:HH:mm}-ig tartana.",
                   [nameof(StartsAt), nameof(DurationHours)]);
           }
       }
   }
   ```

> **Figyeld meg:** a `Validate` csak akkor fut le, ha az attribútumok mind rendben vannak. Ezért biztonságos a `StartsAt!.Value`: üres kezdésnél ide el sem jutunk. A felhasználó viszont két körben kapja meg a hibákat: előbb az attribútumokét, utána ezt.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Hossz: 1,3 | „Csak egész vagy fél óra adható meg, például 1,5.” |
| Kezdés 20:00, hossz 2,5 | mindkét mező alatt: „A ház 21:00-kor zár, ez a foglalkozás 22:30-ig tartana.” |
| Kezdés 17:00, hossz 8 | „… 01:00-ig tartana.”: az éjfélt is jól kezeli |
| Kezdés 18:30, hossz 2,5 | elmentve, vége: 21:00 |

---

## 5.4 Ellenőrzés már a böngészőben

**Cél:** a hibák kérés nélkül, azonnal megjelennek.

> **Új elem: a kliensoldali ellenőrzés**
>
> Nézd meg egy mező HTML-jét: a tag helper a szabályokat is beleírta.
>
> ```html
> <input class="form-control" type="text" data-val="true"
>        data-val-length="A cím 3 és 100 karakter közötti legyen."
>        data-val-length-max="100" data-val-length-min="3"
>        data-val-required="A cím megadása kötelező."
>        id="Title" maxlength="100" name="Title" value="" />
> ```
>
> A sablonban van két JavaScript-könyvtár (jQuery Validation és az Unobtrusive kiegészítése), amely ezeket a `data-val-` attribútumokat olvassa, és hiba esetén el sem küldi az űrlapot. Neked csak be kell töltened őket. A szabályt így egyszer írod le, C#-ban, és mindkét oldalon érvényes.

**Működés:**

1. A `Create.cshtml` és az `Edit.cshtml` végére:

   ```cshtml
   @section Scripts {
       <partial name="_ValidationScriptsPartial" />
   }
   ```

   A `Scripts` szakaszt a layout az oldal végén, a jQuery után írja ki: `@await RenderSectionAsync("Scripts", required: false)`.
2. A hossz mezőjénél a `step="0.5"` szabályát a könyvtár is ellenőrzi, a saját angol üzenetével. A magyar szöveget a mező kapja meg:

   ```cshtml
   <input asp-for="DurationHours" type="number" step="0.5"
          data-msg-step="Csak egész vagy fél óra adható meg." class="form-control" />
   ```

**Képernyőkép:** üres űrlap mentése után. A szerverhez nem ment kérés.

<p class="figure"><img class="shot" src="img/web_form_errors.png" alt="Új foglalkozás űrlap, hat mező alatt piros magyar hibaüzenettel" width="520"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| F12, *Network*, üres űrlap, *Mentés* | hat üzenet, új kérés nincs |
| Kezdj el írni a címhez | a harmadik karakter után eltűnik az üzenet |
| Kezdés 20:00, hossz 2,5, minden más jó, *Mentés* | a kérés elmegy, és a szerver válaszol a hibával: a saját szabály csak a szerveren van |
| Kapcsold ki a JavaScriptet (F12, Ctrl + Shift + P, *Disable JavaScript*), üres űrlap, *Mentés* | ugyanaz a hat üzenet, most a szervertől |

> **Elmélet: három védvonal**
>
> | Hol? | Mit tud? | Mi a gyengéje? |
> |---|---|---|
> | böngésző | azonnal szól, kérés nélkül | kikapcsolható, megkerülhető: ez kényelem, nem védelem |
> | szerver | minden szabályt ismer, az adatbázist is látja | két egyszerre érkező kérés között rés maradhat (10.5) |
> | adatbázis (`NOT NULL`, egyedi index, idegen kulcs) | senki nem kerülheti meg, egy másik program sem | csak egyszerű szabályt ismer, és a hibája nyers |
>
> Nem választani kell közülük, hanem egymás mögé tenni őket. Ha csak az egyikre van időd, a **szerveroldali** legyen az.

**Továbbfejlesztési lehetőségek:**

- A hibás mező kerete is legyen piros. A Bootstrap ehhez az `is-invalid` osztályt használja, a könyvtár pedig az `input-validation-error` osztályt teszi a mezőre: elég egy CSS-szabály a `site.css`-ben.
- A `[HalfHours]` szabálya is működjön a böngészőben (`IClientModelValidator` interfész és néhány sor JavaScript).

---

## Mi a hiba?

**A)** `[Required] public int Price { get; set; }` (nem `int?`). A mezőt üresen hagyva milyen üzenet jön, a sajátod vagy egy másik? Miért?

**B)** Az űrlapmodellben a cím `[StringLength(200)]`, az entitásban `[MaxLength(100)]`. Mi történik egy 150 karakteres címmel?

**C)** `ModelState.AddModelError("Categoryid1", "Nincs ilyen kategória.");` A mentés nem sikerül, de üzenet nem látszik. Hol van az elírás, és hogyan előzi meg a `nameof`?

**D)** Az ellenőrzés és a mentés sorrendje: `if (!ModelState.IsValid) { … }`, utána `await CheckAgainstDatabaseAsync(form);`, végül `SaveChangesAsync`. Mi megy át a szűrőn?

**E)** A `[HalfHours]` attribútumban: `return (decimal)value! % 0.5m == 0;`. Mikor áll le kivétellel?

**F)** Egy csapattárs szerint a szerveroldali ellenőrzés felesleges, mert „a böngésző úgyis megfogja”. Bizonyítsd be neki két perc alatt, hogy téved.

## Gyakorló feladatok

1. **Kategórianév.** Az előző fejezet kategóriaűrlapja: kötelező, 2–50 karakter, és nem lehet két azonos nevű kategória. Kipróbálandó: `Fa` és `fa` azonosnak számít-e?
2. **Hétvégi szabály.** Vasárnap zárva a ház. Hová írod a szabályt, és mi az üzenet?
3. **Helyfoglalás.** Egyszerre legfeljebb két foglalkozás futhat. Írd meg az ellenőrzést a controllerben: két időszak akkor fedi egymást, ha mindkettő előbb kezdődik, mint ahogy a másik véget ér. Két dologra figyelj:
   - Töltsd be az adott nap foglalkozásait, és a végüket már C#-ban számold ki. A lekérdezésben a `w.StartsAt.AddHours((double)w.DurationHours)` egész órára vág (`DATEADD(hour, CAST(… AS int), …)`), a 2,5 órás foglalkozásból hiba nélkül 2 órás lesz.
   - Ha az új foglalkozás kettőt is érint, az még nem baj, ha azok egymás után vannak. Mikor fut valóban három egyszerre?
4. **Regisztrációs űrlap.** `/home/newsletter`: név, e-mail-cím, e-mail-cím újra, születési év, „Elfogadom az adatkezelést” jelölőnégyzet. Minden mezőnek legyen szabálya és magyar üzenete. A jelölőnégyzet kötelezővé tétele trükkös: a `[Required]` egy `bool`-ra hatástalan, mert a `false` is érték. Mi működik? A sokat ajánlott `[Range(typeof(bool), "true", "true")]` attribútumot is próbáld ki, a böngészőbeli ellenőrzéssel együtt.

> **Vizsgaszemmel.** A hibás adat kezelését mindig próbáld ki: üres űrlap, túl hosszú szöveg, negatív szám, betű a szám helyén. A bemutatón is mutass meg egy hibás esetet, ne csak a sikeres mentést.

---

# 06 – Kereshető, lapozható lista

| | |
|---|---|
| **Témakör** | keresőűrlap `GET` kéréssel; szűrőmodell; feltételek összerakása; rendezés; lapozás (`Skip`, `Take`, `Count`); a szűrés megőrzése a linkekben; view component |
| **Előfeltétel** | 03–04. fejezet |
| **Emlékeztető** | Bootstrap: [Pagination](https://getbootstrap.com/docs/5.3/components/pagination/) |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH06`](samples/CH06): a fejezet végi állapot; innen indulsz: [`CH05`](samples/CH05) |

Tizenhárom foglalkozás még elfér egy oldalon, ezerháromszáz már nem. A valódi alkalmazások listái kereshetők, rendezhetők és lapozhatók. Ebben a fejezetben ilyenné alakítod a `/workshops` oldalt, úgy, hogy minden állapotának saját, elküldhető címe legyen.

**Olvasnivaló a fejezethez:** [Pagination](https://learn.microsoft.com/ef/core/querying/pagination) (EF Core) és [View components](https://learn.microsoft.com/aspnet/core/mvc/views/view-components?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 6.1 Keresőűrlap

**Cél:** a lista fölött szűrősáv: szövegrészlet, kategória, legmagasabb ár, kezdőknek.

**Oldalak:** a cím mindig `/workshops`, a feltételek a query stringben vannak: `/workshops?search=fest&categoryId=1&beginners=true`.

> **Új elem: `GET` űrlap**
>
> A keresés nem változtat semmin, ezért az űrlapja `method="get"`. Ilyenkor a böngésző a mezőket a címbe írja: a találati oldal elmenthető a könyvjelzők közé, elküldhető másnak, és a *Vissza* gomb is jól működik. Antiforgery token nem kell hozzá.

> **Új elem: szűrőmodell**
>
> Az `Index` paraméterei elszaporodnának, ezért egy osztályba kerülnek. A modellkötés a query string értékeiből is ki tud tölteni egy objektumot, ugyanúgy név szerint, mint az űrlapnál. Ami nincs a címben, az az alapértékén marad.

**Működés:**

1. A szűrőmodell:

   ```csharp
   public class WorkshopFilter
   {
       public string? Search { get; set; }
       public int? CategoryId { get; set; }
       public int? MaxPrice { get; set; }
       public bool Beginners { get; set; }
   }
   ```

2. Az oldal nézetmodellje a szűrőt, a találatokat és a kategórialistát tartalmazza:

   ```csharp
   public class WorkshopListViewModel
   {
       public required WorkshopFilter Filter { get; set; }
       public List<Workshop> Workshops { get; set; } = [];
       public int TotalCount { get; set; }
       public List<SelectListItem> Categories { get; set; } = [];
   }
   ```

3. Az `Index` eddig is darabonként rakta össze a lekérdezést, most két új feltétel jön hozzá:

   ```csharp
   public async Task<IActionResult> Index(WorkshopFilter filter)
   {
       IQueryable<Workshop> query = context.Workshops
           .Include(w => w.Category)
           .Where(w => w.StartsAt >= DateTime.Now);
       if (!string.IsNullOrWhiteSpace(filter.Search))
       {
           string search = filter.Search.Trim();
           query = query.Where(w => w.Title.Contains(search)
               || w.Description.Contains(search));
       }
       if (filter.CategoryId is not null)
       {
           query = query.Where(w => w.CategoryId == filter.CategoryId);
       }
       // … MaxPrice és Beginners, mint eddig
   ```

   A végén a nézetmodellt adod át; a kategóriákat a 4. fejezet `LoadCategoriesAsync` metódusa tölti be.
4. A naptárnak is ugyanez a táblázat kell, de szűrősáv nélkül. Tedd át a táblázatot a `_WorkshopTable.cshtml` részleges nézetbe (modellje: `List<Workshop>`), és készíts külön `Calendar.cshtml`-t:

   ```cshtml
   @model List<Workshop>
   @{
       ViewData["Title"] = ViewData["Heading"];
   }

   <h1>@ViewData["Heading"]</h1>
   <p>Összesen @Model.Count foglalkozás.</p>

   <partial name="_WorkshopTable" />
   ```

   A `Calendar` action vége ezért ismét `return View(workshops);`.
5. A szűrősáv az `Index.cshtml` elejére kerül. A mezők neve a szűrőmodell tulajdonságaié:

   ```cshtml
   @model WorkshopListViewModel
   @{
       ViewData["Title"] = "Foglalkozások";
       WorkshopFilter filter = Model.Filter;
   }

   <h1>Foglalkozások</h1>

   <form method="get" asp-action="Index" class="row g-2 align-items-end mb-3">
       <div class="col-md-4">
           <label for="search" class="form-label">Keresés</label>
           <input type="search" id="search" name="search" value="@filter.Search" class="form-control" />
       </div>
       <div class="col-md-3">
           <label for="categoryId" class="form-label">Kategória</label>
           <select id="categoryId" name="categoryId" asp-for="Filter.CategoryId"
                   asp-items="Model.Categories" class="form-select">
               <option value="">Mind</option>
           </select>
       </div>
   ```

   Az űrlap vége a legmagasabb ár, a jelölőnégyzet és a két gomb:

   ```cshtml
       @* maxPrice: type="number", col-md-2 *@
       <div class="col-md-3">
           <div class="form-check">
               <input type="checkbox" id="beginners" name="beginners" value="true"
                      checked="@filter.Beginners" class="form-check-input" />
               <label for="beginners" class="form-check-label">Kezdőknek</label>
           </div>
           <button type="submit" class="btn btn-primary btn-sm">Szűrés</button>
           <a asp-action="Index" class="btn btn-link btn-sm">Alaphelyzet</a>
       </div>
   </form>
   ```

   Itt a `name` kézzel van megadva: az `asp-for="Filter.Search"` a `Filter.Search` nevet adná, és a cím `?Filter.Search=fest` lenne. A `select` mégis kap `asp-for`-t, mert az választja ki a mostani értéket.
6. Ha nincs találat, üres táblázat helyett üzenet jelenjen meg (`alert alert-info`): „Nincs a feltételeknek megfelelő foglalkozás.” A találatok száma legyen a lista fölött: „13 találat.”

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Keresés: `fest` | 2 találat: Bögre festése, Batikolás (a leírásában van „festünk”) |
| Keresés: `FEST` | ugyanaz a 2: az SQL Server összehasonlítása nem érzékeny a kis- és nagybetűre |
| Keresés: `festes` | 0 találat, az üzenettel: az ékezet viszont számít |
| Kategória: Kerámia | 3 találat, és a listában a Kerámia marad kiválasztva |
| Kategória: Üveg | 0 találat (az egyetlen üveges foglalkozás már elmúlt) |
| Legfeljebb 7000, kezdőknek | 5 találat |
| Keresés: `' OR 1=1 --` | 0 találat: a beírt szöveg paraméterként megy az adatbázishoz, nem az SQL része |
| Másold a címet egy másik böngészőablakba | ugyanaz a szűrt lista |

---

## 6.2 Rendezés

**Cél:** a lista rendezhető kezdés, cím és ár szerint, és a rendezés közben a szűrés megmarad.

> **Új elem: a mostani állapot továbbadása**
>
> A rendezőlinknek a teljes szűrést tartalmaznia kell, különben a kattintás elveszítené a keresést. Az `asp-all-route-data` egy szótárat fogad: minden párjából egy query string paraméter lesz, a `null` értékűek kimaradnak.

**Működés:**

1. A `WorkshopFilter` kap egy `Sort` tulajdonságot (`string?`), és egy metódust, amely a szótárat készíti. A lapszám a következő feladatban kell majd, de már most vedd fel (`public int PageNumber { get; set; } = 1;`).

   ```csharp
   // A mostani szűrés a linkekhez, egy-két értéket kicserélve.
   public Dictionary<string, string?> ToRoute(string? sort, int pageNumber)
   {
       return new Dictionary<string, string?>
       {
           ["search"] = Search,
           ["categoryId"] = CategoryId?.ToString(),
           ["maxPrice"] = MaxPrice?.ToString(),
           ["beginners"] = Beginners ? "true" : null,
           ["sort"] = sort,
           ["pageNumber"] = pageNumber == 1 ? null : pageNumber.ToString()
       };
   }
   ```

2. A rendezés a controllerben. Ismeretlen értéknél a kezdés szerinti sorrend marad:

   ```csharp
   query = filter.Sort switch
   {
       "title" => query.OrderBy(w => w.Title).ThenBy(w => w.Id),
       "price" => query.OrderBy(w => w.Price).ThenBy(w => w.Id),
       "price-desc" => query.OrderByDescending(w => w.Price).ThenBy(w => w.Id),
       _ => query.OrderBy(w => w.StartsAt).ThenBy(w => w.Id)
   };
   ```

   A `ThenBy` dönt az azonos című, árú vagy kezdésű foglalkozások között. Az `Id` minden sorban más, ezért a sorrend mindig egyértelmű. Nélküle esetleges lenne, és lapozásnál ugyanaz az elem két oldalon is megjelenhetne, egy másik pedig egyiken sem.
3. A linkek a táblázat fölé:

   ```cshtml
   <p>
       Rendezés:
       <a asp-action="Index" asp-all-route-data="filter.ToRoute(null, 1)">kezdés</a> ·
       <a asp-action="Index" asp-all-route-data="@filter.ToRoute("title", 1)">cím</a> ·
       <a asp-action="Index" asp-all-route-data="@filter.ToRoute("price", 1)">legolcsóbb elöl</a> ·
       <a asp-action="Index" asp-all-route-data="@filter.ToRoute("price-desc", 1)">legdrágább elöl</a>
   </p>
   ```

4. Fordítva is gondolj rá: új keresésnél a rendezés maradjon meg. A keresőűrlapba egy rejtett mező: `<input type="hidden" name="sort" value="@filter.Sort" />`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Keresés: `fa`, kezdőknek, majd *legdrágább elöl* | `/workshops?search=fa&beginners=true&sort=price-desc`; Korongozás kezdőknek, Fakanál faragása, Szövés kereten |
| *cím* szerint az egész lista eleje | Batikolás, Bögre festése, Ékszerdoboz, Fakanál faragása |
| *legdrágább elöl*: a két 9500 Ft-os | a Korongozás kezdőknek (kisebb azonosító) van előbb, utána a Könyvkötés |
| `/workshops?sort=szin` | kezdés szerinti sorrend, nincs hiba |

---

## 6.3 Lapozás

**Cél:** egy oldalon öt foglalkozás, alul lapszámok.

> **Új elem: `Skip` és `Take`**
>
> A `Skip(5)` kihagyja az első öt sort, a `Take(5)` a következő ötöt kéri. Az SQL-ben ebből `OFFSET … ROWS FETCH NEXT … ROWS ONLY` lesz: csak az az öt sor jön át, amelyik kell. Csak rendezett lekérdezésnél van értelme.
>
> Az oldalak számához az összes találat száma is kell. Ez egy külön, gyors lekérdezés (`CountAsync`), ugyanazokkal a feltételekkel.

**Működés:**

1. A nézetmodellbe: `public int PageCount { get; set; }`. A controllerbe egy konstans: `private const int PageSize = 5;`.
2. A feltételek után, a rendezés előtt:

   ```csharp
   int totalCount = await query.CountAsync();
   int pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
   filter.PageNumber = Math.Clamp(filter.PageNumber, 1, pageCount);
   ```

   A `(double)` nélkül egész osztás lenne: 13 / 5 = 2. A `Math.Clamp` a határok közé szorítja a lapszámot, mert a címben bármi állhat, például −1 vagy 99.
3. Végül a nézetmodell:

   ```csharp
   WorkshopListViewModel model = new()
   {
       Filter = filter,
       Workshops = await query
           .Skip((filter.PageNumber - 1) * PageSize)
           .Take(PageSize)
           .ToListAsync(),
       TotalCount = totalCount,
       PageCount = pageCount,
       Categories = await LoadCategoriesAsync()
   };
   return View(model);
   ```

4. A lapszámok az oldal alján:

   ```cshtml
   @if (Model.PageCount > 1)
   {
       <nav aria-label="Lapozás">
           <ul class="pagination">
               @for (int i = 1; i <= Model.PageCount; i++)
               {
                   <li class="page-item @(i == filter.PageNumber ? "active" : "")">
                       <a class="page-link" asp-action="Index"
                          asp-all-route-data="filter.ToRoute(filter.Sort, i)">@i</a>
                   </li>
               }
           </ul>
       </nav>
   }
   ```

**Képernyőkép:** a szűrt lista első oldala (a felső kategóriasor a 6.4 feladatban készül).

<p class="figure"><img class="shot" src="img/web_filter.png" alt="Foglalkozások: szűrősáv, rendezőlinkek, öt sor, alul lapszámok" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `/workshops` cím | „13 találat.”, öt sor, alul 1 2 3 |
| A 3. oldal | Origami estek, Batikolás, Ékszerdoboz |
| `/workshops?pageNumber=99` és `?pageNumber=-1` | az utolsó, illetve az első oldal, hiba nélkül |
| Kezdőknek, *legolcsóbb elöl*, 2. oldal | `/workshops?beginners=true&sort=price&pageNumber=2`; Szövés kereten, Fakanál faragása, Korongozás kezdőknek |
| Ugyanitt új keresés: `a` | a rendezés megmarad, és újra az első oldal látszik |
| Kerámia | 3 találat, nincsenek lapszámok |
| A konzolablakban az SQL | egy `SELECT COUNT(*)`, és egy `OFFSET … FETCH NEXT` |

---

## 6.4 View component: menü minden oldalon

**Cél:** a fejléc alatt minden oldalon ott vannak a kategóriák, a közelgő foglalkozásaik számával.

> **Új elem: view component**
>
> A layout minden oldalhoz tartozik, de nincs saját controllere. Honnan kapná a kategóriákat? Ha minden action betöltené, mindenhová bemásolnád ugyanazt. A **view component** egy kis önálló egység: osztály, amely lekérdez, és egy nézet, amely megjelenít.
>
> | | Részleges nézet | View component |
> |---|---|---|
> | Honnan kapja az adatot? | attól a nézettől, amelyik hívja | saját maga kérdezi le |
> | Mikor jó? | ismétlődő HTML: kártya, táblázat, űrlapmezők | önálló doboz: menü, kosár, „legújabbak” |

**Működés:**

1. A `CategoryListItem` kap egy `int Id` tulajdonságot, ezután lehet belőle link.
2. Új mappa: `ViewComponents`. Az osztály neve `ViewComponent`-re végződik, a metódusa `InvokeAsync`:

   ```csharp
   public class CategoryMenuViewComponent(ApplicationDbContext context) : ViewComponent
   {
       public async Task<IViewComponentResult> InvokeAsync()
       {
           List<CategoryListItem> categories = await context.Categories
               .Select(c => new CategoryListItem
               {
                   Id = c.Id,
                   Name = c.Name,
                   WorkshopCount = c.Workshops
                       .Count(w => w.StartsAt >= DateTime.Now)
               })
               .Where(c => c.WorkshopCount > 0)
               .OrderBy(c => c.Name)
               .ToListAsync();
           return View(categories);
       }
   }
   ```

3. A nézet helye kötött: `Views/Shared/Components/CategoryMenu/Default.cshtml`.

   ```cshtml
   @model List<CategoryListItem>

   <nav class="small mb-3" aria-label="Kategóriák">
       @foreach (CategoryListItem category in Model)
       {
           <a asp-controller="Workshops" asp-action="Index" asp-route-categoryId="@category.Id"
              class="me-3">@category.Name (@category.WorkshopCount)</a>
       }
   </nav>
   ```

4. A `_ViewImports.cshtml` végére: `@addTagHelper *, WorkshopWeb` (a projekt neve). A layoutban a `</header>` után:

   ```cshtml
   <div class="container">
       <vc:category-menu></vc:category-menu>
   </div>
   ```

   Az elem neve az osztálynévből lesz, kisbetűvel, kötőjelekkel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Bármelyik oldal | a menü alatt: Fa (3), Kerámia (3), Papír (3), Textil (4); az Üveg nincs köztük |
| *Fa (3)* | `/workshops?categoryId=3`: Fakanál faragása, Madáretető építése, Ékszerdoboz |
| Az `@addTagHelper` sor nélkül | a `<vc:category-menu>` változatlanul kerül a HTML-be, a böngésző nem jelenít meg semmit |

> **Jó tudni:** ez a menü minden oldalletöltéskor lekérdez az adatbázisból, pedig ritkán változik. A 12. fejezetben megoldod, hogy percenként egyszer elég legyen.

---

## Mi a hiba?

**A)** `List<Workshop> all = await context.Workshops.ToListAsync();`, utána `all.Where(w => w.Title.Contains(search))`. A `fest` keresés jó, a `Fest` semmit nem talál, pedig eddig mindkettő működött. Mi változott?

**B)** A lapozás `query.Skip(5).Take(5)`, de a rendezés kimaradt. Az oldal működik, a konzolablakban viszont ez áll: `The query uses a row limiting operator ('Skip'/'Take') without an 'OrderBy' operator. This may lead to unpredictable results.`

**C)** `totalCount / PageSize` az oldalak száma. 13 elemnél melyik foglalkozások nem érhetők el?

**D)** A `CountAsync` a `Skip` és a `Take` után áll. Mennyi lesz az értéke, és mi látszik az oldalon?

**E)** A lapszám linkje: `<a href="/workshops?pageNumber=2">2</a>`. Mikor hibás?

**F)** A `Math.Clamp` sor hiányzik, a cím: `/workshops?pageNumber=-1`. Mit válaszol az SQL Server?

## Gyakorló feladatok

1. **Előző, következő.** A lapszámok elé és után egy-egy nyíl. Az első oldalon az *Előző*, az utolsón a *Következő* legyen letiltva (`disabled` osztály).
2. **Időszak.** A szűrősávba két dátummező: *Ettől* és *Eddig* (`DateOnly?`). Az *Eddig* napja is számítson bele. A szűrést a linkek is vigyék tovább.
3. **Aktív szűrők.** A találatok száma mellett jelenjen meg, mi alapján szűrünk („Kerámia”, „legfeljebb 7 000 Ft”), mindegyik mellett egy × link, amely csak azt az egyet veszi le.
4. **Következő foglalkozás doboz.** View component, amely a legközelebbi foglalkozást mutatja, és paraméterként egy kategória-azonosítót is kaphat: `<vc:next-workshop category-id="1">`. Az elhagyható paraméternek alapérték is kell (`int? categoryId = null`): nélküle az attribútum nélküli `<vc:next-workshop>` változatlanul a HTML-be kerül, hibaüzenet nélkül.

> **Vizsgaszemmel.** A keresés és a lapozás a vizsgaremekben is jól jön. Tudd megmutatni, hogy a szűrés az adatbázisban fut, nem a memóriában: ehhez elég a konzolablakban a lefutó SQL.

---

# 07 – JavaScript az oldalban

| | |
|---|---|
| **Témakör** | mikor kell JavaScript egy szerveroldali alkalmazásban; `fetch` és a controller; törlés oldalváltás nélkül; antiforgery token fejlécben; HTML-részlet lekérése (`PartialView`); keresés gépelés közben; JSON action, javaslatok; `textContent` és XSS |
| **Előfeltétel** | 04. és 06. fejezet; JavaScript: DOM, eseménykezelés, `fetch`, `async`/`await` |
| **Emlékeztető** | MDN: [A `fetch` használata](https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch), [`dataset`](https://developer.mozilla.org/docs/Web/API/HTMLElement/dataset), [`FormData`](https://developer.mozilla.org/docs/Web/API/FormData) |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH07`](samples/CH07): a fejezet végi állapot; innen indulsz: [`CH06`](samples/CH06) |

Eddig minden kattintás új oldalt töltött be. Ez a legtöbb helyen jó: egyszerű, a *Vissza* gomb működik, a címek elküldhetők. Néhány ponton viszont zavaró. Ha tíz foglalkozást törölsz, tízszer kell a megerősítő oldalra menned és vissza; keresésnél pedig jó lenne gépelés közben látni a találatokat.

A fejezetben az oldal szerveroldali marad, és csak ott kap JavaScriptet, ahol az számít. A három feladat három különböző választ kér a szervertől:

| Feladat | Mit kér a JavaScript? | Mit ad az action? |
|---|---|---|
| 7.1 Törlés a listából | „töröld a 3-ast” | tartalom nélküli válasz, csak státuszkód |
| 7.2 Keresés gépelés közben | „add a találatokat” | kész HTML-részlet |
| 7.3 Javaslatok | „add a címeket” | JSON |

**Olvasnivaló a fejezethez:** [Prevent Cross-Site Request Forgery, JavaScript](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 7.1 Törlés a listából

**Cél:** a táblázat minden sorában *Törlés* gomb; megerősítés után a sor eltűnik, az oldal nem töltődik újra.

> **Új elem: adat átadása a JavaScriptnek**
>
> A címet és a foglalkozás nevét a szerver írja a gombra, `data-` attribútumokba. A JavaScript a `dataset`-ből olvassa ki: a `data-delete-url` ott `deleteUrl`. Így a JavaScript-fájlban nem kell összerakni a címet, és a Razor kódolja a különleges karaktereket.
>
> Az `@Url.Action("Remove", new { id = workshop.Id })` ugyanazt a címet adja, mint az `asp-action` és az `asp-route-id`, csak szövegként.

> **Új elem: token a `fetch` kérésben**
>
> A 4. fejezetben bekapcsolt védelem a `DELETE` kérésre is érvényes. Itt nincs űrlap, amely a tokent magával vinné, ezért te teszed a kérés `RequestVerificationToken` fejlécébe. A tokent a `@Html.AntiForgeryToken()` írja rejtett mezőként az oldalra.

**Működés:**

1. Új action a controllerben. A `NoContent()` válasza 204: „kész, nincs mit mutatnom”.

   ```csharp
   // DELETE: /workshops/remove/3 (a listából, JavaScripttel)
   [HttpDelete]
   public async Task<IActionResult> Remove(int id)
   {
       Workshop? workshop = await context.Workshops.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       context.Workshops.Remove(workshop);
       await context.SaveChangesAsync();
       return NoContent();
   }
   ```

2. A `_WorkshopTable.cshtml` új oszlopa:

   ```cshtml
   <td class="text-end">
       <button type="button" class="btn btn-outline-danger btn-sm"
               data-delete-url="@Url.Action("Remove", new { id = workshop.Id })"
               data-title="@workshop.Title">Törlés</button>
   </td>
   ```

3. Az üzenetek helye a layoutban legyen állandó, hogy a JavaScript is írhasson bele:

   ```cshtml
   <div id="messages">
       @if (TempData["Message"] is string message)
       {
           <div class="alert alert-success">@message</div>
       }
   </div>
   ```

4. Új fájl: `wwwroot/js/workshops.js`.

   ```js
   function showMessage(text, type = "success") {
       const box = document.createElement("div");
       box.className = `alert alert-${type}`;
       box.textContent = text;
       document.querySelector("#messages").replaceChildren(box);
   }

   document.addEventListener("click", async (event) => {
       const button = event.target.closest("[data-delete-url]");
       if (!button || !confirm(`Biztosan törlöd: ${button.dataset.title}?`)) {
           return;
       }
       const token = document.querySelector("[name=__RequestVerificationToken]").value;
       const response = await fetch(button.dataset.deleteUrl, {
           method: "DELETE",
           headers: { RequestVerificationToken: token }
       });
       if (!response.ok) {
           showMessage(`A törlés nem sikerült (${response.status}).`, "danger");
           return;
       }
       showMessage(`Törölve: ${button.dataset.title}.`);
       button.closest("tr").remove();
   });
   ```

   Az eseménykezelő az egész dokumentumon van, nem a gombokon. Így a később betöltött sorok gombjai is működnek: erre a következő feladatban lesz szükség.
5. Az `Index.cshtml` és a `Calendar.cshtml` végére:

   ```cshtml
   @Html.AntiForgeryToken()

   @section Scripts {
       <script src="~/js/workshops.js" asp-append-version="true"></script>
   }
   ```

   Az `asp-append-version` a fájl tartalmából számolt kódot fűz a címhez. Ha a fájl változik, a cím is, így a böngésző nem a régi, eltárolt változatot futtatja.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Vegyél fel egy Gyertyaöntés foglalkozást, a listában *Törlés*, a kérdésnél *Mégse* | nem történik semmi |
| *Törlés*, *OK* | a sor eltűnik, fölül „Törölve: Gyertyaöntés.” |
| F12, *Network* | egy `DELETE /workshops/remove/…`, 204; új oldal nem töltődött be |
| Két böngészőfülön ugyanaz a lista; az egyikben törölsz, utána a másikban is ugyanazt | a másodikban piros sáv: „A törlés nem sikerült (404).” |
| Vedd ki a `headers` sort | 400: hiányzik a token (utána írd vissza) |

---

## 7.2 Keresés gépelés közben

**Cél:** a lista a szűrősáv változtatásakor magától frissül, gombnyomás nélkül.

> **Új elem: `PartialView`**
>
> A találatok HTML-je már megvan a szerveren, nem érdemes JavaScriptben újra megírni. A `PartialView("_WorkshopList", model)` egy nézetet layout nélkül ad vissza, a JavaScript pedig a kapott HTML-t egy meglévő elembe teszi. Az oldal többi része, a kurzor és a fókusz a helyén marad.

> **Új elem: késleltetés (debounce)**
>
> Minden billentyűleütésnél kérést küldeni pazarlás. A megoldás egy időzítő: minden leütés újraindítja, és csak akkor fut le, ha 300 ezredmásodpercig nem történt semmi.

**Működés:**

1. A nézetet vágd ketté: a találatok száma, a rendezőlinkek, a táblázat és a lapozó az új `_WorkshopList.cshtml`-be kerül (modellje: `WorkshopListViewModel`). Az `Index.cshtml`-ben a helyén ez marad:

   ```cshtml
   <div id="results">
       <partial name="_WorkshopList" />
   </div>
   ```

   A keresőűrlap kapjon azonosítót: `id="filterForm"`.
2. A controllerben az `Index` törzse átkerül egy `LoadListAsync` metódusba, és két action használja:

   ```csharp
   public async Task<IActionResult> Index(WorkshopFilter filter)
   {
       return View(await LoadListAsync(filter));
   }

   // GET: /workshops/results?search=fest: csak a találatok, layout nélkül
   public async Task<IActionResult> Results(WorkshopFilter filter)
   {
       return PartialView("_WorkshopList", await LoadListAsync(filter));
   }
   ```

3. A JavaScript:

   ```js
   const results = document.querySelector("#results");
   const form = document.querySelector("#filterForm");

   async function loadResults(query) {
       const response = await fetch(`/workshops/results${query}`);
       if (response.ok) {
           results.innerHTML = await response.text();
       }
   }

   let timer;

   form?.addEventListener("input", () => {
       clearTimeout(timer);
       timer = setTimeout(async () => {
           const query = `?${new URLSearchParams(new FormData(form))}`;
           history.replaceState(null, "", query);
           await loadResults(query);
       }, 300);
   });
   ```

   A `FormData` az űrlap mezőiből, az `URLSearchParams` ezekből query stringet készít. A `history.replaceState` a címsorba is beírja, így a cím továbbra is elküldhető. A `form?.` miatt a naptár oldalán, ahol nincs űrlap, nem lesz hiba.
4. A törlés végén a sor eltávolítása helyett frissítsd a listát, ha van: így a találatok száma és a lapozó is jó lesz.

   ```js
   if (results) {
       await loadResults(location.search);
   } else {
       button.closest("tr").remove();
   }
   ```

5. A *Szűrés* gomb maradjon meg: JavaScript nélkül is használható az oldal, és a billentyűzettel kereső is rányomhat az Enterre.

**Képernyőkép:** a lista a `fest` begépelése után.

<p class="figure"><img class="shot" src="img/web_live_search.png" alt="Foglalkozások: a keresőben a fest szó, alatta két találat, soronként Törlés gombbal" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A keresőbe gyorsan: `fest` | 2 találat; a *Network* lapon egyetlen `results?search=fest…` kérés, nem négy |
| A kategóriánál Textil | rögtön 1 találat: Batikolás |
| A címsor | követi a szűrést; F5 után ugyanaz a lista |
| A `/workshops/results?search=fest` cím közvetlenül | csak a lista, menü és formázás nélkül |
| Új foglalkozás felvétele után törlés a szűrt listából | a sor eltűnik, a találatok száma is csökken |

---

## 7.3 Javaslatok JSON-ból

**Cél:** a kereső gépelés közben foglalkozáscímeket ajánl.

> **Új elem: JSON action**
>
> A javaslatokhoz nem HTML kell, hanem adat. A `Json(titles)` a listából JSON-t készít. Két-három ilyen action természetes egy MVC-alkalmazásban. Ha viszont egy telefonos alkalmazás vagy más program is használná az adatokat, annak külön API-t érdemes írni: erről szól a [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026).

**Működés:**

1. Az action. Legfeljebb öt címet ad, és üres keresésre üres listát:

   ```csharp
   // GET: /workshops/suggest?term=kor
   public async Task<IActionResult> Suggest(string? term)
   {
       if (string.IsNullOrWhiteSpace(term))
       {
           return Json(new List<string>());
       }
       List<string> titles = await context.Workshops
           .Where(w => w.StartsAt >= DateTime.Now && w.Title.Contains(term))
           .Select(w => w.Title)
           .Distinct()
           .OrderBy(title => title)
           .Take(5)
           .ToListAsync();
       return Json(titles);
   }
   ```

2. A keresőmező mellé egy üres `datalist`; a böngésző ebből kínál fel:

   ```cshtml
   <input type="search" id="search" name="search" value="@filter.Search"
          list="suggestions" autocomplete="off" class="form-control" />
   <datalist id="suggestions"></datalist>
   ```

3. A JavaScript, amelyet az időzítő a `loadResults` után hív meg:

   ```js
   async function loadSuggestions(term) {
       const response = await fetch(`/workshops/suggest?term=${encodeURIComponent(term)}`);
       if (!response.ok) {
           return;
       }
       const titles = await response.json();
       const options = titles.map((title) => new Option(title, title));
       document.querySelector("#suggestions").replaceChildren(...options);
   }
   ```

   ```js
   await loadSuggestions(form.elements.search.value);
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/workshops/suggest?term=k` | JSON-tömb öt címmel, ábécérendben; az elsők: Batikolás, Ékszerdoboz |
| `/workshops/suggest` | `[]` |
| A keresőbe: `fest` | a javaslat: Bögre festése (a Batikolásnak csak a leírásában van „fest”) |

> **Figyeld meg:** a szerver az ékezetes betűket `\u00E1` alakban küldi. Ez szabályos JSON, a `response.json()` visszaalakítja.

> **Jó tudni: `textContent` vagy `innerHTML`?**
>
> A foglalkozás címét valaki begépelte. Ha `innerHTML`-lel tennéd az oldalra, egy `<img src=x onerror=…>` cím a látogató böngészőjében kódot futtatna (XSS, cross-site scripting). A `textContent` és a `new Option(…)` a szöveget szövegként kezeli. A `results.innerHTML = …` azért rendben van, mert azt a HTML-t a Razor állította elő, és minden `@` jellel kiírt értéket kódolt. Vegyél fel egy `Gyertya <b>öntés</b>` című foglalkozást, és nézd meg, hogyan jelenik meg a listában, a kérdésben és az üzenetben.

> **Háttér: jQuery**
>
> A régebbi leírásokban a `fetch` helyén `$.ajax(…)`, a `querySelector` helyén `$("…")` áll. A jQuery 2006-ban jelent meg, amikor a böngészők még sok mindent másképp tudtak, és ő tüntette el a különbségeket. Mára ezek a képességek a böngészőkbe kerültek, új kódhoz ritkán kell. A sablonban azért van benne, mert az űrlapok böngészőbeli ellenőrzése (5.4) erre épül.

---

## Mi a hiba?

**A)** A törlés eseménykezelője így készült: `document.querySelectorAll("[data-delete-url]").forEach(b => b.addEventListener("click", …))`. Az oldal betöltése után működik, keresés után nem. Miért?

**B)** A `fetch` után nincs `if (!response.ok)`. Mit lát a felhasználó, ha a szerver 404-et vagy 500-at válaszol?

**C)** `box.innerHTML = "Törölve: " + button.dataset.title;` Mi történik a `<b>` jelet tartalmazó címmel, és mi lehet ennél rosszabb?

**D)** A `Results` action vége: `return View("_WorkshopList", model);`. Mi jelenik meg a találatok helyén?

**E)** A felhasználó begépeli: `fe`, vár, majd folytatja: `fest`. A `fe` válasza lassabb, és később érkezik meg, mint a `fest`-é. Mi látszik a listában? Keress rá az `AbortController` osztályra.

**F)** A törlés után a felső kategóriamenüben még a régi szám áll. Miért, és mikor frissül?

## Gyakorló feladatok

1. **Kezdőknek kapcsoló.** A táblázat „kezdőknek” jelvénye legyen gomb: kattintásra a szerver megfordítja az értéket (`POST`, tokennel), és csak ez a jelvény változik meg. A másik állapotnak is legyen jelvénye (például „haladóknak”), különben nincs mire visszakattintani.
2. **Hátralévő karakterek.** Az űrlap leírás mezője alatt számláló: „még 850 karakter”. A határt a mező `maxlength` vagy `data-val-length-max` attribútumából olvasd ki. Próbáld ki ezer karakterrel, köztük néhány sortöréssel: a számláló szerint belefér, a szerver mégis visszautasítja. Miért?
3. **Betöltés jelzése.** Lassú válasznál a lista halványuljon el (`opacity`), amíg az új meg nem jön. Próbáld ki a *Network* lap *Slow 3G* beállításával.
4. **Végtelen lista.** A lapszámok helyett egy *Továbbiak* gomb, amely a következő öt sort a táblázat végéhez fűzi. Milyen HTML-t kell ehhez visszaadnia a szervernek, és mikor kell a gombnak eltűnnie?

> **Vizsgaszemmel.** Ha egy művelet JavaScripttel megy, mutasd meg a hibaágát is: mi látszik, ha a szerver nem válaszol. (F12, *Network*, *Offline*: a mostani kódunk ilyenkor hallgat. Egészítsd ki `try`–`catch`-csel.)

---

# 08 – Rétegek, hibakezelés, naplózás

| | |
|---|---|
| **Témakör** | szolgáltatásréteg, `AddScoped`; a hibák visszaadása a controllernek; saját 404-es és hibaoldal; fejlesztői és éles környezet; `ILogger`, naplószintek; egyszerre szerkesztő felhasználók (`[Timestamp]`, `DbUpdateConcurrencyException`) |
| **Előfeltétel** | 03–07. fejezet |
| **Emlékeztető** | a service réteg és a naplózás részletesebben: [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026), 7. fejezet |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH08`](samples/CH08): a fejezet végi állapot; innen indulsz: [`CH07`](samples/CH07) |

Az alkalmazás működik, de a `WorkshopsController` közel háromszáz sorosra nőtt: lekérdez, ellenőriz, ment, átirányít. A fejezetben semmi új nem jelenik meg az oldalakon, a kód mégis sokat javul: könnyebben olvasható, a hibák érthető oldalt kapnak, és ami történt, annak nyoma marad.

**Olvasnivaló a fejezethez:** [Dependency injection in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0) és [Handle errors in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 8.1 Szolgáltatásréteg

**Cél:** a controller csak a kéréssel és a válasszal foglalkozik, minden más a `WorkshopService` osztályba kerül.

> **Új elem: mi hová való?**
>
> | Kérdés | Hol a helye? |
> |---|---|
> | Melyik cím, milyen paraméter, melyik nézet, átirányítás, `TempData`, `ModelState` | controller |
> | Mit kell lekérdezni, milyen szabály érvényes, mit kell menteni | szolgáltatás (service) |
> | Hogyan néz ki | nézet |
>
> Egyszerű próba: ha holnap a weboldal mellé egy API vagy egy parancssoros eszköz is készül, melyik sorokra lenne szükség ott is? Azok a szolgáltatásba valók.

> **Új elem: `AddScoped`**
>
> A szolgáltatást ugyanúgy a konstruktorban kéred, mint eddig a contextet, ezért be kell jegyezni a `Program.cs`-ben: `builder.Services.AddScoped<WorkshopService>();`. A **scoped** élettartam azt jelenti, hogy egy kérésen belül mindenki ugyanazt a példányt kapja, a következő kérés pedig újat. Amelyik osztály contextet használ, annak ez a megfelelő.

**Működés:**

1. Új mappa: `Services`, benne:

   ```csharp
   public class WorkshopService(
       ApplicationDbContext context, ILogger<WorkshopService> logger)
   {
       private const int PageSize = 5;
       // …
   }
   ```

   A `logger` a 8.3 feladatban kap szerepet.
2. Költöztesd át a metódusokat. A törzsük nem változik, csak a nevük és az, amit visszaadnak:

   | A controllerben volt | A szolgáltatásban |
   |---|---|
   | `LoadListAsync(filter)` | `Task<WorkshopListViewModel> GetListAsync(WorkshopFilter filter)` |
   | a `Calendar` lekérdezése | `Task<List<Workshop>> GetMonthAsync(DateTime firstDay)` |
   | a kezdőlap modellje (`HomeController`) | `Task<HomeViewModel> GetHomeAsync()` |
   | a `Details`, `Edit`, `Delete` keresése | `Task<Workshop?> FindAsync(int id)`; `null`, ha nincs ilyen |
   | a `Next` keresése | `Task<Workshop?> FindNextAsync()` |
   | a `Suggest` lekérdezése | `Task<List<string>> SuggestAsync(string term)` |
   | `LoadCategoriesAsync()` | `Task<List<SelectListItem>> GetCategoryItemsAsync()` |
   | mentés, módosítás, törlés | `CreateAsync(form)`, `UpdateAsync(workshop, form)`, `DeleteAsync(workshop)` |

3. A szabályok ellenőrzése a `ModelState`-be írt, az viszont a controlleré. A szolgáltatás ezért hibalistát ad vissza, és nem tudja, mi lesz belőle:

   ```csharp
   // Field: a hibás mező neve; üres, ha a hiba az egész űrlapé.
   public record FormError(string Field, string Message);
   ```

   ```csharp
   // Azok a szabályok, amelyekhez az adatbázis vagy az idő is kell.
   public async Task<List<FormError>> CheckAsync(
       WorkshopFormViewModel form, int? ownId = null)
   {
       List<FormError> errors = [];
       if (ownId is null && form.StartsAt < DateTime.Now)
       {
           errors.Add(new FormError(nameof(form.StartsAt),
               "Új foglalkozás nem kezdődhet a múltban."));
       }
       // … a kategória és az ismétlődés ellenőrzése ugyanígy
       return errors;
   }
   ```

4. A controller ennyi marad belőle:

   ```csharp
   // POST: /workshops/create
   [HttpPost]
   public async Task<IActionResult> Create(WorkshopFormViewModel form)
   {
       AddErrors(await workshopService.CheckAsync(form));
       if (!ModelState.IsValid)
       {
           return await ShowFormAsync(form);
       }
       Workshop workshop = await workshopService.CreateAsync(form);
       TempData["Message"] = "A foglalkozás felkerült a listára.";
       return RedirectToAction(nameof(Details), new { id = workshop.Id });
   }
   ```

   ```csharp
   private async Task<IActionResult> ShowFormAsync(WorkshopFormViewModel form)
   {
       form.Categories = await workshopService.GetCategoryItemsAsync();
       return View(form);
   }

   private void AddErrors(List<FormError> errors)
   {
       foreach (FormError error in errors)
       {
           ModelState.AddModelError(error.Field, error.Message);
       }
   }
   ```

   A `ShowFormAsync` a kategóriák betöltését is magára vállalja, így azt többé nem lehet elfelejteni.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A `WorkshopsController` `using` sorai között | nincs `Microsoft.EntityFrameworkCore` és `WorkshopWeb.Data` |
| Lista, keresés, lapozás, adatlap, felvétel, módosítás, törlés | minden úgy működik, mint eddig (menj végig a 4–7. fejezet Ellenőrizd-tábláin) |
| Vedd ki az `AddScoped` sort | `Unable to resolve service for type 'WorkshopWeb.Services.WorkshopService' …` (utána írd vissza) |

> **Jó tudni:** sok leírásban a szolgáltatáshoz interfész is tartozik (`IWorkshopService`). Akkor van haszna, ha több megvalósítása lehet, vagy tesztben helyettesíteni akarod. Itt egy megvalósítás van, és a tesztek (11. fejezet) a valódit használják, ezért interfész nélkül egyszerűbb.

> **Elmélet: vékony controller, és a három rövidítés**
>
> A controller a **web** nyelvét beszéli (cím, űrlap, átirányítás), a szolgáltatás a **kézművesházét** (foglalkozás, férőhely, szabály). A kettő közti határ akkor jó, ha a szolgáltatás kódjában nem szerepel sem a `ModelState`, sem a `HttpContext`. A túl kövér controllerről sokáig nem derül ki, hogy baj: működik. Akkor fáj, amikor ugyanaz a szabály egy második helyen is kell, és valaki átmásolja.
>
> Három fogalom, amelyet sokszor összekevernek:
>
> | Fogalom | Mit jelent? | Nálunk |
> |---|---|---|
> | **DI** (*dependency injection*) | az osztály **megkapja**, amire szüksége van, nem maga készíti | konstruktor-paraméter |
> | **DI-tároló** (*IoC container*) | aki elkészíti és átadja | `builder.Services` |
> | **DIP** (*dependency inversion*) | a szabályt tartalmazó kód ne függjön a technikai részlettől, csak egy interfésztől | még nem kellett; a II. rész 13.1 pontja |
>
> Ha a controllerben `new WorkshopService(…)` állna, tudnia kellene, miből épül fel a szolgáltatás. Holnap a szolgáltatásnak napló is kell, és minden helyet javíthatsz, ahol `new` áll. Tárolóval egyetlen sort sem.

---

## 8.2 Hibaoldalak

**Cél:** elírt címnél magyar „Nincs ilyen oldal”, váratlan hibánál pedig egy nyugodt hibaoldal azonosítóval.

> **Új elem: fejlesztői és éles környezet**
>
> Az `ASPNETCORE_ENVIRONMENT` környezeti változó mondja meg, hol fut az alkalmazás. A Visual Studióból indítva az értéke `Development` (a `Properties/launchSettings.json` állítja be), egy szerveren alapértelmezés szerint `Production`.
>
> Fejlesztés közben a részletes hibaoldal segít. Élesben ugyanez veszélyes: a támadó megtudja belőle a táblák nevét és a kód szerkezetét. Ezért van a `Program.cs`-ben az `if (!app.Environment.IsDevelopment())`.

> **Új elem: a két hibaoldal**
>
> | | Mikor? | Mi kapcsolja be? |
> |---|---|---|
> | Státuszoldal | egy action (vagy az útvonalválasztás) üres 4xx választ adott | `UseStatusCodePagesWithReExecute` |
> | Hibaoldal | kezeletlen kivétel történt | `UseExceptionHandler` |
>
> Mindkettő ugyanúgy dolgozik: a kérést újra lefuttatja egy másik címen, és annak a HTML-jét küldi el. A böngésző címsora és a státuszkód közben az eredeti marad.

**Működés:**

1. A `Program.cs`-ben a sablon `UseExceptionHandler` sora megmarad (`"/home/error"`), a blokk után pedig:

   ```csharp
   app.UseStatusCodePagesWithReExecute("/home/status/{0}");
   ```

2. A `HomeController`-be:

   ```csharp
   // Az üres hibaválaszok (404, 400 …) oldala.
   [Route("home/status/{code:int}")]
   [IgnoreAntiforgeryToken]
   public IActionResult Status(int code)
   {
       return View(code);
   }
   ```

   Miért kell az `[IgnoreAntiforgeryToken]`? Az újrafuttatott kérés megtartja a metódusát. Ha a hibát egy token nélküli `POST` okozta, a státuszoldal is `POST`-tal futna, és a védelem azt is elutasítaná.
3. A `Status.cshtml`:

   ```cshtml
   @model int
   @{
       (string title, string text) = Model switch
       {
           404 => ("Nincs ilyen oldal", "Lehet, hogy elírtad a címet, vagy a foglalkozást már törölték."),
           400 => ("Ezt a kérést nem tudjuk feldolgozni", "Töltsd be újra az oldalt, és próbáld meg még egyszer."),
           _ => ("Valami nem sikerült", $"A szerver válasza: {Model}.")
       };
       ViewData["Title"] = title;
   }

   <h1>@title</h1>
   <p>@text</p>
   <p><a asp-controller="Workshops" asp-action="Index">Foglalkozások</a></p>
   ```

4. A `Views/Shared/Error.cshtml` a kivételeké. Itt van egy csapda: a közös layoutban ott a kategóriamenü, amely adatbázist kérdez le. Ha épp az adatbázis nem elérhető, a hibaoldal is hibával állna le. Ezért saját, egyszerű keretet kap:

   ```cshtml
   @model ErrorViewModel
   @{
       // Saját, egyszerű keret: a közös layout adatbázist is használ,
       // és lehet, hogy éppen az a hiba oka.
       Layout = null;
   }
   <!DOCTYPE html>
   <html lang="hu">
   <head>
       <meta charset="utf-8" />
       <meta name="viewport" content="width=device-width, initial-scale=1.0" />
       <title>Hiba – Korong Kézművesház</title>
       <link rel="stylesheet" href="~/lib/bootstrap/dist/css/bootstrap.min.css" />
   </head>
   <body class="container py-5">
       <h1>Hoppá, ez most nem sikerült</h1>
       <p>A hibát feljegyeztük. Próbáld újra néhány perc múlva.</p>
       <p class="text-muted">Azonosító: <code>@Model.RequestId</code></p>
       <a href="/">Vissza a kezdőlapra</a>
   </body>
   </html>
   ```

5. Próbáld ki. Tedd a `Privacy` action elejére: `throw new InvalidOperationException("Próbahiba");`. Fejlesztés közben a részletes oldalt látod. A saját hibaoldalhoz a `UseExceptionHandler` sorát ideiglenesen vidd az `if` elé. A végén mindkettőt állítsd vissza.

**Képernyőkép:** a hibaoldal.

<p class="figure"><img class="shot" src="img/web_error.png" alt="Hibaoldal: Hoppá, ez most nem sikerült, alatta azonosító és link a kezdőlapra" width="480"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/nincs`, `/workshops/details/99`, `/workshops/calendar/2027/13` | „Nincs ilyen oldal” a közös kerettel; a *Network* lapon a státuszkód továbbra is 404 |
| `/home/privacy` a próbahibával | „Hoppá, ez most nem sikerült” és egy azonosító; a státuszkód 500 |
| Az űrlapból kitörölt token, *Mentés* | „Ezt a kérést nem tudjuk feldolgozni”, 400 |

> **Figyeld meg:** ha a környezetet `Production`-ra állítod, és úgy indítod a projektet, az oldalak formázás nélkül jelennek meg. A tömörített CSS-fájlok helyét az alkalmazás csak fejlesztői környezetben vagy a közzétett (publish) mappából indítva találja meg. Az éles működést a 12. fejezet közzétett változatán próbáld ki.

---

## 8.3 Naplózás

**Cél:** a naplóból kiderüljön, mikor mit vettek fel vagy töröltek, és egy hibaoldal azonosítója alapján megtaláld a hozzá tartozó hibát.

> **Új elem: `ILogger` és a szintek**
>
> A naplózót is a konstruktorban kéred: `ILogger<WorkshopService> logger`. A típus neve lesz a bejegyzés kategóriája.
>
> | Szint | Mire? |
> |---|---|
> | `LogDebug` | fejlesztés közbeni részletek |
> | `LogInformation` | rendes működés: „Új foglalkozás” |
> | `LogWarning` | szokatlan, de nem hiba |
> | `LogError` | egy művelet nem sikerült |
> | `LogCritical` | az egész alkalmazás bajban van |
>
> Az üzenetben kapcsos zárójeles nevek állnak, az értékek utána jönnek: `logger.LogInformation("Új foglalkozás: {Id}, {Title}", id, title)`. Ne `$"…"` szöveget adj át: így a naplózó külön is tudja tárolni az értékeket, és később kereshetsz rájuk.

**Működés:**

1. A szolgáltatásban:

   ```csharp
   public async Task DeleteAsync(Workshop workshop)
   {
       context.Workshops.Remove(workshop);
       await context.SaveChangesAsync();
       logger.LogWarning("Törölt foglalkozás: {Id}, {Title}",
           workshop.Id, workshop.Title);
   }
   ```

   A `CreateAsync` és az `UpdateAsync` végén `LogInformation`. A bejegyzés mindig a sikeres mentés után álljon.
2. A hibaoldal actionje a kérés címét és az azonosítót is feljegyzi:

   ```csharp
   // A kezeletlen kivételek oldala.
   [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
   [IgnoreAntiforgeryToken]
   public IActionResult Error()
   {
       string requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
       string? path = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
       logger.LogError("Hibaoldal: {Path}, azonosító: {RequestId}", path, requestId);
       return View(new ErrorViewModel { RequestId = requestId });
   }
   ```

3. Az, hogy mi látszik a naplóban, beállítás kérdése. Ha zavar a sok SQL, az `appsettings.Development.json` `LogLevel` részébe:

   ```json
   "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Vegyél fel egy foglalkozást | a konzolablakban `info: WorkshopWeb.Services.WorkshopService[0]`, alatta `Új foglalkozás: 15, Gyertyaöntés` (nálad más szám lehet) |
| Töröld a listából | `warn: …`, `Törölt foglalkozás: …` |
| A próbahiba oldala | a naplóban `Hibaoldal: /home/privacy, azonosító: 00-…`, ugyanazzal az azonosítóval, mint az oldalon; mellette a kivétel részletei |

> **Jó tudni:** naplóba soha ne kerüljön jelszó, token vagy fölösleges személyes adat. A naplófájlokat többen látják, mint az adatbázist.

---

## 8.4 Két szerkesztő egyszerre

**Cél:** ha ketten szerkesztik ugyanazt a foglalkozást, a második ne írja felül észrevétlenül az első munkáját.

Próbáld ki előbb a bajt: nyisd meg a `/workshops/edit/2` oldalt két böngészőfülön. Az elsőn írd át az árat, és mentsd. A másodikon, amely még a régi árat mutatja, írd át a férőhelyet, és mentsd. Az ár visszaállt a régire, és senki nem vett észre semmit.

> **Új elem: sorváltozat (`rowversion`)**
>
> Az SQL Server `rowversion` típusú oszlopa minden módosításkor új értéket kap. A `[Timestamp]` attribútumú `byte[]` tulajdonságból ilyen oszlop lesz, és az EF Core ezután minden `UPDATE` feltételébe beleírja: `WHERE Id = … AND Version = …`. Ha közben más módosított, a feltétel egy sort sem talál, és `DbUpdateConcurrencyException` keletkezik.
>
> Ezt **optimista** ütközéskezelésnek hívják: nem zárol semmit, abban bízik, hogy az ütközés ritka, de ha mégis megtörténik, észreveszi.

**Működés:**

1. A `Workshop` osztály vége:

   ```csharp
   // Az adatbázis minden módosításkor új értéket ad neki.
   [Timestamp]
   public byte[] Version { get; set; } = [];
   ```

   Migráció: `Add-Migration AddWorkshopVersion`, `Update-Database`.
2. Az űrlapnak emlékeznie kell, melyik változatot nyitotta meg. A `WorkshopFormViewModel`-be `public byte[]? Version { get; set; }`, a `GET Edit` kitölti (`Version = workshop.Version`), az `Edit.cshtml`-be pedig rejtett mező kerül:

   ```cshtml
   <input type="hidden" asp-for="Version" />
   ```

3. A mentés az űrlap változatához hasonlít, nem ahhoz, amit most olvastunk be:

   ```csharp
   // false, ha az űrlap megnyitása óta valaki más már módosította.
   public async Task<bool> UpdateAsync(Workshop workshop, WorkshopFormViewModel form)
   {
       CopyForm(form, workshop);
       context.Entry(workshop).Property(w => w.Version).OriginalValue = form.Version ?? [];
       try
       {
           await context.SaveChangesAsync();
       }
       catch (DbUpdateConcurrencyException)
       {
           logger.LogInformation("Ütköző módosítás: {Id}", workshop.Id);
           return false;
       }
       logger.LogInformation("Módosított foglalkozás: {Id}", workshop.Id);
       return true;
   }
   ```

4. A controller az űrlapon jelzi:

   ```csharp
   if (!await workshopService.UpdateAsync(workshop, form))
   {
       ModelState.AddModelError("",
           "Közben valaki más is módosította ezt a foglalkozást. "
           + "Nyisd meg újra a szerkesztést, és nézd meg az új adatokat.");
       return await ShowFormAsync(form);
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az előbbi próba: két fül, az elsőn az ár, a másodikon a férőhely | az első mentés sikerül; a második fülön piros sáv: „Közben valaki más is módosította ezt a foglalkozást. …” |
| A második fülön újra *Mentés* | ugyanaz az üzenet |
| A második fülön az oldal újranyitása, módosítás, *Mentés* | az új ár látszik az űrlapon, és a mentés sikerül |

**Továbbfejlesztési lehetőségek:**

- Az üzenet alatt jelenjen meg, mit írt be a másik: a mostani adatok a mezők mellett, halványan.

---

## Mi a hiba?

**A)** A szolgáltatás bejegyzése: `AddSingleton<WorkshopService>()`. Indításkor: `Cannot consume scoped service 'ApplicationDbContext' from singleton 'WorkshopService'.` Mit jelent ez, és miért véd meg egy nagyobb bajtól?

**B)** `catch (Exception) { }` a `SaveChangesAsync` körül, „hogy ne legyen hibaoldal”. Mit lát a felhasználó, ha a mentés nem sikerült?

**C)** `logger.LogInformation($"Új foglalkozás: {workshop.Title}");` Működik. Mit veszítesz vele?

**D)** Az `UpdateAsync`-ből hiányzik az `OriginalValue` sora. Az ütközést többé nem veszi észre. Miért, hiszen a `[Timestamp]` ott van?

**E)** A hibaoldalon ez áll: `@exception.Message`. Kinek jó ez, és kinek nem kellene látnia?

## Gyakorló feladatok

1. **CategoryService.** A `CategoriesController` és a 4–5. fejezetben készített kategóriaűrlapok logikája is kerüljön szolgáltatásba.
2. **Hibaoldal-válogatás.** A 404-es oldal ajánljon három közelgő foglalkozást. Mire kell vigyázni, ha épp az adatbázis nem elérhető? (Segítség: ezen az oldalon nem csak az ajánlat kérdez le adatot.)
3. **Napló fájlba.** Nézz utána, hogyan lehet az ASP.NET Core naplóját fájlba írni (például a `Serilog.AspNetCore` csomag `10.` kezdetű verziójával). Milyen szinttől érdemes?
4. **Ütközés törlésnél.** Az egyik fülön megnyitod a szerkesztést, a másikon törlöd a foglalkozást. Mit lát, aki az elsőn ment? Elég jó ez így?

> **Vizsgaszemmel.** A hibakezelést mutasd is be: írj el egy címet, és legyen kész a válaszod arra, mi történik élesben egy váratlan kivételnél. A rétegek felosztását egy rajzzal is elmondhatod: nézet, controller, szolgáltatás, context, adatbázis.

---

# 09 – Bejelentkezés és jogosultság

| | |
|---|---|
| **Témakör** | ASP.NET Core Identity; hitelesítés és jogosultság; regisztráció, belépés, kilépés; süti; `[Authorize]`, szerepkör; jogosultságtól függő felület; `returnUrl` és a nyitott átirányítás; titkok a kódon kívül; terület (area) |
| **Előfeltétel** | 04–05. és 08. fejezet |
| **Emlékeztető** | MDN: [HTTP-sütik](https://developer.mozilla.org/docs/Web/HTTP/Guides/Cookies); token alapú belépés (JWT): [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH09`](samples/CH09): a fejezet végi állapot; innen indulsz: [`CH08`](samples/CH08) |

Eddig bárki törölhetett bármit. A fejezet végére a látogatók regisztrálhatnak és beléphetnek, a foglalkozásokat csak a munkatársak szerkeszthetik, és ők nevezhetnek ki új munkatársat is.

Két fogalmat érdemes elejétől külön kezelni:

- **Hitelesítés** (authentication): ki vagy? Erre a belépés válaszol.
- **Jogosultság** (authorization): mit szabad neked? Erre a szerepköröd.

> **Elmélet: a két kérdés sorrendje**
>
> A válaszkódjuk is más. `401`: „nem tudom, ki vagy”, belépéssel orvosolható. `403`: „tudom, ki vagy, és nem szabad”, hiába lépsz be újra. (A böngésző nálunk mindkettő helyett átirányítást kap, a számokat a 9.3 `fetch` kérésénél látod.) A sorrend kötött: előbb a **ki**, aztán a **mit szabad**. A `Program.cs`-ben ezért áll a `UseAuthentication` a `UseAuthorization` előtt.
>
> A belépés eredménye állítások (*claim*) listája: az azonosítód, a neved, a szerepköreid. A szerver ezt aláírja, titkosítja, és **sütiben** visszaadja. A süti tehát igazolvány, nem jelszó: a következő kérésnél a szerver nem azt nézi, ki vagy, hanem azt, hogy az igazolvány valódi-e. Ebből következik két dolog. Aki ellopja a sütidet, az te vagy, ezért csak HTTPS-en utazik, és JavaScriptből nem olvasható (`HttpOnly`). És ha közben elvették a jogodat, az igazolványodon még rajta van, amíg a szerver újra meg nem nézi az adatbázisban (alapból félóránként).
>
> A jogosultságot több szinten is lehet ellenőrizni: egész terület (admin oldalak), egy művelet (törlés), vagy egyetlen **sor** („csak a saját jelentkezésemet”). Az első kettőt ez a fejezet adja, a harmadikat a 10.4.

**Olvasnivaló a fejezethez:** [Introduction to Identity on ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) és [Role-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/roles?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 9.1 Felhasználók az adatbázisban

**Cél:** az adatbázisban megjelennek a felhasználók és a szerepkörök táblái.

> **Új elem: ASP.NET Core Identity**
>
> Az **Identity** kész megoldás a felhasználók kezelésére. Jelszót tárolni nehéz feladat, ne írj rá sajátot: az Identity a jelszónak csak a sózott, lassú algoritmussal készült lenyomatát (hash) menti, számolja a hibás próbálkozásokat, és kiadja a belépést igazoló sütit.
>
> | Osztály | Mire való? |
> |---|---|
> | `IdentityUser` | egy felhasználó: azonosító, e-mail-cím, jelszólenyomat |
> | `IdentityRole` | egy szerepkör, nálunk: munkatárs |
> | `UserManager<AppUser>` | felhasználó létrehozása, keresése, szerepkörhöz adása |
> | `SignInManager<AppUser>` | beléptetés, kiléptetés |

**Működés:**

1. NuGet-csomag: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (a verziólista legfelső `10.0.` eleme).
2. Saját felhasználóosztály, mert a nevet is tárolni szeretnénk. A szerepkör nevét konstansba tesszük, hogy sehol ne lehessen elírni:

   ```csharp
   public class AppUser : IdentityUser
   {
       [MaxLength(100)]
       public string FullName { get; set; } = "";
   }
   ```

   ```csharp
   public static class RoleNames
   {
       public const string Staff = "Staff";
   }
   ```

3. A context őse más lesz, ebből jönnek az Identity táblái:

   ```csharp
   public class ApplicationDbContext(
       DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
   ```

   Az `OnModelCreating` elejére:

   ```csharp
   base.OnModelCreating(modelBuilder);

   modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
   {
       Id = "staff",
       Name = RoleNames.Staff,
       NormalizedName = "STAFF",
       ConcurrencyStamp = "staff"
   });
   ```

   A `base` hívása kötelező: az ős ott állítja be az Identity tábláit.
4. A `Program.cs`-ben a szolgáltatások közé:

   ```csharp
   builder.Services
       .AddIdentity<AppUser, IdentityRole>(options =>
       {
           options.Password.RequiredLength = 8;
           options.Password.RequireNonAlphanumeric = false;
           options.Password.RequireUppercase = false;
           options.Password.RequireLowercase = false;
       })
       .AddEntityFrameworkStores<ApplicationDbContext>()
       .AddErrorDescriber<HungarianIdentityErrors>();
   builder.Services.ConfigureApplicationCookie(options =>
   {
       options.LoginPath = "/account/login";
       options.AccessDeniedPath = "/account/denied";
   });
   ```

   Az útvonalválasztás után, ebben a sorrendben:

   ```csharp
   app.UseAuthentication();
   app.UseAuthorization();
   ```

5. Az Identity hibaüzenetei angolok. A `Services/HungarianIdentityErrors.cs` azokat írja felül, amelyekkel a felhasználó találkozhat:

   ```csharp
   public class HungarianIdentityErrors : IdentityErrorDescriber
   {
       public override IdentityError DuplicateUserName(string userName)
       {
           return new IdentityError
           {
               Code = nameof(DuplicateUserName),
               Description = "Ezzel az e-mail-címmel már regisztráltak."
           };
       }
       // InvalidUserName: „Az e-mail-címben csak ékezet nélküli betű, szám és a -._@+ jelek lehetnek.”
       // PasswordTooShort: „A jelszó legalább 8 karakter legyen.”
       // PasswordRequiresDigit: „A jelszóban legyen számjegy.”
   }
   ```

6. `Add-Migration AddIdentity`, `Update-Database`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *SQL Server Object Explorer*, a `WorkshopWeb` táblái | hét új tábla, a nevük `AspNet`-tel kezdődik: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` … |
| Az `AspNetRoles` tartalma | egy sor: `Staff` |
| Az `AspNetUsers` oszlopai | köztük a `FullName` és a `PasswordHash` |

---

## 9.2 Regisztráció, belépés, kilépés

**Cél:** a fejléc jobb szélén *Regisztráció* és *Belépés*, belépés után a felhasználó neve és *Kilépés*.

**Oldalak:**

| Metódus | Cím | Mit csinál? |
|---|---|---|
| `GET`, `POST` | `/account/register` | új felhasználó, és rögtön be is lépteti |
| `GET`, `POST` | `/account/login` | belépés |
| `POST` | `/account/logout` | kilépés |
| `GET` | `/account/denied` | „Nincs jogosultságod” |

> **Új elem: mi történik belépéskor?**
>
> Sikeres belépés után a szerver egy titkosított sütit ad a böngészőnek, benne a felhasználó azonosítójával és szerepköreivel. A böngésző ezt minden kéréshez mellékeli, a `UseAuthentication` pedig elolvassa, és kitölti a `User` tulajdonságot. Ezt a controllerben és a nézetben is eléred: `User.Identity.IsAuthenticated`, `User.IsInRole("Staff")`.

**Működés:**

1. Űrlapmodellek a `ViewModels` mappába. A `RegisterViewModel` mezői: `FullName`, `Email` (`[EmailAddress]`), `Password`, `PasswordAgain`; a `LoginViewModel`-é: `Email`, `Password`, `bool RememberMe` („Maradjak belépve”). Ami új bennük:

   ```csharp
   [DataType(DataType.Password)]
   [Compare(nameof(Password), ErrorMessage = "A két jelszó nem egyezik.")]
   [Display(Name = "Jelszó még egyszer")]
   public string? PasswordAgain { get; set; }
   ```

   A `[DataType(DataType.Password)]` miatt a mező `type="password"` lesz.
2. Az `AccountController` a két kezelőt kéri a konstruktorában. A regisztráció:

   ```csharp
   // POST: /account/register
   [HttpPost]
   public async Task<IActionResult> Register(RegisterViewModel form)
   {
       if (!ModelState.IsValid)
       {
           return View(form);
       }
       AppUser user = new()
       {
           UserName = form.Email,
           Email = form.Email,
           FullName = form.FullName!
       };
       IdentityResult result = await userManager.CreateAsync(user, form.Password!);
       if (!result.Succeeded)
       {
           foreach (IdentityError error in result.Errors)
           {
               ModelState.AddModelError("", error.Description);
           }
           return View(form);
       }
       await signInManager.SignInAsync(user, isPersistent: false);
       TempData["Message"] = $"Üdv nálunk, {user.FullName}!";
       return RedirectToAction("Index", "Home");
   }
   ```

3. A belépés. `SignInResult` nevű osztály két névtérben is van, ezért a `using` sorok végére ez kerül: `using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;`. Enélkül a fordító nem tudja, melyikre gondolsz (`CS0104`).

   ```csharp
   // POST: /account/login
   [HttpPost]
   public async Task<IActionResult> Login(LoginViewModel form, string? returnUrl)
   {
       ViewData["ReturnUrl"] = returnUrl;
       if (!ModelState.IsValid)
       {
           return View(form);
       }
       SignInResult result = await signInManager.PasswordSignInAsync(
           form.Email!, form.Password!, form.RememberMe, lockoutOnFailure: true);
       if (result.IsLockedOut)
       {
           ModelState.AddModelError("",
               "Túl sok hibás próbálkozás. Várj öt percet, és próbáld újra.");
           return View(form);
       }
       if (!result.Succeeded)
       {
           ModelState.AddModelError("", "Hibás e-mail-cím vagy jelszó.");
           return View(form);
       }
       if (Url.IsLocalUrl(returnUrl))
       {
           return Redirect(returnUrl);
       }
       return RedirectToAction("Index", "Home");
   }
   ```

   Az üzenet szándékosan nem árulja el, melyik volt hibás: különben ki lehetne próbálgatni, kinek van nálunk fiókja.
4. A `GET Login(string? returnUrl)` a `returnUrl`-t `ViewData`-ba teszi, a `Login.cshtml` pedig továbbadja: `<form asp-action="Login" asp-route-returnUrl="@ViewData["ReturnUrl"]" class="col-lg-6">`. A mezők a 4–5. fejezetben tanult módon készülnek. A jelszómezők `autocomplete` attribútuma segít a jelszókezelőknek: `new-password` a regisztrációnál, `current-password` a belépésnél.
5. A kilépés `POST`, mert megváltoztat valamit: `await signInManager.SignOutAsync();`, majd átirányítás a kezdőlapra.
6. A fejléc jobb széle a `Views/Shared/_LoginPartial.cshtml`; a layoutban a menü `</ul>` eleme után `<partial name="_LoginPartial" />`.

   ```cshtml
   @using Microsoft.AspNetCore.Identity
   @inject UserManager<AppUser> UserManager

   <ul class="navbar-nav">
       @if (User.Identity?.IsAuthenticated == true)
       {
           AppUser? user = await UserManager.GetUserAsync(User);
           <li class="nav-item">
               <span class="nav-link text-dark">@user?.FullName</span>
           </li>
           <li class="nav-item">
               <form asp-area="" asp-controller="Account" asp-action="Logout">
                   <button type="submit" class="nav-link btn btn-link text-dark">Kilépés</button>
               </form>
           </li>
       }
       else
       {
           @* Regisztráció és Belépés link *@
       }
   </ul>
   ```

   Az `@inject` a nézetbe kér szolgáltatást, ugyanúgy, ahogy a controller a konstruktorában.

**Képernyőkép:** a belépés oldala.

<p class="figure"><img class="shot" src="img/web_login.png" alt="Belépés űrlap: e-mail-cím, jelszó, Maradjak belépve; a fejlécben Regisztráció és Belépés" width="520"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Regisztráció: Kis Kata, `kata@example.com`, jelszó: `rovid1` | „A jelszó legalább 8 karakter legyen.” |
| Jelszó: `hosszuabb` | „A jelszóban legyen számjegy.” |
| Jelszó: `jelszo123`, másodszorra `jelszo124` | „A két jelszó nem egyezik.” |
| Mindkettő `jelszo123` | kezdőlap: „Üdv nálunk, Kis Kata!”; a fejlécben Kis Kata és *Kilépés* |
| Kilépés, majd regisztráció ugyanezzel a címmel | „Ezzel az e-mail-címmel már regisztráltak.” |
| Belépés rossz jelszóval | „Hibás e-mail-cím vagy jelszó.” |
| Hatszor egymás után rossz jelszó | „Túl sok hibás próbálkozás. …”; ilyenkor a jó jelszó sem enged be |
| Az `AspNetUsers` tábla `PasswordHash` oszlopa | hosszú, olvashatatlan szöveg |
| F12, *Application*, *Cookies* | `.AspNetCore.Identity.Application` nevű süti |

> **Jó tudni: nyitott átirányítás.** A `returnUrl` a címből jön, ezért bárki beírhat oda egy idegen oldalt: `/account/login?returnUrl=https://…`. Az áldozat a te oldaladon lép be, és egy ugyanúgy kinéző csaló oldalon köt ki, amely „még egyszer” elkéri a jelszavát. Az `Url.IsLocalUrl` csak a saját oldaladon belüli címet engedi át.

---

## 9.3 Csak munkatársaknak

**Cél:** foglalkozást felvenni, módosítani és törölni csak munkatárs tud. A többiek a gombokat sem látják.

> **Új elem: `[Authorize]`**
>
> | Attribútum | Ki érheti el? |
> |---|---|
> | nincs | bárki |
> | `[Authorize]` | aki belépett |
> | `[Authorize(Roles = "Staff")]` | aki belépett, és a szerepköre `Staff` |
> | `[AllowAnonymous]` | bárki, akkor is, ha az osztályon `[Authorize]` van |
>
> Actionre és egész controllerre is tehető. Aki nincs belépve, a belépés oldalára kerül, és utána vissza oda, ahová indult (`ReturnUrl`). Aki belépett, de nincs joga, az `AccessDeniedPath` oldalára.

**Működés:**

1. A `WorkshopsController`-ben a `Create`, az `Edit`, a `Delete` (a `GET` és a `POST` is), a `DeleteConfirmed` és a `Remove` fölé: `[Authorize(Roles = RoleNames.Staff)]`.
2. A gombok a nézetekben (adatlap, lista, táblázat):

   ```cshtml
   @if (User.IsInRole(RoleNames.Staff))
   {
       <a asp-action="Create" class="btn btn-success btn-sm me-3">Új foglalkozás</a>
   }
   ```

   A gomb elrejtése kényelem, a védelem az `[Authorize]`. A cím a gomb nélkül is beírható.
3. Kell egy első munkatárs, aki majd a többit kinevezi. A jelszava nem kerülhet a kódba, mert a kód a Gitbe kerül. Jobb kattintás a projekten, *Manage User Secrets*: a megnyíló `secrets.json` a felhasználói mappádban van, a projekten kívül.

   ```json
   {
     "Staff:Email": "munkatars@example.com",
     "Staff:Password": "«legalább 8 karakter, számjeggyel»"
   }
   ```

4. A `Data/StaffSeed.cs` induláskor létrehozza, ha még nincs:

   ```csharp
   public static async Task RunAsync(IServiceProvider services, IConfiguration configuration)
   {
       string? email = configuration["Staff:Email"];
       string? password = configuration["Staff:Password"];
       if (email is null || password is null)
       {
           return;
       }
       await using AsyncServiceScope scope = services.CreateAsyncScope();
       UserManager<AppUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
       if (await userManager.FindByEmailAsync(email) is not null)
       {
           return;
       }
       AppUser user = new() { UserName = email, Email = email, FullName = "Korong munkatárs" };
       IdentityResult result = await userManager.CreateAsync(user, password);
       if (!result.Succeeded)
       {
           throw new InvalidOperationException(
               string.Join(" ", result.Errors.Select(e => e.Description)));
       }
       await userManager.AddToRoleAsync(user, RoleNames.Staff);
   }
   ```

   A `Program.cs` végén, az `app.Run()` előtt: `await StaffSeed.RunAsync(app.Services, app.Configuration);`. Itt még nincs kérés, ezért a scoped `UserManager`-hez neked kell hatókört (scope) nyitnod.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kilépve: `/workshops` | nincs *Új foglalkozás* és *Törlés* gomb |
| Kilépve: `/workshops/create` | a belépés oldala, a címben `?ReturnUrl=%2Fworkshops%2Fcreate` |
| Itt belépsz munkatársként | rögtön az új foglalkozás űrlapja |
| Kis Kataként: `/workshops/create` | „Nincs jogosultságod” |
| Munkatársként a lista és egy adatlap | látszanak a gombok, és működnek |

> **Figyeld meg: az átirányítás és a `fetch`.** Lépj be Kis Kataként, és küldj a konzolból egy `DELETE` kérést a `/workshops/remove/1` címre, a tokennel együtt. A `response.ok` igaz, pedig semmi nem törlődött! A szerver átirányított a „Nincs jogosultságod” oldalra, a `fetch` követte, és annak a 200-as válaszát kapta meg. Ugyanígy sikert jelentene a *Törlés* gomb annak a munkatársnak, akinek közben elvették a jogát. A megoldás egy fejléc, amelyből a szerver tudja, hogy nem oldalbetöltésről van szó: ilyenkor átirányítás helyett 401-et ad annak, aki nincs belépve, és 403-at annak, akinek nincs joga. (A II. rész 14. fejezetében az oldal már egy API-t hív. Az `[ApiController]` végpontjai fejléc nélkül is így válaszolnak.)
>
> ```js
> headers: {
>     RequestVerificationToken: token,
>     "X-Requested-With": "XMLHttpRequest"
> }
> ```

---

## 9.4 Admin terület

**Cél:** a `/admin/users` oldalon a munkatársak látják a felhasználókat, és munkatárssá tehetik vagy visszavonhatják a jogosultságukat.

> **Új elem: terület (area)**
>
> Ha az alkalmazásnak van egy jól elkülönülő része, saját mappát kaphat: `Areas/Admin/Controllers`, `Areas/Admin/Views`. A controllere `[Area("Admin")]` jelölést kap, a címe `/admin/…` kezdetű. Így lehet két `UsersController`-ed is: egy a látogatóknak, egy a munkatársaknak.
>
> A linkeknél az `asp-area` mondja meg, melyik területre mutatnak; az `asp-area=""` a területen kívülre.

**Működés:**

1. Az útvonal a `Program.cs`-be, a `default` elé:

   ```csharp
   app.MapControllerRoute(
       name: "areas",
       pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
   ```

2. A `_ViewImports.cshtml` és a `_ViewStart.cshtml` fájlt másold az `Areas/Admin/Views` mappába: a terület nézetei a `Views` mappában lévőket nem látják.
3. `Areas/Admin/Controllers/UsersController.cs`. Az attribútumok az osztályon állnak, így egy később hozzáadott action sem marad védtelen.

   ```csharp
   [Area("Admin")]
   [Authorize(Roles = RoleNames.Staff)]
   public class UsersController(UserManager<AppUser> userManager) : Controller
   {
       // GET: /admin/users
       public async Task<IActionResult> Index()
       {
           IList<AppUser> staff = await userManager.GetUsersInRoleAsync(RoleNames.Staff);
           List<AppUser> users = await userManager.Users
               .OrderBy(u => u.FullName)
               .ToListAsync();
           List<UserListItem> model = users.Select(u => new UserListItem
           {
               Id = u.Id,
               FullName = u.FullName,
               Email = u.Email ?? "",
               IsStaff = staff.Any(s => s.Id == u.Id)
           }).ToList();
           return View(model);
       }
   ```

4. A jogosultság módosítása. A saját jogát senki nem veheti el, különben egy rossz kattintás után nem maradna munkatárs:

   ```csharp
   // POST: /admin/users/setstaff/…?isStaff=true
   [HttpPost]
   public async Task<IActionResult> SetStaff(string id, bool isStaff)
   {
       AppUser? user = await userManager.FindByIdAsync(id);
       if (user is null)
       {
           return NotFound();
       }
       if (user.Id == userManager.GetUserId(User))
       {
           TempData["Message"] = "A saját jogosultságodat nem módosíthatod.";
           return RedirectToAction(nameof(Index));
       }
       if (isStaff)
       {
           await userManager.AddToRoleAsync(user, RoleNames.Staff);
       }
       else
       {
           await userManager.RemoveFromRoleAsync(user, RoleNames.Staff);
       }
       TempData["Message"] = $"{user.FullName} jogosultsága módosult.";
       return RedirectToAction(nameof(Index));
   }
   ```

5. A nézet soronként egy kis űrlap:

   ```cshtml
   <form asp-action="SetStaff" asp-route-id="@user.Id"
         asp-route-isStaff="@(user.IsStaff ? "false" : "true")">
       <button type="submit" class="btn btn-outline-primary btn-sm">
           @(user.IsStaff ? "Visszavonás" : "Legyen munkatárs")
       </button>
   </form>
   ```

6. A menüben a *Felhasználók* csak munkatársnak látszik: `asp-area="Admin" asp-controller="Users"`.

**Képernyőkép:** a felhasználók listája.

<p class="figure"><img class="shot" src="img/web_users.png" alt="Felhasználók táblázat két sorral, Legyen munkatárs és Visszavonás gombbal" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Munkatársként *Felhasználók* | `/admin/users`: Kis Kata (nem), Korong munkatárs (igen) |
| Kis Kata: *Legyen munkatárs* | „Kis Kata jogosultsága módosult.” |
| Korong munkatárs: *Visszavonás* | „A saját jogosultságodat nem módosíthatod.” |
| Kis Kataként újra belépsz, `/workshops/create` | megnyílik |
| Az admin oldalon a felső kategóriamenü linkje | `/workshops?categoryId=3`, nem `/admin/workshops…` (ha rossz, a menü linkjéből hiányzik az `asp-area=""`) |

> **Jó tudni: a jogosultság nem azonnal változik.** A szerepkör a belépéskor kiadott sütiben van, és az Identity csak félóránként egyezteti az adatbázissal. Ha Kis Kata közben be volt lépve, az új jogát legkésőbb fél óra múlva vagy a következő belépésekor kapja meg. A visszavonás a kényesebb irány: akitől elvetted a jogot, az a régi sütijével addig még törölhet. Az időköz rövidíthető, cserébe több lekérdezés fut:
>
> ```csharp
> builder.Services.Configure<SecurityStampValidatorOptions>(options =>
>     options.ValidationInterval = TimeSpan.FromMinutes(1));
> ```

> **Háttér: belépés más fiókkal**
>
> Az Identity mellé külső belépés is köthető: Google, Microsoft, GitHub. Ilyenkor a jelszót nem a te oldaladon írja be a felhasználó, hanem az adott szolgáltatónál, te csak egy igazolást kapsz róla (OAuth 2.0, OpenID Connect). A bekötéshez a szolgáltatónál regisztrálni kell az alkalmazást, és egy titkos kulcsot kapsz: ennek is a *User Secrets*-ben a helye. A céges rendszereknél ugyanez a megoldás ad egyetlen belépést az összes belső alkalmazáshoz.

---

## Mi a hiba?

**A)** Az `Add-Migration` hibája: `The entity type 'IdentityPasskeyData' requires a primary key to be defined.` Ilyen osztályod nincs is. Melyik sor maradt ki az `OnModelCreating` elejéről?

**B)** A *Törlés* gomb a látogatóknak nem látszik, az actionön viszont nincs `[Authorize]`. A csapattárs szerint ez így rendben van. Mutasd meg neki, hogyan töröl egy kilépett felhasználó.

**C)** `[Authorize(Roles = "staf")]`. Fordul, fut. Ki éri el az oldalt? Hogyan előzi meg a `RoleNames` osztály?

**D)** A `GET Edit` fölött ott van az `[Authorize]`, a `POST Edit` fölött nincs. Miért baj ez, ha az űrlapot úgysem látja, akinek nincs joga?

**E)** A belépés vége: `return Redirect(returnUrl ?? "/");`. Mi a két baj az `IsLocalUrl` nélkül?

**F)** Az első munkatárs jelszava az `appsettings.json`-ben van, a repó publikus. Elég, ha a következő commitban kitörlöd?

## Gyakorló feladatok

1. **Profil.** `/account/profile`: a belépett felhasználó módosíthatja a nevét és a jelszavát (`ChangePasswordAsync`: a régi jelszó is kell hozzá). A jelszócsere érvényteleníti a régi sütiket, ezért utána hívd meg a `SignInManager` `RefreshSignInAsync` metódusát, különben a felhasználó legkésőbb fél óra múlva kilépve találja magát. Milyen nyelvű az üzenet, ha a régi jelszó rossz?
2. **Két szerepkör.** Vezess be egy `Admin` szerepkört: a foglalkozásokat a munkatárs is szerkesztheti, de törölni és munkatársat kinevezni csak az admin tud. Ki lesz az első admin? A `StaffSeed` a már meglévő fióknál azonnal visszatér.
3. **Ki írta?** A foglalkozásnál tárold, ki vette fel. Az adatlapon csak a munkatársak lássák. Mi legyen, ha a felhasználót törlik?
4. **Kategóriák.** A kategóriák szerkesztését költöztesd az Admin területre.

> **Vizsgaszemmel.** A hitelesítés és a jogosultság különbségét tudd egy-egy mondatban elmondani. A bemutatón két fiókkal készülj, és mutasd meg a tiltott utat is: nem elég, hogy a gomb hiányzik, a cím beírása sem segít.

---

# 10 – Egy funkció az elejétől a végéig: jelentkezés

| | |
|---|---|
| **Témakör** | feladat pontosítása; határesetek; új tábla két kapcsolattal; egyedi index; eredmény felsorolással; saját adat védelme; tranzakció és zárolás; hatás a meglévő funkciókra |
| **Előfeltétel** | 08–09. fejezet |
| **Emlékeztető** | tranzakció és egyidejű foglalás API-ban: [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) |
| **Becsült idő** | 2 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH10`](samples/CH10): a fejezet végi állapot; innen indulsz: [`CH09`](samples/CH09) |

Új technika ebben a fejezetben alig van. Azt gyakorolod, ahogyan egy munkahelyen dolgozni fogsz: kapsz egy mondatot, és abból kell működő funkciót csinálnod. A mondat most ez:

> „A látogatók jelentkezhessenek a foglalkozásokra.”

---

## 10.1 Mit is kell megírni?

**Cél:** kódolás előtt leírni, mit tud a funkció, és mi történik a kényes helyzetekben.

A mondatban sok a nyitott kérdés. Aki rögtön kódolni kezd, menet közben, észrevétlenül dönt róluk. Jobb előre végigmenni rajtuk, és amit lehet, megkérdezni a megrendelőtől. A mi válaszaink:

| Kérdés | Döntés |
|---|---|
| Ki jelentkezhet? | Aki belépett. |
| Hány főre? | Egyszerre 1–4 főre. |
| Jelentkezhet valaki kétszer ugyanarra? | Nem. Ha meggondolta magát, lemondja, és újra jelentkezik. |
| Mi van, ha betelt, vagy nincs elég hely? | Nem veszünk fel több embert, mint ahány hely van. |
| Meddig lehet jelentkezni és lemondani? | A foglalkozás kezdetéig. |
| Mit lát a munkatárs? | A foglalkozás adatlapján a jelentkezők listáját. |
| Törölhető-e egy foglalkozás, amelyre már jelentkeztek? | Nem. |

**A jó út lépésekben:** adatlap → *Belépés és jelentkezés* → belépés → vissza az adatlapra → létszám → *Jelentkezem* → „Sikerült, várunk!” → *Jelentkezéseim*.

**Oldalak:**

| Metódus | Cím | Mit csinál? |
|---|---|---|
| `GET` | `/workshops/details/3` | adatlap: szabad helyek, jelentkezés |
| `POST` | `/bookings/create/3` | jelentkezés a 3-as foglalkozásra |
| `GET` | `/bookings` | a saját jelentkezéseim |
| `POST` | `/bookings/cancel/12` | a 12-es jelentkezés lemondása |

> **Jó tudni:** ez a táblázat egyben a tesztelési terv is. Ha kész vagy, minden sorát ki kell tudnod próbálni.

---

## 10.2 A jelentkezések táblája

**Cél:** az adatbázis tárolja, ki, mire, hány főre jelentkezett.

Egy látogató több foglalkozásra járhat, egy foglalkozásra többen: ez több-több kapcsolat. A kapcsolótáblának saját adatai is vannak (létszám, időpont), ezért saját osztályt kap.

**Működés:**

1. `Models/Booking.cs`:

   ```csharp
   [Index(nameof(WorkshopId), nameof(UserId), IsUnique = true)]
   public class Booking
   {
       public int Id { get; set; }

       public int WorkshopId { get; set; }
       public Workshop Workshop { get; set; } = null!;

       public string UserId { get; set; } = "";
       public AppUser User { get; set; } = null!;

       public int Seats { get; set; }
       public DateTime CreatedAt { get; set; }
   }
   ```

   Az Identity azonosítója szöveg, ezért a `UserId` is `string`. Az **egyedi index** azt jelenti, hogy ugyanaz a pár nem fordulhat elő kétszer. Ha a programodban hiba van, az adatbázis akkor sem enged be második jelentkezést.
2. A `Workshop` osztályba: `public List<Booking> Bookings { get; set; } = [];`, a contextbe: `public DbSet<Booking> Bookings { get; set; }`.
3. Az `OnModelCreating` végére a törlés szabálya, úgy, mint a kategóriánál:

   ```csharp
   // Amíg van rá jelentkező, a foglalkozás sem törölhető.
   modelBuilder.Entity<Booking>()
       .HasOne(b => b.Workshop)
       .WithMany(w => w.Bookings)
       .OnDelete(DeleteBehavior.Restrict);
   ```

   A felhasználónál marad az alapértelmezés: ha a fiókját törlik, vele mennek a jelentkezései.
4. `Add-Migration AddBooking`, `Update-Database`.

**Ellenőrizd:** nyisd meg a migrációt. A két idegen kulcsnál ez áll: `ReferentialAction.Cascade` (felhasználó) és `ReferentialAction.Restrict` (foglalkozás), az indexnél pedig `unique: true`.

---

## 10.3 Jelentkezés

**Cél:** az adatlapon látszik a szabad helyek száma, és lehet jelentkezni.

> **Új elem: eredmény felsorolással**
>
> A jelentkezés ötféleképpen végződhet. Egy `bool` ehhez kevés, a kivétel sok: a betelt foglalkozás nem programhiba, hanem hétköznapi eset. Felsorolással (enum) a service pontosan megmondja, mi történt, a controller pedig eldönti, mit lát belőle a felhasználó.

**Működés:**

1. `Services/BookingResult.cs`:

   ```csharp
   public enum BookingResult
   {
       Success,
       NotFound,
       AlreadyStarted,
       AlreadyBooked,
       NotEnoughSeats
   }
   ```

2. `Services/BookingService.cs`, a `Program.cs`-ben `builder.Services.AddScoped<BookingService>();`. Két lekérdezés, amelyre többször is szükség lesz:

   ```csharp
   public async Task<int> CountSeatsAsync(int workshopId)
   {
       return await context.Bookings
           .Where(b => b.WorkshopId == workshopId)
           .SumAsync(b => b.Seats);
   }

   public async Task<Booking?> FindAsync(int workshopId, string userId)
   {
       return await context.Bookings
           .FirstOrDefaultAsync(b => b.WorkshopId == workshopId && b.UserId == userId);
   }
   ```

3. A jelentkezés első változata: sorban a szabályok, és ha mind teljesül, mentés. (A 10.5-ben kiderül, mi hiányzik belőle.)

   ```csharp
   public async Task<BookingResult> BookAsync(int workshopId, string userId, int seats)
   {
       // … a foglalkozás betöltése a workshop változóba
       if (workshop is null)
       {
           return BookingResult.NotFound;
       }
       if (workshop.StartsAt <= DateTime.Now)
       {
           return BookingResult.AlreadyStarted;
       }
       if (await FindAsync(workshopId, userId) is not null)
       {
           return BookingResult.AlreadyBooked;
       }
       if (await CountSeatsAsync(workshopId) + seats > workshop.Capacity)
       {
           return BookingResult.NotEnoughSeats;
       }

       context.Bookings.Add(new Booking
       {
           WorkshopId = workshopId,
           UserId = userId,
           Seats = seats,
           CreatedAt = DateTime.Now
       });
       await context.SaveChangesAsync();
       // …
       return BookingResult.Success;
   }
   ```

   A foglalkozást itt még így töltöd be: `await context.Workshops.FindAsync(workshopId)`.
4. Az adatlaphoz a foglalkozás már kevés, nézetmodell kell:

   ```csharp
   public class WorkshopDetailsViewModel
   {
       public required Workshop Workshop { get; set; }
       public int FreeSeats { get; set; }

       // A belépett felhasználó jelentkezése, ha van.
       public Booking? OwnBooking { get; set; }

       // Csak munkatársnak: az összes jelentkezés.
       public List<Booking> Bookings { get; set; } = [];

       public bool IsOpen => Workshop.StartsAt > DateTime.Now && FreeSeats > 0;
   }
   ```

   A `WorkshopsController` a `BookingService`-t és a `UserManager<AppUser>`-t is elkéri, a `Details` vége pedig ez lesz:

   ```csharp
   WorkshopDetailsViewModel model = new()
   {
       Workshop = workshop,
       FreeSeats = workshop.Capacity - await bookingService.CountSeatsAsync(id)
   };
   if (userManager.GetUserId(User) is string userId)
   {
       model.OwnBooking = await bookingService.FindAsync(id, userId);
   }
   ```

5. A `Details.cshtml` modellje `WorkshopDetailsViewModel` lesz. Hogy a többi sort ne kelljen átírni, az elején vedd ki belőle a foglalkozást (`Workshop workshop = Model.Workshop;`), és `@Model.Title` helyett `@workshop.Title` álljon. A jelentkezés külön részleges nézetbe kerül: `<partial name="_Booking" />`.
6. A `Views/Workshops/_Booking.cshtml` négy helyzetet különböztet meg:

   | Helyzet | Mit lát a látogató? |
   |---|---|
   | már jelentkezett | „Jelentkeztél, 4 fő.” |
   | betelt vagy elkezdődött | „Erre a foglalkozásra már nem lehet jelentkezni.” |
   | nincs belépve | *Belépés és jelentkezés* gomb |
   | jelentkezhet | létszám és *Jelentkezem* gomb |

   A belépés linkje visszahozza ide a látogatót, az űrlap pedig a `BookingsController`-nek küld:

   ```cshtml
   <a asp-controller="Account" asp-action="Login"
      asp-route-returnUrl="@Url.Action("Details", new { id = Model.Workshop.Id })"
      class="btn btn-success">Belépés és jelentkezés</a>
   ```

   ```cshtml
   <form asp-controller="Bookings" asp-action="Create" asp-route-id="@Model.Workshop.Id"
         class="row g-2 align-items-center mb-3">
       <!-- … -->
       <input type="number" id="seats" name="seats" value="1"
              min="1" max="@Math.Min(4, Model.FreeSeats)" class="form-control">
       <!-- … -->
       <button type="submit" class="btn btn-success">Jelentkezem</button>
   </form>
   ```

7. `Controllers/BookingsController.cs`:

   ```csharp
   [Authorize]
   public class BookingsController(
       BookingService bookingService, UserManager<AppUser> userManager) : Controller
   {
       private string UserId => userManager.GetUserId(User)!;

       // POST: /bookings/create/5 (az id a foglalkozásé)
       [HttpPost]
       public async Task<IActionResult> Create(int id, [Range(1, 4)] int seats)
       {
           if (!ModelState.IsValid)
           {
               TempData["Error"] = "Egyszerre 1–4 helyre jelentkezhetsz.";
               return RedirectToAction("Details", "Workshops", new { id });
           }
           BookingResult result = await bookingService.BookAsync(id, UserId, seats);
           if (result == BookingResult.NotFound)
           {
               return NotFound();
           }
           if (result == BookingResult.Success)
           {
               TempData["Message"] = "Sikerült, várunk!";
           }
           else
           {
               TempData["Error"] = result switch
               {
                   BookingResult.AlreadyStarted => "Ez a foglalkozás már elkezdődött.",
                   BookingResult.AlreadyBooked => "Erre a foglalkozásra már jelentkeztél.",
                   BookingResult.NotEnoughSeats => "Nincs ennyi szabad hely.",
                   _ => "A jelentkezés nem sikerült."
               };
           }
           return RedirectToAction("Details", "Workshops", new { id });
       }
   ```

   A `[Range]` paraméteren is működik. A felhasználó azonosítója a sütiből jön (`UserId`), nem az űrlapból: amit az űrlap küld, azt át lehet írni.
8. A `_Layout.cshtml` üzenetei közé a hiba is bekerül: `TempData["Error"]`, `alert-danger` osztállyal.

**Képernyőkép:** az adatlap belépett látogatónak.

<p class="figure"><img class="shot" src="img/web_booking.png" alt="Bögre festése adatlap: 6 férőhely, ebből szabad 6, létszám mező és Jelentkezem gomb" width="540"></p>

**Ellenőrizd:** a *Bögre festése* férőhelyét munkatársként állítsd 6-ra, és regisztrálj két látogatót: Annát és Bélát.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kilépve az adatlap, majd *Belépés és jelentkezés*, belépés Annaként | újra a *Bögre festése* adatlapja |
| Anna 4 főre jelentkezik | „Sikerült, várunk!”; 6 fő, ebből szabad: 2; „Jelentkeztél, 4 fő.” |
| F12, a létszám mezőn a `max` törlése, 9 fő | „Egyszerre 1–4 helyre jelentkezhetsz.” |
| Béla: *Bögre festése* | a létszám legfeljebb 2 lehet |
| Béla a `max` törlése után 3 főre | „Nincs ennyi szabad hely.” |
| Béla 2 főre | „Sikerült, várunk!”, szabad: 0 |
| Kilépve az adatlap | „Erre a foglalkozásra már nem lehet jelentkezni.” |
| Anna két lapon megnyitja a *Szövés kereten* oldalt, és mindkettőn jelentkezik | a második: „Erre a foglalkozásra már jelentkeztél.” |

> **Figyeld meg: lejárt belépés.** Nyiss meg egy adatlapot belépve, töröld az Identity sütijét (F12, *Application*), és nyomd meg a *Jelentkezem* gombot. A belépés után a böngésző a `/bookings/create/5` címre tér vissza, de már `GET` kéréssel: az űrlap adatai a belépéskor elvesztek. Ilyen action nincs, 404 lenne a vége. Egy sorral megoldható: a `GET` az adatlapra visz.
>
> ```csharp
> // GET: /bookings/create/5: ide kerül, aki az űrlap elküldésekor lépett be
> public IActionResult Create(int id)
> {
>     return RedirectToAction("Details", "Workshops", new { id });
> }
> ```

---

## 10.4 Jelentkezéseim

**Cél:** a látogató látja a saját jelentkezéseit, és lemondhatja őket.

**Működés:**

1. A `BookingService`-be:

   ```csharp
   public async Task<List<Booking>> GetByUserAsync(string userId)
   {
       return await context.Bookings
           .Include(b => b.Workshop)
           .Where(b => b.UserId == userId)
           .OrderBy(b => b.Workshop.StartsAt)
           .ToListAsync();
   }
   ```

   ```csharp
   // false, ha nincs ilyen jelentkezése, vagy a foglalkozás már elkezdődött.
   public async Task<bool> CancelAsync(int bookingId, string userId)
   {
       Booking? booking = await context.Bookings
           .FirstOrDefaultAsync(b => b.Id == bookingId
               && b.UserId == userId
               && b.Workshop.StartsAt > DateTime.Now);
       if (booking is null)
       {
           return false;
       }
       context.Bookings.Remove(booking);
       await context.SaveChangesAsync();
       return true;
   }
   ```

   A feltétel egyetlen lekérdezésben vizsgálja a három szabályt: létezik, az övé, és még nem kezdődött el.
2. Az `Index` a listát adja a nézetnek, a `Cancel` a service eredménye szerint üzen („A jelentkezésedet töröltük.”, „Ez a jelentkezés már nem mondható le.”), és visszatér az `Index`-re.
3. `Views/Bookings/Index.cshtml`: táblázat foglalkozással, kezdéssel, létszámmal és a fizetendő összeggel (`booking.Seats * booking.Workshop.Price`). A *Lemondom* gomb csak a jövőbeli foglalkozásoknál jelenik meg.
4. A `_LoginPartial` belépett ágába: *Jelentkezéseim* link.

**Képernyőkép:** a saját jelentkezések.

<p class="figure"><img class="shot" src="img/web_bookings.png" alt="Jelentkezéseim táblázat két foglalkozással, létszámmal, fizetendő összeggel és Lemondom gombbal" width="540"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kilépve `/bookings` | belépés, utána a *Jelentkezéseim* |
| Anna: *Jelentkezéseim* | *Bögre festése*, 4 hely, 26 000 Ft |
| Anna lemondja | „A jelentkezésedet töröltük.”, az adatlapon nő a szabad helyek száma |
| Béla: F12, a saját *Lemondom* űrlapjának címében átírja a számot Anna egyik jelentkezésére, és elküldi | „Ez a jelentkezés már nem mondható le.” Annáé megmaradt |

> **Jó tudni: más adata az azonosító átírásával.** Az utolsó sor az egyik leggyakoribb webes hiba. A `[Authorize]` csak annyit tud, hogy *valaki* belépett. Azt, hogy a 12-es jelentkezés *az övé-e*, neked kell ellenőrizned: ezért van a feltételben a `b.UserId == userId`. Minden olyan actionnél tedd fel a kérdést, amely azonosítót vár: kié ez az adat?

---

## 10.5 Ketten egyszerre

**Cél:** az utolsó helyet akkor is csak egy ember kaphassa meg, ha ketten ugyanabban a pillanatban kattintanak.

A 10.3 kódja először megszámolja a helyeket, aztán ment. A kettő között eltelik egy kis idő:

| | Anna kérése | Béla kérése |
|---|---|---|
| 1. | megszámolja: 1 szabad hely | |
| 2. | | megszámolja: 1 szabad hely |
| 3. | ment | |
| 4. | | ment |

Mindkettő szabályosan járt el, mégis eggyel többen vannak. Kipróbáltuk: egy 5 férőhelyes foglalkozásra 12 felhasználó jelentkezett egyszerre, és mind a 12 megkapta a „Sikerült, várunk!” üzenetet.

> **Új elem: tranzakció és zárolás**
>
> A **tranzakció** műveletek csoportja: vagy mind megtörténik, vagy egyik sem. Ez önmagában még nem segít, mert a számolás alatt a másik kérés is számolhat. Kell egy **zár** is: aki egy foglalkozásra jelentkezik, a végéig lefoglalja annak a sorát, a többi várakozik. Az SQL Serverben ezt az `UPDLOCK` kéri, és a tranzakció vége oldja fel.

> **Elmélet: ACID**
>
> Négy ígéret, amelyet egy relációs adatbázis a tranzakciókra ad: oszthatatlan (*atomic*: mind vagy semmi), konzisztens (*consistent*: a megszorítások a végén is teljesülnek), elkülönített (*isolated*: az egyszerre futók nem látják egymás félkész munkáját), tartós (*durable*: ami egyszer elkészült, áramszünet után is megvan). A meglepetés rendszerint az elkülönítés: alapbeállításnál a félkész adatot tényleg nem látod, de két olvasás között más **véglegesíthet**. A fenti hiba pontosan ez, ezért kell a zár.

**Működés:** a `BookAsync` eleje és vége (`using Microsoft.EntityFrameworkCore.Storage;`).

```csharp
await using IDbContextTransaction transaction =
    await context.Database.BeginTransactionAsync();

// A foglalkozás sora a tranzakció végéig zárolva van:
// aki ugyanerre jelentkezik, itt megvárja az előzőt.
Workshop? workshop = await context.Workshops
    .FromSql($"SELECT * FROM Workshops WITH (UPDLOCK) WHERE Id = {workshopId}")
    .FirstOrDefaultAsync();
```

```csharp
await context.SaveChangesAsync();
await transaction.CommitAsync();
```

A `FromSql`-lel saját SQL-t írhatsz, ha a LINQ nem tudja kifejezni, amit szeretnél. A `{workshopId}` itt nem egyszerű szövegbe illesztés: az EF Core paramétert készít belőle, ezért nem lehet vele SQL-t becsempészni. Ha a metódus `CommitAsync` nélkül tér vissza, a tranzakció visszavonódik, és a zár feloldódik.

Más foglalkozásra jelentkezők nem várnak egymásra, mert csak egyetlen sor van zárolva.

**Ellenőrizd:** kattintással ezt nem lehet elcsípni, 12 egyidejű kérés viszont megmutatja. Zárolás nélkül 12 sikeres jelentkezés 5 helyre, zárolással 5 sikeres és 7 „Nincs ennyi szabad hely.” A saját gépeden kézzel is előidézheted, ha megnyújtod a kényes szakaszt:

1. Írd a `context.Bookings.Add` elé ideiglenesen: `await Task.Delay(5000);`, a foglalkozást pedig töltsd be a régi módon, `FindAsync`-kal.
2. Két böngészőben (az egyik privát ablak) két felhasználóval jelentkezz 5 másodpercen belül az utolsó helyre: mindkettő sikerül.
3. Tedd vissza a zárolást, és ismételd meg: a második kérés megvárja az elsőt, és „Nincs ennyi szabad hely.” a válasz.

> **Jó tudni:** a Web API-jegyzet ugyanerre `Serializable` tranzakciót használ. Az nem ír elő SQL-t, így minden adatbázissal működik, ütközéskor viszont valamelyik kérés hibát kap, és azt kezelni kell. A zárolásnál mindenki sorra kerül, de a parancs adatbázisfüggő (MySQL-ben `SELECT … FOR UPDATE`).

---

## 10.6 Mi változik a régi funkciókban?

**Cél:** az új tábla mellett is helyesen működik a törlés és a szerkesztés.

Egy új funkció szinte mindig hat a régiekre. Nézd végig, hol használjátok a foglalkozást, és kérdezd meg mindenhol: mi van, ha már jelentkeztek rá?

**Működés:**

1. **Törlés.** Az adatbázis nem engedi (`Restrict`), a felhasználó viszont hibaoldalt látna. A service előbb megnézi:

   ```csharp
   // false, ha már van rá jelentkező.
   public async Task<bool> DeleteAsync(Workshop workshop)
   {
       if (await context.Bookings.AnyAsync(b => b.WorkshopId == workshop.Id))
       {
           return false;
       }
       // …
   ```

   A `DeleteConfirmed` ilyenkor az adatlapra visz vissza („Nem törölhető: már van rá jelentkező.”). A `Remove` ugyanezt a szöveget 409-cel küldi:

   ```csharp
   if (!await workshopService.DeleteAsync(workshop))
   {
       return Conflict("Nem törölhető: már van rá jelentkező.");
   }
   return NoContent();
   ```

   A JavaScript pedig kiírja a szerver üzenetét:

   ```js
   if (response.status === 409) {
       showMessage(await response.text(), "danger");
       return;
   }
   ```

2. **Szerkesztés.** A férőhely nem csökkenhet a már lefoglalt helyek alá. A `CheckAsync` végére:

   ```csharp
   int bookedSeats = await context.Bookings
       .Where(b => b.WorkshopId == ownId)
       .SumAsync(b => b.Seats);
   if (form.Capacity < bookedSeats)
   {
       errors.Add(new FormError(nameof(form.Capacity),
           $"Már {bookedSeats} helyre jelentkeztek, ennél kevesebb nem lehet."));
   }
   ```

3. **Adatlap.** A munkatárs látja a jelentkezőket. Az e-mail-címek személyes adatok, ezért a controller be se tölti őket, ha a néző nem munkatárs:

   ```csharp
   if (User.IsInRole(RoleNames.Staff))
   {
       model.Bookings = await bookingService.GetByWorkshopAsync(id);
   }
   ```

**Ellenőrizd:** a *Bögre festése* foglalkozásra Anna 4, Béla 2 fővel jelentkezett.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Munkatársként az adatlap | *Jelentkezők*: Kiss Béla …, 2 fő; Nagy Anna …, 4 fő |
| *Törlés* az adatlapról | „Nem törölhető: már van rá jelentkező.” |
| *Törlés* a listából | ugyanez az üzenet az oldal tetején, újratöltés nélkül |
| Férőhely: 5, mentés | „Már 6 helyre jelentkeztek, ennél kevesebb nem lehet.” |
| Annaként az adatlap, *Oldal forrásának megtekintése* | Béla neve és címe sehol sem szerepel |

> **Figyeld meg: a rés itt is megvan.** Mindkét ellenőrzés előbb megnéz valamit, és csak utána ment. Ha a kettő közé esik egy jelentkezés, a törlés 500-as hibával áll le (az adatbázis nem engedi), a csökkentett férőhely pedig a lefoglalt helyek alá kerül: az adatlapon „szabad: -2” áll. A `Version` nem véd ettől, mert a jelentkezés nem módosítja a `Workshops` sorát. Itt ritka esetről van szó, és a munkatárs azonnal látja a bajt, ezért a program most így marad. Hogy ez belefér-e, azt mindig neked kell eldöntened. A megoldás a 10.5-ben látott zárolás, lásd az 5. gyakorló feladatot.

**Továbbfejlesztési lehetőségek:** a listában „Betelt” jelzés; várólista: ha valaki lemondja, a következő kap helyet; a létszám módosítása lemondás nélkül.

> **Háttér: miért pont a foglalás?**
>
> A mozijegy, a repülőjegy, a szállodai szoba, az orvosi időpont és a kormányhivatal naptára mind ugyanez a feladat: véges számú hely, sok jelentkező, egyszerre. A légitársaságok néha szándékosan több jegyet adnak el, mint ahány ülés van, mert a tapasztalat szerint néhány utas nem jön el. A program szempontjából ez csak egy másik szabály a `NotEnoughSeats` előtt. Az viszont mindenhol baj, ha a túlfoglalás nem döntés, hanem versenyhelyzet eredménye.

---

## Mi a hiba?

**A)** Az űrlapban van egy `<input type="hidden" name="userId" value="@UserId">`, és a `Create` ebből veszi, ki jelentkezik. Hogyan jelentkeztetsz valaki mást?

**B)** `if (seats > workshop.Capacity) { return BookingResult.NotEnoughSeats; }` Milyen adattal bukik ki, és miért nem vette észre, aki csak egyszer próbálta ki?

**C)** A `BookAsync` végéről kimaradt a `transaction.CommitAsync()`. A felhasználó azt látja: „Sikerült, várunk!” Mit talál a *Jelentkezéseim* oldalon?

**D)** Valaki a `BookingsController.Create` eredményét így kezeli: `if (result != BookingResult.Success) { return BadRequest(); }`. Mit lát a látogató, ha betelt a foglalkozás?

**E)** A *Jelentkezéseim* a foglalkozás **mostani** árából számol. Béla decemberben jelentkezett 6 500 forintért, januárban a munkatárs 8 000-re emelte az árat. Mit lát Béla? Milyen adatot kellett volna a jelentkezéssel együtt elmenteni?

**F)** `context.Workshops.FromSqlRaw("SELECT * FROM Workshops WHERE Title = '" + title + "'")`. Mi a baj vele, és hogyan írnád meg helyesen?

## Gyakorló feladatok

1. **Betelt jelzés.** A lista minden foglalkozásnál írja ki a szabad helyeket, vagy azt, hogy „Betelt”. Hány lekérdezés fut le egy oldalhoz? (A 12. fejezet visszatér rá.)
2. **Az ár rögzítése.** Oldd meg az **E)** kérdés hibáját. Mi legyen a már meglévő jelentkezésekkel a migrációban? (Saját SQL-t is írhatsz bele: `migrationBuilder.Sql("…")`.)
3. **Értékelés.** Aki részt vett egy lezajlott foglalkozáson, 1–5 csillagot és egy rövid szöveget adhat róla, egyszer. Kezdd a 10.1 mintájára a kérdésekkel és a döntésekkel.
4. **Más téma, ugyanaz az út.** Szertár: a tanárok eszközöket kérhetnek kölcsön, egy eszközből több darab is van. Írd meg a döntések táblázatát, a táblákat és az „egyszerre ketten” helyzet megoldását.
5. **A rés bezárása.** Írd át a `DeleteAsync`-et úgy, hogy az ellenőrzés és a törlés egy tranzakcióban fusson, és a foglalkozás sorát az elején zárolja, ahogy a `BookAsync` teszi. Kipróbálni a 10.5-ben látott `Task.Delay`-jel tudod: törlés közben jelentkezz egy másik böngészőből. Jó megoldásnál a jelentkezés megvárja a törlést, és 404-et kap. Mit kell még átrendezned, hogy a férőhely ellenőrzése is ugyanabba a tranzakcióba kerüljön, mint a mentés?

> **Vizsgaszemmel.** A vizsgafeladat is mondatokból áll. Olvasd el kétszer, és írd ki magadnak a szabályokat táblázatba, mielőtt kódolsz. Ha elfogy az időd, a jó út működjön hibátlanul, a kimaradt kényes esetekről pedig a bemutatón el tudd mondani, hogy tudsz róluk.

---

# 11 – Automatikus tesztek

| | |
|---|---|
| **Témakör** | xUnit; egységteszt az ellenőrzési szabályokra; a service tesztelése valódi adatbázissal; oldalak tesztelése memóriában futó alkalmazással; űrlap és token a tesztben; hibából teszt |
| **Előfeltétel** | 10. fejezet |
| **Emlékeztető** | xUnit-alapok, `WebApplicationFactory`: [Web API-jegyzet, 9. fejezet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH11`](samples/CH11): a fejezet végi állapot; innen indulsz: [`CH10`](samples/CH10) |

Az *Ellenőrizd* táblázatokat eddig kézzel kattintottad végig. A 10. fejezet végén ez már fél óra, és minden változtatás után újra kellene kezdeni, mert egy új funkció a régit is elronthatja. A géppel ellenőrizhető részét ezért rábízzuk a gépre.

Három szinten tesztelünk:

| Mit vizsgál? | Mi kell hozzá? | Nálunk |
|---|---|---|
| egyetlen osztály, magában | semmi | 11.1: ellenőrzési szabályok |
| a service az adatbázissal | tesztadatbázis | 11.2: jelentkezés |
| a teljes oldal, a kéréstől a HTML-ig | az alkalmazás a memóriában és tesztadatbázis | 11.3: oldalak, jogosultság, űrlapok |

Lefelé haladva a teszt egyre lassabb, viszont egyre több hibát vesz észre.

> **Elmélet: mennyi legyen melyikből?**
>
> A **tesztpiramis** szerint alulra sok gyors, felülre kevés lassú teszt kerül. Webalkalmazásnál, ahol a hibák nagy része az adatbázis és az útvonalak körül van, a középső szintből érdemes sokat írni. Nem az arány a cél, hanem ez a két kérdés: ha elrontom, **szól-e** valamelyik, és tíz perc alatt végigfut-e az egész, vagy ki fogjuk kapcsolni?
>
> Egy teszt attól jó, hogy a **viselkedést** nézi, nem a megvalósítást. Ha átszervezed a kódot, és ugyanazt csinálja, a tesztnek zöldnek kell maradnia. A lefedettség (*coverage*) azt mutatja, melyik sor nem futott le soha. Azt nem, hogy a többit bárki ellenőrizte volna.

**Olvasnivaló a fejezethez:** [Integration tests in ASP.NET Core](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 11.1 A szabályok tesztje

**Cél:** tesztprojekt, benne az első tesztek: fél órás lépések, zárás 21:00-kor, kötelező cím.

> **Új elem: `[Fact]`, `[Theory]`, `Assert`**
>
> A teszt egy publikus metódus. A `[Fact]` egyszer fut le, a `[Theory]` minden `[InlineData]` sorral külön. Három része van: előkészítés, a vizsgált művelet, ellenőrzés. Az `Assert.Equal` első paramétere az elvárt, a második a kapott érték. A teszt neve elmondja, mit vizsgál, milyen helyzetben, és mit vár.

**Működés:**

1. Jobb kattintás a megoldáson, *Add → New Project*, sablon: **xUnit Test Project**, név: `WorkshopWeb.Tests`. A `WorkshopWeb` mappája **mellé** kerüljön, ne bele. A `UnitTest1.cs`-t töröld.
2. A tesztprojekt *Dependencies* elemén *Add Project Reference*: `WorkshopWeb`.
3. `ValidationTests.cs`. Az egyszerűbb eset, amikor a vizsgált osztály közvetlenül hívható:

   ```csharp
   [Theory]
   [InlineData(0.5, true)]
   [InlineData(1, true)]
   [InlineData(2.5, true)]
   [InlineData(1.25, false)]
   [InlineData(2.4, false)]
   public void HalfHours_AcceptsOnlyHalfSteps(double hours, bool expected)
   {
       HalfHoursAttribute attribute = new();

       bool isValid = attribute.IsValid((decimal)hours);

       Assert.Equal(expected, isValid);
   }
   ```

   Az attribútum paramétere nem lehet `decimal`, ezért a `double` és az átalakítás.
4. Az egész űrlapmodellt a `Validator` ellenőrzi, ugyanazokkal a szabályokkal, mint az MVC:

   ```csharp
   [Theory]
   [InlineData(18, 3, true)]
   [InlineData(18, 3.5, false)]
   [InlineData(20.5, 0.5, true)]
   public void Form_MustEndBeforeClosing(
       double startHour, double hours, bool expected)
   {
       WorkshopFormViewModel form = CreateForm();
       form.StartsAt = new DateTime(2027, 3, 1).AddHours(startHour);
       form.DurationHours = (decimal)hours;

       List<ValidationResult> errors = Validate(form);

       Assert.Equal(expected, errors.Count == 0);
   }
   ```

   ```csharp
   private static List<ValidationResult> Validate(WorkshopFormViewModel form)
   {
       List<ValidationResult> errors = [];
       Validator.TryValidateObject(form, new ValidationContext(form),
           errors, validateAllProperties: true);
       return errors;
   }
   ```

   A `CreateForm` hibátlan űrlapot ad vissza, minden teszt csak azt rontja el benne, amit vizsgál. Ha a teszt elbukik, így biztosan tudod, mi miatt.
5. Írd meg a harmadikat is: `Form_WithoutTitle_HasOneError`. Az `Assert.Single(errors)` ellenőrzi, hogy pontosan egy hiba van, és vissza is adja; az üzenete „A cím megadása kötelező.”

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Test → Test Explorer*, *Run All Tests* | 9 zöld teszt |
| Az űrlapmodellben a zárást 22:00-ra állítod | egy teszt piros: 18:00-tól 3,5 óra. Írd vissza |

> **Jó tudni:** az adatsorok a határon vannak: 21:00-kor végződik (jó), 21:30-kor végződik (rossz). A hibák többsége itt lakik, a `>` és a `>=` között. A 2 óránál kipróbálni a szabályt majdnem semmit nem bizonyít.

---

## 11.2 A jelentkezés tesztje

**Cél:** a `BookingService` minden szabályát teszt ellenőrzi, az egyidejű jelentkezést is.

> **Új elem: tesztadatbázis és `IClassFixture`**
>
> A teszt nem nyúlhat a fejlesztői adatbázisodhoz, és mindig ugyanabból az állapotból kell indulnia. Ezért saját adatbázist kap, amelyet az elején törlünk és a migrációkból újra létrehozunk. Az `IClassFixture<TestDatabase>` miatt az xUnit ezt osztályonként egyszer teszi meg, és az összes tesztnek ugyanazt az objektumot adja a konstruktorban.

**Működés:**

1. `TestDatabase.cs`:

   ```csharp
   // A tesztosztályok egymás után fussanak: ugyanazt az adatbázist használják.
   [assembly: CollectionBehavior(DisableTestParallelization = true)]

   namespace WorkshopWeb.Tests;

   public class TestDatabase
   {
       public const string Connection =
           @"Server=(localdb)\MSSQLLocalDB;Database=WorkshopWebTests;"
           + "Trusted_Connection=True";

       // Tesztosztályonként egyszer: törlés, majd a migrációk.
       public TestDatabase()
       {
           using ApplicationDbContext context = CreateContext();
           context.Database.EnsureDeleted();
           context.Database.Migrate();
       }

       public ApplicationDbContext CreateContext()
       {
           DbContextOptions<ApplicationDbContext> options =
               new DbContextOptionsBuilder<ApplicationDbContext>()
               .UseSqlServer(Connection)
               .Options;
           return new ApplicationDbContext(options);
       }
   ```

   Mintaadat nincs benne, csak a kategóriák és a szerepkör (`HasData`). Minden teszt felveszi magának, ami kell neki: így nem zavarják egymást, és a dátumok sem avulnak el. Két segédmetódus adja: `AddWorkshopAsync(int capacity, int daysFromNow = 7)` és `AddUserAsync()`, mindkettő az új sor azonosítóját adja vissza.
2. `BookingServiceTests.cs`, a fejléce és két segédmetódusa:

   ```csharp
   public class BookingServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
   ```

   ```csharp
   // Minden hívás saját contextet kap, mint a weboldalon minden kérés.
   private async Task<BookingResult> BookAsync(
       int workshopId, string userId, int seats)
   {
       await using ApplicationDbContext context = database.CreateContext();
       return await CreateService(context).BookAsync(workshopId, userId, seats);
   }
   ```

   ```csharp
   private static BookingService CreateService(ApplicationDbContext context)
   {
       return new BookingService(context, NullLogger<BookingService>.Instance);
   }
   ```

   Itt térül meg, hogy a service mindent a konstruktorában kap: a tesztben mi adjuk oda. A `NullLogger` naplózó, amely nem ír sehová.
3. A szabályok tesztje:

   ```csharp
   [Theory]
   [InlineData(2, BookingResult.Success)]
   [InlineData(3, BookingResult.NotEnoughSeats)]
   public async Task Book_TwoSeatsLeft_AcceptsAtMostTwo(
       int seats, BookingResult expected)
   {
       int workshopId = await database.AddWorkshopAsync(capacity: 5);
       await BookAsync(workshopId, await database.AddUserAsync(), seats: 3);

       BookingResult result =
           await BookAsync(workshopId, await database.AddUserAsync(), seats);

       Assert.Equal(expected, result);
   }
   ```

   Ugyanígy: `Book_FreeSeats_Succeeds`, `Book_Twice_IsRejected`, `Book_PastWorkshop_IsRejected`, `Cancel_OthersBooking_IsRejected`. Az elutasított műveletnél azt is ellenőrizd, hogy az adatbázis nem változott.
4. A 10.5 helyzete, tesztként:

   ```csharp
   [Fact]
   public async Task Book_TwelveAtOnce_NeverOverbooks()
   {
       int workshopId = await database.AddWorkshopAsync(capacity: 5);
       List<string> userIds = [];
       List<ApplicationDbContext> contexts = [];
       for (int i = 0; i < 12; i++)
       {
           userIds.Add(await database.AddUserAsync());
           contexts.Add(database.CreateContext());
           // Nyitott kapcsolattal várnak a rajtra, különben nem egyszerre indulnának.
           await contexts[i].Database.OpenConnectionAsync();
       }

       BookingResult[] results = await Task.WhenAll(contexts.Select((context, i) =>
           CreateService(context).BookAsync(workshopId, userIds[i], seats: 1)));

       contexts.ForEach(context => context.Dispose());
       Assert.Equal(5, results.Count(r => r == BookingResult.Success));
       Assert.Equal(5, await CountSeatsAsync(workshopId));
   }
   ```

   Mind a tizenkét jelentkezésnek saját contextje van: egy `DbContext` egyszerre csak egy műveletet tud végezni.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 16 zöld teszt |
| *SQL Server Object Explorer* | a `WorkshopWeb` mellett megjelent a `WorkshopWebTests` |
| A `BookAsync`-ból kiveszed a `WITH (UPDLOCK)`-ot | `Book_TwelveAtOnce_NeverOverbooks` piros: `Expected: 5`, `Actual: 12`. Írd vissza |
| A `CancelAsync`-ból kiveszed a `b.UserId == userId` feltételt | `Cancel_OthersBooking_IsRejected` piros. Írd vissza |

> **Figyeld meg: a zöld teszt is hazudhat.** Ennek a tesztnek az első változatában nem volt ott az `OpenConnectionAsync`. Zöld volt, és zöld maradt akkor is, amikor kivettük a zárolást! A kapcsolatok egymás után nyíltak meg, ezért a jelentkezések valójában nem egyszerre futottak. Egy tesztben csak akkor bízz, ha már láttad pirosnak: rontsd el, amit vizsgál, futtasd le, és utána javítsd vissza.

---

## 11.3 Az oldalak tesztje

**Cél:** a tesztek valódi kéréseket küldenek az alkalmazásnak: megnyílnak-e az oldalak, védettek-e a munkatársi címek, működik-e az űrlap.

> **Új elem: `WebApplicationFactory`**
>
> A `Microsoft.AspNetCore.Mvc.Testing` csomag (a verziólista legfelső `10.0.` eleme) elindítja az alkalmazást a memóriában, a saját `Program.cs`-eddel. A tőle kapott `HttpClient` úgy viselkedik, mint egy egyszerű böngésző: követi az átirányítást, és megjegyzi a sütiket, JavaScriptet viszont nem futtat.

**Működés:**

1. `WorkshopWebFactory.cs`. A beállításokat felülírjuk, és az első munkatársat is innen kapja az alkalmazás:

   ```csharp
   public class WorkshopWebFactory : WebApplicationFactory<Program>
   {
       public const string StaffEmail = "munkatars@example.com";
       private const string Password = "teszt1234";

       public TestDatabase Database { get; } = new();

       protected override void ConfigureWebHost(IWebHostBuilder builder)
       {
           builder.UseSetting("ConnectionStrings:DefaultConnection",
               TestDatabase.Connection);
           builder.UseSetting("Staff:Email", StaffEmail);
           builder.UseSetting("Staff:Password", Password);
       }

       // Az átirányítást nem követi, hogy a teszt lássa.
       public HttpClient CreateAnonymousClient()
       {
           return CreateClient(new WebApplicationFactoryClientOptions
           {
               AllowAutoRedirect = false
           });
       }
   ```

   Ez a jelszó nem titok: csak a tesztadatbázisban él, amelyet minden futás töröl.
2. Űrlapot küldeni token nélkül nem lehet (4. fejezet). A teszt ezért azt teszi, amit a böngésző: letölti az oldalt, és a benne talált tokent is visszaküldi.

   ```csharp
   public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client,
       string pageUrl, string postUrl, Dictionary<string, string> fields)
   {
       string html = await client.GetStringAsync(pageUrl);
       Match token = Regex.Match(html,
           @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
       fields["__RequestVerificationToken"] = token.Groups[1].Value;
       return await client.PostAsync(postUrl, new FormUrlEncodedContent(fields));
   }
   ```

3. Erre épül két további segéd: a `CreateVisitorClientAsync` regisztrál egy új látogatót, a `CreateStaffClientAsync` belép munkatársként. Mindkettő a már belépett klienst adja vissza, a süti benne marad.
4. `PageTests.cs`, a megnyíló és a hiányzó oldalak:

   ```csharp
   public class PageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
   {
       [Theory]
       [InlineData("/")]
       [InlineData("/workshops")]
       [InlineData("/workshops?search=nincs+ilyen&pageNumber=99")]
       [InlineData("/workshops/calendar/2027/1")]
       [InlineData("/categories")]
       [InlineData("/account/login")]
       public async Task PublicPage_ReturnsOk(string url)
       {
           HttpResponseMessage response =
               await factory.CreateAnonymousClient().GetAsync(url);

           Assert.Equal(HttpStatusCode.OK, response.StatusCode);
       }
   ```

   Ez a legolcsóbb teszt, mégis sokat ér: ha egy nézetben elgépelsz egy kifejezést, vagy egy modell `null`, az oldal 500-at ad, és a teszt szól.
5. A jogosultság. Ha valaki egy átalakításnál letörli az `[Authorize]` sort, az oldal ugyanúgy működik tovább, senkinek nem tűnik fel. A tesztnek igen:

   ```csharp
   [Theory]
   [InlineData("/workshops/create")]
   [InlineData("/bookings")]
   [InlineData("/admin/users")]
   public async Task ProtectedPage_Anonymous_RedirectsToLogin(string url)
   {
       HttpResponseMessage response =
           await factory.CreateAnonymousClient().GetAsync(url);

       Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
       Assert.StartsWith("/account/login",
           response.Headers.Location!.PathAndQuery);
   }
   ```

   Ugyanígy a `StaffPage_Visitor_IsDenied`: belépett látogatóval a `/workshops/create` és a `/admin/users` a `/account/denied` címre visz.
6. Az űrlap, a hibás változat:

   ```csharp
   [Fact]
   public async Task Create_WithoutTitle_ShowsFormAgain()
   {
       HttpClient client = await factory.CreateStaffClientAsync();
       Dictionary<string, string> fields = CreateFields();
       fields["Title"] = "";

       HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
           client, "/workshops/create", "/workshops/create", fields);

       Assert.Equal(HttpStatusCode.OK, response.StatusCode);
       string html = await WorkshopWebFactory.ReadTextAsync(response);
       Assert.Contains("A cím megadása kötelező.", html);
       Assert.Contains("Illatos gyertyák", html);
   }
   ```

   Az utolsó sor azt ellenőrzi, hogy a már beírt adatok megmaradtak.
7. Írd meg hozzá a párját is (hibátlan űrlap → átirányítás az adatlapra, ott a cím és az üzenet), valamint a `PostWithoutToken_IsRejected` (400) és a `Book_Visitor_SeesBookingInList` tesztet.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 31 zöld teszt, néhány másodperc |
| Az Admin terület `UsersController`-éről törlöd az `[Authorize]` sort | két teszt piros. Írd vissza |
| A `Program.cs`-ben kikapcsolod az `AutoValidateAntiforgeryTokenAttribute`-ot | `PostWithoutToken_IsRejected` piros. Írd vissza |
| `dotnet test` a megoldás mappájában | `Passed!  - Failed:     0, Passed:    31` |

> **Figyeld meg: ékezetek a HTML-ben.** Az `Assert.Contains("A cím megadása kötelező.", html)` elsőre elbukik, pedig a böngészőben ott a szöveg. Ami C#-kifejezésből vagy tag helperből kerül az oldalra (`@workshop.Title`, `ViewData`, hibaüzenet), abban a Razor kódolja az ékezetes betűket (`&#xED;`), a böngésző pedig visszafejti. A `.cshtml`-be közvetlenül írt szöveg viszont úgy marad, ahogy beírtad. Hogy ne kelljen fejben tartani, melyik honnan jön, a teszt mindig fejtse vissza:
>
> ```csharp
> // A kifejezésből kiírt ékezetes betűk kódolva vannak: &#xE9;
> public static async Task<string> ReadTextAsync(HttpResponseMessage response)
> {
>     return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
> }
> ```

---

## 11.4 Hibából teszt

**Cél:** ami egyszer elromlott, ne romolhasson el még egyszer észrevétlenül.

A 2. fejezetben a naptár útvonalánál korlátoztuk az évet: `range(2000,2100)`. Ennek története van. Az első változatban csak `{year:int}` állt, és a `/workshops/calendar/0/1` cím 500-as hibát adott, mert nulladik évből nem lehet `DateTime`-ot készíteni. Ha egy hibát találsz, ez a sorrend:

1. Írj rá tesztet. Legyen piros: ezzel bizonyítod, hogy tényleg azt a hibát fogtad meg.
2. Javítsd ki. A teszt zöld lesz.
3. A teszt marad. Ha valaki egy év múlva „leegyszerűsíti” az útvonalat, szólni fog.

```csharp
[Theory]
[InlineData("/workshops/details/999999")]
[InlineData("/workshops/calendar/0/1")]
[InlineData("/workshops/calendar/2027/13")]
public async Task UnknownPage_ReturnsNotFound(string url)
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az útvonalból ideiglenesen törlöd a `:range(2000,2100)` részt, és futtatod a tesztet | a három sorból a `/workshops/calendar/0/1` piros |
| Visszaírod, *Run All Tests* | 34 zöld teszt: három `InlineData`, három teszt |

> **Mit érdemes tesztelni?** Azt, ami pénzbe, adatba vagy bizalomba kerül, ha elromlik: jogosultság, foglalás, számolás, mentés. A gombok színét, a szövegek pontos helyét ne: minden átfogalmazásnál pirosak lennének, és hamar megszoknád, hogy a piros nem jelent semmit.

> **Háttér: amikor a böngésző is kell**
>
> A 7. fejezet JavaScriptjét ezek a tesztek nem futtatják le. Arra böngészőt vezérlő eszköz való, például a Playwright: C#-ból is használható, megnyitja az oldalt, gépel, kattint, és megvárja az eredményt. Ez a jegyzet is így készült: az *Ellenőrizd* táblázatok nagy részét egy ilyen program játszotta végig. Az ilyen teszt lassabb és kényesebb, ezért kevés van belőle, a legfontosabb utakra. A cégeknél a tesztek minden feltöltés után maguktól lefutnak egy szerveren (folyamatos integráció), és piros teszttel a változtatás nem kerülhet be a közös kódba.

---

## Mi a hiba?

**A)** `Assert.Equal(errors.Count, 1);` A teszt működik. Mi lesz félrevezető, ha elbukik?

**B)** Egy teszt felveszi a foglalkozást 2027. március 1-jére, és ellenőrzi, hogy lehet rá jelentkezni. Mikor lesz piros, és miért? Hogyan kerüli ezt el az `AddWorkshopAsync`?

**C)** A tesztadatbázis kapcsolati szövegében valaki ezt írja: `Database=WorkshopWeb`. Mi történik az első *Run All Tests* után?

**D)** Egy teszt a másikra épít: az első felvesz egy foglalkozást, a második annak az adatlapját nézi. Külön futtatva a második piros. Miért, és mi a megoldás?

**E)** Egy munkatárs az adatlapot nézi, a teszt `ReadTextAsync` nélkül, a nyers HTML-ben keres: `Assert.Contains("Törlés", html);` (a gomb felirata) és `Assert.Contains("Bögre festése", html);` (a foglalkozás címe). Kipróbálás nélkül: melyik zöld, melyik piros, és miért?

**F)** Az új teszt elsőre zöld, a fejlesztő továbblép. Mit hagyott ki?

## Gyakorló feladatok

1. **Lemondás.** Teszt arra, hogy elkezdődött foglalkozást nem lehet lemondani, és hogy a sikeres lemondás után a hely újra foglalható. Elkezdődött foglalkozásra a `BookAsync` nem enged jelentkezni: ezt a jelentkezést a `TestDatabase`-ben, közvetlenül az adatbázisba írd.
2. **Törlés.** Oldalteszt: munkatárs nem törölhet olyan foglalkozást, amelyre jelentkeztek. Mit ellenőrzöl a `DELETE` kérésnél, és mit az oldalon keresztüli törlésnél? A `DELETE` kérésnél a token fejlécben megy, mint a `workshops.js`-ben.
3. **Belépés.** Teszt a hibás jelszóra, és arra, hogy idegen `returnUrl` esetén a kezdőlapra jut a felhasználó.
4. **Keresd a hibát.** Kérj meg valakit, hogy rejtsen el három hibát a `WorkshopService`-ben. Hányat találnak meg a tesztjeid? Amelyiket nem, arra írj újat.

> **Vizsgaszemmel.** A tesztelés a vizsgán önálló témakör. Ha a feladat tesztet kér, a működő jó út mellé mindig írj legalább egy hibás esetet is: a határértéket vagy a jogosulatlan hozzáférést. A teszt nevéből derüljön ki, mit bizonyít.

---

# 12 – Teljesítmény és közzététel

| | |
|---|---|
| **Témakör** | lekérdezések száma, az N+1 probléma; vetítés (`Select`); gyorsítótár a nézetben; fejlesztői és éles beállítások; közzététel (publish); migráció az éles adatbázisban; szerveridő; ellenőrzőlista átadás előtt |
| **Előfeltétel** | 10. fejezet (a 12.3-hoz a 8. és a 9. is) |
| **Emlékeztető** | az API közzététele IIS alá: [Web API-jegyzet, függelék](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) |
| **Becsült idő** | 1 hét (kb. 4 óra) |
| **Mintakód** | [`samples/CH12`](samples/CH12): a fejezet végi állapot; innen indulsz: [`CH11`](samples/CH11) |

A saját gépeden tizennégy foglalkozással minden gyors. Ez a fejezet arról szól, mi lesz, ha több adat és több látogató van, és hogyan jut el az alkalmazás a gépedről egy szerverre.

**Olvasnivaló a fejezethez:** [Efficient Querying](https://learn.microsoft.com/ef/core/performance/efficient-querying) és [Host and deploy ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/?view=aspnetcore-10.0) (Microsoft Learn, angolul).

---

## 12.1 Szabad helyek a listában

**Cél:** a lista minden sorában ott a szabad helyek száma vagy a „Betelt” szó, és az oldalhoz továbbra is csak néhány lekérdezés kell.

A `BookingService`-ben már van `CountSeatsAsync`. Kézenfekvő a táblázat ciklusában minden sorra meghívni. Működik is. Az éles rendszerek egyik leggyakoribb lassulása viszont pontosan így születik:

| Oldal | Meghívva minden sorra | Egy lekérdezésben |
|---|---|---|
| lista, 5 sor | 8 lekérdezés | 3 lekérdezés |
| naptár, 9 sor | 10 lekérdezés | 1 lekérdezés |

Ez az **N+1 probléma**: egy lekérdezés a sorokért, és még egy minden egyes sorért. Száz sornál száz fölött van, és ha az adatbázis másik gépen fut, minden lekérdezés megfizeti az oda-vissza utat.

> **Új elem: vetítés (`Select`)**
>
> A `Select`-tel megmondod, mely oszlopok kellenek, és számolt értéket is kérhetsz. Az EF Core az egészet egyetlen SQL-lé fordítja. Nincs szükség `Include`-ra sem, mert a `Select`-ben használt kapcsolatokat magától hozzáveszi.

**Működés:**

1. `ViewModels/WorkshopListItem.cs`: `Id`, `Title`, `CategoryName`, `StartsAt`, `DurationHours`, `Price`, `IsForBeginners`, `FreeSeats`. A leírás nincs benne: a táblázat nem mutatja, ne is töltsük le.
2. A lista és a naptár is ezt használja, ezért a vetítést egyszer írjuk meg, a `WorkshopService` elején:

   ```csharp
   // A lista egy sora: csak a szükséges oszlopok, a szabad helyekkel együtt.
   private static readonly Expression<Func<Workshop, WorkshopListItem>> ToListItem =
       w => new WorkshopListItem
       {
           Id = w.Id,
           Title = w.Title,
           CategoryName = w.Category.Name,
           StartsAt = w.StartsAt,
           DurationHours = w.DurationHours,
           Price = w.Price,
           IsForBeginners = w.IsForBeginners,
           FreeSeats = w.Capacity - w.Bookings.Sum(b => b.Seats)
       };
   ```

   Az `Expression<…>` miatt az EF Core látja a lambda felépítését, és SQL-t tud belőle készíteni. Sima `Func<…>`-kal csak lefuttatni tudná, a memóriában.
3. A két lekérdezésben az `Include` helyett, a `ToListAsync` előtt: `.Select(ToListItem)`.
4. A `WorkshopListViewModel.Workshops`, a `Calendar.cshtml` és a `_WorkshopTable.cshtml` típusa `List<WorkshopListItem>` lesz. Az új oszlop:

   ```cshtml
   <td class="text-end">@(workshop.FreeSeats > 0 ? workshop.FreeSeats : "Betelt")</td>
   ```

**Képernyőkép:** a lista az új oszloppal.

<p class="figure"><img class="shot" src="img/web_free_seats.png" alt="Foglalkozások táblázat Szabad hely oszloppal, a Bögre festése sorában Betelt" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/workshops`, a konzolablak naplója | egyetlen `SELECT` hozza az öt sort, benne `COALESCE(SUM([b].[Seats]), 0)` |
| Egy foglalkozás, amelynek minden helye elkelt | „Betelt” |
| `/workshops/calendar/2027/1` | itt is ott az oszlop; `Executed DbCommand` egyszer szerepel (ha a kategóriamenüé is ott van, kétszer) |
| *Run All Tests* | minden teszt zöld: az átalakítás semmit nem rontott el |

> **Jó tudni:** ha mégis teljes objektumokat töltesz be, de csak megjelenítésre, az `AsNoTracking()` spórol: a context nem jegyzi meg az eredeti értékeket. Vetítésnél erre nincs szükség. Ne optimalizálj találgatásból: előbb nézd meg a naplóban, hány lekérdezés fut, és melyik lassú.

---

## 12.2 Gyorsítótár

**Cél:** a kategóriamenü percenként legfeljebb egyszer kérdezze le az adatbázist, akárhány látogató van.

> **Új elem: `<cache>`**
>
> A `<cache>` tag helper a belsejét egyszer állítja elő, eltárolja a kész HTML-t a szerver memóriájában, és a megadott ideig azt adja mindenkinek. Amíg érvényes, a benne lévő kód le sem fut.

**Működés:** a `_Layout.cshtml`-ben:

```cshtml
<cache expires-after="TimeSpan.FromMinutes(1)">
    <vc:category-menu></vc:category-menu>
</cache>
```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kétszer egymás után `/workshops`, közben a napló | először 4, másodszor 3 lekérdezés |
| Felveszel egy foglalkozást az *Üveg* kategóriába | a menüben legfeljebb egy perc múlva jelenik meg |

A második sor a gyorsítótár ára: egy ideig régi adatot látsz. Egy menünél ez nem gond. A szabad helyek számánál már az lenne.

> **Figyeld meg: kinek a nevét tároltuk el?** Tedd próbaképp a `<cache>` elembe a `_LoginPartial`-t is. Lépj be munkatársként, tölts be egy oldalt, majd nézd meg ugyanazt egy másik böngészőben, belépés nélkül. A fejlécben ez áll: „Korong munkatárs”, *Kilépés*. A gyorsítótár mindenkinek ugyanazt a HTML-t adja. Belépni nem lehet így más nevében, de egy számlázási címnél vagy egy orvosi adatnál ez is súlyos adatszivárgás. Ami személyes, az nem kerülhet közös gyorsítótárba.

---

## 12.3 Beállítások és közzététel

**Cél:** az alkalmazás a Visual Studio nélkül, éles beállításokkal fut.

> **Új elem: honnan jönnek a beállítások?**
>
> Az alkalmazás több helyről olvas, és a későbbi felülírja a korábbit:
>
> | Forrás | Mire való? |
> |---|---|
> | `appsettings.json` | ami mindenhol ugyanaz |
> | `appsettings.Development.json` | csak fejlesztés közben |
> | User Secrets | titkok a saját gépeden; csak fejlesztői környezetben olvassa |
> | környezeti változó | az éles szerver titkai és beállításai |
>
> A környezeti változó nevében a szintek közé két aláhúzásjel kerül: a `Staff:Email` párja `Staff__Email`, a kapcsolati szövegé `ConnectionStrings__DefaultConnection`.

**Működés:**

1. **Az adatbázis.** Éles adatbázison ne az `Update-Database` fusson a gépedről, hanem egy SQL-szkript, amelyet átadás előtt el is lehet olvasni:

   ```text
   Script-Migration -Idempotent -Output deploy.sql
   ```

   Az `-Idempotent` miatt a szkript minden migráció előtt megnézi, lefutott-e már, ezért többször is futtatható. A `HasData` sorai (kategóriák, szerepkör) benne vannak, a `UseSeeding` mintaadatai nincsenek: élesben nem is kellenek.
2. Hozz létre egy üres adatbázist `WorkshopWebProd` néven (*SQL Server Object Explorer*), és futtasd le rajta a szkriptet.
3. **Közzététel.** A projekt mappájában (*View → Terminal*):

   ```text
   dotnet publish -c Release -o ..\publish
   ```

   A `publish` mappában minden ott van, ami a futáshoz kell; a `.cs` és a `.cshtml` fájlok már lefordítva, a CSS és a JavaScript tömörítve is.
4. **Indítás** a `publish` mappából, PowerShellben. A környezetet nem kell megadni: ha nincs beállítva, `Production`.

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=WorkshopWebProd;Trusted_Connection=True"
   $env:Staff__Email = "munkatars@example.com"
   $env:Staff__Password = "«az első munkatárs jelszava»"
   dotnet WorkshopWeb.dll --urls http://localhost:5080
   ```

   A `launchSettings.json` csak a Visual Studióé, a közzétett változat nem olvassa. Ha a munkatárs fiókja már létrejött, a két `Staff__` változóra többet nincs szükség.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `http://localhost:5080` | a kezdőlap, formázva; foglalkozás még nincs |
| Belépés az első munkatársként, új foglalkozás | működik, és a fejlesztői adatbázisba nem kerül bele |
| F12, *Network*: `bootstrap.min.css` | a válasz fejlécében `Content-Encoding: br` vagy `gzip` |
| Állítsd le, írd el a kapcsolati szövegben az adatbázis nevét, indítsd el a `Staff__` változók nélkül, és nyisd meg a kezdőlapot | a 8. fejezet hibaoldala, részletek nélkül; a részletek a konzolablakban |
| A `deploy.sql` futtatása másodszor | nem változtat semmin |

> **Jó tudni:** ha a szkriptet az `sqlcmd` paranccsal futtatod, az `-I` kapcsoló is kell. Nélküle az Identity egyik indexénél `CREATE INDEX failed … 'QUOTED_IDENTIFIER'` a hiba.

> **Figyeld meg: hány óra van a szerveren?** A bérelt szerverek és a konténerek órája többnyire UTC szerint jár, télen egy, nyáron két órával a magyar idő mögött. A `DateTime.Now` ott mást ad, mint a gépeden: egy már elkezdődött foglalkozásra még egy óráig lehetne jelentkezni. Kipróbáltunk egy rosszabb esetet is. A webszerver magyar időre volt állítva, az adatbázis-szerver UTC-re: a lista, ahol a `DateTime.Now`-ból `GETDATE()` lesz, még mutatta a foglalkozást, az adatlapja viszont azt írta, már nem lehet jelentkezni. Telepítéskor nézd meg mindkét gép időzónáját.

> **Háttér: hol futhat?**
>
> A közzétett mappa Windowson és Linuxon is elindul, ha a gépen van ASP.NET Core Runtime 10. Iskolai és céges Windows-szervereken gyakori az IIS, amely a kéréseket továbbadja az alkalmazásnak; Linuxon ezt a szerepet többnyire az nginx tölti be. A felhőszolgáltatóknál a mappát vagy a Git-tárolót kell feltölteni, a kapcsolati szöveget és a titkokat pedig a szolgáltató felületén, környezeti változóként megadni. A HTTPS tanúsítványát ilyenkor a webszerver vagy a szolgáltató kezeli.

---

## 12.4 Átadás előtt

**Cél:** egy lista, amelyen minden saját alkalmazásodnál végig tudsz menni.

| Terület | Kérdés | Fejezet |
|---|---|---|
| Útvonalak | Minden azonosítót kipróbáltál olyan értékkel is, amely nem létezik? 404 jön, nem 500? | 2, 8 |
| Űrlapok | Üresen, hosszú szöveggel, betűvel a szám helyén is elküldted? A beírt adatok megmaradnak? | 4, 5 |
| Mentés | Mentés után F5: nem lesz belőle két sor? | 4 |
| Törlés | `GET` kéréssel semmit nem lehet törölni vagy módosítani? | 4, 7 |
| Jogosultság | Kilépve és egyszerű látogatóként is végigírtad a védett címeket? | 9 |
| Saját adat | Az azonosító átírásával elérhető más adata? | 10 |
| Egyidejűség | Mi történik, ha ketten kattintanak egyszerre? | 8, 10 |
| Titkok | Van jelszó vagy kulcs a Git-tárolóban? A régebbi commitokban sincs? | 9 |
| Hibák | Éles módban mit lát a felhasználó, ha leáll az adatbázis? | 8 |
| Lekérdezések | Hány lekérdezés fut a legforgalmasabb oldalon? | 12 |
| Tesztek | Mind zöld? Mindegyiket láttad már pirosnak? | 11 |
| README | Más is el tudja indítani a leírásod alapján? | – |

---

## Mi a hiba?

**A)** `foreach (Workshop workshop in await context.Workshops.ToListAsync()) { … await context.Categories.FindAsync(workshop.CategoryId) … }` 200 foglalkozásnál legfeljebb hány lekérdezés fut le? És ha csak öt kategória van? (Segítség: a `FindAsync` előbb a contextben keres.)

**B)** `List<Workshop> all = await context.Workshops.ToListAsync(); return all.Where(w => w.CategoryId == id).Take(5).ToList();` Az eredmény helyes. Mi a baj vele, és melyik sort kell áthelyezni?

**C)** Valaki a *Jelentkezéseim* táblázatát teszi `<cache>` elembe, hogy gyorsabb legyen. Mit lát a második látogató?

**D)** A közzétett alkalmazás indításkor leáll: `Cannot open database "WorkshopWebProd"`. Honnan veszi a kapcsolati szöveget, és miért nem elég átírni a `publish` mappában az `appsettings.json`-t, ha környezeti változó is van?

**E)** Éles módban a hibaoldal helyett a kivétel részletei jelennek meg a látogatónak. Melyik környezeti változó maradt rossz értéken?

## Gyakorló feladatok

1. **Mérés.** Tölts fel ezer foglalkozást egy ciklussal a fejlesztői adatbázisba. Hasonlítsd össze a naptár egy zsúfolt hónapját vetítéssel és teljes objektumokkal. Az időt a böngésző *Network* lapján olvasd le: a naplóban az `Executed DbCommand` ideje a sorok átvitelét nem tartalmazza. A `/workshops` oldalon miért alig látszik különbség? Nézd meg azt is, segít-e egy index a `StartsAt` oszlopon.
2. **Frissülő menü.** A kategóriamenü új foglalkozás felvétele után azonnal frissüljön. (Az `IMemoryCache` kulcs alapján törölhető; ehhez a gyorsítótárat a nézetből a nézetkomponensbe kell költöztetni.)
3. **README.** Írj leírást az alkalmazáshoz: mire való, mi kell hozzá, hogyan indul el egy frissen klónozott mappából, milyen beállításokat vár. Add oda valakinek, aki még nem látta, és ne segíts neki.
4. **Egy óra.** Gyűjtsd ki az összes helyet, ahol a program a mostani időt használja. Hogyan oldanád meg, hogy mind ugyanabból az órából dolgozzon, és tesztben be is lehessen állítani? (Kiindulás: `TimeProvider`.)

> **Vizsgaszemmel.** A bemutató nem a te gépeden lesz. Próbáld ki egy másik gépen, tiszta mappából: klónozás, adatbázis, indítás. Ilyenkor derül ki a kimaradt migráció, a beégetett elérési út és a csak nálad beállított jelszó. A 12.4 táblázata a szóbeli kérdésekre is jó felkészülés.

---

# Függelék

---

## A. Régen így, most így

Az ASP.NET MVC már 2009 óta létezik, ezért az interneten rengeteg a régi minta. Az alapgondolat (controller, nézet, modell) ugyanaz maradt, a körítés viszont kétszer is megváltozott:

| Korszak | Miről ismered fel? |
|---|---|
| **ASP.NET MVC 5**, .NET Framework 4.x, csak Windowson | `using System.Web.Mvc;`, `Global.asax`, `Web.config`, `App_Start` mappa |
| **ASP.NET Core** a .NET 6 előtti sablonokkal | `Startup.cs`, benne `ConfigureServices` és `Configure` |
| **ASP.NET Core**, mai sablon | egyetlen `Program.cs`, `WebApplication.CreateBuilder(args)` |

A középső korszak kódja ma is használható: ami a `ConfigureServices`-ben volt, az a `builder.Services` sorai közé kerül, ami a `Configure`-ban, az a `builder.Build()` után. Az elsőét át kell írni. A gyakoribb megfelelések:

| MVC 5 | ASP.NET Core |
|---|---|
| `Global.asax`, `App_Start\RouteConfig.cs` | `Program.cs`, `MapControllerRoute` |
| `Web.config`: `connectionStrings`, `appSettings` | `appsettings.json`, User Secrets, környezeti változó |
| `App_Start\BundleConfig.cs`, `@Styles.Render`, `@Scripts.Render` | `<link>` és `<script>` elem, `asp-append-version`, `MapStaticAssets` |
| `App_Start\Startup.Auth.cs` (OWIN) | `AddIdentity`, `UseAuthentication` a `Program.cs`-ben |
| `<customErrors>` a `Web.config`-ban | `UseExceptionHandler`, `UseStatusCodePagesWithReExecute` |
| külön NuGet-csomag a függőségek átadásához | beépített: `AddScoped`, konstruktor-paraméter |
| külön `Controller` és `ApiController` ősosztály, `IHttpActionResult` | közös alap, mindenhol `IActionResult` |
| `return HttpNotFound();` | `return NotFound();` |
| `return new HttpStatusCodeResult(400);` | `return BadRequest();`, `return StatusCode(400);` |
| `Json(adat, JsonRequestBehavior.AllowGet)` | `Json(adat)` |
| `[Bind(Include = "Title,Price")]` | `[Bind("Title,Price")]`, de jobb a külön űrlapmodell |
| `HttpPostedFileBase` | `IFormFile` |
| `Session["kosar"] = …` | `HttpContext.Session.SetString("kosar", …)`, előtte `AddSession`, `UseSession` |
| `Request.IsAjaxRequest()` | nincs; a fejlécet magad nézed meg, vagy külön actiont írsz |
| `@Html.Action("Menu", "Categories")` | nézetkomponens: `<vc:category-menu>` (6.4) |
| `@Html.Partial("_Card", model)` | `<partial name="_Card" model="model" />` |
| `@helper Ar(int ft) { … }` | részleges nézet, vagy metódus a `@functions { … }` blokkban |
| `Enable-Migrations`, majd `Add-Migration` | rögtön `Add-Migration` |
| EF6: a kapcsolt adat magától betöltődik (`virtual`) | `Include` vagy `Select` nélkül `null` |
| csak IIS alatt fut | önállóan is fut; IIS alatt a Hosting Bundle telepítése után |

**Ami megmaradt, csak ritkábban látod.** A `@Html.` segédmetódusok többsége ma is működik. Ez a kettő ugyanazt a mezőt adja:

```cshtml
@Html.TextBoxFor(m => m.Title, new { @class = "form-control" })
<input asp-for="Title" class="form-control">
```

A `@using (Html.BeginForm("Create", "Workshops"))` is, sőt a tokent is beleteszi az űrlapba. Az új kód azért tag helpereket használ, mert HTML-ként olvasható, és a szerkesztő is jobban támogatja.

**A `Web.config` sem tűnt el egészen.** A közzétett mappában ott van egy, de csak az IIS-nek szól: megmondja neki, melyik programnak adja tovább a kéréseket.

> **Hogyan használj régi leírást?** A gondolatmenetét vedd át, a kódját ne másold. Ha egy név nem fordul (`HttpNotFound`, `Session`, `IHttpActionResult`), a fenti táblázatban keresd a párját. Ha a leírás NuGet-csomagot telepíttet, előbb nézd meg, nincs-e ma már beépítve.

---

## B. Hibaelhárítás

**Hogyan olvasd a hibaoldalt?** Fejlesztői módban a legfelső sor a kivétel típusa és üzenete. Alatta a hívási lista: keresd meg az első olyan sort, amelyik a **te** fájlodra mutat. Ha a képernyőn csak a saját hibaoldalad látszik, a részletek a konzolablakban vannak.

### B.1 Oldalak és nézetek

| Üzenet vagy tünet | Ok | Megoldás |
|---|---|---|
| `The view 'X' was not found. The following locations were searched` | nincs ilyen nézet a felsorolt helyeken | a fájl neve az action neve legyen, a mappáé a controlleré |
| `The model item passed into the ViewDataDictionary is of type 'A', but this … requires … 'B'` | mást adtál a `View(…)`-nak, mint ami a nézet `@model` sorában áll | igazítsd össze a kettőt; részleges nézetnél add meg a `model` attribútumot |
| `NullReferenceException` a nézetben, a `Model.Count` körül | `return View();` modell nélkül | `return View(model);` |
| `NullReferenceException` a `Category.Name` körül | a kapcsolt adat nincs betöltve | `Include` vagy vetítés (3.4, 12.1) |
| `The following sections have been defined but have not been rendered … 'Script'` | elgépelt szakasznév | a layoutban `Scripts` van |
| 404, pedig az action létezik | elírt útvonal, vagy csak `[HttpPost]` változata van, és a címsorból `GET` megy | nézd meg az action feletti attribútumot |
| `The request matched multiple endpoints` | két action ugyanarra a címre és metódusra | egyik kapjon `[HttpPost]`-ot vagy más nevet |
| A link kattintásra más területre visz | az `asp-area` öröklődik az aktuális oldaltól | `asp-area=""` (9.4) |
| A CSS nem frissül | a böngésző a régit tárolja | `asp-append-version="true"`, Ctrl+F5 |

### B.2 Űrlapok

| Üzenet vagy tünet | Ok | Megoldás |
|---|---|---|
| 400 mentéskor, üres vagy „nem tudjuk feldolgozni” oldal | hiányzik a token | `<form asp-action="…">` vagy `method="post"`; `fetch`-nél fejléc (7.1) |
| Egy mező mindig `null` vagy 0 | a `name` nem egyezik a tulajdonság nevével, vagy a tulajdonságnak nincs `set`-je | `asp-for`; ellenőrizd a *Network* fülön, mit küld a böngésző |
| Hibás adatnál a lenyíló lista üres vagy hibát dob | a listát a `POST` ágon nem töltötted fel újra | közös metódus mindkét ágban (4. fejezet) |
| Az `1,5` nem fogadható el, vagy 15 lesz belőle | a szerver más kultúrával olvas | `UseRequestLocalization("hu-HU")`, és a böngészőoldali ellenőrzés magyar beállítása (5.4) |
| F5 után kétszer van bent az adat | mentés után `View` | `RedirectToAction` (4.2) |

### B.3 Adatbázis

| Üzenet | Ok | Megoldás |
|---|---|---|
| `Cannot open database "X" requested by the login` | nincs ilyen adatbázis, vagy más szerverre mutat a kapcsolati szöveg | `Update-Database`; nézd át az `appsettings.json`-t |
| `Invalid object name 'X'`, `Invalid column name 'X'` | a modell már új, az adatbázis még régi | `Add-Migration`, `Update-Database` |
| `The model for context … has pending changes. Add a new migration before updating the database.` | módosítottad az osztályt, de nem készült róla migráció | `Add-Migration` |
| `The LINQ expression … could not be translated` | olyan C#-metódus van a lekérdezésben, amelynek nincs SQL-párja | a feltételt írd ki közvetlenül, vagy a `ToListAsync` után szűrj |
| `A second operation was started on this context instance before a previous operation completed` | hiányzó `await`, vagy két lekérdezés egyszerre | `await` minden `…Async` elé, egymás után |
| `Cannot access a disposed context instance` | `async void`, vagy egy meg nem várt művelet | `async Task`, `await` |
| `The instance of entity type 'X' cannot be tracked because another instance with the same key value …` | ugyanazt a sort betöltötted, majd egy másik objektummal is menteni akarod | a betöltött objektum tulajdonságait írd át (4.3) |

### B.4 Indítás, csomagok, jogosultság

| Üzenet vagy tünet | Ok | Megoldás |
|---|---|---|
| `Unable to resolve service for type 'X' while attempting to activate 'Y'` | az `X` nincs regisztrálva | `builder.Services.AddScoped<X>();` |
| A NuGet nem telepíti az EF Core-t: nem kompatibilis a `net10.0`-val | 11-es verziót választottál | a verziólistából a legfelső `10.0.` |
| Belépés után a védett oldalak újra a belépéshez visznek, pedig a fejlécben ott a neved | az `UseAuthorization` megelőzi az `UseAuthentication`-t | cseréld meg a két sort (9.1) |
| Friss munkatársi joggal is „Nincs jogosultságod” | a süti még a régi szerepkört tartalmazza | új belépés (9.4) |
| Közzétett változat: a beállítások hiányoznak | más mappából indítottad | a `publish` mappából indítsd (12.3) |

---

## C. MySQL és MariaDB

A XAMPP adatbázisa a **MariaDB**, a MySQL közeli rokona. A mintaalkalmazás néhány módosítással ezen is fut. Mindent kipróbáltunk MySQL 8.4-gyel és MariaDB-vel (10.4 és 10.11). A kész változat a [`samples/APPENDIX-C-MYSQL`](samples/APPENDIX-C-MYSQL) mappában van, a 12. fejezet végállapotából készült.

### C.1 A módosítások

1. **Csomag.** A `Microsoft.EntityFrameworkCore.SqlServer` helyett `MySql.EntityFrameworkCore` (a verziólista legfelső `10.0.` eleme).
2. **Kapcsolati szöveg** a XAMPP alapbeállításaival:

   ```json
   "DefaultConnection": "Server=localhost;Port=3306;Database=workshop_web;User=root;Password=;CharSet=utf8mb4"
   ```

3. **`Program.cs`:** `UseSqlServer` helyett `UseMySQL`, és a kapcsolati szöveg után egy `!`.
4. **Migrációk.** Az SQL Serverhez készült migrációk itt nem használhatók. Töröld a `Migrations` mappát, és készíts egy új `InitialCreate`-et. Az `Up` metódus első sora legyen: `migrationBuilder.Sql("ALTER DATABASE CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;");`. A kódolás itt is és a kapcsolati szövegben is kell: egy `latin1` beállítású szerver az `ő` és az `ű` helyett szó nélkül `o`-t és `u`-t tárol.
5. **Zárolás** (10.5):

   ```csharp
   .FromSql($"SELECT * FROM Workshops WHERE Id = {workshopId} FOR UPDATE")
   ```

6. **Ütközésfigyelés** (8.4). A MySQL-ben nincs `rowversion`, a változatszámot mi léptetjük. A modellben, az űrlapmodellben és az `UpdateAsync`-ban:

   ```csharp
   [ConcurrencyCheck]
   public int Version { get; set; }
   ```

   ```csharp
   public int Version { get; set; }
   ```

   ```csharp
   context.Entry(workshop).Property(w => w.Version).OriginalValue = form.Version;
   workshop.Version = form.Version + 1;
   ```

### C.2 Csak MariaDB: az `Update-Database` hibája

MySQL-lel az `Update-Database` működik. MariaDB-vel (tehát XAMPP-pal is) ezzel áll le:

```text
Unable to cast object of type 'System.DBNull' to type 'System.Int64'.
```

A migráció előtt az EF Core zárolást kér, hogy ketten ne módosítsák egyszerre az adatbázist. A csomag a várakozási időnek `-1`-et ad, ami a MySQL-ben „bármeddig”, a MariaDB-ben viszont hibás érték. Megoldás egy **interceptor**: olyan osztály, amely az elküldés előtt beleszólhat az SQL-parancsba.

```csharp
// A MariaDB két ponton tér el attól, amit a MySQL-szolgáltató a migráció
// zárolásánál vár: a -1 (korlátlan várakozás) nála hibás érték, és a válasz int.
public class MariaDbLockInterceptor : DbCommandInterceptor
{
    public override InterceptionResult<object> ScalarExecuting(DbCommand command,
        CommandEventData eventData, InterceptionResult<object> result)
    {
        if (command.CommandText.StartsWith("SELECT GET_LOCK(", StringComparison.Ordinal))
        {
            command.CommandText = command.CommandText.Replace(",-1)", ",60)");
        }
        return result;
    }

    public override object? ScalarExecuted(DbCommand command,
        CommandExecutedEventData eventData, object? result)
    {
        return command.CommandText.StartsWith("SELECT GET_LOCK(", StringComparison.Ordinal)
            && result is int value
            ? (long)value
            : result;
    }
}
```

A `Program.cs`-ben a `UseMySQL(…)` után: `.AddInterceptors(new MariaDbLockInterceptor())`. MySQL mellett sem okoz gondot, tehát maradhat a kódban. (Ez a `MySql.EntityFrameworkCore` 10.0.12-es változatára igaz; egy későbbi kijavíthatja, akkor az osztály törölhető.)

MariaDB-vel az `Update-Database` a végén ezt is kiírhatja: `An error occurred using a transaction.` Ha utána a `Done.` sor áll, a migráció sikerült: az adatbázisban ott vannak a táblák és a kezdőadatok.

### C.3 Meglévő adatbázisból

Ha az adatbázis már készen van (a vizsgán gyakori), nem te írod az osztályokat, hanem az EF Core készíti el a táblákból:

```text
Scaffold-DbContext "Server=localhost;Port=3306;Database=…;User=root;Password=" MySql.EntityFrameworkCore -OutputDir Models
```

Migráció ilyenkor nincs. (Ha az osztályaidban `DateOnly` vagy `TimeOnly` van, értékátalakító is kell hozzájuk: Web API-jegyzet, kiegészítők, B.5.) A lépéseket és a generált kód rendbetételét a [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) írja le részletesen; a kapott context és az osztályok MVC-ben ugyanúgy használhatók.

---

## D. Puska

**Milyen választ ad az action?**

| Hívás | Mit kap a böngésző? |
|---|---|
| `View(model)` | HTML-oldal, 200 |
| `PartialView("_WorkshopList", model)` | HTML-részlet, layout nélkül |
| `RedirectToAction(nameof(Index))` | 302, a böngésző új `GET` kérést küld |
| `Json(adat)` | JSON |
| `NotFound()`, `BadRequest()`, `Conflict("…")` | 404, 400, 409 |
| `NoContent()` | 204, törzs nélkül |

**Honnan jön a paraméter értéke?** Sorrendben: űrlapmező, útvonal, query string. Azonos név esetén az előbbi nyer.

**Tag helperek**

| Hol? | Mit írsz? |
|---|---|
| link, űrlap | `asp-controller`, `asp-action`, `asp-route-id`, `asp-area`, `asp-all-route-data` |
| mező | `<label asp-for>`, `<input asp-for>`, `<textarea asp-for>`, `<select asp-for asp-items>` |
| hiba | `<span asp-validation-for>`, `<div asp-validation-summary="ModelOnly">` |
| részlet | `<partial name model>`, `<vc:category-menu>`, `<cache expires-after>` |
| fájl | `asp-append-version="true"` |

**Adat átadása a nézetnek**

| Eszköz | Mikor? |
|---|---|
| modell, nézetmodell | mindig ez az első választás |
| `ViewData` | az oldal címe és hasonló apróságok a layoutnak |
| `TempData` | egy üzenet a következő oldalra, átirányítás után |

**Parancsok a *Package Manager Console*-ban**

| Parancs | Mit csinál? |
|---|---|
| `Add-Migration Név` | migráció a modell változásaiból |
| `Remove-Migration` | az utolsó, még le nem futtatott migráció törlése |
| `Update-Database` | a hiányzó migrációk futtatása |
| `Update-Database Név` | vissza- vagy előrelépés a megadott migrációig |
| `Drop-Database` | a teljes adatbázis törlése |
| `Script-Migration -Idempotent` | SQL-szkript az éles adatbázishoz |
