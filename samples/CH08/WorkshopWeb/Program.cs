using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Services;

// 1.1: előbb a szolgáltatások bejegyzése; a kérések útja a Build után kezdődik.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // 4.2: minden POST, PUT és DELETE csak érvényes antiforgery tokennel fut le.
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
builder.Services.AddRouting(options => options.LowercaseUrls = true);
// 3.1: kérésenként egy DbContext; a mintaadatot a migrációk után a UseSeeding tölti be.
builder.Services.AddDbContext<ApplicationDbContext>(options => options
    .UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseSeeding((context, _) =>
        SeedData.Fill((ApplicationDbContext)context)));
// 8.1: Scoped, mert a DbContext is az: egy kérésen belül mindenki ugyanazt kapja.
builder.Services.AddScoped<WorkshopService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/home/error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 8.2: az üres 4xx válaszhoz is a mi oldalunk jelenik meg, a státuszkód megmarad.
app.UseStatusCodePagesWithReExecute("/home/status/{0}");

app.UseHttpsRedirection();

// Magyar dátum- és számformátum, a gép beállításától függetlenül.
app.UseRequestLocalization("hu-HU");

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    // 1.2: /workshops/details/3 → WorkshopsController, Details metódus, id = 3.
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
