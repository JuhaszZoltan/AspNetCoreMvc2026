using HousesWeb.Data;
using HousesWeb.Services;
using HousesWeb.Tenancy;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddHybridCache();
// 35.3: kérésenként egy ház.
builder.Services.AddScoped<CurrentTenant>();
builder.Services.AddScoped<TenantInterceptor>();
builder.Services.AddSingleton<TenantRunner>();
builder.Services.AddScoped<WorkshopList>();
builder.Services.AddDbContext<HousesDbContext>((services, options) => options
    .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    .AddInterceptors(services.GetRequiredService<TenantInterceptor>()));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.Events.OnValidatePrincipal = TenantClaims.ValidateAsync;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await HousesSeed.RunAsync(app.Services);
}

app.UseHttpsRedirection();
app.UseRequestLocalization("hu-HU");

// Minden más előtt: a belépés és a lekérdezések is a házból indulnak ki.
app.UseMiddleware<TenantMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Workshops}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
