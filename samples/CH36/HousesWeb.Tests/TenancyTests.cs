using System.Net;
using HousesWeb.Data;
using HousesWeb.Models;
using HousesWeb.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HousesWeb.Tests;

// 35.4–35.5: minden út, amelyen idegen sor átszivároghatna.
public class TenancyTests(HousesWebFactory factory) : IClassFixture<HousesWebFactory>
{
    // Ez szól, ha valaki új táblát vesz fel, és kifelejti a szűrőt.
    [Fact]
    public async Task EveryTable_BelongsToATenant()
    {
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();

        Assert.All(context.Model.GetEntityTypes().Where(t => t.ClrType != typeof(Tenant)), type =>
        {
            Assert.True(typeof(ITenantOwned).IsAssignableFrom(type.ClrType), type.Name);
            Assert.True(type.FindDeclaredQueryFilter(HousesDbContext.TenantFilter) is not null,
                type.Name);
        });
    }

    [Fact]
    public async Task List_ShowsOnlyTheOwnHouse()
    {
        // Egymás után, ugyanabban az alkalmazásban: a gyorsítótár sem keverheti össze őket.
        string korong = await ReadAsync(factory.CreateClientFor(HousesWebFactory.Korong), "/");
        string bagoly = await ReadAsync(factory.CreateClientFor(HousesWebFactory.Bagoly), "/");

        Assert.Contains("Korongozás (Korong)", korong);
        Assert.DoesNotContain("(Bagoly)", korong);
        Assert.Contains("Korongozás (Bagoly)", bagoly);
        Assert.DoesNotContain("(Korong)", bagoly);
    }

    [Fact]
    public async Task UnknownHost_NotFound()
    {
        HttpResponseMessage response =
            await factory.CreateClientFor("masik.example.com").GetAsync("/");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OtherHouse_CannotBeOpenedOrBooked()
    {
        int alien = await GetWorkshopIdAsync(HousesWebFactory.Bagoly);
        int own = await GetWorkshopIdAsync(HousesWebFactory.Korong);
        HttpClient client = factory.CreateClientFor(HousesWebFactory.Korong);

        HttpResponseMessage details = await client.GetAsync($"/workshops/details/{alien}");
        HttpResponseMessage booking = await HousesWebFactory.PostFormAsync(client,
            $"/workshops/details/{own}", $"/workshops/book/{alien}",
            new() { ["email"] = "kata@example.com" });

        Assert.Equal(HttpStatusCode.NotFound, details.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, booking.StatusCode);
    }

    // Az egyik ház munkatársa a sütijét kézzel átviszi a másikhoz.
    [Fact]
    public async Task LoginCookie_IsWorthlessAtTheOtherHouse()
    {
        HttpClient korong = factory.CreateClientFor(HousesWebFactory.Korong);
        HttpResponseMessage login = await HousesWebFactory.PostFormAsync(korong,
            "/account/login", "/account/login", new()
            {
                ["Email"] = "anna@example.com",
                ["Password"] = HousesWebFactory.Password
            });
        string cookie = login.Headers.GetValues("Set-Cookie")
            .Single(c => c.StartsWith(".AspNetCore.Cookies")).Split(';')[0];
        HttpClient bagoly = factory.CreateClientFor(HousesWebFactory.Bagoly);
        bagoly.DefaultRequestHeaders.Add("Cookie", cookie);

        Assert.Equal(HttpStatusCode.OK, (await korong.GetAsync("/bookings")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await bagoly.GetAsync("/bookings")).StatusCode);
    }

    [Fact]
    public async Task Save_OtherHousesRow_Throws()
    {
        int alien = await GetWorkshopIdAsync(HousesWebFactory.Bagoly);
        await using AsyncServiceScope scope =
            await factory.CreateScopeForAsync(HousesWebFactory.Korong);
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();
        Workshop workshop = await context.Workshops.IgnoreQueryFilters()
            .SingleAsync(w => w.Id == alien);
        workshop.Title = "Átírva";

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }

    // Ha a controller kifelejtené az ellenőrzést, az adatbázis akkor is visszautasítja.
    [Fact]
    public async Task Booking_ForOtherHousesWorkshop_IsRefusedByTheDatabase()
    {
        int alien = await GetWorkshopIdAsync(HousesWebFactory.Bagoly);
        await using AsyncServiceScope scope =
            await factory.CreateScopeForAsync(HousesWebFactory.Korong);
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();
        context.Add(new Booking { WorkshopId = alien, Email = "kata@example.com" });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task BulkUpdate_StaysInTheHouse()
    {
        await using AsyncServiceScope scope =
            await factory.CreateScopeForAsync(HousesWebFactory.Korong);
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();

        int rows = await context.Workshops.ExecuteUpdateAsync(
            set => set.SetProperty(w => w.StartsAt, w => w.StartsAt.AddHours(1)));

        Assert.Equal(1, rows);
    }

    [Fact]
    public async Task Runner_VisitsEveryHouse_EvenIfOneFails()
    {
        List<string> visited = [];

        await factory.Services.GetRequiredService<TenantRunner>().ForEachAsync(async services =>
        {
            HousesDbContext context = services.GetRequiredService<HousesDbContext>();
            visited.Add((await context.Workshops.SingleAsync()).Title);
            throw new InvalidOperationException("próba");
        });

        Assert.Equal(["Korongozás (Korong)", "Korongozás (Bagoly)"], visited);
    }

    // Kiválasztott ház nélkül hiba kell, nem üres lista és főleg nem az összes.
    [Fact]
    public async Task WithoutTenant_QueryThrows()
    {
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();

        await Assert.ThrowsAnyAsync<InvalidOperationException>(
            () => context.Workshops.ToListAsync());
    }

    private async Task<int> GetWorkshopIdAsync(string host)
    {
        await using AsyncServiceScope scope = await factory.CreateScopeForAsync(host);
        return await scope.ServiceProvider.GetRequiredService<HousesDbContext>()
            .Workshops.Select(w => w.Id).SingleAsync();
    }

    private static async Task<string> ReadAsync(HttpClient client, string url)
    {
        return WebUtility.HtmlDecode(await client.GetStringAsync(url));
    }
}
