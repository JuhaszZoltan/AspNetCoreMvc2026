using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Features.Waitlist;

// 34.3: feliratkozás a várólistára.
public record JoinWaitlist(int WorkshopId, string UserId);

public class JoinWaitlistHandler(ApplicationDbContext context, TimeProvider time)
{
    // false, ha nincs miért várni: nincs ilyen, elkezdődött, van még hely,
    // vagy már jelentkezett.
    public Task<bool> HandleAsync(JoinWaitlist command)
    {
        return context.InTransactionAsync(() => TryJoinAsync(command));
    }

    private async Task<bool> TryJoinAsync(JoinWaitlist command)
    {
        DateTime now = time.GetLocalNow().DateTime;
        Workshop? workshop = await context.LockWorkshopAsync(command.WorkshopId);
        if (workshop is null || workshop.StartsAt <= now)
        {
            return false;
        }
        IQueryable<Booking> bookings = context.Bookings
            .Where(b => b.WorkshopId == command.WorkshopId);
        if (await bookings.SumAsync(b => b.Seats) < workshop.Capacity
            || await bookings.AnyAsync(b => b.UserId == command.UserId))
        {
            return false;
        }

        WaitlistEntry? entry = await context.Set<WaitlistEntry>().FirstOrDefaultAsync(
            e => e.WorkshopId == command.WorkshopId && e.UserId == command.UserId);
        if (entry is null)
        {
            entry = new WaitlistEntry
            {
                WorkshopId = command.WorkshopId,
                UserId = command.UserId
            };
            context.Add(entry);
        }
        else if (entry.NotifiedAt is null)
        {
            // Már a sorban áll: a második kattintástól nem kerül a végére.
            return true;
        }
        entry.CreatedAt = now;
        entry.NotifiedAt = null;
        await context.SaveChangesAsync();
        return true;
    }
}
