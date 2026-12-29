using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;
using WorkshopWeb.Data;
using WorkshopWeb.Features.Waitlist;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 35.1: a kikapcsolt funkció gombja és címe is eltűnik.
public class FeatureFlagTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string Button = "Szóljatok, ha felszabadul egy hely";

    [Theory]
    [InlineData("true", true, HttpStatusCode.Redirect)]
    [InlineData("false", false, HttpStatusCode.NotFound)]
    public async Task Waitlist_FollowsTheFlag(string flag, bool isVisible, HttpStatusCode status)
    {
        int workshopId = await AddFullWorkshopAsync();
        using WebApplicationFactory<Program> app = Create(("Waitlist", flag));
        HttpClient client = await SignInAsync(app);

        string html = WebUtility.HtmlDecode(
            await client.GetStringAsync($"/workshops/details/{workshopId}"));
        // A gomb nélkül is elküldhető kérés: a tokent egy másik űrlapból veszi.
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/home/contact", $"/waitlist/{workshopId}", []);

        Assert.Equal(isVisible, html.Contains(Button));
        Assert.Equal(status, response.StatusCode);
    }

    // Aki már várt, annak megígértük a levelet: a kikapcsolás őt nem érinti.
    [Fact]
    public async Task SwitchedOff_StillNotifiesThoseAlreadyWaiting()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 1);
        string owner = await factory.Database.AddUserAsync();
        using WebApplicationFactory<Program> app = Create(("Waitlist", "false"));
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        BookingService bookings = scope.ServiceProvider.GetRequiredService<BookingService>();
        await bookings.BookAsync(workshopId, owner, seats: 1);
        await scope.ServiceProvider.GetRequiredService<JoinWaitlistHandler>()
            .HandleAsync(new JoinWaitlist(workshopId, await factory.Database.AddUserAsync()));

        await bookings.CancelAsync((await bookings.FindAsync(workshopId, owner))!.Id, owner);

        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.True(await context.Set<WaitlistEntry>()
            .AnyAsync(e => e.WorkshopId == workshopId && e.NotifiedAt != null));
    }

    // A munkatárs mindig, a látogatók negyede, és mindenki mindig ugyanazt.
    [Fact]
    public async Task Rollout_IsPartialAndStable()
    {
        const string audience = "Waitlist:EnabledFor:0:Parameters:Audience";
        using WebApplicationFactory<Program> app = Create(
            ("Waitlist:EnabledFor:0:Name", "Targeting"),
            ($"{audience}:Groups:0:Name", RoleNames.Staff),
            ($"{audience}:Groups:0:RolloutPercentage", "100"),
            ($"{audience}:DefaultRolloutPercentage", "25"));
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        IFeatureManager features = scope.ServiceProvider.GetRequiredService<IFeatureManager>();

        int enabled = 0;
        for (int i = 0; i < 1000; i++)
        {
            TargetingContext visitor = new() { UserId = $"vendeg{i}@example.com" };
            bool isEnabled = await features.IsEnabledAsync(FeatureFlags.Waitlist, visitor);
            Assert.Equal(isEnabled, await features.IsEnabledAsync(FeatureFlags.Waitlist, visitor));
            enabled += isEnabled ? 1 : 0;
        }

        Assert.InRange(enabled, 200, 300);
        Assert.True(await features.IsEnabledAsync(FeatureFlags.Waitlist,
            new TargetingContext { UserId = "anna@example.com", Groups = [RoleNames.Staff] }));
    }

    private WebApplicationFactory<Program> Create(params (string Key, string Value)[] settings)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            foreach ((string key, string value) in settings)
            {
                builder.UseSetting($"FeatureManagement:{key}", value);
            }
        });
    }

    private async Task<int> AddFullWorkshopAsync()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 1);
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<BookingService>()
            .BookAsync(workshopId, await factory.Database.AddUserAsync(), seats: 1);
        return workshopId;
    }

    private static async Task<HttpClient> SignInAsync(WebApplicationFactory<Program> app)
    {
        HttpClient client = app.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await WorkshopWebFactory.PostFormAsync(client, "/account/register", "/account/register", new()
        {
            ["FullName"] = "Teszt Elek",
            ["Email"] = $"{Guid.NewGuid():N}@example.com",
            ["Password"] = WorkshopWebFactory.Password,
            ["PasswordAgain"] = WorkshopWebFactory.Password
        });
        return client;
    }
}
