# ASP.NET Core MVC: II. rész

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school">
<img src="img/school-logo.png" alt="logó">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
<p class="cover-title">ASP.NET Core MVC</p>
<p class="cover-sub">II. rész: ami a munkahelyen vár</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A II. részről

**Kinek szól?** Annak, aki az [I. részt](aspnet-mvc-notes.md) (1–12. fejezet) végigdolgozta, és fejlesztőként ASP.NET-es projekthez szeretne csatlakozni. A tananyag itt túllép a programtanterven és a vizsgán.

**Mivel több?** Az I. rész végén van egy működő alkalmazás. A II. rész arról szól, ami egy munkahelyi projektben köré épül: hogyan dolgozik rajta egyszerre több ember, hogyan bírja a sok adatot és a hibázó külső szolgáltatást, hogyan kerül ki élesbe, és mit kezdesz egy tízéves kóddal.

**Hogyan épül fel?** Ugyanúgy, mint az I. rész, és ugyanazon az alkalmazáson, a **Korong Kézművesházon**. Az alap a 12. fejezet végi állapot. A 13–18. fejezetet érdemes sorban végigvenni, a többit tetszőleges sorrendben is lehet. A 25–28. fejezet egyetlen webáruház négy lépésben: ezt akkor is elkezdheted, ha csak az I. résszel végeztél, a fejezetek eleje megmondja, mit kell hozzá átvenned. A 29–30. fejezet az irodai munkát támogatja (rendelés, jóváhagyás, import, kimutatás), a 31. azoknak szól, akik a keresőből érkeznek. A 32–33. fejezet fórumot és privát üzenetváltást ad az oldalhoz; vizsgaremekhez ezt a kettőt is elkezdheted az I. rész után.

**Elakadtál?** A fejezetek végállapota, magyarázó megjegyzésekkel, a [`samples`](samples) mappában van. Bármelyik fejezetet elkezdheted az előző mappájából; az indítás menetét és a szükséges titkokat a [README.md](samples/README.md) írja le.

**Új jelölések.** Az **Elmélet** doboz a fogalmak és a döntések hátterét adja. A fejezetek végén a *Vizsgaszemmel* helyett **Interjún** doboz áll. Az, hogy melyik téma milyen szinten várható el, szakmai becslés, nem felmérés eredménye.

<!-- pdf-page-break -->

## Fejezetek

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
| E | Függelék: TypeScript C#-osoknak | junior | lektorálásra vár |
| F | Függelék: interjúra készülve | minden szint | lektorálásra vár |
| G | Függelék: merre tovább? | minden szint | lektorálásra vár |

---

# 13 – Repository és unit of work

| | |
|---|---|
| **Témakör** | repository minta, általános és saját repository, `IRepository<T>`; unit of work; interfész és függőség megfordítása; tesztelés adatbázis nélkül; mikor árt a minta |
| **Előfeltétel** | 08. és 11. fejezet |
| **Emlékeztető** | szolgáltatásréteg, `AddScoped`: 8.1; változáskövetés: 4.3; ütköző mentések: 8.4 |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH13`](samples/CH13): a fejezet végi állapot; innen indulsz: [`CH12`](samples/CH12) |

A 8. fejezetben a controllerből kikerült az adatbázis, és a szolgáltatásba költözött. Most onnan is továbbköltözik: a szolgáltatás csak annyit tud, hogy van egy hely, ahonnan foglalkozást kérhet, és ahová újat tehet. Azt, hogy a túloldalon EF Core és SQL Server van, egyetlen mappa tudja. Ezt a szerkezetet sok munkahelyi projektben megtalálod, ezért akkor is érdemes ismerni, ha a sajátodban végül nem ezt választod.

**Olvasnivaló a fejezethez:** [Designing the infrastructure persistence layer](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design) és [Choosing a testing strategy](https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy) (Microsoft Learn, angolul).

> **Elmélet: a két minta**
>
> Mindkettő Martin Fowler *Patterns of Enterprise Application Architecture* című könyvéből (2002) terjedt el.
>
> - **Repository** (tároló): úgy viselkedik, mint egy memóriában lévő gyűjtemény. Kérsz tőle, beleteszel, kiveszel belőle. Hogy ebből milyen SQL lesz, az a repository magánügye.
> - **Unit of work** (munkaegység): számon tartja, mi változott egy művelet közben, és a végén egyszerre írja ki. Vagy minden változás bekerül, vagy egyik sem.
>
> Ha ez ismerős, nem véletlen: a `DbSet<T>` egy repository, a `DbContext` pedig egy unit of work. A Microsoft leírása is így nevezi őket. A saját repository tehát nem új képességet ad, hanem egy **határt**, amelynek a túloldalán az EF Core már nem látszik. A 13.5 feladatban erre visszatérünk, mert a határnak ára is van.

---

## 13.1 Általános repository

**Cél:** a munkatársak kategóriát vehetnek fel, átnevezhetik, és az üreset törölhetik. Ez az első CRUD az alkalmazásban, amelynek a szolgáltatása nem lát contextet.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/admin/categories` | a kategóriák, *Módosítás* és *Törlés* gombbal |
| `/admin/categories/create` | új kategória űrlapja |
| `/admin/categories/edit/3` | a 3. kategória átnevezése |
| `POST /admin/categories/delete/3` | törlés, ha nincs benne foglalkozás |

> **Új elem: interfész és megvalósítás külön**
>
> Az interfész azt írja le, **mit** lehet kérni, az osztály azt, **hogyan** készül el. A szolgáltatás konstruktorában az interfész áll, a kettőt a `Program.cs` köti össze:
>
> ```csharp
> builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
> ```
>
> Aki `IUnitOfWork`-öt kér, `UnitOfWork`-öt kap. A tesztben ugyanoda mást adhatsz.

> **Elmélet: a függőség megfordítása**
>
> Eddig a szolgáltatás függött az EF Core-tól: a felső réteg az alsótól. Az interfésszel ez megfordul. Az `IRepository<T>` azt fogalmazza meg, amire a szolgáltatásnak szüksége van, és az EF-es osztály alkalmazkodik hozzá. Ez a SOLID elvek közül a **D** (*dependency inversion*): a fontos döntéseket tartalmazó kód ne függjön a technikai részletektől, hanem mindkettő egy közös megállapodástól. A DI-konténer ennek az eszköze, nem maga az elv.

**Működés:**

1. Új mappa: `Repositories`. Az első interfész minden egyedre jó, ezért típusparamétere van:

   ```csharp
   // Úgy viselkedik, mint egy gyűjtemény. Menteni az IUnitOfWork tud.
   public interface IRepository<T> where T : class
   {
       Task<List<T>> GetAllAsync();
       Task<List<T>> GetWhereAsync(Expression<Func<T, bool>> condition);
       Task<bool> AnyAsync(Expression<Func<T, bool>> condition);
       Task<T?> FindAsync(int id);
       void Add(T entity);
       void Remove(T entity);
   }
   ```

   A feltétel típusa `Expression<Func<T, bool>>`, nem sima `Func<T, bool>`. Az elsőből az EF ki tudja olvasni, mi van a lambdában, és SQL-t készít belőle. A másodikat csak meghívni lehetne, ahhoz pedig az összes sort le kellene tölteni.
2. A megvalósítás a `Set<T>()` metódust használja, amely a típus alapján adja vissza a megfelelő táblát:

   ```csharp
   public class Repository<T>(ApplicationDbContext context) : IRepository<T>
       where T : class
   {
       // A leszármazott osztályok is ezt használják.
       protected ApplicationDbContext Context { get; } = context;

       public async Task<List<T>> GetAllAsync()
       {
           return await Context.Set<T>().ToListAsync();
       }

       public async Task<List<T>> GetWhereAsync(Expression<Func<T, bool>> condition)
       {
           return await Context.Set<T>().Where(condition).ToListAsync();
       }
       // … az AnyAsync, a FindAsync, az Add és a Remove ugyanígy, egy-egy sorban
   }
   ```

3. A mentés külön interfész:

   ```csharp
   public interface IUnitOfWork
   {
       // Minden repository összegyűlt változása egyetlen tranzakcióban.
       Task SaveAsync();
   }
   ```

   Az `UnitOfWork` osztály ugyanazt a contextet kéri a konstruktorában, és a `SaveChangesAsync`-ot hívja meg.
4. A bejegyzésük a `Program.cs`-ben. Az általános repositoryt egyetlen sor köti össze az összes egyedhez, a `<>` az üresen hagyott típusparaméter:

   ```csharp
   builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
   builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
   builder.Services.AddScoped<CategoryService>();
   ```

5. A `CategoryService` mindent ezeken keresztül ér el:

   ```csharp
   public class CategoryService(
       IRepository<Category> categories,
       IRepository<Workshop> workshops,
       IUnitOfWork unitOfWork)
   {
       public async Task<List<Category>> GetAllAsync()
       {
           List<Category> all = await categories.GetAllAsync();
           return all.OrderBy(c => c.Name).ToList();
       }

       public async Task CreateAsync(CategoryFormViewModel form)
       {
           categories.Add(new Category { Name = form.Name! });
           await unitOfWork.SaveAsync();
       }

       public async Task UpdateAsync(Category category, CategoryFormViewModel form)
       {
           category.Name = form.Name!;
           await unitOfWork.SaveAsync();
       }

       // false, ha foglalkozás is tartozik hozzá.
       public async Task<bool> DeleteAsync(Category category)
       {
           if (await workshops.AnyAsync(w => w.CategoryId == category.Id))
           {
               return false;
           }
           categories.Remove(category);
           await unitOfWork.SaveAsync();
           return true;
       }
   }
   ```

   A rendezés itt a memóriában történik, néhány sornál ez rendben van. A `CheckAsync` a 8.1 mintájára készül: `categories.AnyAsync(c => c.Name == form.Name && c.Id != ownId)` esetén „Ilyen nevű kategória már van.” hiba. A módosításhoz és a törléshez egy `FindAsync(int id)` is kell, amely a repository azonos nevű metódusát adja tovább.
6. A `CategoryFormViewModel` egyetlen mezője a név (kötelező, 2–50 karakter). Az `Areas/Admin` területen `CategoriesController` és négy nézet készül a 4. fejezet mintájára: lista, felvétel, módosítás és a közös `_CategoryForm`. Törléskor egyelőre a listában lévő gomb küld `POST`-ot.
7. A menüben az eddigi *Felhasználók* mellé egy második admin oldal is került, ezért a kettőt lenyíló menübe tesszük:

   ```html
   <li class="nav-item dropdown">
       <a class="nav-link text-dark dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">Karbantartás</a>
       <ul class="dropdown-menu">
           <li><a class="dropdown-item" asp-area="Admin" asp-controller="Categories" asp-action="Index">Kategóriák</a></li>
           <li><a class="dropdown-item" asp-area="Admin" asp-controller="Users" asp-action="Index">Felhasználók</a></li>
       </ul>
   </li>
   ```

**Képernyőkép:**

<p class="figure"><img class="shot" src="img/web_categories_admin.png" alt="A kategóriák karbantartása a lenyíló menüvel" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Új kategória: „Bőr” | megjelenik a listában, a nevek ábécésorrendben |
| Új kategória: „kerámia” | „Ilyen nevű kategória már van.”, pedig kisbetűvel írtad (a 13.4-ben kiderül, miért) |
| A Kerámia törlése | „Nem törölhető: tartozik hozzá foglalkozás.” |
| A `CategoryService` `using` sorai között | nincs `Microsoft.EntityFrameworkCore` és `WorkshopWeb.Data` |
| Az oldal tetején, a kategóriasorban | az üres új kategória nem jelenik meg; az átnevezés legfeljebb egy perc múlva látszik (12.2) |

> **Figyeld meg: nincs `Update`.** Az `UpdateAsync` egyszerűen átírja a nevet, és ment. Azért működik, mert a `FindAsync` követett objektumot ad vissza, és a context észreveszi a változást (4.3). Más projektekben gyakran látsz `Update(T entity)` metódust, benne `context.Update(entity)` hívással. Ez a sor összes oszlopát módosítottnak jelöli, azt is, amelyikhez nem nyúltál.

---

## 13.2 Saját repository a foglalkozásokhoz

**Cél:** a `WorkshopService` lekérdezései a `WorkshopRepository` osztályba kerülnek. Az oldalakon semmi nem változik.

> **Új elem: saját repository**
>
> Az általános interfész kevés: a foglalkozásokhoz szűrés, lapozás, szabad helyek és kategória is kell. Ezek nem az `IRepository<T>`-be valók, mert a kategóriánál vagy a jelentkezésnél nincs értelmük. Saját interfészt kapnak, amely az általánosat egészíti ki:
>
> ```csharp
> public interface IWorkshopRepository : IRepository<Workshop>
> ```

**Működés:**

1. Az interfész metódusai kérdéseket fogalmaznak meg, a tábla és az SQL szavai nélkül:

   ```csharp
   public interface IWorkshopRepository : IRepository<Workshop>
   {
       Task<WorkshopPage> SearchAsync(WorkshopFilter filter, int pageSize);
       Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay);
       Task<List<Workshop>> GetForBeginnersAsync(int count);
       Task<List<string>> GetTitlesAsync(string term, int count);
       Task<Workshop?> FindWithCategoryAsync(int id);
       Task<Workshop?> FindNextAsync();
       Task<int> CountUpcomingAsync();
       Task<int?> GetCheapestPriceAsync();
       Task<int> CountBookedSeatsAsync(int id);

       // A mentés ütközést jelez, ha a sor már nem ez a változat.
       void ExpectVersion(Workshop workshop, byte[] version);
   }
   ```

   A `WorkshopPage` egy rekord: a lap sorai, és amit a lapozóhoz tudni kell.

   ```csharp
   public record WorkshopPage(
       List<WorkshopListItem> Items, int TotalCount, int PageNumber, int PageCount);
   ```

2. A megvalósítás az általános osztályból származik, így a hat alapmetódust nem kell újra megírni. A lekérdezések a szolgáltatásból kerülnek át, a `ToListItem` kifejezéssel együtt. Kettő közülük:

   ```csharp
   public class WorkshopRepository(ApplicationDbContext context)
       : Repository<Workshop>(context), IWorkshopRepository
   {
       // Még nem kezdődtek el. Az IQueryable itt marad, az osztályon belül.
       private IQueryable<Workshop> Upcoming =>
           Context.Workshops.Where(w => w.StartsAt >= DateTime.Now);

       public async Task<Workshop?> FindNextAsync()
       {
           return await Upcoming
               .OrderBy(w => w.StartsAt)
               .FirstOrDefaultAsync();
       }

       public async Task<WorkshopPage> SearchAsync(WorkshopFilter filter, int pageSize)
       {
           IQueryable<Workshop> query = ApplyFilter(Upcoming, filter);
           int totalCount = await query.CountAsync();
           int pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
           int pageNumber = Math.Clamp(filter.PageNumber, 1, pageCount);

           List<WorkshopListItem> items = await ApplySort(query, filter.Sort)
               .Skip((pageNumber - 1) * pageSize)
               .Take(pageSize)
               .Select(ToListItem)
               .ToListAsync();
           return new WorkshopPage(items, totalCount, pageNumber, pageCount);
       }
       // …
   }
   ```

   Az `ApplyFilter` és az `ApplySort` a 6. fejezet szűrője és rendezése, két privát metódusba kiemelve. A „még nem kezdődött el” feltétel eddig négy helyen szerepelt, most egyben van.
3. A 8.4 ütközésfigyelése két helyre kerül. A repository jegyzi fel, melyik változatból indult a szerkesztő:

   ```csharp
   public void ExpectVersion(Workshop workshop, byte[] version)
   {
       Context.Entry(workshop).Property(w => w.Version).OriginalValue = version;
   }
   ```

   A mentés pedig saját kivételt dob, hogy a szolgáltatásnak ne kelljen az EF kivételét ismernie:

   ```csharp
   public class SaveConflictException(Exception inner)
       : Exception("A sort közben más is módosította vagy törölte.", inner);
   ```

   ```csharp
   public async Task SaveAsync()
   {
       try
       {
           await context.SaveChangesAsync();
       }
       catch (DbUpdateConcurrencyException exception)
       {
           throw new SaveConflictException(exception);
       }
   }
   ```

4. A `WorkshopService` publikus metódusai nem változnak, a törzsük viszont lerövidül:

   ```csharp
   public class WorkshopService(
       IWorkshopRepository workshops,
       IRepository<Category> categories,
       IRepository<Booking> bookings,
       IUnitOfWork unitOfWork,
       ILogger<WorkshopService> logger)
   ```

   ```csharp
   // false, ha az űrlap megnyitása óta valaki más már módosította.
   public async Task<bool> UpdateAsync(Workshop workshop, WorkshopFormViewModel form)
   {
       CopyForm(form, workshop);
       workshops.ExpectVersion(workshop, form.Version ?? []);
       try
       {
           await unitOfWork.SaveAsync();
       }
       catch (SaveConflictException)
       {
           logger.LogInformation("Ütköző módosítás: {Id}", workshop.Id);
           return false;
       }
       logger.LogInformation("Módosított foglalkozás: {Id}", workshop.Id);
       return true;
   }
   ```

5. Bejegyzés: `builder.Services.AddScoped<IWorkshopRepository, WorkshopRepository>();`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | az eddigi 34 teszt zöld, egyetlen sorukhoz sem kellett nyúlni |
| Két lapon megnyitod ugyanazt a szerkesztést, és mindkettőt mented | a második a 8.4 hibaüzenetét kapja |
| `WorkshopService.cs` | 231 sor helyett kb. 160, és egyetlen `IQueryable` sincs benne |

> **Jó tudni:** egy repository metódusa **listát, objektumot vagy számot** adjon vissza, `IQueryable<T>`-t ne. Az `IQueryable` egy el nem küldött lekérdezés: aki megkapja, tovább írja, és ő dönti el, milyen SQL fut le. A határ ilyenkor csak látszólag van meg. Tesztben is ez okozza a legtöbb gondot, mert egy lista mögé tett `IQueryable` olyat is lefuttat, amit az adatbázis nem tud.

> **Háttér: a nézetmodell és a rétegek.** A `SearchAsync` `WorkshopFilter`-t vár, és `WorkshopListItem`-et ad vissza, mindkettő a `ViewModels` mappában van. Szigorúan nézve az adatréteg ezzel a megjelenítésre hivatkozik. Egyetlen projektnél ez vállalható, mert a másik megoldás két egyforma osztály és egy átmásolás lenne. Ha a rétegek külön projektbe kerülnek (34. fejezet), a két típusnak a belső rétegbe kell költöznie.

---

## 13.3 Egy mentés, két repository

**Cél:** foglalkozásokat tartalmazó kategória is törölhető, ha a munkatárs megmondja, hová kerüljenek a foglalkozásai.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/admin/categories/delete/2` | megerősítés; ha van benne foglalkozás, a címük és egy lenyíló lista a többi kategóriával |
| `POST /admin/categories/delete/2` | áthelyezés és törlés, vagy hibaüzenet |

A művelet két táblát érint: a foglalkozások másik kategóriát kapnak, a régi kategória törlődik. Ha a kettő külön mentés lenne, és a második nem sikerülne, a foglalkozások átkerülnének, a kategória pedig ott maradna. Félkész állapot nem maradhat.

**Működés:**

1. A `CategoryDeleteViewModel` tartalma: `Name`, `List<string> WorkshopTitles`, `int? TargetId`, `List<SelectListItem> Targets`. A service `GetDeleteModelAsync(category)` metódusa tölti ki, mindkét listát `GetWhereAsync`-kal.
2. A törlés:

   ```csharp
   // A foglalkozásai a másik kategóriába kerülnek. null, ha sikerült,
   // különben a hiba szövege.
   public async Task<string?> DeleteAsync(Category category, int? targetId)
   {
       List<Workshop> affected =
           await workshops.GetWhereAsync(w => w.CategoryId == category.Id);
       if (affected.Count > 0)
       {
           if (targetId is null || targetId == category.Id
               || await categories.FindAsync(targetId.Value) is null)
           {
               return "Válaszd ki, hová kerüljenek a foglalkozások.";
           }
           affected.ForEach(w => w.CategoryId = targetId.Value);
       }
       categories.Remove(category);
       try
       {
           await unitOfWork.SaveAsync();
       }
       catch (SaveConflictException)
       {
           return "Közben valaki más is dolgozott ezekkel. Próbáld újra.";
       }
       return null;
   }
   ```

   Egyetlen `SaveAsync` van a végén. Addig egyik repository sem írt semmit az adatbázisba.
3. A controllerben a törlésnek most `GET` oldala is van. Hiba esetén a szöveg a `TempData["Error"]`-ba kerül, és visszairányítasz ugyanoda.

**Képernyőkép:**

<p class="figure"><img class="shot" src="img/web_category_delete.png" alt="A Textil kategória törlése: a foglalkozások felsorolása és a célkategória kiválasztása" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Üres kategória törlése | nincs lenyíló lista, egy kattintás elég |
| A Textil törlése cél nélkül | „Válaszd ki, hová kerüljenek a foglalkozások.” |
| A Textil törlése, cél: Papír | a négy foglalkozás a Papír alatt van, a Textil eltűnt |
| *Output* ablak a mentésnél | egyetlen `DbCommand`: négy `UPDATE`, utána a `DELETE`. A sorrendet az EF találta ki: a törlés előtt a hivatkozásoknak el kell tűnniük |

> **Elmélet: honnan tudják a repositoryk, hogy egy csapatban vannak?** Onnan, hogy mindegyik ugyanazt az `ApplicationDbContext` példányt kapta. Az `AddDbContext` scoped élettartammal jegyzi be, tehát egy kérésen belül egy van belőle (8.1). A `workshops`, a `categories` és az `unitOfWork` három külön objektum, a változásaik mégis egy helyen gyűlnek. Ha a context véletlenül *transient* lenne, mindhárom sajátot kapna, és a mentés semmit sem találna.

> **Figyeld meg: ami a `catch` mellett elcsúszik.** Ha a betöltés és a mentés között valaki **új** foglalkozást vesz fel ebbe a kategóriába, az nincs benne az `affected` listában. Az adatbázis ilyenkor nem engedi a törlést, és `DbUpdateException` jön (az idegen kulcs miatt), nem `SaveConflictException`: a munkatárs hibaoldalt lát. Az adat viszont ép marad, mert az egész mentés egyetlen tranzakció volt, és visszagördült. A kivétel kezelését a 2. gyakorló feladatban te oldod meg.

---

## 13.4 Tesztek adatbázis nélkül

**Cél:** a `CategoryService` szabályait olyan tesztek ellenőrzik, amelyekhez nem kell SQL Server.

> **Új elem: helyettes (fake)**
>
> A szolgáltatás interfészt kér, ezért a teszt olyan megvalósítást is adhat neki, amely egy listában tárol. Az ilyen helyettest **fake**-nek hívják. Működik, csak egyszerűbb, mint az igazi.

**Működés:**

1. A tesztprojektben `FakeRepository.cs`:

   ```csharp
   // Adatbázis helyett egy lista. A getId mondja meg, melyik az azonosító.
   public class FakeRepository<T>(Func<T, int> getId, params T[] items) : IRepository<T>
       where T : class
   {
       public List<T> Items { get; } = [.. items];

       public Task<List<T>> GetWhereAsync(Expression<Func<T, bool>> condition)
       {
           return Task.FromResult(Items.Where(condition.Compile()).ToList());
       }

       public Task<T?> FindAsync(int id)
       {
           return Task.FromResult(Items.FirstOrDefault(item => getId(item) == id));
       }

       public void Add(T entity)
       {
           Items.Add(entity);
       }
       // … a GetAllAsync, az AnyAsync és a Remove ugyanígy
   }
   ```

   A `Compile()` a kifejezésből meghívható metódust készít. A `Task.FromResult` kész eredményt csomagol `Task`-ba, mert itt nincs mire várni.
2. `FakeUnitOfWork.cs`: a `SaveCount` számolja a mentéseket, a `HasConflict` pedig ütközést játszik el:

   ```csharp
   public class FakeUnitOfWork : IUnitOfWork
   {
       public int SaveCount { get; private set; }
       public bool HasConflict { get; set; }

       public Task SaveAsync()
       {
           if (HasConflict)
           {
               throw new SaveConflictException(new Exception());
           }
           SaveCount++;
           return Task.CompletedTask;
       }
   }
   ```

3. `CategoryServiceTests.cs`. Az xUnit minden teszthez új példányt készít az osztályból, ezért a konstruktorban felépített adatok nem keverednek:

   ```csharp
   public class CategoryServiceTests
   {
       private readonly Category ceramics = new() { Id = 1, Name = "Kerámia" };
       private readonly Category textile = new() { Id = 2, Name = "Textil" };
       private readonly Workshop pottery = new() { Id = 10, Title = "Korongozás", CategoryId = 1 };
       private readonly FakeRepository<Category> categories;
       private readonly FakeUnitOfWork unitOfWork = new();
       private readonly CategoryService service;

       public CategoryServiceTests()
       {
           categories = new(c => c.Id, ceramics, textile);
           FakeRepository<Workshop> workshops = new(w => w.Id, pottery);
           service = new CategoryService(categories, workshops, unitOfWork);
       }
   ```

   ```csharp
   [Theory]
   [InlineData(null)]
   [InlineData(1)]
   [InlineData(99)]
   public async Task Delete_BadTarget_ChangesNothing(int? targetId)
   {
       string? error = await service.DeleteAsync(ceramics, targetId);

       Assert.NotNull(error);
       Assert.Equal(1, pottery.CategoryId);
       Assert.Contains(ceramics, categories.Items);
       Assert.Equal(0, unitOfWork.SaveCount);
   }
   ```

   Ugyanígy: `Check_NameMustBeUnique`, `Create_AddsAndSavesOnce`, `Delete_Empty_NeedsNoTarget`, `Delete_WithTarget_MovesWorkshops`, `Delete_Conflict_ReturnsError`.
4. A valódi adatbázissal is maradjon néhány teszt, ugyanarra a szolgáltatásra: `CategoryRepositoryTests.cs`, a 11.2 mintájára, `TestDatabase`-zel. Itt a szolgáltatás igazi repositorykat kap:

   ```csharp
   private static CategoryService CreateService(ApplicationDbContext context)
   {
       return new CategoryService(new Repository<Category>(context),
           new Repository<Workshop>(context), new UnitOfWork(context));
   }
   ```

   ```csharp
   [Fact]
   public async Task Check_IgnoresCase()
   {
       await using ApplicationDbContext context = database.CreateContext();

       List<FormError> errors = await CreateService(context)
           .CheckAsync(new CategoryFormViewModel { Name = "KERÁMIA" });

       Assert.Single(errors);
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 47 zöld teszt. A `CategoryServiceTests` 11 tesztje együtt is egy másodpercen belül végez |
| Kiveszed az `affected.ForEach(…)` sort | a `Delete_WithTarget_MovesWorkshops` mindkét osztályban piros. Írd vissza |
| `Check_NameMustBeUnique`, új sor: `[InlineData("textil", null, 1)]` | **piros**: `Expected: 1`, `Actual: 0` |

> **Figyeld meg: a helyettes mást tud, mint az igazi.** Az utolsó sorban a kód jó, a teszt mégis elbukik. Az SQL Server alapbeállítása szerint a „textil” és a „Textil” egyenlő, C#-ban nem. A lista ezen kívül azt is megengedi, amit az adatbázis nem: kategóriát törölni a foglalkozásai alól, 50 karakternél hosszabb nevet menteni, saját C#-metódust hívni a feltételben. A fake a **szolgáltatás döntéseit** ellenőrzi, a lekérdezéseket és a megszorításokat csak a valódi adatbázis. Ezért van szükség mindkét tesztosztályra. Vedd ki a sort.

> **Jó tudni:** az `IWorkshopRepository` helyetteséhez tizenhat metódust kellene megírni, a legtöbbet fölöslegesen. Erre valók a **mock** könyvtárak (például az NSubstitute): futás közben készítenek egy megvalósítást, és csak azt állítod be, amit a teszt használ. A `CategoryService` azért tesztelhető ilyen könnyen, mert csak az általános interfészt kéri.

---

## 13.5 Kell-e mindenhová?

**Cél:** el tudd dönteni, mikor éri meg a repository, és fel tudd ismerni a rosszul használt változatait.

A `BookingService` szándékosan maradt a contextnél. A `BookAsync` egy tranzakciót nyit, és `UPDLOCK`-kal zárol egy sort (10.5). Ha ezt egy `LockForBookingAsync` nevű repository-metódus mögé tennéd, a szolgáltatás ugyanúgy az SQL Server zárolására épülne, csak már nem látszana rajta. A határ ott hasznos, ahol tényleg el lehet felejteni, mi van mögötte.

| | `DbContext` a szolgáltatásban | Repository |
|---|---|---|
| Új lekérdezés | egy helyen megírod | interfész, megvalósítás, esetleg fake |
| Tesztelés | tesztadatbázissal (11.2) | a döntések adatbázis nélkül is, a lekérdezések azzal |
| Ismétlődő lekérdezés | könnyen elszóródik | egy helye van |
| EF-képességek (`Include`, projekció, `ExecuteUpdate`) | mind elérhető | csak az, amit kivezetsz |
| Adatbázis cseréje | ritka, és a repositoryval sem ingyen van | kevesebb fájlt érint |

Kiindulásnak: egy kis vagy közepes alkalmazásban a szolgáltatás és a `DbContext` elég. Repositoryt akkor vezess be, ha ugyanaz a lekérdezés több helyen kell, ha sok az üzleti szabály, amelyet adatbázis nélkül akarsz tesztelni, vagy ha a csapat már így dolgozik. Az utolsó a leggyakoribb eset, és ott a következetesség többet ér, mint az, hogy melyik oldalnak van igaza.

Amit mások kódjában látni fogsz:

| Mit látsz? | Mi a baj vele? |
|---|---|
| `IQueryable<T> GetAll()` | a lekérdezést a hívó írja meg, a határ átlyukadt |
| `SaveChanges()` minden `Add`, `Update` és `Delete` végén | két művelet két mentés, köztük félkész állapottal |
| minden táblához üres repository, mind az általános másolata | csak továbbhív, a `DbSet` ugyanennyit tudna |
| `GetAsync(filter, orderBy, "Category,Bookings")` | az általános interfész lassan újraírja a LINQ-t, elgépelhető szövegekkel |
| `unitOfWork.Workshops.Add(…)`, `unitOfWork.Complete()` | ez nem hiba, hanem a másik elterjedt alak: a repositoryk az unit of work tulajdonságai. Egyetlen paramétert kell átadni, cserébe a konstruktorból nem látszik, melyik táblák kellenek |

---

## Mi a hiba?

**A)** A repositoryban ez áll, a controllerben pedig `repository.GetAll().ToList().Where(w => w.Price < 5000)`. Hány sor jön át az adatbázisból, és miért nem vette észre senki a tesztekben?

```csharp
public IQueryable<Workshop> GetAll() => context.Workshops;
```

**B)** A felvétel hiba nélkül lefut, a foglalkozás mégsem jelenik meg. A `Program.cs`-ben ez van. Mi történik a `SaveAsync` hívásakor?

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options => …, ServiceLifetime.Transient);
```

**C)** A fake-kel a teszt zöld, éles adatbázissal kivétel jön. Miért?

```csharp
List<Workshop> weekend = await workshops.GetWhereAsync(w => IsWeekend(w.StartsAt));
```

**D)** `NullReferenceException` a második sorban, pedig a foglalkozás létezik, és van kategóriája. Mi hiányzik, és melyik metódust kellett volna hívni?

```csharp
Workshop? workshop = await workshops.FindAsync(3);
string name = workshop!.Category.Name;
```

**E)** Egy kolléga az áthelyezést így írta át, hogy „biztosan elmentődjön”. Mikor marad félkész állapot?

```csharp
affected.ForEach(w => w.CategoryId = targetId.Value);
await unitOfWork.SaveAsync();
categories.Remove(category);
await unitOfWork.SaveAsync();
```

## Gyakorló feladatok

1. **Kategória-összesítő.** A nyilvános `/categories` oldal és a kategóriasor view componentje közvetlenül a contextet használja, majdnem ugyanazzal a lekérdezéssel. Készíts `ICategoryRepository`-t egy `GetSummariesAsync()` metódussal, és használja mindkettő.
2. **Egyedi név az adatbázisban is.** Két munkatárs egyszerre is felveheti a „Bőr” kategóriát, mert a `CheckAsync` és a mentés között eltelik egy kis idő. Tegyél egyedi indexet a névre migrációval, és az `UnitOfWork` az ebből eredő `DbUpdateException`-t is fordítsa saját kivételre. Melyik üzenetet lássa a felhasználó?
3. **A másik alak.** Írd át az `IUnitOfWork`-öt úgy, hogy `Workshops` és `Categories` tulajdonsága is legyen, és a két szolgáltatás csak ezt kérje. Mi lett rövidebb, és mi lett nehezebb a tesztekben?
4. **Mock.** Vedd fel a tesztprojektbe az NSubstitute csomagot, és írj tesztet arra, hogy a `WorkshopService.DeleteAsync` `false`-t ad, ha van jelentkező, és ilyenkor a `SaveAsync` nem fut le.
5. **Jelentkezések.** Készíts `IBookingRepository`-t a `BookingService` olvasó metódusaihoz. A `BookAsync` maradjon a contextnél, vagy menjen az is? Írd le két-három mondatban, mi szól mellette és ellene.

> **Interjún.** Erre a mintára könnyű rákérdezni, mert vita van róla. Jó válasz: mi a célja (határ, egy helyen lévő lekérdezések, tesztelhetőség), mi az ára (több kód, elrejtett EF-képességek), és hogy a `DbContext` maga is ilyen. Aki csak annyit mond, hogy „mindig kell” vagy „soha nem kell”, az a kérdés felére válaszolt.

---

# 14 – API-ra épülő nézetek

| | |
|---|---|
| **Témakör** | REST API az MVC-projektben, `[ApiController]`, DTO, `ProblemDetails`; TypeScript a build részeként; lista és szerkesztő `fetch`-csel; hibák a kliensen; API-tesztek; külön futó API hívása `HttpClient`-tel |
| **Előfeltétel** | 07., 09. és 13. fejezet |
| **Emlékeztető** | REST, állapotkódok, DTO részletesen: [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026), 1–4. fejezet; TypeScript C#-osoknak: E függelék |
| **Becsült idő** | 2 hét (kb. 9 óra) |
| **Mintakód** | [`samples/CH14`](samples/CH14): a fejezet végi állapot; innen indulsz: [`CH13`](samples/CH13) |

Eddig a szerver kész HTML-t küldött. A fejezetben egy másik munkamegosztást építünk fel: a Razor-nézet csak a keretet adja, a sorokat, az űrlap adatait és a mentést egy REST API szolgálja ki, a kettőt TypeScript köti össze. A munkatársak karbantartó oldala így egyetlen betöltéssel tud listázni, felvenni, módosítani és törölni.

**Olvasnivaló a fejezethez:** [Create web APIs with ASP.NET Core](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-10.0) (Microsoft Learn) és a [TypeScript kézikönyv](https://www.typescriptlang.org/docs/handbook/intro.html) első fejezetei, mindkettő angolul.

> **Elmélet: ki rakja össze az oldalt?**
>
> | | Szerveroldali nézet (1–12. fejezet) | API-ra épülő nézet |
> |---|---|---|
> | Mit küld a szerver? | kész HTML-t | JSON-t, a keret csak egyszer jön |
> | Hol van a megjelenítés kódja? | a nézetben (`.cshtml`) | a böngészőben futó szkriptben |
> | Mi történik egy kattintásra? | új oldal töltődik | egy kérés megy el, az oldal helyben marad |
> | Mi kell hozzá? | böngésző | böngésző és működő JavaScript |
> | Ki használhatja még az adatot? | csak ez az oldal | mobilapp, másik rendszer, külön frontend |
>
> Az MVC szerepei nem tűnnek el. A **modell** és a szolgáltatás ugyanaz. A **controller** most is kérést fogad és választ ad, csak nézet helyett adatot. A **nézet** az, ami átköltözik a böngészőbe. Ha a szerver már egyetlen oldalt sem rajzol, és a keretet is a szkript adja, akkor *single-page application*-ről (SPA) beszélünk: ezt építik Angularral, Reacttel vagy Vue-val.

---

## 14.1 Az API

**Cél:** a foglalkozások JSON-ban is elérhetők: listázás, egy darab, felvétel, módosítás, törlés.

**Végpontok:**

| Kérés | Ki hívhatja? | Válasz |
|---|---|---|
| `GET /api/workshops?search=fest&pageNumber=2` | bárki | `200`, egy lap a találatokból |
| `GET /api/workshops/3` | bárki | `200`, vagy `404` |
| `POST /api/workshops` | munkatárs | `201`, vagy `400` a hibás mezőkkel |
| `PUT /api/workshops/3` | munkatárs | `204`, vagy `400`, `404`, `409` |
| `DELETE /api/workshops/3` | munkatárs | `204`, vagy `404`, `409` |

> **Új elem: `[ApiController]`**
>
> Az attribútum az API-hoz illő viselkedést kapcsolja be:
>
> - a JSON-törzsből (`[FromBody]`) olvassa az összetett paramétert, nem az űrlapmezőkből;
> - hibás modellnél az action el sem indul, magától `400`-at küld a hibalistával;
> - az üres hibaválaszokból (`NotFound()`) egységes JSON lesz: ez a `ProblemDetails`;
> - süti hiányában `401`-et ad, jog hiányában `403`-at, nem irányít át a belépő oldalra.

**Működés:**

1. Új mappa: `Dtos`. A választ saját típus írja le, nem az egyed:

   ```csharp
   // Ami a szerkesztőhöz kell. A jelentkezők és a kategória objektuma nincs benne.
   public record WorkshopDto(
       int Id,
       string Title,
       string Description,
       int CategoryId,
       DateTime StartsAt,
       decimal DurationHours,
       int Capacity,
       int Price,
       bool IsForBeginners,
       byte[] Version)
   {
       public static WorkshopDto From(Workshop workshop)
       {
           return new WorkshopDto(workshop.Id, workshop.Title, workshop.Description,
               workshop.CategoryId, workshop.StartsAt, workshop.DurationHours,
               workshop.Capacity, workshop.Price, workshop.IsForBeginners,
               workshop.Version);
       }
   }
   ```

   A `Workshop` egyedet visszaadni azért rossz ötlet, mert a navigációs tulajdonságai körbeérnek (foglalkozás → kategória → foglalkozások), és egyszer valaki betölti a jelentkezőket is, a nevükkel együtt.
2. `Controllers/Api/WorkshopsApiController.cs`. A szolgáltatás ugyanaz, mint a nézeteké, egyetlen szabályt sem írunk meg kétszer:

   ```csharp
   [ApiController]
   [Route("api/workshops")]
   [SkipStatusCodePages]
   public class WorkshopsApiController(WorkshopService workshopService) : ControllerBase
   {
       // GET: /api/workshops?search=fest&pageNumber=2
       [HttpGet]
       public async Task<ActionResult<WorkshopPage>> GetPage(
           [FromQuery] WorkshopFilter filter)
       {
           return await workshopService.SearchAsync(filter);
       }

       // GET: /api/workshops/3
       [HttpGet("{id:int}")]
       public async Task<ActionResult<WorkshopDto>> GetOne(int id)
       {
           Workshop? workshop = await workshopService.FindAsync(id);
           if (workshop is null)
           {
               return NotFound();
           }
           return WorkshopDto.From(workshop);
       }
   ```

   A `SearchAsync` a szolgáltatás új, egysoros metódusa: a repository azonos nevű metódusát hívja a `PageSize`-zal, és a `GetListAsync` is ezt használja. A `[FromQuery]` kell, mert az `[ApiController]` az összetett típust alapból a törzsben keresné.
3. Felvétel és módosítás. A bemenet a 4. fejezet űrlapmodellje, a validációs szabályaival együtt:

   ```csharp
   // POST: /api/workshops
   [HttpPost]
   [Authorize(Roles = RoleNames.Staff)]
   public async Task<ActionResult<WorkshopDto>> Create(WorkshopFormViewModel form)
   {
       AddErrors(await workshopService.CheckAsync(form));
       if (!ModelState.IsValid)
       {
           return ValidationProblem();
       }
       Workshop workshop = await workshopService.CreateAsync(form);
       return CreatedAtAction(nameof(GetOne), new { id = workshop.Id },
           WorkshopDto.From(workshop));
   }
   ```

   ```csharp
       if (!await workshopService.UpdateAsync(workshop, form))
       {
           return Problem(statusCode: StatusCodes.Status409Conflict,
               detail: "Közben valaki más is módosította. Nyisd meg újra.");
       }
       return NoContent();
   ```

   Az `AddErrors` ugyanaz, mint a nézetes controllerben. A `DELETE` a 7.1 `Remove` metódusának mintájára készül, `409`-nél szintén `Problem`-mel.

**Ellenőrizd** (böngészőben, illetve egy [`.http` fájlból](https://learn.microsoft.com/aspnet/core/test/http-files?view=aspnetcore-10.0)):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/api/workshops?search=fest` | két foglalkozás JSON-ban: `items`, `totalCount`, `pageNumber`, `pageCount` |
| `/api/workshops/999` | `404`, a törzsben `"title":"Not Found"` és `"status":404` |
| `DELETE /api/workshops/1` belépés nélkül | `401`, üres törzs, nincs átirányítás |

> **Figyeld meg: két controller, kétféle válasz.** Ugyanaz az `[Authorize]` és ugyanaz a süti a `/workshops/create` címen `302`-t ad, és a belépő oldalra visz (9.3), az `/api/workshops` címen `401`-et. A .NET 10 óta a süti-hitelesítés felismeri az `[ApiController]`-t. Régebbi projektben az API is átirányít, és a `fetch` a belépő oldal HTML-jét kapja `200`-zal.

> **Jó tudni:** a `[SkipStatusCodePages]` nélkül a 8.2 hibaoldala az API üres hibaválaszait is kitöltené, HTML-lel. Olyan címen, amelyhez nincs végpont (`/api/semmi`), továbbra is a hibaoldal jön. A kliensnek ezért nem szabad feltételeznie, hogy minden hiba JSON.

> **Jó tudni:** az osztály neve szándékosan nem `WorkshopsController`. Akkor az `asp-controller="Workshops" asp-action="Create"` link mindkettőre illene, és a menüpont egyszer csak az `/api/workshops` címre vinne.

---

## 14.2 TypeScript a projektben

**Cél:** a `Scripts` mappa `.ts` fájljaiból fordításkor böngészőben futó JavaScript lesz.

> **Új elem: TypeScript**
>
> A TypeScript a JavaScript típusokkal. A böngésző nem érti, ezért a build része egy fordítás, amely a típusokat ellenőrzi, majd elhagyja őket. Pont azért éri meg itt, mert a szkript most már a szerver adataival dolgozik: ha elgépelsz egy mezőnevet, a build szól, nem a felhasználó. A nyelvhez szükséges elemek az E függelékben vannak, C#-pal összevetve.

**Működés:**

1. *Manage NuGet Packages*: `Microsoft.TypeScript.MSBuild`. A csomag tartalmazza a fordítót is, Node.js nem kell hozzá. (A 7-es változat óta van így.)
2. A projekt gyökerében `tsconfig.json`:

   ```json
   {
     "compilerOptions": {
       "strict": true,
       "target": "ES2022",
       "module": "ES2022",
       "moduleResolution": "bundler",
       "rootDir": "Scripts",
       "outDir": "wwwroot/dist",
       "sourceMap": true,
       "inlineSources": true,
       "noEmitOnError": true
     },
     "include": [ "Scripts" ]
   }
   ```

   A `strict` nélkül a TypeScript elnézi a `null`-okat, és a haszna nagy része elvész. A `sourceMap` és az `inlineSources` miatt a böngésző hibakeresőjében (F12, *Sources*) az eredeti `.ts` látszik, abban teheted le a töréspontot. A második azért kell, mert a `Scripts` mappa a `wwwroot`-on kívül van, a böngésző nem tudná letölteni.
3. A projektfájl (`.csproj`) végére:

   ```xml
   <!-- A TypeScript előbb forduljon le, mint ahogy a wwwroot tartalma összegyűlik. -->
   <Target Name="CompileScriptsFirst" BeforeTargets="ResolveProjectStaticWebAssets"
           DependsOnTargets="SetTscExecutable;RunTscCompile">
     <ItemGroup>
       <Content Include="wwwroot\dist\**" Exclude="@(Content)" />
     </ItemGroup>
   </Target>
   ```

4. A megoldás mappájában lévő `.gitignore`-ba kerül egy sor: `**/wwwroot/dist/`. A `**/` nélkül csak a közvetlenül mellette lévő `wwwroot` mappára illene, a miénk viszont egy szinttel lejjebb, a projektben van. A fordítás eredményét nem tesszük verziókezelésbe, bárki elő tudja állítani a forrásból.
5. Az első modul: `Scripts/dom.ts`.

   ```ts
   // Megkeres egy elemet. Ha nincs ott, azonnal szól, nem később egy null miatt.
   export function find<T extends Element>(
       selector: string, root: ParentNode = document): T {
       const element = root.querySelector<T>(selector);
       if (element === null) {
           throw new Error(`Nincs ilyen elem az oldalon: ${selector}`);
       }
       return element;
   }
   ```

   A `showMessage` a 7.1-ből kerül ide, típusokkal: `showMessage(text: string, type: "success" | "danger" = "success"): void`. A `type` két szöveg egyike lehet, minden mást visszautasít a fordító.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Build* | létrejön a `wwwroot/dist/dom.js` |
| A `dom.ts`-ben `document.querySelektor` | a build hibát jelez, a futó oldalt el sem indítja |

> **Figyeld meg: „nálam működik”.** A 3. lépés nélkül is minden rendben van a gépeden, mert a `dist` mappa az előző fordításból már ott van. Egy friss klónból készített `dotnet publish` viszont előbb gyűjti össze a `wwwroot` fájljait, és csak utána fordítja le a TypeScriptet: a szkriptek kimaradnak a jegyzékből, és élesben `404` jön rájuk. Az ilyen hiba tipikusan a kiadást végző gépen bukik ki. Ezért ellenőrizzük tiszta mappából.

---

## 14.3 A lista

**Cél:** a munkatársak karbantartó oldala a sorokat az API-tól kéri: keresés, lapozás, törlés, oldalbetöltés nélkül.

**Oldalak:**

| Cím | Mit mutat? |
|---|---|
| `/admin/workshops` | a keret: keresőmező, üres táblázat, lapozó, rejtett szerkesztő |

**Működés:**

1. A szerveroldali rész egyetlen action az Admin területen. A lenyíló kategórialistát a keret hozza magával, mert ritkán változik:

   ```csharp
   // GET: /admin/workshops: csak a keret, az adatokat a böngésző kéri le
   public async Task<IActionResult> Index()
   {
       return View(new WorkshopFormViewModel
       {
           Categories = await workshopService.GetCategoryItemsAsync()
       });
   }
   ```

2. A nézetben a táblázat törzse üres, a sor mintája pedig egy `<template>` elemben áll. A böngésző ezt nem jeleníti meg, a szkript másolja:

   ```html
   <tbody id="rows"></tbody>
   ```

   ```html
   <template id="rowTemplate">
       <tr>
           <td data-field="title"></td>
           <td data-field="categoryName"></td>
           <td data-field="startsAt"></td>
           <td data-field="price" class="text-end"></td>
           <td data-field="freeSeats" class="text-end"></td>
           <td class="text-end text-nowrap">
               <button type="button" data-action="edit"
                       class="btn btn-outline-primary btn-sm">Módosítás</button>
               <button type="button" data-action="delete"
                       class="btn btn-outline-danger btn-sm">Törlés</button>
           </td>
       </tr>
   </template>
   ```

   Az oldalon van még egy `#search` mező, `#new`, `#previous` és `#next` gomb, a `#pageInfo` szövege, az `@Html.AntiForgeryToken()` és egy `<noscript>` üzenet. A szkript betöltése:

   ```html
   <script type="module" src="~/dist/admin-workshops.js" asp-append-version="true"></script>
   ```

3. A kérések közös kódja: `Scripts/api.ts`. A `fetch` csak akkor dob kivételt, ha válasz sem érkezett. A `404` és az `500` neki siker, ezért a hibát mi készítjük el belőle:

   ```ts
   // Az ASP.NET Core hibaválasza (RFC 9457).
   interface ProblemDetails {
       detail?: string;
       errors?: Record<string, string[]>;
   }

   export class ApiError extends Error {
       readonly status: number;
       readonly fields: Record<string, string[]>;

       constructor(status: number, problem: ProblemDetails) {
           super(problem.detail ?? statusMessages[status] ?? `A szerver válasza: ${status}.`);
           this.status = status;
           this.fields = problem.errors ?? {};
       }
   }
   ```

   ```ts
   async function request(url: string, options: RequestInit): Promise<Response> {
       let response: Response;
       try {
           response = await fetch(url, options);
       } catch (error) {
           if (error instanceof DOMException && error.name === "AbortError") {
               throw error;
           }
           throw new ApiError(0, { detail: "A szerver nem érhető el. Próbáld meg később." });
       }
       if (response.ok) {
           return response;
       }
       const type = response.headers.get("Content-Type") ?? "";
       // Hiba esetén nem biztos, hogy JSON jön: lehet üres vagy HTML is.
       const problem = type.includes("json") ? await response.json() as ProblemDetails : {};
       throw new ApiError(response.status, problem);
   }
   ```

   A `statusMessages` magyar üzenetet ad a törzs nélküli válaszokhoz: `401: "Lejárt a belépésed. …"`, `403`, `404`.
4. Erre két rövid függvény épül:

   ```ts
   export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
       const response = await request(url, { signal });
       return await response.json() as T;
   }

   export async function send(
       method: "POST" | "PUT" | "DELETE", url: string, body?: unknown): Promise<void> {
       const token = find<HTMLInputElement>("[name=__RequestVerificationToken]").value;
       await request(url, {
           method,
           headers: {
               "Content-Type": "application/json",
               RequestVerificationToken: token
           },
           body: body === undefined ? undefined : JSON.stringify(body)
       });
   }
   ```

   A token itt is kell: a belépést süti igazolja, azt pedig a böngésző egy idegen oldalról indított kéréshez is odateszi (4.2). A globális `AutoValidateAntiforgeryToken` szűrő az API-ra is érvényes.
5. `Scripts/admin-workshops.ts`. A szerver válaszainak alakját interfész írja le:

   ```ts
   interface WorkshopListItem {
       id: number;
       title: string;
       categoryName: string;
       startsAt: string;
       price: number;
       freeSeats: number;
   }

   interface WorkshopPage {
       items: WorkshopListItem[];
       totalCount: number;
       pageNumber: number;
       pageCount: number;
   }
   ```

   A JSON-ban nincs dátumtípus, ezért a `startsAt` szöveg. A nevek kisbetűvel kezdődnek, az ASP.NET Core így írja ki őket.
6. Egy lap betöltése:

   ```ts
   let request = new AbortController();

   async function loadPage(wantedPage: number): Promise<void> {
       // Az előző, még úton lévő kérés válasza már nem érdekel.
       request.abort();
       request = new AbortController();
       const query = new URLSearchParams({
           search: search.value,
           pageNumber: String(wantedPage)
       });
       const page = await getJson<WorkshopPage>(`${apiUrl}?${query}`, request.signal);
       pageNumber = page.pageNumber;
       find("#rows").replaceChildren(...page.items.map(createRow));
       find("#pageInfo").textContent =
           `${page.pageNumber}. oldal, összesen ${page.pageCount} (${page.totalCount} találat)`;
       find<HTMLButtonElement>("#previous").disabled = page.pageNumber === 1;
       find<HTMLButtonElement>("#next").disabled = page.pageNumber === page.pageCount;
   }
   ```

7. Egy sor elkészítése. Minden érték `textContent`-be kerül:

   ```ts
   function createRow(item: WorkshopListItem): DocumentFragment {
       const row = template.content.cloneNode(true) as DocumentFragment;
       const setText = (field: string, text: string) => {
           find(`[data-field=${field}]`, row).textContent = text;
       };
       setText("title", item.title);
       setText("categoryName", item.categoryName);
       setText("startsAt", new Date(item.startsAt).toLocaleString("hu-HU",
           { dateStyle: "medium", timeStyle: "short" }));
       setText("price", item.price.toLocaleString("hu-HU", { useGrouping: true }));
       setText("freeSeats", item.freeSeats > 0 ? String(item.freeSeats) : "Betelt");
       find("[data-action=edit]", row).addEventListener("click",
           () => run(() => openEditor(item.id)));
       find("[data-action=delete]", row).addEventListener("click",
           () => run(() => remove(item)));
       return row;
   }
   ```

8. Minden művelet a `run` függvényen át indul, így egyetlen hiba sem marad néma:

   ```ts
   async function run(action: () => Promise<void>): Promise<void> {
       try {
           await action();
       } catch (error) {
           if (error instanceof ApiError) {
               showMessage(error.message, "danger");
           } else if (!(error instanceof DOMException && error.name === "AbortError")) {
               // Ez már a mi hibánk: a részletek a konzolon.
               console.error(error);
               showMessage("Váratlan hiba történt.", "danger");
           }
       }
   }
   ```

   A keresőmező eseménye a 7.2 időzítőjével hívja a `run(() => loadPage(1))`-et, vagyis új kereséskor mindig az első lapra ugrik. A két lapozógomb a `pageNumber - 1`-et, illetve a `pageNumber + 1`-et adja át. A `pageNumber` csak a megérkezett válasz után változik, így egy sikertelen kérés nem ugrat át egy lapot. A törlés: `confirm`, `send("DELETE", …)`, üzenet, újratöltés.

**Képernyőkép:**

<p class="figure"><img class="shot" src="img/web_api_list.png" alt="A foglalkozások karbantartó oldala: kereső, táblázat, lapozó" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| F12, *Network*, lapozás | egyetlen kérés: `/api/workshops?search=&pageNumber=2`, az oldal nem töltődik újra |
| Gyors gépelés a keresőbe | az elavult kérések mellett `(canceled)` áll |
| Egy másik lapon kilépsz, itt törölni próbálsz | „Lejárt a belépésed. …” |
| *Network*, *Offline*, majd keresés | „A szerver nem érhető el. …” |
| Az oldal forrása (`Ctrl+U`) | a foglalkozások nincsenek benne |

> **Figyeld meg: a `textContent`.** Vegyél fel egy foglalkozást `<b>Gyertya</b>` címmel. A Razor eddig magától kódolta az ilyet, itt ez a te dolgod (7.3). Ha `innerHTML`-lel, összefűzött szövegből készítenéd a sort, a cím HTML-ként futna le, egy ügyesebb címmel akár egy szkript is. A `textContent` mindig szöveg marad.

> **Figyeld meg: a típus ígéret, nem ellenőrzés.** Az `as T` azt mondja a fordítónak, hogy higgye el, ilyen alakú válasz jön. Futás közben senki nem nézi meg. Próbáld ki: a `WorkshopListItem` osztályban a `FreeSeats` fölé írd oda, hogy `[JsonPropertyName("seatsLeft")]`. A TypeScript hiba nélkül lefordul, az oldalon pedig **minden foglalkozás „Betelt”**, mert az `undefined > 0` hamis. Ha egy Razor-nézetben használt tulajdonságot nevezel át, a projekt le sem fordul. Az API és a kliens közötti szerződést ezért teszt őrzi (14.5), nagyobb projektben pedig az OpenAPI-leírásból generálják a TypeScript-típusokat.

---

## 14.4 A szerkesztő

**Cél:** új foglalkozás és módosítás ugyanazon az oldalon, felugró űrlapban. A hibák a mezők mellett jelennek meg.

**Működés:**

1. Az űrlap egy `<dialog>` elemben van, a mezőket a 4. fejezet részleges nézete adja:

   ```html
   <dialog id="editor" class="border rounded p-4">
       <form id="editorForm" novalidate>
           <h2 id="editorTitle" class="h4"></h2>
           <p id="formError" class="alert alert-danger" hidden></p>
           <partial name="~/Views/Workshops/_WorkshopForm.cshtml" />
           <input type="hidden" asp-for="Version" />
           <button type="submit" class="btn btn-primary">Mentés</button>
           <button type="button" id="cancel" class="btn btn-link">Mégse</button>
       </form>
   </dialog>
   ```

   A `showModal()` nyitja, a `close()` zárja, az `Esc` és a fókusz kezelését a böngésző intézi.
2. Módosításkor az űrlap adatai frissen jönnek az API-tól, nem a táblázat sorából. A sor lehet, hogy percekkel ezelőtti, a `version` pedig nincs is benne:

   ```ts
   const workshop = await getJson<WorkshopDto>(`${apiUrl}/${id}`);
   setValue("title", workshop.title);
   setValue("description", workshop.description);
   setValue("categoryId", String(workshop.categoryId));
   ```

   ```ts
   function setValue(name: keyof WorkshopDto, value: string): void {
       // A mezők neve nagybetűs: a Razor a C#-tulajdonságból készítette.
       const field = name[0].toUpperCase() + name.slice(1);
       find<HTMLInputElement>(`[name=${field}]`, form).value = value;
   }
   ```

   A `keyof WorkshopDto` az interfész mezőneveinek listája típusként: a `setValue("titel", …)` nem fordul le.
3. Az űrlapból objektum lesz. Az üres mező `null`, nem `0`:

   ```ts
   function readForm() {
       const data = new FormData(form);
       const text = (name: string) => String(data.get(name) ?? "").trim() || null;
       const number = (name: string) => text(name) === null ? null : Number(text(name));
       return {
           title: text("Title"),
           description: text("Description"),
           categoryId: number("CategoryId"),
           startsAt: text("StartsAt"),
           durationHours: number("DurationHours"),
           capacity: number("Capacity"),
           price: number("Price"),
           isForBeginners: data.get("IsForBeginners") === "true",
           version: text("Version")
       };
   }
   ```

4. Mentés. Ha az API visszautasítja, az űrlap nyitva marad:

   ```ts
   async function save(): Promise<void> {
       // Dupla kattintásra se menjen el kétszer.
       const button = find<HTMLButtonElement>("[type=submit]", form);
       button.disabled = true;
       try {
           if (editedId === null) {
               await send("POST", apiUrl, readForm());
           } else {
               await send("PUT", `${apiUrl}/${editedId}`, readForm());
           }
       } catch (error) {
           if (error instanceof ApiError) {
               showErrors(error);
               return;
           }
           throw error;
       } finally {
           button.disabled = false;
       }
       editor.close();
       showMessage("Elmentettük.");
       await loadPage(pageNumber);
   }
   ```

5. A `400`-as válasz `errors` része mezőnként sorolja a hibákat, ugyanazokkal a nevekkel, mint a `ModelState`. A `asp-validation-for` pedig `data-valmsg-for` attribútumot ír az oldalba, így a kettő összeér:

   ```ts
   const fields = { ...error?.fields };
   for (const place of form.querySelectorAll<HTMLElement>("[data-valmsg-for]")) {
       const field = place.dataset.valmsgFor ?? "";
       place.textContent = fields[field]?.join(" ") ?? "";
       delete fields[field];
   }
   ```

   Az üres nevű hiba (az ismétlődő foglalkozás) és a `409` szövege a `#formError` bekezdésbe kerül. Ami a ciklus után még a `fields`-ben van, annak sincs helye a mezők mellett. Ilyen a `2.5` férőhely: a JSON-ból nem lesz `int`, a hiba neve pedig `$.capacity`. Erre saját szöveg kell, különben az űrlap szó nélkül nyitva marad: „Az egyik értéket nem lehet értelmezni. Nézd át a számokat és a dátumot.”

**Képernyőkép:**

<p class="figure"><img class="shot" src="img/web_api_editor.png" alt="A felugró szerkesztő, a kezdésnél és a hossznál a szerver hibaüzenetével" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Új foglalkozás*, üresen *Mentés* | hét hibaüzenet a mezők alatt, mind a C#-attribútumokból |
| 2,5 férőhely | „Az egyik értéket nem lehet értelmezni. …” az űrlap tetején |
| *Mentés*, gyors dupla kattintással | egy foglalkozás jön létre |
| 20:00-s kezdés, 2 óra | „A ház 21:00-kor zár, …” a kezdésnél és a hossznál is |
| Két lapon megnyitod ugyanazt, és mindkettőt mented | a másodiknál „Közben valaki más is módosította. Nyisd meg újra.” |
| Töltsd ki, *Network*, *Offline*, *Mentés* | a hiba az űrlapban jelenik meg, és amit beírtál, nem vész el |

> **Jó tudni:** ezen az oldalon nem töltjük be a jQuery-validációt (5.4), csak a szerver ellenőriz. Egy belső oldalnál ez elég, és nincs két helyen ugyanaz a szabály. Ha a felhasználó lassú hálózaton dolgozik, érdemes a kötelező mezőket a kliensen is megnézni. A szerveroldali ellenőrzés akkor sem hagyható el.

> **Háttér: JSON és nyelvi beállítás.** A 4. fejezetben a tizedesvessző külön figyelmet kért, mert az űrlapmező szövegét a szerver magyar szabályokkal olvasta. A JSON-szám mindig tizedespontos, a dátum mindig `2027-02-01T17:00` alakú, bármi a nyelvi beállítás. Időzónát viszont ez sem tartalmaz: a böngésző a saját helyi idejének veszi. Amíg a ház és a látogatói egy országban vannak, ez rendben van.

---

## 14.5 Az API tesztje

**Cél:** automatikus tesztek őrzik, hogy az API ki mit enged, és milyen alakú választ ad.

**Működés:**

1. `ApiTests.cs`, a 11.3 `WorkshopWebFactory` osztályával. Az API-t könnyebb tesztelni, mint az oldalt: nem HTML-ben keresünk szöveget, hanem objektumot kapunk.

   ```csharp
   [Fact]
   public async Task Post_TooExpensive_NamesTheField()
   {
       HttpClient client = await CreateStaffApiClientAsync();

       HttpResponseMessage response =
           await client.PostAsJsonAsync(Url, CreateBody(price: 200_000));

       Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
       ValidationProblemDetails? problem =
           await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
       Assert.Equal(["Price"], problem!.Errors.Keys);
   }
   ```

2. A munkatárs kliense a tokent az oldalról olvassa ki, és minden kéréshez hozzáteszi:

   ```csharp
   // Munkatárs, aki a tokent is minden kéréssel elküldi, mint az oldal szkriptje.
   private async Task<HttpClient> CreateStaffApiClientAsync()
   {
       HttpClient client = await factory.CreateStaffClientAsync();
       string html = await client.GetStringAsync("/admin/workshops");
       Match token = Regex.Match(html,
           @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
       client.DefaultRequestHeaders.Add(
           "RequestVerificationToken", token.Groups[1].Value);
       return client;
   }
   ```

3. A két szerkesztő helyzete itt néhány sor. A `with` a rekord másolatát adja, egy megváltoztatott értékkel:

   ```csharp
   HttpResponseMessage first = await client.PutAsJsonAsync(
       $"{Url}/{id}", original with { Price = 2000 });
   HttpResponseMessage second = await client.PutAsJsonAsync(
       $"{Url}/{id}", original with { Price = 3000 });

   Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
   Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
   ```

4. Írd meg ezeket is: `GetPage_FindsByTitle`, `GetOne_Unknown_ReturnsProblemJson`, `Post_Anonymous_Returns401`, `Post_Visitor_Returns403`, `Post_WithoutToken_Returns400`, `Post_Valid_ReturnsCreated`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 55 zöld teszt |
| A `Create` fölül kiveszed az `[Authorize]`-t | két teszt piros. Írd vissza |

---

## 14.6 Ha az API máshol fut

**Cél:** egy másik weboldal, a *Programajánló* a Korong API-jából mutatja a foglalkozásokat. Akkor is megnyílik, ha a Korong éppen áll.

Eddig az API és az oldal ugyanabban az alkalmazásban volt. A munkahelyeken gyakran nem így van: az adat egy másik csapat szolgáltatásáé, az MVC-alkalmazás pedig a szerverről hívja. Ilyenkor a nézet megint kész HTML, csak a szolgáltatás mögött nem adatbázis áll, hanem egy HTTP-kérés.

> **Új elem: tipizált `HttpClient`**
>
> Az `AddHttpClient<KorongClient>(…)` úgy jegyzi be az osztályt, hogy a konstruktorában beállított `HttpClient`-et kapjon. A kapcsolatokat a háttérben az `IHttpClientFactory` kezeli. A kérésenként létrehozott `new HttpClient()` ezzel szemben forgalom alatt elfogyasztja a gép szabad portjait, mert a lezárt kapcsolat még percekig foglalja a sajátját.

**Működés:**

1. Új projekt a megoldásba: *ASP.NET Core Web App (Model-View-Controller)*, név: `WorkshopPartner`. Az `appsettings.json`-ba a Korong címe kerül, a **záró perjellel** (a port a `WorkshopWeb` `launchSettings.json` fájljában van):

   ```json
   "Korong": {
     "BaseUrl": "https://localhost:7170/"
   }
   ```

2. A válaszból csak azt írjuk le, ami kell. A JSON többi mezőjét a beolvasás átugorja, így a Korong bővítheti a válaszát anélkül, hogy itt bármi elromlana:

   ```csharp
   public record WorkshopSummary(int Id, string Title, DateTime StartsAt, int FreeSeats);

   public record WorkshopPage(List<WorkshopSummary> Items, int TotalCount);
   ```

3. `Services/KorongClient.cs`:

   ```csharp
   public class KorongClient(HttpClient httpClient, ILogger<KorongClient> logger)
   {
       // null, ha a Korong most nem válaszol.
       public async Task<WorkshopPage?> SearchAsync(string? search)
       {
           string url = $"api/workshops?search={Uri.EscapeDataString(search ?? "")}";
           try
           {
               return await httpClient.GetFromJsonAsync<WorkshopPage>(url);
           }
           catch (Exception exception) when (exception
               is HttpRequestException or TaskCanceledException or JsonException)
           {
               logger.LogWarning(exception, "A Korong API nem elérhető: {Url}", url);
               return null;
           }
       }
   ```

   Három dolog romolhat el: nincs kapcsolat vagy hibakód jön (`HttpRequestException`), lejár az idő (`TaskCanceledException`), vagy nem JSON a válasz (`JsonException`).
4. A bejegyzés, időkorláttal. Az alapérték 100 másodperc lenne, annyit senki sem vár:

   ```csharp
   builder.Services.AddHttpClient<KorongClient>(client =>
   {
       client.BaseAddress = new Uri(builder.Configuration["Korong:BaseUrl"]!);
       client.Timeout = TimeSpan.FromSeconds(3);
   });
   ```

5. A controller egy sort kér, a nézet pedig a `null`-ra is fel van készülve:

   ```csharp
   WorkshopPage? page = await korongClient.SearchAsync(search);
   ```

   ```cshtml
   @if (Model is null)
   {
       <p class="alert alert-warning">A kézműves programok most nem érhetők el. Nézz vissza később.</p>
   }
   ```

6. A két alkalmazás együtt: jobb kattintás a megoldáson, *Configure Startup Projects*, *Multiple startup projects*.

**Képernyőkép:**

<p class="figure"><img class="shot" src="img/web_partner.png" alt="A Programajánló oldal a Korong foglalkozásaival" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Mindkettő fut, keresés: „fest” | két program, a cím a Korong adatlapjára visz |
| Leállítod a `WorkshopWeb`-et, és frissítesz | az oldal megnyílik, benne a „most nem érhetők el” üzenet |
| A `WorkshopPartner` naplója | figyelmeztetés a kivétellel és a hívott címmel |

> **Elmélet: melyiket mikor?**
>
> - **Szerveroldali nézet:** tartalom, amelyet keresők is olvasnak; egyszerű űrlapok; kevés interakció. Ez az alapeset, ez a legkevesebb kód.
> - **API-ra épülő nézet egy oldalon belül:** sokat kattintó, belső felület (karbantartás, naptár, irányítópult), egy egyébként szerveroldali alkalmazásban.
> - **SPA külön API-val:** ha a frontend önálló csapat munkája, vagy mobilapp is használja ugyanazt az API-t. Cserébe két alkalmazást kell fejleszteni, kiadni és összehangolni.
>
> A Korong a másodikat használja: a látogatói oldalak szerveroldaliak, a karbantartás API-ra épül. Vegyes megoldást választani nem következetlenség.

---

## Mi a hiba?

**A)** A böngészőbe írt `/api/workshops` címre `415 Unsupported Media Type` jön. Honnan akarja az action a szűrőt olvasni, és melyik szó hiányzik?

```csharp
[HttpGet]
public async Task<ActionResult<WorkshopPage>> GetPage(WorkshopFilter filter)
```

**B)** Minden adat jó, az ár mégis `0`, ha a felhasználó üresen hagyta. Miért nem szólt a `[Required]`?

```ts
price: Number(data.get("Price")),
```

**C)** A hívott cím `https://partner.example/api/workshops` lett, nem `https://partner.example/korong/api/workshops`. Hol a hiba?

```json
"BaseUrl": "https://partner.example/korong"
```

**D)** Nem létező azonosítónál a szerkesztő mégis kinyílik: a Cím „Not Found”, a Leírás „undefined”, a többi mező üres. Honnan jön a két szöveg, és mit felejtett el a szerző?

```ts
const workshop = await (await fetch(`/api/workshops/${id}`)).json() as WorkshopDto;
```

**E)** A kolléga kivette a tokent, mert „az API-knál nem szokás”. Mikor van igaza, és itt miért nincs?

## Gyakorló feladatok

1. **Rendezés.** A fejléc cellái legyenek gombok: kattintásra a megfelelő `sort` értékkel kérjék újra a listát. Az aktuális rendezés legyen látható és képernyőolvasóval is követhető (`aria-sort`).
2. **Kategóriák API-val.** Készíts `/api/categories` végpontokat a 13. fejezet `CategoryService`-ére, és a kategóriák oldala is működjön oldalbetöltés nélkül. Melyik részt tudtad átvenni a `Scripts` mappából?
3. **OpenAPI.** Vedd fel a `Microsoft.AspNetCore.OpenApi` csomagot, és nézd meg az `/openapi/v1.json` tartalmát. Az API-n kívül a nézetes controllerek is szerepelnek benne?
4. **Generált típusok.** Az előző feladat leírásából az `openapi-typescript` eszközzel (Node.js kell hozzá) készíts TypeScript-típusokat, és cseréld le velük a kézzel írt interfészeket. Mi történik most, ha a szerveren átnevezel egy mezőt?
5. **Vissza gomb.** A keresés és a lapszám kerüljön bele a címbe (`history.pushState`), és a böngésző *Vissza* gombja is működjön (`popstate`). Mennyi munka volt visszahozni azt, amit a szerveroldali lista ingyen adott?

> **Interjún.** Gyakori kérdés, hogy miben különbözik a `Controller` a `ControllerBase`-től, mit ad az `[ApiController]`, és mikor választanál szerveroldali nézetet SPA helyett. A harmadikra ne eszközt nevezz meg, hanem szempontokat: ki használja, mennyi rajta az interakció, kell-e keresőnek látnia, és hány csapat fog dolgozni rajta.

---

# 15 – A kérés útja belülről

| | |
|---|---|
| **Témakör** | a kérés-csővezeték, saját middleware, sorrend; végpont és metaadat; beállítások (`IOptions`), ellenőrzésük induláskor; szűrők (filter); élettartamok; központi hibakezelés; `CancellationToken` |
| **Előfeltétel** | 08., 09. és 14. fejezet |
| **Emlékeztető** | `Program.cs` és a kérés útja: 1.2; hibaoldalak: 8.2 |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH16`](samples/CH16): a 15. és a 16. fejezet közös végállapota; innen indulsz: [`CH14`](samples/CH14) |

Az 1. fejezetben annyi elég volt, hogy a kérés eljut a controllerig. Közben viszont tucatnyi kódon megy át: valami belépteti a felhasználót, valami kiszolgálja a képet, valami elkapja a kivételt. Ebben a fejezetben mi is beállunk a sorba, és kiderül, melyik feladatnak melyik ponton van a helye.

**Olvasnivaló a fejezethez:** [ASP.NET Core Middleware](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0) és [Filters in ASP.NET Core](https://learn.microsoft.com/aspnet/core/mvc/controllers/filters?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Elmélet: a csővezeték**
>
> A `Program.cs` `app.Use…` sorai egy láncot építenek. Minden elem megkapja a kérést, és három dolgot tehet: csinál valamit, továbbadja a következőnek (`next`), vagy maga válaszol, és nem adja tovább. A válasz ugyanazon az úton jön vissza, **fordított sorrendben**. Aki az elején áll, az lát mindent: elsőként a kérést, utolsóként a választ. A minta neve *chain of responsibility* (felelősséglánc).
>
> A Korong lánca:
>
> | # | Elem | Mit tesz? |
> |---|---|---|
> | 1 | `UseExceptionHandler` | elkapja, amit a mögötte lévők eldobnak |
> | 2 | `UseStatusCodePagesWithReExecute` | a visszafelé jövő üres hibaválaszból oldalt készít |
> | 3 | `UseHttpsRedirection` | HTTP-kérésnél átirányít, és nem ad tovább |
> | 4 | `UseRequestLocalization` | beállítja a kérés nyelvét |
> | 5 | `UseRouting` | kiválasztja a végpontot, de még **nem futtatja** |
> | 6 | `UseAuthentication` | a sütiből kiolvassa, ki a felhasználó |
> | 7 | `UseAuthorization` | megnézi, szabad-e neki, amit az 5. pont kiválasztott |
> | 8 | végpont | statikus fájl, vagy egy controller actionje |
>
> A sorrend jelentést hordoz. Az engedély ellenőrzéséhez tudni kell, **ki** kér (6) és **mit** (5), ezért a 7. nem állhat előbb.

---

## 15.1 Saját middleware: a lassú kérések naplója

**Cél:** fél másodpercnél tovább tartó kérésről figyelmeztetés kerül a naplóba.

> **Új elem: middleware osztály**
>
> Egy osztály, amelynek a konstruktora megkapja a lánc folytatását (`RequestDelegate next`), és van egy `InvokeAsync(HttpContext context)` metódusa. Ami az `await next(context)` előtt áll, az a kérés útján fut le, ami utána, az a válaszén.
>
> A middleware **egyetlen példányban** él, az alkalmazás indulásától a leállásáig. Kérésenként változó adatot ezért mezőben nem tárolhat, és scoped szolgáltatást (például a contextet) a konstruktorában nem kérhet. Ilyet az `InvokeAsync` további paramétereként lehet.

**Működés:**

1. Új mappa: `Middleware`, benne `SlowRequestMiddleware.cs`:

   ```csharp
   public class SlowRequestMiddleware(
       RequestDelegate next,
       IOptionsMonitor<SiteOptions> options,
       ILogger<SlowRequestMiddleware> logger)
   {
       public async Task InvokeAsync(HttpContext context)
       {
           long start = Stopwatch.GetTimestamp();
           try
           {
               await next(context);
           }
           finally
           {
               double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
               if (elapsed > options.CurrentValue.SlowRequestMs)
               {
                   logger.LogWarning("Lassú kérés: {Method} {Path}, {Elapsed:F0} ms",
                       context.Request.Method, context.Request.Path, elapsed);
               }
           }
       }
   }
   ```

   Az `IOptionsMonitor<SiteOptions>` a 15.2-ben készül el, addig írj a helyére `500`-at. A `finally` miatt a kivétellel végződő kérés ideje is bekerül.
2. A `Program.cs`-ben a lánc **legelejére** kerül, hogy a többi elem idejét is mérje:

   ```csharp
   app.UseMiddleware<SlowRequestMiddleware>();
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Indítás után az első oldal | `Lassú kérés: GET /, 784 ms` (a szám nálad más) |
| Ugyanaz még egyszer | nincs figyelmeztetés |

> **Figyeld meg: az első kérés mindig lassú.** Ilyenkor fordulnak le a metódusok, épül fel az EF modellje, és nyílik meg az első adatbázis-kapcsolat. Mérni ezért csak bemelegítés után érdemes, élesben pedig az új verziót egy próbakéréssel szokás felébreszteni, mielőtt a látogatók megkapják.

> **Jó tudni:** minden kérés egyszerű naplózásához nem kell saját middleware. A keretrendszer maga is feljegyzi a kérés kezdetét, végét és idejét, csak az `appsettings.json` `"Microsoft.AspNetCore": "Warning"` sora elrejti. Állítsd át a `Microsoft.AspNetCore.Hosting.Diagnostics` kategóriát `Information`-re, és ott van.

---

## 15.2 Beállítások típussal

**Cél:** a lapméret, a lassúság határa és a karbantartás kapcsolója az `appsettings.json`-ból jön, és hibás értékkel az alkalmazás el sem indul.

> **Új elem: `IOptions`**
>
> A beállítások egy szakaszát osztály írja le. A szolgáltatás nem a `Configuration["Site:PageSize"]` szöveget kéri, hanem ezt az osztályt, így nincs elgépelhető kulcs és kézi számmá alakítás. Három alakja van:
>
> | Kérheted így | Mikor olvassa be? | Hová való? |
> |---|---|---|
> | `IOptions<T>` | egyszer, induláskor | ahol az érték úgysem változik |
> | `IOptionsSnapshot<T>` | kérésenként egyszer | scoped szolgáltatásba |
> | `IOptionsMonitor<T>` | mindig a legfrissebb (`CurrentValue`) | egypéldányos osztályba, például middleware-be |

**Működés:**

1. `Options/SiteOptions.cs`. Az alapérték az osztályban van, a fájlból bármelyik kihagyható:

   ```csharp
   // Az appsettings.json „Site” szakasza.
   public class SiteOptions
   {
       [Range(1, 50)]
       public int PageSize { get; set; } = 5;

       [Range(1, 60_000)]
       public int SlowRequestMs { get; set; } = 500;

       public bool MaintenanceMode { get; set; }
   }
   ```

   ```json
   "Site": {
     "PageSize": 5,
     "SlowRequestMs": 500,
     "MaintenanceMode": false
   }
   ```

2. Bejegyzés. A `ValidateOnStart` nélkül a hibás érték csak az első használatkor derülne ki:

   ```csharp
   builder.Services.AddOptions<SiteOptions>()
       .BindConfiguration("Site")
       .ValidateDataAnnotations()
       .ValidateOnStart();
   ```

3. A `WorkshopService`-ből törlöd a `PageSize` állandót. A konstruktorba `IOptionsSnapshot<SiteOptions> options` kerül, a keresésbe pedig `options.Value.PageSize`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Futás közben `"PageSize": 3`, mentés, frissítés | három sor egy lapon, újraindítás nélkül |
| `"PageSize": 0`, majd indítás | `OptionsValidationException: … The field PageSize must be between 1 and 50.` |
| Futás közben `"PageSize": 0`, mentés, frissítés | minden kérés `500`, a css is. Írd vissza |

> **Figyeld meg: a `ValidateOnStart` csak az indulást védi.** A futás közben elrontott érték a következő olvasáskor dob kivételt. Nálunk a legelső middleware is olvassa a beállításokat, mégpedig a hibakezelő **előtt**, ezért hibaoldal sem készül. Az élő átírás kényelmes, de az éles szerveren ugyanolyan óvatosságot kíván, mint egy új verzió.

> **Elmélet: honnan jön egy beállítás?** Több forrásból, és a későbbi felülírja a korábbit: `appsettings.json`, `appsettings.{környezet}.json`, felhasználói titkok (fejlesztéskor), környezeti változók, parancssor. Környezeti változóban a szintek között két aláhúzás áll: `Site__PageSize=10`. Ezért működik ugyanaz a kiadott csomag a teszt- és az éles szerveren: nem a fájlt írják át, hanem a környezetet állítják be.

---

## 15.3 Karbantartás

**Cél:** egy kapcsolóra a látogatók „Karbantartás” oldalt kapnak, a munkatársak viszont be tudnak lépni, és közben dolgozhatnak.

> **Új elem: végpont és metaadat**
>
> A `UseRouting` után a `context.GetEndpoint()` megmondja, mi fog lefutni. A végpont **metaadata** az action és a controller összes attribútuma. Az `[Authorize]` magától nem csinál semmit: a `UseAuthorization` olvassa ki innen, és ő dönt. Ugyanígy készíthetsz saját jelölést.

**Működés:**

1. A jelölés egy üres attribútum:

   ```csharp
   // Jelölés: ez az oldal karbantartás közben is nyitva van.
   [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
   public class AllowDuringMaintenanceAttribute : Attribute;
   ```

2. `MaintenanceMiddleware.cs`:

   ```csharp
   public class MaintenanceMiddleware(
       RequestDelegate next, IOptionsMonitor<SiteOptions> options)
   {
       public async Task InvokeAsync(HttpContext context)
       {
           if (options.CurrentValue.MaintenanceMode
               && !context.User.IsInRole(RoleNames.Staff)
               && IsClosed(context.GetEndpoint()))
           {
               // Nincs next: a kérés innen visszafordul.
               context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
               context.Response.Headers.RetryAfter = "600";
               return;
           }
           await next(context);
       }

       // Csak a controllerek zárnak be, a css és a kép nem.
       private static bool IsClosed(Endpoint? endpoint)
       {
           return endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>() is not null
               && endpoint.Metadata.GetMetadata<AllowDuringMaintenanceAttribute>() is null;
       }
   }
   ```

   A `503` azt jelenti: átmenetileg nem elérhető. A `Retry-After` fejléc másodpercben mondja meg, mikor érdemes visszajönni. A keresőrobotok ezt értik, és nem törlik az oldalt a találatok közül. Az API ugyanezt üres törzzsel küldi, mert a 14.2 `[SkipStatusCodePages]` jelölése ott kikapcsolja a hibaoldalt.
3. A helye a láncban:

   ```csharp
   app.UseAuthentication();
   app.UseMiddleware<MaintenanceMiddleware>();
   app.UseAuthorization();
   ```

4. Az `[AllowDuringMaintenance]` az `AccountController`-re és a hibaoldalak controllerére (15.5) kerül. A `Status.cshtml` egy új sort kap:

   ```csharp
   503 => ("Karbantartás", "Néhány perc múlva újra nyitva vagyunk."),
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Futás közben `"MaintenanceMode": true`, majd bármelyik oldal | „Karbantartás”, formázva, `503` |
| `/account/login`, belépés munkatársként | minden oldal működik |
| A lánc 3. pontbeli három sorából a középsőt a `UseAuthentication` elé teszed | a munkatárs is kizárva: ott még senki sincs belépve. Írd vissza |

> **Jó tudni:** ez az oldal a közös layoutot használja, vagyis az adatbázist is (kategóriamenü). Ha a karbantartás épp az adatbázist érinti, egy önálló, statikus HTML-fájl a biztosabb, amelyet nem is az alkalmazás ad, hanem az előtte álló webszerver.

---

## 15.4 Szűrők

**Cél:** minden munkatársi módosításnak nyoma marad: ki, melyik action, melyik azonosító, sikerült-e.

> **Új elem: szűrő (filter)**
>
> A middleware az egész kérést látja, az MVC-ről viszont semmit sem tud. A szűrő az MVC-n **belül** fut, közvetlenül az action körül, ezért ismeri az action nevét, a paramétereit és a `ModelState`-et.
>
> | Fajta | Mikor fut? | Példa |
> |---|---|---|
> | Authorization | legelsőként | az antiforgery token ellenőrzése |
> | Resource | a modellkötés előtt és a végén | gyorsítótár |
> | Action | az action előtt és után | napló, közös ellenőrzés |
> | Exception | ha az action kivételt dobott | hiba átalakítása |
> | Result | a nézet elkészítése előtt és után | fejléc hozzáadása |
>
> A 4. fejezetben már bekapcsoltál egyet: az `AutoValidateAntiforgeryTokenAttribute` is szűrő.

**Működés:**

1. `Filters/StaffActivityFilter.cs`:

   ```csharp
   // Nyoma marad annak, melyik munkatárs mit módosított.
   public class StaffActivityFilter(ILogger<StaffActivityFilter> logger) : IAsyncActionFilter
   {
       public async Task OnActionExecutionAsync(
           ActionExecutingContext context, ActionExecutionDelegate next)
       {
           // Itt még nem futott le az action.
           ActionExecutedContext executed = await next();
           // Itt már igen.
           ClaimsPrincipal user = context.HttpContext.User;
           if (HttpMethods.IsGet(context.HttpContext.Request.Method)
               || !user.IsInRole(RoleNames.Staff))
           {
               return;
           }
           string outcome = executed.Exception is not null ? "kivétel"
               : context.ModelState.IsValid ? "rendben" : "hibás űrlap";
           logger.LogInformation("Munkatárs {UserId}: {Action}, azonosító: {Id}, {Outcome}",
               user.FindFirstValue(ClaimTypes.NameIdentifier),
               context.ActionDescriptor.DisplayName,
               context.RouteData.Values["id"] ?? "–", outcome);
       }
   }
   ```

   Az azonosító kerül a naplóba, nem a név és az e-mail-cím: a naplófájlt sokan látják, és sokáig megmarad.
2. Bekapcsolás minden controllerre, az antiforgery szűrő alatt:

   ```csharp
   options.Filters.Add<StaffActivityFilter>();
   ```

   Ha csak egy-két helyre kell, attribútumként is ráteheted: `[ServiceFilter<StaffActivityFilter>]`. Ilyenkor az `AddScoped<StaffActivityFilter>()` is szükséges.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Belépés munkatársként | `… AccountController.Login (WorkshopWeb), azonosító: –, rendben`: a szűrő a végén néz rá a felhasználóra, és addigra beléptél |
| Új kategória az Admin területen | `… CategoriesController.Create (WorkshopWeb), azonosító: –, rendben` |
| Egy foglalkozás módosítása a 14. fejezet oldalán | `… WorkshopsApiController.Update (WorkshopWeb), azonosító: 1, rendben` |
| Ugyanott új foglalkozás, üres űrlappal | **nincs** naplósor |

> **Figyeld meg: miért nincs sor az utolsónál?** Az `[ApiController]` automatikus `400`-a maga is egy action-szűrő, és előbb áll a sorban, mint a miénk. Nem adja tovább a kérést, ezért sem a mi szűrőnk, sem az action nem fut le. A szűrők pont úgy láncot alkotnak, mint a middleware-ek.

> **Elmélet: middleware, szűrő vagy szolgáltatás?** Három kérdés dönti el. Kell-e minden kérésre, a képekre is? → middleware. Kell-e hozzá az action vagy a modell? → szűrő. Üzleti szabály, amelynek akkor is érvényesnek kell lennie, ha nem webről jön a hívás? → szolgáltatás. A leggyakoribb hiba az üzleti szabály szűrőbe rejtése: a controllert olvasva nem látszik, hogy ott van.

---

## 15.5 Hibák egy helyen

**Cél:** váratlan hiba esetén az API JSON-nal válaszol, az oldalak hibaoldallal. Részlet egyikből sem szivárog ki.

A 14. fejezet API-ja élesben, kezeletlen kivételnél, a 8.2 HTML-hibaoldalát küldi. A böngésző szkriptje felkészült rá, egy másik rendszer viszont nem tud vele mit kezdeni.

> **Új elem: `IExceptionHandler`**
>
> A `UseExceptionHandler` sorban megkérdezi a bejegyzett kezelőket. Amelyik `true`-t ad vissza, az elintézte a választ. Ha mind `false`-t mond, marad a hibaoldal.

**Működés:**

1. `Handlers/ApiExceptionHandler.cs`:

   ```csharp
   public class ApiExceptionHandler(
       IProblemDetailsService problemDetailsService,
       ILogger<ApiExceptionHandler> logger) : IExceptionHandler
   {
       public async ValueTask<bool> TryHandleAsync(HttpContext context,
           Exception exception, CancellationToken cancellationToken)
       {
           // A Request.Path itt már a hibaoldal címe, az eredetit ez őrzi.
           PathString path = context.Features.Get<IExceptionHandlerPathFeature>()?.Path;
           if (!path.StartsWithSegments("/api"))
           {
               // Nem az enyém: marad a 8.2 hibaoldala.
               return false;
           }
           // Amit egy handler elintéz, azt a keretrendszer már nem naplózza.
           logger.LogError(exception, "Hiba az API-ban: {Method} {Path}",
               context.Request.Method, path);
           return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
           {
               HttpContext = context,
               Exception = exception,
               ProblemDetails =
               {
                   Status = StatusCodes.Status500InternalServerError,
                   Detail = "Váratlan hiba történt a szerveren."
               }
           });
       }
   }
   ```

   A `PathString.StartsWithSegments` teljes szakaszokat hasonlít össze, a kis- és nagybetűt nem különbözteti meg, ahogy az útválasztás sem. A sima `StartsWith("/api/")` az `/API/workshops` címnél tévedne.
2. Bejegyzés:

   ```csharp
   builder.Services.AddProblemDetails();
   builder.Services.AddExceptionHandler<ApiExceptionHandler>();
   ```

3. A hibaoldal eddig a `HomeController`-ben volt, amely a `WorkshopService`-t kéri a konstruktorában. Ha épp azt nem lehet létrehozni, a hibaoldal is hibával áll le. A két action ezért saját controllerbe költözik, amelynek nincs mitől elromlania:

   ```csharp
   // Szándékosan nem kér semmit, ami elromolhat: se szolgáltatást, se adatbázist.
   [IgnoreAntiforgeryToken]
   [AllowDuringMaintenance]
   public class ErrorController(ILogger<ErrorController> logger) : Controller
   {
       // Az üres hibaválaszok (404, 400 …) oldala.
       [Route("error/status/{code:int}")]
       public IActionResult Status(int code)
       {
           return View(code);
       }
   ```

   A kivételek actionje `Index` néven, `[Route("error")]` útvonallal kerül ide. A nézetét névvel kell kérni, mert a fájl továbbra is a `Views/Shared/Error.cshtml`: `return View("Error", new ErrorViewModel { … });`. A `Status.cshtml` a `Views/Error` mappába költözik. A `Program.cs` két címe is változik: `"/error"` és `"/error/status/{0}"`.
4. Teszt. Az interfész itt is segít: a repository helyére olyat adunk, amelyet létre sem lehet hozni.

   ```csharp
   // Éles környezet, szándékosan hibázó repository: a válasz alakja a címtől függ.
   [Theory]
   [InlineData("/api/workshops", "application/problem+json")]
   [InlineData("/API/Workshops", "application/problem+json")]
   [InlineData("/workshops", "text/html")]
   public async Task UnhandledException_FitsTheCaller(string url, string mediaType)
   {
       using WorkshopWebFactory factory = new();
       HttpClient client = factory.WithWebHostBuilder(builder => builder
           .UseEnvironment("Production")
           .ConfigureTestServices(services => services.AddScoped<IWorkshopRepository>(
               _ => throw new InvalidOperationException("belső részlet"))))
           .CreateClient();

       HttpResponseMessage response = await client.GetAsync(url);

       Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
       Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
       Assert.DoesNotContain("belső részlet", await response.Content.ReadAsStringAsync());
   }
   ```

   A `ConfigureTestServices` a `Program.cs` bejegyzései **után** fut, és mindig az utolsó bejegyzés nyer.
5. A karbantartásnak is legyen tesztje: a `MaintenanceFactory` a `WorkshopWebFactory` leszármazottja, amely `builder.UseSetting("Site:MaintenanceMode", "true")` sorral egészíti ki a beállításokat. Vizsgáld a látogatót (`503`), a belépő oldalt és a css-t (`200`), valamint a munkatársat.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 65 zöld teszt |
| A két actiont visszateszed a `HomeController`-be | a `/workshops` sor piros: a hibaoldal helyett kivétel jön |

> **Figyeld meg: két néma csapda.** Mindkettőt a teszt és a napló mutatta meg, nem a fordító. (1) A kezelőben a `context.Request.Path` már `/error`, mert a hibaoldal beállításakor a keretrendszer átírja. Aki ezt vizsgálja, annak a kezelője soha nem lép működésbe. (2) A .NET 10-ben az elintézettnek jelzett kivételt a keretrendszer nem naplózza. Ha a kezelőd sem teszi, a hiba nyomtalanul eltűnik.

---

## 15.6 A megszakított kérés

**Cél:** ha a látogató elnavigál, vagy a kereső új kérést indít, a szerver abbahagyja a régi lekérdezést.

A 14.3 keresője gépelés közben megszakítja az elavult kérést. A böngésző már nem várja a választ, a szerver viszont erről nem tud: végigfuttatja a lekérdezést, és a semminek küldi el.

> **Új elem: `CancellationToken`**
>
> Egy jelzés, amelyet a hívó ad át, és a hívott időnként megnéz: folytassam még? Az action paramétereként a keretrendszer azt a tokent adja, amely a kapcsolat megszakadásakor jelez. A dolgod az, hogy végigadd az adatbázisig.

**Működés:**

1. Az actionök, amelyeket gyakran megszakítanak (`Index`, `Results`, `Suggest` és az API `GetPage`), kapnak egy paramétert:

   ```csharp
   public async Task<ActionResult<WorkshopPage>> GetPage(
       [FromQuery] WorkshopFilter filter, CancellationToken cancellationToken)
   {
       return await workshopService.SearchAsync(filter, cancellationToken);
   }
   ```

2. A szolgáltatásban és a repositoryban alapértékkel, így a többi hívót nem kell átírni:

   ```csharp
   Task<WorkshopPage> SearchAsync(WorkshopFilter filter, int pageSize,
       CancellationToken cancellationToken = default);
   ```

   A végén az EF kapja meg: `query.CountAsync(cancellationToken)`, `.ToListAsync(cancellationToken)`.
3. A megszakított lekérdezés kivétellel ér véget. Ez nem hiba, ezért saját kezelőt kap, amelyet az `ApiExceptionHandler` **elé** kell bejegyezni:

   ```csharp
   // A látogató elnavigált, a lekérdezés ezért szakadt meg. Ez nem hiba.
   public class CancelledRequestHandler : IExceptionHandler
   {
       public ValueTask<bool> TryHandleAsync(HttpContext context,
           Exception exception, CancellationToken cancellationToken)
       {
           if (!context.RequestAborted.IsCancellationRequested)
           {
               return ValueTask.FromResult(false);
           }
           context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
           return ValueTask.FromResult(true);
       }
   }
   ```

**Ellenőrizd:** tedd ideiglenesen a repository `SearchAsync` metódusának elejére, hogy legyen mit megszakítani:

```csharp
await Context.Database.ExecuteSqlAsync($"WAITFOR DELAY '00:00:05'", cancellationToken);
```

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Megnyitod a listát, és egy másodperc múlva továbbmész | a naplóban `Lassú kérés: GET /workshops, 1021 ms`, nem öt másodperc |
| Ugyanez a `cancellationToken` nélkül | `5…` ms: a szerver végigvárta |

> **Jó tudni:** fejlesztői környezetben ilyenkor egy `SqlException` is megjelenik, `Operation cancelled by user` szöveggel. A fejlesztői hibaoldal naplózza, a mi kezelőnk csak élesben működik. Ne ijedj meg tőle.

> **Figyeld meg: mit ne szakíts meg?** Módosításnál (`POST`, `PUT`, `DELETE`) a tokent szándékosan nem adjuk tovább. Ha a felhasználó a *Mentés* után rögtön becsukja a lapot, a mentésnek attól még meg kell történnie. Olvasást bátran megszakíthatsz, írást csak akkor, ha végiggondoltad, mi marad utána.

---

## Mi a hiba?

**A)** Minden belépett felhasználó a belépő oldalra kerül vissza, akárhányszor lép be. Melyik két sor cserélődött fel?

```csharp
app.UseRouting();
app.UseAuthorization();
app.UseAuthentication();
```

**B)** Az indulás `Cannot consume scoped service 'WorkshopWeb.Repositories.IWorkshopRepository' from singleton` hibával áll le. Miért jó, hogy leáll? Ezt az ellenőrzést csak a fejlesztői környezet végzi el: mi történne élesben, ha egyszerre többen nyitnák meg a listát?

```csharp
builder.Services.AddSingleton<WorkshopService>();
```

**C)** A számláló néha kevesebbet mutat, mint ahány kérés jött, és egyszer két felhasználó egymás nevét látta. Mi a közös ok?

```csharp
public class VisitorMiddleware(RequestDelegate next)
{
    private int count;
    private string? currentUser;
    // …
}
```

**D)** A fejléc beállítása kivételt dob, de csak akkor, ha az oldal elkészült: `Headers are read-only, response has already started`. Hová kell átkerülnie a sornak?

```csharp
await next(context);
context.Response.Headers["X-App"] = "Korong";
```

**E)** A karbantartás kapcsolója csak újraindítás után hat. Melyik típust kérte a szerző?

```csharp
public class MaintenanceMiddleware(RequestDelegate next, IOptions<SiteOptions> options)
```

## Gyakorló feladatok

1. **Pontosabb napló.** A `StaffActivityFilter` a `409`-cel elutasított mentésre is azt írja, hogy „rendben”. Az `executed.Result` alapján különböztesd meg. (Segítség: `IStatusCodeActionResult`.)
2. **Nyitvatartás.** A `Site` szakaszba kerüljön `MaintenanceUntil` időpont. A `Retry-After` ebből számolódjon, és az oldal is írja ki, mikor nyit újra a weboldal. Mi legyen, ha az időpont már elmúlt?
3. **Biztonsági fejlécek.** Írj middleware-t, amely minden válaszhoz hozzáadja az `X-Content-Type-Options: nosniff` és a `Referrer-Policy: strict-origin-when-cross-origin` fejlécet. A statikus fájlokhoz is odakerül? A 19. fejezetben folytatjuk.
4. **Két nyelv.** A `UseRequestLocalization` most csak a `hu-HU`-t ismeri. Vedd fel az `en-US`-t is, és nézd meg, mi változik a `?culture=en-US` paraméterrel: a dátum, a tizedesjel, a hibaüzenetek? Írd össze, mi kellene még egy valódi kétnyelvű oldalhoz. (A 31.4-ben el is készül.)
5. **Kérésazonosító.** Ha a kérésnek van `X-Request-Id` fejléce, kerüljön bele minden naplósorba (`logger.BeginScope`), ha nincs, kapjon egyet, és a válaszban is legyen ott. Mire jó ez, ha a `WorkshopPartner` hívja a Korongot?

> **Interjún.** A „mi történik, amikor megérkezik egy kérés?” az egyik legtöbbet eláruló kérdés, mert bármilyen mélyen lehet rá válaszolni. Kezdd a lánccal és a sorrenddel, utána jöhet a végpont, a modellkötés, a szűrők, az action és a nézet. Az élettartamokból a tipikus továbbkérdezés: mi történik, ha egy singleton scoped szolgáltatást kap?

---

# 16 – Csapatban dolgozni: pull request, code review, GitHub Actions

| | |
|---|---|
| **Témakör** | közös kódstílus (`.editorconfig`), figyelmeztetésből hiba, rögzített SDK; build-szerver (GitHub Actions), teszt valódi SQL Serverrel; egy változtatás útja; code review; ütköző migrációk |
| **Előfeltétel** | 11., 13. és 15. fejezet |
| **Emlékeztető** | ágak, pull request, Visual Studio és GitHub: [GitHub-útmutató](https://github.com/JuhaszZoltan/GitHubGuide2026) |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH16`](samples/CH16): a 15. és a 16. fejezet közös végállapota |

Eddig egyedül dolgoztál: ami nálad lefordult, az kész volt. Egy munkahelyen ugyanazt a kódot tízen írják, és a te változtatásodat más olvassa el, mielőtt bekerül. Ebben a fejezetben a Korong repóját tesszük alkalmassá erre: a gép elvégzi, amit gép is ellenőrizhet, az embernek pedig az marad, amihez gondolkodni kell.

**Olvasnivaló a fejezethez:** [Google: How to do a code review](https://google.github.io/eng-practices/review/reviewer/) (angolul) és a [GitHub Actions dokumentációja](https://docs.github.com/actions/get-started/understand-github-actions).

> **Elmélet: folyamatos integráció**
>
> Ha két ember három hétig külön dolgozik, az összefésülés is napokig tart. A **folyamatos integráció** (continuous integration, CI) ezt fordítja meg: mindenki kis lépésekben, naponta illeszti be a munkáját a közös ágba, és minden beillesztést automatikus fordítás és teszt véd. A szó tehát elsősorban munkamódszert jelent, a build-szerver csak az eszköze.
>
> A **folyamatos szállítás** (continuous delivery, CD) egy lépéssel tovább megy: ami átment az ellenőrzésen, az bármikor kiadható. Ennek a gépi része a 23. fejezetben jön.
>
> Ágakból is ennyi elég: egy `main`, amely mindig működik, és rövid életű ágak, egy-egy feladathoz egy. Régebbi projektekben találkozhatsz a több állandó ággal dolgozó *Git flow* modellel (`develop`, `release/…`, `hotfix/…`), dobozos, ritkán kiadott szoftvernél ennek is van értelme.

---

## 16.1 Szabályok, amelyeket a fordító tartat be

**Cél:** ha valaki a megbeszélt stílustól eltérő kódot ír, azt a fordító szóvá teszi, nem a kollégája.

**Új elem:** `.editorconfig`, `Directory.Build.props`, `global.json`. Mindhárom a megoldás gyökerébe kerül, a `.slnx` mellé, és a repó része.

**Működés:**

1. Az `.editorconfig` a formázás és a kódstílus szabálya. A Visual Studio is ebből dolgozik, amikor behúz vagy kódot generál. (*Add → New Item… → editorconfig File*, vagy kézzel.) Az első szakasz minden fájlra szól:

   ```ini
   root = true

   [*]
   charset = utf-8
   indent_style = space
   indent_size = 4
   insert_final_newline = true
   trim_trailing_whitespace = true
   ```

   A C#-fájloknak külön szabályai vannak:

   ```ini
   [*.cs]
   # Fájl szintű névtér, using sorok felül
   csharp_style_namespace_declarations = file_scoped:warning
   csharp_using_directive_placement = outside_namespace:warning
   dotnet_sort_system_directives_first = true

   # Kiírt típus; var csak ott, ahol a típusnak nincs neve
   csharp_style_var_for_built_in_types = false:warning
   csharp_style_var_when_type_is_apparent = false:warning

   # Kapcsos zárójel egysoros if után is
   csharp_prefer_braces = true:warning

   # Fel nem használt using
   dotnet_diagnostic.IDE0005.severity = warning

   [**/Migrations/*.cs]
   generated_code = true
   ```

   Az utolsó szakasz a generált kódot kiveszi az ellenőrzés alól. A `var a = GetThings();` alakot ez a beállítás átengedi, pedig ott látszik legkevésbé a típus. A szigorúbb kapcsoló (`csharp_style_var_elsewhere`) a `Program.cs` sablonsorait is hibának venné, ezért ezt az egyet az olvasóra hagyjuk.
2. A `Directory.Build.props` minden projektbe bekerül, amely alatta van. Ami itt áll, azt nem kell három `.csproj`-ban ismételni:

   ```xml
   <Project>

     <!-- A megoldás minden projektjére érvényes. -->
     <PropertyGroup>
       <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
       <WarningsNotAsErrors>NU1901;NU1902;NU1903;NU1904</WarningsNotAsErrors>
       <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
       <GenerateDocumentationFile>true</GenerateDocumentationFile>
       <NoWarn>$(NoWarn);CS1591</NoWarn>
     </PropertyGroup>

   </Project>
   ```

   | Sor | Miért kell? |
   |----------|----------------|
   | `TreatWarningsAsErrors` | a figyelmeztetés hiba: nem lehet „majd egyszer” kijavítani |
   | `WarningsNotAsErrors` | a sebezhető csomag figyelmeztetése ne állítsa meg a fordítást (lásd lent) |
   | `EnforceCodeStyleInBuild` | az `IDE…` szabályok fordításkor is fussanak, ne csak a szerkesztőben |
   | `GenerateDocumentationFile` | e nélkül az `IDE0005` fordításkor nem működik; a `CS1591` (hiányzó dokumentáció) közben hallgasson |

3. A `global.json` rögzíti, melyik SDK fordítson. Aki régebbivel próbálja, érthető hibát kap:

   ```json
   {
     "sdk": {
       "version": "10.0.100",
       "rollForward": "latestFeature"
     }
   }
   ```

   A `latestFeature` jelentése: bármelyik 10.0-s SDK jó, amelyik ennél nem régebbi.
4. Fordítás, és a talált hibák javítása.

**Ellenőrizd:** írj egy osztályt, amely mindent elront, majd fordíts, végül töröld.

| Mi van benne? | Mi az elvárt eredmény? |
|---|---|
| `var y = x + 1;` | `IDE0008: Use explicit type instead of 'var'` |
| `if (y > 3)` és alatta `return 0;`, kapcsos zárójel nélkül | `IDE0011: Add braces to 'if' statement.` |
| `namespace … { }` blokkal | `IDE0161: Convert to file-scoped namespace` |
| fölösleges `using System.Text;` | `IDE0005: Using directive is unnecessary.` |
| `string s = null;` | `CS8600`, és a fordítás megáll |

> **Figyeld meg: a jegyzet kódján is talált egyet.** A 9.4 `UsersController`-ében egyetlen helyen `var` állt, ahol a típusnak van neve (`List<UserListItem>`). Hónapokig senkinek sem tűnt volna fel, a gépnek pár másodperc volt. Ez a jó munkamegosztás: stílusról emberek között ne kelljen vitatkozni.

> **Jó tudni: a figyelmeztetés, amely magától jelenik meg.** A NuGet minden visszaállításkor megnézi, van-e a csomagjaidban ismert biztonsági hiba (`NU1901`–`NU1904`), a .NET 10-ben már a közvetett függőségekben is. Ha ez is hibának számítana, egy tegnap még zöld, változatlan kód ma nem fordulna le, és egy sürgős javítást sem tudnál kiadni. A figyelmeztetést viszont ne hagyd ott: a csomag frissítése legyen külön feladat. A listát a `dotnet list package --vulnerable --include-transitive` is kiírja.

---

## 16.2 Build-szerver

**Cél:** minden pull requesthez a GitHub lefordítja a kódot, és lefuttatja a teszteket, egy tiszta gépen.

> **Új elem: GitHub Actions**
>
> A `.github/workflows` mappa minden `.yml` fájlja egy **workflow**. Megmondja, mikor induljon (`on`), milyen gépen (`runs-on`), és milyen lépésekből álljon (`steps`). A lépés vagy parancs (`run`), vagy más által írt, újrahasznosítható darab (`uses`). A gép minden futásnál új, semmi sem marad rajta az előzőből. Épp ez az értéke: ami nálad csak azért működik, mert fél éve telepítettél valamit, az itt elbukik.

**Működés:**

1. A teszteknek adatbázis kell. LocalDB Linuxon nincs, ezért a cím környezeti változóból is jöhet. A `TestDatabase` állandója helyett:

   ```csharp
   // A build-szerver környezeti változóban adja meg a sajátját.
   public static string Connection { get; } =
       Environment.GetEnvironmentVariable("TEST_DATABASE")
       ?? @"Server=(localdb)\MSSQLLocalDB;Database=WorkshopWebTests;"
       + "Trusted_Connection=True";
   ```

2. `.github/workflows/build.yml`, elsőként a keret:

   ```yaml
   name: Build és teszt

   on:
     push:
       branches: [main]
     pull_request:

   permissions:
     contents: read
   ```

   A `permissions` a legkisebb szükséges jogot adja: a workflow olvashatja a repót, de nem írhatja.
3. A feladat és az adatbázisa. A `services` alatt egy SQL Server indul el konténerben, csak erre a futásra. (A Dockerről a 23. fejezet szól, itt elég annyi, hogy ez egy eldobható gép egyetlen programmal.)

   ```yaml
   jobs:
     build:
       runs-on: ubuntu-latest
       timeout-minutes: 15

       services:
         sqlserver:
           image: mcr.microsoft.com/mssql/server:2022-latest
           env:
             ACCEPT_EULA: "Y"
             MSSQL_SA_PASSWORD: Csak-teszthez-2026
           ports:
             - 1433:1433
           options: >-
             --health-cmd "/opt/mssql-tools18/bin/sqlcmd -C -U sa
             -P Csak-teszthez-2026 -Q 'SELECT 1'"
             --health-interval 10s
             --health-retries 10

       env:
         TEST_DATABASE: >-
           Server=localhost,1433;Database=WorkshopWebTests;User Id=sa;
           Password=Csak-teszthez-2026;TrustServerCertificate=True
   ```

   A `health-cmd` miatt a lépések csak akkor kezdődnek, amikor az adatbázis már válaszol.
4. A lépések:

   ```yaml
       steps:
         - uses: actions/checkout@v7

         - uses: actions/setup-dotnet@v6
           with:
             global-json-file: global.json

         - name: Csomagok
           run: dotnet restore

         - name: Formázás
           run: dotnet format whitespace --verify-no-changes --no-restore

         - name: Fordítás
           run: dotnet build --no-restore --configuration Release

         - name: Tesztek
           run: dotnet test --no-build --configuration Release
   ```

   Az SDK verzióját a `global.json` adja, így egy helyen kell átírni. Ha a formázás megbukik, a gépeden a `dotnet format whitespace` javítja. Az első push előtt mindenképp futtasd le, és külön commitba tedd: a Visual Studio több fájlt BOM-mal ment, a szabályunk szerint viszont az is eltérés (`CHARSET`).
5. A `main` védelme, hogy a szabályt ne lehessen megkerülni. A repóban *Settings → Rulesets → New ruleset → New branch ruleset*, az *Enforcement status* legyen *Active*, a cél a `main`, benne a pull request és a *Require status checks before merging* (az ellenőrzés neve: `build`). Ingyenes fiókkal ez nyilvános repóban érhető el, privátban a Pro vagy a Team csomag kell hozzá. Védelem nélkül is működik a workflow, csak a piros eredményt is be lehet olvasztani.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Push egy ágra, pull request nyitása | a kérés alján `Build és teszt / build`, néhány perc múlva zöld |
| Egy `var` becsempészése | piros, a *Fordítás* lépésnél, `IDE0008` |
| Egy szándékosan rontott szabály (`<` helyett `<=`) | piros, a *Tesztek* lépésnél, a teszt nevével |

> **Figyeld meg: jelszó a fájlban?** Ez a jelszó egy néhány percig élő, kívülről el nem érhető adatbázisé, ezért maradhat. Valódi titok (éles kapcsolati szöveg, API-kulcs) soha nem kerülhet a workflow-ba: annak a repó *Settings → Secrets and variables → Actions* oldalán a helye, és a fájlban csak a neve szerepel: `${{ secrets.DEPLOY_KEY }}`.

> **Jó tudni: másik szolgáltató, ugyanez a gondolat.** Cégeknél gyakran Azure DevOps vagy GitLab fut. A fájl neve és a kulcsszavak mások (`azure-pipelines.yml`, `.gitlab-ci.yml`), a felépítés azonos: esemény, gép, lépések. Aki egyet megértett, a másikat egy délután alatt átírja.

---

## 16.3 Egy változtatás útja

**Cél:** új funkció készül: a munkatárs egy gombbal egy héttel későbbre is felveheti ugyanazt a foglalkozást.

Az út mindig ugyanaz:

| Lépés | Mi történik? |
|---|---|
| Feladat (issue) | egy mondat arról, kinek mi kell és miért, plusz az elfogadás feltételei |
| Ág | a friss `main`-ből, beszédes névvel: `feature/repeat-workshop` |
| Commitok | kis lépések, mindegyik lefordul; az üzenet a **miértet** írja le |
| Pull request | mit csinál, hogyan próbálható ki, mire figyeljen az olvasó |
| Ellenőrzés | a gép fordít és tesztel, egy kolléga elolvassa |
| Beolvasztás | *Squash and merge*: az ág egyetlen commitként kerül a `main`-be, utána törölhető |

A pull request szövege akkor jó, ha az olvasónak nem kell kérdeznie:

```markdown
Foglalkozás ismétlése egy héttel később (#42)

A munkatársak hetente ismétlődő foglalkozásoknál eddig nyolc mezőt
másoltak át kézzel. Az adatlapon most van egy gomb hozzá.

- Múltbeli foglalkozásnál az első jövőbeli alkalmat veszi fel.
- Ha akkorra már van ilyen, nem készül második, üzenetet kap.

Kipróbálás: adatlap munkatársként, „Ismétlés egy hét múlva”.
Kérdés: a jelentkezőket is vigye át? Szerintem ne, külön döntés.
```

> **Elmélet: mekkora legyen?** Kétszáz megváltozott sort figyelmesen végigolvas az ember, kétezret átgörget, és ráírja, hogy „jónak tűnik”. Ha egy feladat nagy, darabold: külön pull request az átnevezés, külön az átszervezés, külön az új működés. Egy átszervezés akkor ellenőrizhető, ha **csak** átszervezés: a viselkedés nem változik, a tesztek változtatás nélkül zöldek.

---

## 16.4 Code review: mit talál a gép, és mit az ember?

Itt a pull request első változata. A nézetbe egy `<a asp-action="Repeat" …>Ismétlés</a>` link került a munkatársaknak szóló blokkba. A szerző kipróbálta, működik. A build zöld, a régi tesztek mind átmennek. **Olvasd el, és írd fel, mit kifogásolnál, mielőtt továbbmész.**

```csharp
// GET: /workshops/repeat/3
[Authorize]
public async Task<IActionResult> Repeat(int id)
{
    Workshop workshop = (await workshopService.FindAsync(id))!;
    WorkshopFormViewModel form = new()
    {
        Title = workshop.Title,
        Description = workshop.Description,
        CategoryId = workshop.CategoryId,
        StartsAt = workshop.StartsAt.AddDays(7),
        DurationHours = workshop.DurationHours,
        Capacity = workshop.Capacity,
        Price = workshop.Price
    };
    Workshop copy = await workshopService.CreateAsync(form);
    TempData["Message"] = "Kész.";
    return RedirectToAction(nameof(Details), new { id = copy.Id });
}
```

Amit egy figyelmes kolléga találna, a súlyosabbal kezdve:

| # | Észrevétel | Mi történik, ha így marad? |
|---|---|---|
| 1 | `[Authorize]`: csak belépés kell, szerepkör nem | bármelyik **látogató** foglalkozást hozhat létre, ha beírja a címet. A link elrejtése nem védelem |
| 2 | `GET` módosít | elég egy frissítés, egy könyvjelző vagy egy idegen oldalon elhelyezett link, és újabb sor születik. A belépési süti a linkre kattintásnál is elmegy, token pedig nincs, ami megvédene |
| 3 | Nincs `CheckAsync` | kétszer kattintva két egyforma foglalkozás; múlt heti foglalkozásból múltbeli másolat |
| 4 | `!` a `null` ellen | nem létező azonosítóra `500` a `404` helyett. A felkiáltójel elhallgattatta a fordítót, a hibát nem oldotta meg |
| 5 | Az `IsForBeginners` kimaradt | a kezdőknek szóló foglalkozás másolata eltűnik a főoldal ajánlójából |
| 6 | A nyolc mező másolása már az `Edit`-ben is ott van | a következő új mezőnél az egyiket elfelejtik. (Ebben a pull requestben ez már meg is történt, lásd 5.) |
| 7 | Nincs teszt | az 1–5. bármelyike visszajöhet |

Ezek mindegyike zöld build mellett igaz. A gép azt ellenőrzi, amit előre megmondtunk neki, a hiányzó gondolatot nem veszi észre.

A javított változat:

1. A másolás egy helyen, a `WorkshopFormViewModel` statikus metódusában. Az `Edit` is ezt használja:

   ```csharp
   // Egy meglévő foglalkozás adataival kitöltött űrlap.
   public static WorkshopFormViewModel From(Workshop workshop)
   ```

2. A szabály a szolgáltatásban, a meglévő ellenőrzésre építve:

   ```csharp
   // Ugyanez hetekkel később, az első jövőbeli alkalommal.
   // null, ha akkor már van ilyen.
   public async Task<Workshop?> RepeatAsync(Workshop workshop)
   {
       WorkshopFormViewModel form = WorkshopFormViewModel.From(workshop);
       do
       {
           form.StartsAt = form.StartsAt!.Value.AddDays(7);
       } while (form.StartsAt < DateTime.Now);

       List<FormError> errors = await CheckAsync(form);
       return errors.Count == 0 ? await CreateAsync(form) : null;
   }
   ```

3. A controllerben `[HttpPost]`, szerepkör és `404`:

   ```csharp
   // POST: /workshops/repeat/3
   [HttpPost]
   [Authorize(Roles = RoleNames.Staff)]
   public async Task<IActionResult> Repeat(int id)
   {
       Workshop? workshop = await workshopService.FindAsync(id);
       if (workshop is null)
       {
           return NotFound();
       }
       Workshop? copy = await workshopService.RepeatAsync(workshop);
       if (copy is null)
       {
           TempData["Error"] = "Egy héttel későbbre már fel van véve.";
           return RedirectToAction(nameof(Details), new { id });
       }
       TempData["Message"] = $"Felvettük ekkorra is: {copy.StartsAt:MMMM d. HH:mm}.";
       return RedirectToAction(nameof(Details), new { id = copy.Id });
   }
   ```

   A nézetben a link helyére űrlap és gomb kerül.
4. Tesztek, `RepeatTests.cs`. Az 1–5. észrevétel mindegyikéhez van, amelyik elbukik, ha a hiba visszakerül:

   ```csharp
   [Theory]
   [InlineData(10, 17)]
   [InlineData(-10, 4)]
   public async Task Repeat_CreatesNextFutureOccasion(int daysFromNow, int expectedDays)

   [Fact]
   public async Task Repeat_Twice_CreatesOnlyOne()

   [Fact]
   public async Task Repeat_UnknownWorkshop_IsNotFound()

   [Fact]
   public async Task Repeat_Visitor_IsDenied()

   [Fact]
   public async Task Repeat_WithGet_IsNotFound()
   ```

   Az első teszt `-10`-es sora a tíz nappal ezelőtti foglalkozás: a következő hét is múlt idő, ezért a két héttel későbbi, vagyis mához négy napra eső alkalom kell. Azt is nézi, hogy a „kezdőknek” jelölés átkerült-e: ehhez a teszt-adatbázis `AddWorkshopAsync` metódusa `IsForBeginners = true` értékkel készít foglalkozást, különben a kimaradt mező nem tűnne fel.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Run All Tests* | 71 zöld teszt |
| Az adatlapon *Ismétlés egy hét múlva* | az új foglalkozás adatlapja, egy héttel későbbi dátummal |
| Vissza az eredetihez, még egyszer | „Egy héttel későbbre már fel van véve.” |
| Kiveszed a `do … while` feltételét (`while (false)`) | egy piros teszt, a `-10`-es sor |

> **Figyeld meg: ami még maradt.** A `CheckAsync` és a mentés között eltelik egy pillanat. Két egyszerre érkező kérés mindkettője üres helyet talál, és mindkettő ment. Kattintással szinte soha nem jön elő, két gépről igen. A biztos védelem itt is az, amit a 13. fejezet a kategóriák nevénél említ: egyedi index az adatbázisban. A foglalkozásokéhoz a 17. fejezet gyakorló feladata tér vissza.

> **Elmélet: hogyan írj észrevételt?** A kódról írj, ne az emberről: „itt a látogató is be tud jutni”, nem pedig „elrontottad a jogosultságot”. Írd le a következményt, mert abból derül ki, mennyire fontos. Jelöld, ha csak ízlés kérdése (szokásos előtagja a `nit:`, apróság), és kérdezz, ha nem értesz valamit: gyakran a kérdésre írt válasznak a kódban a helye. A jó megoldást is írd oda. Szerzőként pedig ne védekezz: minden kérdés azt jelzi, hogy a következő olvasó is meg fog akadni ott.

---

## 16.5 Két ág, két migráció

**Cél:** két fejlesztő egyszerre adott új oszlopot ugyanahhoz a táblához, és az összefésülés után is helyes a migrációk sora.

A `main`-be már bekerült a kolléga `Room` (terem) oszlopa, a te ágadon a `RequiredAge` (korhatár) készült. A `main` beolvasztásakor:

```text
CONFLICT (content): Merge conflict in Migrations/ApplicationDbContextModelSnapshot.cs
```

A `ModelSnapshot` a modell legutóbbi állapotát őrzi, a következő `Add-Migration` ehhez hasonlít. Mindketten átírtátok. Kézzel is össze lehetne fésülni, a te migrációd viszont akkor is úgy készült, mintha a kollégáé nem létezne.

**A biztos út:** a saját migrációdat az összefésülés **előtt** visszaveszed, utána pedig újra elkészíted. Ha az ütközés már ott van, a `git merge --abort` visszavisz az elejére.

1. Ha a migrációd a saját gépeden már lefutott, lépj vissza az előzőre: `Update-Database AddBooking`. Különben az új migráció létező oszlopot próbálna hozzáadni.
2. `Remove-Migration`. A két fájl eltűnik, és a pillanatkép is visszaáll. A modellosztály új tulajdonsága marad. Commit.
3. Összefésülés. A pillanatképet most csak a kolléga írta át, ezért nincs ütközés.
4. `Add-Migration AddWorkshopRequiredAge`, `Update-Database`, commit.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Megnyitod az új migrációt | egyetlen `AddColumn`: `RequiredAge`. A `Room` nincs benne |
| A migrációk sorrendje a mappában | a kollégáé előbb, a tiéd utána |
| Üres adatbázison `Update-Database` | végigfut, mindkét oszlop megvan |

> **Figyeld meg: az ütközés jó jel.** Ha a két tulajdonság neve az ábécében távol esik egymástól, a Git szó nélkül összefésüli a pillanatképet. Minden működni látszik, de a te migrációd nem tud a kollégáéról. Ha pedig csak ekkor törlöd és készíted el újra, **üres** `Up` metódust kapsz, mert az összefésült pillanatképben már a te oszlopod is ott van. Az EF Core 11 ezért a legutóbbi migráció azonosítóját is beleírja a fájlba, hogy ilyenkor mindig legyen ütközés. Addig a szabály: ha a `main`-ből migráció érkezik, és neked is van, a tiédet előtte vedd vissza.

> **Jó tudni:** a `main`-be került, másnál vagy élesben már lefutott migrációt ne töröld és ne írd át. A javítás mindig egy **új** migráció.

---

## Mi a hiba?

**A)** Az összes teszt zöld a fejlesztőnél, a build-szerveren mind elbukik: `LocalDB is not supported on this platform.` Mi hiányzik? És mit látnál, ha ez megvan, de az adatbázis nem indult el?

```yaml
- name: Tesztek
  run: dotnet test --no-build --configuration Release
```

**B)** A workflow minden pull requestnél zöld, pedig a tesztprojekt le sem fordul. Miért?

```yaml
- name: Tesztek
  run: dotnet test
  continue-on-error: true
```

**C)** A pull request 38 fájlt módosít, 2100 sor. A leírása: „kisebb javítások”. Mi a teendőd olvasóként, és mi lett volna a szerzőé?

**D)** Az összefésülés után az `Update-Database` hibája: `Column names in each table must be unique. Column name 'RequiredAge' … is specified more than once.` Melyik lépés maradt ki a 16.5-ből?

**E)** A csapat egy ideje ilyen sorokat ír a kódba. Mi a baj vele, ha a build zöld?

```csharp
#pragma warning disable CS8602
string name = user.FullName.Trim();
```

## Gyakorló feladatok

1. **Pull request sablon.** A `.github/pull_request_template.md` tartalma minden új pull request szövegébe bekerül. Írj egyet négy kérdéssel: mit, miért, hogyan próbálható ki, mi maradt ki.
2. **Szerepcsere.** A 13. fejezet gyakorló feladatainak egyikét oldd meg külön ágon, nyiss pull requestet, majd egy nap múlva olvasd el úgy, mintha másé lenne. Írj legalább három észrevételt.
3. **Lefedettség.** A `dotnet test --collect:"XPlat Code Coverage"` jelentést készít arról, melyik sor futott le. (A tesztprojektbe a `coverlet.collector` csomag kell.) Keress vele egy olyan ágat a `BookingService`-ben, amelyre nincs teszt. Miért rossz célkitűzés a „legyen 100%”?
4. **Naponta egyszer.** Egy új workflow minden reggel fusson (`on: schedule`), és írja ki a sebezhető csomagokat. Hibázzon, ha talál ilyet. Miben jobb ez, mint a fordítás megállítása?
5. **Ismétlés négy hétig.** A gomb mellé kerüljön egy szám: hány héten át ismételjük? Mi legyen, ha a harmadik hét már foglalt: álljon meg, hagyja ki, vagy egyik se készüljön el? Írd le a döntésedet a pull request szövegébe.

> **Interjún.** Szinte biztosan megkérdezik, hogyan dolgoztál csapatban, és pályakezdőtől senki sem vár éles tapasztalatot. Egy saját repó, ahol látszanak az ágak, a leírt pull requestek és a zöld workflow, többet mond bármelyik önéletrajzi sornál. Másik kedvelt feladat: kapsz egy rövid kódot, és el kell mondanod, mit javítanál. A súlyosság szerinti sorrend itt többet ér, mint a mennyiség.

---

# 17 – SQL és EF Core mélyebben

| | |
|---|---|
| **Témakör** | mérés nagy adatmennyiségen; index és végrehajtási terv; kulcs szerinti lapozás; N+1, követés, tömeges módosítás; visszaállítható törlés, szűrő a modellben; módosítási napló; nyers SQL és Dapper; elkülönítési szintek |
| **Előfeltétel** | 12. és 13. fejezet |
| **Emlékeztető** | lekérdezés-tanácsok: 12.1; zárolás és tranzakció: 10.5; egyidejű szerkesztés: 8.4 |
| **Becsült idő** | 1,5 hét (kb. 8 óra) |
| **Mintakód** | [`samples/CH18`](samples/CH18): a 17. és a 18. fejezet közös végállapota; innen indulsz: [`CH16`](samples/CH16) |

Tizennégy foglalkozással minden lekérdezés gyors. A hibák egy része ezért fejlesztés közben láthatatlan, és csak évekkel később, az éles adatokon jelentkezik. Ebben a fejezetben előre megcsináljuk azt az öt évet.

**Olvasnivaló a fejezethez:** [Use The Index, Luke](https://use-the-index-luke.com/) (angolul, ingyenes könyv az indexekről) és az [Efficient Querying](https://learn.microsoft.com/ef/core/performance/efficient-querying) (Microsoft Learn).

---

## 17.1 Kétszázezer sor és egy index

**Cél:** a munkatársak új oldala a legfrissebb jelentkezéseket mutatja, és kétszázezer sornál is azonnal megjelenik.

**Oldalak:** `/admin/bookings`

**Előkészület: a nagy adatbázis.** Külön adatbázis kell, hogy a megszokott mintaadatok megmaradjanak.

1. A Package Manager Console-ban, a saját kapcsolati szövegeddel, csak a név más:

   ```powershell
   Update-Database -Connection "Server=(localdb)\MSSQLLocalDB;Database=WorkshopLarge;Trusted_Connection=True"
   ```

2. A [`data/large-data.sql`](data/large-data.sql) fájlt nyisd meg az SSMS-ben vagy a Visual Studióban (*SQL Server Object Explorer → WorkshopLarge → New Query*), és futtasd. Néhány másodperc alatt 20 000 felhasználót, 5000 foglalkozást és 200 000 jelentkezést készít.

> **Elmélet: mi az index?**
>
> Index nélkül az adatbázis egyetlen dolgot tehet: végigolvassa a táblát. Az index egy külön, rendezett másolat néhány oszlopról, faszerkezetben. Kétszázezer sorban három-négy lépéssel megvan bármelyik érték, és onnan a szomszédai is sorban következnek. Ugyanaz, mint a tárgymutató a könyv végén.
>
> Ára is van: helyet foglal (nálunk egy index 9 MB, maga a tábla 12), és minden beszúrásnál, módosításnál az összes indexet is frissíteni kell. Ezért nem teszünk minden oszlopra.
>
> Az elsődleges kulcshoz és az EF idegen kulcsaihoz már van. Neked arra kell, ami szerint **szűrsz vagy rendezel**, és nem kulcs.

**Működés:**

1. Új mappa: `Queries`. A munkatársi listák és kimutatások csak olvasnak, nem kell hozzájuk se entitás, se repository. Egy osztály, amely közvetlenül a contextből vetít egy kis rekordba:

   ```csharp
   public record BookingRow(int Id, DateTime CreatedAt, int Seats,
       int WorkshopId, string WorkshopTitle, string UserName);
   ```

   ```csharp
   List<BookingRow> rows = await query
       .OrderByDescending(b => b.CreatedAt)
       .ThenByDescending(b => b.Id)
       .Take(PageSize + 1)
       .Select(b => new BookingRow(b.Id, b.CreatedAt, b.Seats,
           b.WorkshopId, b.Workshop.Title, b.User.FullName))
       .ToListAsync();
   ```

   (A `+ 1` oka a 17.2-ben.) Bejegyzés: `AddScoped<BookingQueries>()`. Az Admin `BookingsController` és a nézet a 9.4 mintájára készül.
2. Mérés az SSMS-ben. Az EF naplójából másold ki a lekérdezést, és elé írd:

   ```sql
   SET STATISTICS IO, TIME ON;
   ```

   A *Messages* fülön a **logical reads** az olvasott 8 kB-os lapok száma. Ez a legjobb mérőszám: nem függ attól, mennyire terhelt épp a gép. Az *Include Actual Execution Plan* (Ctrl+M) az utat is megmutatja: **Scan**, ha az egészet végigolvasta, **Seek**, ha célba talált.
3. Az index az `OnModelCreating`-ben:

   ```csharp
   // A legújabb jelentkezések listájához. Az Include oszlopai miatt
   // az index önmagában elég, a táblát nem kell megnyitni.
   modelBuilder.Entity<Booking>()
       .HasIndex(b => b.CreatedAt)
       .IncludeProperties(b => new { b.WorkshopId, b.UserId, b.Seats });
   ```

   `Add-Migration AddBookingDateIndex`, `Update-Database`, a nagy adatbázisra is.

**Ellenőrizd** (a `Bookings` táblából olvasott lapok, nálad kicsit más lehet):

| Lekérdezés | Index nélkül | Indexszel |
|---|---|---|
| A legújabb 50 jelentkezés | 1726 lap | 12 lap |
| Egy hónap jelentkezéseinek száma, dátumhatárokkal | 1645 lap | 27 lap |
| Ugyanaz `b.CreatedAt.Year == 2025 && b.CreatedAt.Month == 6` feltétellel | 1645 lap | **1570 lap** |

> **Figyeld meg: az utolsó sor.** Hiába az index, ha az oszlopot függvénybe csomagolod. Az EF ebből `DATEPART(year, CreatedAt) = 2025` feltételt készít, és az index `CreatedAt` szerint rendezett, nem évszám szerint: minden sorra ki kell számolni. Írd fel inkább a határokat: `b.CreatedAt >= from && b.CreatedAt < to`. Ugyanez a baja a `Contains`-nek is: a `LIKE '%kor%'` nem tudja, hol kezdje, a `StartsWith` (`LIKE 'kor%'`) viszont igen.

> **Jó tudni:** az `IncludeProperties` nélkül is működik az index, csak minden találatnál vissza kell lépni a táblához a hiányzó oszlopokért. Ötven sornál ez nem gond. Ha viszont sok a találat, az adatbázis úgy dönt, hogy inkább végigolvassa az egészet, és az indexed kihasználatlanul marad. A döntés mindig az övé, te csak a lehetőséget adod.

---

## 17.2 Lapozás kulcs szerint

**Cél:** a jelentkezések között tetszőlegesen messzire vissza lehet lapozni, és a háromezredik oldal is olyan gyors, mint az első.

A 6.3 `Skip`–`Take` lapozásánál az adatbázisnak a kihagyott sorokat is meg kell számolnia. Az új lista másképp lapoz: nem azt mondja, hogy „hagyj ki 150 000-et”, hanem azt, hogy „**ettől** a sortól folytasd”.

**Működés:**

1. A lap a sorok mellett azt is tudja, honnan folytatódik a következő:

   ```csharp
   // Next: innen folytatódik a következő lap. null, ha nincs több.
   public record BookingPage(List<BookingRow> Items, BookingRow? Next);
   ```

2. A feltétel. A jelentkezések ideje egyezhet, ezért a sorrendet az azonosító teszi egyértelművé, és a feltételben is szerepelnie kell:

   ```csharp
   if (before is not null && beforeId is not null)
   {
       query = query.Where(b => b.CreatedAt <= before
           && (b.CreatedAt < before || b.Id < beforeId));
   }
   ```

3. Eggyel több sort kérünk, mint amennyi a lapra fér. Ha megérkezik, van következő lap, és nem kellett hozzá `CountAsync`:

   ```csharp
   bool hasNext = rows.Count > PageSize;
   List<BookingRow> items = rows.Take(PageSize).ToList();
   return new BookingPage(items, hasNext ? items[^1] : null);
   ```

4. A nézetben a gomb a két értéket viszi tovább. Az `"O"` formátum a másodperc törtrészét is megőrzi, enélkül sorok maradnának ki:

   ```html
   <a asp-action="Index" asp-route-before="@Model.Next.CreatedAt.ToString("O")"
      asp-route-beforeId="@Model.Next.Id" class="btn btn-outline-primary">Régebbiek</a>
   ```

**Ellenőrizd:**

| A 150 000. sor utáni 50 | Olvasott lapok | Idő az EF-fel együtt |
|---|---|---|
| `Skip(150000).Take(50)` | 1181 | 36 ms |
| Kulcs szerint | 6 | 4 ms |

A teszt 120, **ugyanabban a pillanatban** született jelentkezésen lapoz végig, és azt várja, hogy mindegyik pontosan egyszer jöjjön elő. Ha a feltételből kiveszed az azonosítót, elbukik.

> **Figyeld meg: másra való, mint a 6.3.** Kulcs szerint nem lehet a 17. oldalra ugrani, és nem tudod kiírni, hány oldal van. Cserébe nem csúszik el: ha lapozás közben új jelentkezés érkezik, a `Skip` egy sort kétszer mutat, a kulcs nem. Folyamnak (napló, üzenetek, végtelen görgetés, API) ez való, a foglalkozások néhány oldalas listájának a régi.

> **Elmélet: a négy leggyakoribb lassúság.** Az új szerkezetek nélkül is ezeket keresd először. A számok a nagy adatbázison, bemelegítés után:
>
> | Mi a baj? | Így | Helyette |
> |---|---|---|
> | **N+1**: a listán végigmenve soronként újabb lekérdezés | 59 lekérdezés, 116 ms | egy `Select` a kapcsolt mezőkkel: 1 lekérdezés, 4 ms |
> | A memóriában összesít | minden sor átjön, 326 ms, 66 MB | `GroupBy` az adatbázisban: 58 ms |
> | Feleslegesen követ | 200 000 entitás: 1004 ms, 197 MB | `AsNoTracking()`: 184 ms, 72 MB |
> | Soronként ment | 5000 ár: 598 ms, 121 utasítás | `ExecuteUpdateAsync`: 21 ms, 1 utasítás |
>
> Az `AsNoTracking` csak akkor számít, ha entitást kérsz le. A `Select`-tel készített rekordot az EF eleve nem követi, ezért nálunk alig kell.

---

## 17.3 Törlés, amelyet vissza lehet vonni

**Cél:** a törölt foglalkozás eltűnik mindenhonnan, de a munkatárs egy listából visszaállíthatja.

**Oldalak:** `/admin/workshops/deleted`

> **Új elem: szűrő a modellben (query filter)**
>
> A `HasQueryFilter` feltétele az entitás **minden** lekérdezésébe bekerül, a kapcsolatokon át is. Ahol épp a kiszűrt sorok kellenek, ott az `IgnoreQueryFilters` kapcsolja ki. A .NET 10 óta a szűrőnek neve is lehet, így több is megfér egymás mellett (törölt sorok, másik cég adatai), és név szerint kapcsolható ki.

**Működés:**

1. Jelölés az entitáson, és egy új, `null`-ozható oszlop:

   ```csharp
   // Törléskor a sor megmarad, csak a törlés ideje kerül bele.
   public interface ISoftDelete
   {
       DateTime? DeletedAt { get; set; }
   }
   ```

   ```csharp
   // Minden lekérdezésbe bekerül, amíg valaki név szerint ki nem kapcsolja.
   modelBuilder.Entity<Workshop>()
       .HasQueryFilter(QueryFilters.SoftDelete, w => w.DeletedAt == null);
   ```

   A `QueryFilters` egy statikus osztály egyetlen állandóval: `public const string SoftDelete = "SoftDelete";`.

2. A `Remove` hívása marad, és egy **interceptor** (elfogó) a mentés pillanatában fordítja át. Így az a törlés is jól működik, amelyet valaki csak jövőre ír meg:

   ```csharp
   private static void MarkDeleted(DbContext context)
   {
       foreach (EntityEntry<ISoftDelete> entry
           in context.ChangeTracker.Entries<ISoftDelete>())
       {
           if (entry.State == EntityState.Deleted)
           {
               entry.State = EntityState.Unchanged;
               entry.Entity.DeletedAt = DateTime.Now;
           }
       }
   }
   ```

   Az osztály neve `AuditInterceptor`, a `SaveChangesInterceptor` leszármazottja. Két metódust ír felül: a `SavingChangesAsync`-ot és a `SavingChanges`-t. Mindkettő kell, mert a sima `SaveChanges()` a másodikat hívja, és ha az kimarad, valóban töröl. A bekötése (az `ICurrentUser` a 17.4-ben kap szerepet):

   ```csharp
   builder.Services.AddHttpContextAccessor();
   builder.Services.AddScoped<ICurrentUser, CurrentUser>();
   builder.Services.AddScoped<AuditInterceptor>();
   builder.Services.AddDbContext<ApplicationDbContext>((services, options) => options
       .UseSqlServer(
           builder.Configuration.GetConnectionString("DefaultConnection"))
       .AddInterceptors(services.GetRequiredService<AuditInterceptor>())
   ```

3. A visszaállításhoz a repository kikapcsolja a szűrőt:

   ```csharp
   private IQueryable<Workshop> Deleted => Context.Workshops
       .IgnoreQueryFilters([QueryFilters.SoftDelete])
       .Where(w => w.DeletedAt != null);
   ```

   A `WorkshopService.RestoreAsync` a `DeletedAt`-et `null`-ra állítja. Előtte megnézi, nem vettek-e fel közben egy ugyanilyet: a törölt sor a 8.1 ismétlődés-ellenőrzésében nem látszott.

4. A `DeleteAsync` tranzakciót és zárolást kap:

   ```csharp
   bool deleted = await unitOfWork.InTransactionAsync(async () =>
   {
       // A jelentkezés is ezt a sort zárolja: egyszerre csak az egyik fut.
       await workshops.LockAsync(workshop.Id);
       if (await bookings.AnyAsync(b => b.WorkshopId == workshop.Id))
       {
           return false;
       }
       workshops.Remove(workshop);
       await unitOfWork.SaveAsync();
       return true;
   });
   ```

   A `LockAsync` a 10.5 `UPDLOCK`-os lekérdezése, az `InTransactionAsync` pedig az `UnitOfWork` új metódusa: megnyitja a tranzakciót, lefuttatja a kapott műveletet, és véglegesít.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Foglalkozás törlése, majd a régi címe | „Nincs ilyen oldal” (`404`) |
| *Karbantartás → Foglalkozások → Töröltek → Visszaállítás* | újra a listán van |
| Az adatbázisban a törlés után | a sor megvan, a `DeletedAt` kitöltve |

> **Figyeld meg: az adatbázis már nem véd.** Régen, ha két lépés között (van-e jelentkező? törlés) valaki jelentkezett, az idegen kulcs megállította a törlést. A megjelölés viszont `UPDATE`, abba a `Restrict` nem szól bele: a foglalkozás eltűnik, a jelentkezés pedig ott marad, és a vendég a saját listáján sem látja. Ezért kellett a 4. lépés zárolása. Ha egy védelmet kikapcsolsz az adatbázisban, a kódnak kell átvennie.

> **Figyeld meg: a kiszűrt sor nem tűnt el.** Törölj egy foglalkozást, amely egyedül van a kategóriájában, majd töröld a kategóriát is. Az első változatunk `500`-as hibát adott: a `CategoryService` nem látott foglalkozást, az adatbázis idegen kulcsa viszont igen. Ezért kapott a `GetWhereAsync` egy `includeDeleted` paramétert. Ha bevezeted a törlés jelölését, minden helyet át kell nézni, ahol idegen kulcs, egyediség vagy darabszám van.

> **Jó tudni:** induláskor az EF figyelmeztet, hogy a szűrt `Workshop` egy kötelező kapcsolat vége. Ha egy jelentkezés foglalkozása kiszűrődik, a jelentkezés is eltűnik a kapcsolt lekérdezésből. Nálunk a 4. lépés óta ez nem fordulhat elő: törölt foglalkozásnak nincs jelentkezője.

> **Jó tudni: a személyes adat más.** Akinek az adatait kérésére törölni kell (GDPR), annál a megjelölés nem elég. Ott valódi törlés vagy a név és az e-mail-cím felülírása kell.

---

## 17.4 Ki írta át az árat?

**Cél:** a foglalkozás adatlapján a munkatárs látja, ki, mikor és mit módosított rajta.

A 15.4 szűrője azt jegyzi fel, hogy volt módosítás. Azt, hogy **mi** változott, csak az EF tudja: a követett entitásnál megvan a régi és az új érték is. Ugyanaz az interceptor ezt is feljegyzi, egy új táblába.

**Működés:**

1. Az `AuditEntry` egy tulajdonság egy átírása: entitás neve, azonosítója, tulajdonság, régi érték, új érték, felhasználó, idő. Az `IAudited` jelölést a `Workshop` és a `Category` kapja meg.
2. Az interceptor második fele:

   ```csharp
   foreach (PropertyEntry property in entry.Properties)
   {
       if (!property.IsModified)
       {
           continue;
       }
       log.Add(new AuditEntry
       {
           EntityName = entry.Metadata.ClrType.Name,
           EntityId = entry.Entity.Id,
           PropertyName = property.Metadata.Name,
           OldValue = property.OriginalValue?.ToString(),
           NewValue = property.CurrentValue?.ToString(),
           UserId = currentUser.Id,
           ChangedAt = DateTime.Now
       });
   }
   ```

   A sorok ugyanabban a `SaveChanges`-ben, tehát ugyanabban a tranzakcióban mentődnek. Nincs módosítás napló nélkül, és nincs napló meghiúsult módosításról.
3. A felhasználót az `ICurrentUser` adja, amely az `IHttpContextAccessor`-ból olvassa ki. Az adatréteg így nem tud a webről, és egy háttérmunka (20. fejezet) mást adhat a helyére.
4. A megjelenítés egy külső illesztés: a napló akkor is kell, ha a felhasználó már nincs meg. A .NET 10-ben erre saját LINQ-művelet van:

   ```csharp
   .LeftJoin(context.Users, a => a.UserId, u => u.Id,
       (a, u) => new HistoryRow(a.ChangedAt, u!.FullName ?? "ismeretlen",
           a.PropertyName, a.OldValue, a.NewValue))
   ```

   `Add-Migration AddWorkshopHistory`, `Update-Database`.

**Képernyőkép:**

<!-- kép: web_history -->
<p class="figure"><img class="shot" src="img/web_history.png" alt="Egy foglalkozás adatlapja munkatársként, alul az előzményekkel: Price, 9500 → 9900" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az ár átírása 9500-ról 9900-ra | `Price, 9500 → 9900`, a neveddel |
| Mentés változtatás nélkül | nincs új sor |
| Törlés, visszaállítás | két `DeletedAt` sor |
| *Run All Tests* | 79 zöld teszt |

> **Figyeld meg: ami megkerüli.** Az `ExecuteUpdateAsync` és az `ExecuteDeleteAsync` közvetlenül az adatbázisnak szól, a `ChangeTracker` nem tud róla. Nincs napló, nincs `DeletedAt`, és az `ExecuteDeleteAsync` **valóban töröl**. A 17.2 táblázatának huszonötször gyorsabb átárazása tehát nyom nélkül történik. Mindkettő jó eszköz, csak tudni kell, melyiknek mi az ára.

---

## 17.5 Amikor az SQL a rövidebb

**Cél:** havi bevétel-kimutatás: az év elejétől számított összeg és az előző hónaphoz mért változás.

**Oldalak:** `/admin/bookings/income?year=2025`

A havi összeg LINQ-kel is megy. A „futó összeg” és az „előző sor” viszont az SQL ablakfüggvényeinek való, LINQ-megfelelőjük nincs.

**Működés:**

1. Az eredmény egy rekord, az oszlopnevek egyeznek a tulajdonságokkal. Entitásnak nem kell lennie:

   ```csharp
   // Total: az év elejétől. Change: az előző hónaphoz képest.
   public record MonthlyIncome(int Month, int Bookings, int Seats,
       int Income, int Total, int? Change);
   ```

2. A lekérdezés:

   ```csharp
   return await context.Database.SqlQuery<MonthlyIncome>($"""
       WITH Months AS (
           SELECT MONTH(w.StartsAt) AS Month,
               COUNT(*) AS Bookings,
               SUM(b.Seats) AS Seats,
               SUM(b.Seats * w.Price) AS Income
           FROM Bookings AS b
           JOIN Workshops AS w ON w.Id = b.WorkshopId
           WHERE w.StartsAt >= {from} AND w.StartsAt < {to}
           GROUP BY MONTH(w.StartsAt)
       )
       SELECT Month, Bookings, Seats, Income,
           SUM(Income) OVER (ORDER BY Month) AS Total,
           Income - LAG(Income) OVER (ORDER BY Month) AS Change
       FROM Months
       ORDER BY Month
       """).ToListAsync();
   ```

   A `{from}` nem szövegként kerül bele, hanem paraméter lesz belőle, ahogy a 10.5-ben.

**Képernyőkép:**

<!-- kép: web_income -->
<p class="figure"><img class="shot" src="img/web_income.png" alt="Havi bevétel-kimutatás 2025-ről: jelentkezések, fő, bevétel, összesen az év elejétől, változás" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A kimutatás a nagy adatbázison | tizenkét sor, az első hónap változása üres |
| A `SqlQuery` után `.Where(m => m.Income > 0)` | `InvalidOperationException: … non-composable SQL …`: a `WITH`-tel kezdődő lekérdezést nem lehet továbbépíteni. A szűrés az SQL-be való |

> **Figyeld meg: `FromSql` és `FromSqlRaw`.** Írd be a keresőbe ezt: `' OR 1=1 --`, és nézd meg a két változatot.
>
> ```csharp
> context.Workshops.FromSqlRaw("SELECT * FROM Workshops WHERE Title = '" + term + "'")
> context.Workshops.FromSql($"SELECT * FROM Workshops WHERE Title = {term}")
> ```
>
> Az első a teljes táblát visszaadja (SQL-befecskendezés), a második nulla sort. Az elsőre már a fordító is figyelmeztet (`EF1003`), és a 16.1 óta ez hiba. A `Raw` változat kizárólag akkor kell, ha a tábla vagy az oszlop neve változik, és azt soha nem a felhasználó írja be.

> **Jó tudni: Dapper.** Sok cégnél az EF mellett vagy helyett ezt a kis könyvtárat használják. Te írod az SQL-t, a Dapper paraméterez, és objektumot készít az eredményből:
>
> ```csharp
> DbConnection connection = context.Database.GetDbConnection();
> IEnumerable<MonthlyIncome> income =
>     await connection.QueryAsync<MonthlyIncome>(sql, new { from, to });
> ```
>
> Követés, migráció és LINQ nincs benne, cserébe nincs mögötte semmi rejtett. Bevált munkamegosztás: írásra és egyszerű olvasásra EF, a nehéz kimutatásokra SQL. Az EF `SqlQuery`-je ugyanezt tudja, ezért nálunk nem kellett új csomag.

> **Elmélet: elkülönítési szintek.** Ha két tranzakció egyszerre fut, mennyit lát az egyik a másikból?
>
> | Szint | Amit még megenged |
> |---|---|
> | `READ UNCOMMITTED` | a be sem fejezett módosítás is látszik (*dirty read*) |
> | `READ COMMITTED` (alapértelmezés) | két olvasás között megváltozhat a sor |
> | `REPEATABLE READ` | az olvasott sor nem változik, de új sor megjelenhet |
> | `SERIALIZABLE` | semmit: mintha egymás után futnának |
> | `SNAPSHOT` | mindenki a saját kezdő pillanatképét látja, íráskor derül ki az ütközés |
>
> A szigorúbb szint több várakozást és holtpontot (*deadlock*) hoz. A 10.5-ben ezért nem az egész tranzakciót szigorítottuk, hanem egyetlen sort zároltunk (`UPDLOCK`). Holtpont akkor alakul ki, ha ketten fordított sorrendben zárolnak: a megelőzése az, hogy mindenhol ugyanabban a sorrendben nyúlsz a táblákhoz.

---

## Mi a hiba?

**A)** A lista ötven sort mutat, és ötvenegy lekérdezés fut le hozzá. Melyik sor a hibás, és mi a javítás?

```csharp
List<Booking> bookings = await context.Bookings.Take(50).ToListAsync();
foreach (Booking booking in bookings)
{
    AppUser? user = await context.Users.FindAsync(booking.UserId);
    names.Add(user!.FullName);
}
```

**B)** Van index a `StartsAt` oszlopon, ez a lekérdezés mégis az egész táblát olvassa. Írd át.

```csharp
context.Workshops.Where(w => w.StartsAt.AddHours(2) > DateTime.Now)
```

**C)** Az egy hónapnál régebben törölt foglalkozásokat egy éjszakai feladat takarítja. Reggelre azok a régi foglalkozások is eltűntek, amelyeket senki sem törölt. Két hiba is van benne, melyik kettő?

```csharp
await context.Workshops.IgnoreQueryFilters()
    .Where(w => w.StartsAt < DateTime.Now.AddMonths(-1))
    .ExecuteDeleteAsync();
```

**D)** A kulcs szerinti lapozásnál időnként kimarad egy-egy jelentkezés. Miért?

```csharp
query.Where(b => b.CreatedAt < before).OrderByDescending(b => b.CreatedAt)
```

**E)** A 21. fejezetben bekapcsoljuk az `EnableRetryOnFailure` beállítást, és a jelentkezés azonnal `InvalidOperationException`-nel leáll: *does not support user-initiated transactions*. Miért nem tudja a keretrendszer magától megismételni a 10.5 tranzakcióját?

## Gyakorló feladatok

1. **Mérd meg a főoldalt.** A nagy adatbázison nyisd meg a `/workshops` oldalt keresőszóval, és nézd meg a lekérdezés olvasott lapjait. Milyen index segít a szűrés nélküli listának, és miért nem segít a keresőszónak?
2. **Magyar előzmények.** A `Price` és a `DeletedAt` helyett „Ár” és „Törlés” jelenjen meg. Hol legyen a szótár: az interceptorban, a lekérdezésben vagy a nézetben? Indokold.
3. **Törölt kategória.** A `Category` is legyen visszaállítható. Mi történjen azzal, ha közben ugyanolyan nevű új készült? Írj rá tesztet.
4. **Legjobb vendégek.** Kimutatás az év tíz legtöbbet költő vendégéről, a helyezéssel (`RANK() OVER …`). Egyenlőségnél mindketten ugyanazt a helyezést kapják. Készítsd el `SqlQuery`-vel, és próbáld meg LINQ-kel is.
5. **Két egyforma egyszerre.** A 16.4-ben maradt egy rés: két egyidejű kérés két egyforma foglalkozást hoz létre. Zárd be egyedi indexszel a címre és a kezdésre. Miért kell hozzá a `.HasFilter("[DeletedAt] IS NULL")`, és hol fogod elkapni a mentés hibáját?
6. **Napló takarítása.** Az `AuditEntries` örökké nő. Írj metódust, amely a két évnél régebbi sorokat törli. Melyik törlést használod, és miért nem baj itt, hogy megkerüli az interceptort?

> **Interjún.** Az adatbázis a backend-interjúk fele. Biztosan jön az index (mikor segít, mikor nem, mi az ára), az N+1, a tranzakció és a holtpont, gyakran egy kézzel írt `JOIN` vagy `GROUP BY` is. Ha azt kérdezik, mit tennél egy lassú oldallal, ne javítással kezdd, hanem méréssel: napló, a lekérdezés, a terv, és csak utána az index.

---

# 18 – Fájlok: feltöltés, tárolás, export

| | |
|---|---|
| **Témakör** | fájl feltöltése űrlappal (`IFormFile`), ellenőrzés tartalom szerint, kép átméretezése; tárolás a `wwwroot`-on kívül, saját névvel; kiszolgálás gyorsítótárral; CSV-export folyamként; Excel és magyar beállítások |
| **Előfeltétel** | 15. és 17. fejezet |
| **Emlékeztető** | űrlap és validáció: 4–5. fejezet; statikus fájlok: 1.5 |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH18`](samples/CH18): a 17. és a 18. fejezet közös végállapota |

A Korong foglalkozásaihoz képek kellenek, a könyvelő pedig Excelben kéri a jelentkezéseket. Mindkettő egyszerűnek látszik: két sor kód, és működik. A fejezet nagyobb része arról szól, mi történik a két sor után.

**Olvasnivaló a fejezethez:** [Upload files in ASP.NET Core](https://learn.microsoft.com/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0) (Microsoft Learn) és [OWASP File Upload Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html) (angolul).

> **Elmélet: a feltöltött fájl idegen kód**
>
> A felhasználó által küldött fájlról három dolgot állít a böngésző: a nevét, a típusát (`Content-Type`) és a tartalmát. Az első kettőt a küldő írja be, tetszés szerint. A `kep.jpg` lehet program, HTML-oldal vagy egy ötezer oldalas dokumentum is.
>
> | Veszély | Mi történne? | Védekezés |
> |---|---|---|
> | A fájlnév útvonal (`..\..\web.config`) | felülír egy rendszerfájlt | saját név, a kapott nevet nem használjuk |
> | HTML vagy SVG képként | a te oldalad nevében futtat szkriptet | tartalom szerinti ellenőrzés, újrarajzolás |
> | Óriási fájl, vagy kicsi, de óriásira kibomló | elfogy a lemez vagy a memória | méretkorlát bájtban **és** képpontban |
> | Helyadat a fotóban (EXIF GPS) | kiderül, hol lakik a feltöltő | a metaadat eldobása |

---

## 18.1 Kép feltöltése

**Cél:** a munkatárs képet tölthet fel egy foglalkozáshoz. Ami nem kép, azt érthető üzenettel utasítjuk vissza.

**Oldalak:** `/admin/images/edit/3`

**Új elem:** `IFormFile`, `multipart/form-data`, a SkiaSharp képkezelő csomag.

**Működés:**

1. A `Workshop` új oszlopa csak a **nevet** tárolja, a képet nem:

   ```csharp
   // A tárolt fájl neve. null, ha nincs kép.
   [MaxLength(50)]
   public string? ImageName { get; set; }
   ```

   `Add-Migration AddWorkshopImage`, `Update-Database`.
2. Az űrlapon az `enctype` a lényeg. Nélküle a böngésző csak a fájl nevét küldi el, és a paraméter `null` lesz:

   ```html
   <form asp-action="Edit" asp-route-id="@Model.Id" method="post" enctype="multipart/form-data">
       <input type="file" id="file" name="file" class="form-control"
              accept="image/jpeg,image/png,image/webp" />
   ```

   Az `accept` csak a fájlválasztó ablakot szűri. Kényelem, nem védelem.
3. A fogadó action az Admin területen, új `ImagesController`-ben:

   ```csharp
   private const long MaxBytes = 10 * 1024 * 1024;

   // POST: /admin/images/edit/3
   [HttpPost]
   [RequestSizeLimit(MaxBytes + 1024 * 1024)]
   public async Task<IActionResult> Edit(int id, IFormFile? file)
   ```

   A sorrend benne: van-e ilyen foglalkozás, van-e fájl, belefér-e a 10 MB-ba, végül kép-e. Mindegyik hiba a `ModelState`-be kerül, a már ismert módon. A két korlát nem ugyanazt teszi: a `file.Length` vizsgálata érthető üzenetet ad, a `RequestSizeLimit` pedig a nagyon nagy kérést még a beolvasása előtt elvágja.
4. NuGet: `SkiaSharp` és `SkiaSharp.NativeAssets.Linux.NoDependencies`. A második a Linuxon futó build-szervernek (16.2) és a konténernek (23. fejezet) kell. A képet a `Files/ImageProcessor.cs` **újrarajzolja**:

   ```csharp
   // null, ha nem kép, sérült, vagy kibontva túl nagy lenne.
   public static byte[]? Normalize(Stream stream)
   {
       using SKCodec? codec = SKCodec.Create(stream);
       if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
       {
           return null;
       }
       using SKBitmap source = new(codec.Info);
       if (codec.GetPixels(source.Info, source.GetPixels()) != SKCodecResult.Success)
       {
           return null;
       }
       using SKBitmap result = Draw(source, GetRotation(codec.EncodedOrigin));
       using SKData data = result.Encode(SKEncodedImageFormat.Webp, 80);
       return data.ToArray();
   }
   ```

   Az `SKCodec.Create` a fájl elejéből felismeri a formátumot, és megmondja a méretet, **mielőtt** kibontaná. A rövidebb `SKBitmap.Decode` is működne, de az a félbeszakadt fájlt is elfogadja, a hiányzó részt pedig feketén hagyja. A `Draw` legfeljebb 1200 képpontosra kicsinyít, és elfordít. A magasságot is korlátozni kell: a WebP legfeljebb 16 383 képpont magas lehet, egy hosszú képernyőkép enélkül `500`-as hibát okozna. A végeredmény mindig a mi WebP-fájlunk: ami az eredetiben nem képpont volt, az elvész.

**Képernyőkép:**

<!-- kép: web_image -->
<p class="figure"><img class="shot" src="img/web_image.png" alt="Egy foglalkozás adatlapja a feltöltött képpel és az „A képet elmentettük” üzenettel" width="560"></p>

**Ellenőrizd:**

| Mit töltesz fel? | Mi az elvárt eredmény? |
|---|---|
| Egy 3000 képpont széles fotót | a foglalkozás adatlapján megjelenik, a mentett fájl 1200 széles WebP |
| Semmit | „Válassz egy képet.” |
| Egy `.html` fájlt, `.jpg`-re átnevezve | „Ez nem kép, vagy sérült. …” |
| 10 és 11 MB közötti fájlt | „A kép legfeljebb 10 MB lehet.” |
| 15 MB-osat | a `400`-as hibaoldal: a kérés az actionig el sem jutott |

> **Figyeld meg: a bomba.** Egy egyszínű, 20 000 × 20 000 képpontos PNG 1,1 MB. Kibontva 1,6 GB lenne, mert minden képpont négy bájt. A fájlméret-ellenőrzés átengedi, a képpontok száma nem. Ugyanez a baj bármilyen tömörített fájllal: zip, docx, xlsx.

> **Jó tudni: a fekvő telefonkép.** A telefon érzékelője mindig ugyanúgy rögzít, és csak az EXIF-be írja be, hogyan tartottad. A böngésző ezt figyelembe veszi, egy új kép készítésekor viszont a jegyzet elveszik, és a fotó az oldalára dől. Ezért olvassuk ki az `EncodedOrigin`-t, és forgatunk. A teszt egy kézzel összerakott EXIF-fejléccel ezt is ellenőrzi.

> **Jó tudni: a csomag licence is döntés.** A SkiaSharp MIT licencű, bárhol használható. A másik népszerű képkezelő, az ImageSharp saját licencet használ, amely bizonyos bevétel fölött fizetős. Munkahelyen csomag felvétele előtt mindig nézd meg a NuGet-oldalán a *License* sort: ez a kérdés egy átadásnál biztosan előkerül.

---

## 18.2 Hová kerüljön?

**Cél:** a képek túlélik az új verzió telepítését, és a látogató böngészője csak egyszer tölti le őket.

> **Elmélet: adatbázis, mappa vagy felhő?**
>
> | Hely | Mellette | Ellene |
> |---|---|---|
> | Adatbázis (`varbinary(max)`) | egy mentés, egy tranzakció | drága tárhely, lassú biztonsági mentés, minden kép átmegy az adatbázison |
> | Mappa a szerveren | egyszerű, gyors | külön kell menteni; két szervernél a másik nem látja |
> | Objektumtár (Azure Blob Storage, Amazon S3) | gyakorlatilag végtelen, minden szerver látja, a böngésző közvetlenül is letöltheti | külső szolgáltatás, hálózat, díj |
>
> Az adatbázisba kis méretű, ritkán olvasott, a sorral együtt élő fájl való (például egy aláírás). Képnek és dokumentumnak nem ott a helye.

**Működés:**

1. Mivel a hely később változhat, interfész kerül elé. Három művelet elég:

   ```csharp
   // Hol vannak a fájlok, az a hívóra nem tartozik: mappa vagy felhő.
   public interface IFileStorage
   {
       // A visszakapott név kerül az adatbázisba.
       Task<string> SaveAsync(byte[] content, string extension);

       // null, ha nincs ilyen fájl.
       Stream? OpenRead(string name);

       void Delete(string name);
   }
   ```

2. A mappás változat. A nevet mi adjuk, és olvasáskor a `Path.GetFileName` minden útvonalat levág:

   ```csharp
   public async Task<string> SaveAsync(byte[] content, string extension)
   {
       // Saját név: a feltöltő fájlneve soha nem kerül a lemezre.
       string name = $"{Guid.NewGuid():N}{extension}";
       await File.WriteAllBytesAsync(Path.Combine(folder, name), content);
       return name;
   }
   ```

   A mappa neve beállítás (`Site:UploadFolder`), alapértéke `App_Data/uploads`. Szándékosan **nem** a `wwwroot`: onnan a webszerver bármit kiadna, ellenőrzés nélkül. Élesben az alkalmazás mappáján kívülre kerüljön, mert egy új verzió telepítése azt lecseréli. A `.gitignore`-ba is vedd fel.
3. A csere sorrendje a `WorkshopImageService`-ben:

   ```csharp
   // A sorrend számít: bárhol áll meg, a látogató ép képet lát.
   string? oldName = workshop.ImageName;
   workshop.ImageName = await storage.SaveAsync(image, ImageProcessor.Extension);
   await unitOfWork.SaveAsync();
   if (oldName is not null)
   {
       storage.Delete(oldName);
   }
   ```

   Új fájl, adatbázis, régi fájl törlése. Ha a mentés meghiúsul, legrosszabb esetben egy gazdátlan fájl marad a mappában. Fordított sorrendben egy olyan foglalkozás maradna, amelynek a képe már nincs meg.
4. A kiszolgálás a nyilvános `ImagesController` dolga:

   ```csharp
   // GET: /images/3f2c….webp
   [Route("images/{name:regex(^[[0-9a-f]]{{32}}\\.webp$)}")]
   public IActionResult Show(string name)
   {
       Stream? stream = storage.OpenRead(name);
       if (stream is null)
       {
           return NotFound();
       }
       // Új képnek új a neve, ezért egy évig el lehet tenni.
       Response.Headers.CacheControl = "public,max-age=31536000,immutable";
       return File(stream, "image/webp");
   }
   ```

   A megkötés csak a mi nevünk alakját engedi át. (Attribútumban a szögletes és a kapcsos zárójelet duplázni kell.) A `File(…)` a folyamot is lezárja, amikor végzett. A kényelmes `[ResponseCache]` attribútum itt hiba lenne: a `404`-re is rákerül, és a böngésző egy évig arra emlékezne, hogy nincs ilyen kép.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/images/..%2f..%2fappsettings.json` | `404` |
| F12, *Network*: a kép válaszfejléce | `Cache-Control: public,max-age=31536000,immutable` |
| Új kép feltöltése | új cím, a mappában egyetlen fájl |
| Kép törlése, majd a régi címe új lapon | nálad még megjelenik (a böngésző tárából), másik böngészőben `404` |

> **Elmélet: gyorsítótár a böngészőben.** Két stratégia van. Ha a cím tartalmaz valamit, ami a tartalommal együtt változik (nálunk a fájlnév, a css-nél az `asp-append-version`), a válasz bármeddig eltehető. Ha a cím állandó, rövid idő kell, vagy ellenőrzés: a böngésző elküldi a nála lévő változat jelét (`If-None-Match`), és a szerver `304 Not Modified`-dal, tartalom nélkül válaszol. Ami egyszer egy évre kikerült, azt visszavonni nem lehet, legfeljebb új címet adni neki.

---

## 18.3 Letöltés Excelhez

**Cél:** egy év összes jelentkezése letölthető, és a magyar Excel dupla kattintásra helyesen nyitja meg.

**Oldalak:** `/admin/bookings/export?year=2025`

**Új elem:** `IAsyncEnumerable<T>`: a sorok egyenként érkeznek, nem egyetlen kész listában.

**Működés:**

1. A lekérdezés vége nem `ToListAsync`:

   ```csharp
   // Nem lista: a sorok egyenként jönnek, ahogy a hívó kéri őket.
   public IAsyncEnumerable<BookingRow> StreamYear(int year)
   ```

   ```csharp
           .AsAsyncEnumerable();
   ```

2. Az action közvetlenül a válaszba ír, sorról sorra:

   ```csharp
   // Az elején álló jelből (BOM) tudja az Excel, hogy UTF-8.
   await using StreamWriter writer = new(Response.Body,
       new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
   await writer.WriteLineAsync(Csv.CreateLine("Mikor", "Ki", "Mire", "Fő"));
   await foreach (BookingRow row in bookingQueries.StreamYear(year)
       .WithCancellation(cancellationToken))
   ```

   A `Content-Disposition: attachment; filename="…"` fejléctől letöltés lesz belőle, nem megnyitott oldal.
3. A sor elkészítése külön osztály, mert saját szabályai vannak:

   ```csharp
   private static string Escape(string value)
   {
       // A táblázatkezelő képletnek venné, és le is futtatná.
       if (value.Length > 0 && "=+-@\t\r".Contains(value[0]))
       {
           value = $"'{value}";
       }
       bool needsQuotes = value.Contains(Separator) || value.Contains('"')
           || value.Contains('\n');
       return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Letöltés, megnyitás Excelben | négy oszlop, helyes ékezetek |
| Regisztrálsz `=1+1` névvel, jelentkezel, majd letöltés | a cellában `'=1+1` szöveg, nem 2 |
| *Run All Tests* | 100 zöld teszt |

> **Figyeld meg: folyam és lista.** Ugyanaz a 200 000 sor kétféleképpen:
>
> | | Az első sorig | Végig | Közben a memóriában tart |
> |---|---|---|---|
> | `ToListAsync` | 1066 ms | 1,2 s | 32 MB |
> | `AsAsyncEnumerable` | 215 ms | 1,1 s | 0,1 MB |
>
> Gyorsabb nem lett, de a letöltés azonnal elindul, és tíz egyidejű letöltés sem foglal 320 MB-ot. Az ára: amíg az utolsó sor ki nem ment, az adatbázis-kapcsolat foglalt. Lassú hálózaton lévő letöltőnél ez percekig tarthat.

> **Figyeld meg: a hiba, amely nem lehet `500`.** Ha a tízezredik sornál elszakad az adatbázis, a `200`-as állapot és a fájl eleje már elment. A szerver ilyenkor egyszerűen megszakítja a kapcsolatot, és a böngésző jobb esetben sikertelen letöltést jelez. Hibaoldal nincs, és egy másik program könnyen késznek veszi a csonka fájlt. Ahol a teljesség számít, a végére kerüljön egy ellenőrizhető sor (például „Összesen: 36 500”), vagy a fájl készüljön el előbb a háttérben (20. fejezet).

> **Jó tudni: miért pontosvessző?** A CSV-ben a vessző a szabvány, a magyar Excel viszont pontosvesszőt vár, mert nálunk a vessző tizedesjel. A fájlt ezért annak készítsd, aki olvassa: embernek és Excelnek pontosvesszővel, másik programnak vesszővel és pontos tizedesjellel. Ha formázás, több munkalap vagy képlet is kell, valódi `.xlsx` készüljön, például a ClosedXML csomaggal.

---

## Mi a hiba?

**A)** A `file` mindig `null`, hiába választ ki a felhasználó képet.

```html
<form asp-action="Edit" method="post">
    <input type="file" name="file" />
    <button type="submit">Feltöltés</button>
</form>
```

**B)** Melyik két sor engedi be a támadót, és mit tud tenni?

```csharp
string path = Path.Combine(environment.WebRootPath, "uploads", file.FileName);
if (file.ContentType.StartsWith("image/"))
{
    await using FileStream target = File.Create(path);
    await file.CopyToAsync(target);
}
```

**C)** A kép cseréje után a látogatók fele még napokig a régit látja. Miért, és melyik megoldás a jobb: rövidebb idő vagy más cím?

```csharp
[Route("workshops/{id:int}/image")]
[ResponseCache(Duration = 7 * 24 * 60 * 60)]
```

**D)** Az export `ObjectDisposedException`-nel áll le az első sornál. Mi történt a contexttel?

```csharp
public IAsyncEnumerable<BookingRow> StreamYear(int year)
{
    using ApplicationDbContext context = factory.CreateDbContext();
    return context.Bookings.Select(b => new BookingRow(…)).AsAsyncEnumerable();
}
```

**E)** Egy új verzió telepítése után minden kép eltűnt. Hol voltak?

## Gyakorló feladatok

1. **Előnézet.** A fájl kiválasztásakor TypeScripttel mutasd meg a képet (`URL.createObjectURL`), és 10 MB fölött már a böngésző szóljon. A szerveroldali ellenőrzés miért marad?
2. **Bélyegkép.** A lista kártyáin 1200 képpontos kép töltődik le 300 képpontos helyre. Mentsen a szolgáltatás egy kisebb változatot is, és a nézet az `srcset` attribútummal kínálja fel mindkettőt.
3. **Gazdátlan fájlok.** Írj metódust, amely összeveti a mappát az adatbázissal, és kilistázza, amelyikre senki sem hivatkozik. A visszaállítható törlés (17.3) miatt mire kell figyelned?
4. **Import.** A munkatárs CSV-ből is felvehessen foglalkozásokat. Minden sort ellenőrizz a meglévő szabályokkal, és ha bármelyik hibás, egy se kerüljön be. A hibákat sorszámmal írd ki. (Egy árlistával, előnézettel a 30.3 is megoldja.)
5. **Ismétlés képpel.** A 16.4 gombjával készült másolatnak nincs képe. Miért rossz megoldás az `ImageName` egyszerű átmásolása? (Mi történik, ha az egyiken kicserélik a képet?) Készítsd el jól.
6. **Másik tár.** Készíts egy `MemoryFileStorage` osztályt a tesztekhez, és cseréld le vele a mappás változatot a `WorkshopWebFactory`-ban. Mit nyer vele a teszt, és mit nem fog ellenőrizni?

> **Interjún.** A fájlfeltöltés jó kérdés, mert egyszerre szól biztonságról, teljesítményről és tervezésről. A jó válasz a gyanúval kezdődik (név, típus, méret, tartalom), utána jön a hely (miért nem a `wwwroot`, miért nem az adatbázis), végül a két szerver esete: ott derül ki, miért használnak a cégek objektumtárat.

---

# 19 – Biztonság: ki mit tehet, és mi tartja távol a támadót

| | |
|---|---|
| **Témakör** | jogosultság az adat alapján (`IAuthorizationService`), IDOR; kizárás és sebességkorlát; kétlépcsős belépés (TOTP); külső belépés (OAuth 2.0, OpenID Connect); biztonsági fejlécek és CSP; OWASP Top 10 |
| **Előfeltétel** | 9., 14. és 15. fejezet |
| **Emlékeztető** | szerepkörök: 9.3; antiforgery: 4. fejezet; saját middleware: 15.1 |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH20`](samples/CH20): a 19. és a 20. fejezet közös végállapota; innen indulsz: [`CH18`](samples/CH18) |

A Korongban eddig két szint volt: aki belépett, és aki munkatárs. A valóságban az oktató a **saját** foglalkozását átírhatná, a másét nem, és ezt egyik szerepkör sem fejezi ki. A fejezet innen indul, aztán végigmegy azon, amit egy átvilágításnál elsőként kérnek számon.

**Olvasnivaló a fejezethez:** [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0) (Microsoft Learn) és [OWASP Top 10:2025](https://owasp.org/Top10/2025/) (angolul).

> **Elmélet: a jogosultság három szintje**
>
> A hitelesítés (*authentication*) azt mondja meg, **ki** vagy, a jogosultság (*authorization*) azt, **mit** tehetsz. Az utóbbi három helyen romolhat el:
>
> | Szint | A kérdés | Mi válaszol? | Ha kimarad |
> |---|---|---|---|
> | művelet | módosíthat-e egyáltalán? | `[Authorize]`, szerepkör, policy | bárki eléri az admin oldalt |
> | adat | módosíthatja-e **ezt**? | `IAuthorizationService` a betöltött objektummal | a `3`-at `4`-re írva a másét éred el |
> | mező | írhatja-e **ezt a mezőt**? | külön view model vagy DTO | egy beküldött plusz mezővel átírja az árat |
>
> A középsőt felejtik el a legtöbben, mert az oldal „működik”. A neve **IDOR** (*insecure direct object reference*), és az OWASP listáján a hozzáférési hibák vezetik a sort. A harmadik a túlküldés (*over-posting*), ezért nem entitást kötünk az űrlaphoz.

---

## 19.1 Csak a sajátját

**Cél:** egy foglalkozásnak lehet oktatója. Ő a saját foglalkozását módosíthatja, másét nem. A munkatárs továbbra is mindegyiket.

**Oldalak:** `/admin/instructors/edit/3`, `/workshops/edit/3`

**Új elem:** `AuthorizationHandler<TRequirement, TResource>`, `IAuthorizationService`, `Forbid()`.

**Működés:**

1. A `Workshop` új kapcsolata, utána `Add-Migration AddWorkshopInstructor` és `Update-Database`:

   ```csharp
   // Aki tartja: a saját foglalkozását módosíthatja. null, ha még nincs meg.
   public string? InstructorId { get; set; }
   public AppUser? Instructor { get; set; }
   ```

   A repository `FindAsync` metódusában az `Instructor` is kap egy `Include`-ot, mert a részletek oldala kiírja a nevét.

2. Az oktatót a munkatárs adja meg egy külön, egymezős oldalon (`Areas/Admin/Controllers/InstructorsController.cs`), e-mail-cím alapján. **Miért nem a foglalkozás űrlapján?** Mert azt mostantól az oktató is kitöltheti. Ha a mező ott lenne, odaajándékozhatná a foglalkozást valakinek, vagy magának vehetné.

3. A szabály két apró osztály az `Authorization` mappában. A követelmény csak egy név, a döntés a kezelőben van:

   ```csharp
   // Munkatárs bármelyiket, oktató csak a sajátját.
   public class WorkshopEditorRequirement : IAuthorizationRequirement;
   ```

   ```csharp
   public class WorkshopEditorHandler
       : AuthorizationHandler<WorkshopEditorRequirement, Workshop>
   {
       protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
           WorkshopEditorRequirement requirement, Workshop workshop)
       {
           string? userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
           bool isOwn = userId is not null && workshop.InstructorId == userId;
           if (isOwn || context.User.IsInRole(RoleNames.Staff))
           {
               context.Succeed(requirement);
           }
           return Task.CompletedTask;
       }
   }
   ```

   A `userId is not null` nem díszítés: a névtelen látogató azonosítója `null`, és az oktató nélküli foglalkozásé is az. A `null == null` igaz, a gomb mindenkinek megjelenne.

4. Bejegyzés a `Program.cs`-ben, a szabály neve pedig állandó (`Policies.EditWorkshop`):

   ```csharp
   builder.Services.AddSingleton<IAuthorizationHandler, WorkshopEditorHandler>();
   builder.Services.AddAuthorizationBuilder()
       .AddPolicy(Policies.EditWorkshop,
           policy => policy.AddRequirements(new WorkshopEditorRequirement()));
   ```

5. A `WorkshopsController` két `Edit` metódusán a szerepkör helyére sima `[Authorize]` kerül. Az attribútum a metódus **előtt** fut, akkor még nincs betöltve a foglalkozás, ezért az adatról nem dönthet:

   ```csharp
   // Itt már kell a foglalkozás is, ezért nem elég az attribútum.
   private async Task<bool> CanEditAsync(Workshop workshop)
   {
       AuthorizationResult result = await authorization.AuthorizeAsync(
           User, workshop, Policies.EditWorkshop);
       return result.Succeeded;
   }
   ```

   **Mindkét** `Edit`-ben, a `404` vizsgálata után:

   ```csharp
   if (!await CanEditAsync(workshop))
   {
       return Forbid();
   }
   ```

6. A részletek oldalának view modelje kap egy `CanEdit` tulajdonságot, a *Módosítás* gomb pedig ettől függ, nem a szerepkörtől. Ugyanaz a szabály dönt a gombról és a kérésről, így nem csúszhatnak szét.

**Képernyőkép:**

<!-- kép: web_instructor -->
![Az oktató a saját foglalkozásánál látja a Módosítás gombot, a munkatársi gombokat nem](img/web_instructor.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Munkatársként oktatónak adod meg egy látogató címét | „Az oktató: Kiss Anna.” |
| Ismeretlen címmel | „Nincs ilyen felhasználó.” |
| Az oktató megnyitja a saját foglalkozását | van *Módosítás* gomb, az oldal megnyílik |
| Az oktató átírja a címsorban a számot | átirányítás a „Nincs jogosultságod” oldalra |

> **Figyeld meg: a gomb elrejtése nem védelem.** Vedd ki a `POST`-os `Edit`-ből a vizsgálatot, és minden kézi próba továbbra is jó lesz: az idegen űrlap meg sem nyílik. Az oktató viszont a **saját** űrlapjának a címét átírja a böngésző fejlesztői eszközében, és elküldi a másikra. A teszt pontosan ezt teszi:
>
> ```csharp
> HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
>     instructor, $"/workshops/edit/{own}", $"/workshops/edit/{other}",
>     new() { ["Title"] = "Átírva" });
>
> AssertDenied(response);
> ```
>
> A `SecurityTests` osztályból ilyenkor ez az egy lesz piros.

> **Jó tudni: 403 vagy 404?** A `Forbid()` elárulja, hogy a kért elem létezik. A foglalkozásoknál ez nem titok, mindenki látja őket. Más adatánál (jelentkezés, számla) a `404` a jobb, mert különben végigpróbálgatva kiderül, melyik szám létezik. A 10. fejezet `CancelAsync` metódusa ezért keres eleve a felhasználó azonosítójával együtt: amelyik nem az övé, az számára nincs is.

---

## 19.2 Próbálgatás ellen: kizárás és sebességkorlát

**Cél:** a jelszavakat se egy fiókon, se sok fiókon ne lehessen gépi tempóban próbálgatni.

**Új elem:** `AddRateLimiter`, `[EnableRateLimiting]`, `429 Too Many Requests`.

A kizárás (*lockout*) a 9. fejezet óta működik: öt rossz jelszó után öt percig a jó sem jó. Ez **egy fiókot** véd. A támadó viszont fordítva csinálja: egy gyakori jelszót próbál végig tízezer címen, és minden fiókon csak egyszer hibázik (*password spraying*), vagy máshol kiszivárgott párokat tölt be (*credential stuffing*). Ezt a kérések száma árulja el.

**Működés:**

1. A korlát a `SiteOptions`-be kerül, mert a tesztek mind egy címről jönnek, és nekik nagyobb kell:

   ```csharp
   // Egy címről ennyi belépési kísérlet percenként.
   [Range(1, 10_000)]
   public int LoginsPerMinute { get; set; } = 10;
   ```

2. A `Program.cs`-ben a szabály. Minden IP-cím külön számlálót kap:

   ```csharp
   builder.Services.AddRateLimiter(options =>
   {
       options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
       options.AddPolicy(RateLimits.Login, context =>
       {
           SiteOptions site = context.RequestServices
               .GetRequiredService<IOptionsSnapshot<SiteOptions>>().Value;
           return RateLimitPartition.GetFixedWindowLimiter(
               context.Connection.RemoteIpAddress?.ToString() ?? "",
               _ => new FixedWindowRateLimiterOptions
               {
                   PermitLimit = site.LoginsPerMinute,
                   Window = TimeSpan.FromMinutes(1)
               });
       });
   });
   ```

3. A láncban az útválasztás után, hogy tudja, melyik action jön:

   ```csharp
   app.UseRouting();
   app.UseRateLimiter();
   ```

4. Az `AccountController` három `POST`-ja kapja meg: `Login`, `Register`, és a következő szakasz `LoginCode` metódusa.

   ```csharp
   [HttpPost]
   [EnableRateLimiting(RateLimits.Login)]
   ```

5. A 15. fejezet hibaoldala egy új sort kap, a többit a `UseStatusCodePagesWithReExecute` elintézi:

   ```csharp
   429 => ("Túl sok próbálkozás", "Várj egy percet, és próbáld újra."),
   ```

**Ellenőrizd:** küldj el tizenegyszer egy rossz jelszót egy percen belül. A tizenegyedikre a „Túl sok próbálkozás” oldal jön, `429`-cel. A foglalkozások listája közben ugyanúgy megy.

> **Figyeld meg: ki az az egy cím?** Egy iskola vagy cég mögött száz ember osztozhat egy IP-címen, a korlát tehát nem lehet túl szoros. Ha pedig az alkalmazás fordított proxy vagy terheléselosztó mögött fut, a `RemoteIpAddress` **mindig a proxyé**, és egyetlen támadó mindenki elől elveszi a belépést. A megoldás a 23. fejezetben jön (`UseForwardedHeaders`). A számláló ezenkívül a memóriában él: két szervernél mindkettő külön számol.

> **Jó tudni:** a keretrendszer négy számolási módot ad: rögzített ablak, csúszó ablak, vödör (*token bucket*) és egyidejűség. A rögzített ablak a legegyszerűbb, a hibája pedig, hogy a határán kétszer annyi fér át: tíz kérés az egyik ablak utolsó másodpercében, tíz a következő elsőjében. Belépésnél ez belefér. Egy fizetős API-nál, ahol a kérés pénzbe kerül, a csúszó ablak vagy a vödör való.

---

## 19.3 Kétlépcsős belépés

**Cél:** aki bekapcsolja, annál a jelszó után a telefonja hatjegyű kódja is kell. Ha elveszett a telefon, egy tartalék kóddal is be lehessen lépni.

**Oldalak:** `/twofactor`, `/account/logincode`

> **Elmélet: honnan tudja a telefon a kódot?**
>
> Sehonnan nem kapja, **kiszámolja**. Bekapcsoláskor a szerver kitalál egy titkos kulcsot, és egy QR-kódban átadja. Onnantól mindkét fél ugyanazt a képletet számolja: a kulcs és a „hányadik harminc másodpercnél tartunk” sorszám HMAC-lenyomatából hat számjegyet. Ez a **TOTP** (RFC 6238). A telefonnak ezért internet sem kell, csak pontos óra.
>
> | Második lépés | Mi ellen véd? | A gyengéje |
> |---|---|---|
> | SMS-kód | kiszivárgott jelszó | a telefonszám átvihető másik SIM-re |
> | TOTP | kiszivárgott jelszó, SIM-csere | egy hamis belépőoldal a kódot is elkéri, és azonnal felhasználja |
> | passkey (WebAuthn) | az adathalászat is | az elveszett eszközökre gondolni kell |
>
> A passkey a webcímhez kötött kulcspár: a hamis oldalon a böngésző elő sem veszi. A .NET 10 Identity már támogatja (`PasskeySignInAsync`), új projektben ezt is érdemes megnézni. A TOTP-t minden cég ismeri, ezért ezt építjük meg.

**Működés:**

1. Az Identity a kulcsok és kódok kezelését már tudja, csak be kell jegyezni a kódellenőrzőket. NuGet: `QRCoder`, a QR-kód rajzolásához.

   ```csharp
   .AddEntityFrameworkStores<ApplicationDbContext>()
   .AddDefaultTokenProviders()
   ```

2. Az új `TwoFactorController` kezdőlapja előveszi vagy elkészíti a kulcsot, és egy szabványos címet tesz a QR-kódba:

   ```csharp
   private static string CreateQrCode(AppUser user, string key)
   {
       string email = Uri.EscapeDataString(user.Email!);
       string address = $"otpauth://totp/Korong:{email}?secret={key}&issuer=Korong";
       using QRCodeGenerator generator = new();
       using QRCodeData data =
           generator.CreateQrCode(address, QRCodeGenerator.ECCLevel.Q);
       byte[] image = new PngByteQRCode(data).GetGraphic(5);
       return $"data:image/png;base64,{Convert.ToBase64String(image)}";
   }
   ```

   A kulcs elkészítésénél egy apró sornak nagy a súlya:

   ```csharp
   await userManager.ResetAuthenticatorKeyAsync(user);
   // Az új kulcs érvényteleníti a kiadott sütiket: a mostanit megújítjuk.
   await signInManager.RefreshSignInAsync(user);
   ```

   Az Identity minden biztonsági változásnál új bélyeget (*security stamp*) ad a felhasználónak, és félóránként összeveti a sütivel. A második sor nélkül a látogató kiesne fél órával azután, hogy csak **megnyitotta** ezt az oldalt. Bekapcsolás és kikapcsolás után ugyanez a sor kell.

   A képet a szerver rajzolja, és az oldalba ágyazva küldi. Sok mintakód egy külső QR-szolgáltatás címébe írja a kulcsot: azzal a titkot rögtön egy idegennek adnád.

3. A bekapcsolás **csak helyes kód után** történik meg. Aki rosszul olvasta be, különben kizárná magát:

   ```csharp
   bool isValid = form.Code is not null
       && await userManager.VerifyTwoFactorTokenAsync(user,
           TokenOptions.DefaultAuthenticatorProvider, Clean(form.Code));
   ```

   Ha jó, akkor `SetTwoFactorEnabledAsync(user, true)`, és tíz tartalék kód:

   ```csharp
   IEnumerable<string>? codes =
       await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
   return View("RecoveryCodes", codes!.ToList());
   ```

   Ez a ritka eset, amikor a `POST` nem átirányít, hanem oldalt ad vissza: a kódokat csak most lehet kiírni, `TempData`-ba vagy címbe pedig titok nem való.

4. A `Login` eddig két kimenetet ismert, most jön a harmadik. A jelszó jó volt, de a felhasználó **még nincs belépve**:

   ```csharp
   if (result.RequiresTwoFactor)
   {
       return RedirectToAction(nameof(LoginCode),
           new { returnUrl, form.RememberMe });
   }
   ```

   Hogy ki tart a második lépésnél, azt egy rövid életű, titkosított süti őrzi, nem a cím.

5. A `LoginCode` `POST`-ja az alakjáról ismeri fel, melyik kódot kapta:

   ```csharp
   // Az alkalmazás kódja hat számjegy, a tartalék kódban kötőjel van.
   string code = TwoFactorController.Clean(form.Code!);
   SignInResult result = code.Contains('-')
       ? await signInManager.TwoFactorRecoveryCodeSignInAsync(code)
       : await signInManager.TwoFactorAuthenticatorSignInAsync(
           code, form.RememberMe, rememberClient: false);
   ```

   A rossz alkalmazáskód ugyanazt a hibaszámlálót növeli, mint a rossz jelszó: egymillió lehetőség kevés lenne, ha szabadon lehetne próbálgatni. A tartalék kód hosszú és véletlen, azt nem számolja. (Ha minden kódot előbb alkalmazáskódként próbálnánk, négy elütés után a **jó** tartalék kód okozná a kizárást.)

> **Figyeld meg: egy kód nem csak harminc másodpercig jó.** A telefon és a szerver órája eltérhet, ezért az Identity az előző és a következő két kódot is elfogadja: egyszerre öt él. Az elhasznált kódot sem jegyzi meg, ugyanaz még egyszer beírva is jó. Aki a vállad fölött leolvassa, annak van rá egy-két perce. Ahol ez számít, ott az utoljára elfogadott sorszámot el kell tárolni, és csak nagyobbat szabad elfogadni.

**Képernyőképek:**

<!-- kép: web_twofactor -->
![A bekapcsolás oldala a kézzel is beírható kulccsal, a QR-kóddal és a kódmezővel](img/web_twofactor.png)

<!-- kép: web_logincode -->
![A belépés második lépése: a fejléc szerint a látogató még nincs belépve](img/web_logincode.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Bekapcsolás rossz kóddal | „Nem jó kód. Pontosan jár a telefonod órája?”, nem kapcsol be |
| Jó kóddal | tíz tartalék kód |
| Kilépés, belépés jelszóval | a második lépés oldala; a `/bookings` még a belépésre küld |
| Az alkalmazás kódja | belépve, a kért oldalon |
| Egy tartalék kód kétszer | először jó, másodszor „Nem jó kód.” |
| Öt rossz kód | „Túl sok hibás próbálkozás.” |

> **Figyeld meg: a tesztben telefon is van.** A `SecurityTests` `CreateCode` metódusa tizenöt sorban kiszámolja ugyanazt, amit a hitelesítő alkalmazás. Olvasd végig: a TOTP egy HMAC-ból, egy sorszámból és egy maradékos osztásból áll, nincs benne semmi titkos. Titok csak a kulcs, ezért nem kerülhet naplóba, képernyőképre vagy hibajegybe.

---

## 19.4 Belépés külső fiókkal

**Cél:** aki szeretné, Google-fiókkal lépjen be, új jelszó nélkül.

> **Elmélet: OAuth 2.0 és OpenID Connect**
>
> Az **OAuth 2.0** arról szól, hogy egy alkalmazás a te nevedben **elérhessen** valamit (naptár, fájlok), anélkül hogy a jelszavadat megkapná. Az **OpenID Connect** erre épül, és azt is megmondja, **ki vagy**. A folyamat (*authorization code flow*) négy lépés:
>
> 1. A mi oldalunk átirányít a szolgáltatóhoz, a mi azonosítónkkal és egy véletlen `state` értékkel.
> 2. A felhasználó **ott** lép be, a jelszavát mi sosem látjuk.
> 3. A szolgáltató visszairányít hozzánk egy egyszer használható kóddal. A `state`-et összevetjük a sütiben őrzöttel, hogy idegen ne indíthassa el a folyamatot helyettünk.
> 4. A **szerverünk** a kódot a titkos kulcsával együtt beváltja, és megkapja a felhasználó azonosítóját, nevét, címét.
>
> A céges világban ugyanez a menet, csak a szolgáltató a cég saját rendszere (Microsoft Entra ID, Keycloak). Ott `AddOpenIdConnect` a neve, a többi lépés azonos.

**Működés:**

1. A [Google Cloud Console](https://console.cloud.google.com/)-ban hozz létre egy OAuth-klienst *Web application* típussal. Az engedélyezett visszatérési cím `https://localhost:7170/signin-google` (a port a te projektedé). A kapott két érték a *User Secrets*-be kerül:

   ```json
   "Google": {
     "ClientId": "…",
     "ClientSecret": "…"
   }
   ```

2. NuGet: `Microsoft.AspNetCore.Authentication.Google` (10.0.x). A bejegyzés feltételes, így titkok nélkül is elindul a projekt, csak gomb nincs:

   ```csharp
   // Külső belépés: csak akkor, ha a titkok meg vannak adva.
   IConfigurationSection google = builder.Configuration.GetSection("Google");
   if (google["ClientId"] is string clientId)
   {
       builder.Services.AddAuthentication().AddGoogle(options =>
       {
           options.ClientId = clientId;
           options.ClientSecret = google["ClientSecret"]!;
           options.SignInScheme = IdentityConstants.ExternalScheme;
           // Ha a látogató a Mégse gombot nyomja meg: enélkül 500-as hiba lenne.
           options.Events.OnRemoteFailure = context =>
           {
               context.HttpContext.RequestServices
                   .GetRequiredService<ILogger<Program>>()
                   .LogWarning(context.Failure, "A külső belépés nem sikerült");
               context.Response.Redirect("/account/externalcallback");
               context.HandleResponse();
               return Task.CompletedTask;
           };
       });
   }
   ```

   A naplózás nem hagyható el. Ide fut be az elrontott `ClientSecret` is, és a látogató ugyanazt a mondatot kapja, mint a *Mégse* után: a valódi okot csak a napló őrzi.

3. A `Login.cshtml` végén annyi gomb jelenik meg, ahány szolgáltató be van jegyezve:

   ```cshtml
   @foreach (AuthenticationScheme scheme in await SignInManager.GetExternalAuthenticationSchemesAsync())
   {
       <form asp-action="ExternalLogin" asp-route-returnUrl="@ViewData["ReturnUrl"]" class="mt-3">
           <button type="submit" name="provider" value="@scheme.Name" class="btn btn-outline-secondary">
               Belépés ezzel: @scheme.DisplayName
           </button>
       </form>
   }
   ```

4. A gomb actionje a `Challenge` eredménnyel küld tovább:

   ```csharp
   string? callback = Url.Action(nameof(ExternalCallback), new { returnUrl });
   AuthenticationProperties properties = signInManager
       .ConfigureExternalAuthenticationProperties(provider, callback);
   return Challenge(properties, provider);
   ```

5. A visszaérkezés (`ExternalCallback`) négy esetet választ szét:

   | Eset | Mit teszünk? |
   |---|---|
   | ezzel a külső fiókkal már járt itt | belépés (`ExternalLoginSignInAsync`) |
   | járt itt, és nálunk kétlépcsős belépése van | `RequiresTwoFactor`: tovább a `LoginCode` oldalra |
   | új, és a címe sem ismert | új `AppUser` jelszó nélkül, `AddLoginAsync`, belépés |
   | új, de a címével **már van** fiókunk | nem léptetjük be: „Lépj be a jelszavaddal.” |

**Ellenőrizd:** a gomb a Google oldalára visz, sikeres belépés után a neved van a fejlécben. A Google oldalán a *Mégse* után a belépésnél „A külső belépés nem sikerült.” áll. A második belépés ugyanazt a fiókot találja meg: az `AspNetUserLogins` táblában egy sorod van.

> **Figyeld meg: az azonos e-mail-cím nem bizonyíték.** Az utolsó esetben csábító lenne automatikusan összekötni a két fiókot. Ha azonban egy szolgáltató ellenőrzés nélkül elfogad bármilyen címet, a támadó regisztrál nála a te címeddel, és belép hozzánk a te fiókodba. Fordítva is baj: a támadó nálunk regisztrál előre a te címeddel, te később a Google-lel jössz, és onnantól ketten használjátok a fiókot. Összekötni csak úgy szabad, ha a felhasználó **már belépett** a meglévő fiókjába. Ugyanez igaz a 19.1-re: az oktatót cím alapján adjuk meg, és hogy a cím valóban az övé, azt egyelőre senki sem ellenőrizte (20. fejezet, 1. feladat).

> **Jó tudni: hogyan teszteled a Google-t?** Sehogy, helyette válaszolsz. Az `ExternalLoginTests` a szerveroldali hívások helyére (`BackchannelHttpHandler`) egy ál-Google-t tesz, amely kiadja a tokent és az adatokat. A `state` ellenőrzése és a süti közben az igazi. A folyamat sütije `Secure`, ezért a teszt kliensének `https://localhost` a címe, `http`-vel minden visszatérés hibás lenne.

> **Jó tudni: Facebook ugyanígy.** A csomag `Microsoft.AspNetCore.Authentication.Facebook`, a metódus `AddFacebook`, a két titok neve `AppId` és `AppSecret`, a visszatérési cím `/signin-facebook`. A gomb magától megjelenik, a 3–5. lépéshez nem kell nyúlni, a 19.5 `form-action` szabályába pedig a `https://www.facebook.com` kerül. Ami több vele: a Meta fejlesztői oldalán alkalmazást kell regisztrálni, adatvédelmi oldalt megadni, és [megmondani](https://developers.facebook.com/docs/development/create-an-app/app-dashboard/data-deletion-callback), hogyan kérheti valaki az adatai törlését. E-mail-cím nem mindig jön, mert telefonszámmal is lehet regisztrálni. Tanuláshoz egy szolgáltató elég. A második már csak ismétlés.

---

## 19.5 Biztonsági fejlécek és CSP

**Cél:** ha egyszer mégis bejut egy idegen szkript az oldalba, a böngésző ne futtassa le.

> **Elmélet: a védelem rétegei**
>
> Az **XSS** (*cross-site scripting*) az, amikor a támadó szövegéből nálad futó kód lesz: például egy foglalkozás címe `<script>…</script>`. Az első réteg a Razor, amely minden `@` kifejezést kódol. Ezt egyetlen `Html.Raw` vagy a kliensoldalon egy `innerHTML` kikapcsolja (14. fejezet).
>
> A **CSP** (*Content Security Policy*) a második réteg. A szerver fejlécben megmondja, honnan jöhet szkript, stílus, kép, és hová mehet űrlap. Ami nincs a listán, azt a böngésző nem tölti be. Az első réteget nem helyettesíti: az a hibát előzi meg, ez a hiba **kárát** csökkenti.

**Működés:**

1. `Middleware/SecurityHeadersMiddleware.cs`, a 15.1 mintájára:

   ```csharp
   public async Task InvokeAsync(HttpContext context)
   {
       IHeaderDictionary headers = context.Response.Headers;
       headers.ContentSecurityPolicy = policy;
       headers.XContentTypeOptions = "nosniff";
       headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
       await next(context);
   }
   ```

   A fejlécek a `next` **elé** kerülnek: utána a válasz már elindulhatott.

2. A szabályok:

   ```csharp
   List<string> rules =
   [
       "default-src 'self'",
       // A Bootstrap ikonjai a css-be ágyazott képek.
       "img-src 'self' data:",
       "object-src 'none'",
       "base-uri 'self'",
       "frame-ancestors 'none'",
       "form-action 'self' https://accounts.google.com"
   ];
   ```

   | Szabály | Mit tilt? |
   |---|---|
   | `default-src 'self'` | minden idegen forrást **és** minden, a HTML-be írt szkriptet és stílust |
   | `base-uri 'self'` | hogy egy becsempészett `<base>` elem átirányítsa a relatív címeket |
   | `frame-ancestors 'none'` | hogy más oldal keretbe tegye a miénket, és rákattintasson (*clickjacking*) |
   | `form-action` | hogy egy átírt űrlap máshová küldje a jelszót |

   A Google címe azért kell, mert a gombunk űrlapja oda irányít át, és a Chromium az átirányítás célját is vizsgálja. Nélküle a gomb látszólag nem csinál semmit.

3. Fejlesztés közben a Visual Studio frissítője másik porton kapcsolódik, ezért `Development`-ben egy sorral több:

   ```csharp
   rules.Add("connect-src 'self' ws: wss: http://localhost:*");
   ```

4. A `Program.cs`-ben a hibakezelő után, a hibaoldalak elé:

   ```csharp
   app.UseMiddleware<SecurityHeadersMiddleware>();
   app.UseStatusCodePagesWithReExecute("/error/status/{0}");
   ```

5. Indítsd el, és a képek szétesnek. A `style="height: 10rem"` is a HTML-be írt stílus, a CSP tehát tiltja. A megoldás nem az `'unsafe-inline'`, hanem egy-egy osztály a `site.css`-ben:

   ```css
   .workshop-card-image {
     height: 10rem;
     object-fit: cover;
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| F12, *Network*, bármelyik kérés | mind a három fejléc ott van, a css-nél is |
| Végigkattintod az oldalakat nyitott konzollal | nincs „violates … Content Security Policy” |
| Ideiglenesen `<script>alert(1)</script>` a kezdőlapra | nem fut le, a konzol megmondja, miért |
| Ugyanez `onclick="alert(1)"` egy gombon | ez sem |

> **Figyeld meg: mi marad ki?** Rontsd el szándékosan az adatbázist, és nézd meg egy `/api/…` cím `500`-as válaszát éles környezetben: nincs rajta a három fejléc. A hibakezelő törli a félkész válasz fejléceit. A HTML-hibaoldal újra végigmegy a láncon, és visszakapja őket, az API JSON-válasza viszont közvetlenül megy ki. JSON-t a böngésző nem futtat, itt ezért nem baj, de jó példa: a „minden válasz” ritkán minden.

> **Jó tudni: hogyan vezeted be egy meglévő oldalon?** Előbb `Content-Security-Policy-Report-Only` néven küldd ki: a böngésző ilyenkor semmit sem tilt, csak jelenti, mit tiltana. Ha elfogytak a jelentések, átnevezed. Ahol elkerülhetetlen a HTML-be írt szkript, ott kérésenként új, véletlen *nonce* engedi át azt az egyet.

---

## 19.6 Az egész egy lapon: OWASP Top 10

Az OWASP néhány évente összegzi a webalkalmazások leggyakoribb hibáit. A 2025-ös lista a Korongra vetítve:

| | Kockázat | Hol védekezünk? |
|---|---|---|
| A01 | hibás hozzáférés-védelem | szerepkör: 9.; saját adat: 10. és 19.1; antiforgery: 4. |
| A02 | hibás beállítás | részletek nélküli hibaoldal: 15.; fejlécek: 19.5; HSTS: a sablonban |
| A03 | a függőségek gyengéi | figyelmeztetés a sebezhető csomagra: 16. |
| A04 | gyenge titkosítás | HTTPS; a jelszó lenyomatát az Identity készíti; titkok a kódon kívül |
| A05 | befecskendezés | paraméterezett SQL: 17.; a Razor kódolása; CSP: 19.5 |
| A06 | rossz terv | „a túljelentkezés eleve lehetetlen”: zárolás: 10.5 |
| A07 | hibás hitelesítés | 19.2–19.4 |
| A08 | sértetlenség | csak ellenőrzött forrásból frissítünk: 16.; aláírt webhook: 21. |
| A09 | hiányzó napló és riasztás | munkatársi műveletek naplója: 15.; ki mit módosított: 17.; riasztás: 24. |
| A10 | rosszul kezelt kivétel | közös hibakezelő: 15.; mindent vagy semmit tranzakció: 17. |

Három szabály, amely egyik sorba sem fér be:

- **Ami egyszer a Gitbe került, az kiszivárgott.** A törlő commit nem segít, az előzményekben ott marad. A kulcsot **cserélni** kell, és csak utána törölni.
- **A hibaüzenet ne segítsen.** A „Hibás e-mail-cím vagy jelszó” nem árulja el, melyik volt rossz. A „Túl sok hibás próbálkozás” viszont már igen, mert kizárni csak létező fiókot lehet. A regisztráció a „már van ilyen fiók” üzenettel igen: ezt a legtöbb oldal vállalja a kényelemért, és a sebességkorlát fékezi. Ahol már a tagság is érzékeny adat, ott mindig ugyanaz a válasz, a részletek pedig e-mailben mennek.
- **Az elfelejtett jelszó is belépés.** Bármilyen erős a kapu, ha a jelszócsere levele gyengébb nála, azon jönnek be. A levélküldéssel együtt a 20. fejezetben építjük meg.

## Mi a hiba?

**A)** Belépés kell hozzá, mégis bárki lemondhatja bárki jelentkezését. Mi hiányzik?

```csharp
[HttpPost]
[Authorize]
public async Task<IActionResult> Cancel(int id)
{
    Booking? booking = await context.Bookings.FindAsync(id);
    if (booking is null)
    {
        return NotFound();
    }
    context.Bookings.Remove(booking);
    await context.SaveChangesAsync();
    return RedirectToAction("Index");
}
```

**B)** A belépés után ez a sor fut. Mire használja a támadó a `https://korong.example/account/login?returnUrl=…` címet?

```csharp
return Redirect(returnUrl ?? "/");
```

**C)** A CSP bevezetése után nem működött egy `onclick`, ezért ez lett a szabály. Mi maradt a védelemből?

```text
default-src 'self'; script-src 'self' 'unsafe-inline'
```

**D)** Élesítés után tíz perccel senki sem tud belépni, mindenki `429`-et kap. A saját gépeden hibátlan volt. Mi a különbség?

**E)** Miért veszélyes ez a kényelmes megoldás a külső belépésnél?

```csharp
AppUser? user = await userManager.FindByEmailAsync(email);
if (user is not null)
{
    await userManager.AddLoginAsync(user, info);
    await signInManager.SignInAsync(user, isPersistent: false);
}
```

## Gyakorló feladatok

1. **Kép is.** Az oktató a saját foglalkozásának képét is cserélhesse. Ugyanaz a policy döntsön, és írj rá tesztet a másik foglalkozással.
2. **Munkatársnak kötelező.** Aki két lépésben lépett be, annak a sütijében ott van az `amr` claim `mfa` értékkel. Készíts policyt, amely az Admin területre csak így enged be, és írd ki, hol lehet bekapcsolni. Hogyan nem zárod ki magadat az első indításkor? Segítség: a claim a bélyeg félóránkénti ellenőrzésekor elvész, mert a süti az adatbázisból épül újra. Az átmentés helye a `SecurityStampValidatorOptions.OnRefreshingPrincipal`.
3. **Kiléptetés mindenhonnan.** A `UpdateSecurityStampAsync` érvényteleníti az összes kiadott sütit. Tedd gombra. Mennyi idő alatt ér oda a másik böngészőhöz, és melyik beállítás szabályozza?
4. **Jelentés.** Vezess be egy új CSP-szabályt `Report-Only` módban, és fogadd a böngésző jelentéseit egy naplózó végponttal. Mi védi a végpontot attól, hogy teleírják a naplót?
5. **Nézd át támadóként.** Lépj be látogatóként, és írd össze az összes címet, amelyben szám van. Mindegyiknél próbáld ki a másét, `GET`-tel és `POST`-tal is. Amit találsz, arra előbb teszt készüljön, aztán javítás.
6. **Fejléc az API hibájára is.** A `Response.OnStarting` a válasz indulásakor fut, a törlés után is. Írd át vele a middleware-t. Miért esik szét ettől a fejlesztői hibaoldal, és mit teszel ellene?

> **Interjún.** A „hogyan véded a módosító oldalt?” kérdésre a kezdő az `[Authorize]`-t mondja, a gyakorlottabb visszakérdez: szerepkör dönt, vagy az adat? Mondd ki az IDOR szót, és azt, hogy a `POST`-on is vizsgálod. Seniornál a rétegek számítanak: mi előzi meg a hibát, mi csökkenti a kárát, és honnan tudod meg, hogy megtörtént.

---

# 20 – Háttérmunka és e-mail

| | |
|---|---|
| **Témakör** | levélküldés (SMTP, MailKit); kimenő postaláda (*outbox*); `BackgroundService`, `PeriodicTimer`, hatókör a háttérben; újrapróbálás és feladás; idempotencia; időzített feladat; elfelejtett jelszó |
| **Előfeltétel** | 10., 15. és 19. fejezet |
| **Emlékeztető** | tranzakció és `UPDLOCK`: 10.5; beállítások típussal: 15.2; szolgáltatások élettartama: 8. fejezet |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH20`](samples/CH20): a 19. és a 20. fejezet közös végállapota |

A jelentkező visszaigazolást vár, a foglalkozás előtti napon emlékeztetőt, és néha elfelejti a jelszavát. Mindhárom egy levél. A levél elküldése tíz sor, a nehéz rész a többi: mi történik, ha a levelezőszerver áll, ha közben újraindul a gép, vagy ha két szerver ugyanazt a levelet veszi elő.

**Olvasnivaló a fejezethez:** [Background tasks with hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0) (Microsoft Learn) és [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html) (angolul).

> **Elmélet: miért nem a controllerben küldöd el?**
>
> | Ha a kérés közben küldöd … | A következmény |
> |---|---|
> | a mentés **után**, és a szerver nem válaszol | a jelentkezés megvan, a látogató hibaoldalt kap, és újra megpróbálja |
> | a mentés **előtt**, és a mentés nem sikerül | levél ment egy jelentkezésről, ami nincs |
> | `_ = SendAsync(…)`, megvárás nélkül | a kérés végén megszűnik a hatóköre, és a hibáról senki sem értesül |
> | minden jól megy | a látogató két másodpercig nézi a homokórát |
>
> Az adatbázis és a levelezőszerver két külön rendszer, közös tranzakciójuk nincs. A megoldás, hogy a kérés csak az **egyikkel** beszél: a levelet is az adatbázisba írja, ugyanabban a tranzakcióban. A küldés egy másik, ráérő folyamat dolga. Ez a **kimenő postaláda** (*transactional outbox*).

---

## 20.1 Levélküldés, szerver nélkül is

**Cél:** egy szolgáltatás, amely levelet küld. Fejlesztés közben fájlba ír, élesben SMTP-n küld.

**Működés:**

1. NuGet: `MailKit` (5-ös főverzió). A keretrendszer saját `SmtpClient` osztályát a Microsoft új kódhoz nem ajánlja. A beállítások a 15.2 mintájára, `Mail/MailOptions.cs`:

   ```csharp
   // Üresen fájlba írunk: csak fejlesztés közben szabad.
   public string? Host { get; set; }
   public int Port { get; set; } = 587;
   public string? User { get; set; }
   public string? Password { get; set; }
   ```

   A jelszó a *User Secrets*-be, élesben környezeti változóba kerül.
2. Az `IMailSender` egyetlen metódus, és két megvalósítása van. Az éles:

   ```csharp
   // Az alapérték két perc: egy néma szerver addig fogná a sort.
   using SmtpClient client = new() { Timeout = 15_000 };

   // Jelszót csak titkosított kapcsolaton küldünk.
   SecureSocketOptions security = mail switch
   {
       { User: null } => SecureSocketOptions.Auto,
       { Port: 465 } => SecureSocketOptions.SslOnConnect,
       _ => SecureSocketOptions.StartTls
   };
   await client.ConnectAsync(mail.Host!, mail.Port, security, cancellationToken);
   if (mail.User is not null)
   {
       await client.AuthenticateAsync(
           mail.User, mail.Password ?? "", cancellationToken);
   }
   await client.SendAsync(message, cancellationToken);
   await client.DisconnectAsync(quit: true, cancellationToken);
   ```

   A fájl elejére `using MailKit;` is kell: az 5-ös verzióban a `SendAsync(message, …)` kiterjesztő metódus, nélküle `CS1503` a fordító válasza.

   A fejlesztői (`FileMailSender`) az `App_Data/Mail` mappába ír `.eml` fájlt, amelyet bármelyik levelezőprogram megnyit. **Az `App_Data/` sor kerüljön a `.gitignore`-ba**, a sablonban nincs benne. Különben a következő `git add .` a leveleket is viszi, címekkel és élő jelszócsere-hivatkozásokkal.
3. A `Program.cs` dönt, és élesben el sem indul levelezőszerver nélkül:

   ```csharp
   builder.Services.AddOptions<MailOptions>()
       .BindConfiguration("Mail")
       .ValidateDataAnnotations()
       .Validate(mail => mail.Host is not null || builder.Environment.IsDevelopment(),
           "Élesben meg kell adni a levelezőszervert (Mail:Host).")
       .ValidateOnStart();
   if (builder.Configuration["Mail:Host"] is null)
   {
       builder.Services.AddSingleton<IMailSender, FileMailSender>();
   }
   else
   {
       builder.Services.AddSingleton<IMailSender, SmtpMailSender>();
   }
   ```

> **Figyeld meg: a néma kényelem.** A `Validate` nélkül az éles oldal hiba nélkül elindulna, és minden levelet egy mappába írna, amelyet senki sem néz. A fejlesztői pótlék akkor jó, ha élesben **hangosan** nem működik.

> **Jó tudni: miért kerül a levél a levélszemétbe?** A fogadó szerver azt nézi, küldhet-e a te géped a feladó domainje nevében. Ezt a domain DNS-rekordjai mondják meg: az **SPF** a küldésre jogosult gépeket sorolja fel, a **DKIM** aláírást ad a levélhez, a **DMARC** azt, mi legyen a hamissal. Ezt nem a kód oldja meg, hanem a domain gazdája. Tömeges levélhez ezért használnak a cégek levélküldő szolgáltatást.

> **Jó tudni:** ha az SMTP-t is ki szeretnéd próbálni, indíts helyi próbaszervert: `dotnet tool install -g Rnwood.Smtp4dev`, majd `smtp4dev`. Minden levelet elfogad, egyet sem továbbít, és egy weboldalon megmutatja őket. A `Mail:Host` ilyenkor `localhost`, a portot induláskor kiírja.

---

## 20.2 A kimenő postaláda

**Cél:** a jelentkezés és a visszaigazoló levele együtt kerüljön az adatbázisba, vagy egyik se.

**Új elem:** szűrt index, egyedi kulcs mint idempotencia.

**Működés:**

1. `Models/OutboxMessage.cs`: címzett, tárgy, törzs, és ami a küldéshez kell. Az osztályon egyedi index van, a 20.4 erre épít:

   ```csharp
   [Index(nameof(UniqueKey), IsUnique = true)]
   public class OutboxMessage
   ```

   ```csharp
   // null, ha már elment: a levélben jelszócsere-hivatkozás is lehet.
   public string? Body { get; set; }

   // Amiből csak egy lehet (például emlékeztető), annak a neve.
   [MaxLength(100)]
   public string? UniqueKey { get; set; }

   public DateTime CreatedAt { get; set; }
   public DateTime NextAttemptAt { get; set; }
   public DateTime? SentAt { get; set; }
   public int Attempts { get; set; }
   ```

2. Az `ApplicationDbContext`-ben szűrt index. A tábla nőni fog, a várakozó levelek száma nem:

   ```csharp
   // Csak a várakozó levelek vannak benne, ezért mindig kicsi marad.
   modelBuilder.Entity<OutboxMessage>()
       .HasIndex(m => m.NextAttemptAt)
       .HasFilter("[SentAt] IS NULL");
   ```

   `Add-Migration AddOutbox`, `Update-Database`.
3. A `Mail/Outbox.cs` egyetlen metódusa **nem ment**, csak a contextbe tesz:

   ```csharp
   // Csak a contextbe teszi. A hívó mentésével együtt kerül az adatbázisba,
   // vagy ha az nem sikerül, azzal együtt vész el.
   public void Add(string recipient, string subject, string body,
       string? uniqueKey = null)
   ```

4. A `BookingService.BookAsync`-ban a jelentkezés és a mentés közé kerül:

   ```csharp
   AppUser user = await context.Users.SingleAsync(u => u.Id == userId);
   outbox.Add(user.Email!, $"Várunk: {workshop.Title}",
       $"""
       Kedves {user.FullName}!

       Megkaptuk a jelentkezésedet: {workshop.Title}, {seats} fő.
       Kezdés: {workshop.StartsAt:yyyy. MM. dd. HH:mm}.
       """);
   // Egy mentés, egy tranzakció: a jelentkezés és a levele együtt él vagy hal.
   await context.SaveChangesAsync();
   ```

**Ellenőrizd:** jelentkezz egy foglalkozásra. Az oldal azonnal válaszol, az `OutboxMessages` táblában egy sor várakozik. Betelt foglalkozásnál nincs új sor.

> **Jó tudni: az óra is függőség.** Az `Outbox` nem a `DateTime.Now`-t hívja, hanem a `TimeProvider`-t kapja meg, amely a .NET beépített órája (`AddSingleton(TimeProvider.System)`). A teszt így előreállíthatja az időt, és nem kell két percet várnia. Új kódban ez legyen az alap, ahol az idő **dönt** valamiről.

---

## 20.3 A háttérmunkás

**Cél:** tíz másodpercenként elküldi, ami vár. Ha a levelezőszerver nem válaszol, később újra próbálja, egyre ritkábban, végül feladja.

> **Új elem: `BackgroundService`**
>
> Olyan osztály, amelynek `ExecuteAsync` metódusa az alkalmazással együtt indul és áll le. Egypéldányos, ezért scoped szolgáltatást (például `DbContext`-et) **nem kaphat a konstruktorában**. Minden munkadarabhoz maga nyit hatókört az `IServiceScopeFactory`-val, ahogy a webkiszolgáló is kérésenként teszi.

**Működés:**

1. Egy levél elküldése (`Mail/OutboxSender.cs`). Az első kérdés, hogy kié a levél:

   ```csharp
   // UPDLOCK: a levél a tranzakció végéig a miénk.
   // READPAST: amit másik példány fog, azt nem várjuk meg, hanem átlépjük.
   OutboxMessage? message = await context.OutboxMessages
       .FromSql($"""
           SELECT TOP (1) * FROM OutboxMessages WITH (UPDLOCK, READPAST)
           WHERE SentAt IS NULL AND Attempts < {MaxAttempts}
               AND NextAttemptAt <= {now}
           ORDER BY NextAttemptAt
           """)
       .FirstOrDefaultAsync(cancellationToken);
   ```

   Az `UPDLOCK`-ot a 10.5-ből ismered. A `READPAST` párja: a zárolt sort nem várja meg, hanem úgy tesz, mintha nem lenne ott. Ettől lesz egy táblából valódi munkasor.
2. Utána a küldés, két lehetséges véggel:

   ```csharp
   try
   {
       await mailSender.SendAsync(message.Recipient, message.Subject,
           message.Body ?? "", cancellationToken);
       message.SentAt = now;
       message.Body = null;
   }
   catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
   {
       message.Attempts++;
       // 2, 4, 8, 16 … perc: a beteg szervert nem ostromoljuk.
       // Friss idő kell: a sikertelen próba is sokáig tarthatott.
       message.NextAttemptAt = time.GetLocalNow().DateTime
           .AddMinutes(Math.Pow(2, message.Attempts));
       message.LastError = exception.Message[..Math.Min(500, exception.Message.Length)];
       logger.LogWarning(exception, "A(z) {Id}. levél {Attempts}. küldése nem sikerült",
           message.Id, message.Attempts);
   }

   // Leálláskor sem szakítjuk meg: a levél már elment, ezt le kell írni.
   await context.SaveChangesAsync(CancellationToken.None);
   await transaction.CommitAsync(CancellationToken.None);
   ```

   Nyolc próba után (kb. négy óra) feladja. A sor megmarad a hibával együtt, a munkatárs megnézheti.
3. Az ismétlés (`Mail/OutboxWorker.cs`):

   ```csharp
   protected override async Task ExecuteAsync(CancellationToken stoppingToken)
   {
       using PeriodicTimer timer = new(TimeSpan.FromSeconds(10));
       while (await timer.WaitForNextTickAsync(stoppingToken))
       {
           try
           {
               while (await SendNextAsync(stoppingToken))
               {
               }
           }
           catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
           {
               // Például nem elérhető az adatbázis. Tíz másodperc múlva újra.
               logger.LogError(exception, "A levélküldő kör megszakadt");
           }
       }
   }
   ```

   ```csharp
   // Levelenként új hatókör: új context, tiszta változáskövetés.
   private async Task<bool> SendNextAsync(CancellationToken stoppingToken)
   {
       await using AsyncServiceScope scope = scopes.CreateAsyncScope();
       OutboxSender sender = scope.ServiceProvider.GetRequiredService<OutboxSender>();
       return await sender.SendNextAsync(stoppingToken);
   }
   ```

   A `stoppingToken` mindenhová továbbmegy. Leálláskor a keretrendszer ezen jelez, és harminc másodpercig vár. Aki nem figyel rá, azt utána félbeszakítja.
4. Bejegyzés: `builder.Services.AddHostedService<OutboxWorker>();`

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Jelentkezés, majd legfeljebb tíz másodperc | új `.eml` az `App_Data/Mail` mappában |
| `Mail:Host` egy nem létező vagy néma szerverre | figyelmeztetés a naplóban, `Attempts` 1, a következő próba két perc múlva |
| A szerver visszajön | a következő próbánál elmegy, a `Body` kiürül |
| Leállítod az adatbázist egy percre | hiba a naplóban, az oldal utána magától folytatja |

> **Figyeld meg: egy elkapatlan kivétel az egész oldalt leállítja.** Vedd ki a `try`–`catch`-et, és kapcsold le az adatbázist fél percre. A naplóban `Application is shutting down...` áll, és utána már a kezdőlap sem válaszol. A .NET 6 óta ez az alapviselkedés: egy némán elhalt háttérmunka rosszabb lenne. A ciklus belsejébe ezért mindig kell `catch`, és mindig kell bele naplózás.

> **Figyeld meg: a levél kétszer is elmehet.** Ha a gép a küldés és a `Commit` között áll meg, a levél elment, de erről senki sem tud, és újraindulás után még egyszer elküldi. Ez nem hiba, hanem választás. Két külön rendszer között csak kettő közül lehet választani: **legfeljebb egyszer** (elveszhet) vagy **legalább egyszer** (ismétlődhet). A „pontosan egyszer” úgy áll össze, hogy a legalább egyszer mellé a **fogadó** ismeri fel az ismétlést. Az ilyen műveletet hívjuk **idempotensnek**: másodszor lefuttatva már nem változtat semmin.

> **Jó tudni: tranzakció hálózati hívás körül.** A levél sorát a küldés idejére zárolva tartjuk, és ezzel egy adatbázis-kapcsolatot is. Néhány munkásnál és pár másodperces küldésnél ez rendben van. Hosszabb munkánál inkább bérletet (*lease*) használnak: egy `LockedUntil` oszlopba beírják, meddig az övék, azonnal véglegesítik, és ha a gép közben meghal, a bérlet lejár.

---

## 20.4 Emlékeztető a holnapi foglalkozásra

**Cél:** aki holnapra jelentkezett, kapjon egy emlékeztetőt. Egyet.

**Működés:**

1. A `ReminderWorker` negyedóránként meghívja a `ReminderService.QueueAsync` metódust. A ciklusa `do`–`while`, hogy az első kör ne negyedóra múlva, hanem induláskor fusson:

   ```csharp
   using PeriodicTimer timer = new(TimeSpan.FromMinutes(15));
   do
   {
       try
       {
           await using AsyncServiceScope scope = scopes.CreateAsyncScope();
           int count = await scope.ServiceProvider
               .GetRequiredService<ReminderService>().QueueAsync(stoppingToken);
           logger.LogInformation("Új emlékeztető: {Count}", count);
       }
       catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
       {
           logger.LogError(exception, "Az emlékeztetők köre megszakadt");
       }
   }
   while (await timer.WaitForNextTickAsync(stoppingToken));
   ```

2. A `ReminderService` nem időpontra vár, hanem mindig ugyanazt kérdezi: *kinek kellett volna már kapnia, és még nem kapott?*

   ```csharp
   DateTime now = time.GetLocalNow().DateTime;
   if (now.Hour < 8)
   {
       // Éjfélkor már „holnap” van, de ilyenkor ne csörögjön a telefon.
       return 0;
   }
   DateTime tomorrow = now.Date.AddDays(1);
   // Ha a foglalkozást átteszik, az új naphoz új emlékeztető jár.
   string prefix = $"reminder-{tomorrow:yyyyMMdd}-";
   List<Booking> bookings = await context.Bookings
       .Include(b => b.User)
       .Include(b => b.Workshop)
       .Where(b => b.Workshop.StartsAt >= tomorrow
           && b.Workshop.StartsAt < tomorrow.AddDays(1)
           && !context.OutboxMessages.Any(m => m.UniqueKey == prefix + b.Id))
       .ToListAsync(cancellationToken);
   ```

3. A levél a kulcsával kerül a postaládába: `uniqueKey: prefix + booking.Id`.

**Ellenőrizd:** vegyél fel egy holnapi foglalkozást, jelentkezz rá, és (reggel nyolc után) indítsd újra az alkalmazást. Egy emlékeztető megy ki. Indítsd újra még kétszer: több nem.

> **Figyeld meg: kétféle „csak egyszer”.** A lekérdezés feltétele a szokásos esetet intézi: a második futás már nem talál semmit. Ha azonban két szerver **egyszerre** kérdez, mindkettő üresnek látja a postaládát, és mindkettő ír. Ekkor az egyedi index dönt: a másodiknak a mentése hibázik, a köre megszakad, és negyedóra múlva már ő sem talál semmit. A feltétel a kényelem, az index a garancia.

> **Jó tudni: miért nem „minden nap 18:00-kor”?** Ha a gép 17:59-kor frissül és 18:01-kor indul, az aznapi emlékeztető kimarad. Az állapotra kérdező feladatnak mindegy, mikor fut, és mindegy, hányszor. Ha mégis pontos ütemezés, kézi újraindítás és kezelőfelület kell, ne magad írd meg: a **Hangfire** és a **Quartz.NET** erre való.

---

## 20.5 Elfelejtett jelszó

**Cél:** aki elfelejtette a jelszavát, levélben kapjon egy órán át élő, egyszer használható hivatkozást.

**Oldalak:** `/password/forgot`, `/password/reset`

**Működés:**

1. A hivatkozás élettartama alapból egy nap, ez sok:

   ```csharp
   builder.Services.Configure<DataProtectionTokenProviderOptions>(
       options => options.TokenLifespan = TimeSpan.FromHours(1));
   ```

2. Az új `PasswordController` kérő oldala, sebességkorláttal (19.2):

   ```csharp
   AppUser? user = await userManager.FindByEmailAsync(form.Email!);
   if (user is not null)
   {
       string token = await userManager.GeneratePasswordResetTokenAsync(user);
       string? path = Url.Action(nameof(Reset), new { email = user.Email, token });
       outbox.Add(user.Email!, "Új jelszó a Korongban",
           $"""
           Kedves {user.FullName}!

           Itt adhatsz meg új jelszót, egy órán belül:
           {options.Value.BaseUrl}{path}

           Ha nem te kérted, nincs teendőd, a jelszavad nem változott.
           """);
       await unitOfWork.SaveAsync();
   }
   // Ugyanaz a válasz, akár van ilyen fiók, akár nincs.
   return RedirectToAction(nameof(Sent));
   ```

3. A `Reset` oldal a címből rejtett mezőkbe teszi a címet és a tokent, a `POST` pedig:

   ```csharp
   AppUser? user = await userManager.FindByEmailAsync(form.Email ?? "");
   IdentityResult result = user is null
       ? IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken())
       : await userManager.ResetPasswordAsync(
           user, form.Token ?? "", form.Password!);
   ```

   Siker után egy sor, amely könnyen kimarad:

   ```csharp
   // Akit a rossz jelszó miatt kizártunk, az most már beléphet.
   await userManager.SetLockoutEndDateAsync(user!, null);
   ```

   Aki új jelszót kér, az gyakran épp ötször rontotta el a régit. A `ResetPasswordAsync` a kizárást nem oldja fel, és a friss, jó jelszóra is „Túl sok hibás próbálkozás” lenne a válasz.

   Ismeretlen címnél ugyanaz a hiba jön, mint rossz tokennél. Az `InvalidToken` szövege a `HungarianIdentityErrors` osztályba kerül.

**Képernyőkép:**

<!-- kép: web_reset -->
![Az új jelszó oldala, a levélben kapott hivatkozásról megnyitva](img/web_reset.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kérés a saját címedre | „Nézd meg a leveleidet”, tíz másodpercen belül levél |
| Kérés egy nem létező címre | ugyanez az oldal, levél nincs |
| A hivatkozás, új jelszó | „Az új jelszavad él, lépj be vele.” |
| Ugyanaz a hivatkozás még egyszer | „Ez a hivatkozás lejárt, vagy már felhasználtad.” |

Hogy a második próba miért hibás, az nem a mi kódunkban van: a token a biztonsági bélyegből (19.3) készül, és a jelszócsere új bélyeget ad. Ugyanez lépteti ki fél órán belül a többi eszközt is.

> **Figyeld meg: honnan tudja a levél a saját címünket?** Kézenfekvő lenne a `Url.Action(…, protocol: Request.Scheme)`: teljes címet ad, beállítás nélkül. A gép nevét azonban a kérés `Host` fejlécéből veszi, és azt a **küldő írja**. A támadó az áldozat címével és `Host: gonosz.example` fejléccel kér jelszócserét. Az áldozat tőlünk kap valódi levelet, benne egy valódi tokennel, amely a támadó oldalára mutat. Egy kattintás, és a fiók az övé. Ezért jön a cím a `Site:BaseUrl` beállításból. A `Forgot_ForgedHost_IsNotInTheMail` teszt ezt őrzi.
>
> A másik védelem az `appsettings.json` `AllowedHosts` sora. A sablonban `*`, élesben a saját neved való oda.

---

## 20.6 Mikor kevés ez?

| Megoldás | Mire jó? | Mi az ára? |
|---|---|---|
| `Channel<T>` a memóriában | gyors, elveszíthető munka (gyorsítótár melegítése) | újraindításnál elvész, ami benne volt |
| tábla + `BackgroundService` (ez a fejezet) | levél, értesítés, percenként néhány száz tétel | lekérdezés tíz másodpercenként, saját kód |
| Hangfire, Quartz.NET | ütemezett és hosszú feladatok, kezelőfelülettel | újabb csomag és táblák |
| üzenetsor (RabbitMQ, Azure Service Bus) | több alkalmazás beszél egymással, nagy forgalom | újabb szerver, amelyet üzemeltetni kell |

A postaláda az üzenetsor mellett is megmarad: a „mentettem, de az üzenet nem ment el” hiba ott ugyanaz.

Ha a háttérmunka sok processzort eszik, a weboldalt lassítja. Ilyenkor külön programba kerül (*Worker Service* sablon), ugyanezekkel az osztályokkal. A konstruktorok nem változnak, csak a `Program.cs`.

**A tesztekben** három helyen kell utánaigazítani:

- a `BookingService` és az `Outbox` a konstruktorában új függőséget kap;
- a `TestDatabase.AddUserAsync` felhasználójának legyen e-mail-címe, mert a jelentkezés levelet is ír;
- a `WorkshopWebFactory` beállítja a `Mail:Host` értékét, hogy az éles környezetet eljátszó tesztek is elinduljanak, a két munkást kiveszi, a küldő helyére pedig egy hamisat tesz:

  ```csharp
  services.Remove(services.Single(
      s => s.ImplementationType == typeof(OutboxWorker)));
  services.AddSingleton<IMailSender>(Mail);
  ```

## Mi a hiba?

**A)** Az alkalmazás el sem indul: *Cannot consume scoped service … from singleton*. Miért, és mi a javítás?

```csharp
public class CleanupWorker(ApplicationDbContext context) : BackgroundService
```

**B)** Minden kiadásnál fél percig áll az oldal, mert a régi példány nem akar leállni. Mit nem vesz észre a ciklus?

```csharp
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (true)
    {
        await CleanUpAsync();
        await Task.Delay(TimeSpan.FromSeconds(10));
    }
}
```

**C)** Két nap után a munkás már percekig dolgozik egy levélen, és több száz megabájtot foglal. Mi nő benne?

```csharp
await using AsyncServiceScope scope = scopes.CreateAsyncScope();
OutboxSender sender = scope.ServiceProvider.GetRequiredService<OutboxSender>();
while (await timer.WaitForNextTickAsync(stoppingToken))
{
    await sender.SendNextAsync(stoppingToken);
}
```

**D)** Betelt foglalkozásnál is megérkezik a „Várunk!” levél. Hol a hiba a sorrendben?

```csharp
await mailSender.SendAsync(user.Email!, "Várunk!", text, default);
await context.SaveChangesAsync();
```

**E)** A jelszócsere levele a látogató jelszavát is elküldi, „hogy meglegyen”. Sorolj fel három bajt.

## Gyakorló feladatok

1. **Cím megerősítése.** Regisztráció után küldj megerősítő levelet (`GenerateEmailConfirmationTokenAsync`), és oktató csak megerősített című felhasználó lehessen. Addig más levél ne menjen a címre: a név szabad szöveg, és aki „Nyertél! Kattints: …” névvel, más címével regisztrál, annak a szemetét a mi szerverünk küldi szét.
2. **Beragadt levelek.** Készíts oldalt a munkatársnak a feladott levelekkel, a hiba szövegével és egy *Újra* gombbal. Mit kell a gombnak átírnia a sorban?
3. **Lemondás.** A lemondásról is menjen levél, és ha a foglalkozás tele volt, a várólista első embere kapjon értesítést. Egy tranzakció legyen.
4. **Azonnal.** Tíz másodperc a jelszócserénél hosszú. Egy egypéldányos `Channel<bool>` ébressze fel a munkást minden új levélnél, az óra pedig maradjon meg tartaléknak. Miért kell a tartalék?
5. **HTML-levél.** A visszaigazolás legyen szép is: sima szöveg **és** HTML egy levélben (`BodyBuilder`). A foglalkozás címét a HTML-ben miért kell kódolni?
6. **Takarítás.** Harmadik munkásként törölje a kilencven napnál régebbi, elküldött leveleket, ezresével (`ExecuteDeleteAsync`). Miért nem egyszerre?

> **Interjún.** „Hogyan küldenél visszaigazoló e-mailt rendelés után?” Ez a kérdés szintet mér. A kezdő a `SmtpClient`-et mondja, a középhaladó a háttérmunkát, a haladó azt, hogy mi történik, ha a mentés és a küldés között megáll a gép. Ha kimondod, hogy *outbox*, *legalább egyszer* és *idempotens*, és mindhármat egy mondatban meg is tudod magyarázni, túl vagy rajta.

---

# 21 – Külső szolgáltatások: amikor a hiba nem a te gépeden van

| | |
|---|---|
| **Témakör** | `IHttpClientFactory`, típusos kliens; időkorlát, újrapróbálás, megszakító; `HybridCache`, érvénytelenítés címkével; webhook: aláírás, visszajátszás, idempotencia; átmeneti adatbázishiba (`EnableRetryOnFailure`) |
| **Előfeltétel** | 15., 17. és 20. fejezet |
| **Emlékeztető** | `<cache>`: 12.2; `HttpClient`: a [Web API-jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) kliensoldala; idempotencia: 20.3 |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH21`](samples/CH21): a fejezet végi állapot; innen indulsz: [`CH20`](samples/CH20) |

Ritka az olyan céges alkalmazás, amely senkivel sem beszél. Árfolyam, térkép, fizetés, számlázó, futárszolgálat: mind egy másik cég szervere, amely néha lassú, néha hibázik, és ha megáll, nem kérdez meg előtte. A kérdés nem az, hogyan hívod meg, hanem hogy **mi lesz az oldaladdal, amikor nem válaszol**.

**Olvasnivaló a fejezethez:** [Build resilient HTTP apps](https://learn.microsoft.com/dotnet/core/resilience/http-resilience) és [HybridCache library](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Elmélet: a hálózat tévhitei**
>
> A helyi metódushívás vagy lefut, vagy kivételt dob. A hálózati hívásnak van egy harmadik kimenetele: **nem tudod, mi történt**. Elveszhetett a kérés, elveszhetett a válasz, vagy csak lassú. Innen jön minden szabály:
>
> | Szabály | Miért? |
> |---|---|
> | mindig legyen időkorlát | a várakozó kérés szálat, kapcsolatot és türelmet foglal |
> | csak azt próbáld újra, ami kétszer is lefuthat | a „fizess” kérés kétszer két fizetés |
> | az újrapróbálás ritkuljon, és legyen benne véletlen | különben ezer kliens egyszerre rohan rá az éppen feléledő szerverre |
> | ha tartósan áll, ne kérdezd | a megszakító (*circuit breaker*) egy időre kihagyja |
> | legyen válaszod arra, hogy **nincs válasz** | tárolt adat, vagy az oldal az a része nélkül |

---

## 21.1 Euróár a külföldi vendégeknek

**Cél:** a foglalkozás oldalán a forint mellett az euróár is látszik, a mai árfolyammal.

> **Új elem: típusos kliens**
>
> A `new HttpClient()` kétféleképp romolhat el. Ha kérésenként csinálsz újat, minden példány saját kapcsolatot nyit, és terhelés alatt elfogynak a portok. Ha egyetlen statikus példányod van, az a régi IP-címhez ragaszkodik, miután a szolgáltatás elköltözött. Az `IHttpClientFactory` a kapcsolatokat közösen kezeli, és időnként cseréli. A **típusos kliens** pedig egy osztály, amely kész `HttpClient`-et kap a konstruktorában, így a cím és a JSON alakja egyetlen helyen van.

**Működés:**

1. Az új `External` mappában a válaszból csak az, ami kell:

   ```csharp
   // A szolgáltatás válaszából csak az, ami kell. A többi mezőt eldobjuk.
   public record ExchangeRate(DateOnly Date, decimal Rate);
   ```

   ```csharp
   public class ExchangeRateClient(HttpClient http)
   {
       // Egy euró ára forintban. Kivétellel jelzi, ha nem sikerült.
       public async Task<ExchangeRate> GetEuroAsync(CancellationToken cancellationToken)
       {
           ExchangeRate? rate = await http.GetFromJsonAsync<ExchangeRate>(
               "rate/eur/huf", cancellationToken);
           // Idegen adat: a jó alakú válaszban is lehet értelmetlen szám.
           return rate is { Rate: > 0 }
               ? rate
               : throw new InvalidDataException("Hibás árfolyam a válaszban.");
       }
   }
   ```

   Az adat a [Frankfurter](https://frankfurter.dev/) ingyenes szolgáltatásából jön, kulcs nem kell hozzá. A `https://api.frankfurter.dev/v2/rate/eur/huf` válasza ilyen: `{"date":"…","base":"EUR","quote":"HUF","rate":…}`. A cím beállítás (`External:RatesUrl`), a végén a `/` kötelező, különben a `v2` elvész belőle.

2. Bejegyzés:

   ```csharp
   builder.Services
       .AddHttpClient<ExchangeRateClient>((services, client) => client.BaseAddress =
           services.GetRequiredService<IOptions<ExternalOptions>>().Value.RatesUrl)
   ```

   A cím osztálya az `Options/ExternalOptions.cs`, a 15.2 mintájára, `BindConfiguration("External")` és `ValidateOnStart()` hívással.

3. A `WorkshopsController.Details` kiszámolja (`EuroPrice = workshop.Price / euro?.Rate`), a nézet pedig csak akkor írja ki, ha van. A köztes `ExchangeRates` osztály a következő két szakaszban készül el.

**Képernyőkép:**

<!-- kép: web_euro -->
![A foglalkozás részletei, az ár mellett zárójelben az euró](img/web_euro.png)

> **Jó tudni: a szerződés a másiké.** A külső cég holnap átnevezhet egy mezőt. A szükséges mezőket ezért saját rekordba olvasd, az értelmetlen értéket utasítsd el, és a te modelljeidben az ő neveik ne jelenjenek meg. Ha csere jön, egyetlen osztály változik. A neve az irodalomban *anti-corruption layer*.

---

## 21.2 Időkorlát, újrapróbálás, megszakító

**Cél:** a látogató legfeljebb három másodpercet várjon egy dologra, amely nélkül az oldal is teljes.

**Működés:** NuGet: `Microsoft.Extensions.Http.Resilience` (10-es főverzió). A kliens bejegyzésének folytatása:

```csharp
.AddStandardResilienceHandler(options =>
{
    // Egy látogató vár rá: egy próba egy másodperc, az egész legfeljebb három.
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(1);
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(3);
    options.Retry.MaxRetryAttempts = 2;
    options.Retry.Delay = TimeSpan.FromMilliseconds(200);
});
```

Kívülről befelé öt réteg védi a hívást. A háttérben a **Polly** könyvtár dolgozik.

| Réteg | Alapérték | Nálunk |
|---|---|---|
| egyszerre futó kérések | 1000 | marad |
| az egész időkorlátja | 30 s | 3 s |
| újrapróbálás | 3-szor, 2 s-tól ritkulva, véletlennel | 2-szer, 200 ms-tól |
| megszakító | 30 s alatt legalább 100 kérés, 10% hiba: 5 s szünet | marad |
| egy próba időkorlátja | 10 s | 1 s |

Az alapértékek két szerver beszélgetéséhez jók. Ahol ember vár, ott a harminc másodperc örökkévalóság.

**Mérve**, egy próbaszerverrel, amelyet elrontottunk. Az oldal bemelegített alkalmazásban:

| A külső szolgáltatás … | Első megnyitás | Kérések | Az oldalon |
|---|---|---|---|
| jól működik | 0,34 s | 1 | (kb. 25 €) |
| egyszer `500`, aztán jó | 0,54 s | 2 | (kb. 25 €) |
| mindig `500` | 0,75 s | 3 | nincs euróár, minden más megvan |
| elfogadja a kapcsolatot, és hallgat | 3,29 s | 3 | nincs euróár, minden más megvan |

A réteg nélkül az utolsó sorban száz másodperc állna: annyi a `HttpClient` alapértéke.

> **Figyeld meg: mit szabad újra elküldeni?** A `GET` nem változtat semmin, akárhányszor mehet. Egy `POST /payments` viszont lehet, hogy lefutott, csak a válasza veszett el, és a beépített réteg azt is újraküldi. Ilyen kliensnél ez a sor kell: `options.Retry.DisableForUnsafeHttpMethods();`. A jobb szolgáltatók *idempotency key* fejlécet fogadnak: ugyanazzal a kulccsal másodszor nem fizettetnek, hanem az első választ adják vissza. A 20.4 egyedi kulcsa ugyanez a gondolat, a másik oldalról.

---

## 21.3 Gyorsítótár: ne kérdezd meg kétszer

**Cél:** az árfolyamot óránként egyszer kérdezzük le, akárhány látogató van. Ha nem sikerült, egy percig nem próbáljuk újra.

> **Új elem: `HybridCache`**
>
> Kétszintű gyorsítótár. Az első szint a folyamat memóriája, a második, ha van, egy közös szerver (Redis), amelyet több példány is lát. A hívás mindig ugyanaz: „add ide ezt a kulcsot, és ha nincs, így állítsd elő”. Ha ugyanazt egyszerre harmincan kérik, **egyetlen** előállítás fut, a többi megvárja. Ez a *stampede* elleni védelem, amelyet kézzel írva a legtöbben kifelejtenek.

**Működés:** NuGet: `Microsoft.Extensions.Caching.Hybrid` (10-es főverzió). A `Program.cs`-ben `builder.Services.AddHybridCache();` és `builder.Services.AddScoped<ExchangeRates>();`. A hívó az `External/ExchangeRates.cs`:

```csharp
private static readonly HybridCacheEntryOptions forSuccess =
    new() { Expiration = TimeSpan.FromHours(1) };

private static readonly HybridCacheEntryOptions forFailure =
    new() { Expiration = TimeSpan.FromMinutes(1) };
```

```csharp
// null, ha most nem érhető el: az oldal euróár nélkül is teljes.
public async Task<ExchangeRate?> GetEuroAsync()
{
    try
    {
        return await cache.GetOrCreateAsync<ExchangeRate?>(CacheKey,
            async token => await client.GetEuroAsync(token), forSuccess);
    }
    catch (Exception exception)
    {
        logger.LogWarning(exception, "Nincs euróárfolyam, egy percig nem kérdezzük");
        await cache.SetAsync<ExchangeRate?>(CacheKey, null, forFailure);
        return null;
    }
}
```

A **hibát is eltároljuk**, csak rövidebb időre. Enélkül a néma szolgáltatás mellett minden egyes látogató végigvárná a három másodpercet. A 21.2 megszakítója ezt nem oldja meg: az csak harminc másodpercenként száz kérés fölött lép működésbe, és ennyi forgalma egy kis oldalnak nincs.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kétszer megnyitod ugyanazt a foglalkozást | az első 0,34 s, a második 0,03 s |
| Harminc egyidejű kérés üres gyorsítótárral | egyetlen kérés megy ki |
| `External:RatesUrl` egy nem létező címre | figyelmeztetés a naplóban, az oldal euróár nélkül jön |

> **Jó tudni: a leggyorsabb külső hívás.** Ha egy órában egyszer valakinek mégis várnia kell, az is sok lehet. A 20. fejezet munkása óránként előre lekérdezhetné az árfolyamot, és a látogató **soha** nem várna. Ha az adat előre tudható, ez a jobb megoldás. A gyorsítótár annak való, amit előre nem tudsz: melyik terméket nézi meg valaki legközelebb.

---

## 21.4 Érvénytelenítés: a menü azonnal kövesse a változást

A 12.2-ben a kategóriamenü egy `<cache>` elembe került. Az ára az volt, hogy az új foglalkozás legfeljebb egy perc múlva jelent meg benne. A munkatárs ilyenkor azt hiszi, nem sikerült a mentés, és felveszi még egyszer.

**Cél:** a menü a gyorsítótárból jöjjön, de mentés után azonnal friss legyen.

**Működés:**

1. A `_Layout.cshtml`-ből kikerül a `<cache>` elem, marad a `<vc:category-menu></vc:category-menu>`. A tárolás a nézetkomponensbe költözik, és **címkét** kap:

   ```csharp
   List<CategoryListItem> categories = await cache.GetOrCreateAsync(
       "category-menu", async _ => await LoadAsync(), forMinute,
       tags: [CacheTags.Workshops]);
   ```

2. Aki ment, a címkét érvényteleníti, és nem kell tudnia, mi minden készült belőle. Minden mentés az `UnitOfWork`-ön megy át, ezért egyetlen hely elég:

   ```csharp
   await context.SaveChangesAsync();
   // Tranzakcióban még nem: a véglegesítésig mások a régi adatot látják.
   if (context.Database.CurrentTransaction is null)
   {
       await cache.RemoveByTagAsync(CacheTags.Workshops);
   }
   ```

3. A tranzakciós ágban a véglegesítés **után** jön ugyanez:

   ```csharp
   TResult result = await context.InTransactionAsync(action);
   await cache.RemoveByTagAsync(CacheTags.Workshops);
   return result;
   ```

**Ellenőrizd:** nézd meg a menüt, vegyél fel egy foglalkozást az *Üveg* kategóriába, és a következő oldalon már ott van. Törléskor azonnal eltűnik.

> **Figyeld meg: a sorrend.** Ha a tranzakció vége előtt ürítesz, egy másik látogató épp a kettő között érkezhet: üresen találja a gyorsítótárat, kiolvassa a **régi** adatot (az újat még nem láthatja), és eltárolja. Utána véglegesítesz, és a régi adat egy percig ott marad. Előbb a véglegesítés, aztán az ürítés. Egy vékony rés így is marad: aki a véglegesítés **előtt** kezdett olvasni, és az ürítés **után** végez, a régi adatot teszi be. A lejárat ezért egyetlen szervernél is kell, és ezért rövid.

> **Jó tudni: két szervernél.** A `RemoveByTagAsync` a saját memóriát azonnal, a másik szerverét viszont nem üríti. Ott a lejárat segít, ezért maradt meg az egy perc. Amíg egy gépről megy az oldal, ez nem kérdés. Utána vagy vállalod, vagy olyan könyvtár kell, amely értesíti a többit (például a FusionCache).

> **Jó tudni: mit tegyél gyorsítótárba?** Amit sokan, sokszor, ugyanúgy kérnek, és ritkán változik. A szabad helyek számát ne: ott a régi adat hibás döntést okoz. Ami személyes, azt csak olyan kulccsal, amelyben a felhasználó azonosítója is benne van. És előbb mérj: ha a lekérdezés két ezredmásodperc, a gyorsítótár csak egy újabb hely, ahol az adat elavulhat.

---

## 21.5 Webhook: most ők hívnak minket

**Cél:** a fizetési szolgáltató jelzi, hogy egy jelentkezést kifizettek, és a *Jelentkezéseim* oldalon megjelenik a „Fizetve”.

> **Elmélet: miért nem hiszünk a böngészőnek?**
>
> Fizetés után a szolgáltató a vevőt visszairányítja hozzánk: `/payment/success?booking=12`. Ezt a címet azonban bárki beírhatja. És a vevő gyakran nem jön vissza: bezárja az ablakot, lemerül a telefonja, pedig fizetett. Ezért a szolgáltató **szervere** is szól a mi szerverünknek. Ez a **webhook**: egy `POST`, amelyet mi fogadunk. A visszairányítás csak udvariasság, a könyvelés alapja a webhook.
>
> A végpontunk nyilvános, három kérdésre kell válaszolnia:
>
> | Kérdés | Válasz |
> |---|---|
> | Tényleg ő küldte? | HMAC-aláírás egy közös titokkal, a **teljes** törzsre |
> | Most küldte, vagy valaki lehallgatta, és újra elküldi? | időbélyeg az aláírásban, öt perces ablak |
> | Hányadszor küldi? | akárhányszor; csak az első számít |

A fizetés **indítása** szolgáltatónként más (SimplePay, Barion, Stripe), és szerződés kell hozzá. A visszajelzés fogadása mindenhol ugyanez, csak a fejlécek neve tér el, ezért ezt írjuk meg.

**Működés:**

1. A `Booking` új oszlopa a `PaidAt` (`DateTime?`). `Add-Migration AddPayment`, `Update-Database`.
2. Az aláírás ellenőrzése (`External/WebhookSignature.cs`):

   ```csharp
   public static string Create(string secret, long timestamp, string body)
   {
       byte[] hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret),
           Encoding.UTF8.GetBytes($"{timestamp}.{body}"));
       return Convert.ToHexStringLower(hash);
   }
   ```

   ```csharp
   // A régi, lehallgatott kérést se lehessen újra elküldeni.
   double age = Math.Abs(now.ToUnixTimeSeconds() - (double)seconds);
   if (age > maxAge.TotalSeconds)
   {
       return false;
   }
   // Állandó idejű összehasonlítás: a válaszidő nem árulja el, hány betű jó.
   return CryptographicOperations.FixedTimeEquals(
       Encoding.UTF8.GetBytes(Create(secret, seconds, body)),
       Encoding.UTF8.GetBytes(signature));
   ```

   Az értesítés maga egy rekord:

   ```csharp
   public record PaymentEvent(string Type, int BookingId, int Amount, DateTime CreatedAt);
   ```

3. A végpont (`Controllers/Api/PaymentWebhookController.cs`). Nem böngésző hívja, süti nincs, ezért antiforgery token sem lehet:

   ```csharp
   [ApiController]
   [Route("webhooks/payments")]
   [IgnoreAntiforgeryToken]
   ```

   ```csharp
   // Az aláírás a nyers szövegre szól, ezért nem modellkötéssel olvassuk.
   using StreamReader reader = new(Request.Body);
   string body = await reader.ReadToEndAsync();
   string? secret = options.Value.PaymentSecret;
   if (secret is null || !WebhookSignature.IsValid(secret,
       Request.Headers["X-Timestamp"], Request.Headers["X-Signature"],
       body, time.GetUtcNow()))
   {
       logger.LogWarning("Hibás aláírású fizetési értesítés");
       return Unauthorized();
   }
   ```

   Jó aláírás után a JSON feldolgozása, a végén `Ok()`, az ismeretlen eseményre is: hibára a szolgáltató napokig újra küldené. `try`–`catch` viszont **ne** legyen körülötte. Ha az adatbázisunk áll, akkor épp az `500` a jó válasz, mert akkor később újra megpróbálja.
4. A könyvelés egyetlen utasítás a `BookingService`-ben:

   ```csharp
   int changed = await context.Bookings
       .Where(b => b.Id == bookingId && b.PaidAt == null
           && b.Seats * b.Workshop.Price == amount)
       .ExecuteUpdateAsync(set => set.SetProperty(b => b.PaidAt, paidAt));
   ```

   A `PaidAt == null` teszi idempotenssé. Az összeget is ellenőrizzük: aki a fizetés indításakor átírta az árat egy forintra, attól valódi aláírású, de hibás értesítés jön. Ha nem változott sor, még egy kérdés eldönti, miért: a már kifizetett jelentkezés csak ismétlés (`LogInformation`), minden más `LogError`, mert pénz jött, és embernek kell megnéznie.
5. Kifizetett jelentkezést nem lehet egy gombbal lemondani, mert ahhoz pénzt is vissza kell adni. A gomb eltűnik, de ez kevés (19.1): a kérést is vissza kell utasítani. A `CancelAsync` eddig beolvasta a sort, aztán törölte. Ha a kettő **között** érkezik a fizetés, a kifizetett jelentkezés tűnik el. Ezért ez is egyetlen utasítás lesz:

   ```csharp
   // Egyetlen utasítás: ha közben megjön a fizetés, már nem töröl.
   int changed = await context.Bookings
       .Where(b => b.Id == bookingId
           && b.UserId == userId
           && b.PaidAt == null
           && b.Workshop.StartsAt > DateTime.Now)
       .ExecuteDeleteAsync();
   ```

6. A titok a *User Secrets*-be: `"External": { "PaymentSecret": "proba-titok-fejleszteshez" }`. Az `ExternalOptions`-ban `[MinLength(16)]` őrzi: üres titokkal bárki alá tudna írni, ezért inkább el se induljon az alkalmazás.

**Kipróbálás:** a szolgáltatót egy húszsoros program játssza el, a megoldás gyökerében: `tools/send-payment.cs`. A .NET 10 óta egyetlen `.cs` fájl is futtatható, projekt nélkül.

```csharp
using System.Security.Cryptography;
using System.Text;

string secret = "proba-titok-fejleszteshez";
long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
string body = $$"""
    {"type":"payment.succeeded","bookingId":{{args[0]}},"amount":{{args[1]}},
    "createdAt":"{{DateTime.Now:s}}"}
    """;
byte[] hash = HMACSHA256.HashData(
    Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes($"{timestamp}.{body}"));

using HttpClient http = new();
http.DefaultRequestHeaders.Add("X-Timestamp", timestamp.ToString());
http.DefaultRequestHeaders.Add("X-Signature", Convert.ToHexStringLower(hash));
using HttpResponseMessage response = await http.PostAsync(
    "http://localhost:5260/webhooks/payments",
    new StringContent(body, Encoding.UTF8, "application/json"));
Console.WriteLine((int)response.StatusCode);
```

A portot írd át a sajátodra. Az első szám a jelentkezés azonosítója, a második az összeg:

```text
dotnet run tools/send-payment.cs 1 19000
```

**Képernyőkép:**

<!-- kép: web_paid -->
![A Jelentkezéseim oldal: a kifizetett sorban Fizetve jelvény, a másikban Lemondom gomb](img/web_paid.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Küldés jó összeggel | `200`, a sorban „Fizetve” |
| Még egyszer ugyanaz | `200`, a fizetés ideje nem változik |
| Rossz összeg | `200`, de a naplóban hiba: „Nem könyvelt fizetés” |
| Átírod a programban a titkot | `401` |

> **Figyeld meg: miért a nyers szöveg?** Csábító a törzset modellkötéssel beolvasni, aztán visszaírni JSON-ba, és arra számolni az aláírást. Más lesz a szóköz, a mezők sorrendje, a szám alakja, és a jó aláírás is hibásnak látszik. Az aláírás mindig arra a bájtsorra szól, amely a vonalon jött.

> **Figyeld meg: amikor a pénz megvan, a jelentkezés nincs.** A vevő a fizetőoldalon áll, közben a munkatárs átírja az árat, vagy a vevő egy másik lapon lemondja a jelentkezést. A fizetés valódi, de az összeg vagy a sor már nem egyezik. A kód nem találgat, hibát naplóz. A rendes megoldás: a jelentkezés **elmenti a saját árát** (az utólag átírt ár a régi vevőre amúgy sem vonatkozhat), a beérkezett esemény pedig külön táblába kerül (3. feladat). Pénznél az a cél, hogy semmi ne tűnjön el, még az sem, amit nem értünk.

> **Jó tudni:** a szolgáltató a te gépedet nem éri el, hiszen a `localhost` mindenkinek a sajátja. Fejlesztéshez a Visual Studio *Dev Tunnels* funkciója ad ideiglenes nyilvános címet. Hosszú feldolgozást a webhookban ne végezz: a legtöbb szolgáltató néhány másodperc után hibának veszi. Mentsd el az eseményt, válaszolj, és a többit végezze a háttérmunkás.

---

## 21.6 Az adatbázis is külső szolgáltatás

Amíg az adatbázis ugyanazon a gépen van, ritkán szakad meg a kapcsolat. A felhőben a karbantartás és az átterhelés miatt hetente előfordul néhány másodperces kiesés. Az ilyen **átmeneti** hibára elég az újrapróbálás.

**Működés:**

1. A `Program.cs`-ben:

   ```csharp
   sql => sql.EnableRetryOnFailure(maxRetryCount: 3,
       maxRetryDelay: TimeSpan.FromSeconds(2), errorNumbersToAdd: null))
   ```

2. Ezzel a 10. fejezet jelentkezése elszáll: *The configured execution strategy … does not support user-initiated transactions*. Érthető: ha a harmadik utasításnál szakad meg a kapcsolat, az EF nem tudja, hogy az első kettő is veszett el vele. Meg kell mutatnod neki, **mi az egység**, amelyet elölről kell kezdeni (`Data/TransactionExtensions.cs`):

   ```csharp
   public static async Task<TResult> InTransactionAsync<TResult>(
       this ApplicationDbContext context, Func<Task<TResult>> action)
   {
       int round = 0;
       IExecutionStrategy strategy = context.Database.CreateExecutionStrategy();
       return await strategy.ExecuteAsync(async () =>
       {
           if (round++ > 0)
           {
               // Ami az előző körből itt maradt, másodszor is bekerülne.
               context.ChangeTracker.Clear();
           }
           await using IDbContextTransaction transaction =
               await context.Database.BeginTransactionAsync();
           TResult result = await action();
           await transaction.CommitAsync();
           return result;
       });
   }
   ```

3. Mindhárom tranzakciónk erre vált: `BookingService.BookAsync`, `OutboxSender.SendNextAsync` és az `UnitOfWork.InTransactionAsync`. A belsejük egy `Try…` metódusba kerül, a `BeginTransactionAsync` és a `CommitAsync` kikerül belőlük.
4. A `WorkshopService.DeleteAsync` a tranzakción **belül** tölti be a törlendő foglalkozást (`Workshop? current = await workshops.FindAsync(workshop.Id);`), mert újrakezdéskor a kívülről kapott példány már nem érvényes.

**Ellenőrizd:** a `RetryTests` a beszúrás pillanatában egyszer eldobja a kapcsolatot. A jelentkezés így is sikerül, és egy jelentkezés meg egy levél lesz belőle. Vedd ki a `ChangeTracker.Clear()` sort: a teszt piros.

> **Figyeld meg: az ára a folyamként olvasásnál van.** Újrapróbálás mellett az EF az eredményt előbb a memóriába gyűjti, hiszen a félig kiadott választ nem tudná elölről kezdeni. A 18.3 CSV-exportjánál 34 000 sor így 6 MB, az első sor pedig nem 0,22, hanem 0,32 másodperc után jön. Ennyinél nem gond, egymillió sornál már az. A megoldás a 17.2 lapozása: ezresével olvasol, kulcs szerint, és minden lap külön, rövid lekérdezés.

> **Figyeld meg: a bizonytalan véglegesítés.** Ha a kapcsolat a `COMMIT` elküldése és a válasz között szakad meg, a jelentkezés **megvan**, de mi nem tudjuk. Az újrakezdés ilyenkor azt találja, hogy a látogató már jelentkezett, és ezt írja ki neki. Kellemetlen, de nem lesz két jelentkezés, mert az egyedi index és az ellenőrzés megvédi. Ismét az idempotencia: nem azt kell elérni, hogy ne legyen ismétlés, hanem hogy ne ártson. Az `OutboxSender` egységében viszont maga a küldés is benne van. Ha az utána következő mentés szakad meg, a levél **kétszer** megy ki. A 20.3 „legalább egyszer” elve szerint ezt vállaltuk; fizetést így indítani nem szabad.

**A tesztekben:**

- az `UnitOfWork` gyorsítótárat is kér, ezt a `TestCache.Create()` adja (egy `ServiceCollection`, benne `AddHybridCache()`);
- az oldaltesztek ne a valódi árfolyam-szolgáltatást hívják. A `WorkshopWebFactory` a kliens legalsó rétegét cseréli le, így az időkorlát és az újrapróbálás is a helyén marad:

  ```csharp
  services.AddHttpClient<ExchangeRateClient>()
      .ConfigurePrimaryHttpMessageHandler(() => Rates);
  ```

## Mi a hiba?

**A)** Terhelés alatt percek után `SocketException` jön, pedig minden kérés sikeres. Mi fogy el?

```csharp
public async Task<string> GetAsync(string url)
{
    using HttpClient http = new();
    return await http.GetStringAsync(url);
}
```

**B)** A vevőt kétszer terhelték meg. Melyik két sor együtt okozta?

```csharp
builder.Services.AddHttpClient<PaymentClient>().AddStandardResilienceHandler();
```

```csharp
await http.PostAsJsonAsync("payments", new { bookingId, amount });
```

**C)** Belépés után mindenki ugyanannak az embernek a jelentkezéseit látja. Mi hiányzik?

```csharp
return await cache.GetOrCreateAsync("my-bookings",
    async _ => await bookingService.GetByUserAsync(userId));
```

**D)** Az aláírás ellenőrzése minden valódi kérést elutasít. Miért?

```csharp
public IActionResult Receive([FromBody] PaymentEvent payment)
{
    string body = JsonSerializer.Serialize(payment);
```

**E)** A fizetés után a böngésző ide érkezik. Miért ne itt könyveld el?

```csharp
// GET: /payment/success?bookingId=12
public async Task<IActionResult> Success(int bookingId)
```

## Gyakorló feladatok

1. **Előre lekérdezve.** Egy `BackgroundService` óránként frissítse az árfolyamot, és az utolsó jó érték akkor is maradjon meg, ha a szolgáltatás napokig áll. Írd ki mellé a dátumát.
2. **Időjárás.** A szabadtéri foglalkozáshoz írd ki az előrejelzést egy ingyenes szolgáltatásból. Döntsd el előre, mi látszik, ha nincs válasz, és írj rá tesztet hamis `HttpMessageHandler`-rel.
3. **Mentett esemény.** Minden beérkezett webhookot ments egy táblába az azonosítójával (egyedi index), és a háttérmunkás dolgozza fel. Mit nyersz ezzel, ha a feldolgozásban hiba van?
4. **Visszatérítés.** Kezeld a `payment.refunded` eseményt is. Mi történik, ha **előbb** érkezik meg, mint a `payment.succeeded`?
5. **Export lapokban.** Írd át a `StreamYear` metódust úgy, hogy kulcs szerint ezresével olvas. Mérd meg a memóriát előtte és utána.
6. **Redis.** Tedd be második szintnek (`AddStackExchangeRedisCache`), és indíts két példányt két porton. Mit lát a második, ha az elsőn mentesz? És egy perc múlva?

> **Interjún.** A „volt már dolgod külső API-val?” kérdésre ne azt meséld, hogyan hívtad meg. Azt meséld, mi történt, amikor **nem** működött. Időkorlát, újrapróbálás csak ott, ahol szabad, és mit látott közben a felhasználó. A webhooknál az aláírás, az időbélyeg és a „kétszer is megjöhet” hármasa az, amit várnak.

---

# 22 – Élő oldal: SignalR

| | |
|---|---|
| **Témakör** | lekérdezgetés, SSE, WebSocket; hub, csoportok, típusos kliens; TypeScript-kliens; újracsatlakozás; `IHubContext`; jogosultság élő kapcsolaton; több szerver |
| **Előfeltétel** | 14., 19. és 21. fejezet |
| **Emlékeztető** | `find`, `textContent`, `<template>`: 14.3; policy, szerepkör: 19.1; a véglegesítés utáni lépések: 21.4 |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH22`](samples/CH22): a fejezet végi állapot; innen indulsz: [`CH21`](samples/CH21) |

A látogató megnyitja a foglalkozást, látja, hogy van még két hely, és elmegy megkérdezni a barátját. Mire visszaér, a kettőből nulla lett, de az oldal ezt nem tudja. Eddig minden alkalommal a böngésző kérdezett, és a szerver válaszolt. Ebben a fejezetben a szerver szólal meg először.

**Olvasnivaló a fejezethez:** [Introduction to SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction?view=aspnetcore-10.0) és [Security considerations in SignalR](https://learn.microsoft.com/aspnet/core/signalr/security?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Elmélet: hogyan szólhat a szerver, ha nem kérdezték?**
>
> A HTTP-ben mindig a kliens kezd. Négyféleképp lehet ezt megkerülni:
>
> | Módszer | Hogyan? | Mikor elég? |
> |---|---|---|
> | lekérdezgetés (*polling*) | a böngésző fél percenként megkérdezi | ha fél perc késés belefér; a legegyszerűbb, minden hálózaton megy |
> | hosszú lekérdezés (*long polling*) | a szerver addig nem válaszol, amíg nincs mit | tartaléknak |
> | Server-Sent Events (SSE) | egy HTTP-válasz, amely nem ér véget | ha csak a szerver beszél: folyamatjelző, hírfolyam |
> | WebSocket | a HTTP-kérés átalakul kétirányú csatornává | ha mindketten beszélnek: csevegés, közös szerkesztés, játék |
>
> A **SignalR** ezek fölött ül: WebSockettel próbálkozik, és ha a hálózat nem engedi, magától visszalép a többire. Amit ad: név szerint hívható metódusok mindkét irányban, csoportok és újracsatlakozás. Az első kérdés mégis az, kell-e. Ahol egy percenkénti `fetch` is jó, ott az a jobb: nem tart nyitva kapcsolatot, és nincs mit újraindítani.

---

## 22.1 A hub: aki nézi, az kapja

**Cél:** a foglalkozás oldalán a szabad helyek száma magától frissüljön, belépés nélkül is.

> **Új elem: hub, kliens, csoport**
>
> A **hub** olyan, mint egy controller, csak nem kérésre válaszol, hanem nyitott kapcsolaton hívják a metódusait. A **kliens** a hub szemében egy felület: amit ezen meghívsz, az a böngészőben fut le. A **csoport** egy név, amelyhez kapcsolatok tartoznak. Nem kell létrehozni és törölni: az első taggal lesz, az utolsóval megszűnik.

**Működés:**

1. Új mappa: `Live`, benne a `SeatsHub.cs`. A két irány két külön típus:

   ```csharp
   // Amit a szerver hív a böngészőben.
   public interface ISeatsClient
   {
       Task SeatsChanged(int freeSeats);
   }

   // Amit a böngésző hív a szerveren. Bárki csatlakozhat, belépés nélkül is.
   public class SeatsHub(BookingQueries queries) : Hub<ISeatsClient>
   {
       public static string GroupOf(int workshopId) => $"workshop-{workshopId}";

       // Feliratkozik, és megmondja a mostani állást. null, ha nincs ilyen foglalkozás.
       public async Task<int?> Watch(int workshopId)
       {
           // Előbb a feliratkozás, aztán az olvasás: így a kettő közötti
           // változás sem vész el.
           await Groups.AddToGroupAsync(Context.ConnectionId, GroupOf(workshopId));
           return await queries.CountFreeSeatsAsync(workshopId);
       }
   }
   ```

2. A `CountFreeSeatsAsync` egy új lekérdezés a `BookingQueries`-ben (17.1): a férőhely mínusz a jelentkezések összege, `null`, ha nincs ilyen foglalkozás.
3. `Program.cs`, NuGet-csomag nem kell hozzá:

   ```csharp
   builder.Services.AddSignalR();
   ```

   ```csharp
   app.MapHub<SeatsHub>("/hubs/seats");
   ```

> **Figyeld meg: a hub nem emlékszik.** Minden hívás új `SeatsHub` példányt kap, ahogy minden kérés új controllert. Amit mezőbe írsz, az a következő hívásra elveszett. Emlékezni a csoport, az adatbázis vagy egy singleton szolgáltatás tud.

---

## 22.2 A böngésző oldala, TypeScriptben

**Működés:**

1. A kliens egy JavaScript-fájl. Projekt > *Add* > *Client-Side Library…*: a szolgáltató *jsdelivr*, a könyvtár `@microsoft/signalr@10.0.11`, a *Choose specific files* alatt csak a `dist/browser/signalr.min.js` kell, a célhely `wwwroot/lib/signalr`. A Visual Studio a választást a `libman.json` fájlba írja, ez is menjen a repóba.
2. A fordító nem ismeri ezt a könyvtárat. A `Scripts/signalr.d.ts` leírja azt a néhány dolgot, amelyet használunk. A `.d.ts` csak típus, JavaScript nem lesz belőle:

   ```typescript
   // Csak az, amit a SignalR kliensből használunk.
   declare module "*/signalr.min.js";

   declare namespace signalR {
       interface RetryContext {
           readonly previousRetryCount: number;
       }

       interface IRetryPolicy {
           nextRetryDelayInMilliseconds(context: RetryContext): number | null;
       }

       class HubConnection {
           start(): Promise<void>;
           invoke<T>(method: string, ...args: unknown[]): Promise<T>;
           on(method: string, handler: (...args: any[]) => void): void;
           onreconnecting(callback: () => void): void;
           onreconnected(callback: () => void): void;
       }

       class HubConnectionBuilder {
           withUrl(url: string): this;
           withAutomaticReconnect(policy: IRetryPolicy): this;
           build(): HubConnection;
       }
   }
   ```

3. A `Scripts/live.ts` a kapcsolat közös része:

   ```typescript
   // Nem modul, de az import is lefuttatja: utána a signalR globális névként él.
   import "/lib/signalr/dist/browser/signalr.min.js";

   export function createConnection(url: string): signalR.HubConnection {
       return new signalR.HubConnectionBuilder()
           .withUrl(url)
           .withAutomaticReconnect({
               nextRetryDelayInMilliseconds: context => getDelay(context.previousRetryCount)
           })
           .build();
   }
   ```

   Az `onreconnected` csak a megszakadás **utáni** csatlakozást jelzi, az elsőt nekünk kell kivárni:

   ```typescript
   // Addig próbálja, amíg nem sikerül. Az onConnected minden csatlakozás után lefut,
   // az elsőnél és a megszakadás utániaknál is.
   export async function start(
       connection: signalR.HubConnection, onConnected: () => Promise<void>): Promise<void> {
       connection.onreconnected(onConnected);
       // Az automatikus újracsatlakozás csak az első siker után él.
       for (let attempt = 0; ; attempt++) {
           try {
               await connection.start();
               break;
           } catch {
               await new Promise(resolve => setTimeout(resolve, getDelay(attempt)));
           }
       }
       await onConnected();
   }

   // 1, 2, 4 … legfeljebb 30 másodperc, és egy kis véletlen: a szerver
   // újraindítása után ne egyszerre jöjjön vissza minden nyitott oldal.
   function getDelay(attempt: number): number {
       return Math.min(30, 2 ** attempt) * 1000 * (0.5 + Math.random() / 2);
   }
   ```

4. A `Details.cshtml`-ben a szám saját elemet kap, mellé egy rejtett figyelmeztetés kerül:

   ```html
   <span id="freeSeats" data-workshop-id="@workshop.Id" aria-live="polite">@Model.FreeSeats</span>
   <span id="liveStatus" class="text-muted" hidden>(most nem frissül magától)</span>
   ```

   Az `aria-live` miatt a képernyőolvasó is felolvassa a változást.
5. A `Scripts/workshop-live.ts`, amelyet az oldal `Scripts` szakasza tölt be:

   ```typescript
   const connection = createConnection("/hubs/seats");
   let changes = 0;
   connection.on("SeatsChanged", (seats: number) => {
       changes++;
       show(seats);
   });
   connection.onreconnecting(() => { status.hidden = false; });

   await start(connection, async () => {
       const before = changes;
       const seats = await connection.invoke<number | null>("Watch", workshopId);
       // Ha a válaszra várva változás is érkezett, akkor az a frissebb.
       if (seats !== null && changes === before) {
           show(seats);
       }
       status.hidden = true;
   });
   ```

   A `changes` egy ritka esetet zár ki: a szerver kiolvassa a 10-et, közben valaki jelentkezik, kimegy a 9, és a `Watch` válasza csak **utána** ér ide. Nélküle a képernyőn a régi 10 maradna.

   A `show` kiírja a számot, az űrlap mezőjének `max` értékét is átírja, és nulla helynél letiltja a gombot. Ha az oldal betelt foglalkozással nyílt meg, és közben felszabadul egy hely, egy addig rejtett sor jelenik meg: „Felszabadult egy hely!”. A szerver ettől függetlenül ugyanúgy ellenőriz, ahogy a 10. fejezet óta mindig.

> **Figyeld meg: újracsatlakozáskor újra fel kell iratkozni.** A visszatérő böngésző a szerver szemében **új** kapcsolat, és nem tagja semelyik csoportnak. Aki csak a `withAutomaticReconnect`-et írja be, annak az oldala zöld, a kapcsolat él, és soha többé nem frissül semmi. Ezért van az `onConnected` a kétféle csatlakozás közös helyén. A `Watch` pedig nemcsak feliratkozik, hanem a mostani állást is visszaadja, így az is helyrejön, ami a szakadás alatt változott.

---

## 22.3 Mikor és mit küldjünk?

A jelentkezés a `BookingService`-ben születik, tehát onnan kell szólni. A szolgáltatás viszont eddig semmit sem tudott a webről, és ez így jó: a tesztjei böngésző és kapcsolat nélkül futnak.

**Működés:**

1. A `Services` mappában csak egy felület van, a szolgáltatás szavaival (`ILiveUpdates.cs`):

   ```csharp
   // A nyitott oldalak értesítése. Csak kényelem: ha elmarad,
   // az oldal újratöltése akkor is a valódi állapotot mutatja.
   public interface ILiveUpdates
   {
       Task SeatsChangedAsync(int workshopId);
       Task BookingArrivedAsync(int workshopId, string userId);
   }
   ```

2. A `Live/LiveUpdates.cs` valósítja meg. A hubon kívülről az `IHubContext` küld:

   ```csharp
   // Mindig a teljes számot küldjük, nem a különbséget: egy elveszett
   // vagy kétszer megjött üzenet így nem rontja el a többit.
   public async Task SeatsChangedAsync(int workshopId)
   {
       await TryAsync(async () =>
       {
           if (await queries.CountFreeSeatsAsync(workshopId) is int freeSeats)
           {
               await seatsHub.Clients.Group(SeatsHub.GroupOf(workshopId))
                   .SeatsChanged(freeSeats);
           }
       });
   }
   ```

   ```csharp
   // A jelentkezés már megvan: ha az értesítés vagy a hozzá való
   // lekérdezés nem sikerül, attól még ne legyen hibaoldal.
   private async Task TryAsync(Func<Task> send)
   {
       try
       {
           await send();
       }
       catch (Exception exception)
       {
           logger.LogWarning(exception, "Az élő értesítés nem ment ki");
       }
   }
   ```

   ```csharp
   builder.Services.AddScoped<ILiveUpdates, LiveUpdates>();
   ```

3. A `BookingService` a siker **után** hívja, a tranzakción kívül:

   ```csharp
   // Csak a véglegesítés után: amit kiküldtünk, azt nem lehet visszavonni.
   await live.SeatsChangedAsync(workshopId);
   await live.BookingArrivedAsync(workshopId, userId);
   ```

   A `CancelAsync` és a `WorkshopService.UpdateAsync` csak az elsőt: lemondásnál több hely lesz, szerkesztésnél a férőhely is változhat.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Két ablak ugyanazon a foglalkozáson, az egyikben jelentkezel | a másikban csökken a szám, kattintás nélkül |
| Másik foglalkozás ablaka | nem változik |
| Lemondod | a szám visszanő |
| F12, *Network*, *Socket* | egy `ws://…/hubs/seats` kapcsolat, a *Messages* fülön látod az üzeneteket |

> **Figyeld meg: levél vagy értesítés?** A 20.3-ban a levél az adatbázisba került, mert nem veszhet el. Az élő értesítés elveszhet: aki nincs az oldalon, annak nem is szól, és az újratöltés mindent pótol. A SignalR üzenete **legfeljebb egyszer** érkezik meg, senki nem őrzi meg. Amit a felhasználónak mindenképp meg kell tudnia, az ne csak itt menjen ki.

---

## 22.4 Értesítés a munkatársaknak

**Cél:** ha valaki jelentkezik, minden bejelentkezett munkatárs képernyőjének sarkában megjelenik, bármelyik oldalon jár.

**Működés:**

1. Ebben már név is van, ezért külön hub kell, zárral. A szerver küld, a böngésző nem hív semmit, így az osztály üres:

   ```csharp
   // Név van az üzenetben, ezért csak munkatárs csatlakozhat.
   [Authorize(Roles = RoleNames.Staff)]
   public class StaffHub : Hub<IStaffClient>
   {
   }
   ```

   ```csharp
   app.MapHub<StaffHub>("/hubs/staff");
   ```

2. Az üzenet a `BookingNotice` rekord: a foglalkozás azonosítója és címe, a jelentkező neve, a létszám. A `LiveUpdates` lekérdezi, és mindenkinek küldi, aki ezen a hubon van (`Clients.All`).
3. A `_Layout.cshtml` csak munkatársnak tölti be a `_StaffNotices.cshtml` részleges nézetet: egy Bootstrap *toast* mintája `<template>` elemben (14.3), és a `staff-live.ts`:

   ```typescript
   const connection = createConnection("/hubs/staff");
   connection.on("BookingArrived", (notice: BookingNotice) => {
       const copy = template.content.cloneNode(true) as DocumentFragment;
       // textContent: a nevet a látogató írta be, bármi lehet benne.
       find("[data-field=fullName]", copy).textContent = notice.fullName;
       find("[data-field=seats]", copy).textContent = String(notice.seats);
       const link = find<HTMLAnchorElement>("[data-field=workshopTitle]", copy);
       link.textContent = notice.workshopTitle;
       link.href = `/workshops/details/${notice.workshopId}`;
       find("#notices").append(copy);
   });
   ```

**Képernyőkép:**

<!-- kép: web_live -->
![A munkatárs oldala, a jobb alsó sarokban értesítés: Kiss Anna jelentkezett: Bögre festése, 2 fő](img/web_live.png)

**Ellenőrizd:** regisztrálj `<img src=x onerror=alert(1)>` névvel, és jelentkezz. A munkatárs sarkában a név betűről betűre látszik, kép és ablak nem jelenik meg.

> **Figyeld meg: miért nem csoport?** Egyetlen hubbal is menne: a munkatárs belép a `staff` csoportba. Csakhogy a hub metódusait **bárki** hívhatja, aki csatlakozott, nem csak a te szkripted. Egy `JoinStaff()` metódus jogosultság nélkül azt jelenti, hogy a konzolból bárki feliratkozik a jelentkezők nevére. A külön hub zárja egy helyen van, és nem lehet kifelejteni. A `SeatsHub.Watch` ezért sem kap semmit a számon kívül: amit kiad, azt az oldal úgyis mindenkinek megmutatja.

> **Figyeld meg: a jogot csak a kapcsolódáskor nézi.** Nyiss két lapot munkatársként, és az egyiken lépj ki. A másik, nyitva hagyott lap **továbbra is** megkapja a neveket, amíg be nem zárod. Ugyanígy az is, akitől közben elvették a szerepkört. A lejáró belépésre van beállítás (`CloseOnAuthenticationExpiration` a `MapHub` második paraméterében), az elvett szerepkörre nincs. Kényes adatnál ezért az üzenet csak annyi legyen: „új jelentkezés érkezett”, a részleteket pedig az oldal kérje le, ahol a jog minden alkalommal újra eldől.

---

## 22.5 Ami elromlik

**Próbáld ki:** nyiss meg egy foglalkozást, állítsd le az alkalmazást, módosítsd az adatbázisban a férőhelyet, és indítsd újra. Az oldalon előbb megjelenik a „most nem frissül magától”, aztán magától eltűnik, és a szám már az új.

Két dolog a korábbi fejezetekből is igazítást kér:

1. **A lassú kérések naplója (15.1).** A WebSocket egyetlen kérés, amely addig tart, amíg a lap nyitva van. A middleware minden bezárt lapnál „Lassú kérés: 1 200 000 ms” sort írna:

   ```csharp
   // Az élő kapcsolat percekig nyitva van, attól még nem lassú.
   bool isLive = context.GetEndpoint()?.Metadata.GetMetadata<HubMetadata>() is not null;
   if (elapsed > options.CurrentValue.SlowRequestMs && !isLive)
   ```

   A sor a `finally` ágba kerül, a `next` **után**. Ez a middleware az útválasztás előtt áll, ott a `GetEndpoint()` még `null`.

2. **A tartalombiztonsági szabály (19.5).** A `default-src 'self'` a saját címre menő WebSocketet is engedi, itt nem kell semmit bővíteni. Ha a hub másik gépen lenne, a `connect-src` szabályba kerülne a címe.

> **Jó tudni: a hub hívásait senki sem számolja.** A 19.2 sebességkorlátja a kérést látja, vagyis a csatlakozást, az utána jövő hívásokat nem. Egyetlen névtelen kapcsolatból tízezer `Watch` futott le fél percen belül, mindegyik egy adatbázis-lekérdezés. Nyilvános hubnál korlátozd, hányszor hívhat egy kapcsolat (számláló a `Context.Items`-ben), vagy tedd a választ egy-két másodpercre gyorsítótárba.

> **Jó tudni: idegen oldal is nyithat WebSocketet.** A böngésző a `fetch` válaszát nem adja oda egy másik oldal szkriptjének, a WebSocketre viszont ez a védelem nem vonatkozik. Ami megvéd: a belépési süti `SameSite=Lax`, ezért idegen oldalról nem megy el, és a `StaffHub` `401`-et ad. Kipróbáltuk: egy másik cím alól a `SeatsHub` megnyílt, a `StaffHub` nem. Ugyanannak a domainnek egy másik aldomainje vagy portja azonban **nem számít idegennek**. Ha ott más is futtat oldalt, sorold fel az engedett címeket: `app.UseWebSockets` és `AllowedOrigins`.

---

## 22.6 Mennyit bír, és mi lesz két szervernél?

**Mérve**, közzétett alkalmazással, egy gépen: kétezer nyitott kapcsolat 150 MB memóriát foglalt, és egy változás mind a kétezerhez 11 ezredmásodpercen belül eljutott. Egy kézművesháznak ez bőven elég. A nyitott kapcsolat nem foglal szálat, csak memóriát.

Két szervernél viszont a jelentkezés az egyiken történik, a néző pedig lehet, hogy a másikhoz csatlakozott. Az `IHubContext` csak a **saját** kapcsolatait ismeri. Kipróbáltuk két példánnyal: a másik szerver oldalán a szám nem mozdult. A megoldás egy közös üzenőfal (*backplane*), amelyen a példányok továbbadják egymásnak az üzeneteket. NuGet: `Microsoft.AspNetCore.SignalR.StackExchangeRedis` (10-es főverzió):

```csharp
builder.Services.AddSignalR().AddStackExchangeRedis("localhost:6379");
```

Ezzel a másik oldalon is változott. Még egy dolog kell hozzá: a terheléselosztó ugyanazt a böngészőt mindig ugyanahhoz a példányhoz küldje (*sticky session*), mert a kapcsolat több kérésből épül fel. A felhőben mindkettőt leveszi rólad az Azure SignalR Service.

> **Figyeld meg: a Redis is külső szolgáltatás.** Leállítottuk, és jelentkeztünk. A jelentkezés a `TryAsync` miatt sikerült, de az oldal **tíz másodpercig** töltött: a két üzenet egyenként öt másodpercig várt a kapcsolatra. Egy szervernél a küldés memóriában zajlik, ezért várhattunk rá. Redisszel már ez is a 20. fejezet háttérmunkájába való, vagy rövid időkorlát kell köré.

**A tesztekben:** a `BookingService` új függősége egy hamis `ILiveUpdates`, amely csak feljegyzi, mit hívtak rajta. A hubot valódi kliens próbálja (NuGet: `Microsoft.AspNetCore.SignalR.Client`, 10-es főverzió), amely a tesztszerver memóriájába küldi a kéréseit:

```csharp
.WithUrl(new Uri(factory.Server.BaseAddress, url), options =>
{
    // A tesztszervernek nincs portja: a kérések memóriában mennek.
    options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
    options.Transports = HttpTransportType.LongPolling;
```

A `LiveTests` négy dolgot néz: a változás a nézőkhöz jut el, a másik foglalkozás nézőihez nem, belépés nélkül a `StaffHub` `401`, munkatársként pedig megjön a név.

## Mi a hiba?

**A)** A számláló mindig 1. Miért?

```csharp
public class ChatHub : Hub
{
    private int messageCount;

    public async Task Send(string text)
    {
        messageCount++;
        await Clients.All.SendAsync("Received", text, messageCount);
    }
}
```

**B)** Néha olyan szabad hely jelenik meg, amely az adatbázisban sosem volt. Melyik sor van rossz helyen?

```csharp
context.Bookings.Add(booking);
await context.SaveChangesAsync();
await live.SeatsChangedAsync(workshopId, freeSeats - seats);
await transaction.CommitAsync();
```

**C)** A szerver újraindítása után a kapcsolat visszajön, de a szám többé nem változik. Mi maradt ki?

```typescript
await connection.start();
await connection.invoke("Watch", workshopId);
```

**D)** Egy jelentkező a nevével átvette az irányítást a munkatárs böngészője fölött. Hogyan?

```typescript
connection.on("BookingArrived", notice => {
    find("#notices").innerHTML += `<div class="toast show">${notice.fullName}</div>`;
});
```

**E)** Az oktató csak a saját foglalkozásának jelentkezőit láthatja. Mit írjon be a kíváncsi látogató a böngésző konzoljába?

```csharp
[Authorize]
public class AttendeesHub : Hub
{
    public Task Join(int workshopId)
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, $"attendees-{workshopId}");
    }
}
```

## Gyakorló feladatok

1. **A lista is éljen.** A foglalkozások listáján minden sor szabad helye frissüljön. Egy kapcsolat elég: a `Watch` kapjon egy tömböt. Mennyi azonosítót fogadj el egyszerre?
2. **„Ennyien nézik most.”** Számold a csoport tagjait (`OnDisconnectedAsync`). Hol tárolod a számot, és mi lesz vele két szervernél?
3. **Csak neked.** Ha megjön a fizetés (21.5), a vevő nyitott *Jelentkezéseim* oldala írja ki a „Fizetve” jelvényt. A `Clients.User(userId)` minden lapját eléri, bárhol lépett be.
4. **Nélküle.** Oldd meg a szabad helyeket SignalR nélkül, húsz másodpercenkénti `fetch`-csel, amely háttérben lévő lapnál megáll (`visibilitychange`). Hasonlítsd össze a kód hosszát.
5. **SSE.** A .NET 10 `TypedResults.ServerSentEvents` metódusával küldd a változásokat, a böngészőben `EventSource` fogadja. Mit veszítesz a SignalR-hez képest, és mit nyersz?
6. **Zárd be.** Ha a munkatárs kilép, a többi lapján is szakadjon meg a kapcsolat. Tipp: `Context.Abort()`, és egy szolgáltatás, amely tudja, kinek melyik kapcsolata él.

> **Interjún.** A „dolgoztál már valós idejű funkcióval?” kérdésnél a jó válasz azzal kezdődik, mikor **nem** kell. Utána három dolgot várnak: hogy az újracsatlakozás után pótolod, ami kimaradt, hogy a hub metódusát ugyanúgy véded, mint egy végpontot, és hogy tudod, miért nem elég két szervernél ugyanez a kód.

---

# 23 – Docker és kiadás

| | |
|---|---|
| **Témakör** | image, konténer, kötet; többlépcsős `Dockerfile`; `docker compose`; migrációk kiadáskor; adatvédelmi kulcsok; fordított proxy, HTTPS, továbbított fejlécek; böngészős teszt (Playwright); kiadás címkéből, visszaállás |
| **Előfeltétel** | 12., 16. és 19–22. fejezet |
| **Emlékeztető** | beállítások környezeti változóból: 12.3; GitHub Actions: 16.2; sebességkorlát: 19.2; élő kapcsolat: 22. |
| **Becsült idő** | 2 hét (kb. 9 óra) |
| **Mintakód** | [`samples/CH23`](samples/CH23): a fejezet végi állapot; innen indulsz: [`CH22`](samples/CH22) |

A 12. fejezetben mappát másoltál a szerverre, ahol már ott volt a futtatókörnyezet, az adatbázis és minden beállítás. Mire a harmadik szervert telepíted így, a három nem lesz egyforma. Ebben a fejezetben az egész rendszer leírása a repóba kerül, és egy paranccsal elindul bármelyik gépen.

**Olvasnivaló a fejezethez:** [Containerize a .NET app](https://learn.microsoft.com/dotnet/core/docker/build-container) és [Configure ASP.NET Core to work with proxy servers](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0) (Microsoft Learn, angolul).

**Kell hozzá:** Docker Desktop (Windowson WSL 2-vel). Az oktatási és a személyes használata ingyenes, nagyobb cégnél előfizetés kell hozzá.

> **Elmélet: mi van a dobozban?**
>
> | Fogalom | Mi ez? | Hasonlat |
> |---|---|---|
> | **image** | az alkalmazás és minden, ami a futásához kell; nem változik | osztály |
> | **konténer** | egy futó példány belőle, saját fájlrendszerrel és hálózattal | objektum |
> | **réteg** | az image egy lépésnyi változása; ami nem változott, azt nem kell újra építeni és letölteni | – |
> | **kötet** (*volume*) | mappa a konténeren kívül, túléli őt | adatbázis |
>
> A konténer nem virtuális gép: a gazdagép kernelét használja, ezért másodperc alatt indul. És ami a legfontosabb: **eldobható**. Frissíteni nem úgy kell, hogy belépsz és átírsz valamit, hanem az új image-ből új konténert indítasz, a régi pedig a benne lévő fájlokkal együtt megszűnik. Ez a fejezet nagyrészt arról szól, mit kell emiatt máshová tenni.

---

## 23.1 Az image

**Cél:** egyetlen fájl leírja, hogyan lesz a forráskódból futtatható image.

**Működés:**

1. A megoldás gyökerébe kerül a `.dockerignore`. Ami itt szerepel, azt a Docker meg sem kapja. A géped `obj` mappája Windowsra készült, a `.env`-ben pedig jelszavak lesznek:

   ```text
   **/bin
   **/obj
   **/App_Data
   **/wwwroot/dist
   .git
   .env
   ```

2. Mellé a `Dockerfile`. Minden `FROM` új lépcső, és a végén csak az utolsó marad meg:

   ```dockerfile
   # 1. Építés: itt van fordító, a kész image-be nem kerül bele.
   FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
   WORKDIR /src

   # Előbb csak a csomagok listája: amíg ez nem változik, a letöltés gyorsítótárból jön.
   COPY global.json Directory.Build.props ./
   COPY WorkshopWeb/WorkshopWeb.csproj WorkshopWeb/
   RUN dotnet restore WorkshopWeb --use-current-runtime

   COPY WorkshopWeb/ WorkshopWeb/

   # 2. Közzététel, csak erre a rendszerre.
   FROM build AS publish
   RUN dotnet publish WorkshopWeb --use-current-runtime --no-restore -c Release -o /app

   # 3. Az összes migráció egyetlen futtatható fájlban.
   FROM build AS bundle
   RUN dotnet tool install dotnet-ef --version 10.0.16 --tool-path /tools
   RUN /tools/dotnet-ef migrations bundle --project WorkshopWeb \
       --configuration Release --output /bundle/migrate

   # 4. Egyszer lefut, aztán kilép.
   FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrate
   WORKDIR /app
   COPY --from=bundle /bundle/migrate /src/WorkshopWeb/appsettings.json ./
   # Enélkül fejlesztői környezetben futna, és a mintaadatokat is feltöltené.
   ENV ASPNETCORE_ENVIRONMENT=Production
   USER $APP_UID
   ENTRYPOINT ["./migrate"]

   # 5. Ami élesben fut.
   FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS web
   WORKDIR /app
   COPY --from=publish /app ./
   # A kötet innen örökli a gazdáját: enélkül a rendszergazdáé lenne.
   RUN mkdir /data && chown $APP_UID /data
   USER $APP_UID
   ENTRYPOINT ["dotnet", "WorkshopWeb.dll"]
   ```

3. Próba: `docker build --target web -t korong-web .`

Amit a sorrend és a lépcsők adnak:

| Döntés | Miért? |
|---|---|
| `sdk` az építéshez, `aspnet` a futáshoz | a kész image-ben nincs fordító és forráskód: kisebb, és kevesebb benne a támadható dolog |
| külön `COPY` a projektfájlnak | ha csak egy `.cs` változik, a csomagokat nem tölti le újra |
| `USER $APP_UID` | az alkalmazás nem rendszergazdaként fut; a saját programfájljait sem tudja átírni |
| `ENTRYPOINT` tömbként | a leállító jel közvetlenül az alkalmazáshoz ér, és rendesen leáll |

> **Figyeld meg: ránéztél az image méretére?** Az első változatunkból kimaradt a `--use-current-runtime`, és minden működött. Az image 1,13 GB lett. Az SQL-kliens és a képkezelő (18.1) natív fájljai ugyanis minden rendszerre bekerülnek: Windowsra háromféle, Macre, tucatnyi Linuxra, 537 MB. A kapcsolóval 459 MB maradt, és ebből csak 87 MB a mi alkalmazásunk. Az image méretét ugyanúgy nézd meg, mint a lekérdezések számát: `docker images`, `docker history korong-web`.

> **Jó tudni: `Dockerfile` nélkül is megy.** A .NET SDK maga is tud image-et készíteni: `dotnet publish --os linux --arch x64 /t:PublishContainer`. Nálunk ugyanakkora lett. Egy alkalmazáshoz kényelmes, de a migrációk és a `/data` mappa miatt nekünk több beállítás kell, és a `Dockerfile`-t bármelyik nyelven dolgozó kolléga el tudja olvasni.

---

## 23.2 Az egész rendszer egy fájlban

**Cél:** `docker compose up`, és fut az adatbázis, a levelező, a proxy és az alkalmazás.

**Működés:**

1. A `compose.yaml` szolgáltatásokat ír le. A nevük egyben a gépnevük is: az alkalmazás a `db` címen éri el az adatbázist.

   ```yaml
   services:
     db:
       image: mcr.microsoft.com/mssql/server:2022-latest
       environment:
         ACCEPT_EULA: "Y"
         # Az alapértelmezett Developer kiadás élesben nem használható.
         MSSQL_PID: Express
         MSSQL_SA_PASSWORD: ${SA_PASSWORD}
         TZ: Europe/Budapest
       volumes:
         - db:/var/opt/mssql
       healthcheck:
         test: /opt/mssql-tools18/bin/sqlcmd -C -U sa -P "$$MSSQL_SA_PASSWORD" -Q "SELECT 1"
         interval: 5s
         retries: 20
       restart: unless-stopped

     migrate:
       image: ${IMAGE:-korong}-migrate:${VERSION:-dev}
       build:
         context: .
         target: migrate
       environment:
         ConnectionStrings__DefaultConnection: &connection >-
           Server=db;Database=Workshop;User Id=sa;Password=${SA_PASSWORD};TrustServerCertificate=True
       depends_on:
         db:
           condition: service_healthy
   ```

   A `depends_on` a lényeg: a migráció megvárja, amíg az adatbázis **válaszol**, nem csak elindul. Az alkalmazás pedig azt várja meg, hogy a migráció **sikerrel véget érjen**. Ha a migráció elbukik, az új változat el sem indul. Az Express kiadás ingyenes, adatbázisonként 10 GB-ig.
2. Az alkalmazás:

   ```yaml
     web:
       image: ${IMAGE:-korong}-web:${VERSION:-dev}
       build:
         context: .
         target: web
       environment:
         TZ: Europe/Budapest
         ASPNETCORE_FORWARDEDHEADERS_ENABLED: "true"
         ConnectionStrings__DefaultConnection: *connection
         Site__BaseUrl: https://${DOMAIN}
         Site__UploadFolder: /data/uploads
         Site__KeysFolder: /data/keys
         Mail__Host: ${MAIL_HOST:-mail}
         Mail__Port: ${MAIL_PORT:-2525}
         # Érték nélkül: csak akkor kerülnek a konténerbe, ha a .env megadja őket.
         Mail__From:
         Mail__User:
         Mail__Password:
         Staff__Email: ${STAFF_EMAIL}
         Staff__Password: ${STAFF_PASSWORD}
       volumes:
         - data:/data
       depends_on:
         migrate:
           condition: service_completed_successfully
       stop_grace_period: 35s
       restart: unless-stopped
   ```

3. A titkok a `.env` fájlban vannak a `compose.yaml` mellett. A `.gitignore`-ban a helye, a repóba egy `.env.example` kerül, kitalált értékekkel:

   ```text
   DOMAIN=localhost
   SA_PASSWORD=Csere1d-le-ezt
   STAFF_EMAIL=munkatars@example.com
   STAFF_PASSWORD=csereld2le
   ```

   Az `SA_PASSWORD` csak az üres kötet **első** indulásakor számít. Ha később írod át, az adatbázis a régi jelszóval megy tovább, a `healthcheck` az újjal kérdezi, és minden más hiába vár rá.
4. Próbához egy levelező is jár hozzá. Az `smtp4dev` minden levelet elfogad, és semmit nem küld tovább, hanem megmutatja a `http://localhost:5080` címen:

   ```yaml
     mail:
       image: rnwood/smtp4dev:v3
       environment:
         ServerOptions__Port: 2525
       ports:
         - 127.0.0.1:5080:80
   ```

   **A szerveren** a `.env`-be a szolgáltatód adatai kerülnek (`MAIL_HOST`, `MAIL_PORT`, `Mail__From`, `Mail__User`, `Mail__Password`). Ha elfelejted, az oldal hibátlanul működik, csak éppen minden levél a próbalevelezőben marad.

> **Figyeld meg: a mintaadat az éles adatbázisban.** Az első indításnál tizenhárom foglalkozás fogadott minket, pedig a 12.3 szerint a `UseSeeding` élesben nem fut. A **szkriptből** valóban kimarad. A migrációs csomag viszont magát az `UpdateDatabase`-t futtatja, és ha nem mondod meg neki a környezetet, **fejlesztőinek** hiszi magát. Két helyen javítottuk: a `Dockerfile`-ban ott az `ASPNETCORE_ENVIRONMENT=Production`, a `Program.cs`-ben pedig a feltöltés feltételes:
>
> ```csharp
> // Mintaadat csak a fejlesztő gépére kell.
> if (builder.Environment.IsDevelopment())
> {
>     options.UseSeeding((context, _) =>
>         SeedData.Fill((ApplicationDbContext)context));
> }
> ```
>
> Külön-külön egyik sem elég: a feltétel nélküli `UseSeeding` élesben is lefut, a környezet nélkül hagyott csomag pedig a feltételt is teljesíti.

> **Jó tudni: miért nem az alkalmazás migrál induláskor?** A `context.Database.Migrate()` a `Program.cs`-ben kényelmes, és egyetlen példánynál működik. De az alkalmazás felhasználójának ilyenkor táblát is szabad létrehoznia és törölnie, a hibás migráció az oldalt is magával rántja, és nincs pillanat, amikor a mentés elkészülhetne. Külön lépésként mindhárom megoldódik. Ugyanezért nem jó élesben a `sa` fiók: hozz létre egyet a migrációnak, és egy másikat, csak olvasási és írási joggal, az alkalmazásnak.

---

## 23.3 Ami nem veszhet el a konténerrel

| Mi? | Hová kerül? | Mi történik nélküle? |
|---|---|---|
| az adatbázis fájljai | `db` kötet | minden adat elvész |
| a feltöltött képek (18. fejezet) | `data` kötet, `/data/uploads` | frissítés után törött képek |
| az adatvédelmi kulcsok | `data` kötet, `/data/keys` | frissítés után mindenki kilép |
| a napló | a konzolra | – (24. fejezet) |

A harmadik a legtöbbeket meglepi. A belépési sütit, az antiforgery tokent és a jelszócsere hivatkozását az alkalmazás titkosítja, a kulcsait pedig alapból a felhasználó saját mappájába menti. A konténerben ez a mappa a konténerrel együtt megszűnik.

```csharp
// Konténerben a kulcsok a konténerrel együtt vesznének el, velük minden belépés.
if (builder.Configuration["Site:KeysFolder"] is string keysFolder)
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keysFolder));
}
```

**Ellenőrizd:** lépj be, tölts fel egy képet, majd `docker compose rm -sf web` és `docker compose up -d web`. Az új konténerben is be vagy lépve, és a kép is ott van. Vedd ki a `Site__KeysFolder` sort, és próbáld újra.

Két szervernél ugyanez a mappa közös kell hogy legyen: különben amit az egyik titkosít, azt a másik nem tudja elolvasni.

> **Figyeld meg: a `TZ` két helyen van.** A konténer órája alapból UTC szerint jár. Az emlékeztető (20.4) reggel nyolc helyett kilenckor vagy tízkor menne ki, és a már elkezdődött foglalkozásra még egy óráig lehetne jelentkezni. A 12.3 óta tudod azt is, hogy az adatbázis `GETDATE()`-je külön óra. Mindkét szolgáltatás megkapja az időzónát, és `docker compose exec web date` igazolja.

> **Jó tudni: a kötet nem mentés.** A gép leégésétől és egy hibás `DELETE`-től nem véd. Az adatbázis mentése a 24. fejezetben jön. A `docker compose down -v` pedig a köteteket is **törli**. A `-v`-t szerveren soha.

---

## 23.4 HTTPS és fordított proxy

**Cél:** a látogató `https` címen jöjjön, az alkalmazásnak pedig ne kelljen tanúsítvánnyal foglalkoznia.

> **Új elem: fordított proxy**
>
> A **fordított proxy** egy webszerver a tieid előtt: ő fogadja a kapcsolatot, kezeli a tanúsítványt, és továbbadja a kérést. Ugyanezt teszi az IIS, az nginx és a felhőszolgáltató terheléselosztója. Mi a **Caddy**-t használjuk, mert a tanúsítványt magától kéri és újítja meg.

**Működés:**

1. `Caddyfile` a gyökérben:

   ```text
   {$DOMAIN} {
   	encode
   	reverse_proxy web:8080 {
   		# Csere közben nem hibát ad, hanem megvárja az új konténert.
   		lb_try_duration 20s
   	}
   }
   ```

2. A szolgáltatás. Kifelé **csak** ez nyit portot, a `web` és a `db` szándékosan nem:

   ```yaml
     proxy:
       image: caddy:2-alpine
       environment:
         DOMAIN: ${DOMAIN}
       ports:
         - 80:80
         - 443:443
       volumes:
         - ./Caddyfile:/etc/caddy/Caddyfile:ro
         - caddy:/data
       depends_on:
         - web
       restart: unless-stopped

   volumes:
     db:
     data:
     caddy:
   ```

3. `docker compose up -d --build`, és nyisd meg a `https://localhost` címet. A `localhost`-hoz a Caddy saját tanúsítványt ad, ezért a böngésző figyelmeztet. Valódi domainnél a Let's Encrypt állítja ki, és nincs figyelmeztetés.

A proxy mögött az alkalmazás **minden** kérést a proxytól kap, `http`-n. A látogató valódi címét és a `https`-t két fejléc hozza: `X-Forwarded-For` és `X-Forwarded-Proto`. Az `ASPNETCORE_FORWARDEDHEADERS_ENABLED` erre tanítja meg.

**Mérve:** két külön gépről próbáltunk tizenkétszer belépni, a 19.2 percenként tíz kísérletes korlátja mellett.

| | „A” gép | „B” gép |
|---|---|---|
| továbbított fejlécekkel | 10 átmegy, 2 elutasítva | 10 átmegy, 2 elutasítva |
| nélkülük | 10 átmegy, 2 elutasítva | **mind a 12 elutasítva** |

Beállítás nélkül tehát egyetlen támadó az egész világot kizárja a belépésből, hiszen a korlát mindenkit a proxy címén tart számon. Hibaüzenet nincs, a naplóban sem.

> **Figyeld meg: kinek hisszük el a fejlécet?** Az `X-Forwarded-For` csak szöveg, bárki elküldheti. A proxyn át hiába hamisítottuk, a Caddy lecseréli a valódira. Amikor viszont a belső hálózatról **közvetlenül** a `web:8080` címet hívtuk, tizennégyből tizennégy belépési kísérlet átment, mindig új hamis címmel. Ez az egy sor ezért csak akkor biztonságos, ha az alkalmazás portja kívülről nem érhető el. A `web` alatt ezért nincs `ports`. Ha nem tudod ezt garantálni, sorold fel a megbízható proxykat (`ForwardedHeadersOptions`, `KnownProxies`).

---

## 23.5 Teszt valódi böngészővel

A 11. fejezet tesztjei a HTML-t nézik, a szkripteket senki. A 22. fejezet élő száma viszont csak akkor működik, ha a hub, a TypeScript, a tartalombiztonsági szabály és az oldal egyszerre jó.

**Működés:** NuGet a tesztprojektbe: `Microsoft.Playwright`. A böngészőt egyszer le kell tölteni: `pwsh WorkshopWeb.Tests/bin/Debug/net10.0/playwright.ps1 install chromium`.

1. A böngésző nem éri el a memóriában futó tesztszervert, neki valódi port kell. A .NET 10 `WebApplicationFactory`-ja ezt is tudja, a hamis levélküldő és a tesztadatbázis közben megmarad:

   ```csharp
   // A böngésző nem éri el a memóriában futó tesztszervert.
   Factory.UseKestrel(0);
   Factory.StartServer();
   playwright = await Playwright.CreateAsync();
   browser = await playwright.Chromium.LaunchAsync();
   ```

2. A teszt két ablakkal játssza el, amit a 22.3-ban kézzel tettél:

   ```csharp
   await visitor.GotoAsync(url);
   await visitor.GetByLabel("Hány fő?").FillAsync("2");
   await visitor.GetByRole(AriaRole.Button, new() { Name = "Jelentkezem" }).ClickAsync();

   await Assertions.Expect(visitor.GetByText("Sikerült, várunk!")).ToBeVisibleAsync();
   // Vár, amíg teljesül: nem kell találgatni, mennyi idő alatt ér oda.
   await Assertions.Expect(watcher.Locator("#freeSeats")).ToHaveTextAsync("3");
   ```

   A `GetByLabel` és a `GetByRole` úgy keres, ahogy az ember és a képernyőolvasó. Ha egy mezőnek nincs címkéje, a teszt sem találja meg.
3. A `BrowserTests` osztályon `[Trait("Category", "Browser")]` van, így külön is futtatható: `dotnet test --filter "Category!=Browser"` a gyors kör. A build-szerveren mind lefut, a 16.2 munkafolyamatába ehhez a tesztek elé egy lépés kerül:

   ```yaml
   - name: Böngésző a tesztekhez
     run: pwsh WorkshopWeb.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
   ```

> **Figyeld meg: miért csak egy ilyen teszt van?** Mert ez a leglassabb és a legtörékenyebb fajta: egy átírt felirat is eltöri. A szabályok tesztje ezredmásodperc, az oldalé tized-, a böngészőé több másodperc. Alul legyen sok, fölül kevés: ez a **tesztpiramis**. Böngészővel azt a két-három utat érdemes őrizni, amelynek a leállása pénzbe kerül. Nálunk ilyen a jelentkezés.

> **Jó tudni: Testcontainers.** Akinek nincs LocalDB-je, annak a teszt maga is indíthat SQL Servert. A `Testcontainers.MsSql` csomaggal ez két sor: egy `MsSqlBuilder`, és a `GetConnectionString()`. Nálunk kilenc másodperc volt, mire elindult, és a teszt végén magától eltűnik.

---

## 23.6 Kiadás

**Cél:** egy `v1.1.0` címkéből magától image lesz, a szerver két paranccsal frissül, és két paranccsal vissza is állítható.

**Működés:**

1. `.github/workflows/release.yml`. A 16.2 munkafolyamata minden pull requestet ellenőriz, ez csak a címkére indul:

   ```yaml
   name: Kiadás

   on:
     push:
       tags: ["v*"]

   permissions:
     contents: read
     packages: write

   env:
     # Csupa kisbetűvel: az image nevében nagybetű nem lehet.
     IMAGE: ghcr.io/felhasznalonev/korong

   jobs:
     images:
       runs-on: ubuntu-latest
       timeout-minutes: 20
       strategy:
         matrix:
           target: [web, migrate]

       steps:
         - uses: actions/checkout@v7

         - uses: docker/setup-buildx-action@v4

         - uses: docker/login-action@v4
           with:
             registry: ghcr.io
             username: ${{ github.actor }}
             password: ${{ secrets.GITHUB_TOKEN }}

         - uses: docker/build-push-action@v7
           with:
             context: .
             target: ${{ matrix.target }}
             push: true
             tags: ${{ env.IMAGE }}-${{ matrix.target }}:${{ github.ref_name }}
             cache-from: type=gha,scope=${{ matrix.target }}
             cache-to: type=gha,scope=${{ matrix.target }},mode=max
   ```

2. A szerveren **nincs forráskód**, csak három fájl: `compose.yaml`, `Caddyfile`, `.env`. Az utóbbiban két új sor: `IMAGE` és `VERSION`. Az image-ek privát repónál szintén privátok: a szerveren egyszer `docker login ghcr.io` kell, egy csak olvasásra jó tokennel.
3. Frissítés: írd át a `VERSION` értékét, aztán

   ```text
   docker compose pull
   docker compose run --rm migrate
   docker compose up -d --no-build --no-deps web
   ```

4. Visszaállás: a `VERSION` a régi értékre, és ugyanez, a középső sor nélkül.

**Mérve**, saját image-tárolóval: a `lb_try_duration` nélkül a csere közben tizenhét kérés kapott `502`-t. Vele egyetlen kérés sem hibázott, csak a legtürelmesebb látogató várt négy másodpercet.

> **Figyeld meg: miért nem elég egy `up -d`?** Az is lefuttatja a migrációt, csak rossz sorrendben: előbb leállítja a régi alkalmazást, aztán migrál, és csak a siker után indítja az újat. Jó migrációnál ez két másodperccel hosszabb várakozás. Hibásnál viszont az oldal `502`-t ad, amíg valaki közbe nem lép. A külön parancs hibája után a **régi változat zavartalanul megy tovább**, és van időd gondolkodni.

> **Elmélet: a visszaállás az adatbázison múlik.**
>
> Az image egy perc alatt visszacserélhető, a lefutott migráció nem. Ha az új változat **átnevezett** egy oszlopot, a régi kód az új adatbázissal azonnal elszáll. A migráció és a csere között ráadásul a régi kód fut az új adatbázissal, több példánynál pedig a kettő egyszerre. A szabály: minden migráció után az **előző** kód is működjön. Az átnevezés ezért három kiadás:
>
> | Kiadás | Migráció | Kód |
> |---|---|---|
> | 1. bővít | új oszlop; mindkettő üresen hagyható; az adat átmásolva | mindkettőbe ír; az újat olvassa, és ha üres, a régit |
> | 2. átáll | újabb átmásolás: a csere közben a régi kód még csak a régibe írt | csak az újat használja |
> | 3. szűkít | a régi oszlop törlése | – |
>
> A 2. lépésnél a régi tulajdonság kikerül a modellből, ezért az `Add-Migration` magától is ír egy `DropColumn` sort. Vedd ki belőle, és a 3. kiadásban tedd be kézzel egy üres migrációba. Ha a 2. kiadáshoz nem készül migráció, a csomag megáll: a modell és a migrációk eltérnek (`PendingModelChangesWarning`).
>
> A neve *expand and contract*. Új, üresen hagyható oszlophoz elég egy lépés, és a legtöbb migráció ilyen. Átnevezni, törölni, kötelezővé tenni: ehhez kell a három.

> **Figyeld meg: `latest` nincs.** Az image minden kiadásnál a verziószámát kapja, és azt a címkét többé senki nem mozdítja. Így a `docker compose ps` pontosan megmondja, mi fut, és van **mire** visszaállni. A `latest` csak annyit mond: „amit utoljára feltöltöttek”.

> **Jó tudni: hol fusson?** Egy bérelt Linux-gépen (VPS) ez a leírás elejétől végéig elég, havi néhány ezer forintból. A felhőben az Azure App Service vagy a Container Apps ugyanezt az image-et futtatja, az adatbázis pedig külön szolgáltatás, mentéssel együtt. A Kubernetesre akkor lesz szükség, amikor sok gépen sok alkalmazás fut, és van, aki csak ezzel foglalkozik. Interjún elég tudnod, mire való.

## Mi a hiba?

**A)** Egy vessző átírása után is minden csomagot újra letölt. Mit másolnál be előbb?

```dockerfile
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app
```

**B)** A tegnapi frissítés óta minden feltöltött kép törött. Mi hiányzik?

```yaml
web:
  image: korong-web:v1.1.0
  environment:
    Site__UploadFolder: /data/uploads
```

**C)** A legelső indításkor az alkalmazás nem éri el az adatbázist, és leáll. Másodszorra elindul. Mire nem várt?

```yaml
web:
  depends_on:
    - db
```

**D)** Egy lelkes kolléga megkönnyítette a hibakeresést. Mit nyitott ki vele?

```yaml
web:
  environment:
    ASPNETCORE_FORWARDEDHEADERS_ENABLED: "true"
  ports:
    - 8080:8080
db:
  ports:
    - 1433:1433
```

**E)** A jelszó két commit óta nincs a `Dockerfile`-ban, de aki letölti az image-et, mégis kiolvassa. Honnan?

```dockerfile
COPY .env ./
RUN ./setup.sh && rm .env
```

## Gyakorló feladatok

1. **Saját gépen elejétől végéig.** Indítsd el, állítsd be a munkatárs fiókját, jelentkezz látogatóként, és nézd meg a levelet az smtp4devben. Utána `docker compose down` (`-v` nélkül!) és `up`: mi maradt meg?
2. **Két fiók.** Írj egy SQL-szkriptet, amely az alkalmazásnak külön belépést ad, csak a `db_datareader` és a `db_datawriter` szerepkörrel. Mi az első dolog, ami így nem megy?
3. **Átnevezés három lépésben.** A `Workshop.Title` legyen `Name`. Írd meg a három kiadás migrációját, és minden lépés után futtasd az **előző** kódot is.
4. **Két példány.** Indíts két `web` konténert (`docker compose up -d --scale web=2`). Mi az, ami azonnal elromlik, és melyik fejezet mondta meg előre?
5. **Második böngészős teszt.** A munkatárs az API-s szerkesztőben (14.4) átír egy árat, és a listában az új érték jelenik meg.
6. **Próbakiadás.** Készíts egy `v0.1.0` címkét a saját repódban, és nézd végig a munkafolyamatot. Az image-et a GitHub-profilod *Packages* fülén találod.

> **Interjún.** A „hogyan kerül élesbe a kódod?” kérdésre egy út a válasz, nem egy eszköz neve: pull request, zöld tesztek, címke, image, migráció, csere. A második kérdés mindig ugyanaz: „és ha rossz?”. Itt számít, hogy tudod, miért nem elég visszatenni a régi image-et.

---

# 24 – Üzemeltetés: honnan tudod, hogy jól van?

| | |
|---|---|
| **Témakör** | állapotjelző végpontok; strukturált napló, azonosító a hibaoldaltól a naplósorig; nyomkövetés és mérőszámok (OpenTelemetry); riasztás; mentés és visszaállítási próba; mit tegyél, amikor baj van |
| **Előfeltétel** | 15. és 20–23. fejezet |
| **Emlékeztető** | naplózás: 8.3; saját middleware: 15.1; kimenő postaláda: 20.2; újrapróbálás: 21.2; compose: 23.2 |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH24`](samples/CH24): a fejezet végi állapot; innen indulsz: [`CH23`](samples/CH23) |

Az alkalmazás fut a szerveren, te pedig hazamentél. Este kilenckor betelik a lemez, elakadnak a levelek, vagy a lista tíz másodperc alatt jön be. Ki szól neked: a rendszered, vagy másnap egy dühös ügyfél? Ebben a fejezetben az alkalmazás megtanul magáról beszélni.

**Olvasnivaló a fejezethez:** [Health checks in ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0) és [.NET observability with OpenTelemetry](https://learn.microsoft.com/dotnet/core/diagnostics/observability-with-otel) (Microsoft Learn, angolul).

> **Elmélet: négy kérdés, négy eszköz**
>
> | Kérdés | Eszköz | Példa |
> |---|---|---|
> | Él? | állapotjelzés (*health check*) | `503`, mert nincs adatbázis |
> | Mi történt pontosan? | **napló** (*log*) | „14:02:11, Kiss Anna jelentkezése, hiba: …” |
> | Mennyi, milyen gyakran, mióta? | **mérőszám** (*metric*) | percenként 40 kérés, a leglassabb 5% 1,2 s |
> | Hol ment el az idő? | **nyomkövetés** (*trace*) | a 3,2 másodpercből 3,1 a külső szolgáltatás |
>
> Az utolsó három együtt a **megfigyelhetőség** (*observability*). A cél nem az, hogy minden meglegyen róla, hanem hogy egy olyan kérdésre is tudj válaszolni, amelyre előre nem gondoltál, és közben **ne kelljen új változatot kiadni**.

---

## 24.1 Állapotjelzés

**Cél:** egy cím, amelyet egy figyelő szolgáltatás percenként megkérdezhet, és amely nemet mond, ha baj van.

**Működés:** NuGet: `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` (10-es főverzió).

1. Az adatbázis ellenőrzése kész, a leveleké saját. A `Mail` mappába, `OutboxHealthCheck.cs`:

   ```csharp
   // Az oldal levelezőszerver nélkül is működik, ezért ez csak Degraded, nem Unhealthy.
   public class OutboxHealthCheck(ApplicationDbContext context, TimeProvider time) : IHealthCheck
   {
       private static readonly TimeSpan patience = TimeSpan.FromMinutes(15);

       public async Task<HealthCheckResult> CheckHealthAsync(
           HealthCheckContext healthContext, CancellationToken cancellationToken = default)
       {
           DateTime limit = time.GetLocalNow().DateTime - patience;
           // Ha a feladása óta elment egy másik levél, akkor a sor halad,
           // csak ezzel az eggyel van baj (például rossz a címe).
           bool isStuck = await context.OutboxMessages
               .Where(m => m.SentAt == null && m.Attempts < OutboxSender.MaxAttempts
                   && m.CreatedAt < limit)
               .AnyAsync(m => !context.OutboxMessages.Any(sent => sent.SentAt > m.CreatedAt),
                   cancellationToken);
           return isStuck
               ? HealthCheckResult.Degraded("Negyedórája vár egy levél, és azóta egy sem ment el.")
               : HealthCheckResult.Healthy();
       }
   }
   ```

2. Bejegyzés:

   ```csharp
   builder.Services.AddHealthChecks()
       .AddDbContextCheck<ApplicationDbContext>("database")
       .AddCheck<OutboxHealthCheck>("mail");
   // Az újrapróbálással együtt tizennyolc másodperc lenne, mire kimondja a nemet.
   builder.Services.Configure<HealthCheckServiceOptions>(options =>
   {
       foreach (HealthCheckRegistration check in options.Registrations)
       {
           check.Timeout = TimeSpan.FromSeconds(3);
       }
   });
   ```

3. Két végpont, mert két külön kérdés:

   ```csharp
   // Él-e a folyamat? Semmit nem vizsgál, csak válaszol.
   app.MapHealthChecks("/health/live", new() { Predicate = _ => false })
       .DisableHttpMetrics();
   // Ki tud-e szolgálni egy kérést? Az adatbázist és a leveleket is megnézi.
   app.MapHealthChecks("/health/ready").DisableHttpMetrics();
   ```

**Ellenőrizd:**

| Mit csinálsz? | `/health/ready` | `/health/live` |
|---|---|---|
| Minden fut | `200`, `Healthy` | `200`, `Healthy` |
| Rossz `Mail:Host`, és van negyedóránál régebbi levél | `200`, `Degraded` | `200`, `Healthy` |
| Jó levelező, egy elgépelt cím, közben a többi levél elmegy | `200`, `Healthy` | `200`, `Healthy` |
| `docker compose stop db` | `503`, `Unhealthy` | `200`, `Healthy` |

> **Figyeld meg: miért kell kettő?** Aki az élő-e kérdésére is az adatbázist nézi, az egy adatbázis-hiba közben az összes példányt újraindíttatja a környezettel. Az adatbázis ettől nem javul meg, viszont az újraindult alkalmazások egyszerre rohannak rá. Az újraindítás csak a **saját** bajunkon segít. A `ready` arra való, hogy a terheléselosztó máshová küldje a kérést, vagy valaki értesítést kapjon.

> **Figyeld meg: mit is kérdezünk a levelekről?** Az első változat azt nézte, van-e negyedóránál régebbi levél. Egyetlen elgépelt cím elég volt hozzá, hogy az oldal **örökre** `Degraded` legyen, miközben minden más levél másodpercek alatt kiment. Egy állapotjelzés akkor jó, ha arra felel, amit tudni akarsz: nem azt, hogy van-e baj egy levéllel, hanem hogy **áll-e a sor**.

> **Figyeld meg: a lassú nem.** Az első változatunk leállított adatbázis mellett 17,6 másodperc után válaszolt, mert a 21.6 újrapróbálása itt is dolgozik. A legtöbb figyelő szolgáltatás addigra feladja. Az időkorláttal 3 másodperc lett. A leállás utáni **legelső** kérdésnél még így is 14,6, mert a kapcsolat megnyitását nem minden szakaszában lehet megszakítani.

> **Jó tudni: mennyit áruljon el?** Alapból egyetlen szó a válasz, és ez így jó. Egy részletes JSON, benne a szerver nevével és a kivétel szövegével, a támadónak is hasznos. A részlet a naplóba kerül: az `Unhealthy` és a `Degraded` magától naplózódik.

---

## 24.2 Napló, amelyben keresni lehet

**Cél:** a „nem működött, ezt írta ki: `00-b8e1bd28…`” panaszból fél percen belül meglegyen a naplósor.

A 8.3 óta sablonnal naplózol: `"Új jelentkezés: foglalkozás {WorkshopId}, {Seats} fő"`. A konzolon ez csak szöveg. Ha viszont JSON megy ki, minden név külön mező lesz.

**Működés:**

1. `appsettings.Production.json`. Csak élesben olvassa, fejlesztés közben marad az olvasható alak:

   ```json
   {
     "Logging": {
       "LogLevel": {
         "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
       },
       "Console": {
         "FormatterName": "json",
         "FormatterOptions": {
           "IncludeScopes": true,
           "UseUtcTimestamp": true,
           "TimestampFormat": "yyyy-MM-ddTHH:mm:ss.fffZ"
         }
       }
     }
   }
   ```

2. Egy sor belőle, kicsit megnyesve:

   ```json
   {
     "Timestamp": "2026-12-25T11:33:47.043Z",
     "LogLevel": "Warning",
     "Category": "WorkshopWeb.Middleware.SlowRequestMiddleware",
     "State": { "Method": "GET", "Path": "/workshops/details/99999", "Elapsed": 505.4955 },
     "Scopes": [ { "TraceId": "b8e1bd2854908d764fa7ebf8c50a594a" } ]
   }
   ```

3. Keresés a szerveren, a `jq` paranccsal:

   ```text
   docker compose logs web --no-log-prefix | jq -R 'fromjson? | select(.LogLevel == "Error")'
   docker compose logs web --no-log-prefix | jq -R 'fromjson? | select(.State.Elapsed > 1000) | .State.Path'
   docker compose logs web --no-log-prefix | grep b8e1bd2854908d764fa7ebf8c50a594a
   ```

A harmadik a legfontosabb. A `TraceId`-t a keretrendszer adja minden kérésnek, és ugyanez áll a hibaoldalon az „Azonosító” középső részében (8.2): `00-b8e1bd28…-6d333875…-00`. Egy azonosítóval megvan **minden** sor, amelyet az a kérés írt, bármelyik osztályból.

A `-R` és a `fromjson?` azért kell, mert ha a folyamat összeomlik, a futtatókörnyezet sima szöveget ír (`Unhandled exception. …`). Nélkülük a `jq` ott megállna, és éppen az összeomlás utáni sorokat nem látnád. Ékezetes szóra se `grep`-pel keress: a JSON-ban `Lass\u00FA` áll.

> **Figyeld meg: a sablon nem összefűzés.** A `$"Új jelentkezés: {workshopId}"` ugyanúgy néz ki a konzolon, de a JSON-ban nincs `WorkshopId` mező, és minden sor más sablonnak számít. Nem lehet megszámolni, hányszor fordult elő. A kódelemző `CA2254` néven jelzi.

> **Figyeld meg: mi ne legyen benne?** Jelszó, süti, token, bankkártya: soha. Az e-mail-cím és a név személyes adat: a naplót hónapokig őrzöd, többen olvassák, és ha valaki a törlését kéri, a naplóból nem tudod kivenni. Az azonosító elég, abból az adatbázisban megvan, ki az. A cím is lehet kényes: a jelszócsere hivatkozása (20.5) tokent visz magával. Az a kérdőjel után áll, ezért a `Path` nem tartalmazza, a 24.3 nyomkövetése pedig magától kitakarja (`?token=Redacted`).

> **Jó tudni: mennyi ideig?** A Docker alapból korlát nélkül gyűjti a konzol kimenetét, amíg be nem telik a lemez. A `compose.yaml`-ben minden szolgáltatáshoz járjon egy `logging` szakasz: `max-size: 10m`, `max-file: 5`. Nagyobb rendszerben a napló egy közös helyre megy (Seq, Grafana Loki, Azure Monitor), ahol keresni is kényelmesebb.

---

## 24.3 Hol ment el az idő? Nyomkövetés

**Cél:** egy lassú oldalról meg tudd mondani, melyik lépése lassú, a kód módosítása nélkül.

> **Új elem: nyom és szakasz**
>
> Egy kérés teljes útja a **nyom** (*trace*), benne minden mért lépés egy **szakasz** (*span*): egy SQL-utasítás, egy külső hívás, egy levélküldés. A szakasznak van kezdete, hossza és szülője, így fa rajzolható belőle. A közös szabvány az **OpenTelemetry**: a kódod ezt beszéli, és hogy az adat az Azure-ba, a Grafanába vagy a saját gépedre megy, az csak egy cím a beállításokban.

**Működés:** NuGet: `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Exporter.OpenTelemetryProtocol`, és három mérőcsomag: `OpenTelemetry.Instrumentation.AspNetCore`, `.Http`, `.SqlClient`.

1. Új mappa: `Monitoring`. A `TelemetrySetup.cs` egy kiterjesztő metódus, hogy a `Program.cs` ne nőjön tovább. A közepe:

   ```csharp
   builder.Services.AddOpenTelemetry()
       .WithTracing(tracing => tracing
           .AddAspNetCoreInstrumentation(options =>
           {
               // Az állapotjelzés és a css, js, kép csak zaj lenne.
               options.Filter = context =>
                   !context.Request.Path.StartsWithSegments("/health")
                   && !Path.HasExtension(context.Request.Path);
               options.EnrichWithHttpResponse = (activity, response) =>
                   activity.DisplayName = GetActionName(response.HttpContext)
                       ?? activity.DisplayName;
           })
           .AddHttpClientInstrumentation()
           // A háttérmunkások lekérdezgetése is zaj: kérés nélkül nem érdekel.
           .AddSqlClientInstrumentation(options =>
               options.Filter = _ => Activity.Current is not null)
           .AddSource(AppTelemetry.Name))
       .WithMetrics(metrics => metrics
           .AddAspNetCoreInstrumentation()
           .AddHttpClientInstrumentation()
           .AddMeter(AppTelemetry.Name))
       .WithLogging()
       .UseOtlpExporter();
   ```

   Az elején egy feltétel: ha nincs `OTEL_EXPORTER_OTLP_ENDPOINT` beállítás, az egész kimarad.
2. A megjelenítő a compose-ban, és a `web` két új környezeti változója:

   ```yaml
     # Csak a gépről nézhető, és csak a memóriában tárol: újraindításkor üres.
     dashboard:
       image: mcr.microsoft.com/dotnet/aspire-dashboard:13.6.5
       environment:
         DOTNET_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS: "true"
       ports:
         - 127.0.0.1:18888:18888
   ```

   ```yaml
         OTEL_SERVICE_NAME: korong-web
         OTEL_EXPORTER_OTLP_ENDPOINT: http://dashboard:18889
   ```

3. `http://localhost:18888`, *Traces*. Válassz egy kérést.

**Képernyőkép:** egy foglalkozás oldala, miközben az árfolyam-szolgáltatás néma.

<!-- kép: web_trace -->
![A nyom fája: a kérés 3,21 másodperc, benne két SQL-utasítás 2 és 3 ezredmásodperccel, és három hibás HTTP-hívás, egyenként legfeljebb egy másodperc](img/web_trace.png)

Az adatbázis öt ezredmásodperc volt, a többi a három külső próba. Pontosan a 21.2 beállításai látszanak: egy másodperces időkorlát, két ismétlés, köztük növekvő szünet, és három másodpercnél vége. Aki ezt a képet látja, nem kezd indexet tenni a `Workshops` táblára.

> **Figyeld meg: az MVC-ben minden oldalnak ugyanaz a neve.** A mérőcsomag az útvonal **mintájáról** nevezi el a kérést, hogy a `/details/1` és a `/details/2` egy csoportba kerüljön. A hagyományos MVC-útvonalnál viszont ez minden oldalon `{controller=Home}/{action=Index}/{id?}`. Az első futásnál minden sor ezt a nevet viselte. A `GetActionName` a végpont adataiból kiolvassa a controller és az action nevét, és ebből `GET Workshops/Details` lesz. A mérőszámokhoz ugyanezt egy apró middleware teszi hozzá (`UseActionNameInMetrics`).

> **Jó tudni:** ez a megjelenítő jelszó nélkül fut, és bárkinek megmutatja az SQL-utasításokat. A `127.0.0.1` miatt csak a szerverről nyílik meg, kívülről SSH-alagúton át éred el: `ssh -L 18888:localhost:18888 szerver`. Fejlesztéshez és próbához való, élesben tartós tároló kell.

---

## 24.4 Mérőszám és riasztás

A keretrendszer sok mindent mér magától: kérések száma és hossza, belépések, elutasított kérések, nyitott kapcsolatok. Azt viszont nem tudja, hogy ma hányan **jelentkeztek**. Ha a szám keddről szerdára nullára esik, és egyetlen hiba sincs a naplóban, akkor is baj van: talán egy gomb tűnt el.

**Működés:**

1. `Monitoring/AppTelemetry.cs`:

   ```csharp
   // Amit csak mi tudunk megmérni: a keretrendszer a kérést látja, a jelentkezést nem.
   public static class AppTelemetry
   {
       public const string Name = "WorkshopWeb";

       private static readonly Meter meter = new(Name);

       public static readonly ActivitySource Source = new(Name);

       public static readonly Counter<int> Bookings =
           meter.CreateCounter<int>("korong.bookings", description: "Jelentkezések");
   ```

2. A `BookingService` egy sora, az eredménnyel címkézve:

   ```csharp
   AppTelemetry.Bookings.Add(1, new KeyValuePair<string, object?>("result", result));
   ```

3. Az `OutboxSender` saját szakaszt nyit, mert ott nincs kérés, amelyhez tartozna: `using Activity? activity = AppTelemetry.Source.StartActivity("Levélküldés");`. Ha senki nem figyel, az értéke `null`, és szinte semmibe nem kerül.
4. A hubok és az állapotjelző végpontok kimaradnak a válaszidőkből: `.DisableHttpMetrics()`. Nálunk az első grafikonon a leglassabb egy százalék tíz másodperc fölött volt, mert egy nyitva hagyott lap WebSocketje húsz perces „kérésnek” számított.

> **Elmélet: átlag helyett percentilis**
>
> Kilencvenkilenc kérés 50 ezredmásodperc, egy pedig 10 másodperc. Az átlag 150 ezredmásodperc: szép szám, amelyet **senki** nem tapasztalt. A **p95** azt mondja meg, mennyinél gyorsabb a kérések 95 százaléka. Aki tíz oldalt nyit meg, az nagyjából negyven százalék eséllyel belefut a leglassabb öt százalékba. Ezért a p95-öt és a p99-et nézd.

**Mire szóljon a riasztás?** Arra, amit a felhasználó érez, és amivel valakinek **most** dolga van:

| Riassz | Ne riassz |
|---|---|
| `/health/ready` két egymás utáni percben nem `200` | a processzor 80 százalékon |
| a kérések több mint 2 százaléka `5xx`, öt percen át | egyetlen kivétel a naplóban |
| a p95 a szokásos háromszorosa, tíz percen át | egy lassú kérés |
| `Degraded` fél órája: állnak a levelek | egy levél második próbája |
| a lemez 85 százalékon | – |

Az elsőhöz elég egy ingyenes külső figyelő, amely percenként lekéri a címet, és levelet vagy SMS-t küld. A negyedikhez a **szöveget** is néznie kell: a `Degraded` kódja is `200`, tehát azt állítsd be, hogy a válaszban a `Healthy` szót keresse. Fontos, hogy **kívülről** nézzen: ha a szerver áll, a rajta futó riasztás is áll.

> **Figyeld meg: a hamis riasztás ára.** Ha naponta tízszer csipog, és tízből kilencszer nincs teendő, két hét múlva a tizediket sem nézi meg senki. Minden riasztáshoz tartozzon egy mondat: mit csinál, aki megkapta. Ha nincs ilyen mondat, az nem riasztás, hanem egy grafikon.

---

## 24.5 Mentés, amelyet már visszaállítottál

**Cél:** egy hibás `DELETE` vagy egy elszállt lemez után legfeljebb egy nap adata vesszen el, és tudd, mennyi idő a visszatérés.

**Működés:**

1. `tools/backup.sh`. Az adatbázist maga az SQL Server menti, működés közben, összetartozó állapotban. A fájljait másolgatni futás közben nem szabad:

   ```bash
   #!/bin/sh
   # Mentés a szerveren: sh tools/backup.sh
   set -e
   cd "$(dirname "$0")/.."
   # A mentésben személyes adat és titok van: csak a tulajdonosa olvassa.
   umask 077
   stamp=$(date +%Y%m%d-%H%M)
   mkdir -p backup
   docker compose exec -T db bash -c '/opt/mssql-tools18/bin/sqlcmd -C -b -U sa \
       -P "$MSSQL_SA_PASSWORD" -Q "BACKUP DATABASE Workshop
       TO DISK = N'\''/var/opt/mssql/data/workshop.bak'\'' WITH INIT, CHECKSUM"'
   docker compose cp db:/var/opt/mssql/data/workshop.bak "backup/$stamp.bak"
   docker compose exec -T web tar -cz -C /data . > "backup/$stamp-data.tar.gz"
   cp .env "backup/$stamp.env"
   ```

   A második fájl a `data` kötet: a képek és az adatvédelmi kulcsok. Aki a kulcsokat megszerzi, az **belépési sütit gyárthat** bárki nevében, ezért kell az `umask`.
2. A `tools` mappa a 23.6 három fájlja mellé kerül a szerverre. Éjszakánként a `cron` indítja, a `backup` mappát pedig egy **másik gépre** vagy tárhelyre kell átmásolni. A saját lemezén lévő mentés a lemezzel együtt vész el. A mentés tele van személyes adattal: titkosítva utazzon, és néhány hét után törlődjön.
3. `tools/restore-check.sh`. Visszaállítja egy **másik** névre, megszámolja a sorokat, és eldobja:

   ```text
   sh tools/restore-check.sh backup/20261225-1136.bak
   ```
4. `tools/restore.sh`: az igazi visszaállítás, felülírja a mostani adatokat. A lépések sorrendje számít:

   | Lépés | Miért? |
   |---|---|
   | `up -d --wait db` | új gépen még az adatbázis sem fut |
   | `stop web` | nyitott kapcsolat mellett a `RESTORE` hibával megáll: „database is in use” |
   | `.bak` be a konténerbe, `RESTORE … WITH REPLACE` | – |
   | a `data` kötet kicsomagolása egy eldobható konténerrel | a `web` áll, `exec` nem megy |
   | `up -d --no-build` | a migráció pótolja, ami a mentés óta jött |

   ```text
   sh tools/restore.sh 20261225-1136
   ```

   Üres kötetekre, a próba adatbázisával 17 másodperc volt, amíg az oldal válaszolt.

> **Figyeld meg: a mentés addig csak remény, amíg vissza nem állítottad.** Hónapokig futó, minden éjjel sikeres mentésekről derül ki a baj napján, hogy üres fájlok, vagy nincs meg a jelszavuk. A próba negyedévente legyen naptárban, és mérd meg, mennyi idő alatt lesz belőle működő oldal. Két számot kérdeznek tőled: mennyi adat veszhet el (*RPO*), és mennyi ideig állhat az oldal (*RTO*). A mi válaszunk: egy nap, és ahány perc a próbán kijött.

---

## 24.6 Amikor baj van

Este kilenc, csörög a telefon. A sorrend számít:

1. **Állítsd meg a kárt.** Ha a mai kiadás óta rossz, vissza az előző verzióra (23.6). Ha adat romlik, karbantartás mód (15.3). Konténerben az `appsettings.json` nem írható át, ezért a `web` környezetébe kerül egy érték nélküli `Site__MaintenanceMode:` sor, és a `.env` kapcsolja: `Site__MaintenanceMode=true`, majd `docker compose up -d --no-build --no-deps web`. A hiba okát ráérsz utána megkeresni.
2. **Szólj.** Egy mondat az érintetteknek: mi nem megy, dolgozunk rajta, mikor jelentkezel legközelebb. Akkor is, ha még semmit nem tudsz.
3. **Mi változott?** Kiadás, beállítás, lejárt tanúsítvány, betelt lemez, egy külső szolgáltatás. A legtöbb hiba változás után jön.
4. **Szűkíts:** állapotjelzés, hibaarány, egy rossz kérés nyoma, a `TraceId` naplósorai. Egyszerre egy dolgot változtass, és írd fel, mikor mit.
5. **Utána írd le**, amíg friss: mi történt, mikor vettük észre, mitől lett jó, és mi az a **két** dolog, amitől legközelebb hamarabb észrevesszük, vagy meg sem történik.

> **Elmélet: hibáztatás nélkül**
>
> Az utólagos leírás (*postmortem*) azt kérdezi, hogyan engedte a **rendszer**, hogy ez megtörténjen, nem azt, ki volt. A „Peti rossz gépen adta ki a parancsot” mondattal nincs mit kezdeni. A „két ablak egyformán nézett ki, és a parancs nem kérdezett vissza” mondattal igen. Ahol a hibázót megszidják, ott a következő hibát eltitkolják.

> **Jó tudni: ha maga a folyamat beteg.** Nő a memória, vagy száz százalékon a processzor: a .NET saját eszközei élő folyamatból olvasnak. `dotnet-counters`: élő számok; `dotnet-trace`: mi fut éppen; `dotnet-dump`: a memória pillanatképe. A Visual Studio mindhárom fájlját megnyitja. A pillanatfelvételben jelszó és személyes adat is van, úgy vigyázz rá, mint a mentésre.

**A tesztekben:** a `HealthTests` egy húsz perce várakozó levelet tesz a táblába, és azt nézi, hogy a válasz `Degraded`, de még mindig `200`. Aztán mellé tesz egy frissen elküldöttet, és a válasz újra `Healthy`.

## Mi a hiba?

**A)** A figyelő szolgáltatás szerint minden rendben, közben az összes oldal hibát ad. Miért?

```csharp
app.MapGet("/health", () => "OK");
```

**B)** Hány jelentkezés volt ma a naplóban? Miért nem lehet rákeresni?

```csharp
logger.LogInformation($"Új jelentkezés: {workshopId}, {seats} fő");
```

**C)** A keresőfelület két nap után megtelt, és lassú. Melyik címke a hibás?

```csharp
AppTelemetry.Bookings.Add(1,
    new KeyValuePair<string, object?>("result", result),
    new KeyValuePair<string, object?>("user", userId));
```

**D)** Az adatvédelmi tisztviselő nem örült. Melyik két értéket vennéd ki?

```csharp
logger.LogWarning("Sikertelen belépés: {Email}, {Password}", form.Email, form.Password);
```

**E)** A mentés minden éjjel „sikeres”. Mit veszítesz, ha elvész a szerver?

```text
0 3 * * * docker compose exec -T db sqlcmd … "BACKUP DATABASE … TO DISK = '/var/opt/mssql/data/a.bak'"
```

## Gyakorló feladatok

1. **Harmadik ellenőrzés.** Legyen `Degraded`, ha a lemezen (`DriveInfo`) kevesebb mint 1 GB szabad hely van. Miért nem `Unhealthy`?
2. **Nyomozás.** Kérd meg a társad, hogy rontson el valamit a kódban egy `Task.Delay` vagy egy N+1 lekérdezés erejéig, és ne mondja meg, hol. Találd meg csak a nyomkövetésből.
3. **Összekötve.** A levélküldés szakasza ma különálló. Mentsd el az üzenettel a kérés azonosítóját (`Activity.Current?.Id`), és add meg szülőként a küldésnél. Ezután egy nyomban látszik a jelentkezés és a levele.
4. **Visszatérés.** `docker compose down -v`, és állítsd helyre az oldalt a mentésből, órával a kezedben. Hány perc volt, és mi hiányzott a leírásból?
5. **Riasztás.** Regisztrálj egy ingyenes figyelő szolgáltatásnál, és add meg neki a próbaoldalad `/health/ready` címét. Állítsd le az adatbázist. Mennyi idő múlva kaptál levelet?
6. **Írd meg.** Válassz egy hibát, amelyet ebben a félévben élesben vagy vizsgaremekben elkövettél, és írj róla fél oldalas postmortemet, nevek nélkül.

> **Interjún.** „Mesélj egy éles hibáról!” Ez szinte mindig előkerül, és nem a hiba érdekli őket. Azt figyelik, honnan tudtad meg, hogyan szűkítetted, mit tettél előbb, a javítást vagy a visszaállást, és mi lett más **utána**. Ha még nem volt éles rendszered, a 2. feladat története is jó válasz, ha őszintén elmondod, hogy az volt.

---

# 25 – Webáruház: kosár, belépés, rendelés

| | |
|---|---|
| **Témakör** | kosár sütiben és adatbázisban; egy interfész, két megvalósítás; összevonás belépéskor (`OnSignedIn`); készlet egyidejű vevőkkel; rendelés: a tétel másolat; kétszer elküldött űrlap |
| **Előfeltétel** | 9. és 10. fejezet; a teljes változathoz a 20. és a 21. |
| **Emlékeztető** | `UPDLOCK`, ketten egyszerre: 10.5; `InTransactionAsync`: 21.6; `Outbox`: 20.2; süti és `HttpOnly`: 9. fejezet |
| **Becsült idő** | 1 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH25`](samples/CH25): a fejezet végi állapot; innen indulsz: [`CH24`](samples/CH24) |

A kézművesház boltot nyit: agyag, fonal, szerszám. A vizsgaremekek közt is a webáruház a leggyakoribb, ezért ez a négy fejezet (25–28.) egymásra épül, és egy teljes vásárlást végigvisz: kosár, rendelés, fizetés, visszaigazolás PDF-ben, végül az, hogy mi lesz a régi adatokkal.

**Olvasnivaló a fejezethez:** [Session and state management](https://learn.microsoft.com/aspnet/core/fundamentals/app-state?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Ha csak az I. részt végezted el**
>
> A négy fejezet a 12. fejezet végi állapotra is ráépíthető, így is végigcsináltuk. Ami a II. részből ehhez a fejezethez kell:
>
> | Itt ezt látod | Honnan vedd, vagy mivel váltsd ki? |
> |---|---|
> | `ICurrentUser` | 17.3, két rövid fájl és két sor a `Program.cs`-ben |
> | `context.InTransactionAsync(…)` | 21.6, egyetlen fájl; újrapróbálás nélkül is működik |
> | `outbox.Add(…)` | 20. fejezet, vagy hagyd ki: a rendelés levél nélkül is teljes |
> | `Shop` mappa | lehet a `Services` mappában is, a névtér legyen egységes |
> | `CreateVisitorClientAsync(email)` a tesztekben | a 12. fejezet segédmetódusa egy nem kötelező paraméterrel, hogy ugyanaz a vevő egy másik böngészőből is beléphessen; a `Password` legyen `public` |

> **Elmélet: hol lakjon a kosár?**
>
> A látogató nem lép be azért, hogy válogasson. A kosarát mégis meg kell jegyezni két kérés között, és a HTTP nem emlékszik (4.2).
>
> | Hely | Előnye | Hátránya |
> |---|---|---|
> | `Session` | egyszerű | a szerver memóriájában van: húsz perc tétlenség vagy egy újraindítás, és üres |
> | süti, benne a tartalom | a szervernek nem kell tárolnia semmit | 4 KB, és a látogató átírhatja |
> | süti, benne csak egy azonosító | kicsi, a tartalom nem írható át | minden látogatónak sora lesz az adatbázisban, takarítani kell |
> | `localStorage` | nagy, a szervert nem terheli | csak JavaScripttel; az első oldalon a szerver még nem ismeri |
> | adatbázis, felhasználóhoz kötve | minden gépen ugyanaz a kosár | be kell lépni hozzá |
>
> A szokásos megoldás kettőt kever: **belépésig süti, belépés után adatbázis**, a kettő között pedig összevonás.

---

## 25.1 Termékek és készlet

**Cél:** a *Bolt* oldalon hat termék, a munkatársnak pedig egy lista, ahol a készletet is vezeti.

**Működés:**

1. A termék a legegyszerűbb osztályunk:

   ```csharp
   public int Price { get; set; }

   // Ennyi adható el még belőle.
   public int Stock { get; set; }
   ```

2. A `ShopController` és a `Bolt` oldal a 3. fejezet mintájára készül, a kategóriák helyett kártyákkal. Az `Admin` területen a `ProductsController` listája, felvétele és módosítása a 4. fejezeté. Az űrlapmodellben **nincs benne a készlet**.
3. A készlet saját, kis űrlapot kap a lista soraiban: nem az új értéket kéri, hanem a **változást**.

   ```csharp
   // Szállítmány jött, vagy selejt ment ki. false, ha mínuszba menne.
   public async Task<bool> ChangeStockAsync(int id, int change)
   {
       return await context.Products
           .Where(p => p.Id == id && p.Stock + change >= 0)
           .ExecuteUpdateAsync(set => set.SetProperty(
               p => p.Stock, p => p.Stock + change)) > 0;
   }
   ```

**Képernyőkép:**

<!-- kép: web_shop -->
![A Bolt oldal kártyákkal, fent a kosár jelvénye](img/web_shop.png)

> **Figyeld meg: miért nem lehet a készletet egyszerűen átírni?** A munkatárs megnyitja az űrlapot, tíz darabot lát. Kimegy a raktárba, közben elkel három. Visszajön, kijavítja a leírást, ment, és a készlet újra tíz. Három olyan darabot adtunk el, amely nincs. A 8.4 változatszáma ezt észrevenné, de itt minden vásárlás új változat, tehát napközben egyetlen módosítás sem menne át. A „+20 érkezett” viszont akkor is igaz marad, ha közben fogyott.

---

## 25.2 Kosár sütiben

**Cél:** a látogató belépés nélkül gyűjthessen, és a kosara akkor is meglegyen, ha közben becsukta a böngészőt.

**Működés:**

1. Új mappa: `Shop`. Először azt írjuk le, mit tud egy kosár, bárhol is lakjon:

   ```csharp
   // Hol van a kosár? A látogatóé sütiben, a bejelentkezett vevőé az adatbázisban.
   public interface ICartStore
   {
       // Kulcs: a termék azonosítója, érték: a darabszám.
       Task<Dictionary<int, int>> GetAsync();

       // A nulla darab kiveszi a terméket.
       Task SetAsync(int productId, int quantity);
   }
   ```

2. A `CookieCartStore` írása. A süti értéke JSON, például `{"3":1,"4":2}`:

   ```csharp
   Http.Response.Cookies.Append(CookieName, JsonSerializer.Serialize(items),
       new CookieOptions
       {
           MaxAge = lifetime,
           HttpOnly = true,
           Secure = Http.Request.IsHttps,
           SameSite = SameSiteMode.Lax,
           IsEssential = true
       });
   ```

   | Beállítás | Miért? |
   |---|---|
   | `MaxAge` | enélkül a böngésző bezárásáig él; nálunk hat óra, és minden módosítás újraindítja |
   | `HttpOnly` | JavaScriptből nem olvasható |
   | `Secure` | amit HTTPS-en adtunk, az titkosítatlanul nem megy vissza |
   | `SameSite` | idegen oldal űrlapjával nem utazik |
   | `IsEssential` | a süti a szolgáltatás része, a sütibeállítások nem tilthatják le |

3. Az olvasás gyanakvó. A süti a látogató gépén van, a fejlesztői eszközökben két kattintás átírni:

   ```csharp
   try
   {
       Dictionary<int, int>? items =
           JsonSerializer.Deserialize<Dictionary<int, int>>(text);
       return (items ?? [])
           .Where(item => item.Value is > 0 and <= CartService.MaxQuantity)
           .Take(MaxProducts)
           .ToDictionary();
   }
   catch (JsonException)
   {
       return [];
   }
   ```

4. A `CartService` a kosár tartalmát termékekkel egészíti ki. A név és az ár **mindig** az adatbázisból jön:

   ```csharp
   List<Product> products = await context.Products
       .Where(p => ids.Contains(p.Id))
       .OrderBy(p => p.Name)
       .ToListAsync();
   return products
       .Select(p => new CartLine(p.Id, p.Name, p.Price, items[p.Id], p.Stock))
       .ToList();
   ```

   Ha a sütiben nem létező termék van, ebből a lekérdezésből egyszerűen kimarad.
5. A `CartController` két művelete az `Add` és a `Set`. Mindkettő `POST`, átirányítással (4.2). A menüben a darabszámot a `CartBadgeViewComponent` írja ki (6.4).

**Képernyőkép:**

<!-- kép: web_cart -->
![A kosár: darabszám átírása, kivétel, végösszeg](img/web_cart.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Két termék a kosárba, böngésző bezár, újra megnyit | a kosár megvan |
| F12, *Application*, *Cookies*: a `cart` értéke | csak azonosítók és darabszámok |
| Átírod `{"3":-4,"4":1,"999":2}` értékre | egyetlen termék marad, a 4-es |
| Átírod arra, hogy `alma` | üres kosár, nem hibaoldal |

> **Figyeld meg: mi *ne* legyen a sütiben?** Az ár. Aki `"price":11900` helyett `1`-et ír, egy forintért vásárol, és a naplóban minden szabályosnak látszik. Az azonosítót és a darabszámot átírhatja, de azzal nem ér el többet, mint a *Kosárba* gombbal. Ezért nem is kell a sütit titkosítani vagy aláírni. Ha olyasmi kerülne bele, amit ő nem dönthet el (kedvezmény, ár), akkor az a hely nem a süti.

> **Jó tudni: kell-e hozzájárulás?** A kosár sütije a szolgáltatáshoz kell, amit a látogató maga kért a *Kosárba* gombbal. Az uniós adatvédelmi hatóságok közös [véleménye](https://datenschutz.hessen.de/sites/datenschutz.hessen.de/files/2022-11/wp_194.pdf) szerint ezért nem kell hozzá engedélyt kérni, ha a munkamenet végéig vagy néhány óráig él. Innen a hat óra. A statisztika és a hirdetés sütije más, azokhoz kell a hozzájárulás. A sütit az adatvédelmi oldalon így is említsd meg.

---

## 25.3 Ugyanaz a kosár az adatbázisban

**Cél:** aki belépett, annak a kosara a telefonján és az otthoni gépén is ugyanaz.

**Működés:**

1. A `CartItem` kapcsolótábla a `Booking` mintájára: `UserId`, `ProductId`, `Quantity`, a két kulcson egyedi index.
2. A `DatabaseCartStore` ugyanazt az interfészt valósítja meg. A módosítás előbb átírni próbál, és csak akkor szúr be, ha nem volt mit:

   ```csharp
   context.CartItems.Add(new CartItem
   {
       UserId = userId,
       ProductId = productId,
       Quantity = quantity
   });
   try
   {
       await context.SaveChangesAsync();
   }
   catch (DbUpdateException)
   {
       // Dupla kattintás: a másik kérés közben már beszúrta ezt a sort.
       context.ChangeTracker.Clear();
       await UpdateAsync(row, quantity);
   }
   ```

3. Ki melyiket kapja? Ezt egyetlen helyen döntjük el, a bejegyzésnél (`Shop/ShopSetup.cs`):

   ```csharp
   // Aki belépett, annak az adatbázisban van a kosara, a többieké sütiben.
   services.AddScoped<ICartStore>(provider =>
       provider.GetRequiredService<ICurrentUser>().Id is string userId
           ? new DatabaseCartStore(
               provider.GetRequiredService<ApplicationDbContext>(), userId)
           : provider.GetRequiredService<CookieCartStore>());
   ```

   A `Program.cs`-be egy sor kerül: `builder.Services.AddShop();`. A `CartService`-nek és a controllernek fogalma sincs, melyik kosárral dolgozik.

> **Elmélet: mire jó egy interfész, ha nem a tesztekhez kell?**
>
> A 13. fejezetben az interfész mögött mindig egy megvalósítás volt, és joggal kérdezhetted, mi értelme. Itt **egyszerre él kettő**, és kérésenként dől el, melyik kell. Interfész nélkül a kosár minden műveletében ott lenne az `if (User.Identity.IsAuthenticated)`, és amelyikből kimarad, ott eltűnik a kosár. Ez a *strategy* minta: a változó részt kiemeled egy típusba, és a választást egyszer írod meg.

---

## 25.4 Összevonás belépéskor

**Cél:** aki belépés nélkül válogatott, a belépés után is megtalálja, amit összegyűjtött. A régi, múlt heti kosara se vesszen el.

**A szabály:** ami mindkét kosárban szerepel, abból a **nagyobb** darabszám marad.

| Lehetőség | Mi a baj vele? |
|---|---|
| a látogatóé felülírja a régit | a múlt heti kosár szó nélkül eltűnik |
| a kettő összege | ha az összevonás kétszer fut le, minden megduplázódik |
| a nagyobbik | akárhányszor futhat, az eredmény ugyanaz |

**Működés:**

1. A `DatabaseCartStore` új metódusa:

   ```csharp
   foreach (int id in existingIds)
   {
       await SetAsync(id, Math.Max(guestItems[id], ownItems.GetValueOrDefault(id)));
   }
   ```

   Az `existingIds` a ma is létező termékek listája. A süti hatórás, és bárki beleírhat, tehát lehet benne olyan azonosító, amely nincs az adatbázisban.
2. Honnan hívjuk? A `Login` action kézenfekvő, csakhogy belépni a regisztráció, a kétlépcsős kód és a Google is beléptet. Négy hely, négy lehetőség kifelejteni. A süti kiadása viszont mindegyiknél közös, és a süti kezelője szól róla (`Shop/ShopSetup.cs`):

   ```csharp
   // Jelszó, kód, Google, regisztráció: minden belépés ezen megy át.
   // PostConfigure, mert az AddIdentity az egész Events-et lecseréli.
   services.PostConfigure<CookieAuthenticationOptions>(
       IdentityConstants.ApplicationScheme,
       options => options.Events.OnSignedIn = CartMerge.RunAsync);
   ```

3. A `CartMerge.RunAsync` kiolvassa a sütit, saját contexttel összevon, és a végén törli a sütit:

   ```csharp
   string userId = signIn.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;
   try
   {
       // Saját context: ha itt hiba van, ne ragadjon át a belépésre.
       await using AsyncServiceScope scope = services.CreateAsyncScope();
       ApplicationDbContext context =
           scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
       await new DatabaseCartStore(context, userId).MergeAsync(items);
       guestCart.Clear();
   }
   catch (Exception exception)
   {
       // A süti megmarad, a következő belépés újra megpróbálja.
       services.GetRequiredService<ILogger<CookieCartStore>>()
           .LogError(exception, "A kosár összevonása nem sikerült");
   }
   ```

   A felhasználó azonosítója a `signIn.Principal`-ban van. A `HttpContext.User` ebben a pillanatban még a látogató.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Látogatóként két termék, *Megrendelem* | belépés, majd a megrendelés oldala, mindkét termékkel |
| Belépés egy másik böngészőben | ugyanaz a kosár |
| Kilépés | a kosár üres: a közös gépen a következő ember ne lássa |
| Újra belépés | minden megvan |

> **Figyeld meg: a csendben eltűnő beállítás.** Az első változatban `ConfigureApplicationCookie` állt a `PostConfigure` helyén. Lefordult, elindult, és semmit nem csinált. Az `AddShop` ugyanis az `AddIdentity` **előtt** futott, az pedig a süti beállításai közt egy új `Events` objektumot tesz a régi helyére. A `PostConfigure` minden `Configure` után fut, ezért nem számít a sorrend. Az ilyen hibát ránézésre nem találod meg, a teszt viszont azonnal: „belépés után a kosár üres”.

> **Jó tudni: a hiba ne akassza meg a belépést.** A kosár fontos, de nem annyira, hogy miatta ne lehessen belépni. Ezért van az egész `try`-ban. Egy átírt sütivel ellenkező esetben valaki **kizárná saját magát**: minden belépése hibára futna, amíg a süti él.

---

## 25.5 A rendelés

**Cél:** a kosárból rendelés legyen. Tizenkét vevő se tudjon öt darabnál többet venni, a kétszer elküldött űrlapból egy rendelés készüljön, és senki ne fizessen többet, mint amennyit a gomb megnyomásakor látott.

**A szabályok:**

| Helyzet | Mi történjen? |
|---|---|
| nincs elég készlet valamelyikből | semmi ne változzon, a többi termék készlete sem |
| közben változott az ár vagy a kosár | mutasd meg újra, és döntsön |
| kétszer elküldött űrlap | egy rendelés |
| később átírt termékár vagy -név | a régi rendelés nem változik |

**Működés:**

1. A `Order` fejléc és az `OrderItem` tétel. A tételben másolat van a névből és az árból:

   ```csharp
   // Másolat: a rendelés akkor se változzon, ha a termék igen.
   [MaxLength(100)]
   public string ProductName { get; set; } = "";
   public int UnitPrice { get; set; }
   ```

   Ez nem hibás ismétlés, mert a kettő **mást jelent**: a termék ára az, amennyiért ma adjuk, a tételé az, amennyiért akkor eladtuk. A vevő és a termék felé is `Restrict` a törlés szabálya (10.2): amire rendelés hivatkozik, azt az adatbázis nem engedi törölni. `Add-Migration AddShop`, `Update-Database`.

2. Az `OrdersController` osztálya `[Authorize]`. A *Megrendelem* gomb a `/orders/create` címre visz, a látogató onnan a belépéshez kerül, és a `returnUrl` hozza vissza (9.2). Mire visszaér, a kosara már az adatbázisban van.
3. Az űrlap rejtett mezőben visszaküldi, **mennyit látott** a vevő (`ExpectedTotal`). Nem ebből számolunk, csak összehasonlítjuk azzal, amit mi számoltunk.
4. A lényeg az `OrderService`-ben van, egyetlen tranzakcióban. Az első lépés a kosár törlése:

   ```csharp
   // A kosár törlése az első lépés: a kétszer elküldött űrlap itt akad el.
   int removed = await context.CartItems
       .Where(i => i.UserId == userId)
       .ExecuteDeleteAsync();
   if (cart.Count == 0 || removed != cart.Count)
   {
       throw new OrderRejectedException(
           "A kosarad üres. Ha az előbb már elküldted, nézd meg a rendeléseidet.");
   }
   ```

   A második kérés itt megvárja, amíg az első tranzakciója véget ér, aztán nulla sort töröl.
5. Utána termékenként egy utasítás, amely ellenőriz is és levon is:

   ```csharp
   foreach (CartItem item in cart)
   {
       // Egyetlen utasítás ellenőriz és von le, nem fér közé másik vevő.
       int changed = await context.Products
           .Where(p => p.Id == item.ProductId && p.Stock >= item.Quantity)
           .ExecuteUpdateAsync(set => set.SetProperty(
               p => p.Stock, p => p.Stock - item.Quantity));
       if (changed == 0)
       {
           throw new OrderRejectedException(
               $"Ennyi már nincs belőle: {item.Product.Name}.");
       }
   }
   ```

6. Végül a rendelés a tételekkel és a visszaigazoló levél (`outbox.Add`), majd a mentés. A controller az `OrderRejectedException` szövegét az űrlap fölé írja, és a friss végösszeggel újra megmutatja.

**Képernyőkép:**

<!-- kép: web_checkout -->
![A megrendelés oldala: tételek, végösszeg, név és cím](img/web_checkout.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Rendelés, aztán a munkatárs átírja a termék árát | a rendelés oldalán a régi ár áll |
| A megrendelés oldalán állsz, másik lapon kiveszel egy terméket, elküldöd | „Közben változott a kosár”, az új végösszeggel |
| Elküldés után *Vissza*, és még egyszer elküldöd | „A kosarad üres…” |
| Másik felhasználó beírja a `/orders/details/1` címet | 404 |

> **Figyeld meg: miért kivétel, és miért nem `return`?** A 10. fejezetben a `BookAsync` elutasításkor visszatért egy értékkel. Ott addig semmit nem írtunk. Itt a harmadik terméknél derül ki, hogy nincs elég, és az első kettő készletét **már csökkentettük**. Az `InTransactionAsync` a rendes visszatérést sikernek veszi, és véglegesíti a félig kész munkát. A kivételnél a tranzakció véglegesítés nélkül zárul, és minden visszaáll, a kosár is. Próbáld ki: cseréld a `throw`-t `return -1;`-re, és a `Place_OneProductMissing_ChangesNothing` teszt piros lesz.

> **Figyeld meg: a zárolás sorrendje.** A kosár `OrderBy(i => i.ProductId)` szerint jön. Ha az egyik vevő előbb az agyagot, aztán a fonalat csökkenti, a másik pedig fordítva, mindketten a másikra várnak: ez a **holtpont** (*deadlock*). Az SQL Server néhány másodperc után az egyiket kilövi. Ha mindenki ugyanabban a sorrendben zárol, ilyen nem lehet. Véletlen sorrenddel a tizenkét vevős teszt tizenöt másodpercig állt, aztán elbukott. A rendezéssel egy másodperc alatt kész.

> **Jó tudni: amit a jog kér.** A távollevők közti szerződésekről szóló [45/2014. (II. 26.) Korm. rendelet](https://njt.jog.gov.hu/jogszabaly/2014-45-20-22) szerint a gombon egyértelműen szerepelnie kell, hogy fizetéssel jár (15. §). Enélkül a szerződés semmis. A sima „Küldés” tehát nem jó. A fogyasztó tizennégy napon belül indoklás nélkül elállhat (20. §), és 2026 nyara óta ehhez az oldalon is kell egy „elállás a szerződéstől” funkció (22. §). Vizsgaremekben nem várják el, de ha megemlíted, látszik, hogy utánanéztél.

---

## 25.6 Tesztek

Az új tesztek két fájlba kerülnek.

| Fájl | Mit bizonyít? |
|---|---|
| `OrderServiceTests` | másolt ár; hiányzó terméknél minden marad; átírt ár; tizenkét vevő öt darabra; kétszer elküldött űrlap |
| `CartTests` | látogató kosara; belépés után megmarad; nagyobb darabszám; elrontott sütik; idegen rendelés 404 |

Az elrontott süti tesztje a belépést is kipróbálja:

```csharp
[Theory]
[InlineData("ez nem json")]
[InlineData("{\"999999\":1}")]
[InlineData("{\"1\":-5,\"2\":100000}")]
public async Task TamperedCookie_IsIgnored(string cookie)
```

A kosárba tevéshez a teszt a regisztráció oldaláról veszi az antiforgery tokent. A token bármelyik oldalról jó, ugyanazt a sütit ellenőrzi.

## Mi a hiba?

**A)** A vevő egy forintért vett szövőkeretet. Hogyan?

```csharp
public record CartEntry(int ProductId, int Quantity, int Price);
```

```csharp
order.Items.Add(new OrderItem { ProductId = entry.ProductId, UnitPrice = entry.Price });
```

**B)** Egyes napokon mínusz kettő a készlet. Miért?

```csharp
if (product.Stock >= item.Quantity)
{
    product.Stock -= item.Quantity;
    await context.SaveChangesAsync();
}
```

**C)** Belépés után mindenkinek ugyanannyi van a kosár jelvényén. Mi történt?

```cshtml
<cache expires-after="TimeSpan.FromMinutes(1)">
    <vc:category-menu></vc:category-menu>
    <vc:cart-badge></vc:cart-badge>
</cache>
```

**D)** A tavalyi bevétel minden áremelésnél nő. Hol a hiba?

```csharp
int income = await context.OrderItems.SumAsync(i => i.Quantity * i.Product.Price);
```

**E)** Egy vevőnél két azonos rendelés van, fél másodperc különbséggel. Mit nem véd ki a kikapcsolt gomb?

```html
<button type="submit" onclick="this.disabled = true; this.form.submit();">Megrendelem</button>
```

## Gyakorló feladatok

1. **Termékoldal.** Készíts `/shop/details/3` oldalt, ahol a darabszám is megadható. Kép is lehet mellette (18. fejezet).
2. **Oldalfrissítés nélkül.** A *Kosárba* gomb `fetch`-csel működjön, és csak a jelvény frissüljön (14. fejezet).
3. **Tele a kosár.** Ötven különböző termék fölött a sütibe már nem kerül be az új, de az üzenet azt mondja, bekerült. Javítsd ki.
4. **Szólj, ha újra van.** Az elfogyott terméknél a vevő kérhessen értesítést. Amikor a munkatárs feltölti a készletet, menjen ki a levél, mindenkinek egyszer (20. fejezet).
5. **Összevonás kérdéssel.** Ha a két kosár eltér, kérdezd meg a vevőt, melyiket kéri. Hol tárolod addig a látogatóét?
6. **Szállítási díj.** 15 000 forint alatt 1490 forint. Hol számolod ki, hogy a kosár, a megrendelés és a rendelés is ugyanazt mutassa?

> **Interjún és vizsgán.** A webáruháznál két kérdés szinte biztos: „mi van, ha ketten egyszerre veszik meg az utolsót?” és „hol tárolod a kosarat?”. Az elsőre mutasd meg az egy utasításos levonást és a tizenkét vevős tesztet. A másodiknál ne csak a választást mondd el, hanem az okát is: mit nyertél vele, és mit adtál fel érte.

---

# 26 – Fizetés: próbaszolgáltató, PayPal, Google Pay

| | |
|---|---|
| **Témakör** | a fizetés menete átirányítással; „kérdezz vissza”; egyszerre egy nyitott fizetés; idempotens könyvelés; lemondás és készlet; `form-action`; PayPal és Google Pay a valóságban |
| **Előfeltétel** | 25. fejezet |
| **Emlékeztető** | `HttpClient` és időtúllépés: 21.1; webhook: 21.5; háttérmunkás: 20.3; `Content-Security-Policy`: 19.5 |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH26`](samples/CH26): a fejezet végi állapot; innen indulsz: [`CH25`](samples/CH25) |

A rendelésünk megvan, csak épp senki nem fizetett érte. Valódi fizetéshez szerződés, cég és bankszámla kell, a **menete** viszont ezek nélkül is felépíthető. Írunk egy saját próbaszolgáltatót: külön program, külön porton, saját fizetőoldallal. A bolt pontosan úgy beszél vele, ahogy a PayPallal vagy a Barionnal beszélne, a végén a csere egyetlen osztály.

**Olvasnivaló a fejezethez:** [Responsive web payment](https://docs.barion.com/Responsive_web_payment) (Barion, angolul). Egy magyar szolgáltató teljes leírása, ábrával.

> **Ha csak az I. részt végezted el**
>
> | Itt ezt látod | Honnan vedd, vagy mivel váltsd ki? |
> |---|---|
> | `BackgroundService`, `AddHttpClient` | 20.3 és 21.1, mindkettő magában is érthető |
> | `SiteOptions`, benne a `BaseUrl` | 15.2; elég belőle ez az egy tulajdonság, a `Site` szakaszhoz kötve |
> | `outbox.Add(…)` | mint a 25. fejezetben: kihagyható |
> | `form-action` a biztonsági fejlécben | 19.5; ha nincs meg nálad, a 26.3 utolsó lépése és a tesztje kimarad |

> **Elmélet: ki mit lát egy fizetésből?**
>
> | Lépés | Ki kinek? | Mi történik? |
> |---|---|---|
> | 1. | bolt szervere → szolgáltató szervere | „kérek egy fizetést 6490 forintról”; a válasz egy azonosító és egy cím |
> | 2. | bolt → böngésző | átirányítás a kapott címre |
> | 3. | böngésző ↔ szolgáltató | a vevő **ott** adja meg a kártyáját |
> | 4. | szolgáltató szervere → bolt szervere | „történt valami ezzel az azonosítóval” |
> | 5. | bolt szervere → szolgáltató szervere | „mi lett vele?”; csak ennek a válasznak hiszünk |
> | 6. | szolgáltató → böngésző → bolt | a vevő visszatér, vagy nem |
>
> A 4. és a 6. lépés sorrendje nem biztos, bármelyik elmaradhat, és mindkettő ismétlődhet. A jó kód mindegyiknél ugyanazt teszi: **megkérdezi** a szolgáltatót, és egyszer könyvel.

> **Elmélet: miért nem kérjük be mi a kártyaszámot?**
>
> Mert akkor a kártyatársaságok biztonsági szabványa (*PCI DSS*) ránk is teljes egészében vonatkozik. Átirányításnál a legrövidebb önellenőrző kérdőív elég, saját kártyaűrlapnál a leghosszabb ([összehasonlítás](https://stripe.com/resources/more/which-pci-saq-does-your-business-need)). Vizsgaremekbe se tegyél kártyaszám-mezőt, próbából sem. Valaki beírja az igazit, és onnantól az a te adatbázisodban van.

---

## 26.1 A próbaszolgáltató

**Cél:** egy külön program, amely fizetőoldalt mutat, és ugyanúgy viselkedik, mint egy igazi, csak pénz nem mozog.

**Működés:**

1. A kész fájl a [`data/test-pay.cs`](data/test-pay.cs), tedd a megoldás gyökerében egy `tools` mappába. A 21.5-ben már futtattunk projekt nélküli `.cs` fájlt, ez most egy egész webszerver:

   ```csharp
   #:sdk Microsoft.NET.Sdk.Web
   #:property PublishAot=false
   ```

2. Két végpont a boltnak, API-kulccsal: `POST /api/payments` indít, `GET /api/payments/{id}` megmondja az állapotot. Az indításnál van egy fontos sor:

   ```csharp
   // Ugyanaz a kulcs: ugyanaz a fizetés, nem egy második.
   TestPayment payment = payments.GetOrAdd(
       request.Key.ToString("N"), _ => new TestPayment(request));
   ```

3. Egy oldal a vevőnek, négy gombbal. Mindegyik egy-egy helyzet, amelyet a boltnak ki kell bírnia:

   | Gomb | Mit utánoz? |
   |---|---|
   | *Fizetek* | sima eset: értesítés, aztán visszairányítás |
   | *Fizetek, és bezárom az ablakot* | a vevő soha nem tér vissza |
   | *Nincs fedezet* | elutasított kártya |
   | *Vissza a boltba fizetés nélkül* | meggondolta magát, de a fizetés még nyitva van |

4. Az értesítésben csak az azonosító van, az eredmény nincs:

   ```csharp
   using FormUrlEncodedContent form = new([new("paymentId", id)]);
   using HttpResponseMessage response = await http.PostAsync(callbackUrl, form);
   ```

5. Indítás egy második terminálban, a megoldás gyökeréből:

   ```text
   dotnet run tools/test-pay.cs
   ```

**Képernyőkép:**

<!-- kép: web_test_pay -->
![A próbaszolgáltató fizetőoldala az összeggel és a négy gombbal](img/web_test_pay.png)

> **Jó tudni:** ez a program nem a bolt része, közzétenni nem kell. A memóriában tartja a fizetéseket. Ha újraindítod, a nyitott fizetéseidet nem ismeri többé, és `404`-et válaszol rájuk. Ezt a boltnak ki kell bírnia (26.4).

---

## 26.2 A fizetés mint adat

**Cél:** egy rendeléshez több próbálkozás is tartozhasson, de egyszerre csak egy legyen nyitva.

**Működés:**

1. Új tábla: `Payment`. Egy sor egy próbálkozás, nem egy rendelés.

   ```csharp
   // Újrahívásnál ebből tudja a szolgáltató, hogy ez ugyanaz a fizetés.
   public Guid Key { get; set; } = Guid.NewGuid();
   ```

   Mellette az összeg, az állapot (`Pending`, `Succeeded`, `Failed`), a szolgáltató azonosítója (`ProviderId`) és a fizetőoldal címe (`PageUrl`).
2. Az „egyszerre egy nyitott” szabályt az adatbázis őrzi, szűrt egyedi indexszel:

   ```csharp
   // Egy rendelésnek egyszerre legfeljebb egy nyitott fizetése lehet.
   modelBuilder.Entity<Payment>()
       .HasIndex(p => p.OrderId)
       .IsUnique()
       .HasFilter("[State] = 0");
   ```

   Sikertelen sor akárhány lehet, nyitott csak egy. MySQL-ben nincs szűrt index: ott egy `OpenOrderId` oszlop kell, amely lezáráskor `NULL` lesz.
3. A rendelés két új oszlopa a `PaidAt` és a `CancelledAt`. Az állapot ezekből következik, külön nem tároljuk:

   ```csharp
   public string Status => PaidAt is not null ? "Fizetve"
       : CancelledAt is not null ? "Lemondva"
       : "Fizetésre vár";
   ```

4. `Add-Migration AddPayments`, `Update-Database`.
5. Amit egy szolgáltatónak tudnia kell, az két metódus (`Payments/IPaymentProvider.cs`):

   ```csharp
   Task<StartedPayment> StartAsync(PaymentRequest request);
   ```

   ```csharp
   Task<PaymentResult> GetResultAsync(string providerId, bool canCharge);
   ```

   A `TestPayProvider` mindkettőt egy-egy `HttpClient`-hívással oldja meg. A `canCharge` olyan szolgáltatónál számít, ahol a vevő jóváhagyása és a terhelés két külön lépés (26.6).
6. Az API-kulcs a *User Secrets*-be kerül: `"Payments": { "ApiKey": "proba-kulcs" }`.

---

## 26.3 Indítás

**Cél:** a rendelés oldalán a *Fizetés* gomb a fizetőoldalra visz. Dupla kattintásból ne legyen két fizetés, és ha a szolgáltató nem elérhető, a rendelés akkor se vesszen el.

**Működés:**

1. A `PaymentService.StartAsync` a rendeléssel kezd, a tulajdonosával együtt keresve:

   ```csharp
   Order? order = await orderService.FindAsync(orderId, userId);
   if (order is null || !order.IsOpen)
   {
       return null;
   }
   ```

   Utána megnézi, van-e már nyitott fizetés. Ha van, **rákérdez**: lehet, hogy a vevő már fizetett, csak mi nem tudunk róla.
2. Ha nincs, a sorrend a lényeg:

   | Sorrend | Mi történik, ha félúton elakad? |
   |---|---|
   | előbb a szolgáltató, aztán a mentés | van egy élő fizetőoldal, amelyről a boltnak fogalma sincs |
   | előbb a saját sor, aztán a szolgáltató | a sor megvan, a következő kattintás ugyanazzal a kulccsal folytatja |

   ```csharp
   StartedPayment started = await provider.StartAsync(new PaymentRequest(
       payment.Key, orderId, payment.Amount,
       new Uri($"{site.Value.BaseUrl}/payments/return/{payment.Id}"),
       new Uri($"{site.Value.BaseUrl}/payments/callback")));
   ```

   Az összeg a mi adatbázisunkból jön, nem az űrlapról.
3. Dupla kattintásnál a második beszúrás az egyedi indexbe ütközik, és az elsőt folytatja:

   ```csharp
   catch (DbUpdateException)
   {
       // Dupla kattintás: a másik kérés közben már megnyitotta.
       context.ChangeTracker.Clear();
       return await FindOpenAsync(orderId);
   }
   ```

4. A `PaymentsController.Start` a kapott címre irányít (`Redirect(pageUrl)`). Ha a szolgáltató nem válaszol, a rendelés oldalára visz, érthető üzenettel.
5. Próbáld ki, és a gomb **nem csinál semmit**. A böngésző konzolján ez áll: *Sending form data to … violates the following Content Security Policy directive: "form-action …"*. A 19.5 szabálya az űrlap válaszában kapott **átirányításra** is vonatkozik. A fizetőoldalt fel kell venni:

   ```csharp
   // Az űrlap válaszának átirányítására is vonatkozik.
   "form-action 'self' https://accounts.google.com "
       + paymentPage.GetLeftPart(UriPartial.Authority)
   ```

   A cím a beállításokból jön (`Payments:PageOrigin`), mert élesben más, mint a próbánál.

**Képernyőkép:**

<!-- kép: web_order_pay -->
![A rendelés oldala: Fizetésre vár, Fizetés és Lemondom gomb](img/web_order_pay.png)

> **Figyeld meg: a tulajdonost az elején nézd.** Az első változatunk csak új fizetés nyitásakor ellenőrizte a vevőt. Ha a rendelésnek már volt nyitott fizetése, egy másik belépett vevő `POST /payments/start/5` kérését is az idegen fizetőoldalra vitte, ahol ott a rendelés száma és az összeg. A tesztünk zöld volt, mert előtte nem nyitott fizetést. A `Start_SomeoneElsesOrder_ReturnsNull` már nyit. A 10.4 lemondásának szabálya itt is áll (a 19. fejezet ezt nevezi IDOR-nak): mindig a tulajdonossal együtt kérdezz, és már az **első** lépésben.

> **Jó tudni: a visszatérő vevő be van-e lépve?** A szolgáltató egy sima átirányítással (`GET`) küldi vissza, ezzel a `SameSite=Lax` süti is jön, tehát igen. Van olyan szolgáltató, amely űrlappal, `POST`-tal küldi vissza. Azzal a süti **nem** jön, és a vevő a belépőoldalon találja magát, közvetlenül fizetés után. Ilyenkor a visszatérő oldal legyen névtelen, és irányítson tovább egy saját `GET` oldalra.

---

## 26.4 Könyvelés: kérdezz vissza

**Cél:** bárhonnan jön a hír, a rendelés pontosan egyszer legyen kifizetve, és csak akkor, ha a pénz tényleg megjött.

**Működés:**

1. Egyetlen metódus könyvel, a `CheckAsync`. Ezt hívja az értesítés, a visszatérő vevő, a *Fizetés* gomb, a lemondás és a háttérmunkás is.

   ```csharp
   PaymentResult result = await provider.GetResultAsync(providerId, canCharge);
   if (result.State != PaymentState.Pending)
   {
       await context.InTransactionAsync(() => TryBookAsync(payment, result));
   }
   ```

2. A könyvelés első utasítása dönti el, ki a gyorsabb:

   ```csharp
   int changed = await context.Payments
       .Where(p => p.Id == payment.Id && p.State == PaymentState.Pending)
       .ExecuteUpdateAsync(set => set.SetProperty(p => p.State, result.State));
   ```

   Aki nulla sort kap, annak nincs dolga: egy másik kérés megelőzte.
3. Aztán a rendelés, de csak ha az összeg egyezik, és közben nem mondták le:

   ```csharp
   int paid = result.Amount != payment.Amount ? 0 : await context.Orders
       .Where(o => o.Id == payment.OrderId
           && o.PaidAt == null && o.CancelledAt == null)
       .ExecuteUpdateAsync(set => set.SetProperty(o => o.PaidAt, DateTime.Now));
   ```

   Ha ez nulla sor, a pénz megjött, de nincs mire könyvelni. Ez `LogError`, mert embernek kell megnéznie. Siker esetén levél megy, ugyanabban a tranzakcióban (`outbox.Add`).
4. Az értesítés fogadása:

   ```csharp
   [HttpPost]
   [AllowAnonymous]
   [IgnoreAntiforgeryToken]
   public async Task<IActionResult> Callback(string? paymentId)
   {
       if (paymentId is null)
       {
           return BadRequest();
       }
       await paymentService.CheckAsync(paymentId);
       return Ok();
   }
   ```

   Nincs körülötte `try`–`catch`. Ha a visszakérdezés nem sikerül, 500-at válaszolunk, és a szolgáltató később újra szól.
5. A visszatérő oldal ugyanezt hívja, aztán a rendelés oldalára irányít. A címében a **mi** fizetésünk azonosítója van, és csak a saját fizetésének nézheti meg az eredményét.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Fizetés*, majd *Fizetek* | „Köszönjük, a fizetés megérkezett!”, állapot: Fizetve |
| *Fizetek, és bezárom az ablakot*, aztán a rendelés oldala | Fizetve, pedig nem tértél vissza |
| *Nincs fedezet*, aztán újra *Fizetés* | új fizetőoldal, új azonosítóval |
| *Vissza a boltba fizetés nélkül*, aztán újra *Fizetés* | ugyanaz a fizetőoldal |
| Beírod: `/payments/return/1`, más vevőként | 404 |
| A próbaszolgáltató nem fut, *Fizetés* | „A fizetés most nem indítható. A rendelésed megvan…” |
| A fizetőoldalnál tartasz, újraindítod a próbaszolgáltatót, aztán a rendelésnél újra *Fizetés* | új fizetőoldal |
| Más vevőként a nyitott fizetésű rendelésre: `POST /payments/start/5` | „Ezt a rendelést most nem lehet kifizetni.” |

> **Elmélet: aláírás vagy visszakérdezés?**
>
> A 21.5 webhookja aláírt üzenet volt, benne az eredménnyel. Itt az üzenet üres, csak annyit mond: „nézz rá”.
>
> | | Aláírt webhook (21.5) | Visszakérdezés (itt) |
> |---|---|---|
> | Kinek hiszünk? | aki a titkot ismeri | akinek a címét mi hívtuk |
> | Mi kell hozzá? | aláírás, időbélyeg, nyers törzs | egy plusz kérés |
> | Hamis üzenet | elutasítjuk | ártalmatlan: megkérdezzük, és kiderül |
> | Ki használja? | Stripe, SimplePay | [Barion](https://docs.barion.com/Callback_mechanism) |
>
> A visszakérdezést akkor is megírod, ha a szolgáltatód aláír. A visszatérő vevőnél és a háttérmunkásnál nincs aláírt üzenet, amelyre várhatnál.

> **Figyeld meg: a rossz eredmény is eredmény, a hiba nem az.** A `Failed` azt jelenti, hogy a szolgáltató **megmondta**: nem sikerült. Az időtúllépés azt, hogy **nem tudjuk**. Ha a kettőt összemosod, és hálózati hibánál `Failed`-et írsz be, a vevő újra fizet, pedig az első is sikerült. Ezért marad ilyenkor a sor `Pending`.
>
> A `404` viszont **válasz**: a szolgáltató elérhető, és nem ismeri a fizetést. Az első változatunk ezt is hálózati hibának vette. A próbaszolgáltató újraindítása után a rendelés beragadt: se fizetni, se lemondani nem lehetett, és a készlete sem jött vissza.
>
> ```csharp
> if (response.StatusCode == HttpStatusCode.NotFound)
> {
>     // Válaszolt, és nem ismeri: ez eredmény, nem hálózati hiba.
>     logger.LogWarning("Ismeretlen fizetés: {ProviderId}", providerId);
>     return new PaymentResult(PaymentState.Failed, 0);
> }
> ```
>
> A napló azért kell mellé, mert egy elírt `ApiUrl` is adhat `404`-et, és akkor minden fizetés ismeretlen.

---

## 26.5 Lemondás, és aki soha nem fizet

**Cél:** a rendelés levette a készletet. Aki nem fizet, annak a darabjai egy idő után kerüljenek vissza a polcra.

**Működés:**

1. Az `OrderService.CancelAsync` egyetlen tranzakció. Először a rendelés, feltétellel, aztán a készlet:

   ```csharp
   int changed = await context.Orders
       .Where(o => o.Id == id && o.PaidAt == null && o.CancelledAt == null)
       .ExecuteUpdateAsync(set => set.SetProperty(o => o.CancelledAt, DateTime.Now));
   if (changed == 0)
   {
       return false;
   }
   ```

   A második kattintás itt megáll, a készlet csak egyszer nő.
2. A `PaymentService.CancelOrderAsync` előtte rákérdez a nyitott fizetésre. Ha épp most jött meg a pénz, a rendelés kifizetett lesz, és a lemondás elutasítva.
3. Az `UnpaidOrderWorker` a 20.3 mintájára percenként lefut, és lemondja azt a kifizetetlen rendelést, amellyel fél órája nem történt semmi:

   ```csharp
   && o.CreatedAt < idleSince
   && !context.Payments.Any(p => p.OrderId == o.Id
       && p.StartedAt >= idleSince))
   ```

   A második feltétel nélkül annak, aki a 29. percben kattint a *Fizetés*-re, a 30.-ban lemondanánk a rendelését, miközben a kártyáját írja be. A türelmi idő beállítás (`Payments:PatienceMinutes`), mert **hosszabbnak** kell lennie, mint ameddig a szolgáltató fizetőoldala él.
4. Ha a szolgáltató nem elérhető, a munkás nem mond le semmit:

   ```csharp
   catch (Exception exception) when (IsOffline(exception))
   {
       // Ha a szolgáltató nem elérhető, nem tudjuk, fizetett-e. Várunk.
       logger.LogWarning(exception, "Nem ellenőrizhető rendelés: {Id}", id);
   }
   ```

> **Figyeld meg: a nyitva felejtett fizetőoldal.** Lemondod a rendelést, de egy másik lapon még ott a fizetőoldal, és rákattintasz: *Fizetek*. A pénz elmegy, a rendelés lemondva. Próbáld ki: a bolt ezt írja, „A pénz megérkezett, de a rendelésre nem könyvelhető”, a naplóban pedig ott a hiba. Rendes szolgáltatónál a lemondás a fizetést is lezárja, és van visszatérítés (*refund*) is. Ezt is meg kell írni, mielőtt valódi pénz jön (3. feladat).

---

## 26.6 PayPal: ugyanez, igazi szolgáltatóval

**Cél:** lásd, mennyit kell átírni, ha valódi szolgáltató jön.

A PayPalnak van **sandbox** nevű próbavilága: külön cím, külön fiókok, játékpénz. A [fejlesztői oldalon](https://developer.paypal.com/platforms/create-account/) egy sima fiókkal is elérhető, és kapsz hozzá egy eladó és egy vevő próbafiókot.

| Lépés | Nálunk | A PayPalnál |
|---|---|---|
| belépés | API-kulcs fejlécben | `POST /v1/oauth2/token`, azonosító és titok, a válasz egy néhány óráig érvényes token |
| indítás | `POST /api/payments` | `POST /v2/checkout/orders`, `intent: "CAPTURE"` |
| ismétlés elleni kulcs | `key` a törzsben | `PayPal-Request-Id` fejléc |
| hová küldjük a vevőt? | `pageUrl` | a `links` közt a `payer-action` nevű |
| mi lett vele? | `GET /api/payments/{id}` | `GET /v2/checkout/orders/{id}` |
| terhelés | nincs külön | `POST /v2/checkout/orders/{id}/capture` |
| meddig él? | amíg a program fut | [három óráig](https://developer.paypal.com/whats-an-order) |

Az igazi különbség a terhelés. A PayPalnál a vevő **jóváhagy**, a pénz pedig csak akkor mozdul, amikor a bolt kéri. A `PayPalProvider` ezt az állapotkérdezésbe teszi:

```csharp
if (GetStatus(order) != "APPROVED" || !canCharge)
{
    return ToResult(order);
}
// A vevő jóváhagyta, de a pénz csak ettől a hívástól mozdul.
using JsonDocument captured = await SendAsync(
    HttpMethod.Post, $"{url}/capture", $"capture-{providerId}", new { });
return ToResult(captured);
```

A kérdezés itt tehát pénzt is mozgathat, ezért a hívó mondja meg, szabad-e. Lemondott rendelésnél soha:

```csharp
// Lemondott rendelésre már nem kérünk pénzt.
canCharge = canCharge && payment.Order.CancelledAt is null;
```

| Ki kérdez? | Terhelhet? | Miért? |
|---|---|---|
| a visszatérő vevő, az értesítés | igen | jóváhagyta, és vár a csomagra |
| a *Lemondom* gomb | nem | épp most mondja, hogy nem kéri |
| a háttérmunkás | igen | jóváhagyta, csak becsukta az ablakot |

A `PaymentService`, a controller és a háttérmunkás egyetlen sora sem változik. A cserét a `Payments/PaymentSetup.cs`-ben egy típusnév végzi, a beállításokban pedig az új címek és a kulcs, `azonosító:titok` alakban.

| Beállítás | Sandbox értéke |
|---|---|
| `Payments:ApiUrl` | `https://api-m.sandbox.paypal.com/` |
| `Payments:PageOrigin` | `https://www.sandbox.paypal.com` |
| `Payments:PatienceMinutes` | `200`, mert három óránál több kell |

A forint a PayPalnál [tizedesjegy nélküli](https://developer.paypal.com/reference/currency-codes.md), ezért megy el `"6490"`, és nem `"6490.00"`. A dollárnál és az eurónál két tizedes kell.

> **Ezt még próbáld ki a sandboxban.** Az osztály a PayPal [leírása](https://developer.paypal.com/api/rest/integration/orders-api/api-use-cases/standard/) alapján készült, és a tesztek kitalált válaszokkal ellenőrzik. Valódi sandbox-fiókkal ez a kód nem futott. A hibás ágakat (elutasított kártya, lejárt jóváhagyás) ott nézd végig, mielőtt rábízol valamit. A leírás például nem mondja meg, mit válaszol a PayPal egy három óránál régebbi megrendelésre.

> **Jó tudni: hazai szolgáltatók.** Itthon a SimplePay és a Barion a legelterjedtebb. Mindkettőnek van próbakörnyezete, és mindkettő átirányít, tehát a fenti hat lépés rájuk is illik. A Barion értesítésére [tizenöt másodpercen belül](https://docs.barion.com/Callback_mechanism) kell válaszolni, különben néhányszor újra megpróbálja.

---

## 26.7 Google Pay: tárca, nem szolgáltató

A Google Pay félrevezető név: **nem** ő szedi be a pénzt. A telefonban tárolt kártyát adja át, titkosítva, egy fizetési szolgáltatónak. A „PayPal vagy Google Pay” ezért nem választás: a Google Pay gomb mögött mindig áll valaki (SimplePay, Barion, Stripe).

| Lépés | Mi történik? |
|---|---|
| 1. | az oldal betölti a Google szkriptjét, és megkérdezi: tud-e ez a böngésző fizetni? |
| 2. | a vevő a gombra kattint, és kiválasztja a kártyáját |
| 3. | az oldal kap egy **titkosított** csomagot; mi nem tudjuk elolvasni |
| 4. | a csomagot a szerverünk továbbadja a szolgáltatónak, az összeggel együtt |
| 5. | a szolgáltató terhel, és onnantól minden ugyanaz, mint a 26.4-ben |

A böngészős rész a Google [oktatóanyaga](https://codelabs.developers.google.com/codelabs/gpay-web-101) szerint, próbakörnyezetben:

```text
const client = new google.payments.api.PaymentsClient({ environment: 'TEST' });

tokenizationSpecification: {
    type: 'PAYMENT_GATEWAY',
    parameters: {
        gateway: 'example',
        gatewayMerchantId: 'exampleGatewayMerchantId'
    }
}

const data = await client.loadPaymentData(request);
const token = data.paymentMethodData.tokenizationData.token;
```

A `TEST` környezet regisztráció nélkül is ad csomagot, de azt senki nem tudja beváltani. A gomb tehát megmutatható, a fizetés vége nem. Élesben a `gateway` a szolgáltatód neve, és a Google-nél is regisztrálni kell a boltot. Ha a szolgáltatód fizetőoldalára irányítasz át, a Google Pay gomb többnyire **ott** jelenik meg, és neked nincs vele dolgod. Kis boltnak ez a jó út.

---

## 26.8 Tesztek

| Fájl | Mit bizonyít? |
|---|---|
| `PaymentServiceTests` | négy egyidejű értesítés, egy könyvelés; rossz összeg; négy kattintás, egy fizetés; sikertelen után új; más rendelése; elfelejtett rendelés készlete; épp most fizető vevő; lemondás után nincs terhelés; elérhetetlen szolgáltató |
| `TestPayProviderTests` | ismeretlen fizetés: sikertelen; hibás szerver: nem tudjuk |
| `PaymentPageTests` | értesítés süti nélkül; azonosító nélkül `400`; a „sikerült” állítás nem elég; a `form-action` engedi az átirányítást |
| `PayPalProviderTests` | egész forint, kulcs a fejlécben, terhelés csak jóváhagyás után, és csak ha szabad |

A tesztekben a szolgáltató helyén a `FakePaymentProvider` áll, és a teszt dönti el, mi lesz a fizetéssel:

```csharp
provider.Finish(providerId, PaymentState.Succeeded, amount: 1);
```

Az igazi próbaszolgáltatóval böngészőből kattintottuk végig ugyanezt. A kettő mást talál meg: a CSP hibáját például egyetlen szervertesztünk sem jelezte, amíg külön nem írtunk rá egyet.

## Mi a hiba?

**A)** Ezzel a boltból bárki ingyen vásárolhat. Hogyan?

```csharp
public async Task<IActionResult> Success(int orderId)
{
    await orderService.MarkPaidAsync(orderId);
    return View();
}
```

**B)** Időnként egy vevőtől kétszer vonják le a pénzt. Mikor?

```csharp
catch (TaskCanceledException)
{
    payment.State = PaymentState.Failed;
    await context.SaveChangesAsync();
}
```

**C)** A szolgáltató naponta ötvenszer küldi ugyanazt az értesítést. Miért?

```csharp
[HttpPost]
public async Task<IActionResult> Callback(string paymentId)
```

**D)** A vevő 6490 forint helyett 1 forintot fizetett. Hol írta át?

```cshtml
<input type="hidden" name="amount" value="@Model.Total">
```

**E)** Két vevő fizetett, de csak egynek van készlet. A rendelés csak fizetés után vonja le. Mi a baj a sorrenddel, és mi a másik sorrend hátránya?

## Gyakorló feladatok

1. **Fizetések listája.** A munkatárs lássa az összes fizetést, a nem könyvelteket felül, pirossal.
2. **Lejárat.** A próbaszolgáltató fizetőoldala húsz perc után járjon le (`Failed`). Mi történik a boltban, ha a vevő ezután kattint?
3. **Visszatérítés.** Vegyél fel egy `RefundAsync` metódust az interfészbe és egy végpontot a próbaszolgáltatóba. A lemondott, de kifizetett rendelés pénze menjen vissza. Mi legyen, ha a visszatérítés nem sikerül?
4. **Utánvét.** A vevő választhassa a fizetést átvételkor. Mi lesz ilyenkor az állapot, és mit csinál a háttérmunkás?
5. **A jelentkezés díja is.** A 21.5 foglalkozásait is lehessen így fizetni. Mi legyen közös, és mi külön?
6. **PayPal sandbox.** Regisztrálj, állítsd át a beállításokat, és vidd végig egy fizetést. Mit kellett javítanod az osztályon?

> **Interjún és vizsgán.** Ha megkérdezik, miért nincs valódi fizetés a munkádban, ne mentegetőzz. Mondd el a hat lépést, mutasd meg a bezárt ablakot és a dupla kattintást, és tedd hozzá: a valódi szolgáltató egyetlen osztály, szerződés kell hozzá. A legjobb kérdés, amit kaphatsz: „honnan tudja a bolt, hogy fizettek?”. A jó válasz nem az, hogy „visszairányít”, hanem az, hogy „megkérdezem”.

---

# 27 – PDF és térkép: visszaigazolás, átvevőpont

| | |
|---|---|
| **Témakör** | PDF készítése kódból (QuestPDF); letöltés, fájlnév, jogosultság; mi a különbség a visszaigazolás és a számla közt; Google Térkép beágyazása; Leaflet és OpenStreetMap; `img-src`, `frame-src` |
| **Előfeltétel** | 25. fejezet; a térképhez a 14. |
| **Emlékeztető** | fájl letöltése (`File`): 18. fejezet; `find` és a modulok: 14.; típusleírás idegen könyvtárhoz: 22.2; `IValidatableObject`: 5.3; CSP: 19.5 |
| **Becsült idő** | 3–4 nap (kb. 4 óra) |
| **Mintakód** | [`samples/CH27`](samples/CH27): a fejezet végi állapot; innen indulsz: [`CH26`](samples/CH26) |

Két olyan dolog jön, amely sok vizsgaremekben ott van, és jól mutat, ha rendesen kész: egy letölthető dokumentum és egy térkép. Mindkettőhöz idegen könyvtár kell. A fejezet közben ezért azt is figyeld, **mit vállalsz** azzal, hogy behozod: licencet, kulcsot, idegen kiszolgálót, a látogatók adatait.

**Olvasnivaló a fejezethez:** [QuestPDF: Getting started](https://www.questpdf.com/getting-started.html) és [Leaflet Quick Start Guide](https://leafletjs.com/examples/quick-start/) (mindkettő angolul).

> **Elmélet: háromféleképpen lesz PDF egy adatból**
>
> | Módszer | Előnye | Hátránya |
> |---|---|---|
> | HTML-ből, böngészővel (Playwright, 23.5) | a meglévő Razor-nézet és css jó hozzá | egy egész böngésző fut a szerveren, több száz MB |
> | kódból felépítve (QuestPDF) | gyors, csak egy NuGet-csomag, tesztelhető | az elrendezést C#-ban kell leírni |
> | kész sablon kitöltése (Word, PDF-űrlap) | a sablont más is szerkesztheti | drága könyvtárak, kényes formátum |
>
> Visszaigazoláshoz, jegyhez, oklevélhez a második a legjobb. Ötven próba átlagában egy hatvan tételes, háromoldalas rendelés 19 ezredmásodperc alatt készült el.

---

## 27.1 Visszaigazolás PDF-ben

**Cél:** a rendelés oldaláról letölthető egy rendesen tördelt PDF, amelyet csak a vevő kap meg.

**Működés:**

1. NuGet: `QuestPDF`. A licencet a `Program.cs`-ben ki kell mondani, enélkül az első PDF kivételt dob:

   ```csharp
   QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
   ```

   A `Community` változat ingyenes magánszemélynek, tanulónak és kis cégnek. A nagyobb cég fizet érte, a határ a [licenc oldalán](https://www.questpdf.com/license/guide.html) olvasható. Ezt olvasd is el: a sorral te állítod, hogy megfelelsz neki.
2. Új mappa: `Documents`, benne az `OrderDocument`. A lapnak feje, tartalma és lába van:

   ```csharp
   page.Size(PageSizes.A4);
   page.Margin(2, Unit.Centimetre);
   page.DefaultTextStyle(style => style.FontSize(11));
   page.Header().Element(ComposeHeader);
   page.Content().PaddingVertical(20).Element(ComposeContent);
   page.Footer().Element(ComposeFooter);
   ```

   Az elrendezés egymásba ágyazott dobozokból áll: `Column` egymás alá, `Row` egymás mellé, `Table` táblázatba. Aki a Bootstrap rácsát ismeri, annak ez nem új gondolat.
3. A tételek táblázatában a fejléc külön rész, így oldaltörés után magától megismétlődik:

   ```csharp
   // Oldaltörés után a táblázat tetején megismétlődik.
   table.Header(header =>
   ```

4. Letöltés az `OrdersController`-ben. Ugyanaz a `FindAsync` keresi meg, mint a részletek oldalát, ezért más rendelésére itt is 404 a válasz:

   ```csharp
   Order? order = await orderService.FindAsync(id, UserId);
   return order is null ? NotFound() : File(
       new OrderDocument(order).GeneratePdf(),
       "application/pdf", $"korong-rendeles-{id}.pdf");
   ```

**Képernyőkép:**

<!-- kép: web_pdf -->
![A letöltött visszaigazolás felső része: adatok, tételek, végösszeg](img/web_pdf.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Visszaigazolás letöltése (PDF)* | letölt egy `korong-rendeles-….pdf` nevű fájlt |
| A név legyen „Kovács Őrsné Tűnde” | az ő és az ű is jó, a szöveg kijelölhető és kereshető |
| Fizetés után újra letöltöd | az állapot már „Fizetve” |
| Másik vevőként beírod: `/orders/pdf/1` | 404 |

> **Figyeld meg: egy hangulatjel, és nincs PDF.** A vevő neve „Fonalas Kati 🧶”. A weboldalon ez semmi gond, a böngésző talál hozzá betűkészletet. A PDF-be viszont a betűket **bele kell csomagolni**, és a QuestPDF saját Lato betűkészletében ez a jel nincs benne. Ilyenkor kivételt dob, a vevő pedig hibaoldalt kap. Egy beállítás dönti el, mi a fontosabb:
>
> ```csharp
> // Egy hangulatjel a vevő nevében ne hiúsítsa meg a letöltést.
> QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;
> ```
>
> Nálunk a letöltés. Oklevélnél, ahol a név a lényeg, a kivétel lenne a jó.

> **Jó tudni: mentsük el a kész PDF-et?** Mi minden kattintásra újat készítünk, mert gyors, és nem foglal helyet. Ezért kell, hogy a rendelésben **másolat** legyen a névből és az árból (25.5), különben a tavalyi PDF ma már mást mutatna. Amit viszont aláírtál, lepecsételtél vagy hivatalosan kiadtál, azt egyszer kell elkészíteni, és azt az egy fájlt megőrizni.

---

## 27.2 Miért nem számla?

A lap alján ez áll: „Ez a visszaigazolás nem számla.” Ez nem szerénység. Magyarországon a számlázó programnak jogszabályi feltételei vannak ([23/2014. (VI. 30.) NGM rendelet](https://njt.jog.gov.hu/jogszabaly/2014-23-20-2X)).

| Mit kér a rendelet? | Nálunk megvan? |
|---|---|
| kihagyás és ismétlés nélküli sorszám | nincs: az `IDENTITY` egy visszagörgetett tranzakció után kihagy |
| minden számla adata azonnal, emberi beavatkozás nélkül a NAV-hoz, XML-ben | nincs |
| „adóhatósági ellenőrzési adatszolgáltatás” funkció | nincs |
| a programhoz részletes dokumentáció | nincs |

A kiállított számlát ráadásul évekig meg kell őrizni, módosítani pedig csak egy másik számlával szabad. Ezért a valódi boltok ritkán írnak saját számlázót. Egy számlázó szolgáltatás (Számlázz.hu, Billingo) API-ját hívják meg: elküldik a tételeket, és kész, szabályos PDF-et kapnak vissza. A mi kódunkban ez ugyanolyan külső szolgáltató lenne, mint a fizetés: interfész, `HttpClient`, próbakörnyezet.

> **Vizsgaremekben** nyugodtan készíts PDF-et, csak ne nevezd számlának. „Rendelés-visszaigazolás”, „díjbekérő” vagy „összesítő” legyen a címe. Ha a bizottság rákérdez, a fenti táblázat a válasz.

---

## 27.3 Hol vagyunk? Google Térkép az oldalon

**Cél:** az *Elérhetőség* oldalon térkép mutatja a műhelyt.

**Működés:**

1. Kulcs nélkül is van használható megoldás: egy hivatkozás, amely a látogató saját térképén nyitja meg az útvonalat. Telefonon ez hasznosabb is, mint a beágyazott kép.

   ```cshtml
   <a href="https://www.google.com/maps/dir/?api=1&destination=@place" target="_blank" rel="noopener">Útvonaltervezés a Google Térképen</a>
   ```

   A `@place` a `Uri.EscapeDataString` eredménye: a cím ékezetes, szóköz és vessző is van benne.
2. A beágyazott térkép egy `iframe`, JavaScript nélkül:

   ```cshtml
   src="https://www.google.com/maps/embed/v1/place?key=@key&q=@place&language=hu"></iframe>
   ```

   A kulcsot a Google Cloud Console-ban kapod (*Maps Embed API*). A beágyazás [ingyenes](https://developers.google.com/maps/documentation/embed/usage-and-billing), de számlázási fiókot így is kér.
3. A CSP-be egy új szabály kerül, enélkül az `iframe` helye üres:

   ```csharp
   // A Google beágyazott térképe.
   "frame-src https://www.google.com",
   ```

> **Figyeld meg: a kulcs, amely nem titok.** Ez a kulcs az oldal forrásában van, bárki kimásolhatja. Itt ez rendben van, mert nem az a dolga, hogy titok legyen. A védelmet a Google oldalán állítod be: a kulcs csak a **te webcímedről** és csak erre az egy API-ra működjön. Beállítás nélkül más a te kulcsoddal, a te számládra térképezik. A fizetés API-kulcsa ennek az ellentéte: az soha nem kerülhet a böngészőbe.

> **Jó tudni: a látogató adatai.** Az `iframe` betöltésekor a látogató IP-címe a Google-höz kerül, és sütit is kaphat, pedig csak a nyitvatartást kereste. Az óvatos megoldás: először csak egy „Térkép betöltése” gomb látszik, és a beágyazott oldal a kattintás után jön. Bármelyiket választod, az *Adatvédelem* oldalon szerepeljen.

---

## 27.4 Átvevőpontok saját térképen

**Cél:** a megrendelésnél a vevő átvevőpontot is választhat, a listából vagy a térképen.

> **Elmélet: melyik térkép mire jó?**
>
> | | Google beágyazva | Google JavaScript API | Leaflet + OpenStreetMap |
> |---|---|---|---|
> | Saját jelölők | nem | igen | igen |
> | Kulcs, számlázási fiók | kell | kell | nem kell |
> | Ár | ingyenes | egy havi keret fölött fizetős | ingyenes, méltányos használattal |
> | Mire jó? | „itt vagyunk” | útvonal, címkereső, forgalom | saját pontok, kattintás |
>
> A **Leaflet** a megjelenítő könyvtár, az **OpenStreetMap** a térkép adata és képe. A térkép 256 képpontos kockákból (*csempe*) áll össze, ezeket a böngésző közvetlenül az OpenStreetMap kiszolgálójáról tölti.

**Működés:**

1. A `PickupPoint` tábla: név, cím, szélesség, hosszúság. Három kitalált pont a `SeedData`-ba kerül. `Add-Migration AddPickupPoints`, `Update-Database`.
2. A megrendelés oldalán először egy **működő lista** készül, rádiógombokkal, térkép nélkül. A koordináták a gombok `data-` attribútumaiba kerülnek:

   ```cshtml
   data-lat="@point.Latitude.ToString(CultureInfo.InvariantCulture)"
   data-lng="@point.Longitude.ToString(CultureInfo.InvariantCulture)" />
   ```

3. A `CheckoutViewModel`-ben a cím már nem mindig kötelező. Két mezőtől függ, ezért `IValidatableObject` (5.3):

   ```csharp
   if (PickupPointId is null && string.IsNullOrWhiteSpace(Address))
   {
       yield return new ValidationResult(
           "Házhoz szállításhoz a cím megadása kötelező.", [nameof(Address)]);
   }
   ```

4. A rendelésbe az átvevőpontnak is a **másolata** kerül, mint a termék neve és ára:

   ```csharp
   return $"Átvevőpont: {point.Name}, {point.Address}";
   ```

5. A Leaflet a *Client-Side Library* ablakból jön: `leaflet@1.9.4`, a `dist` mappából a két `leaflet` fájl és az `images`. Típusleírást ide is csak ahhoz írunk, amit használunk (`Scripts/leaflet.d.ts`).
6. A térkép szkriptje a meglévő rádiógombokból építkezik (`Scripts/pickup-map.ts`):

   ```ts
   const map = L.map(box);
   L.tileLayer(box.dataset.tiles!, {
       maxZoom: 19,
       attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
   }).addTo(map);
   ```

   ```ts
   const marker = L.marker(point, { title: name, alt: name }).bindPopup(label).addTo(map);
   marker.on("click", () => { radio.checked = true; });
   radio.addEventListener("change", () => marker.openPopup());
   ```

7. A csempék más kiszolgálóról jönnek, tehát az `img-src` szabályba fel kell venni a címüket. Nálunk ez a `Map:TileUrl` beállításból jön.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Rákattintasz egy jelölőre | a listában is az lesz kiválasztva |
| A listában választasz | a térképen megnyílik a neve |
| Üres cím, *Házhoz szállítás* | „Házhoz szállításhoz a cím megadása kötelező.” |
| Kikapcsolod a JavaScriptet | a lista ugyanúgy működik, csak térkép nincs |

> **Figyeld meg: a magyar tizedesvessző.** A `data-lat="@point.Latitude"` nálunk `48,0987`-et ír, mert az alkalmazás magyar területi beállítással fut (3.3). A JavaScript `Number("48,0987")` értéke `NaN`, és a térkép egy érthetetlen hibával megáll. A forrást nézve pedig minden jónak látszik. Ami gépnek szól, azt mindig `InvariantCulture`-rel írd ki.

> **Figyeld meg: a buborék HTML-t vár.** A `bindPopup("<b>" + name + "</b>")` minden példában így szerepel. Ha egy átvevőpont nevét egyszer a partner írhatja be, ez beinjektált szkript is lehet (12.1). A mi kódunk elemet ad át, amelynek a `textContent` a neve. A CSP is megfogná, de az a második védvonal, nem az első.

> **Jó tudni: az ingyenes térkép szabályai.** Az OpenStreetMap kiszolgálóit adományokból tartják fenn, ezért van [használati szabályzata](https://operations.osmfoundation.org/policies/tiles/). A forrás feltüntetése kötelező. A `Referer` fejlécnek mennie kell, tehát a `no-referrer` beállítással a csempék nem jönnek meg (a 19.5-ben mi `strict-origin-when-cross-origin`-t írtunk, az jó). Tömeges letöltés és automatikus teszt tilos. Nagy forgalmú oldal fizetős csempeszolgáltatót választ: ezért van a cím a beállítások közt.

---

## 27.5 Tesztek

| Teszt | Mit bizonyít? |
|---|---|
| `Pdf_OwnOrder_IsDownloaded` | típus, fájlnév, és a tartalom tényleg PDF (`%PDF-` az eleje) |
| `Pdf_SomeoneElsesOrder_NotFound` | más rendelése nem tölthető le |
| `Pdf_EmojiInName_StillWorks` | a hiányzó jel nem hiba |
| `Order_PickupPointMovesLater_KeepsOriginalAddress` | az elköltözött átvevőpont a régi rendelésen nem változik |
| `Checkout_WritesCoordinatesWithDot` | tizedespont a koordinátákban |

A PDF kinézetét teszt nem nézi, azt neked kell. Készíts egy hatvan tételes rendelést is: ott látszik, jó-e az oldaltörés.

Ha a térképet böngészős teszttel nézed (23.5), a csempéket **helyettesítsd**. Az OpenStreetMap szabályzata tiltja az automatikus letöltést, a teszted pedig ne egy idegen kiszolgálótól függjön:

```text
await page.RouteAsync("https://tile.openstreetmap.org/**",
    route => route.FulfillAsync(new() { Status = 200, ContentType = "image/png", BodyBytes = tile }));
```

## Mi a hiba?

**A)** Bárki letöltheti bárki visszaigazolását. Miért?

```csharp
[AllowAnonymous]
public async Task<IActionResult> Pdf(int id)
{
    Order order = await context.Orders.Include(o => o.Items).FirstAsync(o => o.Id == id);
    return File(new OrderDocument(order).GeneratePdf(), "application/pdf");
}
```

**B)** A PDF minden rendelésnél 0 Ft-ot ír. Mi maradt ki?

```csharp
Order? order = await context.Orders
    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
```

**C)** A térkép helye üres, a konzolon *Map container not found*. Mi a baj a sorrenddel?

```html
<head>
    <script src="~/lib/leaflet/dist/leaflet.js"></script>
    <script>L.map("pickup-map").setView([48.09, 19.80], 12);</script>
</head>
```

**D)** A jelölők Szaúd-Arábiában, a sivatagban vannak. Mit cserélt fel?

```ts
const point: L.Point = [Number(radio.dataset.lng), Number(radio.dataset.lat)];
```

## Gyakorló feladatok

1. **Belépőjegy.** A jelentkezéshez is legyen PDF, QR-kóddal (a `QRCoder` csomag a 19.3 óta megvan). A kód a jelentkezés oldalának címét tartalmazza.
2. **Oklevél.** Fekvő lap, keret, középre írt név. Mi történjen, ha a név nem fér ki egy sorba?
3. **Levélben is.** A visszaigazoló levélhez csatold a PDF-et. A postaládába ne a fájl kerüljön, hanem a rendelés azonosítója: a munkás küldéskor készíti el. Miért jobb így?
4. **Átvevőpontok kezelése.** A munkatárs vehessen fel új pontot úgy, hogy a térképre kattint, és a koordináta magától kitöltődik.
5. **A legközelebbi.** Egy gomb kérje el a látogató helyzetét (`navigator.geolocation`), és válassza ki a legközelebbi pontot. Mi legyen, ha nem engedélyezi?
6. **Kattintásra betöltve.** Az *Elérhetőség* térképe csak gombnyomás után töltődjön be.

> **Interjún és vizsgán.** A térkép és a PDF látványos, ezért ezekre biztosan rákérdeznek. Két kérdésre készülj: „ingyenes ez?” (tudd a licencet és a kulcs korlátozását), és „mi történik, ha a külső szolgáltatás nem elérhető?”. A jó válasz a sorrend: előbb a működő lista, arra épült a térkép.

---

# 28 – Törlés, archívum, visszaállítás

| | |
|---|---|
| **Témakör** | mikor töröljünk valóban; megjelölés és a mellékhatásai; archívum JSON-ban; visszaállítás az eredeti azonosítóval (`IDENTITY_INSERT`); temporal table; visszaállítási menetrend; megőrzés és törlés a jogban |
| **Előfeltétel** | 25. fejezet; 17.3 és 17.4 |
| **Emlékeztető** | törlés megjelöléssel, interceptor: 17.3; módosítási napló: 17.4; háttérmunkás: 20.3; mentés: 24.5 |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH28`](samples/CH28): a fejezet végi állapot; innen indulsz: [`CH27`](samples/CH27) |

„És mi történik, ha véletlenül kitöröltem?” Ez a kérdés a vizsgán is, az első munkahelyen is elhangzik. A 17. fejezetben a foglalkozásokra már volt egy válaszunk. Most a boltban végigvisszük az egész életutat: törölt termék, régi rendelés, archívum, és mindegyikhez a **visszaút** is.

**Olvasnivaló a fejezethez:** [Temporal tables](https://learn.microsoft.com/ef/core/providers/sql-server/temporal-tables) (Microsoft Learn, angolul).

> **Ha csak az I. részt végezted el**
>
> Ehhez a fejezethez a 17.3 és a 17.4 is kell. Előbb azt a kettőt csináld meg, a 13. fejezet nélkül is érthetők: ahol repository van, oda írd közvetlenül a `context`-et. A 28.4 végén a 21.6 is kell: az `EnableRetryOnFailure` bekapcsolása után a 10.5 jelentkezése hibát dob, amíg a tranzakcióját át nem írod az `InTransactionAsync`-ra.

> **Elmélet: „adatbázisból nem törlünk”?**
>
> Ezt a mondatot vizsgán is hallhatod. Szabálynak túl erős, tanácsnak jó. Pontosabban így szól: ne törölj **észrevétlenül**, és olyat ne, amire más adat hivatkozik.
>
> | Adat | Mi a szokásos? | Miért? |
> |---|---|---|
> | kosár, lejárt token, régi napló | valódi törlés | senkinek nem hiányzik, csak nő |
> | termék, foglalkozás | megjelölés, később archívum | tévedésből is törlik, és rendelés hivatkozik rá |
> | rendelés, fizetés | soha nem törölhető gombbal; évek után archívum | bizonylat |
> | személyes adat, ha az érintett kéri | valódi törlés vagy felülírás | jogszabály |
>
> A megjelölés tehát elterjedt gyakorlat, de nem kötelező szabvány, és ára van: minden lekérdezésnek tudnia kell róla.

> **Elmélet: ki kezeli ezt, a keretrendszer vagy mi?**
>
> | Szint | Mit ad készen? | Mi a mi dolgunk? |
> |---|---|---|
> | EF Core | query filter, interceptor | a megjelölés, a lista, a visszaállítás |
> | SQL Server, *temporal table* | minden régi állapot magától megmarad | megmutatni, és visszamásolni belőle |
> | SQL Server, mentés | az egész adatbázis egy időpontban | rendszeresen futtatni és **kipróbálni** |
> | archívum | semmi | az egész a miénk |

---

## 28.1 A termék is törölhető

**Cél:** a munkatárs törölheti a terméket. A boltból eltűnik, a régi rendeléseken ott marad, a *Töröltek* listából pedig egy kattintással visszahozható.

**Oldalak:** `/admin/products/deleted`

**Működés:**

1. A nagy részét a 17.3 már megírta. A `Product` megkapja a két jelölést és az oszlopot:

   ```csharp
   public class Product : ISoftDelete, IAudited
   ```

   ```csharp
   modelBuilder.Entity<Product>()
       .HasQueryFilter(QueryFilters.SoftDelete, p => p.DeletedAt == null)
   ```

2. A `ProductService` három új metódusa a `DeleteAsync`, a `GetDeletedAsync` és a `RestoreAsync`, a foglalkozások mintájára.
3. Ezután jön a neheze: **végignézni, ki használja a terméket**. Két hibát találtunk.

   | Hol? | Mi romlik el? |
   |---|---|
   | kosár | a törölt termék sora ott marad a `CartItems`-ben, de sehol nem látszik; a rendelés pedig örökre „A kosarad üres” hibát ad |
   | lemondás | a készletet visszaadó `UPDATE` a szűrő miatt nem találja a törölt terméket; visszaállítás után kevesebb lesz a polcon |

   A rendelés elején ezért a törölt termékek kikerülnek a kosárból:

   ```csharp
   // Amit közben töröltek, azt a kosár oldala sem mutatta.
   await context.CartItems
       .IgnoreQueryFilters([QueryFilters.SoftDelete])
       .Where(i => i.UserId == userId && i.Product.DeletedAt != null)
       .ExecuteDeleteAsync();
   ```

   A lemondás pedig a szűrő nélkül adja vissza a készletet:

   ```csharp
   // A közben törölt termék készlete is: egyszer visszaállíthatják.
   await context.Products
       .IgnoreQueryFilters([QueryFilters.SoftDelete])
       .Where(p => p.Id == item.ProductId)
   ```

**Képernyőkép:**

<!-- kép: web_products_admin -->
![A Termékek lista a Módosítás, Előzmények és Törlés gombbal](img/web_products_admin.png)

> **Figyeld meg: a szűrő csendben dolgozik.** Egyik hiba sem kivétel, egyik sem látszik a naplóban. A lekérdezés egyszerűen kevesebb sort ad, vagy nulla sort módosít. Ezért a megjelölés bevezetése után ne azt kérdezd, hogy lefordul-e, hanem ezt: hol **feltételeztük** eddig, hogy a termék megvan?

---

## 28.2 Archívum

**Cél:** a harminc napja törölt termék és az egy évnél régebbi, lezárt rendelés kerüljön ki a mindennapi táblákból, de ne vesszen el.

> **Elmélet: miért kell archívum, ha már van megjelölés?**
>
> A megjelölt sor ott marad a táblában: minden index, minden mentés, minden lekérdezés viszi magával. Ha a rendelések 95 százaléka évekkel ezelőtti, akkor a napi munka a maradék öt százalékért dolgozik.
>
> | Hová? | Előnye | Hátránya |
> |---|---|---|
> | ugyanolyan szerkezetű második tábla | egyszerű SQL, kereshető | minden migrációt kétszer kell megírni |
> | egy közös tábla, az adat JSON-ban | egyetlen tábla minden típushoz; a rendelés a tételeivel együtt egy sor | a tartalmában nehezebb keresni |
> | fájl vagy olcsó tárhely | nagyon sok adathoz | külön rendszer, külön jogosultság |
>
> Mi a másodikat választjuk.

**Működés:**

1. Az `ArchiveEntry` tábla: típus, eredeti azonosító, megnevezés, maga az adat, idő. A típus és az azonosító együtt egyedi.
2. Új mappa: `Archive`, benne az `ArchiveService`. Mit vigyünk el? Csak azt a törölt terméket, amelyre rendelés már nem hivatkozik:

   ```csharp
   .Where(p => p.DeletedAt < deletedBefore
       && !context.OrderItems.Any(i => i.ProductId == p.Id))
   ```

3. Egy adat átköltöztetése egy tranzakció: kiolvas, töröl, beír.

   ```csharp
   Product? product = await row.AsNoTracking().FirstOrDefaultAsync();
   // Az ExecuteDelete megkerüli a jelölést: ez itt valódi törlés.
   if (product is null || await row.ExecuteDeleteAsync() == 0)
   {
       // Közben visszaállították.
       return false;
   }
   await SaveEntryAsync(product, id, product.Name);
   ```

   A 17.4-ben az `ExecuteDeleteAsync` kijátszotta a megjelölést, és ez hiba volt. Most épp erre van szükség. Ha egy sor nem vihető át, a `MoveAsync` naplózza, és folytatja a következővel. Enélkül a legelső hibás sor minden körben megállítaná a többit is.
4. A rendelés a tételeivel és a fizetéseivel **együtt** megy, egyetlen JSON-ban. A tétel visszamutat a rendelésére, ezért a sorosítónak szólni kell, hogy a körnél álljon meg:

   ```csharp
   // A tétel visszamutat a rendelésre: ott álljon meg.
   ReferenceHandler = ReferenceHandler.IgnoreCycles,
   ```

5. Az `ArchiveWorker` a 20.3 mintájára óránként lefut. A sorrend számít: előbb a rendelések, aztán a termékek, mert amíg a rendelés megvan, a terméke nem mehet. A vevő *Rendeléseim* listájáról az archivált rendelés eltűnik, a PDF-je is `404` (2. feladat).
6. `Add-Migration AddArchive`, `Update-Database`. A napok száma az `appsettings.json` `Archive` szakaszában írható át.

---

## 28.3 Visszatöltés az archívumból

**Cél:** az *Archívum* oldalon rákeresel, *Visszaállítás*, és az adat ott van, ahol volt, a **régi azonosítójával**.

**Oldalak:** `/admin/archive`

> **Új elem: `IDENTITY_INSERT`**
>
> Az `Id` oszlopot az SQL Server számozza, saját értéket nem fogad el. A `SET IDENTITY_INSERT Products ON` ezt ideiglenesen feloldja. Három szabálya van: egy kapcsolatra szól, egyszerre **egyetlen** táblára, és utána ki kell kapcsolni. Az EF ilyenkor elküldi azt az `Id`-t, amelyet te állítottál be.

**Működés:**

1. Az első lépés itt is a törlés, mint a kosárnál (25.5). A kétszer elküldött kérés a nulla sornál megáll:

   ```csharp
   // A törlés az első lépés: a kétszer elküldött kérés itt akad el.
   if (entry is null || await row.ExecuteDeleteAsync() == 0)
   {
       throw new RestoreRejectedException("Ezt már visszaállították.");
   }
   ```

2. A termék beszúrása a régi azonosítóval. Mindez egy tranzakció, tehát ugyanazon a kapcsolaton fut:

   ```csharp
   product.DeletedAt = null;
   context.Products.Add(product);
   await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Products ON");
   await context.SaveChangesAsync();
   await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Products OFF");
   ```

3. A rendelésnél két dolog lehet útban: a vevő fiókja és a termék. Mindkettőt előre megnézzük, és **megmondjuk, mi a teendő**:

   ```csharp
   throw new RestoreRejectedException(
       $"Előbb ezt a terméket állítsd vissza: {item.ProductName}.");
   ```

4. Mivel egyszerre csak egy táblára kapcsolható be, a rendelés egyedül megy be, a tételei pedig utána, új azonosítóval. A tétel azonosítójára senki nem hivatkozik, a rendelésére viszont igen: ott van a vevő levelében és a PDF-en.

**Képernyőkép:**

<!-- kép: web_archive -->
![Az Archívum oldal: kereső, egy archivált termék és a Visszaállítás gomb](img/web_archive.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Törölsz egy terméket, amelyet még senki nem rendelt meg, *Törölt termékek archiválása most* | „Archivált termék: 1.”, a *Töröltek* közt már nincs |
| Ugyanez egy megrendelt termékkel | nem megy át, a *Töröltek* közt marad |
| *Archívum → Visszaállítás* | újra a boltban van, ugyanazon a címen |
| *Vissza*, és még egyszer *Visszaállítás* | „Ezt már visszaállították.” |

> **Figyeld meg: a két évvel ezelőtti JSON.** Mire visszatöltenéd, az osztály megváltozott: lett egy új mező, egy másikat átneveztek. Az új mező az alapértékét kapja, az átnevezett régi értéke pedig **szó nélkül elvész**. Ha átnevezel egy archivált osztályban, írj migrációt az archívumra is, vagy tartsd meg a régi nevet a JSON-ban (`[JsonPropertyName]`). És legyen egy teszted, amely egy régi, kimásolt JSON-t tölt vissza.

---

## 28.4 Minden régi állapot: temporal table

**Cél:** a munkatárs elírta az árat, és azóta háromszor mentett. Lássa, milyen volt a termék korábban, és térjen vissza egy régi állapotra.

> **Új elem: temporal table**
>
> Olyan tábla, amelyhez az SQL Server egy **előzménytáblát** is vezet. Minden `UPDATE` és `DELETE` előtt a régi sor átkerül oda, a két időponttal együtt, amelyek közt érvényes volt. Nem az alkalmazás csinálja, ezért megkerülni sem tudja: az `ExecuteUpdateAsync` és a kézzel írt SQL is nyomot hagy.

**Működés:**

1. Egyetlen sor a modellben, és a migráció:

   ```csharp
   // Az SQL Server minden régi állapotot megőriz egy másik táblában.
   .ToTable("Products", table => table.IsTemporal());
   ```

2. Az előzmények lekérdezése. A `TemporalAll` a mostani és az összes régi sort adja:

   ```csharp
   return await context.Products
       .TemporalAll()
       .IgnoreQueryFilters([QueryFilters.SoftDelete])
       .Where(p => p.Id == id)
       .OrderByDescending(p => EF.Property<DateTime>(p, "PeriodStart"))
   ```

3. Vissza egy régi állapotra. A `TemporalAsOf` megmutatja, milyen volt a sor egy adott pillanatban:

   ```csharp
   Product? old = await context.Products
       .TemporalAsOf(time)
   ```

   ```csharp
   product.Name = old.Name;
   product.Description = old.Description;
   product.Price = old.Price;
   ```

   A **készletet nem** másoljuk vissza. Azóta eladtunk belőle, és azok a darabok nem jönnek vissza attól, hogy az árat kijavítottuk.

**Képernyőkép:**

<!-- kép: web_product_history -->
![A termék előzményei: három állapot, Vissza erre gombok, alul a napló](img/web_product_history.png)

> **Figyeld meg: a tizenkét vevős teszt elbukott.** A 25.5 óta zöld volt, a temporal table bevezetése után nyolc futásból nyolcszor piros: *Data modification failed on system-versioned table … because transaction time was earlier than period start time*. Az előzmények idejét a tranzakció **kezdete** adja. Ha te előbb kezdtél, de egy később induló vevő megelőzött a zárolásnál, akkor a te módosításod az övé elé kerülne az időben, és az SQL Server ezt visszautasítja. Újrakezdve a tranzakció ideje már jó, ezért ez a hiba is az újrapróbálhatók közé kerül (21.6):
>
> ```csharp
> // Temporal table: egy később indult tranzakció megelőzött. Újrakezdve jó.
> public static readonly int[] Retryable = [13535];
> ```
>
> Nálunk ez elég. Nagy forgalomnál a készlet kerüljön saját, nem temporal táblába (7. feladat). A tanulság általánosabb: egy új szolgáltatás bekapcsolása után a **régi** teszteket is futtasd le, ne csak az újakat.

> **Figyeld meg: két napló, két kérdés.** A temporal table arra válaszol, hogy **milyen volt**. Azt nem tudja, ki írta át, hiszen az adatbázisba mindig az alkalmazás lép be. A 17.4 naplója tudja, **ki**, viszont a megkerülő utasításokat nem látja. Az oldalon ezért van mind a kettő. A képen a készlet változása csak a fölső táblázatban szerepel: az `ExecuteUpdateAsync` volt.

> **Jó tudni:** az időpontok UTC-ben vannak, kiíráskor kell a `ToLocalTime`. A bevezetéskor már meglévő sorok kezdete `0001-01-01`, mert az SQL Server nem tudja, mióta léteznek. Az előzménytábla magától nem fogy, a gyakran változó oszlop (nálunk a készlet) gyorsan hizlalja. MySQL-ben ilyen nincs, a MariaDB-ben van (*system-versioned table*), de az EF nem ismeri.

---

## 28.5 Visszaállítási menetrend

Amikor baj van, mindenki kapkod. Ezért ezt előre le kell írni, és nyugodt időben kipróbálni. A sorrend: mindig a **legfelső** alkalmas sort válaszd.

| Mi történt? | Honnan jön vissza? | Hogyan? | Mi vész el? |
|---|---|---|---|
| Rossz adatot mentettek | temporal table | *Termékek → Előzmények → Vissza erre* | semmi |
| Törölték, 30 napon belül | megjelölt sor | *Termékek → Töröltek → Visszaállítás* | semmi |
| Törölték, régen | archívum | *Karbantartás → Archívum*, keresés, *Visszaállítás* | semmi |
| Régi rendelés kell, de a terméke is archív | archívum, két lépésben | előbb a termék, aztán a rendelés: az üzenet megmondja | a tételek belső azonosítója |
| Valaki SQL-ből törölt | temporal table | a lenti SQL | a hivatkozó sorok, ha azok is törlődtek |
| Hibás migráció vagy elveszett adatbázis | mentés | a 24.5 menete, **másik** adatbázisba | ami a mentés óta történt |

Az SQL-ből törölt termék visszahozása. Az időpont UTC, és a törlés **elé** kell esnie:

```sql
SET IDENTITY_INSERT Products ON;
INSERT INTO Products (Id, Name, Description, Price, Stock, DeletedAt)
SELECT Id, Name, Description, Price, Stock, DeletedAt
FROM Products FOR SYSTEM_TIME AS OF '2026-12-25T13:00:00'
WHERE Id = 3;
SET IDENTITY_INSERT Products OFF;
```

Minden visszaállításnál ugyanaz az öt lépés:

1. **Állj meg.** Ha még folyik a rontás (hibás program, rossz szkript), előbb azt állítsd le.
2. **Mérd fel.** Mi hiányzik, mióta, hány sor? Az előzményekből és a naplóból ez kiolvasható.
3. **Ments.** A mostani, hibás állapotról is. A visszaállítás is elromolhat.
4. **Állítsd vissza** a táblázat szerint, először egyetlen sort, és nézd meg.
5. **Ellenőrizd és írd le.** Megvan-e minden, jó-e a készlet, és mitől nem fordul elő újra?

**Próbáld ki** a saját gépeden: az SSMS-ben `DELETE FROM Products WHERE Id = 3`, majd hozd vissza. Ha a terméket már megrendelték, a törlést az idegen kulcs megállítja. Ez is védelem, és ingyen van.

---

## 28.6 Amit törölni kell, és amit nem szabad

Két jogszabály húz két irányba.

| | Törlési kérelem | Megőrzési kötelezettség |
|---|---|---|
| Honnan? | [GDPR, 17. cikk](https://gdpr-text.com/hu/read/article-17/) | számviteli törvény |
| Mit mond? | a személyes adatot kérésre törölni kell | a számviteli bizonylatot legalább nyolc évig meg kell őrizni |
| Kinek erősebb? | nem vonatkozik arra, amit jogszabály miatt őrzünk | csak a bizonylatra szól, a hírlevél-feliratkozásra nem |

Ha tehát egy vevő a törlését kéri:

- a kosarát és a jelentkezéseit töröljük, a leveleit is a kimenő postaládából;
- a fiókját töröljük, ha nincs rendelése. Ha van, az idegen kulcs (`Restrict`, 25.5) nem engedi, ezért a sor marad, de **kiürítve**: a név és az e-mail-cím helyére semmitmondó érték kerül, a jelszó, a telefonszám és a külső belépések törlődnek, belépni többé nem lehet vele;
- a bizonylattal igazolt rendelése marad, de csak addig, amíg a megőrzési idő tart;
- az **archívumban** is meg kell keresni, mert a JSON-ban ott a neve és a címe;
- ha a személyes adat temporal table-ben lenne, onnan is törölni kellene, ami körülményes. Ezért lett a termék temporal, és nem a felhasználó vagy a rendelés.

A mintaalkalmazásban ez a funkció nincs kész, a 4. feladat építi meg.

> **Figyeld meg:** a megjelölt sor a jog szerint **nem** törölt adat. „Nálunk semmi nem törlődik” ezért lehet jó válasz egy termékre, és rossz válasz egy emberre.

---

## 28.7 Tesztek

| Fájl | Mit bizonyít? |
|---|---|
| `ArchiveTests` | oda-vissza ugyanaz az adat; friss és megrendelt termék marad; egy hibás sor nem tartja vissza a többit; rendelés tételekkel és fizetéssel; nyitott rendelés marad; rossz sorrendnél megnevezi a terméket; négy egyidejű visszaállításból egy sikerül |
| `ProductPageTests` | törölt termék a kosárban nem akasztja meg a rendelést; lemondáskor a törölt termék készlete is visszajön; régi ár vissza, készlet nem |

A legfontosabb a legrövidebb kérdés: **ugyanaz-e**, ami visszajött?

```csharp
Assert.Equal((id, $"Próbatermék {id}", 1234, 7, null), (restored!.Id,
    restored.Name, restored.Price, restored.Stock, restored.DeletedAt));
```

## Mi a hiba?

**A)** A rendelés oldala a termék törlése óta hibára fut. Miért, és melyik oszlopot kellene használni?

```cshtml
<td>@item.Product.Name</td>
```

**B)** A visszaállított termék a 47-es azonosítót kapta, pedig a 3-as volt. Mi maradt el?

```csharp
Product product = JsonSerializer.Deserialize<Product>(entry.Data)!;
product.Id = 0;
context.Products.Add(product);
```

**C)** Áramszünet után egy termék sem a boltban, sem az archívumban nincs. Mi hiányzik?

```csharp
await context.Products.Where(p => p.Id == id).ExecuteDeleteAsync();
context.ArchiveEntries.Add(entry);
await context.SaveChangesAsync();
```

**D)** Új terméknél: „Ez a név már foglalt.” A munkatárs esküszik, hogy nincs ilyen termék. Kinek van igaza?

```csharp
modelBuilder.Entity<Product>().HasIndex(p => p.Name).IsUnique();
```

## Gyakorló feladatok

1. **Rendelések a munkatársnak.** Lapozható lista az összes rendelésről, állapot szerinti szűréssel.
2. **Mit tartalmaz?** Az archívum sora legyen lenyitható, és mutassa az adatot olvashatóan, visszaállítás nélkül. A vevő is lássa így a saját archivált rendeléseit.
3. **Kategória is.** Az archívum kezelje a kategóriát is. Mi legyen, ha a foglalkozásai is archívumban vannak?
4. **Törlési kérelem.** Írj `EraseUserAsync` metódust a 28.6 szerint: rendelés nélkül törli a fiókot, rendeléssel kiüríti. Mit írsz a megőrzött rendelésen a név helyére, ha lejárt a nyolc év?
5. **Összehasonlítás.** Az előzményeknél csak az a cella legyen kiemelve, amely az előző állapothoz képest változott.
6. **Tűzriadó.** Mérd le, mennyi idő alatt hozol vissza egy törölt terméket mind a négy módon. Írd le úgy, hogy más is meg tudja csinálni.
7. **Készlet külön.** Költöztesd a készletet egy `ProductStock` táblába úgy, hogy a meglévő darabszámok megmaradjanak (`migrationBuilder.Sql`). Mitől lesz ettől rövidebb az előzménytábla?

> **Interjún és vizsgán.** Ha azt mondják, „adatbázisból nem törlünk”, ne vitatkozz, és ne is bólints rá. Mutasd meg a törlést, a *Töröltek* listát, az archívumot és az előzményeket, és mondd el, melyik adatnál mit választottál és miért. Ha a visszaállítás is működik a szemük előtt, az a kérdés le van zárva. Egy mondatot tarts meg a végére: a személyes adat kivétel, azt kérésre valóban törölni kell.

---

# 29 – Ügyviteli űrlapok: tételek, legördülők, címkék, lépések

| | |
|---|---|
| **Témakör** | fej–tétel űrlap (*master–detail*) változó számú sorral, `Items[0].Quantity`; egymástól függő legördülők; több-több kapcsolat jelölőnégyzetekkel; több lépéses űrlap piszkozattal |
| **Előfeltétel** | 14. fejezet (TypeScript); a 29.3-hoz a 25., a 29.4-hez a 20. fejezet |
| **Emlékeztető** | űrlap, `asp-for`: 4. fejezet; `FormError` és `CheckAsync`: 8.1; változatszám: 8.4; szűrt egyedi index: 26.2 |
| **Becsült idő** | 1 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH29`](samples/CH29): a fejezet végi állapot; innen indulsz: [`CH28`](samples/CH28) |

Az eddigi űrlapjaink egyetlen sort írtak egyetlen táblába. Egy cég belső rendszerében ez a ritkább: a számla, a munkalap, a szállítólevél, a rendelés mind egy **fej** és alatta tetszőleges számú **tétel**. Ez a fejezet négy olyan űrlapot mutat, amely szinte minden ügyviteli rendszerben előkerül. A Korong most nem elad, hanem vásárol: agyagot, mázat és fonalat rendel a beszállítóitól.

**Olvasnivaló a fejezethez:** [Model binding: Collections](https://learn.microsoft.com/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0#collections) és [Many-to-many relationships](https://learn.microsoft.com/ef/core/modeling/relationships/many-to-many) (Microsoft Learn, angolul).

---

## 29.1 Fej és tételek egy űrlapon

**Cél:** az *Anyagrendelés* űrlapján a munkatárs annyi sort vesz fel, amennyit akar, törölhet közülük, és egyetlen *Mentés* mindent elküld.

**Oldalak:** `/admin/purchases`, `/admin/purchases/create`, `/admin/purchases/edit/3`

> **Új elem: lista a modellkötésben**
>
> A HTML-űrlap név–érték párokat küld, listát nem ismer. Az ASP.NET a **névből** tudja meg, melyik érték hová tartozik:
>
> ```text
> SupplierId=1
> Items[0].MaterialId=3   Items[0].Quantity=5
> Items[1].MaterialId=7   Items[1].Quantity=2
> ```
>
> Ebből egy `List<PurchaseRowViewModel> Items` lesz, két elemmel. A sorszámozás nulláról indul, és **nem lehet benne hézag**: ha a `[0]` után a `[2]` következik, a kötés a hiányzó `[1]`-nél megáll.

**Működés:**

1. Négy új entitás: `Supplier` (beszállító), `Material` (egy tétel az árlistáján: cikkszám, név, egység, ár), `Purchase` (a fej) és `PurchaseItem` (egy sor). `Add-Migration AddPurchasing`, `Update-Database`. A mintaadatok három beszállítót és kilenc anyagot tartalmaznak.
2. Az űrlapmodellben a sorok saját típust kapnak, saját szabályokkal. Az ellenőrzés a lista minden elemére lefut:

   ```csharp
   [MinLength(1, ErrorMessage = "Legalább egy tétel kell.")]
   public List<PurchaseRowViewModel> Items { get; set; } = [];
   ```

   ```csharp
   public class PurchaseRowViewModel
   {
       // Nulla, ha a sor még nincs az adatbázisban.
       public int Id { get; set; }

       [Required(ErrorMessage = "Válassz anyagot.")]
       public int? MaterialId { get; set; }

       [Required(ErrorMessage = "Add meg a mennyiséget.")]
       [Range(1, 1000, ErrorMessage = "A mennyiség 1 és 1000 között lehet.")]
       public int? Quantity { get; set; }
   }
   ```

3. A sor egy részleges nézet, a `_PurchaseRow.cshtml`. A `for` attribútum nemcsak a modellt adja át, hanem a név elejét is, ezért lesz a benne lévő `asp-for="Quantity"`-ből `Items[2].Quantity`:

   ```html
   @for (int i = 0; i < Model.Items.Count; i++)
   {
       <partial name="_PurchaseRow" for="Items[i]" />
   }
   ```

   A `foreach` itt nem jó: abban nincs sorszám, minden sor ugyanazt a nevet kapná.
4. Az új sor mintája egy `<template>`, amelyet a böngésző nem jelenít meg, és az űrlappal sem küld el:

   ```html
   <template id="row-template">
       <partial name="_PurchaseRow" model="new PurchaseRowViewModel()" />
   </template>
   ```

5. A `Scripts/purchase-form.ts` ezt másolja le. Hozzáadás és törlés után újraszámozza a sorokat, így nem marad hézag:

   ```ts
   function addRow(): void {
       rows.append(template.content.cloneNode(true));
       renumber();
       find<HTMLSelectElement>("tr:last-child select", rows).focus();
   }

   // A modellkötés 0-tól induló, hézag nélküli sorszámokat vár.
   function renumber(): void {
       [...rows.children].forEach((row, index) => {
           // Items[3].Quantity vagy Quantity: az utolsó pont utáni rész kell.
           const rename = (name: string) => `Items[${index}].${name.split(".").pop()}`;
           const fields = row.querySelectorAll<HTMLInputElement | HTMLSelectElement>("[name]");
           for (const field of fields) {
               if (field.name === "__Invariant") {
                   // Az ASP.NET rejtett mezője: az értéke egy számmező neve.
                   field.value = rename(field.value);
               } else {
                   field.name = rename(field.name);
                   field.id = field.name.replace(/\W/g, "_");
               }
           }
       });
       showTotals();
   }
   ```

   A `focus()` apróság, de aki naponta húsz rendelést rögzít, annak ez a különbség az egér és a billentyűzet között.
6. Mindkét gomb `type="button"`. Enélkül a gomb alapértelmezése `submit`, és az *Új sor* elküldené az űrlapot.

**Mentés: mi változott?** Módosításkor háromféle sor jön vissza: ami megmaradt, ami új, és van, ami nem jön vissza, mert kitörölték. A `Purchasing/PurchaseService.cs`-ben:

```csharp
// Ami nem jött vissza az űrlappal, azt a felhasználó kitörölte.
purchase.Items.RemoveAll(item => form.Items.All(row => row.Id != item.Id));
List<PurchaseItem> saved = purchase.Items.ToList();
foreach (PurchaseRowViewModel row in form.Items)
{
    PurchaseItem? item = saved.Find(i => i.Id == row.Id);
    if (item is null)
    {
        item = new PurchaseItem();
        purchase.Items.Add(item);
    }
    item.MaterialId = row.MaterialId!.Value;
    item.Quantity = row.Quantity!.Value;
    // Az ár soha nem az űrlapból jön.
    item.UnitPrice = prices[item.MaterialId];
}
```

A listából kivett tételt az EF törli az adatbázisból is, mert a `PurchaseItem` rendelés nélkül nem létezhet (kötelező kapcsolat). Ehhez a rendelést a tételeivel együtt kell betölteni: `Include(p => p.Items)`.

**Képernyőkép:**

<!-- kép: web_purchase -->
<p class="figure"><img class="shot" src="img/web_purchase.png" alt="Új anyagrendelés: beszállító, határidő, három tétel, soronkénti és teljes összeg" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Három sor, a középső törlése, *Mentés* | két tétel, a harmadik nem veszett el |
| Módosítás: egy sor törlése, egy átírása, egy új | mind a három változás látszik, az átírt sor azonosítója a régi |
| Minden sor törlése, *Mentés* | „Legalább egy tétel kell.” |
| Kétszer ugyanaz az anyag | a **második** sor alatt: „Ez az anyag már szerepel feljebb.” |

A legutolsó hibát a `CheckAsync` találja meg (8.1), és a sor nevével adja vissza: `new FormError($"Items[{i}].MaterialId", …)`. Mivel ugyanaz a név, mint az űrlapmezőé, az üzenet a megfelelő sorba kerül.

> **Figyeld meg: a hézag csendben töröl.** Vedd ki a törlés utáni `renumber()` hívást, és töröld a három sor közül a középsőt. Nincs hibaüzenet, a mentés sikeres, és a harmadik tétel eltűnt. A kötés a hiányzó `[1]`-nél abbahagyta, neki ez egy egyelemű lista. Ez a fej–tétel űrlapok leggyakoribb hibája, és csak akkor derül ki, amikor a beszállító kevesebb agyagot hoz.

> **Figyeld meg: a tételek nem módosítják a fejet.** A 8.4 változatszáma az a sor, amelyik megváltozott. Ha két munkatárs csak a mennyiségeket írja át, a `Purchases` sora érintetlen marad, a `Version` is, és az ütközést senki nem veszi észre. Ezért van a fejen egy `ModifiedAt`, amelyet minden mentés átír. Vedd ki, és az `Edit_OnlyARowChangedMeanwhile_IsConflict` teszt piros lesz.

> **Figyeld meg: a rejtett `__Invariant` mező.** A `type="number"` mező mellé az ASP.NET egy rejtett mezőt is tesz: `name="__Invariant" value="Items[0].Quantity"`. Ezzel jelzi, hogy annak a mezőnek az értékét ne magyarul olvassa, hiszen a böngésző tizedespontot küld (4.2). Az első változatunk ezt is átnevezte `Items[0].__Invariant`-ra. Egész számoknál semmi nem látszik belőle, a 2,5 kilós tétel viszont hibás értéket jelezne.

> **Jó tudni: van más megoldás is.** Ha minden sor elé kerül egy rejtett `Items.Index` mező egy tetszőleges kulccsal (`Items.Index=a1`, `Items[a1].Quantity=5`), a kötés a kulcsokon megy végig, és nem kell újraszámozni. Cserébe hiba esetén a kiszolgáló 0-tól számozott sorokat rajzol vissza, a hibaüzenetek viszont az `a1` névhez tartoznak, és nem jelennek meg. Ezért maradtunk az újraszámozásnál.

> **Jó tudni: hány sor fér bele?** Egy űrlap alapbeállítással legfeljebb 1024 értéket küldhet. Nálunk egy sor négy érték, tehát a 255. sor körül a kérés `400`-as hibával elakad, mielőtt az actionhöz érne. Ennyi tételt kézzel nem ír be senki, azt fájlból töltik be (30.3).

---

## 29.2 Egymástól függő legördülők

**Cél:** az anyagok listája mindig a kiválasztott beszállítóé legyen.

Ez a „megye, aztán település” feladat, csak más szavakkal. Három dolgot kell megoldani: honnan jön a második lista, mi legyen azzal, amit már kiválasztottak, és mi történik hiba után.

**Működés:**

1. Egy JSON-választ adó action a `PurchasesController`-ben:

   ```csharp
   // GET: /admin/purchases/materials?supplierId=2: a legördülőkbe, JSON-ban
   public async Task<IActionResult> Materials(int supplierId)
   {
       return Json(await purchaseService.GetMaterialsAsync(supplierId));
   }
   ```

   A címét a nézet írja a legördülőre (`data-materials-url="@Url.Action("Materials")"`), így a szkriptben nincs beégetett cím.
2. A beszállító váltása. Ha már van kitöltött sor, előbb kérdez:

   ```ts
   async function changeSupplier(): Promise<void> {
       const hasMaterial = [...rows.querySelectorAll("select")].some(s => s.value !== "");
       if (hasMaterial && !confirm("Más beszállítónál más az árlista, a tételek törlődnek. Folytatod?")) {
           supplier.value = chosenSupplier;
           return;
       }
       chosenSupplier = supplier.value;
       setMaterials([]);

       // Ha gyorsan vált kétszer, az első válasza ne írja felül a másodikat.
       request.abort();
       request = new AbortController();
       if (chosenSupplier !== "") {
           const url = `${supplier.dataset.materialsUrl}?supplierId=${chosenSupplier}`;
           setMaterials(await getJson<MaterialItem[]>(url, request.signal));
       }
   }
   ```

3. A `setMaterials` a **sablon** legördülőjét tölti fel, majd egyetlen üres sorral indul újra. Minden későbbi *Új sor* már ezt a listát másolja.
4. Az oldal első megjelenésekor és hiba után nem a szkript, hanem a szerver tölti fel a listát. A `ShowFormAsync` ezért a `form.SupplierId` alapján kéri le az anyagokat, ahogy a 4.1-ben a kategóriákat.
5. A szerver nem hiszi el, hogy a kettő összetartozik. A böngészőben bárki átírhat egy `value`-t, ezért a `CheckAsync` ezt is megnézi:

   ```csharp
   if (materials.All(m => m.Id != materialId))
   {
       errors.Add(new FormError(field, "Ezt nem ez a beszállító árulja."));
   }
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Agyagbánya Kft.*, egy tétel, majd *Fonalvilág Bt.*, *Mégse* | az *Agyagbánya* marad, a tétel is |
| Ugyanez, *OK* | egy üres sor, benne három fonal |
| Hibás mennyiség, *Mentés* (a böngésző ellenőrzése nélkül) | az oldal újra megjelenik, a legördülők tele vannak, a választás megmaradt |
| F12, *Network*, lassított kapcsolat, két gyors váltás | a másodikként választott beszállító anyagai látszanak |

> **Figyeld meg: a lassú válasz.** Az `AbortController` nélkül a két válasz sorrendjét a hálózat dönti el. Ha az elsőé később ér be, a *Fonalvilág* neve alatt agyagok sorakoznak. A saját gépeden soha nem fordul elő, telefonon, térerő szélén igen. A böngészős teszt az első választ szándékosan 700 ezredmásodpercig visszatartja.

> **Jó tudni: ha ötszáz anyag van.** A legördülő húsz-harminc elemig kényelmes. Fölötte keresőmező kell, amely gépelés közben kérdez (7.3), és csak a talált tízet mutatja. Ugyanez a helyzet a települések listájával: megyénként is több száz van.

---

## 29.3 Címkék jelölőnégyzettel

**Cél:** egy termékhez több címke is tartozhat (*Ajándéknak*, *Kezdőknek*), a boltban pedig címkére lehet szűrni.

A 10.2 jelentkezése is több-több kapcsolat volt, de ott a kapcsolótáblának saját adatai voltak, ezért saját osztályt kapott. A címkénél csak az számít, hogy van-e kapcsolat. Ilyenkor a kapcsolótáblát az EF Core elkészíti magától.

**Működés:**

1. Két lista, egymás felé. Más nem kell hozzá:

   ```csharp
   // Models/Tag.cs
   public List<Product> Products { get; set; } = [];
   ```

   ```csharp
   // Models/Product.cs
   public List<Tag> Tags { get; set; } = [];
   ```

   Az `Add-Migration AddProductTags` ebből egy `ProductTag` nevű táblát készít `ProductsId` és `TagsId` oszloppal, a kettő együtt a kulcs.
2. Az űrlapmodellben a bejelölt azonosítók és a kínálat két külön lista (`TagIds` és `Tags`). A nézetben minden jelölőnégyzetnek **ugyanaz a neve**, csak az értéke más:

   ```html
   <input type="checkbox" name="TagIds" value="@tag.Id" id="tag-@tag.Id"
          checked="@Model.TagIds.Contains(tag.Id)" class="form-check-input" />
   ```

   A Razor a `checked="false"` attribútumot kihagyja, a `true`-ból pedig `checked="checked"` lesz.
3. A mentés a `ProductService`-ben:

   ```csharp
   List<Tag> tags = await context.Tags
       .Where(t => form.TagIds.Contains(t.Id))
       .ToListAsync();
   product.Tags.Clear();
   product.Tags.AddRange(tags);
   ```

   Ez kegyetlennek látszik, pedig nem töröl ki mindent. Az EF a mentéskor hasonlítja össze a régi és az új listát. Ha az 1, 2, 3 címkéből 2, 3, 4 lesz, a naplóban egyetlen `DELETE` és egyetlen `INSERT` látszik.
4. A szűrés egy feltétel: `.Where(p => tagId == null || p.Tags.Any(t => t.Id == tagId))`.

**Képernyőkép:**

<!-- kép: web_tags -->
<p class="figure"><img class="shot" src="img/web_tags.png" alt="A bolt „Természetes anyag” címkére szűrve, két termékkel" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Két címke bejelölése, *Mentés*, *Módosítás* újra | ugyanaz a kettő van bejelölve |
| Minden pipa kivétele, *Mentés* | a termékhez nem tartozik címke |
| Üres név és egy új pipa, *Mentés* | hibaüzenet, és az új pipa megmaradt |

> **Figyeld meg: az üres és a hiányzó.** A be nem jelölt négyzetet a böngésző egyáltalán nem küldi el. Ha egy sincs bejelölve, a kérésben nincs `TagIds`, a modellben pedig üres lista marad. Ezért a szerver nem tudja megkülönböztetni azt, hogy „vegyél le mindent” attól, hogy „ezen az űrlapon nincsenek is címkék”. Ha egy másik oldal vagy egy API is menti a terméket, és nem küld címkéket, az összeset letörli. Az API-ban (14.1) ezért legyen a mező `null`, ha nem küldték, és csak akkor nyúlj a listához, ha nem `null`.

> **Figyeld meg: `Include` nélkül.** Ha a terméket a címkéi nélkül töltöd be, a `Tags` üres. A `Clear` nem töröl semmit, az `AddRange` pedig a már meglévőket is beszúrná: `Violation of PRIMARY KEY constraint 'PK_ProductTag'`. Ezért került az `Include(p => p.Tags)` a `FindAsync`-be.

---

## 29.4 Több lépésben

**Cél:** egy iskola vagy egy cég saját foglalkozást kérhet: mit és mikor, kik jönnek, végül ellenőrzés és elküldés. Bármikor félbehagyhatja, és másnap, másik gépről folytathatja.

**Oldalak:** `/grouprequests`, `/grouprequests/plan`, `/grouprequests/contact`, `/grouprequests/summary`

> **Elmélet: hol várakozzon a félkész adat?**
>
> | Hely | Előnye | Hátránya |
> |---|---|---|
> | rejtett mezők, lépésről lépésre visszaküldve | a szerver nem tárol semmit | az *Előző* gomb és az oldal bezárása mindent eldob; a felhasználó átírhatja |
> | `TempData`, `Session` | kevés kód | húsz perc tétlenség után üres; két lapon összekeveredik |
> | egyetlen oldal, a lépéseket JavaScript váltja | gyors | a mentést és a folytatást ez sem oldja meg |
> | **piszkozat az adatbázisban** | napokkal később, másik gépen is megvan | be kell lépni hozzá; a régi piszkozatokat takarítani kell |
>
> Két-három rövid lépésnél az első is elég. Ahol az emberek félbehagyják (pályázat, biztosítás, jelentkezés), ott a negyedik kell.

**Működés:**

1. A `GroupRequest` entitás minden mezője lehet `null`, mert a piszkozatból bármi hiányozhat. A `SubmittedAt` dönti el, hogy piszkozat-e. Egy felhasználónak egyszerre egy lehet, ezt szűrt egyedi index tartja be:

   ```csharp
   // Egy felhasználónak egyszerre egy félbehagyott kérése lehet.
   modelBuilder.Entity<GroupRequest>()
       .HasIndex(r => r.UserId)
       .IsUnique()
       .HasFilter("[SubmittedAt] IS NULL");
   ```

2. **Minden lépésnek saját űrlapmodellje van**, csak a saját szabályaival: `GroupPlanStep` és `GroupContactStep`. Mindkettő tud olvasni a piszkozatból (`From`) és írni bele (`CopyTo`). A „legalább két héttel előre” szabály egy kis saját attribútum, mint az 5.3-ban: `[DaysAhead(14, ErrorMessage = "…")]`.
3. Egy lépés mentése. Az oldalon két elküldő gomb van, a másodiknak neve és értéke is:

   ```html
   <button type="submit" class="btn btn-primary">Tovább</button>
   <button type="submit" name="later" value="true" formnovalidate class="btn btn-outline-secondary">Mentem, később folytatom</button>
   ```

   ```csharp
   // POST: /grouprequests/plan
   [HttpPost]
   public async Task<IActionResult> Plan(GroupPlanStep step, bool later)
   {
       if (!CanSave(later))
       {
           return await ShowPlanAsync(step);
       }
       await requests.SaveAsync(UserId, step.CopyTo);
       return later ? ContinueLater() : RedirectToAction(nameof(Contact));
   }
   ```

   Csak annak a gombnak a neve megy el, amelyikre kattintottak. A `formnovalidate` a böngésző ellenőrzését kapcsolja ki ennél az egy gombnál.
4. Félbehagyáskor az **üres** mező nem baj, a **rosszul kitöltött** igen. Ami egy `nvarchar(30)` oszlopba nem fér bele, az piszkozatként sem menthető:

   ```csharp
   private bool CanSave(bool later)
   {
       return ModelState.IsValid || later && ModelState.Values.All(entry =>
           entry.ValidationState != ModelValidationState.Invalid
           || string.IsNullOrEmpty(entry.AttemptedValue));
   }
   ```

5. A címsorba bárki beírhatja a harmadik lépés címét. Minden lépés megnyitásakor végignézzük az előzőeket, ugyanazokkal a szabályokkal, amelyekkel mentettük őket:

   ```csharp
   // Az első lépés, amely még nincs kész; null, ha a kért oldal megnyitható.
   private IActionResult? FindUnfinished(GroupRequest? draft, string page)
   {
       string? unfinished = !TryValidateModel(GroupPlanStep.From(draft)) ? nameof(Plan)
           : page == nameof(Summary) && !TryValidateModel(GroupContactStep.From(draft))
               ? nameof(Contact)
           : null;
       // …
   ```

   A `TryValidateModel` a modellkötéskor lefutó ellenőrzés, csak kézzel indítva.
6. Az elküldés ugyanezt futtatja le, és a változatszámmal azt is megnézi, hogy azt küldi-e el, amit a felhasználó átnézett. A visszaigazoló levél ugyanabban a mentésben kerül a kimenő postaládába (20.2). Az elküldött kérések a munkatársnál a `/admin/grouprequests` listájában jelennek meg.

**Képernyőkép:**

<!-- kép: web_steps -->
<p class="figure"><img class="shot" src="img/web_steps.png" alt="A harmadik lépés: a kérés összefoglalása, Elküldöm és Módosítom" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Csak a létszámot töltöd ki, *Mentem, később folytatom* | a listában „piszkozat”, a *Folytatom* után a létszám megvan |
| Ugyanez 500 fővel | hibaüzenet: 6 és 40 fő között |
| A *3. Ellenőrzés* fülre kattintasz, amíg az első lépés félkész | az első lépés, felette: „Előbb ezt a lépést fejezd be.” |
| Az ellenőrzés oldalán állsz, másik lapon átírod a létszámot, *Elküldöm* | „Közben egy másik lapon módosítottad. Nézd át újra.” |
| *Run All Tests* | 214 zöld teszt |

> **Figyeld meg: ami tegnap jó volt, ma már nem.** A piszkozat szeptember elsején készült, szeptember huszadikára. Aki tizedikén folytatja, annál az első lépés rég kész, a „két héttel előre” szabálynak viszont már nem felel meg. Ezért nem elég lépésenként ellenőrizni és egy `IsStep1Done` oszlopot tárolni. Az elküldés mindent újra ellenőriz, és ha kell, visszavisz az első lépéshez. A `Submit_DateTooCloseByNow_GoesBackToTheFirstStep` teszt pontosan ezt játssza el.

> **Figyeld meg: a dupla kattintás itt kétféleképpen fáj.** Az első lépésnél két egyszerre érkező kérés két piszkozatot szúrna be, ezt az egyedi index állítja meg. Később pedig mindkettő ugyanazt a sort írná, és a változatszám miatt a második kap `DbUpdateConcurrencyException`-t. A felhasználó egyikről sem tehet. A `SaveAsync` ezért elkapja a hibát, és még egyszer megpróbálja, az új állapotból kiindulva. Az utódosztály miatt (`DbUpdateConcurrencyException : DbUpdateException`) egyetlen `catch` elég.

## Mi a hiba?

**A)** Öt tétel látszik az űrlapon, a mentés után mégis csak egy marad.

```html
@foreach (PurchaseRowViewModel item in Model.Items)
{
    <input name="Items[0].Quantity" value="@item.Quantity" />
}
```

**B)** Két **új** sort veszel fel egyszerre, és csak a második mentődik el. Miért?

```csharp
foreach (PurchaseRowViewModel row in form.Items)
{
    PurchaseItem? item = purchase.Items.Find(i => i.Id == row.Id);
    if (item is null)
    {
        item = new PurchaseItem();
        purchase.Items.Add(item);
    }
    …
}
```

**C)** Az *Új sor* gomb megnyomásakor az oldal újratöltődik, és hibaüzenetek jelennek meg.

```html
<button id="add-row" class="btn btn-outline-primary">Új sor</button>
```

**D)** Egy felhasználó 1 forintért rendelt 200 zsák agyagot. Mit kell kivenni az űrlapmodellből?

```csharp
public class PurchaseRowViewModel
{
    public int? MaterialId { get; set; }
    public int? Quantity { get; set; }
    public int UnitPrice { get; set; }
}
```

**E)** Mi történik annál a terméknél, amelyet egy régi mobilalkalmazás ment el, amely még nem tud a címkékről?

```csharp
product.Tags = await context.Tags
    .Where(t => request.TagIds.Contains(t.Id)).ToListAsync();
```

## Gyakorló feladatok

1. **Sorrend.** A tételeket fel-le lehessen mozgatni két gombbal, és a sorrend maradjon meg. Milyen új oszlop kell hozzá, és ki tölti ki: a böngésző vagy a szerver?
2. **JavaScript nélkül is.** Az *Új sor* legyen `formaction`-nel küldött gomb, amely egy üres sorral egészíti ki a listát, és mentés nélkül mutatja újra az űrlapot. Miért kell előtte a `ModelState.Clear()`?
3. **Egység és tizedes.** A mennyiség lehessen 2,5 kg is, de csak annál az anyagnál, amelyiket kilóra mérik. Hol dől el, hogy melyiknél szabad?
4. **Címkék karbantartása.** A munkatárs vehessen fel és nevezhessen át címkét, és egyet összevonhasson egy másikkal: a termékek ne vesszenek el. A 28.3 archívumából visszahozott termékről hiányoznak a címkék. Miért, és hol javítanád?
5. **Régi piszkozatok.** Fél évnél régebbi piszkozat ne maradjon az adatbázisban. Hová kerül a takarítás (20.3), és kell-e előtte levél?
6. **Alkategóriák.** A kategóriának lehessen szülője (*Textil → Szövés*). Írd meg a függő legördülőt hozzá, és oldd meg, hogy egy kategória ne lehessen a saját unokája gyereke.

> **Interjún.** A „hogyan küldenél el egy számlát a tételeivel?” kérdésre két jó válasz van: indexelt mezőnevek egy hagyományos űrlapon, vagy JSON egy API-nak. Mondd el, melyik mikor jó, és utána azt, amit kevesen szoktak: honnan tudod, melyik sort törölték, és mi történik, ha ketten szerkesztik ugyanazt a rendelést.

---

# 30 – Jóváhagyás, tömeges művelet, import, irányítópult

| | |
|---|---|
| **Témakör** | jóváhagyási folyamat (*workflow*) állapotokkal, négy szem elvvel és összeghatárral; tömeges művelet kijelölt sorokon; CSV- és Excel-fájl betöltése előnézettel; irányítópult (*dashboard*) diagrammal |
| **Előfeltétel** | 29. fejezet |
| **Emlékeztető** | erőforrás-alapú jogosultság: 19.1; változatszám: 8.4; kimenő postaláda: 20.2; feltöltés: 18.1; CSP: 19.5 |
| **Becsült idő** | 1 hét (kb. 6 óra) |
| **Mintakód** | [`samples/CH30`](samples/CH30): a fejezet végi állapot; innen indulsz: [`CH29`](samples/CH29) |

A 29. fejezetben bárki rendelhetett bármennyiért. Egy valódi cégnél az első kérdés az, hogy **ki hagyta jóvá**, a második az, hogy *száz rendelésnél is egyenként kell-e kattintani*, a harmadik az, hogy *a beszállító az árlistát Excelben küldi, ki gépeli be*, a negyediket pedig a tulajdonos teszi fel: *hogy állunk*. Ez a fejezet ezt a négyet építi meg.

**Olvasnivaló a fejezethez:** [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0) (Microsoft Learn, angolul), [CsvHelper](https://joshclose.github.io/CsvHelper/), [Chart.js](https://www.chartjs.org/docs/latest/) (angolul).

---

## 30.1 Beküldés és jóváhagyás

**Cél:** a rendelés piszkozatként indul, beküldik, és egy másik munkatárs jóváhagyja vagy indoklással elutasítja. Utólag is látszik, ki, mikor, mit döntött.

**Oldalak:** `/admin/purchases/details/3`, `/admin/approvals`

> **Új elem: állapotgép**
>
> A folyamat néhány **állapot** és a köztük megengedett **lépések**. Papíron ez egy rajz nyilakkal, kódban egy táblázat:
>
> | Miből? | Mit tesznek? | Mi lesz? |
> |---|---|---|
> | Piszkozat | beküldik | Jóváhagyásra vár |
> | Jóváhagyásra vár | visszavonják | Piszkozat |
> | Jóváhagyásra vár | jóváhagyják | Jóváhagyva |
> | Jóváhagyásra vár | elutasítják | Elutasítva |
> | Elutasítva | újra beküldik | Jóváhagyásra vár |
> | Jóváhagyva | megérkezik az áru | Megérkezett |
>
> Ami nincs benne, az tilos. Nem kell külön leírni, hogy a megérkezett rendelést nem lehet elutasítani.

**Működés:**

1. Két enum: `PurchaseStatus` (hol tart) és `PurchaseAction` (mit tesznek vele). A táblázat a `Purchasing/PurchaseFlow.cs`:

   ```csharp
   private static readonly Dictionary<(PurchaseStatus, PurchaseAction), PurchaseStatus> steps = new()
   {
       [(PurchaseStatus.Draft, PurchaseAction.Submit)] = PurchaseStatus.Submitted,
       [(PurchaseStatus.Rejected, PurchaseAction.Submit)] = PurchaseStatus.Submitted,
       [(PurchaseStatus.Submitted, PurchaseAction.Withdraw)] = PurchaseStatus.Draft,
       [(PurchaseStatus.Submitted, PurchaseAction.Approve)] = PurchaseStatus.Approved,
       [(PurchaseStatus.Submitted, PurchaseAction.Reject)] = PurchaseStatus.Rejected,
       [(PurchaseStatus.Approved, PurchaseAction.Receive)] = PurchaseStatus.Received
   };

   public static bool Allows(PurchaseStatus from, PurchaseAction action)
   {
       return steps.ContainsKey((from, action));
   }
   ```

   A nézet ugyanebből tudja, melyik gombot rajzolja ki. Egy új állapot egy új sor, nem tíz új `if`.
2. A `PurchaseEvent` a napló: ki, mikor, mit, miért. Csak beszúrunk bele, soha nem írjuk át. Minden lépés ugyanazon az egy metóduson megy át:

   ```csharp
   purchase.Status = PurchaseFlow.Next(purchase.Status, step.Kind);
   if (step.Kind == PurchaseAction.Submit)
   {
       purchase.SubmittedById = userId;
   }
   purchase.Events.Add(new PurchaseEvent
   {
       Action = step.Kind, UserId = userId,
       Reason = step.Reason, CreatedAt = DateTime.Now
   });
   Notify(purchase, step);
   return await SaveAsync(purchase, step.Version);
   ```

   A `Notify` a döntésről levelet tesz a kimenő postaládába. Az állapot, a napló és a levél egyetlen mentés: vagy mind megvan, vagy egyik sem.
3. **Ki hagyhatja jóvá?** Nem elég egy szerepkör, mert a válasz a rendeléstől is függ. Az `AppUser` egy új mezőt kap, az `ApprovalLimit`-et: mekkora összegig dönthet. A `null` azt jelenti, hogy semekkoráig. A szabály a 19.1 mintájára:

   ```csharp
   // Az adatbázisból, nem a sütiből: a visszavont keret azonnal él.
   AppUser? user = await userManager.GetUserAsync(context.User);
   if (user is not null
       && user.Id != purchase.SubmittedById
       && user.ApprovalLimit >= purchase.Total)
   {
       context.Succeed(requirement);
   }
   ```

   A keretet a *Felhasználók* oldalon lehet megadni, a sajátját senki nem állíthatja.
4. A 19.1 kezelője `AddSingleton` volt, ez `AddScoped`, mert a `UserManager` is az. `AddSingleton`-nal az alkalmazás el sem indul.
5. Beküldés után a rendelés nem szerkeszthető, a `GET` és a `POST` is visszairányít. A jóváhagyó azt hagyja jóvá, amit lát.
6. Minden gomb űrlapja elküldi a változatszámot is. Ha az oldal megnyitása óta visszavonták, átírták és újra beküldték, akkor a jóváhagyó már nem azt látja, ami az adatbázisban van:

   ```csharp
   context.Entry(purchase).Property(p => p.Version).OriginalValue = version;
   try
   {
       await context.SaveChangesAsync();
       return StepResult.Done;
   }
   catch (DbUpdateConcurrencyException)
   {
       // A félbemaradt módosítás ne menjen rá a következő mentésre.
       context.ChangeTracker.Clear();
       return StepResult.Changed;
   }
   ```

**Képernyőkép:**

<!-- kép: web_approval -->
<p class="figure"><img class="shot" src="img/web_approval.png" alt="Anyagrendelés jóváhagyásra várva: tételek, előzmények, Jóváhagyás gomb, elutasítás indoklással" width="560"></p>

**Ellenőrizd** két munkatárssal, két böngészőben (a második lehet privát ablak):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Anna beküldi, majd megnyitja újra | nincs *Módosítás*, és nincs *Jóváhagyás* sem |
| Béla kerete 100 000 Ft, a rendelés 186 000 Ft | Béla látja a rendelést, a gombot nem |
| *Elutasítás* indoklás nélkül | a böngésző kéri az indoklást, a szerver is elutasítaná |
| Béla elutasítja, Anna javítja és újra beküldi | az *Előzmények* között három sor, időrendben: beküldés, elutasítás, újabb beküldés |

> **Figyeld meg: ki az a „másik”?** Az első gondolat: aki felvette, ne hagyhassa jóvá. Ez kevés. Anna felveszi, Béla átírja a tízet százra, beküldi, és jóvá is hagyja, hiszen nem ő vette fel. A szabály ezért a **beküldőre** szól: aki a végleges változatot beküldte, az látta, aki jóváhagyja, az egy másik ember. Ez a négy szem elv (*four-eyes principle*).

> **Figyeld meg: a be nem töltött tétel nulla forint.** A `Total` a tételekből számol. Ha a `FindAsync`-ből kimarad az `Include(p => p.Items)`, a lista üres, az összeg 0, és **bármekkora** rendelés belefér **bármekkora** keretbe. Nincs kivétel, nincs figyelmeztetés, a gomb megjelenik. Az `Approve_AboveLimit_IsForbidden` teszt ezt azonnal megfogja. Jogosultságnál mindig nézd meg, merre hibázik a kód, ha hiányzik egy adat: a zárt ajtó felé, vagy a nyitott felé.

> **Jó tudni: mikor kell ennél több?** Egy ilyen táblázat öt-tíz állapotig kényelmes. Ha a jóváhagyás több lépcsős, a lépcsők összegtől függenek, helyettesítés és határidő is van, akkor a folyamat maga is adat lesz, amelyet az ügyfél szerkeszt. Ezt ne írd meg nulláról: vannak hozzá kész munkafolyamat-motorok (például az Elsa Workflows), és sok cégnél ez a feladat eleve nem az alkalmazásé, hanem a vállalatirányítási rendszeré.

---

## 30.2 Tömeges művelet

**Cél:** Béla húsz rendelésből kipipál tizenkettőt, és egy gombbal jóváhagyja őket. Ha valamelyikkel baj van, a többi attól még menjen végbe.

**Oldalak:** `/admin/approvals`

**Működés:**

1. A táblázat egyetlen űrlapban van. A jelölőnégyzetek neve közös, mint a 29.3-ban, a változatszámok viszont egy szótárba kerülnek, a rendelés száma a kulcs:

   ```html
   <input type="checkbox" name="selected" value="@row.Purchase.Id"
          disabled="@(!row.CanApprove)" />
   <input type="hidden" name="versions[@row.Purchase.Id]"
          value="@Convert.ToBase64String(row.Purchase.Version)" />
   ```

   ```csharp
   // POST: /admin/approvals/approve
   [HttpPost]
   public async Task<IActionResult> Approve(
       List<int> selected, Dictionary<int, byte[]> versions)
   ```

   A lista csak a kipipált számokat tartalmazza, a szótár mindegyiket. A kettőt az azonosító köti össze, nem a sorrend.
2. Az action egyenként megy végig rajtuk. Mindegyiknél újra ellenőrzi a jogosultságot, és mindegyik külön mentés:

   ```csharp
   // null, ha sikerült; különben az oka. Minden rendelés külön mentés.
   private async Task<string?> ApproveOneAsync(int id, byte[] version)
   {
       Purchase? purchase = await purchaseService.FindAsync(id);
       if (purchase is null
           || !await approvalService.CanApproveAsync(User, purchase))
       {
           return "nem hagyhatod jóvá";
       }
       StepResult result = await approvalService.StepAsync(purchase,
           new PurchaseStep { Kind = PurchaseAction.Approve, Version = version },
           userManager.GetUserId(User)!);
       return result == StepResult.Done ? null : "közben megváltozott";
   }
   ```

3. A végén egy összesítés: hány sikerült, melyik maradt ki, és miért. „A művelet részben sikertelen” nem hibaüzenet, mert a felhasználó nem tudja, mit tegyen.
4. A *mindet kijelöli* négyzet a `Scripts/bulk-select.ts`. Bármelyik táblázathoz jó, mert csak `data-` attribútumokat keres:

   ```ts
   const refresh = () => {
       const count = boxes.filter(box => box.checked).length;
       all.checked = count > 0 && count === boxes.length;
       // Se nem üres, se nem pipa: néhány ki van jelölve. HTML-ből nem adható meg.
       all.indeterminate = count > 0 && count < boxes.length;
       find("[data-selected-count]", form).textContent = String(count);
       find<HTMLButtonElement>("[type=submit]", form).disabled = count === 0;
   };
   ```

**Képernyőkép:**

<!-- kép: web_approvals -->
<p class="figure"><img class="shot" src="img/web_approvals.png" alt="Négy jóváhagyásra váró rendelés, kettő kijelölve, egy nem jelölhető ki, a gombon a kijelöltek száma" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Két sor kijelölése | a fejlécben vonal, a gombon (2) |
| Közben Anna az egyiket visszavonja és újra beküldi, Béla jóváhagy | „Jóváhagyva: 1 rendelés.” és „Kimaradt: 2. (közben megváltozott)” |
| F12, a letiltott négyzet `disabled` attribútumának törlése, kijelölés, küldés | „Kimaradt: 3. (nem hagyhatod jóvá)” |

> **Elmélet: mindent vagy semmit, vagy amennyit lehet?**
>
> | | Egy tranzakció | Tételenként külön |
> |---|---|---|
> | Egy hibás sor | az egész elmarad | a többi elkészül |
> | Mikor jó? | az adatok csak együtt értelmesek (átutalás két számla között) | független döntések (jóváhagyás, levelek újraküldése) |
> | Mit mond a felhasználónak? | melyik miatt állt meg | mi készült el, és mi nem |
>
> Mindkettő jó. Az a baj, ha senki nem döntötte el, és a ciklus a hetediknél elszáll.

> **Figyeld meg: a hibás mentés tovább él.** Ütközés után a DbContext továbbra is módosítottnak tartja a rendelést. A következő rendelés mentésekor ezt is újra menteni próbálná, megint ütközne, és onnantól **minden** további sor hibás lenne. Ezért kell a `ChangeTracker.Clear()`. Vedd ki, és a `Bulk_OneProblem_DoesNotStopTheRest` teszt piros. Ugyanez a csapda vár minden olyan ciklusban, amely egyetlen contexttel sokszor ment, például a háttérmunkásban.

> **Jó tudni: törölni így ne.** Kijelölt sorok törlésénél két dolog kell még: megerősítés, amely kiírja a darabszámot, és visszavonás (17.3). A „mindet kijelöli” ráadásul csak a látható lapot jelenti. Ha a keresésnek 3 000 találata van, és a felhasználó mindet szeretné, akkor nem azonosítókat, hanem magát a szűrőt kell elküldeni, és a művelet a háttérbe való.

---

## 30.3 Árlista betöltése fájlból

**Cél:** a beszállító új árlistája egy CSV- vagy Excel-fájl. A munkatárs feltölti, **előnézetben** látja, mi változna, és csak utána veszi át.

**Oldalak:** `/admin/imports/create`, `/admin/imports/details/3`

**Csomagok:** `CsvHelper` (34-es) és `ClosedXML` (0.105-ös, az `.xlsx`-hez Excel nélkül is).

> **Jó tudni: a CsvHelper 34-es változata új könyvtár a régi néven.** A neten talált példák többsége a korábbi változatokhoz készült (`CsvConfiguration`, `CsvParser`, `ClassMap`), és a 34-essel nem fordul le. Ha egy példa nem megy, először nézd meg, melyik főverzióhoz írták.

**Működés:** három lépés, mindegyik külön osztály, mert külön romlik el.

1. **Fájlból táblázat** (`Files/TableReader.cs`). Mindkét formátumból ugyanaz lesz: sorszám és szövegek. Az elválasztójelet a könyvtár találja ki, a kódolást mi:

   ```csharp
   // Az Excel sima „CSV” mentése nem UTF-8, hanem a régi közép-európai kódlap.
   private static string Decode(byte[] content)
   {
       try
       {
           UTF8Encoding strict = new(encoderShouldEmitUTF8Identifier: false,
               throwOnInvalidBytes: true);
           return strict.GetString(content).TrimStart('\uFEFF');
       }
       catch (DecoderFallbackException)
       {
           return Encoding.GetEncoding(1250).GetString(content);
       }
   }
   ```

   Az 1250-es kódlap a .NET-ben nem jön magától, egyszer be kell jelenteni: `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);`. Bármi, ami a beolvasás közben elszáll (átnevezett kép, félbeszakadt letöltés, lezáratlan idézőjel), egyetlen `ImportFormatException` lesz, magyar üzenettel.
2. **Táblázatból árlista** (`Purchasing/PriceList.cs`). Az oszlopokat a fejléc **neve** alapján keresi, soronként ellenőriz, és nem áll meg az első hibánál:

   ```csharp
   // Név szerint, nem hely szerint: a beszállító bármikor beszúrhat egy oszlopot.
   string[] header = table[0].Cells;
   int[] positions = columns.Select(name => Array.FindIndex(header,
       cell => cell.Equals(name, StringComparison.OrdinalIgnoreCase))).ToArray();
   ```

   Az ár lehet `5900`, `5 900`, `5900,00` és `5 900 Ft` is. Ami nem az, abból hiba lesz, nem nulla.
3. **Összehasonlítás a meglévővel** (`PriceImportService`). Minden sor új, változik, ugyanaz vagy hibás. Az eredmény a `PriceImports` táblába kerül, az árlistához még senki nem nyúlt.

**Hol vannak a sorok az előnézet és az átvétel között?** Rejtett mezőben nem lehetnek, mert ott átírhatók. A fájlt újra feltöltetni kényelmetlen. Ezért az adatbázisban várnak, de nem külön táblában, hiszen egyesével senki nem kérdezi le őket. Egy JSON-oszlopba kerülnek:

```csharp
// A feltöltött sorokat mindig egyben olvassuk és írjuk.
modelBuilder.Entity<PriceImport>()
    .ComplexCollection(i => i.Rows, rows => rows.ToJson());
```

A `PriceImport.Rows` a kódban továbbra is egy `List<PriceImportRow>`, az adatbázisban egyetlen `nvarchar(max)` érték.

**Az átvétel** újra összehasonlít. Ha közben bárki módosította az árlistát, az előnézet már nem igaz:

```csharp
// Ugyanaz történne most is, mint amit az előnézet mutatott?
List<PriceImportRow> fresh = await CompareAsync(import.SupplierId, import.Rows);
if (!fresh.SequenceEqual(import.Rows))
{
    import.Rows = fresh;
    await context.SaveChangesAsync();
    return ImportResult.Changed;
}
```

A `PriceImportRow` egy `record`, ezért a `SequenceEqual` az értékeket hasonlítja össze.

**Képernyőkép:**

<!-- kép: web_import -->
<p class="figure"><img class="shot" src="img/web_import.png" alt="Árlista előnézete: két új és két változó sor, áthúzva a régi ár, Átvétel gomb" width="560"></p>

**Ellenőrizd:** készíts Excelben egy árlistát, és mentsd el háromféleképpen: `.xlsx`, *CSV UTF-8* és sima *CSV*.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Mind a három feltöltése | ugyanaz az előnézet, helyes ékezetek |
| Új oszlop a *Megnevezés* elé | semmi nem változik |
| Az *Egység* oszlop törlése | „Hiányzó oszlop: Egység” |
| Egy ár helyén „kérdezd meg” | a sor felül, pirossal, a sorszámával; *Átvétel* gomb nincs |
| Két előnézet, a második átvétele, majd az elsőé | „Közben változott az árlista. Nézd át újra!” |

> **Figyeld meg: az `ag-10` és az `AG-10`.** Az SQL Server alapbeállításával a kettő ugyanaz, a `Dictionary` számára két külön kulcs. Az összehasonlítás újnak látná, a beszúrás pedig beleütközne az egyedi indexbe. Ezért kap a szótár egy `StringComparer.OrdinalIgnoreCase`-t. Ahol a C# és az adatbázis ugyanarról dönt, ott ugyanúgy is kell döntenie.

> **Figyeld meg: az Excel okosabb akar lenni.** A `0012` cikkszámból beíráskor `12` lesz, a `3-5`-ből dátum, és ami már elveszett, azt a beolvasó sem hozza vissza. Kérd a beszállítótól, hogy a cikkszám oszlopa *Szöveg* formátumú legyen. Mi annyit tehetünk, hogy az előnézetben a sok „új” sor feltűnjön.

> **Jó tudni: egy hibás sor miatt az egész?** Igen, nálunk az egész fájl vár, mert egy félig átvett árlistáról később senki nem tudja, melyik fele a friss. Másik döntés is lehet: a jók bemennek, a hibásak letölthetők egy új fájlban, javításra. Ez kényelmesebb, ha 5 000 sorból három rossz. A lényeg, hogy a gomb mondja meg, mi fog történni.

> **Jó tudni: a feltöltött fájl ellenséges is lehet.** Az `.xlsx` valójában ZIP, és 2 MB-ból akár 2 GB is kibomolhat, a feltöltés korlátja tehát önmagában kevés. Nálunk csak belépett munkatárs tölthet fel. Ha bárki feltölthetne, a feldolgozás külön folyamatba kerülne, memória- és időkorláttal.

---

## 30.4 Irányítópult

**Cél:** az `/admin` oldalon egy pillantással látszik, mennyi a bevétel, mi vár döntésre, és merre tart a hónap.

**Oldalak:** `/admin?months=12`

**Működés:**

1. A lekérdezés (`Queries/DashboardQueries.cs`) évre és hónapra csoportosít, az összegzés az adatbázisban történik:

   ```csharp
   List<MonthSum> workshops = await context.Bookings
       .Where(b => b.Workshop.StartsAt >= from && b.Workshop.StartsAt < to)
       .GroupBy(b => new { b.Workshop.StartsAt.Year, b.Workshop.StartsAt.Month })
       .Select(g => new MonthSum(g.Key.Year, g.Key.Month,
           g.Sum(b => b.Seats * b.Workshop.Price)))
       .ToListAsync();
   ```

2. A `GROUP BY` csak azokat a hónapokat adja vissza, amelyekben volt adat. A többit nekünk kell hozzátenni:

   ```csharp
   return Enumerable.Range(0, months)
       .Select(i => first.AddMonths(i))
       .Select(month => new IncomeMonth(month, Find(workshops, month), Find(shop, month)))
       .ToList();
   ```

3. Az időszak a címsorban van (`?months=12`), sima hivatkozásokkal. Így elküldhető egy kollégának, és működik a *Vissza* gomb. A felkínált 6, 12 és 24 hónapon kívül mást nem fogadunk el.
4. A **Chart.js** a `libman.json`-ból jön, mint a 27.4 térképe. Az adatot a nézet JSON-ként írja az oldalba:

   ```html
   <script type="application/json" id="income-data">@Json.Serialize(Model.Income)</script>
   ```

   Ezt a böngésző nem futtatja, mert nem JavaScript a típusa. Ezért a szigorú CSP (19.5) is átengedi, a `Json.Serialize` pedig a `<` jelet is kódolja, így szövegből soha nem lesz elem.
5. A `Scripts/income-chart.ts` ebből rajzol:

   ```ts
   const months = JSON.parse(find("#income-data").textContent!) as IncomeMonth[];
   ```

   ```ts
   labels: months.map(m => monthName.format(new Date(m.month))),
   datasets: [
       { label: "Foglalkozások", data: months.map(m => m.workshops), backgroundColor: "#257de0", ...bar },
       { label: "Bolt", data: months.map(m => m.shop), backgroundColor: "#f47230", ...bar }
   ]
   ```

6. Alatta ugyanez táblázatban. A `<canvas>` a képernyőolvasónak egyetlen kép, a pontos számot pedig a látó felhasználó is innen olvassa le.

**Képernyőkép:**

<!-- kép: web_dashboard -->
<p class="figure"><img class="shot" src="img/web_dashboard.png" alt="Irányítópult: három szám, tizenkét hónap bevétele halmozott oszlopokkal, buborékkal, alatta táblázat" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/admin?months=1000000` | hat hónap |
| Egy hónap, amelyben nem volt bevétel | üres hely a diagramon, a táblázatban 0 |
| F12, *Console* | nincs CSP-hiba |
| *Run All Tests* | 253 zöld teszt |

> **Elmélet: milyen diagram?** Az adat kérdéséhez válassz, ne a könyvtár kínálatához. Hogyan változik időben: oszlop vagy vonal. Mekkora az egyik a másikhoz képest: vízszintes oszlopok, nagyság szerint. Miből áll össze: halmozott oszlop, legfeljebb négy-öt résszel. Kördiagramot két-három szeletnél többhöz ne használj, a térbeli változatot pedig soha. Két különböző mértékegység két diagram, nem két függőleges tengely. A függőleges tengely oszlopnál mindig nulláról indul, különben egy ötszázalékos különbség kétszeresnek látszik.

> **Figyeld meg: a hiányzó hónap.** Az első változat csak a `GROUP BY` eredményét rajzolta ki. Az üres április egyszerűen kimaradt, a március mellett május állt, és a visszaesésből szép egyenletes sor lett. Senkinek nem tűnt fel, mert a diagram nem volt hibás, csak nem igaz.

> **Figyeld meg: a `new Date("2026-07-01")` UTC szerint éjfél.** Magyarországon ez július elseje hajnal, Amerikában még június harmincadika este, és minden oszlop alá az előző hónap neve kerülne. Ezért van a formázóban a `timeZone: "UTC"`. A csak dátumot tartalmazó szöveg (`DateOnly`) és az időpont két külön dolog, a JavaScript viszont csak az utóbbit ismeri.

> **Figyeld meg: a tavalyi bevétel eltűnik.** Kapcsold be a 28.2 archiválását, és nézd meg a 24 hónapos nézetet: egy évnél régebben a bolt bevétele nulla, mert a lezárt rendelések átkerültek az archívumba. A diagram és az archívum külön-külön jó, együtt hazudnak. A szokásos megoldás a **havi zárás**: amikor egy hónap véget ér, az összegei egy külön táblába kerülnek, és a kimutatás onnan olvas. Ez az 5. gyakorló feladat.

> **Jó tudni: ha lassú.** Az irányítópultot mindenki megnyitja, naponta tízszer, és mindig ugyanazokat a sorokat adja össze. A 21.3 `HybridCache`-e öt percre elteszi az eredményt, a táblázat fölé pedig kiírhatod, mikori. A havi zárás ezt is megoldja. Ha a kérdések naponta változnak („és ha csak a kezdő foglalkozásokat nézem?”), akkor ne te írd meg mindet: erre való a Power BI vagy a Metabase, egy csak olvasó adatbázis-felhasználóval.

## Mi a hiba?

**A)** Ki tudja jóváhagyni a saját rendelését?

```csharp
// POST: /admin/purchases/step/3
if (step.Kind == PurchaseAction.Approve)
{
    purchase.Status = PurchaseStatus.Approved;
}
```

```html
@if (Model.CanApprove)
{
    <button name="kind" value="Approve">Jóváhagyás</button>
}
```

**B)** Tíz rendelésből a harmadik ütközött. Hány maradt ki, és miért?

```csharp
foreach (Purchase purchase in purchases)
{
    purchase.Status = PurchaseStatus.Approved;
    try
    {
        await context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        skipped.Add(purchase.Id);
    }
}
```

**C)** A magyar Excelből mentett fájlra: „Hiányzó oszlop: Cikkszám, Megnevezés, Egység, Nettó ár”. A fejléc szemre hibátlan.

```csharp
string[] lines = Encoding.UTF8.GetString(content).Split('\n');
string[] header = lines[0].Split(',');
```

**D)** Az import lefutott, hiba nem volt, és tizenkét anyag ára nulla forint lett.

```csharp
int.TryParse(cells[3], out int price);
material.Price = price;
```

**E)** Az irányítópult a fejlesztő gépén jó, feltöltés után a diagram helye üres, a konzolban CSP-hiba.

```html
<script>
    const income = @Html.Raw(Json.Serialize(Model.Income));
</script>
```

## Gyakorló feladatok

1. **Helyettesítés.** Béla szabadságra megy, és két hétre átadja a keretét Cilinek. A naplóban látszódjon, hogy Cili Béla helyett döntött. Hová kerül a szabály, és mi történik, ha Cili küldte be a rendelést?
2. **Második jóváhagyó.** 500 000 Ft fölött két különböző ember kell. Milyen új állapot vagy adat kell hozzá, és hogyan nem hagyhatja jóvá ugyanaz kétszer?
3. **Tömeges visszajelzés.** A csoportos kérések listáján (29.4) a kijelölteknek egy gombbal menjen levél. Miért nem szabad a levelet közvetlenül a ciklusból elküldeni?
4. **Kimaradt anyagok.** Az előnézet mutassa meg azt is, melyik meglévő anyag hiányzik a fájlból. Törölni nem lehet, mert régi rendelések hivatkoznak rá. Mi legyen vele?
5. **Havi zárás.** Készíts egy `MonthlyClosings` táblát és egy háttérmunkást, amely az előző hónap összegeit beleírja. Mi történjen, ha a zárás után még visszatérítenek egy vásárlást?
6. **Lefúrás.** Ha a felhasználó egy oszlopra kattint, a hónap foglalkozásai jelenjenek meg. Hogyan éri el ugyanezt az, aki billentyűzettel vagy képernyőolvasóval dolgozik?

> **Interjún.** „Hogyan építenél jóváhagyási folyamatot?” A jó válasz három mondat: az állapotokat és a lépéseket egy helyen írom le, a jogosultságot a szerveren és az adott rendelésre ellenőrzöm, a naplót ugyanabban a tranzakcióban írom. Ha utána rákérdeznek, hogy mi van, ha ketten egyszerre döntenek, akkor a 8.4 változatszáma a válasz.

---

# 31 – Nyilvános oldal: keresők, kapcsolati űrlap, két nyelv

| | |
|---|---|
| **Témakör** | beszédes cím (*slug*) és átirányítás; `canonical`, Open Graph, JSON-LD, `sitemap.xml`, `robots.txt`; kapcsolati űrlap levélszemét ellen védve; magyar és angol felület `.resx` fájlokkal |
| **Előfeltétel** | 20. fejezet; a 31.1 és a 31.2 önmagában is elvégezhető a 15. fejezet után |
| **Emlékeztető** | útvonalak: 2.3; átirányítás küldés után, `TempData`: 4.2; sebességkorlát: 19.2; kimenő postaláda: 20.2 |
| **Becsült idő** | 4–5 óra |
| **Mintakód** | [`samples/CH31`](samples/CH31): a fejezet végi állapot; innen indulsz: [`CH30`](samples/CH30) |

Az előző két fejezet a munkatársaknak készült, ez azoknak, akik még nem ismerik a házat. Egy belső rendszernél mindegy, hogy a Google mit lát belőle. Egy nyilvános oldalnál ezen múlik, hogy jön-e valaki. A fejezet nem keresőoptimalizálási tanfolyam: azt a részt mutatja meg, amelyet csak a **fejlesztő** tud elvégezni.

**Olvasnivaló a fejezethez:** [Globalization and localization in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/localization?view=aspnetcore-10.0) (Microsoft Learn, angolul), [SEO starter guide](https://developers.google.com/search/docs/fundamentals/seo-starter-guide) (Google, angolul).

---

## 31.1 Beszédes cím

**Cél:** a `/workshops/details/4` helyett `/workshops/4/szoves-kereten`. Aki egy csevegésben megkapja a linket, kattintás előtt tudja, mi van mögötte.

**Működés:**

1. A címből szövegrész lesz, a *slug*. Az ékezetes betűt a `Normalize` két részre bontja (betű és ékezet), az ékezetet eldobjuk (`Seo/Slug.cs`):

   ```csharp
   foreach (char c in text.Normalize(NormalizationForm.FormD))
   {
       if (char.IsAsciiLetterOrDigit(c))
       {
           slug.Append(char.ToLowerInvariant(c));
       }
       else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
           && slug.Length > 0 && slug[^1] != '-')
       {
           slug.Append('-');
       }
   }
   ```

   Ebből lesz a „Gyertyaöntés kezdőknek!” címből `gyertyaontes-kezdoknek`.
2. A foglalkozást továbbra is az **azonosító** keresi meg, a szöveg csak az embernek szól. Ezért nem kell egyedi oszlop, és két azonos című foglalkozás sem gond:

   ```csharp
   // GET: /workshops/3/szoves-kereten, és a régi cím: /workshops/details/3
   [Route("workshops/{id:int}/{slug}")]
   [Route("workshops/details/{id:int}", Order = 1)]
   public async Task<IActionResult> Details(int id, string? slug)
   ```

   Ahol a link kap `asp-route-slug` értéket, ott az első útvonal lesz belőle, ahol nem, ott a régi. A kiküldött levelek és a munkatársak oldalai így változtatás nélkül működnek.
3. Ha a cím megváltozott, a régi link az újra irányít:

   ```csharp
   string title = Languages.Choose(workshop.Title, workshop.EnglishTitle);
   if (slug is not null && slug != Slug.Create(title))
   {
       // A böngésző ne jegyezze meg örökre: a címet vissza is írhatják.
       Response.Headers.CacheControl = "no-cache";
       return RedirectToActionPermanent(nameof(Details),
           new { id, slug = Slug.Create(title) });
   }
   ```

   (A `Languages.Choose` a 31.4-ben készül el, addig elég a `workshop.Title`.)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kattintás a lista egyik sorára | a címsorban az azonosító és a cím |
| `/workshops/4/akarmi` | `301`, majd a helyes cím |
| `/workshops/4/szoves-kereten?x=1` | `200`, nincs átirányítás |
| A cím átírása, majd a régi link | az új címre visz |

> **Figyeld meg: a „végleges” tényleg végleges.** A `301`-et a böngésző megjegyzi, és legközelebb meg sem kérdezi a szervert. Ha valaki átírja a címet, majd visszaírja, a böngészőben a *régi → új*, a szerveren az *új → régi* átirányítás él, és a látogató `ERR_TOO_MANY_REDIRECTS` hibát kap. Csak ő, csak azon a gépen, és amíg a gyorsítótárát nem törli. A `no-cache` miatt a böngésző mindig megkérdezi a szervert, a kereső pedig így is véglegesnek veszi.

> **Figyeld meg: miért nem `4-szoves-kereten`?** Kézenfekvőnek látszik a `workshops/{id:int}-{slug}` minta, és az első, egyszavas címnél működik is. A `4-szoves-kereten` viszont `404`. Az útválasztó egy szakaszon belül jobbról keresi az elválasztójelet, ezért az `id` értéke `4-szoves` lenne, az pedig nem szám. Külön szakaszban nincs mit félreérteni.

---

## 31.2 Amit a kereső és a közösségi oldal lát

**Cél:** a találati listában dátum és ár, a megosztott linknél kép és leírás, és egy foglalkozás egyetlen címen szerepeljen.

**Új elem:** néhány sor a `<head>`-ben, két szöveges cím a gyökérben:

| Mi az? | Kinek szól? | Mit mond? |
|---|---|---|
| `<title>`, `description` | kereső | ez lesz a találat két sora |
| `rel="canonical"` | kereső | ha több címen is elérhető ugyanaz, ez az igazi |
| `og:title`, `og:image` (*Open Graph*) | Facebook, Messenger, Teams | ebből készül a kártya |
| JSON-LD (`schema.org`) | kereső | ez egy esemény, ekkor kezdődik, ennyibe kerül |
| `noindex` | kereső | ezt az oldalt ne vedd fel |
| `/sitemap.xml` | kereső | ezek az oldalaim |
| `/robots.txt` | minden robot | ide ne gyere |

**Működés:**

1. A `ViewData` szövegkulcsai helyett egy kis osztály, a `PageInfo`, kérésenként egy példánnyal (`AddScoped`). A nézet kitölti, a layout kiírja. Ez azért lehetséges, mert a nézet **előbb** fut le, mint a layout:

   ```csharp
   // Amit a kereső és a közösségi oldal lát. A nézet tölti ki, a layout írja ki.
   public class PageInfo
   ```

   ```html
   @* Views/Workshops/Details.cshtml *@
   Info.ImagePath = workshop.ImageName is null ? null : $"/images/{workshop.ImageName}";
   Info.HungarianPath = Slug.WorkshopPath(workshop.Id, workshop.Title);
   ```

   A nézetekben az `Info` a `_ViewImports.cshtml` `@inject PageInfo Info` sorából jön.
2. Ha a nézet nem mond mást, a `canonical` a mostani cím a kérdőjel utáni rész **nélkül**, kisbetűkkel. A `/workshops?sort=price&pageNumber=2` és a `/Workshops` így ugyanarra mutat.
3. A keresés eredménye `noindex`. A keresőmezőbe bármit be lehet írni, ebből végtelen sok, értéktelen oldal lenne.
4. A JSON-LD-t az `EventData.Create` egy szótárból állítja elő. A `<script type="application/ld+json">` adat, nem kód, ezért a CSP ezt is átengedi (30.4).
5. A `SeoController` két szöveget ad vissza. A `robots.txt` a **próbaszerveren mindent tilt**, így a keresőrobotok nem járják végig a tesztadatokat. Elrejteni ez nem rejti el (lásd lejjebb), a próbaszervert jelszó védi:

   ```csharp
   string text = environment.IsProduction()
       ? $"""
           User-agent: *
           Disallow: /admin
           Disallow: /en/admin

           Sitemap: {BaseUrl}/sitemap.xml
           """
       : """
           User-agent: *
           Disallow: /
           """;
   ```

6. Minden teljes cím a `Site:BaseUrl` beállításból indul, nem a kérésből, ahogy a leveleknél is (20.5).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Egy foglalkozás forrása (Ctrl+U) | `canonical`, `og:title`, JSON-LD a kezdéssel és az árral |
| A forrás bemásolása a [Rich Results Test](https://search.google.com/test/rich-results) *Code* fülére | felismer egy eseményt |
| `/sitemap.xml` | minden jövőbeli foglalkozás |
| `/robots.txt` fejlesztés közben | `Disallow: /` |

> **Figyeld meg: a `robots.txt` nem rejt el semmit.** Azt mondja, hogy *ne gyere ide*, nem azt, hogy *ne mutasd meg*. Ha egy letiltott oldalra máshonnan mutat link, a címe megjelenhet a találatok között, és mivel a robot nem nyitja meg, a `noindex`-et sem látja rajta. Aki el akar tüntetni egy oldalt, az `noindex`-et tesz rá, és **nem** tiltja le. Ami pedig titkos, azt jogosultság védi (19.1), a `robots.txt` csak felsorolná a kíváncsiaknak, hol érdemes keresgélni.

> **Jó tudni: mit nem old meg a kód?** A gyorsaság és a mobilon is olvasható oldal számít, ezeket a böngésző *Lighthouse* füle méri. A többi, azaz hogy mit keresnek az emberek, és van-e róla jó szöveged és képed, nem programozói kérdés. Aki garantált első helyet ígér, annak ne higgy.

---

## 31.3 Kapcsolati űrlap, levélszemét nélkül

**Cél:** a látogató üzenetet küldhet, a levél megérkezik a házhoz, a *Válasz* gomb a látogatónak ír, a robotok pedig nem árasztják el a postafiókot.

**Oldalak:** `/home/contact`

Egy nyilvános űrlapot órákon belül megtalálnak a kitöltő programok. Négy olcsó akadályt teszünk eléjük, és egyik sem zavarja az embert:

| Akadály | Hogyan? | Kit fog meg? |
|---|---|---|
| csapdamező (*honeypot*) | egy *Website* nevű mező a képernyőn kívül | aki minden mezőt kitölt |
| legkevesebb idő | az oldal megnyitása és a küldés között legalább 3 másodperc | aki azonnal küld |
| sebességkorlát | egy címről óránként öt | aki sokszor küld |
| antiforgery token | már megvan (4.2) | aki meg sem nyitja az oldalt |

**Működés:**

1. A csapda nem `display: none`, mert azt sok program felismeri, hanem CSS-ből kerül a képernyőn kívülre. Az `aria-hidden`, a `tabindex="-1"` és az `autocomplete="off"` a képernyőolvasót, a billentyűzetet és a böngésző kitöltőjét tartja távol tőle:

   ```html
   <div class="trap" aria-hidden="true">
       <label asp-for="Website"></label>
       <input asp-for="Website" tabindex="-1" autocomplete="off" />
   </div>
   ```

2. A megnyitás ideje rejtett mezőben utazik, ezért a látogató átírhatná. A `SpamGuard` az adatvédelmi szolgáltatással (*Data Protection*) titkosítja, ugyanazzal, amellyel a keretrendszer a belépési sütit. Visszaolvasáskor felső határ is van: a 12 óránál régebbi pecsétet nem fogadja el, mert egy tegnap lementett oldalt többnyire program küld el újra:

   ```csharp
   private readonly IDataProtector protector = provider.CreateProtector("contact-form");

   public string CreateStamp()
   {
       return protector.Protect(
           time.GetUtcNow().ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
   }
   ```

3. A két akadály **másképp** válaszol. A csapdába esett üzenet sikert mutat, és csak a naplóba kerül. A túl gyors küldésnél az oldal azt kéri, próbálja újra, és a beírt szöveg megmarad. Az elsőt ember gyakorlatilag nem érheti el, a másodikat igen.
4. A levél a kimenő postaládába kerül. A **feladó mi vagyunk**, a látogató címe a `Reply-To`:

   ```csharp
   // A feladó mi vagyunk, a látogató címe a válaszcím.
   outbox.Add(options.Value.ContactEmail, $"Üzenet a honlapról: {form.Name}",
       $"{form.Name} ({form.Email}) írta:\n\n{form.Message}", replyTo: form.Email);
   ```

   Ehhez az `OutboxMessage` egy `ReplyTo` oszlopot, az `IMailSender.SendAsync` egy `replyTo` paramétert kap.

**Képernyőkép:** túl gyors küldés után. A beírt szöveg megmaradt.

<!-- kép: web_contact -->
<p class="figure"><img class="shot" src="img/web_contact.png" alt="A kapcsolati űrlap a megmaradt adatokkal, fölötte: Nem sikerült elküldeni. Próbáld újra!" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Kitöltés, küldés | „Köszönjük…”, az `App_Data/Mail` mappában egy levél, benne `Reply-To` |
| F12: `document.querySelector("#Website").value = "x"`, küldés | ugyanaz a „Köszönjük…”, levél nincs, a naplóban figyelmeztetés |
| Az alkalmazás újraindítása (a számláló nulláról indul), majd hat küldés egymás után | a hatodik: `429` |

> **Figyeld meg: ne a látogató nevében írj.** Kézenfekvőnek tűnik, hogy a feladó a látogató címe legyen, hiszen ő írta. A gmail.com viszont közzéteszi, melyik szerver küldhet a nevében (SPF, DKIM, DMARC), és a miénk nincs közöttük. A levél a szemétbe kerül, vagy meg sem érkezik. A kapcsolati űrlapok „eltűnő” üzeneteinek ez a leggyakoribb oka.

> **Figyeld meg: visszaigazolást sem küldünk.** Az űrlapra bárki bármilyen címet beírhat. Ha a „másolatot kapsz az üzenetedről” levél tartalmazza a szöveget, akkor az űrlapunkkal idegeneknek lehet reklámot küldeni, a mi nevünkben.

> **Figyeld meg: a régi pecsét visszajön.** Hiba után a `ShowContact` új pecsétet tesz a modellbe, a nézet mégis a régit írná ki. A tag helper hiba esetén a `ModelState`-ben lévő, **beküldött** értéket tekinti erősebbnek (ezért marad meg a beírt szöveg is). Aki 12 óránál régebben nyitotta meg az oldalt, az így hiába próbálná újra, mindig a lejárt pecsétet küldené. Ezért kell a `ModelState.Remove(nameof(form.Stamp))`.

> **Jó tudni: ha ez kevés.** Célzott támadás ellen ezek nem elegek. Ilyenkor jön a CAPTCHA, lehetőleg olyan, amelyik nem kérdez semmit (Cloudflare Turnstile, reCAPTCHA v3). Az oldalra egy szkript kerül (a CSP-be fel kell venni), a szerver pedig egy HTTP-kéréssel ellenőrzi a kapott jelet, a 21. fejezet időkorlátjával. Adatot küld egy harmadik félnek, ezért az adatkezelési tájékoztatóba is bele kell írni.

---

## 31.4 Magyarul és angolul

**Cél:** az `/en` kezdetű címeken a látogató oldalai angolul jelennek meg, angol dátummal, és minden link angol marad.

**Oldalak:** `/en`, `/en/workshops`, `/en/workshops/4/weaving-on-a-frame`

> **Elmélet: honnan tudja az oldal, milyen nyelven szóljon?**
>
> | Forrás | Előnye | Hátránya |
> |---|---|---|
> | a böngésző nyelve (`Accept-Language`) | nem kell kattintani | ugyanaz a link másnak mást mutat; a kereső csak az egyiket látja |
> | süti | megjegyzi a választást | ugyanaz a gond, és a link elküldve elveszti |
> | **a cím** (`/en/…`) | egy cím, egy tartalom: linkelhető, kereshető, gyorsítótárazható | minden linkben benne kell lennie |
>
> Az ASP.NET alapbeállítása a kérdőjeles paraméter, a süti és a böngésző nyelve, ebben a sorrendben. Belső rendszernél a süti a jó választás, nyilvános oldalnál a cím.

**Két fogalom:** a `CurrentCulture` a számok és a dátumok alakja (`7 500` vagy `7,500`), a `CurrentUICulture` a szövegek nyelve. Nálunk együtt váltanak.

**Működés:**

1. A „minden linkben benne kell lennie” egyetlen sorral megoldható, a `Program.cs` elején:

   ```csharp
   // /en/workshops → PathBase: /en, Path: /workshops. A hivatkozásokba is visszakerül.
   app.UsePathBase(Languages.EnglishPrefix);
   ```

   A `PathBase` eredetileg arra való, hogy az alkalmazás egy almappában is működjön. Az útválasztó csak a maradékot látja, ezért egyetlen útvonalat sem kell módosítani, az `asp-action` és az `Url.Action` viszont a cím elejére mindig odateszi.
2. A nyelvet egyedül a cím dönti el:

   ```csharp
   // Csak a cím dönt: se süti, se a böngésző nyelve.
   options.RequestCultureProviders =
   [
       new CustomRequestCultureProvider(context =>
           Task.FromResult<ProviderCultureResult?>(new(
               context.Request.PathBase == Languages.EnglishPrefix
                   ? Languages.EnglishCulture
                   : Languages.HungarianCulture)))
   ];
   ```

3. **A felület szövegei.** A nézetben az `L` egy `IStringLocalizer<SharedResource>`:

   ```html
   <h1>@L["Foglalkozások"]</h1>
   ```

   ```html
   @L["Most {0} foglalkozás közül választhatsz, már {1:N0} Ft-tól.", Model.WorkshopCount, Model.CheapestPrice!]
   ```

   A kulcs maga a magyar szöveg. Ha a `Resources/SharedResource.en.resx` fájlban nincs hozzá fordítás, a kulcs jelenik meg, tehát magyar fájl nem is kell. A `ContactForm` hibaüzeneteit és mezőneveit az `AddDataAnnotationsLocalization` ugyanebből a fájlból fordítja.
4. **Az adatok szövegei.** A foglalkozás címét nem lehet `.resx` fájlba tenni, mert a munkatárs írja. A `Workshop` két új oszlopot kap (`EnglishTitle`, `EnglishDescription`), a `Category` egyet. Ha üres, a magyar jelenik meg:

   ```csharp
   // Ha nincs fordítás, inkább magyarul, mint sehogy.
   public static string Choose(string hungarian, string? english)
   {
       return IsEnglish && !string.IsNullOrEmpty(english) ? english : hungarian;
   }
   ```

5. A `<head>`-be a másik nyelv címe is bekerül (`rel="alternate" hreflang="en"`), ebből tudja a kereső, hogy a kettő ugyanaz az oldal, két nyelven. A menü nyelvváltója ugyanezt a címet használja, ezért ugyanott maradsz, nem a kezdőlapra kerülsz.

**Képernyőkép:**

<!-- kép: web_english -->
<p class="figure"><img class="shot" src="img/web_english.png" alt="A Szövés kereten foglalkozás angol oldala: angol menü, dátum, ár és gombok" width="560"></p>

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *English* egy foglalkozás oldalán | ugyanaz a foglalkozás, angol címmel, `04/01/2027 17:00` |
| Kattintgatás az angol menüben | a cím végig `/en`-nel kezdődik |
| Le nem fordított foglalkozás angolul | magyar cím, angol feliratok |
| Üres kapcsolati űrlap az `/en/home/contact` oldalon, a böngésző ellenőrzése nélkül | „Please enter your name.” |
| *Run All Tests* | 272 zöld teszt |

> **Figyeld meg: a süti is megkapja a `/en`-t.** Az első változatban, aki az angol oldalon lépett be, a magyaron kijelentkezve találta magát. Az ASP.NET a belépési süti `Path` értékét a `PathBase`-ből veszi, a böngésző pedig az `/en` alatti sütit a `/workshops` kéréshez nem küldi el. Ezért van a `LocalizationSetup`-ban három `Cookie.Path = "/"`: a belépésé, az antiforgery tokené és a `TempData`-é. A külső belépésnél (19.4) ugyanez a visszatérési címet érinti: a Google konzoljában a `/en/signin-google` címet is fel kell venni.

> **Figyeld meg: `Cím` és `cím`.** A `.resx` kulcsai nem különböztetik meg a kis- és nagybetűt. A táblázat fejlécében *Cím*, a rendezésnél *cím* állt, és a fordító csak figyelmeztetett: `MSB3568: Duplicate resource name "cím" is not allowed, ignored.` A második fordítása egyszerűen elveszett. Ezért lett a rendezésből *cím szerint*. A magyar kulcsnak még egy ára van: ha kijavítasz egy elütést a magyar szövegben, a fordítása is leválik róla. Nagyobb projektben ezért beszédes angol kulcsokat használnak (`Workshops_Title`), és a magyarnak is van fájlja.

> **Jó tudni: három nyelv már más.** Két nyelvnél a két oszlop a legegyszerűbb, a lekérdezés sem változik. A harmadiknál külön tábla kell (`WorkshopTranslation`: foglalkozás, nyelv, cím, leírás), és minden lekérdezésbe egy kapcsolás a tartalékkal együtt. Ha előre tudod, hogy lesz harmadik, kezdd ezzel.

> **Jó tudni: amit könnyű kifelejteni.** A JavaScript üzenetei, a levelek (a címzett nyelvén, nem az éppen futó kérésén: a háttérmunkásnak nincs is `/en`-je), a PDF, a többes szám („1 place”, „2 places”), a hosszabb szavak a gombokon, és az `<html lang="…">`, amelyből a képernyőolvasó tudja, milyen kiejtéssel olvasson.

## Mi a hiba?

**A)** Két foglalkozásnak ugyanaz a címe. Mit lát, aki a másodikra kattint?

```csharp
// GET: /workshops/szoves-kereten
[Route("workshops/{slug}")]
public async Task<IActionResult> Details(string slug)
{
    Workshop? workshop = await context.Workshops.FirstOrDefaultAsync(w => w.Slug == slug);
```

**B)** A próbaszerver oldalai megjelentek a Google-ben, pedig mindenhol ott a `noindex`.

```text
User-agent: *
Disallow: /
```

**C)** Az üzenetek fele nem érkezik meg, a naplóban nincs hiba.

```csharp
message.From.Add(MailboxAddress.Parse(form.Email));
message.To.Add(MailboxAddress.Parse("korong@example.com"));
```

**D)** Az angol oldalon a keresés a magyar oldalra visz.

```html
<form method="get" action="/workshops">
```

**E)** Az angol látogató 7.5 eurós árat ír be a szűrőbe, a magyar 7,5-öt. Melyiknek nem működik, ha a `<input type="number">` helyett sima szövegmező van, és a `CurrentCulture` mindkettőnél `hu-HU`?

## Gyakorló feladatok

1. **Termékek is.** A bolt termékei is kapjanak beszédes címet, `Product` típusú JSON-LD-t és helyet a sitemapben. Mi legyen egy törölt termék régi címével: `404`, `410` vagy átirányítás?
2. **Megosztott kép.** A 18.1 kisképe mellé készüljön 1200 × 630-as változat az `og:image` számára. Mit mutasson az oldal, ha a foglalkozásnak nincs képe?
3. **Üzenetek az adatbázisban.** A munkatárs egy listában is lássa az üzeneteket, jelölhesse megválaszoltnak, és fél év után törlődjenek. Miért kell a határidőt az adatkezelési tájékoztatóba is beírni?
4. **Az összes nyilvános oldal.** Fordítsd le a boltot és a csoportos kérést is. Írj egy tesztet, amely végigmegy a nézetek `L["…"]` kulcsain, és szól, ha valamelyik hiányzik a `.resx` fájlból.
5. **Levél a címzett nyelvén.** Az `AppUser` kapjon `Language` mezőt, és a visszaigazoló levél azon a nyelven menjen. Hogyan adsz nyelvet az `IStringLocalizer`-nek ott, ahol nincs HTTP-kérés?
6. **Harmadik nyelv.** Vedd fel a szlovákot. Mi változik a `Languages` osztályban, és mi az adatbázisban?

> **Interjún.** A többnyelvűségnél a jó kérdés nem az, hogy melyik osztályt hívod, hanem hogy **hol lakik a szöveg**: a felületé erőforrásfájlban, az adaté az adatbázisban, és a nyelvet a cím mondja meg. Ha SEO kerül szóba, elég a `canonical`, a `sitemap` és az, hogy a szerver kész HTML-t küld. Ez utóbbi az MVC egyik legnagyobb előnye egy csak JavaScriptből felépülő oldallal szemben.

---

# 32 – Fórum: témák, hozzászólások, moderálás

| | |
|---|---|
| **Témakör** | téma és hozzászólás; becenév; vezetett számláló egyidejű íráskor; állandó cím egy lapozott oldalon; formázott szöveg XSS nélkül (Markdown, tisztítás); szerkesztés, törlés, bejelentés; olvasatlan témák |
| **Előfeltétel** | 9–11. fejezet; a teljes változathoz a 17. és a 31. |
| **Emlékeztető** | `UPDLOCK`, ketten egyszerre: 10.5; `ExecuteUpdateAsync`: 17.2; törlés megjelöléssel, szűrő: 17.3; XSS és CSP: 19.5; beszédes cím: 31.1 |
| **Becsült idő** | 1 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH32`](samples/CH32): a fejezet végi állapot; innen indulsz: [`CH31`](samples/CH31) |

A vendégek hetek óta ugyanazt kérdezik levélben: miért repedt meg a tál, balkezesként merre forogjon a korong. A választ mindig csak egyvalaki látja. A ház ezért fórumot nyit, ahol egymásnak is válaszolhatnak.

A fórum vizsgaremeknek is hálás: két tábla már működik, és utána minden nap lehet hozzátenni valamit. A nehézsége nem a kódban van, hanem abban, hogy itt **a látogató szövege kerül a többi látogató elé**. Ez a fejezet arról szól, mi következik ebből.

**Olvasnivaló a fejezethez:** [Prevent Cross-Site Scripting (XSS) in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/cross-site-scripting?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Ha csak az I. részt végezted el**
>
> A fórum a 12. fejezet végi állapotra is ráépíthető, így is végigcsináltuk. Ami a II. részből kell hozzá:
>
> | Itt ezt látod | Honnan vedd, vagy mivel váltsd ki? |
> |---|---|
> | `context.InTransactionAsync(…)` | 21.6, egyetlen fájl; újrapróbálás nélkül is működik |
> | `ISoftDelete`, `QueryFilters.SoftDelete` | 17.3, két rövid fájl; az `AuditInterceptor` helyett elég a `SaveChangesAsync` felülírása |
> | `TimeProvider` | egy sor a `Program.cs`-ben: `builder.Services.AddSingleton(TimeProvider.System);` |
> | `Slug.Create(…)` | 31.1, egyetlen fájl, és `@using WorkshopWeb.Seo` a `Views/_ViewImports.cshtml`-ben |
> | `Info.Description`, `Info.HungarianPath` | hagyd ki; a 31.2 hozza be |
> | `@L["Fórum"]` a menüben | írd be simán, hogy *Fórum* |
> | `RoleNames.StaffId` | egy sor a `RoleNames` osztályban: `public const string StaffId = "staff";` |

> **Elmélet: mit vezess, és mit számolj ki?**
>
> A témák listájában minden sor mellett ott van, hány válasz jött, és mikor az utolsó. Ez kiszámolható a hozzászólásokból, tehát az adatbázis-tervezés alapszabálya szerint nem tároljuk: ami két helyen van meg, az előbb-utóbb eltér.
>
> A lista viszont épp az utolsó hozzászólás ideje szerint **rendez**. Ha azt számolni kell, akkor a tíz sorhoz a rész összes témáját végig kell számolni. Megmértük húszezer témával és egymillió hozzászólással:
>
> | | Beolvasott adatlapok | Idő |
> |---|---|---|
> | `PostCount` és `LastPostAt` oszlop, indexszel | 27 | 1 ms alatt |
> | ugyanaz `COUNT` és `MAX` allekérdezéssel | 173 954 | 167 ms |
>
> A tárolt, de kiszámolható adat (*derived data*) neve **denormalizálás**. Ára van: minden íráskor frissíteni kell, ugyanabban a tranzakcióban, és egyidejű íráskor sem tévedhet. Akkor vállald, ha mértél, és mindig legyen egyetlen hely, ahol változik.

---

## 32.1 Kinek a neve látszik?

**Cél:** az adatok helye, és egy név, amelyet a vendég bátran az internetre ír.

**Működés:**

1. Öt új osztály a `Models` mappában:

   | Osztály | Mi van benne? |
   |---|---|
   | `ForumBoard` | a fórum egy része; hármat a migráció vesz fel (`HasData`) |
   | `ForumTopic` | cím, szerző, kitűzött, lezárt; `PostCount`, `LastPostAt` |
   | `ForumPost` | szöveg, szerző, mikor írta, szerkesztette, törölték |
   | `ForumRead` | ki meddig jutott egy témában (32.6) |
   | `ForumReport` | bejelentés (32.5) |

   A téma első szövege is hozzászólás. Így egyetlen helyen kell megírni a szerkesztést, az idézést, a törlést és a bejelentést.
2. Az `AppUser` becenevet kap. A regisztrációnál beírt teljes név a jelentkezéshez kell, a fórumon viszont soha nem jelenhet meg:

   ```csharp
   // Ezen a néven látszik a fórumban. null, amíg nem választott.
   [MaxLength(30)]
   public string? Nickname { get; set; }
   ```

3. A becenév egyedi, különben bárki kiadhatja magát másnak. Ezt **az index** dönti el, nem egy előzetes lekérdezés:

   ```csharp
   modelBuilder.Entity<AppUser>()
       .HasIndex(u => u.Nickname)
       .IsUnique();
   ```

   ```csharp
   AppUser user = await context.Users.SingleAsync(u => u.Id == userId);
   user.Nickname = nickname;
   try
   {
       await context.SaveChangesAsync();
       return true;
   }
   catch (DbUpdateException)
   {
       context.ChangeTracker.Clear();
       return false;
   }
   ```

   Az EF Core a kitöltetlen neveket kihagyja az indexből (`WHERE [Nickname] IS NOT NULL`), ezért akárhányan lehetnek becenév nélkül.
4. Aki még nem választott, azt az *Új téma* gomb a `/forum/nickname` oldalra viszi. Onnan a `ReturnUrl` hozza vissza, amelyet itt is a `Url.IsLocalUrl` ellenőriz (9. fejezet).
5. A kapcsolatok törlési szabálya `Restrict`: egy felhasználó törlése nem viheti magával mások beszélgetését. Végül `Add-Migration AddForum` és `Update-Database`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Friss fiókkal *Új téma* | előbb becenevet kér, utána az új téma űrlapja jön |
| Két fiók, ugyanaz a becenév, a másodiknál csupa nagybetűvel | „Ez a becenév már foglalt.” |
| `/forum/nickname?returnUrl=https://gonosz.example` | mentés után a fórum kezdőlapja |

> **Figyeld meg: a munkatárs jelvénye nem díszítés.** Az egyedi index a „Kata a műhelyből” nevet védi, a „Kata a műhelybol” vagy a „Korong ügyfélszolgálat” nevet nem. Aki ilyen néven kéri el valaki jelszavát, annak lesz, aki hisz. Ezért kap a munkatárs neve mellé kék *munkatárs* jelvényt, amely a szerepkörből jön, nem a névből. A lekérdezés a szerepkört az azonosítójáról ismeri fel, ez a 9.1-ben a `HasData`-ban megadott `"staff"`. Itt már két helyen kell, ezért neve is van: `RoleNames.StaffId`.

---

## 32.2 Részek, témák, lapozás

**Cél:** olvasni belépés nélkül is lehessen, és minden hozzászólásnak legyen saját, állandó címe.

**Működés:**

1. Új mappa: `Forum`. A `ForumQueries` csak olvas, a `ForumService` ír, a `ForumModeration` a munkatársaké. Egy sorban regisztrálhatók: `builder.Services.AddForum();` (`Forum/ForumSetup.cs`).
2. A lista rendezése és az index ugyanaz a három oszlop. Emiatt olvas 27 lapot, és nem az egész táblát:

   ```csharp
   modelBuilder.Entity<ForumTopic>()
       .HasIndex(t => new { t.BoardId, t.IsPinned, t.LastPostAt })
       .IsDescending(false, true, true);
   ```

   ```csharp
   .Where(t => t.BoardId == id)
   .OrderByDescending(t => t.IsPinned)
   .ThenByDescending(t => t.LastPostAt)
   ```

3. Az oldalak címei:

   | Cím | Mi ez? |
   |---|---|
   | `/forum`, `/forum/board/2?page=3` | kezdőoldal, egy rész témái |
   | `/forum/topic/12/repedezik-a-talam?page=2` | téma, tíz hozzászólás egy oldalon |
   | `/forum/post/57` | egy hozzászólás állandó címe |
   | `/forum/unread/12` | oda visz, ahol abbahagytad (32.6) |

4. A `/forum/post/57` megkeresi, hányadik oldalon van a hozzászólás, és oda irányít:

   ```csharp
   return await context.ForumPosts
       .Where(p => p.Id == postId)
       .Select(p => new PostPlace(p.TopicId, p.Topic.Title,
           p.Topic.Posts.Count(other => other.Id < postId) / PageSize + 1))
       .FirstOrDefaultAsync();
   ```

   ```csharp
   return RedirectToAction(nameof(Topic), "Forum",
       new { id = place.TopicId, slug = Slug.Create(place.Title), page },
       fragment: $"post-{id}");
   ```

   A `fragment` a cím `#` utáni része. A böngésző annál az elemnél áll meg, amelynek ez az `id`-ja: `<article id="post-57">`.

**Képernyőkép:**

<!-- kép: web_forum -->
![A fórum kezdőoldala: három rész, alattuk a legutóbbi témák, az olvasatlanok vastagon](img/web_forum.png)

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `/forum` kijelentkezve | olvasható, de nincs válaszmező |
| Kattintás egy hozzászólás időpontjára | a címsor végén `#post-…`, a böngésző odagörget |
| `/forum/topic/1?page=999` | az utolsó oldal |
| Az oldal forrása (Ctrl+U), keresés: a szerző teljes neve | nincs találat |

> **Figyeld meg: miért nem elég a `?page=2#post-57`?** Ma jó. Ha viszont holnap húsz hozzászólás lesz egy oldalon, a tegnap elküldött linkek fele rossz oldalra visz, és a `#post-57` ott nincs is. A `/forum/post/57` mindig a mostani helyét számolja ki. Az értesítő levélbe, a megosztásba és a saját átirányításainkba ez kerül.

---

## 32.3 Új téma, válasz

**Cél:** az új hozzászólás a számlálóval együtt kerüljön be, a dupla kattintásból egy legyen, és senki ne árassza el a fórumot.

**Működés:**

1. A `ForumService.ReplyAsync` egyetlen tranzakció. Kivonatosan:

   ```csharp
   return await context.InTransactionAsync(async () =>
   {
       if (await FindRecentAsync(userId) is ForumPost recent)
       {
           // Szóról szóra ugyanaz: dupla kattintás volt, és az első már bent van.
           return recent.TopicId == topicId && recent.Text == text
               ? new PostResult(recent.Id)
               : PostResult.Fail(TooFast);
       }
       DateTime now = Now;
       // Egyetlen utasítás: megnézi, nyitva van-e, és lépteti a számlálót.
       // Ha közben lezárták, egy sort sem talál.
       int updated = await context.ForumTopics
           .Where(t => t.Id == topicId && !t.IsClosed)
           .ExecuteUpdateAsync(set => set
               .SetProperty(t => t.PostCount, t => t.PostCount + 1)
               .SetProperty(t => t.LastPostAt, now));
       if (updated == 0)
       {
           return PostResult.Fail("Ezt a témát közben lezárták.");
       }
   ```

   Ezután jön az `Add` és a `SaveChangesAsync`.
2. Két hozzászólás között húsz másodpercnek kell eltelnie. A `FindRecentAsync` az ennél frissebbet keresi meg. Előtte a felhasználó sorát zárolja, ugyanúgy, mint a foglalkozásét a 10.5-ben:

   ```csharp
   await context.Users
       .FromSql($"SELECT * FROM AspNetUsers WITH (UPDLOCK) WHERE Id = {userId}")
       .AsNoTracking()
       .FirstAsync();
   DateTime limit = Now - Pause;
   return await context.ForumPosts
       .AsNoTracking()
       .Include(p => p.Topic)
       .Where(p => p.AuthorId == userId && p.CreatedAt > limit)
       .OrderByDescending(p => p.Id)
       .FirstOrDefaultAsync();
   ```

   A dupla kattintás második kérése megvárja az elsőt, és már látja a hozzászólását.
3. A vezérlő hiba esetén nem irányít át, hanem ugyanazt az oldalt adja vissza, benne a beírt szöveggel:

   ```csharp
   if (ModelState.IsValid)
   {
       PostResult result = await forumService.ReplyAsync(id, UserId!, form.Text!);
       if (result.PostId is int postId)
       {
           return RedirectToAction(nameof(Post), new { id = postId });
       }
       ModelState.AddModelError("", result.Error!);
   }
   ```

   Siker esetén a már meglévő `/forum/post/57` cím viszi az írót a saját hozzászólásához, akárhányadik oldalon van.

**Új elem: beágyazott űrlap.** A téma oldalának modellje a `TopicPage`, a válasz űrlapja ennek a `Reply` tulajdonsága. A `<partial name="_PostText" for="Reply" />` miatt a szövegmező neve `Reply.Text` lesz, ezért a művelet paramétere `[Bind(Prefix = "Reply")] PostForm form`. Ugyanezt a részleges nézetet az új téma és a szerkesztés oldala előtag nélkül használja.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Két különböző válasz egymás után, gyorsan | „Várj egy kicsit…”, és a második szöveg a mezőben marad |
| Dupla kattintás az *Elküldöm* gombon | egy hozzászólás lesz, és az oldal odavisz |
| Két ablakban nyitva a téma, az egyikben munkatársként lezárod, a másikban válaszolsz | „Ezt a témát közben lezárták.” |
| Sikeres válasz után F5 | nem küldi el újra |

> **Figyeld meg: dupla kattintásnál a második válasz látszik.** A böngésző az első kérés válaszát eldobja, és a másodikét mutatja. Első változatunkban ez a „Várj egy kicsit…” volt, a szöveggel a mezőben, pedig a hozzászólás már bent volt. Az adatbázisban minden rendben, a teszt is zöld, de aki húsz másodperc múlva újraküldi, az kétszer írta le ugyanazt. Az ismétlés ezért nem hiba: ugyanoda visz, ahová az első.

> **Figyeld meg: a sorrend is számít.** A téma sorát **előbb** frissítjük, és csak utána szúrjuk be a hozzászólást. Az `UPDATE` a tranzakció végéig zárolja a sort, ezért ugyanabba a témába a következő író csak utánunk kap azonosítót. Egy témán belül így mindig a később megjelenő hozzászólásé a nagyobb szám, és erre épül a lapozás és a 32.6. Fordított sorrendben megtörténhetne, hogy valaki már olvasta az 58-ast, amikor felbukkan az 57-es.

> **Figyeld meg: miért nem a 19.2 sebességkorlátja?** Az a kérést a vezérlő előtt dobja vissza, `429`-cel, és tíz perc gépelés elveszik. A belépésnél ez jó, ott nincs mit megőrizni. Ahol a felhasználó hosszan ír, ott a korlát az üzleti szabályok közé való, ahonnan az űrlap visszakapja a szöveget.

---

## 32.4 Formázott szöveg, XSS nélkül

**Cél:** félkövér, felsorolás, link és idézet, de semmi, ami a többi olvasó böngészőjében fut.

Eddig a szöveget a Razor írta ki kódolva, és az XSS szóba sem jött. A formázáshoz HTML kell, a `@Html.Raw` pedig épp a védelmet kapcsolja ki. Három út van:

| Megoldás | Mi vele a baj? |
|---|---|
| HTML-szerkesztő, a HTML megy az adatbázisba | a kérést kézzel is össze lehet rakni, a szerkesztő semmit nem véd |
| `Replace("<script>", "")` és társai | a `<scr<script>ipt>`, az `onerror` és száz másik formája átmegy |
| **Markdown, és a végén engedélyező lista** | ezt választjuk |

**Működés:**

1. Két csomag: `Markdig` (a Markdownból HTML-t készít) és `HtmlSanitizer` (egy HTML-ből csak azt hagyja meg, amit felsoroltunk). Az első BSD-2, a második MIT licencű.
2. A `Forum/ForumText.cs` előbb átalakít, utána tisztít:

   ```csharp
   private readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
       .DisableHtml()
       .UseAutoLinks()
       // Aki Entert üt, új sort vár.
       .UseSoftlineBreakAsHardlineBreak()
       .Build();
   ```

   ```csharp
   AllowedTags = new HashSet<string>
   {
       "p", "br", "strong", "em", "a", "ul", "ol", "li", "blockquote", "code", "pre"
   },
   AllowedAttributes = new HashSet<string> { "href", "rel" },
   AllowedSchemes = new HashSet<string> { "http", "https", "mailto" },
   ```

3. A nézetben: `@ForumText.Render(post.Text)`. A metódus `IHtmlContent` értéket ad, ezért nem kell hozzá `Html.Raw`. Az egész alkalmazásban ez az egyetlen hely, ahol a látogató szövege nem kódolva kerül az oldalra, és ezt az egy osztályt teszteljük végig.
4. Az adatbázisba az **eredeti** szöveg kerül. A szerkesztéshez úgyis az kell, és ha holnap szigorítasz a listán, a régi hozzászólásokra is érvényes lesz.
5. Az idézéshez nem kell JavaScript. Az *Idézem* link a `?quote=57#reply` címre visz, a szerver pedig előre kitölti a mezőt:

   ```csharp
   IEnumerable<string> lines = text.ReplaceLineEndings("\n").Split('\n')
       .Where(line => !line.StartsWith('>'))
       .Select(line => $"> {line}");
   return $"> **{nickname}** írta:\n>\n{string.Join("\n", lines)}\n\n";
   ```

   A becenév is a Markdownba kerül. Ezért engedtünk bele csak betűt, számot és négy jelet.

**Képernyőkép:**

<!-- kép: web_forum_topic -->
![Egy téma: hozzászólások, munkatárs jelvénnyel, idézettel, alatta a válasz mezője](img/web_forum_topic.png)

**Ellenőrizd:** írd be ezeket egy hozzászólásba.

| Beírt szöveg | Mi lesz belőle? |
|---|---|
| `**fontos**`, alatta `- egy`, `- kettő` | félkövér, felsorolás |
| `<script>alert(1)</script>` | olvasható szöveg |
| `[katt](javascript:alert(1))` | a *katt* szó, kattinthatatlanul |
| `![kép](https://example.com/kep.png)` | semmi: képet nem engedtünk |

> **Figyeld meg: a `DisableHtml` egyedül kevés.** A `<script>` ellen véd, de a Markdownnak saját linkje is van. A `[katt](javascript:alert(1))` a tisztítás nélkül szabályos `<a href="javascript:alert(1)">` lesz, és aki rákattint, annak a nevében fut le. Kipróbáltuk: az alkalmazásunkban a 19.5 CSP-je megfogta, a CSP nélkül lefutott. Két réteg jobb, mint egy, és a CSP-t is ki szokta kapcsolni valaki egy sürgős javításnál. A tisztító nem azt kérdezi, mi veszélyes, hanem azt, mi megengedett: amire nem gondoltunk, az is kimarad.

> **Figyeld meg: egy hozzászólás, amely kilövi az oldalt.** A Markdig 128 egymásba ágyazott elemnél kivételt dob. Elég tehát egyetlen hozzászólás kétszáz `>` jellel, és a téma **mindenkinek** hibaoldal, amíg valaki az adatbázisból ki nem törli. A `Render` ezért elkapja az `ArgumentException`-t, és ilyenkor kódolt, sima szöveget ad. A tanulság általános: ahol idegen adatból rajzolsz oldalt, ott a kivétel is a látogató kezében van.

> **Jó tudni: miért nincs kép?** A más szerveréről betöltött kép elárulja annak a szervernek minden olvasó IP-címét és azt, mikor járt itt. Aki képet szeretne, töltse fel hozzánk (18. fejezet), és azt mutasd. A linkek `rel="nofollow ugc noopener"` jelölést kapnak: a kereső nem számítja be őket, így a reklámlinkeket kevésbé éri meg ideszórni.

---

## 32.5 Rend: javítás, törlés, bejelentés

**Cél:** a szerző javíthassa az elütését, a munkatárs eltávolíthassa, ami nem ide való, és az olvasó szólhasson.

**Működés:**

1. Ki mit tehet?

   | Művelet | Szerző | Munkatárs |
   |---|---|---|
   | szerkesztés | igen, 30 percig | **nem** |
   | törlés | a sajátját | bárkiét |
   | bejelentés | másét | másét |
   | kitűzés, lezárás, téma törlése | nem | igen |

   A munkatárs azért nem szerkeszthet, mert akkor más neve alatt olyasmi állna, amit nem ő írt.
2. A jogosultság a lekérdezés feltételében van, nem a gomb láthatóságában:

   ```csharp
   DateTime limit = Now - EditTime - extraTime;
   return await context.ForumPosts.FirstOrDefaultAsync(p =>
       p.Id == postId && p.AuthorId == userId && p.RemovedAt == null
       && p.CreatedAt > limit && !p.Topic.IsClosed);
   ```

   A gomb harminc percig látszik, a szerver negyvenig fogadja el. Aki a huszonkilencedik percben kezdte el, annak a munkája se vesszen el.
3. A szerkesztett hozzászólás alatt ott áll, mikor változott. Különben utólag más kérdés kerülhetne egy régi válasz fölé.
4. A törölt hozzászólás **helye megmarad** („Ezt a hozzászólást törölték.”). A `ForumPost` ezért nem `ISoftDelete`: ha a szűrő eltüntetné, a lapozás elcsúszna, és a válaszok a levegőben lógnának. A szövege viszont attól függ, ki törölte:

   ```csharp
   return await context.ForumPosts
       .Where(p => p.Id == postId && p.RemovedAt == null
           && (isStaff || p.AuthorId == userId))
       .ExecuteUpdateAsync(set => set
           .SetProperty(p => p.RemovedAt, now)
           .SetProperty(p => p.RemovedById, userId)
           // Amit a szerző töröl, az tényleg eltűnik. Amit a munkatárs,
           // annak a szövege megmarad: vita esetén meg kell tudni mutatni.
           .SetProperty(p => p.Text, p => p.AuthorId == userId ? "" : p.Text)) > 0;
   ```

5. A *Jelentem* link egy rövid indoklást kér. Az egyedi index (`PostId`, `ReporterId`) miatt ugyanaz az olvasó kétszer kattintva is egy sor. A munkatárs az *Admin* terület *Bejelentések* oldalán hozzászólásonként egy kártyát lát, és két gombja van: *Rendben van*, *Törlöm*. Itt a **nyers** szöveget mutatjuk, hogy a trükkös link célja is látszódjon.
6. A téma törlése megjelölés (17.3), tehát visszahozható. A hozzá tartozó hozzászólások, olvasottság és bejelentések szűrője a téma jelölését nézi:

   ```csharp
   modelBuilder.Entity<ForumPost>()
       .HasQueryFilter(QueryFilters.SoftDelete, p => p.Topic.DeletedAt == null);
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Más hozzászólásánál kézzel beírod: `/forum/edit/57` | `404` |
| Munkatársként törlöd egy vendég hozzászólását | a helye megmarad, a szöveg az adatbázisban is |
| Vendégként a sajátodat törlöd | a helye megmarad, a szöveg az adatbázisban üres |
| Két vendég ugyanazt jelenti | egy kártya, két indoklás |

> **Jó tudni: a bejelentés nem ráadás.** Az EU digitális szolgáltatásokról szóló rendelete ([2022/2065](https://eur-lex.europa.eu/eli/reg/2022/2065/oj/hun), röviden DSA) a mások tartalmát tároló szolgáltatóktól mérettől függetlenül kér bejelentési lehetőséget (16. cikk), a törlésről pedig a szerzőnek indoklást (17. cikk). Egy vizsgaremeknél ez nem feltétel, de jó pont, ha tudsz róla. Éles oldalnál a részleteket jogásszal nézesd át.

> **Jó tudni: ami az idézetben marad.** Ha Anna kitörli a hozzászólását, Béla válaszában az idézete ott marad. A legtöbb fórum így működik, és a szabályzatában le is írja. Ha valaki a személyes adatai törlését kéri (28.6), a fiókja a `Restrict` miatt itt is csak kiüríthető: a becenév helyére semmitmondó érték kerül, és az idézeteket is végig kell nézni.

---

## 32.6 Mi az új? Olvasottság és tesztek

**Cél:** aki tegnap itt járt, ma csak az újakat lássa vastagon, és kattintásra oda jusson, ahol abbahagyta.

**Működés:**

1. Nem azt jegyezzük fel, mit olvasott el valaki, hanem azt, **meddig jutott**. Egy sor témánként és olvasónként, nem hozzászólásonként. A `LastPostId` az utolsó hozzászólás azon az oldalon, amelyet megnyitott:

   ```csharp
   await marks.Where(r => r.LastPostId < postId)
       .ExecuteUpdateAsync(set => set.SetProperty(r => r.LastPostId, postId));
   ```

   A feltétel miatt visszafelé nem lép: aki visszalapoz az első oldalra, annak a vége attól még olvasott.
2. Új az a téma, amelynek van nagyobb azonosítójú hozzászólása, és harminc napon belül írtak bele. Az idei tagnak a tavalyi témák ne világítsanak:

   ```csharp
   IsUnread = userId != null && t.LastPostAt > unreadSince
       && !context.ForumReads.Any(r => r.UserId == userId && r.TopicId == t.Id
           && r.LastPostId >= t.Posts.Max(p => p.Id))
   ```

3. A tesztek:

   | Fájl | Mit bizonyít? |
   |---|---|
   | `ForumTextTests` | formázás; kilencféle támadó szöveg; túl mély egymásba ágyazás |
   | `ForumServiceTests` | tizenkét egyidejű válasz; dupla kattintás; várakozás, szerkesztési idő; törlés; melyik oldalon van; olvasottság |
   | `ForumPageTests` | vendég; becenév; idegen `returnUrl`; megőrzött szöveg; bejelentéstől a törlésig |

   Az időt a `FakeTime` állítja, ezért a húsz másodperces szabály tesztje is azonnal lefut:

   ```csharp
   Assert.Null((await ReplyAsync(topicId, member, "Még valami.")).PostId);
   time.Advance(ForumService.Pause);
   Assert.NotNull((await ReplyAsync(topicId, member, "Még valami.")).PostId);
   ```

**Ellenőrizd:** *Run All Tests*: 311 zöld teszt.

> **Figyeld meg: a teszt akkor ér valamit, ha el tudod rontani.** Vedd ki a `WITH (UPDLOCK)` részt: a dupla kattintás tesztje bukik, két hozzászólás lesz. Írd át a számlálót beolvasás, `PostCount++`, `SaveChangesAsync` formára: tizenkét egyidejű válasz után nálunk 13 helyett 7 lett az értéke, és egyetlen hibaüzenet sem jelent meg.

> **Jó tudni: itt egy `GET` ír.** Az olvasottságot a téma megnyitása jegyzi fel. A `GET`-nek elvileg nem lehet mellékhatása (4.2), és ha a böngésző előre betölti az oldalt, a téma olvasottnak látszik, pedig senki nem nézte. Itt ennyi a legrosszabb, ami történhet, ezért vállaltuk. Ahol pénz vagy adat múlik rajta, ott nem szabad.

## Mi a hiba?

**A)** A hozzászólásban nem lehet HTML, mégis lefutott egy idegen szkript a munkatárs böngészőjében. Hogyan?

```csharp
MarkdownPipeline pipeline = new MarkdownPipelineBuilder().DisableHtml().Build();
```

```cshtml
@Html.Raw(Markdown.ToHtml(post.Text, pipeline))
```

**B)** A *Szerkesztem* gomb csak a szerzőnél látszik. Mégis átírták valaki hozzászólását.

```csharp
[HttpPost]
[Authorize]
public async Task<IActionResult> Edit(int id, PostForm form)
{
    ForumPost? post = await context.ForumPosts.FindAsync(id);
```

**C)** Két felhasználónak ugyanaz a beceneve, pedig ellenőrizzük.

```csharp
if (await context.Users.AnyAsync(u => u.Nickname == form.Nickname))
{
    ModelState.AddModelError("Nickname", "Ez a becenév már foglalt.");
    return View(form);
}
user.Nickname = form.Nickname;
await context.SaveChangesAsync();
```

**D)** Az olvasók panaszkodnak, hogy a hosszú témák végéről lemaradnak.

```csharp
int lastPostId = await context.ForumPosts
    .Where(p => p.TopicId == id).MaxAsync(p => p.Id);
await forumService.MarkReadAsync(id, userId, lastPostId);
```

**E)** A „3 válasz” feliratú témában öt válasz van.

```csharp
topic.PostCount = topic.Posts.Count + 1;
topic.Posts.Add(post);
await context.SaveChangesAsync();
```

## Gyakorló feladatok

1. **Tetszik.** Egy hozzászólást mindenki egyszer kedvelhet, a sajátját nem. Melyik tábla és melyik index kell hozzá? Érdemes-e a darabszámot is vezetni?
2. **Keresés.** Keress a témák címében és a hozzászólások szövegében. A találat a hozzászólás állandó címére vigyen. Miért nem segít az index a `Contains`-nél (17. fejezet)?
3. **Szólj, ha válaszoltak.** A téma szerzője kapjon levelet az új válaszról (20. fejezet), de naponta legfeljebb egyet témánként, és a levélből le lehessen iratkozni.
4. **Indokolt törlés.** A munkatárs a törléshez írjon okot, és azt a szerző lássa a hozzászólás helyén, mások ne.
5. **Kitiltás.** Aki háromszor kapott törlést, egy hétig csak olvashat. Hol ellenőrzöd, hogy minden írásra érvényes legyen?
6. **Új hozzászólás érkezett.** Aki épp a téma utolsó oldalát nézi, annak jelenjen meg egy sáv: „2 új hozzászólás, megnézem” (22. fejezet). Miért jobb ez, mint ha maguktól becsúsznának a helyükre?

> **Interjún és vizsgán.** A fórumnál az első kérdés az XSS: „mi történik, ha beírok egy `<script>`-et?”. Mutasd meg élőben, utána mondd hozzá a `javascript:` linket is, ez az, amit a legtöbben kihagynak. A második a jogosultság: „átírhatom a másét, ha tudom a címét?”. A harmadikra, a számlálóra csak akkor térj ki, ha kérdezik, de akkor legyen kéznél a tizenkét szálas teszt.

---

# 33 – Üzenetváltás: privát beszélgetés, azonnal

| | |
|---|---|
| **Témakör** | két ember beszélgetése az adatbázisban; küldés HTTP-n, kézbesítés SignalR-rel; `Clients.User`; ismételhető küldés (`ClientId`); pótlás szakadás után; olvasatlanok, „Látta”, „gépel…”; letiltás; sebességkorlát felhasználónként |
| **Előfeltétel** | 14., 22. és 32. fejezet |
| **Emlékeztető** | `find`, `<template>`, `ApiError`: 14.3; `createConnection`, `start`: 22.2; mikor szóljunk a nyitott oldalaknak: 22.3; `UPDLOCK` és a sorrend: 32.3 |
| **Becsült idő** | 1 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH33`](samples/CH33): a fejezet végi állapot; innen indulsz: [`CH32`](samples/CH32) |

Anna a fórumban megkérdezte, miért repedt meg a tála. Béla válaszolt, és most megbeszélnék, melyik szombaton jönnek. Ez már senki másra nem tartozik, ezért a hozzászólás alatt lesz egy *Üzenet* gomb.

A csevegés is gyakori kívánság a vizsgaremekeknél, és könnyű ugyanott elrontani: a két nyitott ablak között szépen repkednek az üzenetek, de aki öt percre elment, annak semmi sem maradt meg. Ezért itt fordítva haladunk. Előbb elkészül egy üzenetváltás, amely SignalR nélkül is hibátlan, és utána lesz azonnali.

**Olvasnivaló a fejezethez:** [Manage users and groups in SignalR](https://learn.microsoft.com/aspnet/core/signalr/groups?view=aspnetcore-10.0) (Microsoft Learn, angolul).

> **Ha csak az I. részt végezted el**
>
> Ehhez a fejezethez több kell a II. részből, mint a fórumhoz, de az is két-három délután. Így is végigcsináltuk.
>
> | Itt ezt látod | Honnan vedd, vagy mivel váltsd ki? |
> |---|---|
> | becenév, hozzászólás, `InTransactionAsync`, `TimeProvider` | 32. fejezet, az eleji táblázattal együtt |
> | TypeScript, `dom.ts`, `api.ts` | 14.2 és 14.3 |
> | `live.ts`, `signalr.d.ts`, a SignalR kliense | 22.2; a hubból itt másik lesz |
> | `builder.Services.AddSignalR();` | 22.1, egy sor a `Program.cs`-ben |
> | `[EnableRateLimiting]` | 19.2, vagy hagyd ki; éles oldalon kell |
> | `Site:MessagesPerMinute` | 15.2, vagy egy állandó |
> | `@L["Üzenetek"]` a menüben | írd be simán, hogy *Üzenetek* |
>
> Ha a vizsgaremekedben nem fórum van, hanem hirdetés vagy recept, a `StartAsync` a hozzászólás szerzője helyett annak a gazdáját keresse meg.

> **Elmélet: mi az igazság, és mi csak értesítés?**
>
> A SignalR üzenete **legfeljebb egyszer** érkezik meg (22.3). Aki nem csatlakozik éppen, annak soha. Egy csevegésnél ez nem elég, ezért a két feladatot szétválasztjuk:
>
> | | Üzenet az adatbázisban | Értesítés a SignalR-en |
> |---|---|---|
> | Mire jó? | ez **a beszélgetés** | ettől lesz **azonnali** |
> | Mi van, ha kimarad? | nem maradhat ki | a következő letöltés pótolja |
> | Hol dől el a jogosultság? | minden kérésnél | csak a csatlakozáskor |
>
> Ha így építed fel, a próba egyszerű: kapcsold ki a JavaScriptet. Ami ekkor is működik, az a valódi alkalmazás, a többi kényelem.

---

## 33.1 Egy pár, egy beszélgetés

**Cél:** az adatok helye, és az, hogy két ember között egyetlen beszélgetés legyen, akármelyikük kezdi.

**Működés:**

1. Négy osztály a `Models` mappában:

   | Osztály | Mi van benne? |
   |---|---|
   | `Conversation` | `PairKey` (egyedi), `LastMessageAt` a lista sorrendjéhez |
   | `ConversationMember` | ki tagja, és `LastReadId`: meddig olvasta el |
   | `ChatMessage` | feladó, szöveg, idő, `ClientId` (33.3) |
   | `UserBlock` | ki kit tiltott le (33.5) |

2. A `PairKey` a két azonosító, mindig ugyanabban a sorrendben. Így akárki indítja, ugyanaz a kulcs lesz belőle, és az egyedi index a többit elintézi:

   ```csharp
   public static string CreatePairKey(string firstId, string secondId)
   {
       return string.CompareOrdinal(firstId, secondId) < 0
           ? $"{firstId}|{secondId}"
           : $"{secondId}|{firstId}";
   }
   ```

3. Új mappa: `Chat`. Amit ide írunk, azt egy sor regisztrálja: `builder.Services.AddChat();` (`Chat/ChatSetup.cs`). A `ChatService.StartAsync` előbb keres, utána beszúr. Ha a két ember ugyanabban a pillanatban kezdi, az egyik beszúrás az indexen megbukik, és ő a másikét kapja meg:

   ```csharp
   catch (DbUpdateException)
   {
       // Ugyanebben a pillanatban a másik fél is elkezdte.
       context.ChangeTracker.Clear();
       return await existing.FirstOrDefaultAsync();
   }
   ```

4. A beszélgetés egy hozzászólásból indul: `POST /messages/start?postId=57`. A címzettet a szerver keresi meg a hozzászólás alapján. Végül `Add-Migration AddMessages` és `Update-Database`.

> **Figyeld meg: miért nem a felhasználó azonosítója vagy e-mail-címe megy a kérésben?** Egy `/messages/start?email=…` cím minden e-mail-címről megmondja, van-e hozzá fiók: ha van, megnyílik a beszélgetés, ha nincs, hibát ad. Aki egy listát végigpróbál vele, az megtudta, kik járnak hozzánk. A `postId` csak olyasmit árul el, ami a fórumban úgyis látszik.

---

## 33.2 Előbb SignalR nélkül

**Cél:** lista, beszélgetés, küldés. Egyetlen sor JavaScript nélkül is teljes.

**Működés:**

1. A `ChatQueries` minden metódusa megkapja, **ki kérdez**, és a tagságon át indul el. Aki nem tag, annak a válasz ugyanaz, mint ha a beszélgetés nem is létezne:

   ```csharp
   ConversationPage? page = await context.ConversationMembers
       .Where(m => m.ConversationId == id && m.UserId == userId)
       .SelectMany(m => m.Conversation.Members.Where(other => other.UserId != userId))
   ```

   A munkatársnak sincs külön bejárata. Ha egyszer lesz, az tudatos döntés legyen, és a vendég tudjon róla.
2. Az oldal az utolsó ötven üzenetet mutatja. A *Régebbi üzenetek* link nem oldalszámmal lapoz, hanem az elsőként látott üzenettől visszafelé (`?before=120`): új üzenet érkezésekor sem csúszik el semmi (17.2). Ötvenegyet kérünk le, és az ötvenegyedikből tudjuk, van-e még.
3. A `SendAsync` lépései: tag-e, nincs-e letiltva, tranzakció, és csak a véglegesítés után az értesítés. A küldésnek három kimenetele lehet, ezért az eredmény egy kis rekord:

   ```csharp
   // A küldés eredménye. Ha a Message és az Error is null, nincs ilyen beszélgetés.
   public record SendResult(MessageRow? Message, string? Error = null);
   ```

   Hiba után a szöveg itt is visszakerül a mezőbe (32.3). Az oldal modelljében ezért van egy `Form` tulajdonság, és a vezérlő a kapott űrlapot teszi bele: `page.Form = form;`.

4. A `MessageRow` az, amit a böngésző kap. Van benne `IsMine`, de nincs benne a másik fél azonosítója:

   ```csharp
   public record MessageRow(int Id, bool IsMine, string Text, string Time, Guid ClientId);
   ```

5. A szöveg itt sima szöveg marad. A sortöréseket a stíluslap tartja meg (`white-space: pre-wrap`), ezért sem Markdown, sem `Html.Raw` nem kell.

**Ellenőrizd** kikapcsolt JavaScripttel (F12, Ctrl+Shift+P, *Disable JavaScript*):

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A fórumban *Üzenet* egy hozzászólás alatt, majd küldés | az üzenet megjelenik, F5 nem küldi újra |
| Ugyanaz a másik fél hozzászólásából visszafelé | ugyanaz a beszélgetés nyílik meg |
| Harmadik fiókkal `/messages/1` | `404` |
| `<b>szia</b>` | betűről betűre látszik |

> **Jó tudni: ki olvashatja még?** Az üzenetek az adatbázisban olvasható szövegként állnak. Az oldalról senki más nem éri el őket, de aki az adatbázishoz vagy egy mentéshez (24.5) hozzáfér, az igen. Ami ezt is kizárja, az a **végpontok közti titkosítás** (*end-to-end encryption*): a kulcs csak a két készüléken van. Ez külön szakma, ne házilag csináld, és ne írd az oldaladra, ha nincs. Az üzenetek szövegét a naplóba se írd bele.

---

## 33.3 Azonnal: küldés HTTP-n, kézbesítés SignalR-en

**Cél:** az üzenet kattintás nélkül megjelenjen a másiknál, és egy se vesszen el vagy duplázódjon.

> **Elmélet: miért nem a hubon küldünk?**
>
> A legtöbb példaprogramban a böngésző a `connection.invoke("SendMessage", …)` hívással küld. Működik, de elveszíted, amit az MVC ingyen ad:
>
> | | HTTP-kérés | Hub-hívás |
> |---|---|---|
> | ellenőrzés (`[Required]`, `[StringLength]`) | magától | kézzel |
> | antiforgery token, sebességkorlát | van | nincs (22.5) |
> | a hiba oka | státuszkód és üzenet | általános hiba, vagy kézzel dobott `HubException` |
> | JavaScript nélkül | ugyanaz a szolgáltatás kiszolgálja | nem megy |
> | ha épp nincs kapcsolat | a küldés ettől még sikerülhet | nem megy |
>
> A hub így szinte üres marad. Egyetlen dolgot hív rajta a böngésző: „gépelek”. Az el is veszhet.

**Működés, a szerveren:**

1. A hub és a felülete:

   ```csharp
   public interface IChatClient
   {
       Task MessageArrived(int conversationId, MessageRow message);
       Task PartnerRead(int conversationId, int messageId);
       Task PartnerTyping(int conversationId);

       // Változott, hány olvasatlan beszélgetés van; a számot az oldal kéri le.
       Task UnreadChanged();
   }
   ```

   ```csharp
   app.MapHub<ChatHub>("/hubs/chat").DisableHttpMetrics();
   ```

2. A `Clients.User(userId)` a felhasználó **minden** nyitott lapjának küld, bármelyik gépén van. Csoportra nincs szükség, és újracsatlakozáskor feliratkozni sem kell (22.2):

   ```csharp
   await hub.Clients.User(partnerId).MessageArrived(
       message.ConversationId, ChatQueries.ToRow(message, partnerId));
   // A feladónak is: lehet, hogy a telefonján is nyitva van.
   await hub.Clients.User(message.SenderId).MessageArrived(
       message.ConversationId, ChatQueries.ToRow(message, message.SenderId));
   ```

   Hogy melyik kapcsolat kié, azt a SignalR a belépési sütiből tudja. Az azonosító ugyanaz, mint a `userManager.GetUserId(User)`: az `AspNetUsers` tábla `Id` oszlopa, nem az e-mail-cím.
3. A `MessagesApiController` ugyanazt a `ChatService`-t hívja, mint az oldal:

   | Kérés | Mire való? |
   |---|---|
   | `POST /api/messages/5` | küldés; a válasz a kész `MessageRow` |
   | `GET /api/messages/5?after=120` | ami a 120-as után érkezett |
   | `PUT /api/messages/5/read` | eddig olvastam |
   | `GET /api/messages/unread` | hány olvasatlan beszélgetésem van |

4. A korlát itt felhasználónként számol, percenként harminc üzenetig:

   ```csharp
   return RateLimitPartition.GetFixedWindowLimiter(
       context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
   ```

   Ehhez a `Program.cs`-ben az `app.UseRateLimiter();` sornak az `app.UseAuthentication();` **utánra** kell kerülnie.

**Működés, a böngészőben:**

5. A `Scripts/chat-live.ts` a belépett felhasználó minden oldalán fut, és egyetlen kapcsolatot nyit. A beszélgetés szkriptje (`chat.ts`) ezt importálja.
6. A `Scripts/api.ts`-ben a `send` mostantól visszaadja a választ (`Promise<Response>`), a régi hívásokat ez nem érinti.
7. Küldéskor a buborék **azonnal** megjelenik, „küldés…” felirattal, és kap egy véletlen azonosítót (`crypto.randomUUID()`), a `ClientId`-t. Ha a kérés nem sikerül, mellé egy *Újra* gomb kerül, amely **ugyanazzal** a `ClientId`-vel próbálkozik. A `crypto.randomUUID()` csak HTTPS-en és a `localhost` címen létezik: ha a telefonodról `http://192.168…` címen nyitod meg az oldalt, a küldés elakad.
8. Ugyanaz az üzenet három úton is megérkezhet: a küldés válaszaként, a SignalR-en és a pótlásból. A `show` ezért kétszer ugyanazt nem rajzolja ki, és mindent az azonosító szerinti helyére tesz:

   ```typescript
   if (list.querySelector(`[data-id="${message.id}"]`) !== null) {
       return;
   }
   // Ha én küldtem erről a lapról, a buboréka már ott van, csak azonosító nélkül.
   const bubble = list.querySelector<HTMLElement>(
       `.message:not([data-id])[data-client-id="${message.clientId}"]`)
       ?? createBubble(message.text, message.isMine);
   ```

9. Csatlakozás **után**, az elsőnél és minden szakadás végén, lekérjük, ami közben érkezett:

   ```typescript
   let after = getLastId();
   do {
       missed = await getJson<MessageRow[]>(`${url}?after=${after}`);
       missed.forEach(show);
       // Nem a lista végéről folytatjuk: oda közben élő üzenet is érkezhetett.
       after = missed[missed.length - 1]?.id ?? after;
   } while (missed.length === 50);
   ```

   Az `after` külön változója egy hibánkból maradt itt. Hatvan elmulasztott üzenetnél az első ötven letöltése közben jött egy élő is, és a második kérés már **attól** kérdezett tovább. Tíz üzenet a következő frissítésig kimaradt a listából.

**Képernyőkép:**

<!-- kép: web_chat -->
![Beszélgetés két vendég között: buborékok, „Látta”, „nagybela gépel…”](img/web_chat.png)

**Ellenőrizd** két böngészőben, két fiókkal:

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Küldés, a másik oldalon nyitva a beszélgetés | kattintás nélkül megjelenik |
| F12, *Network*, *Offline*, majd küldés | „A szerver nem érhető el.” és *Újra* |
| Vissza *No throttling*, majd *Újra* | mindkét oldalon egyszer van meg |
| Leállítod az alkalmazást, közben az adatbázisba beszúrsz egy üzenetet, majd újraindítod | előbb figyelmeztetés, aztán magától megjelenik az üzenet |

> **Figyeld meg: a legrosszabb hiba az, amelyik félig sikerült.** Az üzenet megérkezett, el is mentettük, de a **válasz** elveszett. A feladó hibát lát, és újraküldi. `ClientId` nélkül Béla kétszer kapja meg. Így viszont a szolgáltatás felismeri:
>
> ```csharp
> // Lehet, hogy már megjött, csak a válaszunk veszett el útközben.
> ChatMessage? sent = await context.ChatMessages.FirstOrDefaultAsync(
>     m => m.ConversationId == conversationId && m.SenderId == userId
>         && m.ClientId == form.ClientId);
> if (sent is not null)
> {
>     return sent;
> }
> ```
>
> A `POST` ettől **idempotens** lett: kétszer elküldve ugyanazt eredményezi, mint egyszer. Ugyanezt csináltuk a rendelésnél (25.5) és a fizetési visszajelzésnél (21.5). Egyidejű újraküldésnél a beszélgetés sorának zárolása tartja sorban a kéréseket. Kivettük: a húsz párhuzamos küldésből az egyik az egyedi indexen bukott el. Kettő akkor sem lett belőle, de a feladó `500`-as hibát kapott volna.

> **Figyeld meg: az azonosítót is a kliens küldi, tehát annak sem hiszünk.** Két lyuk volt az első változatunkban:
>
> - A `ClientId` sima `Guid` volt. Ha a kérésből kimaradt, csupa nulla lett belőle, hibaüzenet nélkül. A második ilyen üzenetre a szolgáltatás az **elsőt** adta vissza `200`-zal, a szöveg elveszett. `Guid?` és `[Required]` kell: így `400` a válasz.
> - A keresésben nem volt benne a beszélgetés. Aki ugyanazzal a `ClientId`-vel máshová küldött, annak a régi üzenetét kapta meg élőben az új címzett, vagyis egy harmadik ember. A feltételbe és az egyedi indexbe is bele kell írni a `ConversationId`-t.

> **Figyeld meg: a pótlás a zároláson múlik.** A `?after=120` csak akkor nem hagy ki semmit, ha egy beszélgetésen belül a kisebb azonosító mindig előbb válik láthatóvá. Ezért frissítjük itt is **előbb** a `Conversation` sorát, és utána szúrjuk be az üzenetet (32.3).

> **Figyeld meg: az a harminc üzenet mindenkié volt.** Első változatunkban az `UseRateLimiter` a régi helyén maradt, a belépés előtt. Ott a `context.User` még üres, tehát a kulcs mindenkinél `""`: a harminc üzeneten az összes vendég osztozott. Egy emberrel kipróbálva hibátlan volt. Azóta teszt van rá: Anna eléri a korlátot, Béla ettől még írhat.

> **Figyeld meg: egy modul, két cím.** A menü szkriptjét az `asp-append-version` miatt `chat-live.js?v=JyYj…` címen töltöttük be, a `chat.js` pedig `./chat-live.js` néven importálta. A böngészőnek ez **két külön modul**: kétszer futott le, és minden beszélgetés két kapcsolatot nyitott. Hibaüzenet nincs, csak a *Socket* szűrőnél látszik két sor. Amit más modul is importál, azt a `<script>` elemben is verzió nélkül add meg. A statikus fájlok `no-cache` fejléccel mennek ki, így a böngésző a friss változatot fogja használni.

---

## 33.4 Olvasatlanok és „Látta”

**Cél:** a menüben piros szám az olvasatlan beszélgetésekről, a saját utolsó üzenet alatt „Látta”.

**Működés:**

1. Az olvasottság ugyanúgy működik, mint a fórumban (32.6): egyetlen szám, hogy ki meddig jutott. Olvasatlan az a beszélgetés, amelyben van ennél nagyobb azonosítójú, **más által írt** üzenet.
2. A számot a szerver is kiírja (`MessageBadgeViewComponent`), utána a `chat-live.ts` tartja frissen. A SignalR nem a számot küldi, csak azt, hogy változott:

   ```typescript
   // Ha épp a beszélgetés van nyitva, az üzenet azonnal olvasott lesz.
   // Ezért várunk egy kicsit: a szám ne villanjon fel feleslegesen.
   function refreshSoon(): void {
       clearTimeout(timer);
       timer = setTimeout(refresh, 300);
   }
   ```

3. Olvasott akkor lesz valami, ha tényleg látszik. A háttérben hagyott lap nem számít, és amikor a felhasználó visszatér rá, a `visibilitychange` esemény pótolja:

   ```typescript
   if (document.visibilityState === "visible" && lastId > sentReadId) {
       sentReadId = lastId;
       await send("PUT", `${url}/read`, lastId);
   }
   ```

4. A szerver nem hiszi el vakon a számot. Csak előre lép, és csak **ebben a beszélgetésben létező** üzenetig:

   ```csharp
   .Where(m => m.ConversationId == conversationId && m.UserId == userId
       && m.LastReadId < messageId
       && m.Conversation.Messages.Any(message => message.Id == messageId))
   ```

   Az utolsó feltétel nélkül egy `2147483647` érték örökre „Látta” feliratot tenne minden jövőbeli üzenet alá is.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Béla a bolt oldalán van, Anna ír neki | Béla menüjében megjelenik az *1* |
| Béla megnyitja a beszélgetést | az *1* eltűnik, Annánál „Látta” |
| Béla másik lapra vált a böngészőben, Anna ír | nincs „Látta”, amíg Béla vissza nem vált |

> **Jó tudni: a „Látta” nyomás is.** Aki látja, hogy a másik elolvasta és nem válaszol, az sürgetni kezdi. A nagy üzenetküldők ezért hagyják kikapcsolni. Ha beépíted a kapcsolót, legyen kölcsönös: aki elrejti a sajátját, ne lássa a másét.

---

## 33.5 „Gépel…” és letiltás

**Működés:**

1. A böngésző legfeljebb három másodpercenként szól, hogy a felhasználó ír. A címzettnél a felirat négy másodperc múlva magától eltűnik, vagy azonnal, ha megjön az üzenet. „Abbahagytam” jelzés nincs: ha elveszne, a felirat örökre ott maradna.
2. A hub metódusa az egyetlen, amelyet a böngésző hív, tehát ennek kell a legjobban vigyáznia:

   ```csharp
   public async Task Typing(int conversationId)
   {
       DateTime now = DateTime.UtcNow;
       if (Context.Items["typedAt"] is DateTime typedAt && now - typedAt < typingPause)
       {
           return;
       }
       Context.Items["typedAt"] = now;
       string? partnerId = await chatService.FindTypingTargetAsync(
           conversationId, Context.UserIdentifier!);
       if (partnerId is not null)
       {
           await Clients.User(partnerId).PartnerTyping(conversationId);
       }
   }
   ```

   A `Context.Items` a kapcsolathoz tartozik, ezért két hívás között is megmarad, a hub mezője nem maradna meg (22.1). Ez a 22.5-ben hiányolt korlát.
3. A *Letiltom* gomb egy `UserBlock` sort vesz fel. A küldés és a gépelés **mindkét irányban** megáll. A letiltott annyit lát: „Ebben a beszélgetésben most nem lehet írni.” A meglévő üzenetek mindkettőjüknél megmaradnak, mert bizonyítékra is szükség lehet.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Az egyik ablakban gépelsz | a másikban „… gépel…”, majd magától eltűnik |
| Harmadik fiókkal, a konzolból meghívod a `Typing` metódust az 1-es beszélgetésre (lent) | senkinél nem jelenik meg semmi |
| *Letiltom*, majd a másik fél küld | az üzenete mellett ott az ok és az *Újra* gomb |
| Ugyanez kikapcsolt JavaScripttel | az ok a mező fölött, az üzenet szövege a mezőben marad |

Az oldal kapcsolata egy modulban van, a konzolból nem éred el. A `signalR` viszont globális, tehát nyithatsz egy másikat, ugyanazzal a belépéssel:

```javascript
const probe = new signalR.HubConnectionBuilder().withUrl("/hubs/chat").build();
await probe.start();
await probe.invoke("Typing", 1);
```

> **Figyeld meg: letiltás nélkül ne add ki.** A privát üzenet az első hely, ahol valakit zaklatni lehet az oldaladon, és ezt senki más nem látja. A letiltás, a bejelentés (4. feladat) és az, hogy idegentől csak egy üzenet jöhessen (3. feladat), nem extra, hanem a funkció része. Vizsgaremekben legalább a letiltás legyen meg, a másik kettőt pedig említsd.

---

## 33.6 Tesztek

| Fájl | Mit bizonyít? |
|---|---|
| `ChatServiceTests` | egyszerre kezdett beszélgetés; idegen; húszszor elküldött üzenet; ugyanaz a `ClientId` másik beszélgetésben; letiltás; olvasottság; régebbi üzenetek |
| `ChatPageTests` | fórumtól az üzenetig szkript nélkül; hiba után megmaradó szöveg; `404`, `401`, `400`; két élő kapcsolat; „gépel” csak a párnak; korlát felhasználónként |
| `BrowserTests` | két valódi ablak: szám a menüben, „Látta”, elakadt küldés és *Újra* |

A szolgáltatás tesztje a `FakeChatUpdates` osztályt kapja, amely csak feljegyzi, mit küldtek volna ki. A böngészős teszt a hálózati hibát is elő tudja állítani, egyetlen kérés erejéig:

```csharp
await anna.RouteAsync("**/api/messages/*", route => route.AbortAsync(),
    new() { Times = 1 });
await SendAsync(anna, "Másodszorra megy el.");
await anna.GetByRole(AriaRole.Button, new() { Name = "Újra" }).ClickAsync();
await Assertions.Expect(bela.GetByText("Másodszorra megy el.")).ToHaveCountAsync(1);
```

**Ellenőrizd:** *Run All Tests*: 333 zöld teszt.

> **Jó tudni: két szervernél.** Amit a 22.6 a közös üzenőfalról (*backplane*) ír, a `Clients.User` hívásra is igaz: nélküle csak azokat éri el, akik ugyanahhoz a példányhoz csatlakoztak. Az üzenet ilyenkor sem vész el, csak nem azonnali: a következő oldalletöltés vagy újracsatlakozás hozza el.

## Mi a hiba?

**A)** Bárki beleolvas bárki beszélgetésébe, pedig a hub fölött ott az `[Authorize]`.

```csharp
[Authorize]
public class ChatHub : Hub<IChatClient>
{
    public async Task Join(int conversationId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"chat-{conversationId}");
    }
}
```

**B)** A címzettnél megjelenő üzenet azonosítója mindig 0, és néha frissítés után nincs is meg.

```csharp
context.ChatMessages.Add(message);
await hub.Clients.User(partnerId).MessageArrived(conversationId, ToRow(message, partnerId));
await context.SaveChangesAsync();
```

**C)** Nincs hiba a naplóban, a másik félhez mégsem érkezik meg semmi.

```csharp
await hub.Clients.User(partner.Email!).MessageArrived(conversationId, row);
```

**D)** Két baj is van vele. Az egyik csak akkor látszik, ha az üzenet három sorból áll.

```typescript
find(".message-text", bubble).innerHTML = message.text.replace("\n", "<br>");
```

**E)** Aki lecsukja a laptopját, és ebéd után kinyitja, annak a kapcsolata helyreáll, de a délben kapott üzenetek hiányoznak.

```typescript
connection.on("MessageArrived", (id, message) => show(message));
connection.onreconnected(async () => { offline.hidden = true; });
```

## Gyakorló feladatok

1. **Szólj, ha nincs itt.** Ha egy üzenet tizenöt percig olvasatlan, menjen ki egy levél (20. fejezet), de beszélgetésenként és naponta legfeljebb egy. Benne legyen-e a szöveg?
2. **Csoportos beszélgetés.** A foglalkozás résztvevői közös beszélgetést kapjanak. Mi lesz a `PairKey`-jel, az `IsMine`-nal és a „Látta” felirattal, ha hatan vannak?
3. **Idegentől csak egy.** Amíg a címzett nem válaszolt, a kezdeményező egyetlen üzenetet küldhessen.
4. **Üzenet bejelentése.** A munkatárs csak azt az egy üzenetet lássa, amelyet a címzett átadott neki, a beszélgetés többi részét ne.
5. **Kép küldése.** A 18. fejezet feltöltésével. Ki kérheti le a képet, és hogyan ellenőrzöd?
6. **Elérhető.** Zöld pont annál, aki épp fent van. Hol tartod számon, ha egy embernek három lapja van nyitva, és mi történik, ha a szerver újraindul?

> **Interjún és vizsgán.** Csevegésnél a kérdés mindig ez: „mi van, ha a másik épp nincs fent?”. A jó válasz egy mondat: az üzenet az adatbázisban van, a SignalR csak szól róla, a visszatérő oldal pedig az utolsó ismert azonosító után mindent lekér. Ha ezt élőben is megmutatod, hálózat kikapcsolva, utána visszakapcsolva, a többi kérdés már barátságos lesz.

---

# 34 – Architektúra: hová kerüljön, és ki tudhat róla?

| | |
|---|---|
| **Témakör** | függőségek iránya; Clean Architecture; vertikális szelet; CQRS; események az alkalmazáson belül; moduláris monolit; szerkezeti tesztek; döntési napló |
| **Előfeltétel** | 13., 17. és 20. fejezet |
| **Emlékeztető** | a függőség megfordítása: 13.1; sorzár: 10.5; kimenő postaláda: 20.2; view component: 6.4 |
| **Becsült idő** | 1 hét (kb. 5 óra) |
| **Mintakód** | [`samples/CH34`](samples/CH34): a fejezet végi állapot; innen indulsz: [`CH33`](samples/CH33) |

Az alkalmazásban harminchárom fejezet után több mint harminc mappa van, és minden új funkció nyolc helyen nyúl bele. Két ember még elboldogul vele. Ez a fejezet arról szól, mi történik ötnél, és mitől lehet egy funkciót két év múlva is **kivenni**. Közben elkészül a várólista: aki egy betelt foglalkozásról lemaradt, levelet kap, ha valaki lemondja.

**Olvasnivaló a fejezethez:** [Common web application architectures](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures) (Microsoft Learn, angolul).

> **Elmélet: mi az architektúra?**
>
> Azok a döntések, amelyeket **drága megváltoztatni**. Hogy egy metódusnak mi a neve, tíz perc alatt átírod. Hogy a jelentkezés tud-e a levélküldésről, azt két év múlva hónapok alatt. Két kérdés köré rendezhető:
>
> - **Összetartás** (*cohesion*): ami együtt változik, egymás mellett van-e?
> - **Csatolás** (*coupling*): ha ezt átírom, mi törik el máshol?
>
> Minden mintának ebben a fejezetben ez a kettő a tétje. És mindegyiknek ára van: több fájl, több ugrás olvasás közben. Az a jó szerkezet, amelyik a **ti** változásaitokat teszi olcsóvá, nem az, amelyikből a legszebb ábra rajzolható.

---

## 34.1 Merre mutatnak a nyilak?

**Cél:** tudd, melyik mappa melyiktől függ, és ezt ne neked kelljen fejben tartanod.

Nézd végig a `using` sorokat mappánként. Nálunk ez jött ki, a lényeg:

```text
Controllers → Services, Repositories, Queries, ViewModels, …
Services    → Data, Mail, Models, ViewModels, …
Data        → Models, Services    ← ez meg mit keres itt?
Models      → (semmi)
```

A `Models` a legbelső, rá mindenki mutathat, ő senkire: ez jó. A `Data → Services` viszont kör: a szolgáltatások használják az adatréteget, az adatréteg pedig a szolgáltatásokat. A tettes a 17.4 naplózó interceptora, amely megkérdezi, ki van belépve, és ehhez az `ICurrentUser` a `Services` mappában volt.

**Működés:**

1. Az interfész oda költözik, **ahol használják**, a megvalósítása oda, ahol a tudás van:

   ```text
   Data/ICurrentUser.cs             az adatréteg kérése: „kell egy azonosító”
   Authorization/CurrentUser.cs     a válasz: a sütiből olvassa ki
   ```

   ```csharp
   namespace WorkshopWeb.Data;

   // Az adatréteg csak ennyit kér. Hogy sütiből vagy máshonnan jön, nem tudja.
   public interface ICurrentUser
   {
       string? Id { get; }
   }
   ```

   Egyetlen működő sor sem változott, a nyíl mégis megfordult: most az `Authorization` mutat a `Data`-ra. Ez a 13.1 elve egy valódi hibán.
2. Hogy ne jöjjön vissza, teszt lesz belőle. NuGet a tesztprojektbe: `TngTech.ArchUnitNET.xUnit`. Új fájl: `ArchitectureTests.cs`:

   ```csharp
   // A docs/adr mappa döntései, lefuttatható alakban.
   public class ArchitectureTests
   {
       private static readonly Architecture app =
           new ArchLoader().LoadAssemblies(typeof(Program).Assembly).Build();

       [Theory]
       [InlineData("Models", "Data|Services|Repositories|Queries|Controllers|Features")]
       [InlineData("Data", "Services|Repositories|Queries|Controllers|Features")]
       [InlineData("Services", "Controllers|Live|Features")]
       [InlineData("Shop", "Payments|Archive|Services|Controllers|Features")]
       [InlineData("Payments", "Archive|Services|Controllers|Features")]
       [InlineData("Purchasing", "Shop|Payments|Archive|Controllers|Features")]
       [InlineData("Forum", "Chat|Shop|Services|Controllers|Features")]
       [InlineData("Chat", "Forum|Shop|Services|Controllers|Features")]
       [InlineData("Features", "Controllers|Services|Repositories")]
       public void Folder_DoesNotDependOn(string folder, string forbidden)
       {
           // Egy elírt tiltott név csendben semmit nem tiltana.
           Assert.All(forbidden.Split('|'), name => Assert.Contains(app.Types,
               t => $"{t.Namespace.FullName}.".StartsWith($"WorkshopWeb.{name}.")));

           IArchRule rule = Types().That()
               .ResideInNamespaceMatching($@"^WorkshopWeb\.{folder}(\.|$)")
               .Should().NotDependOnAny(Types().That()
                   .ResideInNamespaceMatching($@"^WorkshopWeb\.({forbidden})(\.|$)"));

           rule.Check(app);
       }
   ```

   A `Types()` ebből jön: `using static ArchUnitNET.Fluent.ArchRuleDefinition;`. A `Features` mappa a 34.3-ban születik: addig hagyd ki a nevét a listákból, és az utolsó sort is. Ugyanígy marad ki annak a fejezetnek a mappája, amelyet nem csináltál meg: a `Shop` és a `Payments` a webáruházé (25–28.), a `Purchasing` a 30., a `Forum` a 32., a `Chat` a 33. fejezeté.

**Ellenőrizd:** tedd vissza az interfészt a régi helyére. A teszt nevet mond:

```text
WorkshopWeb.Data.AuditInterceptor does depend on "WorkshopWeb.Services.ICurrentUser"
```

> **Figyeld meg: a lefordított kódot nézi, nem a `using` sorokat.** Egy teljes névvel leírt hivatkozás egy metódus közepén is lebukik. (A `const` és a `nameof` nem, mert azokat a fordító az értékükre cseréli.) Ha a vizsgált mappa neve van elírva, a teszt piros lesz, mert nem talál típust. Ha a **tiltotté**, akkor viszont magától zöld lenne, valódi szabálysértés mellett is: ezért áll az elején az a két sor. Egy ellenőrzés, amely csendben semmit nem ellenőriz, rosszabb, mint a semmi.

---

## 34.2 Négy projekt vagy négy mappa?

A legtöbb cégnél, ahol „Clean Architecture” áll a hirdetésben, ilyen megoldás fogad:

```text
Korong.Domain           Workshop, Booking, szabályok           → semmi
Korong.Application      használati esetek, interfészek         → Domain
Korong.Infrastructure   EF Core, levél, fájl, külső API        → Application
Korong.Web              controllerek, nézetek, Program.cs      → Application, Infrastructure
```

> **Új elem: Clean Architecture**
>
> A nyilak **befelé** mutatnak. Középen az üzleti szabályok vannak, amelyek nem tudják, hogy van adatbázis vagy web. A külső rétegek a belsők interfészeit valósítják meg. Ugyanezt a gondolatot hívják *onion* és *hexagonal* (*ports and adapters*) architektúrának is, kis eltérésekkel. A külön projekt annyit ad hozzá, hogy a rossz irányú hivatkozás **le sem fordul**.

Mi kellene hozzá nálunk? A `BookingService` közvetlenül az EF Core-t használja: `FromSql`, `ExecuteDeleteAsync`, tranzakció. Az `Application` projektben ezt nem tehetné, ott csak interfész lehet. Ki kellene mondani, mit kér valójában: `LockWorkshopAsync`, `CountSeatsAsync`, `AddAsync`, `InTransactionAsync`. Ezeket az `Infrastructure` írja meg.

| | Egy projekt, mappákkal | Négy projekt |
|---|---|---|
| Új mező a jelentkezésen | 3–4 fájl | 5–7 fájl, három projektben |
| Rossz irányú hivatkozás | a teszt szól | a fordító szól |
| Szabály tesztje adatbázis nélkül | csak ahol szétválasztottuk (13.4) | mindenhol lehet |
| Második belépési pont (mobil API, konzol) | másolás vagy átszervezés | új projekt az `Application` mellé |
| Kezdőnek | gyorsan megtalál mindent | az első hét ugrálással telik |

Mi az elsőnél maradunk, és ezt a 34.6-ban le is írjuk. Az átállás útja nyitva van: ha a mappák nyilai jó irányba mutatnak, a szétszedés jórészt fájlmozgatás. Fordítva sokkal nehezebb.

> **Elmélet: gazdag és vérszegény modell**
>
> Nálunk a `Booking` csak adat, minden szabály a `BookingService`-ben van. Ezt **vérszegény** (*anemic*) modellnek hívják, és sok szabálynál gond: bárki megteheti, hogy új `Booking`-ot ad a contexthez, és kikerüli az ellenőrzést. A **gazdag** modellben a szabály az adat mellett lakik, a kívülről írható tulajdonság eltűnik:
>
> ```csharp
> public BookingResult TryBook(string userId, int seats, DateTime now)
> {
>     if (StartsAt <= now) { return BookingResult.AlreadyStarted; }
>     if (FreeSeats < seats) { return BookingResult.NotEnoughSeats; }
>     bookings.Add(new Booking(this, userId, seats, now));
>     return BookingResult.Success;
> }
> ```
>
> Adatbázis nélkül tesztelhető, és nem lehet megkerülni. Az ára: ehhez a foglalkozás **összes** jelentkezését be kell tölteni, és a zárolás akkor is kell. A **DDD** (*domain-driven design*) ezt a gondolatot viszi végig. A két szava, amelyet interjún kérdeznek: *aggregate*, az együtt betöltött és együtt mentett objektumok köre (itt a foglalkozás és a jelentkezései), és *bounded context*, az a terület, amelyen belül egy szó egyet jelent (a „vendég” mást jelent a könyvelésnek és az oktatónak).

---

## 34.3 Egy funkció, egy mappa

**Cél:** a várólista minden sora egy helyen legyen, és egy év múlva egy mozdulattal törölhető.

A mappáink eddig **fajta** szerint álltak: minden controller egy helyen, minden nézetmodell egy helyen. A `Shop`, a `Forum` és a `Chat` félúton jár: a szolgáltatásaik már együtt vannak, a modelljeik, a controllereik és a nézeteik nem. A várólista így nyolc mappába szóródna. A **vertikális szelet** (*vertical slice*) a funkció szerint csoportosít:

```text
Features/
  _ViewImports.cshtml
  Waitlist/
    WaitlistEntry.cs           tábla és beállítása
    JoinWaitlist.cs            „szóljatok, ha lesz hely”
    NotifyWaitlist.cs          szól, ha lett
    WaitlistController.cs      POST /waitlist/5
    WaitlistViewComponent.cs   a gomb vagy a „várólistán vagy” felirat
    Waitlist.cshtml
    WaitlistSetup.cs           bejegyzés a Program.cs-nek
```

**Működés:**

1. A tábla a szeletben írja le magát, így az `ApplicationDbContext`-nek nem kell tudnia róla. Nincs `DbSet` sem, a szelet `context.Set<WaitlistEntry>()`-vel éri el:

   ```csharp
   public class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
   {
       public void Configure(EntityTypeBuilder<WaitlistEntry> builder)
       {
           builder.ToTable("WaitlistEntries");
           builder.HasIndex(e => new { e.WorkshopId, e.UserId }).IsUnique();
       }
   }
   ```

   Az `OnModelCreating` végére egy sor kerül, és minden későbbi szelettel is működik: `modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);`. Utána `Add-Migration AddWaitlist`.

2. A művelet egy adat és egy osztály, amely végrehajtja:

   ```csharp
   public record JoinWaitlist(int WorkshopId, string UserId);

   public class JoinWaitlistHandler(ApplicationDbContext context, TimeProvider time)
   {
       // false, ha nincs miért várni: nincs ilyen, elkezdődött, van még hely,
       // vagy már jelentkezett.
       public Task<bool> HandleAsync(JoinWaitlist command)
       {
           return context.InTransactionAsync(() => TryJoinAsync(command));
       }

       private async Task<bool> TryJoinAsync(JoinWaitlist command)
       {
           DateTime now = time.GetLocalNow().DateTime;
           Workshop? workshop = await context.LockWorkshopAsync(command.WorkshopId);
           if (workshop is null || workshop.StartsAt <= now)
           {
               return false;
           }
           IQueryable<Booking> bookings = context.Bookings
               .Where(b => b.WorkshopId == command.WorkshopId);
           if (await bookings.SumAsync(b => b.Seats) < workshop.Capacity
               || await bookings.AnyAsync(b => b.UserId == command.UserId))
           {
               return false;
           }
   ```

   A folytatás felveszi a sort, ha még nincs, és ha már szóltunk neki, újra a sor végére állítja. A `LockWorkshopAsync` a 10.5 sorzárja: most már három helyen kell, ezért a `BookingService`-ből a `Data/TransactionExtensions.cs`-be került.

3. A controller és a view component a szokásos, csak a helyük új. A nézet útvonalát ki kell írni, mert a keretrendszer a `Views` mappában keresné:

   ```csharp
   return View("~/Features/Waitlist/Waitlist.cshtml",
       new WaitlistViewModel(workshopId, isWaiting));
   ```

   A `Features` mappának saját `_ViewImports.cshtml` kell, a `Views` mappáé ide nem ér el.

4. Bekötés, két sor a szeleten kívül. A `Program.cs`-ben `builder.Services.AddWaitlist();`, a `_Booking.cshtml` „már nem lehet jelentkezni” ágában pedig, a 22. fejezet „Felszabadult egy hely!” üzenete alatt (ott már csak a még el nem kezdett foglalkozás jut el):

   ```html
   @if (User.Identity?.IsAuthenticated == true)
   {
       <vc:waitlist workshop-id="Model.Workshop.Id" />
   }
   ```

5. És a szabály, amely miatt ez több, mint mappázás:

   ```csharp
   // Ezért lehet a várólistát egyetlen mozdulattal kivenni.
   [Fact]
   public void Features_AreKnownOnlyByTheComposition()
   {
       IArchRule rule = Types().That()
           .ResideInNamespaceMatching(@"^WorkshopWeb\.(?!Features(\.|$)|Migrations)")
           .Should().NotDependOnAny(Types().That()
               .ResideInNamespaceMatching(@"^WorkshopWeb\.Features(\.|$)"));

       rule.Check(app);
   }
   ```

**Ellenőrizd:** töröld (próbából) a mappát, a `Program.cs` két sorát, és fordíts. A webprojekt hibátlanul lefordul, a tesztek közül csak a várólistáéit kell kivenni. A táblát a következő `Add-Migration` dobja el.

> **Figyeld meg: a nézet nem szólt.** A próba után a `<vc:waitlist …>` ott maradt a `_Booking.cshtml`-ben, és a fordító nem jelzett: az ismeretlen címkét sima HTML-ként kiírja. A Razor címkéinél a fordító nem véd meg, keress rá a névre.

> **Elmélet: CQRS**
>
> A *command–query responsibility segregation* annyit mond: az **írás** és az **olvasás** külön úton jár, mert mást kívánnak. Az írásnak szabály, zár és tranzakció kell, az olvasásnak gyors, laposra vetített sor. Nálunk már a 17. fejezet óta így van: a `Queries` mappa csak olvas, `Select`-tel, követés nélkül, a `BookingService` csak ír. A `JoinWaitlist` ennek a formálisabb alakja. **Nem** kell hozzá két adatbázis, eseménytár vagy külső csomag; azok a nagyobb rendszerek további lépései.

> **Jó tudni: MediatR.** Sok projektben a controller nem a handlert kapja meg, hanem egy közvetítőt: `await mediator.Send(new JoinWaitlist(id, userId))`. Az előnye a **csővezeték**: naplózás, ellenőrzés, tranzakció minden kérés köré egyszer megírva. Az ára, hogy a „Go to Definition” nem visz el a végrehajtó kódhoz. A legismertebb csomag, a **MediatR** a 13-as verziótól kereskedelmi licencű (a 12.5 még Apache 2.0). Meglévő projektben gyakran találkozol vele, újban előbb kérdezd meg, kell-e.

> **Elmélet: réteg vagy szelet?** A két kérdés más. A réteg (34.2) a kódot **fajta** szerint vágja, és a csatolást csökkenti: a szabály ne tudjon az adatbázisról. A szelet **funkció** szerint vág, és az összetartást növeli: ami együtt változik, legyen egymás mellett. Nem zárják ki egymást: négy projektnél a szeletek az `Application` projekten **belül** laknak. A mi szeletünk viszont közvetlenül a `DbContext`-et használja, amit a Clean Architecture tiltana. Ez tudatos engedmény: egy ötven soros funkciónál az interfész csak egy újabb fájl volna.

---

## 34.4 A jelentkezés ne tudjon a várólistáról

**Cél:** lemondáskor a várólista értesüljön, de a `BookingService`-ben ne szerepeljen a neve.

A kézenfekvő megoldás a `CancelAsync` végén egy `await waitlist.NotifyAsync(…)`. Jövőre jön a hűségpont, a statisztika és a naptárszinkron, és a lemondásnak öt új függősége lesz. A megfordítás: a lemondás **bejelenti**, mi történt, és akit érdekel, figyel rá.

**Működés:**

1. Új mappa: `Events`. Az esemény múlt időben szól:

   ```csharp
   // Múlt időben: már megtörtént, nem lehet visszautasítani.
   // A küldő a foglalkozás sorát zárolva tartja, amíg a figyelők futnak.
   public record SeatsFreed(int WorkshopId, int Seats);
   ```

2. A továbbító elfér egy képernyőn. A DI-tárolótól több bejegyzést is lehet kérni ugyanarra az interfészre (`GetServices`):

   ```csharp
   public interface IEventHandler<in TEvent>
   {
       Task HandleAsync(TEvent happened);
   }

   // A küldő nem tudja, ki figyel. A figyelők sorban, a küldő tranzakciójában
   // futnak: ha az egyik hibázik, a kiváltó művelet is visszagördül.
   public class EventPublisher(IServiceProvider services)
   {
       public async Task PublishAsync<TEvent>(TEvent happened)
       {
           foreach (IEventHandler<TEvent> handler in
               services.GetServices<IEventHandler<TEvent>>())
           {
               await handler.HandleAsync(happened);
           }
       }
   }
   ```

3. A `CancelAsync` eddig egyetlen utasítás volt, most tranzakció lett:

   ```csharp
   private async Task<bool> TryCancelAsync(int bookingId, int workshopId, string userId)
   {
       await context.LockWorkshopAsync(workshopId);
       int seats = await context.Bookings
           .Where(b => b.Id == bookingId)
           .Select(b => b.Seats)
           .FirstOrDefaultAsync();
       // Egyetlen utasítás: ha közben megjön a fizetés, már nem töröl.
       int changed = await context.Bookings
           .Where(b => b.Id == bookingId
               && b.UserId == userId
               && b.PaidAt == null
               && b.Workshop.StartsAt > DateTime.Now)
           .ExecuteDeleteAsync();
       if (changed == 0)
       {
           return false;
       }
       await events.PublishAsync(new SeatsFreed(workshopId, seats));
       return true;
   }
   ```

4. A figyelő a szeletben lakik. Annyi embernek szól, ahány hely felszabadult:

   ```csharp
   public class NotifyWaitlist(ApplicationDbContext context, Outbox outbox,
       TimeProvider time, IOptions<SiteOptions> options) : IEventHandler<SeatsFreed>
   {
       public async Task HandleAsync(SeatsFreed happened)
       {
           List<WaitlistEntry> next = await context.Set<WaitlistEntry>()
               .Include(e => e.User)
               .Include(e => e.Workshop)
               .Where(e => e.WorkshopId == happened.WorkshopId && e.NotifiedAt == null)
               // Aki közben magától jelentkezett, annak már nem kell szólni.
               .Where(e => !e.Workshop.Bookings.Any(b => b.UserId == e.UserId))
               .OrderBy(e => e.CreatedAt)
               .Take(happened.Seats)
               .ToListAsync();
   ```

   A ciklusa levelet tesz a postaládába (20.2), és kitölti a `NotifiedAt` mezőt.
5. Bejegyzés a `WaitlistSetup`-ban: `services.AddScoped<IEventHandler<SeatsFreed>, NotifyWaitlist>();`, a `Program.cs`-ben pedig `builder.Services.AddScoped<EventPublisher>();`.

**Ellenőrizd:**

| Mit csinálsz? | Mi történik? |
|---|---|
| Betelt foglalkozás, belépve | „Szóljatok, ha felszabadul egy hely” gomb |
| Megnyomod | „Várólistán vagy” felirat, a második kattintás nem ront a helyeden |
| Valaki lemond egy helyet | a sorban **első** levele a postaládában, a többi vár tovább |
| Kiveszed az `AddScoped<IEventHandler…` sort (és a fölöslegessé vált `using`-ot) | a lemondás ugyanúgy működik, levél nincs |
| A munkatárs megemeli a férőhelyet | **nem** megy levél: onnan még senki nem küld eseményt (2. feladat) |

> **Figyeld meg: a zár nélkül két ember kapott tíz levelet.** Tíz egyszerre érkező lemondás, tizenketten a várólistán. A `LockWorkshopAsync` sora nélkül a próbán tíz helyett **két** különböző ember kapta mind a tíz levelet, mert a lemondások egyszerre olvasták ki ugyanazt az „első várakozót”. A sorzárral tízen kaptak egyet-egyet. Ez a hiba egyesével kattintgatva soha nem jön elő, ezért teszt őrzi (`Cancel_TenAtOnce_NotifiesTenPeople`).

> **Elmélet: tranzakcióban vagy utána?**
>
> | | A tranzakcióban (mi) | A véglegesítés után |
> |---|---|---|
> | Ha a figyelő hibázik | a lemondás is visszagördül | a lemondás megvan, a figyelő dolga elveszett |
> | Mit tehet? | ugyanabba az adatbázisba ír | bármit, de újra kell tudni próbálni |
> | Lassú figyelő | a zárat is tovább tartja | csak a választ késlelteti |
>
> Ezért a szabály: a figyelő **nem hív külső szolgáltatást**, legfeljebb a postaládába ír. A kettő jó tulajdonságait éppen a 20.2 postaládája köti össze: a feladat a tranzakcióval együtt rögzül, az elvégzése utána, akárhányszor újrapróbálva. Ha a figyelő egy **másik alkalmazásban** lakik, ugyanez történik, csak a postaládát egy üzenetsor (RabbitMQ, Azure Service Bus) üríti.

> **Figyeld meg: az esemény ára.** A `TryCancelAsync`-et olvasva nem látszik, hogy levél megy ki. Ha csak egy figyelő van, és mindig is egy lesz, a közvetlen hívás őszintébb. Esemény akkor kell, ha a küldőnek tényleg **nem kell tudnia** a fogadóról. A szabad helyek élő frissítése (22. fejezet) ezért maradt közvetlen hívás: az a jelentkezés része.

---

## 34.5 Moduláris monolit, és amikor már nem elég

Gondold tovább a szeletet. A foglalkozások, a jelentkezés, a számlázás és a hírlevél egy-egy **modul**: saját mappa vagy projekt, saját táblák saját sémában (`billing.Invoices`), és egy szűk felület, amelyen a többi megszólítja. Egy modul **nem olvassa** a másik tábláit, hanem kérdez vagy eseményt figyel. Mindez egy folyamatban, egy adatbázissal, egy kiadással. Ez a **moduláris monolit**.

A *microservice* ennek a szétvágott változata: minden modul külön alkalmazás, külön adatbázissal, külön kiadással. A kettő közti különbség nem a kód szépsége:

| | Moduláris monolit | Microservice |
|---|---|---|
| Hívás a másik modulba | metódus, ezredmásodperc töredéke | hálózat: időkorlát, újrapróbálás (21. fejezet) |
| Két modul egy tranzakcióban | igen | nem, helyette esemény és kiegyenlítő lépés (*saga*) |
| Egy hiba nyoma | egy veremkövetés | elosztott nyomkövetés (24.3), több napló |
| Külön kiadás, külön méretezés | nem | igen |
| Kinek való? | egy–három csapatnak | sok csapatnak, amelyek egymást várják |

A microservice elsősorban **szervezeti** kérdésre válasz: hogyan adjon ki nyolc csapat naponta anélkül, hogy egyeztetnének. Ha ez nem a ti kérdésetek, csak az árát fizetitek meg. Ha pedig egyszer az lesz, egy jól elválasztott modul kivágható. Egy összegabalyodott monolitból szétvágott rendszer ugyanolyan gabalyodott marad, csak hálózattal a szálak között.

---

## 34.6 Miért csináltuk így?

**Cél:** két év múlva egy új kolléga ne „megjavítsa” azt, amit okkal döntöttetek el.

> **Új elem: döntési napló (ADR)**
>
> Az *architecture decision record* egy fél oldalas `.md` a repóban, döntésenként egy: **helyzet, döntés, következmények**. Dátuma van, és utólag nem írjuk át. Ha változik a döntés, új készül, a régi állapota pedig „felváltotta: 7.” lesz.

`docs/adr/0002-waitlist-as-slice.md`:

```markdown
# 2. A várólista külön szeletben, MediatR nélkül

Dátum: 2026-12-25. Állapot: elfogadva.

## Helyzet

A várólista önálló funkció: a jelentkezés nem függ tőle, és lehet, hogy egy év
múlva kivesszük. A megrendelő kérése: „próbáljuk ki egy szezonban”.

## Döntés

- Minden fájlja a `Features/Waitlist` mappában van.
- A jelentkezés a `SeatsFreed` eseménnyel szól, és nem tudja, ki figyel rá.
- Az eseményt saját, húszsoros osztály továbbítja. A MediatR ugyanezt tudja, de
  a 13-as verziótól kereskedelmi licencű, és nekünk egy eseményünk van.

## Következmények

- A figyelők a kiváltó tranzakcióban futnak. Ha a várólista hibázik, a lemondás
  is meghiúsul. Ezért figyelő nem hív külső szolgáltatást, csak a postaládába ír.
- A meglévő funkciókat nem szervezzük át. Két elrendezés él egymás mellett:
  új, önálló funkció szeletbe kerül, a régi bővítése a régi helyére.
```

A legértékesebb rész a **következmények**, és abban is az, ami rossz. Aki csak előnyöket ír, az nem döntést rögzített, hanem reklámot. Az első napló (`0001-single-project.md`) azt mondja ki, miért nem bontottuk négy projektre, és **mikor vennénk elő újra**: ha lesz második belépési pont, vagy ötnél többen dolgozunk rajta.

> **Jó tudni:** ezt a döntést egy pull request (16. fejezet) leírásában is meg lehet írni, de azt két év múlva senki nem találja meg. A repóban lévő fájl a kóddal együtt utazik, és a keresésben is előjön.

**A tesztekben:** a `WaitlistTests` böngésző nélkül, valódi kérésekkel járja végig a várólistát, és egy próbában tízen mondanak le egyszerre. Az `ArchitectureTests` egy-két másodperc, adatbázis nem kell hozzá. A `BookingService` tesztjei olyan küldőt kapnak, amelyre senki nem figyel (`TestEvents.NobodyListens`).

## Mi a hiba?

**A)** Működik. Mi lesz, ha a levelezőszerver tíz másodpercig nem válaszol?

```csharp
public class NotifyWaitlist(IMailSender mail) : IEventHandler<SeatsFreed>
{
    public async Task HandleAsync(SeatsFreed happened)
    {
        await mail.SendAsync(…);
    }
}
```

**B)** Az esemény neve elárulja, hogy nem esemény. Mi lenne helyette?

```csharp
public record SendWaitlistEmail(int WorkshopId);
```

**C)** A Clean Architecture ábráján minden rendben. Miért nem az?

```csharp
namespace Korong.Domain;

[Table("Bookings")]
[JsonConverter(typeof(BookingJsonConverter))]
public class Booking { … }
```

**D)** Nyolc interfész, nyolc osztály, mindegyikből pontosan egy megvalósítás, a tesztek is az igazit használják. Mit kérdeznél a szerzőtől?

```csharp
builder.Services.AddScoped<IWaitlistEntryFactoryProvider, WaitlistEntryFactoryProvider>();
```

**E)** Két szelet. Mi romlott el, és milyen teszt vette volna észre?

```csharp
namespace WorkshopWeb.Features.Loyalty;

public class AddPoints(WorkshopWeb.Features.Waitlist.JoinWaitlistHandler waitlist) { … }
```

## Gyakorló feladatok

1. **Leiratkozás.** Legyen a várólistáról „Mégsem kérem” gomb. Hány fájlhoz nyúltál a szeleten kívül? Ha nem nullához, miért?
2. **Második küldő.** A férőhely emelése is helyet szabadít fel. Küldj onnan is `SeatsFreed` eseményt. Hol a tranzakció, és hány sort kellett a várólista mappájában átírnod?
3. **Második figyelő.** A munkatársi oldal (22.4) is szóljon, ha lemondás történt. Megírhatod figyelőként? Gondold végig, mikor fut a figyelő, és mi lesz az üzenettel, ha utána valami visszagördíti a lemondást (22.3).
4. **Elcsúszott határ.** A `WorkshopService.GetCategoryItemsAsync` `SelectListItem`-et ad vissza, vagyis a szolgáltatás tud az MVC legördülő listájáról. Tiltsd meg egy szerkezeti teszttel a `Microsoft.AspNetCore.Mvc` névteret a `Services` mappában, és javítsd ki, amit talál.
5. **Gazdag modell.** Írd át próbából a jelentkezést a 34.2 `TryBook` metódusára, és írj hozzá három tesztet adatbázis nélkül. Mi lett jobb, és mi történik egy kétszáz fős rendezvénynél?
6. **Írd meg.** Fogalmazz ADR-t a saját projekted egyik döntéséről: miért ez az adatbázis, miért nem SPA. Legalább két **hátrányt** írj bele.

> **Interjún.** „Milyen architektúrát választanál?” Aki rögtön nevet mond, az elvérzett. A jó válasz kérdéssel kezdődik: hányan dolgoznak rajta, meddig él, mi változik benne gyakran, van-e második kliens. Utána jöhet egy konkrét döntés az árával együtt: „egy projektnél maradtunk, mert ketten voltunk; az lett a hátránya, hogy…”. A medior ismeri a mintákat. A senior azt is el tudja mondani, mikor **nem** használta őket.

---

# 35 – Egy alkalmazás, több ügyfél: funkciókapcsoló és bérlők

| | |
|---|---|
| **Témakör** | funkciókapcsoló (*feature flag*), fokozatos bevezetés; több bérlő (*multi-tenancy*): elkülönítés szűrővel, mentéskor és az adatbázisban; bérlő a gyorsítótárban, a sütiben és a háttérmunkában |
| **Előfeltétel** | 17., 20., 21. és 34. fejezet |
| **Emlékeztető** | globális szűrő: 17.3; interceptor: 17.4; háttérmunkás: 20.3; `HybridCache`: 21.3; a várólista szelete: 34.3 |
| **Becsült idő** | 4–5 óra |
| **Mintakód** | [`samples/CH35`](samples/CH35): a fejezet végi állapot, benne a `HousesWeb` is; innen indulsz: [`CH34`](samples/CH34) |

Két hírt kaptál egy napon. A megrendelő tavasszal csak a látogatók **egy részének** mutatná a várólistát, és ha nem válik be, azonnal kikapcsolná. A szomszéd megyéből pedig egy másik kézművesház kérte, hogy ők is használhassák az oldalt. Mindkettő ugyanaz a kérdés: hogyan viselkedjen **egy** futó alkalmazás másképp különböző embereknek?

**Olvasnivaló a fejezethez:** [Feature management in .NET](https://learn.microsoft.com/azure/azure-app-configuration/feature-management-dotnet-reference), [Multi-tenancy (EF Core)](https://learn.microsoft.com/ef/core/miscellaneous/multitenancy) (Microsoft Learn, angolul).

---

## 35.1 Funkciókapcsoló

**Cél:** a várólista kikapcsolható új kiadás és újraindítás nélkül, és bekapcsolható csak a látogatók negyedének.

> **Elmélet: a kiadás és a bekapcsolás két külön dolog**
>
> A 16. fejezet óta minden kész munka a `main` ágra kerül, onnan pedig az élesre. Mi legyen egy háromhetes munkával? Külön ágon tartani veszélyes: mire kész, a `main` elment mellette. A **funkciókapcsolóval** félkészen is bekerül, csak nem látja senki. A bekapcsolás napját így nem a fejlesztő dönti el, és a visszavonás egy beállítás, nem egy éjszakai visszaállítás (23.6).

**Működés:**

1. NuGet: `Microsoft.FeatureManagement.AspNetCore`. A `Program.cs`-be:

   ```csharp
   // Ki látja az új funkciót? A süti neve és szerepköre alapján is dönthet.
   builder.Services.AddFeatureManagement().WithTargeting();
   ```

   Az `appsettings.json`-ba:

   ```json
   "FeatureManagement": {
     "Waitlist": true
   },
   ```

2. A név egy helyen szerepel, és rögtön ott van mellette, **meddig él** (`Options/FeatureFlags.cs`):

   ```csharp
   public static class FeatureFlags
   {
       // Próba a tavaszi szezonra, lejár: 2027-06-30.
       public const string Waitlist = "Waitlist";
   }
   ```

3. A nézetben egy tag helper. Ha a kapcsoló ki van kapcsolva, a tartalma le sem fut:

   ```html
   <feature name="@FeatureFlags.Waitlist">
       <vc:waitlist workshop-id="Model.Workshop.Id" />
   </feature>
   ```

   A `_ViewImports.cshtml`-be: `@addTagHelper *, Microsoft.FeatureManagement.AspNetCore`.
4. A gomb elrejtése nem védelem (9.3), a controllerre is kell:

   ```csharp
   [Authorize]
   [FeatureGate(FeatureFlags.Waitlist)]
   [Route("waitlist")]
   public class WaitlistController(JoinWaitlistHandler join) : Controller
   ```

   Kikapcsolva `404` a válasz, mintha nem is létezne.
5. A negyedüknek így kapcsolod be:

   ```json
   "Waitlist": {
     "EnabledFor": [ {
       "Name": "Targeting",
       "Parameters": { "Audience": {
         "Groups": [ { "Name": "Staff", "RolloutPercentage": 100 } ],
         "DefaultRolloutPercentage": 25
       } }
     } ]
   }
   ```

   A munkatársak mind látják, a többiek közül minden negyedik. A csoport neve a szerepkör (9.3).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Betelt foglalkozás oldala, közben az `appsettings.json`-ban `false`, frissítés | a gomb eltűnik, **újraindítás nélkül** |
| Visszaírod | újra ott van |
| *Run All Tests* | 350 zöld teszt |

> **Figyeld meg: ugyanaz az ember mindig ugyanazt látja.** A 25 százalék nem kockadobás. A csomag a felhasználó és a funkció nevéből számol egy számot 0 és 100 között, ezért aki egyszer benne van, a következő oldalon is benne lesz, és 50 százaléknál is bent marad. Létezik egyszerű véletlen szűrő is (`Microsoft.Percentage`), ott a gomb frissítésenként megjelenne és eltűnne. A `Rollout_IsPartialAndStable` teszt ezer látogatóval ellenőrzi. A **névtelen** látogatóknak viszont nincs nevük, a csomag mindannyiukat ugyanannak az egy embernek látja: vagy mindenki megkapja a funkciót, vagy senki. A várólistához be kell lépni, ezért itt ez nem gond.

> **Figyeld meg: mi legyen azzal, aki már várt?** A `NotifyWaitlist` szándékosan **nem** nézi a kapcsolót. Aki feliratkozott, annak levelet ígértünk, és ezt a kikapcsolás nem vonja vissza. A kapcsolónál mindig két kérdés van: ki kezdheti el, és mi legyen azzal, aki már elkezdte. A másodikat szokták elfelejteni.

> **Figyeld meg: a kapcsoló adósság.** Minden kapcsoló megduplázza a lehetséges állapotokat: öt kapcsolónál már harminckettő van, és ennyit senki nem próbál ki. 2012-ben a Knight Capital tőzsdei cég egy régi, bent felejtett kapcsolót használt újra egy másik célra, és mivel az egyik szerveren még a régi kód futott, háromnegyed óra alatt több mint 400 millió dollárt vesztett. Ezért van dátum a kapcsoló mellett. Ha letelt, a kapcsoló is és a **vesztes ág kódja** is törlendő.

> **Jó tudni:** a tartósan kikapcsolható funkció (karbantartás, 15.3) és a jogosultság (19.1) nem funkciókapcsoló, hanem beállítás és szabály. Ha a kapcsolókat nem fejlesztő kezeli, hanem a megrendelő, felület is kell hozzájuk: az *Azure App Configuration*, a *LaunchDarkly* vagy az ingyenes *Unleash* ezt adja.

---

## 35.2 Hol legyen a második ház adata?

A „telepítsük fel nekik is” az első válasz, és két háznál jó is. Húsznál húszszor kell frissíteni, és mindig lesz egy, amelyik kimaradt. Az ügyfelet ilyenkor **bérlőnek** (*tenant*) hívják, mert ugyanabban a házban lakik a többivel, csak másik lakásban.

| | Külön telepítés | Külön adatbázis, közös alkalmazás | Közös táblák |
|---|---|---|---|
| **Elkülönítés** | teljes | erős: rossz kapcsolattal sem lát át | egy kifelejtett feltétel, és átlát |
| **Új ügyfél** | nap | perc: új adatbázis, migráció | egy sor |
| **Frissítés** | ügyfelenként | egy kiadás, de annyi migráció, ahány ügyfél | egy |
| **Egy ügyfél visszaállítása mentésből** | könnyű | könnyű | nehéz: csak az ő sorait kell |
| **Kimutatás az összesről** | nehéz | nehéz | egy lekérdezés |
| **Költség ügyfelenként** | magas | közepes | közel nulla |
| **Kinek való?** | néhány nagy, saját igényekkel | tíz–száz, vagy ha a szerződés kéri | sok kicsi |

**A mi válaszunk a Korongnál** a középső lenne: a táblákhoz nem kell nyúlni, csak a kapcsolatot kell házanként kiválasztani. Ez az a pont, ahol egy meglévő alkalmazás pár nap alatt többbérlőssé tehető:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>((services, options) => options
    .UseSqlServer(services.GetRequiredService<CurrentTenant>().ConnectionString));
```

A beállítás kérésenként újra lefut, ezért minden kérés a saját adatbázisát kapja. (Az `AddDbContextPool` újrahasznosítja a példányokat, ott ez nem működik.)

**A fejezet hátralévő része a harmadikat mutatja**, mert abban van a legtöbb csapda, és mert a legtöbb előfizetéses szolgáltatás így működik. Minden tábla érintett, ezért nem a Korongon, hanem egy külön kis alkalmazáson: a `HousesWeb` két házat szolgál ki, foglalkozásokkal, jelentkezésekkel és munkatársi belépéssel.

---

## 35.3 Melyik ház kérése ez?

**Cél:** a `korong.example.com` és a `bagoly.example.com` ugyanaz az alkalmazás, mégis két külön oldal.

**Működés:**

1. A `CurrentTenant` kérésenként egy példány (`AddScoped`), és csak annyit tud, melyik háznak dolgozunk. A lényege az, ami **hiányzik** belőle, az alapérték:

   ```csharp
   private Tenant Get()
   {
       return tenant ?? throw new InvalidOperationException("Nincs kiválasztott ház.");
   }
   ```

   Ha valahol kifelejted, hiba lesz belőle, nem egy üres lista, és főleg nem mindenki adata.
2. Middleware tölti ki, a gépnévből:

   ```csharp
   public async Task InvokeAsync(HttpContext context, CurrentTenant current,
       HousesDbContext database)
   {
       string host = context.Request.Host.Host;
       Tenant? tenant = await database.Tenants.AsNoTracking()
           .FirstOrDefaultAsync(t => t.Host == host, context.RequestAborted);
       if (tenant is null)
       {
           context.Response.StatusCode = StatusCodes.Status404NotFound;
           return;
       }
       current.Set(tenant);
       await next(context);
   }
   ```

   A `Program.cs`-ben a belépés **elé** kerül, mert már a felhasználót is a megfelelő házban kell keresni.
3. A saját gépeden nem kell domain. A böngészőben a `*.localhost` címek mind a gépedre mutatnak, és a .NET 10 fejlesztői tanúsítványa a `*.dev.localhost` nevekre is érvényes. A két ház: `https://korong.dev.localhost:7180` és `https://bagoly.dev.localhost:7180`. (Ha tanúsítványhibát kapsz, a gépeden még a régi van: `dotnet dev-certs https --clean`, majd `--trust`.)

**Képernyőkép:** egy futó alkalmazás, két cím.

<!-- kép: web_houses -->
<p class="figure"><img class="shot" src="img/web_houses.png" alt="Ugyanaz az alkalmazás két címen: a Korong Kézművesház és a Bagoly Alkotóház foglalkozásai" width="560"></p>

---

## 35.4 Idegen sor soha

**Cél:** egy kifelejtett `Where` ne lehessen adatszivárgás. Három védvonal, és mindegyik azt fogja meg, amit az előző átengedett.

**Működés:**

1. **Olvasáskor: globális szűrő.** Ami egy házé, az megvalósítja az `ITenantOwned` interfészt (egyetlen `TenantId`), és szűrőt kap:

   ```csharp
   // Minden kérésnél a saját házát írja be, bár ez a metódus csak egyszer fut le.
   modelBuilder.Entity<Workshop>()
       .HasQueryFilter(TenantFilter, w => w.TenantId == tenant.Id);
   modelBuilder.Entity<Booking>()
       .HasQueryFilter(TenantFilter, b => b.TenantId == tenant.Id);
   ```

   A controllerben semmi nem változik. A `FindAsync(id)` egy másik ház foglalkozására `null`, az oldal `404`.
2. **Íráskor: interceptor.** Az új sorra ráírja a házat, az idegent nem engedi menteni:

   ```csharp
   if (entry.State == EntityState.Added && entry.Entity.TenantId == 0)
   {
       entry.Entity.TenantId = tenant.Id;
   }
   else if (entry.State != EntityState.Unchanged && entry.Entity.TenantId != tenant.Id)
   {
       throw new InvalidOperationException(
           $"Másik ház sora: {entry.Metadata.ClrType.Name}.");
   }
   ```

3. **Az adatbázisban: összetett kulcs.** A jelentkezés nem mutathat másik ház foglalkozására, akárhogy került oda:

   ```csharp
   modelBuilder.Entity<Booking>()
       .HasOne(b => b.Workshop)
       .WithMany(w => w.Bookings)
       .HasForeignKey(b => new { b.TenantId, b.WorkshopId })
       .HasPrincipalKey(w => new { w.TenantId, w.Id });
   ```

4. Ami eddig egyedi volt, az mostantól **házon belül** egyedi. A `FAZEKAS-1` jelölés mindkét háznál lehet:

   ```csharp
   modelBuilder.Entity<Workshop>().HasIndex(w => new { w.TenantId, w.Code }).IsUnique();
   ```

5. Egy új táblánál a szűrőt ki lehet felejteni, ezért teszt őrzi, hogy mindenkinek van:

   ```csharp
   Assert.All(context.Model.GetEntityTypes().Where(t => t.ClrType != typeof(Tenant)), type =>
   {
       Assert.True(typeof(ITenantOwned).IsAssignableFrom(type.ClrType), type.Name);
       Assert.True(type.FindDeclaredQueryFilter(HousesDbContext.TenantFilter) is not null,
           type.Name);
   });
   ```

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| A két cím egymás után | mindkettő a saját foglalkozását mutatja |
| A Bagoly foglalkozásának száma a Korong címén (`/workshops/details/2`) | `404` |
| Jelentkezés az egyiknél, belépés (`anna@example.com`) mindkettőnél | a jelentkezés csak az egyiknél látszik |
| A `HousesWeb.Tests` tesztjei | 10 zöld teszt |

> **Figyeld meg: a változó, amely mindenkit egy házba költöztet.** Rövidebbnek tűnik a szűrő elé kiírni: `int tenantId = tenant.Id;`, és a lambdában ezt használni. Az `OnModelCreating` viszont **egyszer** fut le az alkalmazás életében, a változó értéke pedig konstansként ég bele a modellbe. Az első látogató háza lesz mindenkié. A `tenant.Id` alakból ezzel szemben paraméter lesz (`WHERE [w].[TenantId] = @ef_filter__Id`), amelyet az EF minden lekérdezésnél újra kiolvas. Nálunk ez a hiba nem jut el a látogatóig: az első használatkor még nincs kiválasztott ház, és a `CurrentTenant` hibát dob.

> **Figyeld meg: ahol a szűrő nem segít.** A LINQ-ra, az `ExecuteUpdateAsync`-re és a `FromSql`-re is érvényes. A `Database.SqlQuery` és az `ExecuteSql` viszont azt futtatja, amit leírtál: a próbán a `SELECT Id FROM Workshops` mindkét ház sorait visszaadta. A név nélküli `IgnoreQueryFilters()` pedig a törölt sorok szűrőjével együtt **ezt is** kikapcsolja. Ezért kell a szűrőnek név (17.3), és ezért érdemes a kódban rákeresni erre a három névre minden kiadás előtt.

---

## 35.5 Ami nem lekérdezés

Az adatbázis most már biztonságos. Az adat viszont máshol is van, és ott nincs szűrő.

**Működés:**

1. **Gyorsítótár.** Közös minden kérésnek, tehát minden háznak:

   ```csharp
   private static string CacheKey(int tenantId)
   {
       return $"workshops:{tenantId}";
   }
   ```

   Ha a kulcs csak `workshops`, az első kérdező listáját kapja mindenki, öt percig. Az adatbázist ilyenkor meg sem kérdezi, a szűrő le sem fut.
2. **Belépési süti.** A böngésző a Korong sütijét nem küldi el a Bagolynak. Egy ember viszont megteheti, kézzel. A süti érvényes, mert ugyanaz az alkalmazás írta alá, ugyanazzal a kulccsal, és az „anna” ott is munkatárs. Ezért a ház azonosítója is belekerül (`TenantClaims.Create`), és minden kérésnél összevetjük:

   ```csharp
   string? owner = context.Principal?.FindFirstValue(TenantId);
   if (owner != tenant.Id.ToString(CultureInfo.InvariantCulture))
   {
       context.RejectPrincipal();
   }
   ```

3. **Háttérmunka.** Nincs kérés, nincs gépnév, nincs ház. A `TenantRunner` házanként külön hatókörben futtatja a munkát, és ha az egyiknél hiba van, a többi attól még sorra kerül:

   ```csharp
   await using AsyncServiceScope scope = scopes.CreateAsyncScope();
   scope.ServiceProvider.GetRequiredService<CurrentTenant>().Set(tenant);
   try
   {
       await work(scope.ServiceProvider);
   }
   catch (Exception exception)
   {
       // Az egyik ház hibája miatt a többi ne maradjon ki.
       logger.LogError(exception, "Sikertelen kör: {Tenant}", tenant.Name);
   }
   ```

**És ami nálunk nincs, de egy valódi alkalmazásban lesz:**

| Hol? | Mi legyen másképp? |
|---|---|
| Feltöltött fájlok (18.2) | házanként külön mappa, a letöltő action is ellenőriz |
| SignalR (22. fejezet) | a csoport nevében is ott a ház: `workshop-3` helyett `2:workshop-3` |
| Napló (24. fejezet) | minden sorban a ház azonosítója, különben nem tudod, kinél van a baj |
| Levél (20.5) | a link gépneve a házé, nem egyetlen `BaseUrl` |
| Sebességkorlát (19.2) | házanként is, hogy egy nagy ne lassítsa le a többit |

> **Jó tudni: „bérlőváltó” a támogatásnak.** Előbb-utóbb a saját munkatársatoknak bele kell néznie egy ügyfél adataiba. Ne a szűrő kikapcsolásával oldjátok meg. Legyen külön szerepkör, a belépés egy **kiválasztott** házba szóljon, és minden ilyen megtekintésről maradjon naplóbejegyzés (17.4). Az ügyfél ezt meg fogja kérdezni, a GDPR pedig el is várja.

> **Jó tudni:** az SQL Server is tud sorszintű szűrést (*row-level security*). Negyedik védvonalnak jó, mert a kézzel írt SQL-re is hat, cserébe minden kapcsolatnyitáskor be kell állítani, ki kérdez.

## Mi a hiba?

**A)** Mindkét ház munkatársa örül, a havi bevételük váratlanul megnőtt.

```csharp
decimal income = await context.Database
    .SqlQuery<decimal>($"SELECT SUM(Price) AS Value FROM Orders")
    .SingleAsync();
```

**B)** A törölt foglalkozások listájába másik ház sorai is bekerültek.

```csharp
await context.Workshops.IgnoreQueryFilters()
    .Where(w => w.DeletedAt != null)
    .ToListAsync();
```

**C)** A házat a látogató is megváltoztathatja. Hogyan?

```csharp
int tenantId = int.Parse(Request.Query["tenant"]!);
current.Set(await database.Tenants.SingleAsync(t => t.Id == tenantId));
```

**D)** Mi történik június 30-án, és mi szeptemberben, amikor valaki rákeres?

```csharp
@if (DateTime.Now < new DateTime(2027, 6, 30))
{
    <vc:waitlist workshop-id="Model.Workshop.Id" />
}
```

**E)** Az új pénztárnál a fizetés gombja régi, az összesítő új. A kapcsoló ötven százalékon áll.

```csharp
bool isNew = Random.Shared.Next(2) == 0;
```

## Gyakorló feladatok

1. **Kapcsoló kivezetése.** A várólista bevált. Töröld a kapcsolót úgy, hogy a funkció maradjon. Hány fájlhoz nyúltál? Írj egy tesztet, amely elbukik, ha egy `FeatureFlags`-beli név megjegyzésében a dátum elmúlt, vagy találj ennél jobb emlékeztetőt.
2. **Kimutatás a próbáról.** Naplózd, hányan látták a várólista gombját, és hányan nyomták meg. Miből döntenéd el, hogy bevált?
3. **Csomagok.** A Bagoly az olcsó csomagra fizetett elő, ott nincs jelentkezéslista. Írj saját szűrőt (`IFeatureFilter`), amely a ház csomagja alapján dönt. Miért kell hozzá az `AddScopedFeatureManagement`?
4. **Saját szín.** Mindkét ház adhasson meg egy színt és egy logót. Hová teszed, hogyan jut el a layoutig, és mit tesz ezzel a 19.5 CSP-je?
5. **Külön adatbázis.** Alakítsd át a `HousesWeb`-et a 35.2 középső oszlopa szerint. Hol lesz a házak listája, és hogyan futtatod le a migrációt mindegyiken? Mi történjen, ha a hetediknél elakad?
6. **Kiköltözés.** A Bagoly elmegy, és kéri az adatait. Írj egy parancsot, amely a ház összes sorát JSON-fájlba menti, majd törli. Miért jó, hogy minden táblában ott a `TenantId`?

> **Interjún.** „Hogyan biztosítod, hogy az egyik ügyfél ne lássa a másikét?” Aki azt mondja, hogy *minden lekérdezésbe beírjuk a feltételt*, az azt mondta, hogy egyszer majd kimarad. A jó válasz több védvonalból áll, van benne **teszt**, amely az új táblát is észreveszi, és szóba kerül a gyorsítótár és a háttérmunka is. Ha azt is el tudod mondani, mikor választanál inkább külön adatbázist, az már senior válasz.

---

# 36 – Régi rendszer átvétele

| | |
|---|---|
| **Témakör** | ismeretlen kód olvasása; ASP.NET MVC 5; továbbítás egy új alkalmazás mögé (*strangler fig*); régi és új összevetése; rögzítő (karakterizáló) tesztek; biztonságos beavatkozás a régi kódba; átírás vagy fokozatos csere |
| **Előfeltétel** | 11., 17., 19. és 34. fejezet |
| **Emlékeztető** | régi és mai nevek: I. rész, A függelék; SQL-injekció: 17.5; CSP: 19.5; szelet: 34.3 |
| **Becsült idő** | 1,5 hét (kb. 7 óra) |
| **Mintakód** | [`samples/CH36`](samples/CH36): a fejezet végi állapot; innen indulsz: [`CH35`](samples/CH35) |

Az első munkahelyeden jó eséllyel nem üres projekttel kezdesz. Kapsz egy tízéves alkalmazást, amelynek a szerzője már nem dolgozik ott, leírás nincs, teszt nincs, és minden nap pénzt keres. Ebben a fejezetben a Korong előkeresi a 2013-as utalványkezelőjét, és mi átvesszük: előbb megértjük, aztán elé állunk, végül oldalanként kiváltjuk. Közben egy percre sem áll le.

**Olvasnivaló a fejezethez:** [Migrate from ASP.NET Framework to ASP.NET Core](https://learn.microsoft.com/aspnet/core/migration/fx-to-core/?view=aspnetcore-10.0) (Microsoft Learn, angolul). Könyv: Michael Feathers, *Working Effectively with Legacy Code*.

> **Elmélet: mitől „régi” egy kód?**
>
> Nem a korától. Feathers meghatározása szerint az a *legacy* kód, amelyhez **nincs teszt**: nem tudod megmondani, hogy a változtatásod után is ugyanazt csinálja-e. Egy tavaly írt projekt is lehet az.
>
> A tisztelet viszont jár neki. A csúnya sorok egy része tíz év tapasztalata: egy panaszos ügyfél, egy jogszabály, egy karácsonyi roham. Aki „ez hülyeség” felkiáltással törli, az egyenként fogja újra felfedezni őket, éles rendszeren.

---

## 36.1 Az első nap: olvasás

**Cél:** fut nálad a régi oldal, és tudod, miből áll.

**Működés:** ez a rész csak Windowson megy, mert a régi ASP.NET az IIS-hez kötődik.

1. A Visual Studio Installerben az *ASP.NET and web development* csomagnál jelöld be a *.NET Framework project and item templates* elemet.
2. Új projekt: *ASP.NET Web Application (.NET Framework)*, C#, neve `UtalvanyWeb`, *.NET Framework 4.8*, sablon: *MVC*.
3. A jegyzet mellett, a [`data/legacy-vouchers`](data/legacy-vouchers) mappában megvan a régi kód. Az [`UtalvanyController.cs`](data/legacy-vouchers/UtalvanyController.cs) a `Controllers`, a három `.cshtml` a `Views/Utalvany` mappába kerül. A *Solution Explorer*be húzd őket: a régi projektfájl egyenként sorolja fel a fájlokat, és amit csak az Intézőben másolsz be, az nem fordul le. Az [`utalvany.sql`](data/legacy-vouchers/utalvany.sql) létrehozza a `KorongRegi` adatbázist 240 kitalált utalvánnyal.
4. A `Web.config` `<configuration>` eleme alá:

   ```xml
   <connectionStrings>
     <add name="Regi" providerName="System.Data.SqlClient"
          connectionString="Server=(localdb)\MSSQLLocalDB;Database=KorongRegi;Trusted_Connection=True" />
   </connectionStrings>
   ```

5. Indítás, `/Utalvany/Ellenorzes?kod=U00074`.

**Honnan olvasd?** Ne az első fájltól az utolsóig. Kívülről befelé:

| Mit nézz? | Mit tudsz meg belőle? |
|---|---|
| `Web.config` | adatbázisok, levelező, külső címek, ki léphet be |
| `Global.asax`, `App_Start` | útvonalak, globális szűrők |
| `packages.config` | mire épül, és mennyire elavult |
| a táblák, soraik száma, az utolsó módosítás dátuma | melyik funkciót használják még |
| a webszerver naplója, egy hónapra | melyik **oldalt** hívják, és melyiket soha |
| ütemezett feladatok, SQL Agent | ami a kódból nem látszik, mégis éjszakánként fut |
| `git log -S "730"` | mikor és milyen üzenettel került be egy furcsa szám |

Az eredmény egy fél oldalas leltár: oldalak, táblák, külső kapcsolatok, és mindegyik mellett, hogy **kell-e még**. Egy ilyen rendszer harmadát gyakran senki nem használja. Azt a legkönnyebb átvinni.

**Az ellenőrző oldal** lényege, változtatás nélkül:

```text
// 2014.03.02. KJ: sokan O betűt írnak nulla helyett
kod = kod.Trim().ToUpper().Replace("O", "0");
…
SqlCommand cmd = new SqlCommand("SELECT * FROM Utalvany WHERE Kod = '" + kod + "'", c);
…
DateTime lejar = kiallitva.AddYears(1);
if (tipus == "C")
    lejar = kiallitva.AddDays(730);
if (tipus == "K")
    lejar = new DateTime(kiallitva.Year + 2, 1, 31);

if (maradek < 500)
    maradek = 0;
if (DateTime.Now > lejar)
{
    // türelmi idő
    if (DateTime.Now < lejar.AddDays(30))
        maradek = maradek - maradek / 10;
    else
        maradek = 0;
}
```

Egyetlen action, benne az adatbázis, a szabály és a megjelenítés előkészítése. Nincs `using`, a kapcsolatot kézzel zárja, és kivételnél nyitva marad. Mielőtt bármit „kijavítanál”: hány szabályt számoltál össze?

---

## 36.2 Ami nem várhat

Írd be a kód mezőbe:

```text
x'; UPDATE Utalvany SET Felhasznalt = 0 --
```

Az oldal annyit mond, hogy „Nincs ilyen utalvány”. Az adatbázisban viszont **mind a 240 utalványról eltűnt a költés**. (Az `utalvany.sql` újbóli futtatása visszaállítja.)

> **Figyeld meg: a véletlen nem védelem.** A közismert `' OR 1=1 --` itt nem működik: a program minden O betűt nullára cserél, és a `0R` hibás SQL. Aki ezzel az eggyel próbálkozik, azt hiszi, az oldal védett. A fenti utasításban egyetlen O betű sincs.

Ezt **ma** kell javítani, a régi kódban, két sorral, és nem az átállás végén:

```text
SqlCommand cmd = new SqlCommand("SELECT * FROM Utalvany WHERE Kod = @kod", c);
cmd.Parameters.AddWithValue("@kod", kod);
```

A sorrend átvételkor mindig ez: előbb a nyitott biztonsági hibák, a mentés (visszaállítva is, 24.5) és a hozzáférések, aztán a szépség.

---

## 36.3 Elé állunk

**Cél:** a látogató már az új alkalmazáshoz érkezik, de amit még nem vettünk át, azt a régi szolgálja ki. Egyetlen cím, két rendszer.

> **Új elem: strangler fig**
>
> A fojtófüge egy álló fa köré nő, és mire a fa elkorhad, a füge megáll magában. Szoftverben: az új rendszer a régi **elé** kerül, és eleinte mindent továbbít. Aztán egyenként átvesz egy-egy oldalt. Minden lépés kiadható, minden lépés visszavonható, és a munka bármikor abbahagyható úgy, hogy nem veszett kárba.

**Működés:** NuGet a `WorkshopWeb`-be: `Yarp.ReverseProxy`, a Microsoft továbbítója.

1. Új szelet: `Features/Vouchers`, benne `VouchersSetup.cs`:

   ```csharp
   // Fájlnevek: betű, szám, pont, kötőjel, perjel. Kódolt perjel nem.
   private const string Files = @"{**rest:regex(^[\w./-]+$)}";

   public static void AddVouchers(this WebApplicationBuilder builder)
   {
       builder.Services.AddHttpForwarder();
       builder.Services.AddDbContext<LegacyContext>(options => options.UseSqlServer(
           builder.Configuration.GetConnectionString("Legacy")));
   }

   public static void MapLegacyVouchers(this WebApplication app)
   {
       if (app.Configuration["Legacy:Url"] is not string legacyUrl)
       {
           return;
       }
       // Amit a régiből bárki elérhet: a kezdőlapja, a stíluslapjai és a szkriptjei.
       string[] publicPages =
           ["/utalvany", $"/content/{Files}", $"/bundles/{Files}", $"/scripts/{Files}"];
       foreach (string page in publicPages)
       {
           app.MapForwarder(page, legacyUrl, AdaptLegacyPages);
       }
       // Minden más, amit még nem vettünk át, csak munkatársnak.
       app.MapForwarder("/utalvany/{**rest}", legacyUrl, AdaptLegacyPages)
           .RequireAuthorization(policy => policy.RequireRole(RoleNames.Staff));
   }
   ```

2. A `Program.cs`-ben `builder.AddVouchers();`, a végén pedig `app.MapLegacyVouchers();`. A két beállítás User Secretsbe kerül: `Legacy:Url` (a régi oldal címe, például `http://localhost:51234`) és `ConnectionStrings:Legacy`. Az `AddDbContext` már a következő lépésé. Amíg az ellenőrzést nem vetted át, az `"/utalvany/ellenorzes"` is a nyilvános listába való.

3. Mielőtt a kérés továbbmegy, és mielőtt a válasz visszaér, igazítunk rajta:

   ```csharp
   private static void AdaptLegacyPages(TransformBuilderContext context)
   {
       // A belépési sütink nem tartozik a régi szerverre.
       context.AddRequestHeaderRemove("Cookie");
       // A régi oldalak tele vannak onclick-kel és style-lal:
       // rájuk lazább szabály vonatkozik (19.5).
       context.AddResponseHeader("Content-Security-Policy",
           "default-src 'self'; script-src 'self' 'unsafe-inline'; "
           + "style-src 'self' 'unsafe-inline'; frame-ancestors 'none'; "
           + "base-uri 'self'; form-action 'self'", append: false);
   }
   ```

   A továbbító alapból **minden** fejlécet átad, a belépési sütit is. Aki a régi, karbantartatlan szervert feltöri, az új oldal munkatársainak belépéseit is begyűjthetné. (Ha a régi oldalnak saját sütije van, csak a sajátjaidat vedd ki.)

**Ellenőrizd:**

| Cím az **új** oldalon | Mit kapsz? |
|---|---|
| `/Utalvany` | a régi oldal, a mi címünkön |
| `/Utalvany/Lista`, belépés nélkül | a **mi** belépőoldalunk |
| `/Utalvany/Lista/5`, belépés nélkül | szintén a belépőoldal |
| `/Utalvany/Lista`, munkatársként | a régi lista |
| `/Utalvany`, a régi oldal leállítva | a mi hibaoldalunk, az állapotkód `502` |

A régi lista tíz éve bárkinek megnyílt, aki tudta a címét. A kódjához nem nyúltunk, mégis védett. Feltéve, hogy a régi szerver **csak az újtól** fogad kérést: a tűzfalon ezt is be kell állítani.

> **Figyeld meg: a kapu annyit ér, amennyire ismered, mi van mögötte.** Az első változatunk fordítva készült: a `/utalvany/lista` címet zártuk be, és minden mást átengedtünk. A lista be is kérte a belépést. A `/Utalvany/Lista/5` viszont belépés nélkül kiadta mind a 240 utalványt, mert a régi útvonal vége `{id}`, és így egy oldalnak **sok címe** van. Ezért van alapból minden zárva, és ezért azt soroljuk fel, ami **nyilvános**. Ha onnan kimarad valami, az kényelmetlen, és egy óra múlva szólnak. Ha a tiltásból marad ki, azt senki nem jelzi.
>
> A nyilvános mappáknál ezért az is meg van szabva, milyen karakterekből állhat a cím. A `/content/..%5CUtalvany/Lista` nálunk egy fájl neve volna. A `%5C` viszont fordított perjel, és egy másik szerver ezt perjelnek olvashatja, vagyis ott ez már a lista. Két rendszer **másképp értheti ugyanazt a címet**.

> **Figyeld meg: a Nyomtatás gomb elhallgatott.** A lazább CSP nélkül a régi lista gombja nem csinál semmit. A konzolon ott az ok: a 19.5 szabálya a továbbított oldalra is rákerült, és az tiltja az `onclick`-et. A csere csak a régi oldalakra vonatkozik, és csak azt engedi, ami nekik kell: a keretbe ágyazás (`frame-ancestors`) náluk is tilos marad.

> **Jó tudni:** a továbbítás ára egy gépen belül két-három ezredmásodperc volt kérésenként. A régi oldal `/` címre mutató hivatkozásai viszont mostantól a **mi** főoldalunkra visznek. Átállás előtt keress rá a régi nézetekben a `/` jellel kezdődő címekre.

---

## 36.4 Az első oldal

**Cél:** az ellenőrzés az új alkalmazásból jöjjön, és **ugyanazt** mondja, mint a régi.

A legkisebb, sokat használt, csak olvasó oldallal kezdj. A pénz beváltása maradjon a végére.

**Működés:**

1. A régi tábla a mi neveinkkel. A `Kod`, az `Osszeg` és a többi régi név ezen az egy fájlon kívül sehol nem fordul elő:

   ```csharp
   // A régi tábla, a mi neveinkkel. A régi nevek ebben a fájlban maradnak.
   [Table("Utalvany")]
   public class Voucher
   {
       public int Id { get; set; }

       [Column("Kod"), MaxLength(20), Unicode(false)]
       public string Code { get; set; } = "";

       [Column("Tipus", TypeName = "char(1)")]
       public string Kind { get; set; } = "";
   ```

   ```csharp
   // Külön adatbázis, külön context. Migráció nincs hozzá: a táblák a régi rendszeréi.
   public class LegacyContext(DbContextOptions<LegacyContext> options) : DbContext(options)
   {
       public DbSet<Voucher> Vouchers { get; set; }
   }
   ```

   Sok táblánál a `Scaffold-DbContext` írja meg a kiindulást.

   Mostantól **két** context van a projektben, és az EF-parancsok megállnak: *More than one DbContext was found*. Meg kell mondanod, melyikre gondolsz: `Add-Migration Nev -Context ApplicationDbContext`. Ugyanezért kell a 23. fejezet `Dockerfile`-jába is, különben a következő kiadás image-e nem épül fel:

   ```text
   RUN /tools/dotnet-ef migrations bundle --project WorkshopWeb --context ApplicationDbContext \
   ```

2. A szabályok külön, adatbázis nélküli osztályba kerülnek. Elsőre azt írjuk bele, amit a **megrendelő** mond: „az utalvány egy évig jó, és ami rajta maradt, az elkölthető”.

   ```text
   DateTime expiresAt = voucher.IssuedAt.AddYears(1);
   int balance = now > expiresAt ? 0 : voucher.Amount - voucher.Spent;
   ```

3. A controller a **régi címen**, mert a kinyomtatott utalványokon az a QR-kód áll:

   ```csharp
   public class VouchersController(LegacyContext context, TimeProvider time) : Controller
   {
       // A régi címen, mert a kinyomtatott utalványokon ez a QR-kód.
       [HttpGet("/utalvany/ellenorzes")]
       public async Task<IActionResult> Check([FromQuery(Name = "kod")] string? code)
       {
           VoucherViewModel model = new() { Code = code };
           if (string.IsNullOrWhiteSpace(code))
           {
               model.Message = "Add meg a kódot!";
               return Show(model);
           }

           string normalized = VoucherRules.NormalizeCode(code);
           Voucher? voucher = await context.Vouchers.AsNoTracking()
               .FirstOrDefaultAsync(v => v.Code == normalized);
           if (voucher is null)
           {
               model.Message = "Nincs ilyen utalvány.";
               return Show(model);
           }

           model.State = VoucherRules.Check(voucher, time.GetLocalNow().DateTime);
           model.Message = model.State.Balance == 0
               ? "Már nem használható fel."
               : "Felhasználható.";
           return Show(model);
       }
   ```

   A `Show` a `View("~/Features/Vouchers/Check.cshtml", model)` hívás. A `VoucherViewModel` három tulajdonsága a `Code`, a `Message` és a `State` (`VoucherState?`, két mezője a `Balance` és az `ExpiresAt`). A `NormalizeCode` egyelőre csak `Trim` és `ToUpperInvariant`.

   A nézete (`Check.cshtml`) az első teljes oldal a `Features` mappában, ezért oda is kell egy `_ViewStart.cshtml`, a `_ViewImports.cshtml`-be pedig egy `@using WorkshopWeb.Features.Vouchers`. A lényeg benne a három azonosító, ezeket olvassa majd az összevetés:

   ```cshtml
   <p id="message">@Model.Message</p>
   @if (Model.State is VoucherState state)
   {
       <dl class="row">
           <dt class="col-sm-3">Felhasználható</dt>
           <dd class="col-sm-9" id="balance">@state.Balance.ToString("N0") Ft</dd>
           <dt class="col-sm-3">Lejárat</dt>
           <dd class="col-sm-9" id="expires">@state.ExpiresAt.ToString("yyyy. MM. dd.")</dd>
       </dl>
   }
   ```

   Az átvételhez ennyi elég. A `VouchersSetup` nyilvános listájából vedd ki a `"/utalvany/ellenorzes"` elemet: a pontosabb útvonal erősebb, mint a `{**rest}`, ezért a kérés mostantól ide jön. Ha baj van, két sor visszaadja a régit.

4. És most a lényeg: `tools/compare.cs`. A .NET 10 egyetlen fájlt is lefuttat, projekt nélkül. Ugyanazt kéri a régitől és az újtól, és kiírja, ahol a válasz eltér:

   ```csharp
   foreach (string code in codes)
   {
       string path = $"/Utalvany/Ellenorzes?kod={Uri.EscapeDataString(code)}";
       string oldPage = await client.GetStringAsync(args[0] + path);
       string newPage = await client.GetStringAsync(args[1] + path);
       if (Read(oldPage, "uzenet") == "" || Read(newPage, "message") == "")
       {
           throw new InvalidOperationException(
               $"„{code}”: az egyik oldalon nincs üzenet. Jó a két cím sorrendje?");
       }
       string oldText = string.Join(" | ", fields.Select(f => Read(oldPage, f.Old)));
       string newText = string.Join(" | ", fields.Select(f => Read(newPage, f.New)));
       if (oldText != newText)
       {
           different++;
           Console.WriteLine($"„{code}”: régi: {oldText}, új: {newText}");
       }
   }
   ```

   ```text
   dotnet run tools/compare.cs http://localhost:51234 https://localhost:7170
   ```

   A fájl elején áll a 240 kód, az öt rossz, és a párok, hogy melyik régi `id`-nek melyik új felel meg. A `Read` egy reguláris kifejezéssel kiveszi az adott `id`-jű elem szövegét, és eldobja a számok szóközeit meg a dátum végi pontot, mert ezek nem számítanak eltérésnek. A kivétel azért kell, mert két **üres** szöveg egyenlő: nélküle felcserélt címekkel is „0 eltérő” volt az eredmény (34.1: a csendben semmit nem ellenőrző ellenőrzés).

   Az első kör eleje:

   ```text
   „U00074”: régi: Felhasználható | 7360Ft | 2028.12.16, új: Felhasználható | 7360Ft | 2027.12.17
   „U00111”: régi: Felhasználható | 12500Ft | 2028.01.31, új: Felhasználható | 12500Ft | 2027.12.13
   ```

5. Innen mindig ugyanaz a mozdulat: vedd az **első** eltérő sort, keresd meg a régi kódban, melyik `if` okozza, írd be egyetlen szabályként a `VoucherRules`-ba, és futtasd újra. Próbáld végig magad, mielőtt továbbolvasol: hány kör kell a nulláig?

**Mérve.** Mind a 240 kód, és öt szándékosan rosszul írt. (A dátumok a mai naphoz igazodnak, ezért nálad egy-kettővel más lehet.)

| Kör | Eltérés | Mi derült ki? |
|---|---|---|
| 1. a megrendelő szabálya | **128** a 245-ből | a céges két évig, a karácsonyi a második január végéig jó |
| 2. a típusok | 11 | 500 Ft alatti maradék elvész; két utalványon **többet** költöttek, mint amennyit ért |
| 3. a kis maradék | 6 | lejárat után harminc napig még elfogadjuk, tíz százalék levonással |
| 4. a türelmi idő | 1 | az O betű nullának számít |
| 5. a javított kód | **0** | – |

Öt szabály, amelyről a megrendelő nem tudott, vagy elfelejtette. A régi rendszer nem csak kód: ez az **egyetlen pontos leírása** annak, hogyan működik a cég. A végeredmény (a `NormalizeCode` végére pedig egy `.Replace('O', '0')` került):

```csharp
public static VoucherState Check(Voucher voucher, DateTime now)
{
    DateTime expiresAt = GetExpiry(voucher);
    int balance = voucher.Amount - voucher.Spent;
    if (balance < SmallestBalance || now >= expiresAt.AddDays(GraceDays))
    {
        balance = 0;
    }
    else if (now > expiresAt)
    {
        // Türelmi idő: még elfogadjuk, tíz százalék levonással.
        balance -= balance / 10;
    }
    return new VoucherState(balance, expiresAt);
}
```

```csharp
private static DateTime GetExpiry(Voucher voucher)
{
    return voucher.Kind switch
    {
        // Céges. Szökőévnél egy nappal kevesebb, mint két év: a régi így számolja.
        "C" => voucher.IssuedAt.AddDays(730),
        // Karácsonyi: a második év január végéig.
        "K" => new DateTime(voucher.IssuedAt.Year + 2, 1, 31),
        _ => voucher.IssuedAt.AddYears(1)
    };
}
```

<!-- kép: web_voucher_new -->
![Az új ellenőrző oldal a Korong fejlécével: a u00074 kódra 7 360 Ft felhasználható, a lejárat 2028. 12. 16.](img/web_voucher_new.png)

> **Figyeld meg: a nulla eltérés mit jelent.** Azt, hogy **ezen a 245 kérésen** egyezik. A mi adataink között egy utalvány sem **ma** jár le, ezért a lejárat napja nem került elő. Pedig a régi kód a `DateTime.Now > lejar` feltétellel a „2027.01.31-ig érvényes” utalványt 31-én reggel kilenckor már lejártnak veszi. Ezt az összevetés nem találta meg, csak az olvasás. A kettő együtt kell. Egy valódi eltérés is maradt: a `?kod=%20` címre a régi azt mondja, „Nincs ilyen utalvány.”, az új azt, „Add meg a kódot!”. A 245 kérés között nem volt csupa szóköz.

> **Jó tudni: élesben, árnyékban.** Nagyobb kockázatnál az új kód eleinte csak **mellette** fut: a látogató a régi választ kapja, az új eredménye pedig a naplóba kerül, ha eltér. Két hét valódi forgalom olyan eseteket is hoz, amelyekre senki nem gondolt. Csak olvasó oldalnál ez ártalmatlan, írásnál nem.

---

## 36.5 Hiba vagy szabály?

Most már tudod, mit csinál a régi. A következő kérdés nem a tiéd: **jól** csinálja-e?

| Amit találtunk | Hiba vagy szabály? | Ki döntött? |
|---|---|---|
| karácsonyi: a második január végéig | szabály, az akció ezt hirdette | megrendelő |
| türelmi idő, tíz százalék | szabály | megrendelő |
| 500 Ft alatt elvész | „ezt ki találta ki?”; marad, amíg a könyvelő nem felel | könyvelő |
| céges: 730 nap, szökőévnél egy nappal kevesebb | hiba, de senkinek nem fáj | marad |
| csupa szóköz a kód helyén: más az üzenet | az új a jobb, szándékos eltérés | mi, leírva |
| a lejárat napján már nem teljes értékű | hiba, javítjuk, **külön kiadásban** | megrendelő |

> **Elmélet: rögzítő teszt**
>
> A rendes teszt azt írja le, minek **kellene** történnie. A **rögzítő** (*characterization*) teszt azt, mi történik **most**, akkor is, ha furcsa. Nem ítél, csak szól, ha megváltozott. Így írod: hívd meg a kódot, nézd meg, mit ad, és azt írd be elvárt értéknek.

```csharp
// Ezt csinálta a régi rendszer 2026 decemberében. Nem biztos, hogy ez a helyes:
// ha egy sor változik, az döntés, nem hibajavítás.
public class VoucherRulesTests
```

```csharp
[Theory]
[InlineData("2026-03-10T00:00", 5555)]
// A lejárat napján, nyitás után: már levonással!
[InlineData("2026-03-10T09:00", 5000)]
[InlineData("2026-04-08T23:59", 5000)]
[InlineData("2026-04-09T00:00", 0)]
public void Check_AroundExpiry_GraceThenNothing(string now, int expected)
{
    VoucherState state = VoucherRules.Check(Create("N", "2025-03-10", 5555), At(now));

    Assert.Equal(expected, state.Balance);
}
```

> **Figyeld meg: egyszerre egy dolog.** Nagy a kísértés, hogy átvétel közben a lejárat napját is kijavítsd. Ha így teszel, az összevetés eltérést mutat, és nem tudod, melyik a szándékos. Előbb **ugyanaz**, aztán egy külön kiadásban a jobb: egy sor a kódban, egy sor a tesztben, egy mondat a megrendelőtől.

---

## 36.6 Ha a régi kódba kell írnod

A régi oldalak többsége még évekig élni fog, és közben új igények jönnek. Nem kell hozzá az egészet rendbe tenni.

| Fogás | Mit jelent? |
|---|---|
| **Hajtás** (*sprout*) | az új szabály új, tesztelt osztályba kerül, a régi action egyetlen sorral hívja |
| **Varrat** (*seam*) | egy hely, ahol a viselkedés a kód átírása nélkül cserélhető: egy paraméter, egy `virtual` metódus, egy interfész |
| **Burkolás** (*wrap*) | a régi metódus új nevet kap, a régi néven egy új hívja, előtte-utána a többlettel |
| **Cserkészszabály** | ahol jártál, hagyd kicsit rendesebben; ahol nem jártál, ahhoz ne nyúlj |

A mi actionünk legolcsóbb varrata: a számolás kiemelése egy `static` metódusba, amely az **időt is** paraméterként kapja. A Visual Studio *Extract Method* művelete ezt gépiesen, hibázás nélkül megcsinálja, és onnantól a régi kód is tesztelhető.

**Mit vihetsz át változtatás nélkül?**

| Rész | Átvihető? |
|---|---|
| Üzleti osztályok, `System.Web` nélkül | igen; ha mindkét oldal használja, *.NET Standard 2.0* könyvtárba |
| Entity Framework **6** | igen, a 6.3-as változattól a mai .NET-en is fut; az EF Core-ra váltás külön lépés |
| Razor nézetek | többnyire; `@Html.Action`, `@helper` és a csomagolt css, js kivételével (A függelék) |
| `HttpContext.Current`, `Session` | nem; átmenetre a Microsoft *System.Web Adapters* csomagja ad hasonlót, és a belépést is meg tudja osztani a két alkalmazás között |
| Web Forms (`.aspx`), WCF-szolgáltatás | nem, ezeket újra kell írni |

> **Jó tudni:** régebbi leírásokban a .NET Upgrade Assistant szerepel, ezt a Microsoft elavultnak jelölte. Átalakító eszközök vannak, és az unalmas részén (projektfájl, névterek, csomagok) sokat gyorsítanak. Az öt rejtett szabályról viszont egyik sem tudja megmondani, melyik hiba: a 36.4 összevetése és a 36.5 kérdései ugyanúgy a tieid.

> **Jó tudni: AI-eszközzel a régi kódban.** Olvasni jó társ: elmagyaráz egy háromszáz soros metódust, megtalálja, honnan hívják, és tesztadatot javasol. Átírni veszélyesebb. A magyarázata akkor is magabiztos, ha téved, és a furcsa sort szívesen „kijavítja”, pedig lehet, hogy az a szabály (36.5). A sorrend ezért ugyanaz, mint nélküle: előbb az összevető teszt, aztán a változtatás, végül a kódátnézés. Két kérdést tegyél fel, mielőtt elfogadod: el tudom-e mondani soronként, mit csinál, és melyik teszt lenne piros, ha rossz? A céges kódot csak olyan eszközbe másold, amelyet a cég engedélyez.

---

## 36.7 Írjuk át az egészet?

Minden fejlesztő ezt javasolná az első héten. A legtöbbször nem jó ötlet:

- A régi közben is változik. Mire az új utoléri, két év telt el, **két** rendszert tartottatok karban, és a megrendelő közben semmi újat nem kapott.
- Az utolsó tíz százalék (a ritka esetek, az öt szabály) a munka fele.
- Az átállás egyetlen nap, amelyet nem lehet kipróbálni, és nehéz visszavonni.

Fokozatosan az első átvett oldal két hét múlva él. Az egészben újraírás akkor jogos, ha a régi kicsi, ha a futtatókörnyezete már nem kap javítást, vagy ha maga a cég működése változik meg annyira, hogy a régi szabályok nem kellenek.

> **Figyeld meg: a régi nem „veszélyes”, csak megállt.** A .NET Framework 4.8.1 a Windows része, és azzal együtt kap biztonsági javítást. Az MVC 5 is működik tovább. Új képesség viszont nem kerül bele, és egyre nehezebb embert találni hozzá. „Lejárt” érvvel ne ijesztgesd a megrendelőt. A valódi érvek: mennyi ideig tart egy változtatás, mennyibe kerül a szervere, ki ért hozzá.

**A végén kapcsold is le.** Az átállások fele 95 százaléknál megáll, és onnantól örökre két rendszer van. Írd fel az elején, mi a kész: a `/utalvany/{**rest}` továbbításon egy hónapja nem jött kérés, a régi szerver kikapcsolva, a `Yarp` csomag törölve, az adatbázisa archiválva.

**A tesztekben:** a `VoucherRulesTests` a régi szabályokat rögzíti, adatbázis nélkül. A `LegacyForwarderTests` egy egymondatos hamis „régi rendszert” indít, és azt nézi, hogy a továbbítás működik, a sütink nem megy át, az átvett oldal a miénk, és minden más cím belépést kér.

## Mi a hiba?

**A)** Pull request, a címe „Utalvány ellenőrzésének átvétele”. Melyik sort kérnéd vissza, és miért?

```csharp
// Két év az két év, a 730 nap elírás lehetett.
"C" => voucher.IssuedAt.AddYears(2),
```

**B)** „Az összevetés zöld, mehet ki.” Mit kérdezel?

```csharp
string[] codes = ["U00037", "U00074", "U00111"];
```

**C)** Az új kód után piros lett egy teszt. A kolléga így oldotta meg. Mi történt valójában?

```text
-    [InlineData(499, 0)]
+    [InlineData(499, 499)]
```

**D)** A listához belépés kell, valaki mégis megnyitotta otthonról, belépés nélkül, a `http://regi.korong.example/Utalvany/Lista` címen. Hol a hiba?

```csharp
app.MapForwarder("/utalvany/{**rest}", "http://regi.korong.example")
    .RequireAuthorization(policy => policy.RequireRole(RoleNames.Staff));
```

**E)** Az `Update-Database` hibával megáll, mert a tábla már létezik. Mi maradt utána mégis a **régi** adatbázisban, és mi történne, ha a tábla még nem létezne?

```text
Add-Migration Init -Context LegacyContext
Update-Database -Context LegacyContext
```

## Gyakorló feladatok

1. **A második oldal.** Vedd át a listát is: lapozva, a mi elrendezésünkkel. Bővítsd vele a `compare.cs`-t. Mi az, amiben szándékosan eltér, és hogyan hagyod figyelmen kívül?
2. **Nyitva maradt.** Karbantartás módban (15.3) a továbbított oldalak tovább működnek. Miért? Zárd be azokat is, a `MaintenanceMiddleware` egy feltételével.
3. **Hajtás.** Új típus jön: „élményutalvány”, fél évig jó, türelmi idő nélkül. Képzeld azt, hogy a 36.4 még előttetek van. Tedd be a **régi** rendszerbe úgy, hogy az actionben csak egy sor változzon, és az új osztályodra legyen teszt. Miért volna ugyanez a munka hiábavaló a 36.4 **után**?
4. **Régészet.** Klónozz egy tízéves, nyílt forrású projektet, keress benne egy furcsa számot vagy feltételt, és a `git log -S`, a `git blame` és a hozzá tartozó hibajegy alapján derítsd ki, miért van ott.
5. **A döntés.** A megrendelő kéri, hogy a lejárat napja még teljes értékű legyen. Írd meg a változtatást, a tesztet, és hozzá egy ADR-t (34.6). Mit mond ezután a `compare.cs`, és hogyan különbözteted meg a szándékos eltérést?
6. **Leltár.** Vedd elő az egy évvel ezelőtti saját projektedet, mintha idegené volna, és írd meg róla a 36.1 fél oldalas leltárát. Hány kérdésre nem tudtad a választ?

> **Interjún.** „Van egy tizenkét éves MVC 5-ös rendszerünk, teszt nélkül. Mi az első heted?” Aki rögtön átírná .NET 10-re, az még nem csinált ilyet. A jó sorrend: elindítom, leltárt írok, megnézem a mentést és a biztonsági hibákat, rögzítő teszteket írok arra a részre, amelyhez hozzá kell nyúlni, és egy kis, látható darabbal kezdek. És egy mondat, amely sokat ér: „megkérdezném, melyik az a része, amelyiktől mindenki fél”.

---

# E. függelék – TypeScript C#-osoknak

A függelék azt foglalja össze, ami a 14. és a 22. fejezet szkriptjeihez kell. Nem teljes nyelvi leírás: aki C#-ban otthon van, annak a különbségek a fontosak.

## E.1 Mi ez, és mi történik vele?

A TypeScript a JavaScript, típusokkal kiegészítve. Minden érvényes JavaScript-program TypeScriptként is olvasható. A fordító (`tsc`) két dolgot csinál, egymástól függetlenül: **ellenőrzi** a típusokat, és **elhagyja** őket. A böngésző egyszerű JavaScriptet kap.

Ebből következik a legfontosabb különbség a C#-hoz képest: **futás közben nincsenek típusok.** Nincs `obj is Workshop`, a rossz alakú JSON pedig nem dob kivételt. A típus a fejlesztésnek szól, nem a programnak.

| | C# | TypeScript |
|---|---|---|
| Mikor derül ki a típushiba? | fordításkor és futáskor is | csak fordításkor |
| Mitől egyezik két típus? | a nevüktől és az öröklődéstől | az **alakjuktól**: ha megvannak a mezői, jó |
| Hány számtípus van? | `int`, `long`, `decimal`, `double` … | egy: `number` (olyan, mint a `double`) |
| Mi a „nincs érték”? | `null` | `null` és `undefined`, két külön dolog |

> **Figyeld meg:** a `decimal` nincs meg. Az árakat a szerveren `decimal`-ban számold, a kliens csak jelenítse meg. JavaScriptben és TypeScriptben `0.1 + 0.2` eredménye `0.30000000000000004`.

## E.2 Ugyanaz a két nyelven

| C# | TypeScript |
|---|---|
| `int count = 5;` | `let count = 5;` |
| `const int Max = 5;` | `const max = 5;` (bármilyen értékkel, futáskor is) |
| `string? name = null;` | `let name: string \| null = null;` |
| `List<int> numbers = [1, 2];` | `const numbers: number[] = [1, 2];` |
| `Dictionary<string, int>` | `Record<string, number>` |
| `Task<Workshop>` | `Promise<Workshop>` |
| `$"{title}, {price} Ft"` | `` `${title}, ${price} Ft` `` |
| `items.Where(x => x.Price > 0)` | `items.filter(x => x.price > 0)` |
| `items.Select(x => x.Title)` | `items.map(x => x.title)` |
| `items.FirstOrDefault(x => x.Id == 3)` | `items.find(x => x.id === 3)` |
| `items.Any(…)`, `items.All(…)` | `items.some(…)`, `items.every(…)` |
| `items.Count` | `items.length` |
| `foreach (Item item in items)` | `for (const item of items)` |
| `a ?? b`, `a?.B` | `a ?? b`, `a?.b` |
| `error is ApiError` | `error instanceof ApiError` (csak osztállyal) |

Három szokás, amelyen C#-osként könnyű elcsúszni:

- **Egyenlőség:** `===` és `!==`. A `==` előbb átalakít, így a `"" == 0` igaz.
- **Igaznak számító értékek:** az `if (price)` nem csak a `null`-t szűri ki, hanem a `0`-t is. Ha a hiányra vagy kíváncsi, azt írd: `if (price !== null)`.
- **`for … in`:** a kulcsokon megy végig, nem az elemeken. Neked szinte mindig a `for … of` kell.

## E.3 A típusok leírása

```ts
// Alak: melyik mező milyen típusú. A kérdőjel azt jelenti, hogy hiányozhat.
interface Workshop {
    id: number;
    title: string;
    startsAt: string;
    description?: string;
}

// Unió: a felsorolt értékek vagy típusok egyike.
type MessageType = "success" | "danger";
type Loaded = Workshop | null;

// Típusparaméter, mint C#-ban.
async function getJson<T>(url: string): Promise<T> {
    const response = await fetch(url);
    return await response.json() as T;
}
```

Az unió az egyik legtöbbet használt eszköz, C#-ban nincs pontos megfelelője. A `MessageType` nem szöveg, hanem két konkrét érték: a `showMessage("Kész.", "sucess")` elgépelve nem fordul le.

A fordító a feltételeket is érti. Ezt hívják **szűkítésnek** (*narrowing*):

```ts
function describe(workshop: Workshop | null): string {
    if (workshop === null) {
        return "Nincs ilyen foglalkozás.";
    }
    // Innentől a workshop típusa Workshop, nem kell ellenőrizni.
    return workshop.title;
}
```

A típust legtöbbször ki sem kell írni. A `const numbers = [1, 2]` után a fordító tudja, hogy `number[]`. Kiírni a függvények paramétereit és az interfészeket érdemes, a többit bízd rá.

Amit kerülj:

| Mit? | Miért? | Helyette |
|---|---|---|
| `any` | kikapcsolja az ellenőrzést mindenen, amihez hozzáér | `unknown`, és szűkítés |
| `value!` | „higgyétek el, nem `null`”, de ha mégis, futáskor derül ki | `if`, vagy a `find` segédfüggvény |
| `as Workshop` | állítás, nem átalakítás | csak a rendszer határán, a JSON beolvasásakor |

## E.4 Az oldal elemei

A `querySelector` típusa `Element | null`: nem biztos, hogy van ilyen elem, és azt sem tudja, milyen. A pontos típust te adod meg:

```ts
const search = document.querySelector<HTMLInputElement>("#search");
search.value = "";     // hiba: a search lehet null
```

A 14.2 `find` függvénye ezt a kettőt intézi el: megadott típust ad vissza, és ha az elem hiányzik, azonnal érthető hibát dob.

## E.5 Modulok

Minden fájl külön modul, a nevei kívülről nem látszanak, amíg az `export` ki nem teszi őket. A másik fájl `import`-tal kéri el:

```ts
import { ApiError, getJson } from "./api.js";
```

A kiterjesztés `.js`, pedig a forrás `api.ts`. Nem elírás: a sor változatlanul kerül a lefordított fájlba, és a böngésző már a `.js`-t fogja keresni. A nézetben `<script type="module" …>` tölti be. Az ilyen szkript magától megvárja a HTML végét, és nem szemeteli tele a globális neveket.

## E.6 A 7. fejezet szkriptje TypeScriptben

A `workshops.js` működik, nem kell átírni. Gyakorlásnak viszont jó, mert kicsi. Másold át `Scripts/workshops.ts` néven, és fordíts: tizenhat hibát kapsz, de csak hatfélét, és a legtöbbnek igaza van.

| A JavaScriptben | A fordító szerint | Megoldás |
|---|---|---|
| `function showMessage(text, …)`, `loadResults(query)` | a paraméter típusa ismeretlen (`any`) | `text: string`, `query: string` |
| `document.querySelector("#results")`, utána `results.innerHTML` | lehet `null` | az elem csak a listaoldalon van, ezért `if (results !== null)` |
| `document.querySelector("[name=…]").value` | az `Element` típusnak nincs `value` mezője | `querySelector<HTMLInputElement>(…)` |
| `let timer;` | a típusa nem derül ki | `let timer: number \| undefined;` |
| `event.target.closest(…)` | a `target` típusa `EventTarget`, annak nincs `closest` metódusa | `if (!(event.target instanceof Element)) { return; }` |
| `new URLSearchParams(new FormData(form))` | a `FormData` fájlt is tartalmazhat, az nem lehet szöveg | itt nincs fájl, ezért `as unknown as Record<string, string>` |

A hetediket a fordító **nem** jelzi: a `const titles = await response.json()` típusa `any`, vagyis ott semmit nem ellenőriz. Írd oda, hogy `as string[]`, előtte pedig: `if (!response.ok) { return; }`.

> **Jó tudni:** nagyobb projektben a TypeScriptet nem egyenként fordítják, hanem egy csomagoló (például a Vite) köti össze egyetlen fájlba, és npm-csomagokat is behúz. Ha a szkriptjeid külső csomagokra épülnek, vagy a frontend saját életet él, ez a következő lépés. Néhány saját modulhoz a NuGet-csomag elég.

---

# F. függelék – Interjúra készülve

Nem kérdésgyűjtemény bemagolni. Arra való, hogy végigmenj rajta hangosan, és ahol megakadsz, ott tudd, melyik fejezethez kell visszalapozni. A szintek szakmai becslések: minden cég máshol húzza meg a határt.

**Hogyan használd?** Takard le a jobb oldali oszlopot. Válaszolj fél percben, **saját példával**: „a projektünkben a jelentkezésnél…”. A kérdező a definíciót a keresőben is megtalálja, a te döntéseidet nem.

---

## F.1 Hogyan zajlik?

Cégenként más, de a legtöbb folyamat ezekből áll össze:

| Lépés | Mit néznek? | Hogyan készülj? |
|---|---|---|
| Önéletrajz, GitHub | van-e egy működő projekt, és érthető-e | F.6 |
| Rövid beszélgetés | tudsz-e magadról és a munkádról érthetően beszélni | két perc egy projektről: mi volt, mit csináltál **te**, mi volt nehéz |
| Szakmai kérdések | alapok, és hogy mit teszel, ha nem tudod | F.2–F.4 |
| Kódátnézés vagy élő kódolás | hogyan gondolkodsz, kérdezel-e | F.5 |
| Házi feladat | olvasható-e, van-e teszt és leírás | kérdezd meg, mennyi időt szánj rá |
| Csapat, vezető | lehet-e veled dolgozni | legyenek saját kérdéseid: F.7 |

> **Figyeld meg: a „nem tudom” jó válasz, ha van folytatása.** „Ezzel még nem dolgoztam. Úgy képzelem, hogy…, és így néznék utána.” Aki kitalál valamit, azt két kérdéssel arrébb elkapják, és onnantól a jó válaszait sem hiszik el.

---

## F.2 Junior

| Kérdés | A jó válasz lényege | Hol? |
|---|---|---|
| Mi történik, amikor beírok egy címet, és Entert nyomok? | névfeloldás, kapcsolat, kérés; middleware-lánc, útvonal, controller, nézet; HTML vissza, a böngésző letölti a css-t és a js-t | 1., 15.1 |
| Miért jó, hogy a modell, a nézet és a controller külön van? | külön okból változnak, külön tesztelhetők; a controller vékony, a szabály a szolgáltatásban van | 8.1 |
| `GET` vagy `POST`? | a `GET` nem változtat, ismételhető, könyvjelzőzhető; minden módosítás `POST` | 4.2, 6.1 |
| Miért irányítasz át mentés után? | hogy az F5 ne küldje el újra az űrlapot (POST–redirect–GET) | 4.2 |
| Miért nem az entitás megy az űrlapra? | overposting; más mezők kellenek; más a szabálya | 2.4, 4.1 |
| Elég a kliensoldali ellenőrzés? | nem, az csak kényelem; a szerveren mindig újra kell | 5.4 |
| Mi a függőséginjektálás, és miért jó? | az osztály kéri, amire szüksége van, nem maga készíti; cserélhető, tesztelhető | 8.1, 13.1 |
| *Transient*, *scoped*, *singleton*? | aki kér, mindig **újat** kap; egy HTTP-kérésen belül mindenki **ugyanazt**; az alkalmazás életében **egy** van. A `DbContext` scoped, singletonba nem kerülhet | 8.1, 20.3 |
| Mi az N+1? | egy lekérdezés a listára, majd soronként még egy; `Include` vagy `Select` | 12.1, 17.2 |
| `INNER JOIN` vagy `LEFT JOIN`? | az első csak a párosítható sorokat adja; a második a bal oldali tábla minden sorát, pár nélkül `NULL`-lal. „Kinek **nincs** jelentkezése?”: ehhez a második kell | – |
| `WHERE` vagy `HAVING`? | a `WHERE` a sorokat szűri a csoportosítás előtt, a `HAVING` a kész csoportokat | – |
| Mire való az idegen kulcs, és mire a normalizálás? | az idegen kulcs nem enged árva sort; a normalizálás után minden adat **egy** helyen van, így nem mondhat két hely mást | 3.4, 5.4 |
| `IEnumerable` vagy `IQueryable`? | az `IQueryable` még SQL lesz, az `IEnumerable` már memóriában szűr | 3.3, 6.1 |
| Mire jó az `async`? | várakozás közben a szál mást szolgál ki; egy kérés nem lesz tőle gyorsabb, a szerver többet bír | 3.3 |
| Hitelesítés és jogosultság? | ki vagy; mit szabad. `401` az elsőnél, `403` a másodiknál | 9., 19.1 |
| XSS, CSRF, SQL-injekció: melyik micsoda? | idegen szkript a te oldaladon; idegen oldal a te nevedben; idegen SQL a te lekérdezésedben. Védelem: kódolás és CSP; token; paraméter | 4.2, 19.5, 36.2 |
| Mit tesztelnél először? | azt a szabályt, amelyik pénzbe kerül, ha elromlik, és amelyik könnyen elromlik | 11. |
| `merge` vagy `rebase`? | a `merge` megőrzi az elágazást, a `rebase` átírja az előzményt; közös ágat nem írunk át | – |

**C#-ból** (alapok: [C# konzolos jegyzet](https://github.com/JuhaszZoltan/CSharpConsole2026)) szinte mindig előkerül: az OOP négy alapelve, a SOLID (egy-egy **saját** példával, ne a betűszót mondd fel), érték- és referenciatípus, `string` és `StringBuilder`, `==` és `Equals`, `record` és `class`, `abstract` és `interface`, `using`, kivételkezelés (mikor **ne** kapd el), LINQ késleltetett végrehajtása, `null` és a nullable típusok.

---

## F.3 Medior

| Kérdés | A jó válasz lényege | Hol? |
|---|---|---|
| Lassú egy oldal. Mit csinálsz? | mérek, mielőtt módosítok: nyom vagy napló, lekérdezés, végrehajtási terv; index vagy vetítés; újra mérek | 17., 24.3 |
| Mikor árt az index? | íráskor karban kell tartani; kis tábla vagy kevéssé szűrő oszlop esetén nem használja | 17.1 |
| Két ember egyszerre foglalja az utolsó helyet. | tranzakció önmagában kevés; sorzár, változatszám vagy egyedi index; és egy teszt, amely egyszerre indítja őket | 10.5, 8.4 |
| Kell repository az EF Core fölé? | érvek mindkét oldalon; a `DbSet` már az; mikor ad többet: gyakori lekérdezés egy helyen, teszt adatbázis nélkül | 13.5 |
| Hogyan küldesz levelet úgy, hogy biztosan elmenjen? | postaláda a tranzakcióban, háttérmunkás, újrapróbálás, azonosító a duplázás ellen | 20.2 |
| Mi az idempotencia, hol kellett? | ugyanaz a kérés többször is egyszeri hatású; fizetési értesítés, levél | 4.2, 21.5 |
| A külső szolgáltatás nem felel. | időkorlát, kevés újrapróbálás növekvő szünettel, tartalék válasz; írásnál óvatosan | 21.2 |
| Süti vagy token? | saját böngészős felülethez süti (`HttpOnly`, `SameSite`); másik kliensnek token | 9., G függelék |
| Hogyan véded, hogy valaki más adatát lekérje az azonosító átírásával? | a lekérdezésbe kerül a tulajdonos, vagy erőforrás-alapú jogosultság; `404`, nem `403` | 19.1 |
| Mit gyorsítótáraznál, és mit nem? | sokat olvasott, ritkán változó, közös adatot; soha személyeset közös kulcs alatt; és kell terv az érvénytelenítésre | 12.2, 21.4 |
| Hogyan adsz ki leállás nélkül? | visszafelé kompatibilis migráció, állapotjelzés, új verzió a régi mellé, visszaállási terv | 23.6 |
| Unit vagy integrációs teszt? | szabályra az előbbi, lekérdezésre, útvonalra és jogosultságra az utóbbi; az utánzott adatbázis nem fogja meg az SQL hibáit | 11., 13.4 |
| Egy rendelésnek sok tétele van, egy űrlapon. Hogyan? | indexelt mezőnevek, a tételek listája egyben érkezik; szerkesztésnél összevetés a régivel; a végösszeget a szerver számolja | 29.1 |
| Jóváhagyási folyamatot kell írnod. | állapotok és megengedett lépések **egy** helyen, külön a jogosultság; napló, és mi van, ha ketten egyszerre döntenek | 30.1 |
| Tízezer soros Excelt töltenek fel. | előnézet, soronkénti hibalista, mentés csak jóváhagyás után, egy tranzakcióban; mi legyen a már meglévőkkel | 30.3 |
| A látogatók formázott szöveget írhatnak. Hogyan lesz belőle biztonságos HTML? | a nyers szöveget tárolom; megjelenítéskor átalakítás, **utána** engedélylistás tisztítás; mögötte CSP; és teszt a `javascript:` linkre is | 32.4 |
| Mikor tárolsz olyan adatot, amelyet ki is lehetne számolni? | ha nagy listát kell szerinte rendezni, és megmértem, hogy számolva lassú; a forrásával egy tranzakcióban írom | 32. |
| Csevegést írsz. Mi van, ha a címzett épp nincs fent? | az üzenet az adatbázisban van, az élő kapcsolat csak szól róla; aki visszatér, az utolsó ismert azonosító után mindent lekér; az ismételt küldést egy kliensoldali azonosító szűri ki | 33.3 |
| Hogyan véded a nyilvános űrlapot a robotoktól? | csapdamező, legkevesebb idő, sebességkorlát; CAPTCHA csak ha ez kevés, és tudom az árát | 31.3 |
| Mit nézel egy code review-ban? | jó-e a feladatra, érthető-e, mi történik rossz adatnál, van-e teszt; a formázás a gépé | 16.4 |

---

## F.4 Senior

Itt már nincs egy jó válasz. A kérdező azt figyeli, **kérdezel-e**, mielőtt felelsz, és kimondod-e az árát annak, amit választasz.

| Kérdés | Merre indulj? | Hol? |
|---|---|---|
| Tervezz jegyfoglaló rendszert! | hányan egyszerre, mennyit bír el a késés, mi történik fizetés közben; aztán adat, zár, sor, gyorsítótár | 10.5, 20–22. |
| Monolit vagy microservice? | hány csapat, mi változik külön; egy moduláris monolit szétvágható, fordítva nehéz | 34.5 |
| Mikor **nem** használnál Clean Architecture-t? | kis csapat, rövid élet, kevés szabály; mit kapsz cserébe a több fájlért | 34.2 |
| Teszt nélküli, tízéves rendszert kapsz. | leltár, biztonság, mentés; rögzítő teszt; elé állni, oldalanként kiváltani | 36. |
| Mesélj egy éles hibáról! | honnan tudtad meg, mi volt az első lépés, mi lett más utána | 24.6 |
| Hogyan döntöd el, hogy egy új csomag bekerüljön? | licenc, karbantartják-e, mennyi kódot vált ki, mennyire nehéz megszabadulni tőle | 34.3 |
| Hogyan vezetsz be egy kockázatos funkciót? | kapcsoló mögött, először a munkatársaknak, aztán a látogatók egy részének; mérem, és van napja, mikor törlöm a kapcsolót | 35.1 |
| Több ügyfél egy alkalmazásban: hogyan nem látják egymást? | külön adatbázis vagy közös tábla, az árával; szűrő, mentési ellenőrzés, összetett kulcs, és teszt az új táblákra is | 35.2–35.5 |
| Nem értesz egyet a csapattal egy technikai döntésben. | leírom az érveket és a kockázatot, kisebb próba; ha eldőlt, együtt visszük; ADR | 34.6 |
| Hogyan segítesz egy juniornak? | közös kódolás, kis feladat teljes felelősséggel, kérdező review | 16.4 |
| Mennyi idő alatt van kész? | darabokra bontom, a bizonytalanságot is kimondom, és szólok, amint csúszik | – |

---

## F.5 Kódátnézés

A leggyakoribb gyakorlati feladat: kapsz egy kódot, és hangosan végigmész rajta. Ez lefordul, és egy próbalevelezővel működik is. Hány hibát találsz?

```csharp
public class PaymentController(ApplicationDbContext context) : Controller
{
    private static readonly List<string> history = [];

    public async Task<IActionResult> Pay(int id, int amount)
    {
        Booking booking = context.Bookings
            .Include(b => b.User)
            .Include(b => b.Workshop).ThenInclude(w => w.Bookings)
            .First(b => b.Id == id);

        if (amount >= booking.Workshop.Price)
        {
            booking.PaidAt = DateTime.Now;
            await context.SaveChangesAsync();
        }

        SmtpClient mail = new("mail.example.com");
        mail.Send("korong@example.com", booking.User.Email!, "Fizetve",
            $"Köszönjük! {amount} Ft");
        history.Add($"{booking.User.Email} fizetett: {amount}");

        ViewBag.Message = $"<b>Kész!</b> {booking.User.FullName}, várunk!";
        return View("Paid");
    }
}
```

```cshtml
<p>@Html.Raw(ViewBag.Message)</p>
```

Előbb írd össze a tieidet, fontosság szerint. Utána:

| # | Hiba | Következmény |
|---|---|---|
| 1 | az `amount` a kérésből jön, és elhiszi | bárki „fizethet” a címsorból |
| 2 | nem nézi, kié a jelentkezés, és `[Authorize]` sincs | más jelentkezését is, belépés nélkül |
| 3 | `GET` kéréssel módosít | egy előtöltő böngésző vagy egy kép címe is elindítja; nincs token |
| 4 | `Html.Raw` a felhasználó nevével | tárolt XSS: a név szkript is lehet |
| 5 | a levél akkor is kimegy, ha az összeg kevés volt | valótlan visszaigazolás |
| 6 | az ár egy főre szól, a `Seats` kimaradt | négy hely egy áráért |
| 7 | levélküldés a kérésben, szinkron, a mentés után | lassú; ha elszáll, a fizetés megvan, a látogató hibát lát, és újra próbálja |
| 8 | `static List` több szálról | elveszett sorok vagy kivétel, végtelen memória, és újraindításkor eltűnik; ráadásul személyes adat |
| 9 | `First` | nem létező azonosítóra `500`, nem `404` |
| 10 | szinkron lekérdezés egy `async` metódusban; betölti a foglalkozás **összes** jelentkezését | fölösleges terhelés |
| 11 | mentés után nézetet ad vissza | F5-re újra lefut |
| 12 | ismételt hívás felülírja a `PaidAt` értékét | elvész az eredeti időpont |
| 13 | az `SmtpClient` nincs lezárva (`using`) | nyitva maradó kapcsolatok a levelezőszerver felé |

> **Interjún** nem a darabszám számít. Aki a tizediknél kezdi, és az elsőt nem mondja ki, az rosszabbul áll, mint aki csak hármat talált, de a három legfontosabbat, és hozzátette, hogyan javítaná. Kezdd így: „Mielőtt a részletekbe mennék, a legnagyobb baj az, hogy…”

**Élő kódolásnál** ugyanez: ismételd el a feladatot a saját szavaiddal, kérdezz rá a szélső esetekre, mondd ki, mit gondolsz, és előbb legyen egy egyszerű, működő változat. A csend a legrosszabb: nem látják, hogy jó úton jársz.

---

## F.6 A portfóliód

Egy befejezett projekt többet ér öt félkésznél. A Korong Kézművesháznak **a saját változatát** tedd ki, ne a jegyzetét: más téma, más adatok, legalább két olyan funkció, amely itt nincs. Azt fogják kérdezni, és arról tudsz mesélni.

- [ ] A README első öt sora: mi ez, kinek szól, egy képernyőkép, egy hivatkozás a futó változatra.
- [ ] Idegen gépen két paranccsal elindul (`docker compose up`), mintaadatokkal.
- [ ] Próbabelépés a README-ben, csak a próbaoldalhoz.
- [ ] Zöld build és teszt minden pull requesten, a jelvénye a README-ben.
- [ ] Nincs benne jelszó, a **régi commitokban** sem.
- [ ] A commitok elmondják a történetet, nem „fix”, „fix2”, „végleges”.
- [ ] Két-három ADR: mit választottál, miért, és mi a hátránya.
- [ ] „Amit másképp csinálnék” szakasz, három őszinte mondattal.
- [ ] Ha csapatban vagy segítséggel készült (tananyag, kolléga), írd oda, mi a te részed. Az első mélyebb kérdésnél úgyis kiderül.

> **Figyeld meg: a futó oldal a legtöbb jelentkezőnél hiányzik.** Aki ötven projektet néz meg, nem fogja klónozni a tiédet. Egy kattintásra megnyíló oldalt viszont kipróbál. Ezért éri meg a 23. fejezet.

> **„Használsz AI-t?”** Ma ez is szokásos kérdés, és a „nem” sem jobb válasz, mint az „igen, mindenre”. Azt nézik, ki irányít. Jó válasz egy konkrét eset: mire használtad, mit adott, miben tévedett, és miből vetted észre. Utána gyakran jön egy próba: magyarázz el egy részt a **saját** projektedből, vagy írd meg élőben kicsit másképp. Aki csak elfogadta a kódot, az itt áll meg. Készülj úgy, hogy a projekted bármelyik fájlját megnyithatják.

---

## F.7 Amit te kérdezz

Az interjú kétirányú. Ezekből sokat megtudsz, és azt is mutatják, hogy dolgoztál már csapatban, vagy tudod, milyen az. A kitérő válasz is válasz.

- Hogyan jut el egy változtatás a gépemről az éles rendszerig? Mennyi idő alatt?
- Van code review? Ki nézi az enyémet az első hónapban?
- Milyen korú a kód, amelyen dolgoznék, és van-e hozzá teszt?
- Mi történt a legutóbbi éles hiba után?
- Mi az első feladat, amelyet rám bíznátok?
- Miért ment el, aki előttem ezt csinálta?

---

# G. függelék – Merre tovább?

Ami ebből a jegyzetből szándékosan kimaradt, és amit a hirdetésekben mégis látni fogsz. Egy-egy bekezdés: mi ez, mikor kell, mivel kezdd. **Nem kell mind.** Válassz egyet, csinálj vele valami kicsit, és csak utána a következőt.

**Hogyan dönts?** Nézz meg húsz hirdetést abból a körből, ahol dolgozni szeretnél, és írd össze, melyik szó hányszor szerepel. A leggyakoribb, amelyet még nem ismersz, az a következő.

---

## G.1 A felület

| Név | Mi ez? | Mikor kell? | Első lépés |
|---|---|---|---|
| **Angular, React, Vue** | az oldal a böngészőben épül fel, a szerver csak adatot ad | sok kattintás, kevés oldalbetöltés; külön frontend csapat | a 14. fejezet API-ja elé írd meg a munkatársi listát. Az Angular TypeScriptben, függőséginjektálással dolgozik, C# felől ismerős lesz |
| **Blazor** | ugyanez C#-ban, JavaScript nélkül | belső alkalmazás, .NET-es csapat | a Visual Studio *Blazor Web App* sablonja, egyetlen űrlappal |
| **htmx** | HTML-attribútumokból indított kérések, a szerver HTML-darabot küld vissza | meglévő MVC-oldal, amely élőbb szeretne lenni | a 7.2 keresőjét írd át vele, és számold meg, hány sor JavaScript tűnt el |
| **.NET MAUI** | mobil- és asztali alkalmazás C#-ban | ha telefonra is kell, alkalmazásboltból | egy lista a Korong API-járól; [.NET MAUI jegyzet](https://github.com/JuhaszZoltan/DotNetMaui2026) |

> **Jó tudni:** az MVC nem „az előző generáció”. Ahol az oldal főleg tartalom és űrlap (ügyintézés, webáruház, belső nyilvántartás), a szerveren felépített HTML gyorsabban elkészül, gyorsabban betölt, és kevesebb benne a mozgó alkatrész. A kettő jól megfér: egy MVC-alkalmazás egyetlen bonyolult oldala lehet React.

---

## G.2 A szerver

| Név | Mi ez? | Mikor kell? | Első lépés |
|---|---|---|---|
| **Web API** mélyebben, JWT, OpenAPI | külön kliensek kiszolgálása: verziók, tokenek, gépi leírás | mobilapp vagy külső partner hív | [ASP.NET Core Web API jegyzet](https://github.com/JuhaszZoltan/AspNetCoreWebApi2026) |
| **Minimal API** | végpont controller nélkül, néhány sorban | kis szolgáltatás, kevés végpont | a `/health` és egy CSV-letöltés átírása |
| **gRPC** | gyors, szigorúan típusos hívás két **szerver** között | belső szolgáltatások egymás közt; böngészőnek nem való | a Visual Studio gRPC sablonja |
| **Üzenetsor** (RabbitMQ, Azure Service Bus) | egy üzenet megvárja, míg a másik alkalmazás ráér | két külön alkalmazás, amelyeknek nem szabad egymásra várniuk | a 20.2 postaládáját ürítse egy sorba; a fogadó egy konzolos program |
| **Ütemező** (Hangfire, Quartz) | háttérmunka felülettel, ismétléssel, naptárral | sok, eltérő ütemezésű feladat | a 20.4 emlékeztetője |

---

## G.3 Az adat

| Név | Mi ez? | Mikor kell? | Első lépés |
|---|---|---|---|
| **PostgreSQL** | ingyenes, nagy tudású relációs adatbázis | új projekteknél gyakori választás, felhőben gyakran olcsóbb az SQL Servernél | `Npgsql.EntityFrameworkCore.PostgreSQL`; a zárolás (10.5) ott `FOR UPDATE` |
| **Redis** | memóriában tartott közös tároló | több példány közös gyorsítótára, SignalR-közvetítő (22.6) | a 21.3 `HybridCache`-e mögé, egyetlen beállítással |
| **Dokumentum-adatbázis** (MongoDB, Cosmos DB) | összetett objektumok egyben, kötött séma nélkül | változó alakú adat, óriási méret; **nem** attól, hogy a táblák nehezek | termékkatalógus eltérő tulajdonságokkal |
| **Keresőmotor** (Elasticsearch) | ragozott, elgépelt szavas keresés | ha a `LIKE` már kevés; előbb nézd meg az SQL Server teljes szöveges keresőjét | a foglalkozások leírásában keresés |

---

## G.4 Az üzemeltetés

| Név | Mi ez? | Mikor kell? | Első lépés |
|---|---|---|---|
| **Azure** (App Service, SQL Database, Key Vault) | a szerver, az adatbázis és a titkok szolgáltatásként | sok .NET-es cégnél ez a felhő | a 23. fejezet image-e egy App Service-en. Előbb állíts be **költségkorlátot és riasztást** |
| **Aspire** | több projektből álló rendszer indítása és megfigyelése a fejlesztő gépén, C#-ban leírva | alkalmazás, adatbázis, gyorsítótár, sor együtt | a `compose.yaml` helyett egy AppHost projekt |
| **Kubernetes** | sok konténer elosztása sok gépre, önjavítással | sok szolgáltatás, külön üzemeltető csapat | olvasni tudj egy leíró fájlt; üzemeltetni nem a te dolgod lesz |
| **Terraform, Bicep** | a felhő erőforrásai is kódból, a repóból jönnek | ha a próba- és az éles környezetnek egyformának kell lennie | egyetlen App Service leírva |

---

## G.5 A mesterség

A technológiák öt év alatt kicserélődnek, ez nem:

- **Olvass mások kódját.** Az ASP.NET Core forrása nyílt, és meglepően olvasható. Amikor nem érted, miért történik valami, nézd meg ott.
- **SQL.** A legtöbb lassú oldal oka itt van, és a legtöbb fejlesztő itt áll meg.
- **HTTP, hálózat, Linux alapok.** Egy éles hiba felénél nem a C# a kérdés.
- **Írás.** Egy jó pull request-leírás, egy ADR, egy világos hibajegy naponta spórol órákat másoknak. Angolul is.
- **Akadálymentesség.** Egy nap tanulás, és a felületeid billentyűzetről és képernyőolvasóval is használhatók lesznek. Az EU-ban sok szolgáltatásnál 2025 óta jogi kötelezettség is.

> **És az AI?** A szakmában megkerülhetetlen, és sok unalmas munkát elvégez helyetted. A megértést nem. Egy közel ezer középiskolással végzett [kísérletben](https://doi.org/10.1073/pnas.2422633122) azok, akik gyakorlás közben szabadon használhattak csevegőt, a gyakorló feladatokon 48 százalékkal jobbak lettek, a segítség nélküli dolgozaton viszont 17 százalékkal **rosszabbak**, mint akiknek soha nem volt. Ahol az eszköz csak rávezetett, és nem adta ki a megoldást, ott ez a hátrány nagyrészt eltűnt. Nem az számít tehát, hogy használod-e, hanem hogy a gondolkodást is átadod-e neki.

> **Egy javaslat az első évre.** Fejezd be a saját projektedet, és tedd ki élesbe. Használja legalább öt valódi ember. Többet tanulsz az első hibabejelentésükből, mint a következő három technológiából.
