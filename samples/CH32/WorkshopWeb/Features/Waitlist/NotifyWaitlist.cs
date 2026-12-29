using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WorkshopWeb.Data;
using WorkshopWeb.Events;
using WorkshopWeb.Mail;
using WorkshopWeb.Options;

namespace WorkshopWeb.Features.Waitlist;

// 32.4: a SeatsFreed esemény figyelője.
// Ahány hely felszabadult, annyi embernek szól, érkezési sorrendben.
public class NotifyWaitlist(ApplicationDbContext context, Outbox outbox,
    TimeProvider time, IOptions<SiteOptions> options) : IEventHandler<SeatsFreed>
{
    public async Task HandleAsync(SeatsFreed happened)
    {
        List<WaitlistEntry> next = await context.Set<WaitlistEntry>()
            .Include(e => e.User)
            .Include(e => e.Workshop)
            .Where(e => e.WorkshopId == happened.WorkshopId && e.NotifiedAt == null)
            // Aki közben magától jelentkezett, annak már nem kell szólni.
            .Where(e => !e.Workshop.Bookings.Any(b => b.UserId == e.UserId))
            .OrderBy(e => e.CreatedAt)
            .Take(happened.Seats)
            .ToListAsync();
        foreach (WaitlistEntry entry in next)
        {
            outbox.Add(entry.User.Email!, $"Felszabadult egy hely: {entry.Workshop.Title}",
                $"""
                Kedves {entry.User.FullName}!

                Lemondtak egy jelentkezést erre: {entry.Workshop.Title}.
                A helyet nem tartjuk fenn, az első jelentkezőé lesz:
                {options.Value.BaseUrl}/workshops/details/{entry.WorkshopId}
                """);
            entry.NotifiedAt = time.GetLocalNow().DateTime;
        }
        await context.SaveChangesAsync();
    }
}
