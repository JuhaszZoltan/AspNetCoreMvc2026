using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;

namespace WorkshopWeb.Services;

// 10.3: a jelentkezés szabályai. Az ellenőrzés és a beszúrás egy tranzakcióban van.
public class BookingService(
    ApplicationDbContext context, Outbox outbox, ILogger<BookingService> logger)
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
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync();

        // A foglalkozás sora a tranzakció végéig zárolva van:
        // aki ugyanerre jelentkezik, itt megvárja az előzőt.
        Workshop? workshop = await context.Workshops
            .FromSql($"SELECT * FROM Workshops WITH (UPDLOCK) WHERE Id = {workshopId}")
            .FirstOrDefaultAsync();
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
        await transaction.CommitAsync();
        logger.LogInformation("Új jelentkezés: foglalkozás {WorkshopId}, {Seats} fő",
            workshopId, seats);
        return BookingResult.Success;
    }

    // false, ha nincs ilyen jelentkezése, vagy a foglalkozás már elkezdődött.
    public async Task<bool> CancelAsync(int bookingId, string userId)
    {
        Booking? booking = await context.Bookings
            // 10.4: a UserId is feltétel: másét az azonosító átírásával sem lehet lemondani.
            .FirstOrDefaultAsync(b => b.Id == bookingId
                && b.UserId == userId
                && b.Workshop.StartsAt > DateTime.Now);
        if (booking is null)
        {
            return false;
        }
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
        return true;
    }
}
