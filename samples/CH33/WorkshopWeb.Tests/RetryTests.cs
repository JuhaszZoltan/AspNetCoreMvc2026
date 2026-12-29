using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 21.6: az újrapróbálás próbája.
// A beszúrásnál egyszer „megszakad a kapcsolat”.
public class BrokenConnection : DbCommandInterceptor
{
    public int Inserts { get; private set; }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        if (command.CommandText.Contains("INSERT") && ++Inserts == 1)
        {
            throw new TimeoutException();
        }
        return new(result);
    }
}

public class RetryTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    [Fact]
    public async Task Book_ConnectionBreaksOnce_BooksOnce()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);
        string userId = await database.AddUserAsync();
        BrokenConnection broken = new();
        await using ApplicationDbContext context = new(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(TestDatabase.Connection, sql => sql.EnableRetryOnFailure())
                .AddInterceptors(broken)
                .Options);
        BookingService service = new(context, new Outbox(context, TimeProvider.System),
            TestEvents.NobodyListens, new FakeLiveUpdates(),
            NullLogger<BookingService>.Instance);

        BookingResult result = await service.BookAsync(workshopId, userId, seats: 1);

        Assert.Equal(BookingResult.Success, result);
        Assert.Equal(2, broken.Inserts);
        await using ApplicationDbContext fresh = database.CreateContext();
        Assert.Equal(1, await fresh.Bookings.CountAsync(b => b.WorkshopId == workshopId));
        Assert.Equal(1, await fresh.OutboxMessages.CountAsync());
    }
}
