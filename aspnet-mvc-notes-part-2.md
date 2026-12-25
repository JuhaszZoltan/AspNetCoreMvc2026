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

**Hogyan épül fel?** Ugyanúgy, mint az I. rész, és ugyanazon az alkalmazáson, a **Korong Kézművesházon**. Az alap a 12. fejezet végi állapot. A 13–18. fejezetet érdemes sorban végigvenni, a többit tetszőleges sorrendben is lehet.

**Új jelölések.** Az **Elmélet** doboz a fogalmak és a döntések hátterét adja. A fejezetek végén a *Vizsgaszemmel* helyett **Interjún** doboz áll. Az, hogy melyik téma milyen szinten várható el, szakmai becslés, nem felmérés eredménye.

<!-- pdf-page-break -->

## Fejezetek

| Fejezet | Téma | Szint | Állapot |
|---|---|---|---|
| 13 | Repository és unit of work | junior | lektorálásra vár |
| 14 | API-ra épülő nézetek, TypeScripttel | junior | készül |
| 15 | A kérés útja belülről: middleware, szűrők, beállítások | junior | készül |
| 16 | Csapatban dolgozni: pull request, code review, GitHub Actions | junior | készül |
| 17 | SQL és EF Core mélyebben | junior–medior | készül |
| 18 | Fájlok: feltöltés, tárolás, export | junior | készül |
| 19 | Biztonság | medior | készül |
| 20 | Háttérmunka és e-mail | medior | készül |
| 21 | Külső szolgáltatások | medior | készül |
| 22 | Élő oldal: SignalR | medior | készül |
| 23 | Docker és kiadás | medior | készül |
| 24 | Üzemeltetés | medior–senior | készül |
| 25 | Architektúra | senior | készül |
| 26 | Régi rendszer átvétele | senior | készül |
| E | Függelék: TypeScript C#-osoknak | junior | készül |
| F | Függelék: interjúra készülve | minden szint | készül |
| G | Függelék: merre tovább? | minden szint | készül |

---

# 13 – Repository és unit of work

| | |
|---|---|
| **Témakör** | repository minta, általános és saját repository, `IRepository<T>`; unit of work; interfész és függőség megfordítása; tesztelés adatbázis nélkül; mikor árt a minta |
| **Előfeltétel** | 08. és 11. fejezet |
| **Emlékeztető** | szolgáltatásréteg, `AddScoped`: 8.1; változáskövetés: 4.3; ütköző mentések: 8.4 |
| **Becsült idő** | 1,5 hét (kb. 6 óra) |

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

   A rendezés itt a memóriában történik, néhány sornál ez rendben van. A `CheckAsync` a 8.1 mintájára készül: `categories.AnyAsync(c => c.Name == form.Name && c.Id != ownId)` esetén „Ilyen nevű kategória már van.” hiba.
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

> **Háttér: a nézetmodell és a rétegek.** A `SearchAsync` `WorkshopFilter`-t vár, és `WorkshopListItem`-et ad vissza, mindkettő a `ViewModels` mappában van. Szigorúan nézve az adatréteg ezzel a megjelenítésre hivatkozik. Egyetlen projektnél ez vállalható, mert a másik megoldás két egyforma osztály és egy átmásolás lenne. Ha a rétegek külön projektbe kerülnek (25. fejezet), a két típusnak a belső rétegbe kell költöznie.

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
