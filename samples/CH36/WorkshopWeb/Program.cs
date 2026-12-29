using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using WorkshopWeb;
using WorkshopWeb.Archive;
using WorkshopWeb.Authorization;
using WorkshopWeb.Chat;
using WorkshopWeb.Data;
using WorkshopWeb.Events;
using WorkshopWeb.External;
using WorkshopWeb.Features.Vouchers;
using WorkshopWeb.Features.Waitlist;
using WorkshopWeb.Files;
using WorkshopWeb.Filters;
using WorkshopWeb.Forum;
using WorkshopWeb.Handlers;
using WorkshopWeb.Live;
using WorkshopWeb.Localization;
using WorkshopWeb.Mail;
using WorkshopWeb.Middleware;
using WorkshopWeb.Models;
using WorkshopWeb.Monitoring;
using WorkshopWeb.Options;
using WorkshopWeb.Payments;
using WorkshopWeb.Purchasing;
using WorkshopWeb.Queries;
using WorkshopWeb.Repositories;
using WorkshopWeb.Seo;
using WorkshopWeb.Services;
using WorkshopWeb.Shop;

// 1.1: előbb a szolgáltatások bejegyzése; a kérések útja a Build után kezdődik.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 31.4: magyar és angol; a cím eleje dönti el, melyik.
builder.Services.AddTwoLanguages();
builder.Services.AddControllersWithViews(options =>
{
    // 4.2: minden POST, PUT és DELETE csak érvényes antiforgery tokennel fut le.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // 15.4: saját szűrő, minden action körül lefut.
    options.Filters.Add<StaffActivityFilter>();

    // A típusátalakítás hibaüzenetei magyarul.
    DefaultModelBindingMessageProvider messages =
        options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor(
        (value, name) => $"{name}: „{value}” nem megfelelő érték.");
    messages.SetValueMustBeANumberAccessor(
        name => $"{name}: számot adj meg.");
    messages.SetValueMustNotBeNullAccessor(
        _ => "A mező kitöltése kötelező.");
}).AddDataAnnotationsLocalization(options =>
    options.DataAnnotationLocalizerProvider =
        (_, factory) => factory.Create(typeof(SharedResource)));
// 15.2: a hibás beállítás már az indításkor kiderül, nem az első kérésnél.
builder.Services.AddOptions<SiteOptions>()
    .BindConfiguration("Site")
    .ValidateDataAnnotations()
    .ValidateOnStart();
// Konténerben a kulcsok a konténerrel együtt vesznének el, velük minden belépés.
if (builder.Configuration["Site:KeysFolder"] is string keysFolder)
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keysFolder));
}
// Ki látja az új funkciót? A süti neve és szerepköre alapján is dönthet.
builder.Services.AddFeatureManagement().WithTargeting();
builder.Services.AddProblemDetails();
// 15.5–15.6: sorban próbálkoznak; amelyik elintézte a hibát, az után nincs több.
builder.Services.AddExceptionHandler<CancelledRequestHandler>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
// 17.3–17.4: minden mentésbe belenéz: törlés helyett megjelölés, módosításkor napló.
builder.Services.AddScoped<AuditInterceptor>();
// 3.1: kérésenként egy DbContext; a mintaadatot a migrációk után a UseSeeding tölti be.
builder.Services.AddDbContext<ApplicationDbContext>((services, options) =>
{
    options
        .UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sql => sql.EnableRetryOnFailure(maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(2), errorNumbersToAdd: SqlErrors.Retryable))
        .AddInterceptors(services.GetRequiredService<AuditInterceptor>());
    // Mintaadat csak a fejlesztő gépére kell.
    if (builder.Environment.IsDevelopment())
    {
        options.UseSeeding((context, _) =>
            SeedData.Fill((ApplicationDbContext)context));
    }
});
// 13.1: egyetlen sor minden entitás általános repositoryjához.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IWorkshopRepository, WorkshopRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<CategoryService>();
// 8.1: Scoped, mert a DbContext is az: egy kérésen belül mindenki ugyanazt kapja.
builder.Services.AddScoped<WorkshopService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<WorkshopImageService>();
builder.Services.AddScoped<GroupRequestService>();
builder.Services.AddScoped<PageInfo>();
builder.Services.AddSingleton<SpamGuard>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
// 22.1: élő kapcsolat a böngészőkkel.
builder.Services.AddSignalR();
builder.Services.AddScoped<ILiveUpdates, LiveUpdates>();
builder.Services.AddScoped<BookingQueries>();
builder.Services.AddScoped<HistoryQueries>();
builder.Services.AddScoped<DashboardQueries>();
// 25.1: innentől minden nagyobb funkció a saját mappájában jegyzi be a szolgáltatásait.
builder.Services.AddShop();
builder.Services.AddPayments();
builder.Services.AddArchive();
builder.Services.AddPurchasing();
builder.Services.AddForum();
builder.Services.AddChat();
builder.Services.AddOptions<MapOptions>()
    .BindConfiguration("Map")
    .ValidateDataAnnotations()
    .ValidateOnStart();
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
// Egy hangulatjel a vevő nevében ne hiúsítsa meg a letöltést.
QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;
builder.Services.AddScoped<EventPublisher>();
// 34.3: a várólista egyetlen mappa és ez az egy hívás.
builder.Services.AddWaitlist();
// 36.3–36.4: a régi rendszer elé állunk, az utalványok oldala már a miénk.
builder.AddVouchers();

builder.Services
    // 9.1: felhasználók, szerepkörök, jelszókezelés és a belépési süti.
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<HungarianIdentityErrors>();
// 9.2: hová kerüljön, akinek be kell lépnie, vagy akinek nincs joga.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/denied";
});

// A jelszócsere hivatkozása egy óráig él.
builder.Services.Configure<DataProtectionTokenProviderOptions>(
    options => options.TokenLifespan = TimeSpan.FromHours(1));

// 20.1: fejlesztéskor fájlba írjuk a levelet, élesben SMTP-n megy.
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
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<Outbox>();
builder.Services.AddScoped<OutboxSender>();
builder.Services.AddScoped<ReminderService>();
// 20.3–20.4: háttérmunkások, az alkalmazással együtt indulnak és állnak le.
builder.Services.AddHostedService<OutboxWorker>();
builder.Services.AddHostedService<ReminderWorker>();

// 21.3: gyorsítótár, amely az egyszerre érkező kérésekből egyetlen lekérdezést csinál.
builder.Services.AddHybridCache();
builder.Services.AddOptions<ExternalOptions>()
    .BindConfiguration("External")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddScoped<ExchangeRates>();
builder.Services
    // 21.1–21.2: külső szolgáltatás, időkorláttal, újrapróbálással és megszakítóval.
    .AddHttpClient<ExchangeRateClient>((services, client) => client.BaseAddress =
        services.GetRequiredService<IOptions<ExternalOptions>>().Value.RatesUrl)
    .AddStandardResilienceHandler(options =>
    {
        // Egy látogató vár rá: egy próba egy másodperc, az egész legfeljebb három.
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(1);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(3);
        options.Retry.MaxRetryAttempts = 2;
        options.Retry.Delay = TimeSpan.FromMilliseconds(200);
    });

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

// 19.1: a szabály egy konkrét foglalkozásról dönt, nem csak a szerepkörről.
builder.Services.AddSingleton<IAuthorizationHandler, WorkshopEditorHandler>();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.EditWorkshop,
        policy => policy.AddRequirements(new WorkshopEditorRequirement()));

// 19.2: IP-címenként számol; ami fölötte van, az 429-et kap.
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
    options.AddPolicy(RateLimits.Contact, context =>
    {
        SiteOptions site = context.RequestServices
            .GetRequiredService<IOptionsSnapshot<SiteOptions>>().Value;
        return RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = site.ContactsPerHour,
                Window = TimeSpan.FromHours(1)
            });
    });
    // 33.3: itt már tudjuk, ki küldi, ezért nem IP-címenként számolunk.
    options.AddPolicy(RateLimits.Messages, context =>
    {
        SiteOptions site = context.RequestServices
            .GetRequiredService<IOptionsSnapshot<SiteOptions>>().Value;
        return RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = site.MessagesPerMinute,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});

// 24.1: az állapotjelzés vizsgálatai.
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

// 24.3–24.4: nyomkövetés és mérőszámok.
builder.AddTelemetry();

var app = builder.Build();

// Configure the HTTP request pipeline.
// 15.1: legkívül áll, így mindent mér, ami utána jön.
app.UseMiddleware<SlowRequestMiddleware>();
// /en/workshops → PathBase: /en, Path: /workshops. A hivatkozásokba is visszakerül.
app.UsePathBase(Languages.EnglishPrefix);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 19.5: a hibaoldalakra is rákerülnek a fejlécek.
app.UseMiddleware<SecurityHeadersMiddleware>();
// 8.2: az üres 4xx válaszhoz is a mi oldalunk jelenik meg, a státuszkód megmarad.
app.UseStatusCodePagesWithReExecute("/error/status/{0}");

app.UseHttpsRedirection();

// Az /en alatt angol, minden más magyar, a gép beállításától függetlenül.
app.UseRequestLocalization();

app.UseRouting();
app.UseActionNameInMetrics();

// 9.2: előbb kiderül, ki kéri (süti), aztán az, hogy szabad-e neki. A sorrend számít.
app.UseAuthentication();
// 33.3: csak a belépés után tudja, ki küldi a kérést.
app.UseRateLimiter();
// 15.3: a belépés után, mert a munkatársat karbantartáskor is beengedi.
app.UseMiddleware<MaintenanceMiddleware>();
app.UseAuthorization();

// Él-e a folyamat? Semmit nem vizsgál, csak válaszol.
app.MapHealthChecks("/health/live", new() { Predicate = _ => false })
    .DisableHttpMetrics();
// Ki tud-e szolgálni egy kérést? Az adatbázist és a leveleket is megnézi.
app.MapHealthChecks("/health/ready").DisableHttpMetrics();

app.MapStaticAssets();
// Az élő kapcsolat hossza elrontaná a válaszidők statisztikáját.
app.MapHub<SeatsHub>("/hubs/seats").DisableHttpMetrics();
app.MapHub<StaffHub>("/hubs/staff").DisableHttpMetrics();
app.MapHub<ChatHub>("/hubs/chat").DisableHttpMetrics();

app.MapControllerRoute(
    // 9.4: az area útvonala elöl áll, különben az alapértelmezett útvonal kapná el.
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    // 1.2: /workshops/details/3 → WorkshopsController, Details metódus, id = 3.
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 36.3: ami még a régi rendszeré, azt továbbítjuk neki.
app.MapLegacyVouchers();

// 9.3: az első munkatárs fiókja a beállításokból, egyetlen egyszer.
await StaffSeed.RunAsync(app.Services, app.Configuration);

app.Run();
