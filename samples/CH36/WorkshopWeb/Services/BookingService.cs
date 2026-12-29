using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Events;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Monitoring;

namespace WorkshopWeb.Services;

// 10.3: a jelentkezés szabályai. Az ellenőrzés és a beszúrás egy tranzakcióban van.
public class BookingService(
    ApplicationDbContext context,
    Outbox outbox,
    EventPublisher events,
    ILiveUpdates live,
    ILogger<BookingService> logger)
{
    public async Task<int> CountSeatsAsync(int workshopId)
    {
        return await context.Bookings
            .Where(b => b.WorkshopId == workshopId)
            .SumAsync(b => b.Seats);
    }

    public async Task<Booking?> FindAsync(int workshopId, string userId)
    {
        return await context.Bookings
            .FirstOrDefaultAsync(b => b.WorkshopId == workshopId && b.UserId == userId);
    }

    public async Task<List<Booking>> GetByUserAsync(string userId)
    {
        return await context.Bookings
            .Include(b => b.Workshop)
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.Workshop.StartsAt)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetByWorkshopAsync(int workshopId)
    {
        return await context.Bookings
            .Include(b => b.User)
            .Where(b => b.WorkshopId == workshopId)
            .OrderBy(b => b.User.FullName)
            .ToListAsync();
    }

    public async Task<BookingResult> BookAsync(int workshopId, string userId, int seats)
    {
        BookingResult result = await context.InTransactionAsync(
            () => TryBookAsync(workshopId, userId, seats));
        AppTelemetry.Bookings.Add(1, new KeyValuePair<string, object?>("result", result));
        if (result == BookingResult.Success)
        {
            logger.LogInformation("Új jelentkezés: foglalkozás {WorkshopId}, {Seats} fő",
                workshopId, seats);
            // Csak a véglegesítés után: amit kiküldtünk, azt nem lehet visszavonni.
            await live.SeatsChangedAsync(workshopId);
            await live.BookingArrivedAsync(workshopId, userId);
        }
        return result;
    }

    private async Task<BookingResult> TryBookAsync(int workshopId, string userId, int seats)
    {
        Workshop? workshop = await context.LockWorkshopAsync(workshopId);
        if (workshop is null)
        {
            return BookingResult.NotFound;
        }
        if (workshop.StartsAt <= DateTime.Now)
        {
            return BookingResult.AlreadyStarted;
        }
        if (await FindAsync(workshopId, userId) is not null)
        {
            return BookingResult.AlreadyBooked;
        }
        // 10.5: a zárolás után számolunk, ezért két egyszerre érkező kérés nem foglalhatja el
        // ugyanazt a helyet.
        if (await CountSeatsAsync(workshopId) + seats > workshop.Capacity)
        {
            return BookingResult.NotEnoughSeats;
        }

        context.Bookings.Add(new Booking
        {
            WorkshopId = workshopId,
            UserId = userId,
            Seats = seats,
            CreatedAt = DateTime.Now
        });
        AppUser user = await context.Users.SingleAsync(u => u.Id == userId);
        outbox.Add(user.Email!, $"Várunk: {workshop.Title}",
            $"""
            Kedves {user.FullName}!

            Megkaptuk a jelentkezésedet: {workshop.Title}, {seats} fő.
            Kezdés: {workshop.StartsAt:yyyy. MM. dd. HH:mm}.
            """);
        // Egy mentés, egy tranzakció: a jelentkezés és a levele együtt él vagy hal.
        await context.SaveChangesAsync();
        return BookingResult.Success;
    }

    // Akárhányszor megjöhet ugyanaz az értesítés, csak az első számít.
    public async Task MarkPaidAsync(int bookingId, int amount, DateTime paidAt)
    {
        int changed = await context.Bookings
            .Where(b => b.Id == bookingId && b.PaidAt == null
                && b.Seats * b.Workshop.Price == amount)
            .ExecuteUpdateAsync(set => set.SetProperty(b => b.PaidAt, paidAt));
        if (changed == 1)
        {
            return;
        }
        if (await context.Bookings.AnyAsync(b => b.Id == bookingId && b.PaidAt != null))
        {
            logger.LogInformation("Ismételt fizetési értesítés: {Id}", bookingId);
            return;
        }
        // Pénz jött, de nem tudjuk, mire: ezt embernek kell megnéznie.
        logger.LogError("Nem könyvelt fizetés: jelentkezés {Id}, {Amount} Ft",
            bookingId, amount);
    }

    // false, ha nincs ilyen jelentkezése, már fizetett, vagy elkezdődött.
    public async Task<bool> CancelAsync(int bookingId, string userId)
    {
        int workshopId = await context.Bookings
            .Where(b => b.Id == bookingId)
            .Select(b => b.WorkshopId)
            .FirstOrDefaultAsync();
        bool cancelled = await context.InTransactionAsync(
            () => TryCancelAsync(bookingId, workshopId, userId));
        if (cancelled)
        {
            await live.SeatsChangedAsync(workshopId);
        }
        return cancelled;
    }

    private async Task<bool> TryCancelAsync(int bookingId, int workshopId, string userId)
    {
        await context.LockWorkshopAsync(workshopId);
        int seats = await context.Bookings
            .Where(b => b.Id == bookingId)
            .Select(b => b.Seats)
            .FirstOrDefaultAsync();
        // Egyetlen utasítás: ha közben megjön a fizetés, már nem töröl.
        int changed = await context.Bookings
            .Where(b => b.Id == bookingId
                && b.UserId == userId
                && b.PaidAt == null
                && b.Workshop.StartsAt > DateTime.Now)
            .ExecuteDeleteAsync();
        if (changed == 0)
        {
            return false;
        }
        await events.PublishAsync(new SeatsFreed(workshopId, seats));
        return true;
    }
}
