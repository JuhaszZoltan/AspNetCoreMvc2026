using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Data;
using WorkshopWeb.Features.Waitlist;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 34.6: annyi levél megy ki, ahány hely felszabadult.
public class WaitlistTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Cancel_OneSeat_NotifiesOnlyTheFirst()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 1);
        HttpClient owner = await factory.CreateVisitorClientAsync();
        await PostAsync(owner, workshopId, "/bookings/create", new() { ["seats"] = "1" });
        string first = $"{Guid.NewGuid():N}@example.com";
        string second = $"{Guid.NewGuid():N}@example.com";
        await JoinAsync(first, workshopId);
        await JoinAsync(second, workshopId);

        await CancelAsync(owner, workshopId);

        await using ApplicationDbContext context = factory.Database.CreateContext();
        OutboxMessage mail = Assert.Single(await context.OutboxMessages
            .Where(m => m.Body!.EndsWith($"/workshops/details/{workshopId}"))
            .ToListAsync());
        Assert.Equal(first, mail.Recipient);
        Assert.Equal(1, await context.Set<WaitlistEntry>().CountAsync(
            e => e.WorkshopId == workshopId && e.NotifiedAt == null));
    }

    [Fact]
    public async Task Join_FreeSeats_IsRefused()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 1);

        await JoinAsync($"{Guid.NewGuid():N}@example.com", workshopId);

        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.False(await context.Set<WaitlistEntry>()
            .AnyAsync(e => e.WorkshopId == workshopId));
    }

    // Tízen mondanak le egyszerre: tíz ember kapjon levelet, ne egy tízet.
    [Fact]
    public async Task Cancel_TenAtOnce_NotifiesTenPeople()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 10);
        List<AsyncServiceScope> scopes = [];
        List<Booking> bookings = [];
        for (int i = 0; i < 10; i++)
        {
            scopes.Add(factory.Services.CreateAsyncScope());
            BookingService service = GetService<BookingService>(scopes[i]);
            string userId = await factory.Database.AddUserAsync();
            await service.BookAsync(workshopId, userId, seats: 1);
            bookings.Add((await service.FindAsync(workshopId, userId))!);
        }
        for (int i = 0; i < 12; i++)
        {
            await GetService<JoinWaitlistHandler>(scopes[0]).HandleAsync(
                new JoinWaitlist(workshopId, await factory.Database.AddUserAsync()));
        }

        await Task.WhenAll(bookings.Select((booking, i) =>
            GetService<BookingService>(scopes[i]).CancelAsync(booking.Id, booking.UserId)));

        scopes.ForEach(scope => scope.Dispose());
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.Equal(2, await context.Set<WaitlistEntry>().CountAsync(
            e => e.WorkshopId == workshopId && e.NotifiedAt == null));
    }

    private static T GetService<T>(AsyncServiceScope scope) where T : notnull
    {
        return scope.ServiceProvider.GetRequiredService<T>();
    }

    private async Task JoinAsync(string email, int workshopId)
    {
        HttpClient client = await factory.CreateVisitorClientAsync(email);
        await PostAsync(client, workshopId, "/waitlist", []);
    }

    private async Task CancelAsync(HttpClient client, int workshopId)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        int bookingId = await context.Bookings
            .Where(b => b.WorkshopId == workshopId).Select(b => b.Id).SingleAsync();
        await WorkshopWebFactory.PostFormAsync(client, "/bookings",
            $"/bookings/cancel/{bookingId}", []);
    }

    private static async Task PostAsync(HttpClient client, int workshopId,
        string action, Dictionary<string, string> fields)
    {
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(client,
            $"/workshops/details/{workshopId}", $"{action}/{workshopId}", fields);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
