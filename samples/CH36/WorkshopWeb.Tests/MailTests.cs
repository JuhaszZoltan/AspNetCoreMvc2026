using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 20.2–20.4: egyszer megy el, hiba után újra próbálja, leálláskor sem vész el.
public class MailTests(TestDatabase database) : IClassFixture<TestDatabase>, IAsyncLifetime
{
    private readonly FakeMailSender mail = new();
    private readonly TestClock clock = new() { Now = DateTime.Today.AddHours(9) };

    public async Task InitializeAsync()
    {
        await using ApplicationDbContext context = database.CreateContext();
        await context.OutboxMessages.ExecuteDeleteAsync();
        await context.Bookings.ExecuteDeleteAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(6, 0)]
    public async Task Book_QueuesMail_OnlyWithBooking(int seats, int expected)
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);

        await BookAsync(workshopId, seats);

        await using ApplicationDbContext context = database.CreateContext();
        Assert.Equal(expected, await context.OutboxMessages.CountAsync());
        Assert.Empty(mail.Sent);
    }

    [Fact]
    public async Task SendNext_SendsOnce_AndForgetsBody()
    {
        await AddMessagesAsync(1);

        Assert.True(await SendNextAsync());
        Assert.False(await SendNextAsync());

        Assert.Equal("Szöveg", Assert.Single(mail.Sent).Body);
        await using ApplicationDbContext context = database.CreateContext();
        OutboxMessage message = await context.OutboxMessages.SingleAsync();
        Assert.NotNull(message.SentAt);
        Assert.Null(message.Body);
    }

    [Fact]
    public async Task SendNext_StoppedWhileSending_KeepsMessage()
    {
        await AddMessagesAsync(1);
        using CancellationTokenSource stopping = new(millisecondsDelay: 10);

        // A leállás a küldés közepén éri.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => SendNextAsync(stopping.Token));

        Assert.True(await SendNextAsync());
        Assert.Single(mail.Sent);
    }

    [Fact]
    public async Task SendNext_ServerDown_TriesAgainLater()
    {
        await AddMessagesAsync(1);
        mail.IsDown = true;
        Assert.True(await SendNextAsync());
        mail.IsDown = false;

        Assert.False(await SendNextAsync());
        clock.Now = clock.Now.AddMinutes(2);
        Assert.True(await SendNextAsync());

        Assert.Single(mail.Sent);
    }

    [Fact]
    public async Task SendNext_AlwaysFails_GivesUp()
    {
        await AddMessagesAsync(1);
        mail.IsDown = true;
        int count = 0;
        while (await SendNextAsync())
        {
            count++;
            clock.Now = clock.Now.AddDays(1);
        }

        Assert.Equal(OutboxSender.MaxAttempts, count);
    }

    [Fact]
    public async Task SendNext_ThreeWorkers_SendEachOnce()
    {
        await AddMessagesAsync(30);

        await Task.WhenAll(Enumerable.Range(0, 3).Select(async _ =>
        {
            while (await SendNextAsync())
            {
            }
        }));

        Assert.Equal(30, mail.Sent.Count);
        Assert.Equal(30, mail.Sent.Select(m => m.Recipient).Distinct().Count());
    }

    [Fact]
    public async Task Reminder_RunsTwice_QueuesOnce()
    {
        int tomorrow = await database.AddWorkshopAsync(capacity: 5, daysFromNow: 1);
        int later = await database.AddWorkshopAsync(capacity: 5, daysFromNow: 2);
        await BookAsync(tomorrow, seats: 1);
        await BookAsync(later, seats: 1);

        clock.Now = DateTime.Today.AddHours(7);
        Assert.Equal(0, await QueueRemindersAsync());
        clock.Now = DateTime.Today.AddHours(9);
        Assert.Equal(1, await QueueRemindersAsync());
        Assert.Equal(0, await QueueRemindersAsync());
        clock.Now = clock.Now.AddDays(1);
        Assert.Equal(1, await QueueRemindersAsync());
    }

    private async Task BookAsync(int workshopId, int seats)
    {
        string userId = await database.AddUserAsync();
        await using ApplicationDbContext context = database.CreateContext();
        BookingService service = new(context, new Outbox(context, clock),
            TestEvents.NobodyListens, new FakeLiveUpdates(),
            NullLogger<BookingService>.Instance);
        await service.BookAsync(workshopId, userId, seats);
    }

    private async Task AddMessagesAsync(int count)
    {
        await using ApplicationDbContext context = database.CreateContext();
        Outbox outbox = new(context, clock);
        for (int i = 0; i < count; i++)
        {
            outbox.Add($"{i}@example.com", "Tárgy", "Szöveg");
        }
        await context.SaveChangesAsync();
    }

    private async Task<bool> SendNextAsync(CancellationToken stopping = default)
    {
        await using ApplicationDbContext context = database.CreateContext();
        OutboxSender sender = new(context, mail, clock,
            NullLogger<OutboxSender>.Instance);
        return await sender.SendNextAsync(stopping);
    }

    private async Task<int> QueueRemindersAsync()
    {
        await using ApplicationDbContext context = database.CreateContext();
        ReminderService service = new(context, new Outbox(context, clock), clock);
        return await service.QueueAsync();
    }
}
