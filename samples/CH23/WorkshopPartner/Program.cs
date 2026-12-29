using WorkshopPartner.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// 14.6: a Korong címe beállításból jön, a HttpClientet a gyár adja.
builder.Services.AddHttpClient<KorongClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Korong:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(3);
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
