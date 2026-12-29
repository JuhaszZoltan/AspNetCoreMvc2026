using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Mail;

// 20.4: emlékeztető a holnapi foglalkozásra.
public class ReminderService(
    ApplicationDbContext context, Outbox outbox, TimeProvider time)
{
    // Akinek holnap lesz foglalkozása, és még nem kapott emlékeztetőt.
    // Akárhányszor lefuthat, mindenki egy levelet kap.
    public async Task<int> QueueAsync(CancellationToken cancellationToken = default)
    {
        DateTime now = time.GetLocalNow().DateTime;
        if (now.Hour < 8)
        {
            // Éjfélkor már „holnap” van, de ilyenkor ne csörögjön a telefon.
            return 0;
        }
        DateTime tomorrow = now.Date.AddDays(1);
        // Ha a foglalkozást átteszik, az új naphoz új emlékeztető jár.
        string prefix = $"reminder-{tomorrow:yyyyMMdd}-";
        List<Booking> bookings = await context.Bookings
            .Include(b => b.User)
            .Include(b => b.Workshop)
            .Where(b => b.Workshop.StartsAt >= tomorrow
                && b.Workshop.StartsAt < tomorrow.AddDays(1)
                && !context.OutboxMessages.Any(m => m.UniqueKey == prefix + b.Id))
            .ToListAsync(cancellationToken);
        foreach (Booking booking in bookings)
        {
            outbox.Add(booking.User.Email!, $"Holnap várunk: {booking.Workshop.Title}",
                $"""
                Kedves {booking.User.FullName}!

                Holnap {booking.Workshop.StartsAt:HH:mm}-kor kezdődik a foglalkozás,
                {booking.Seats} főre vártunk.
                """,
                uniqueKey: prefix + booking.Id);
        }
        await context.SaveChangesAsync(cancellationToken);
        return bookings.Count;
    }
}
