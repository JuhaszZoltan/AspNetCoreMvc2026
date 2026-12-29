using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 11.2: a jelentkezés szabályai valódi SQL Serveren, mert a zárolást csak az tudja.
public class BookingServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly FakeLiveUpdates live = new();

    [Fact]
    public async Task Book_FreeSeats_Succeeds()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);
        string userId = await database.AddUserAsync();

        BookingResult result = await BookAsync(workshopId, userId, seats: 2);

        Assert.Equal(BookingResult.Success, result);
        Assert.Equal(2, await CountSeatsAsync(workshopId));
    }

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

    [Fact]
    public async Task Book_Twice_IsRejected()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);
        string userId = await database.AddUserAsync();
        await BookAsync(workshopId, userId, seats: 1);

        BookingResult result = await BookAsync(workshopId, userId, seats: 1);

        Assert.Equal(BookingResult.AlreadyBooked, result);
        Assert.Equal(1, await CountSeatsAsync(workshopId));
    }

    [Fact]
    public async Task Book_PastWorkshop_IsRejected()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5, daysFromNow: -1);

        BookingResult result =
            await BookAsync(workshopId, await database.AddUserAsync(), seats: 1);

        Assert.Equal(BookingResult.AlreadyStarted, result);
    }

    [Fact]
    // 10.5: tizenketten egyszerre, ugyanazokért a helyekért.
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

    [Fact]
    public async Task Cancel_OthersBooking_IsRejected()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);
        string ownerId = await database.AddUserAsync();
        await BookAsync(workshopId, ownerId, seats: 1);
        await using ApplicationDbContext context = database.CreateContext();
        BookingService service = CreateService(context);
        int bookingId = (await service.FindAsync(workshopId, ownerId))!.Id;

        bool cancelled =
            await service.CancelAsync(bookingId, await database.AddUserAsync());

        Assert.False(cancelled);
        Assert.Equal(1, await CountSeatsAsync(workshopId));
    }

    [Fact]
    public async Task BookAndCancel_NotifyOpenPages_RejectedDoesNot()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 3);
        string userId = await database.AddUserAsync();
        await using ApplicationDbContext context = database.CreateContext();
        BookingService service = CreateService(context);

        await service.BookAsync(workshopId, userId, seats: 2);
        await service.BookAsync(workshopId, await database.AddUserAsync(), seats: 2);
        int bookingId = (await service.FindAsync(workshopId, userId))!.Id;
        await service.CancelAsync(bookingId, userId);

        Assert.Equal(
        [
            $"szabad helyek {workshopId}",
            $"új jelentkezés {workshopId}",
            $"szabad helyek {workshopId}"
        ], live.Calls);
    }

    // Minden hívás saját contextet kap, mint a weboldalon minden kérés.
    private async Task<BookingResult> BookAsync(
        int workshopId, string userId, int seats)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await CreateService(context).BookAsync(workshopId, userId, seats);
    }

    private async Task<int> CountSeatsAsync(int workshopId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await CreateService(context).CountSeatsAsync(workshopId);
    }

    private BookingService CreateService(ApplicationDbContext context)
    {
        return new BookingService(context, new Outbox(context, TimeProvider.System),
            TestEvents.NobodyListens, live,
            NullLogger<BookingService>.Instance);
    }
}
