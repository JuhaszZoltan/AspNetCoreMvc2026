using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;

namespace WorkshopWeb.Services;

// 29.4: a piszkozat mentése és beküldése.
public class GroupRequestService(ApplicationDbContext context, Outbox outbox)
{
    // null, ha a felhasználónak nincs félbehagyott kérése.
    public async Task<GroupRequest?> FindDraftAsync(string userId)
    {
        return await context.GroupRequests
            .Include(r => r.User)
            .Include(r => r.Category)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.SubmittedAt == null);
    }

    public async Task<List<GroupRequest>> GetByUserAsync(string userId)
    {
        return await context.GroupRequests
            .AsNoTracking()
            .Include(r => r.Category)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.UpdatedAt)
            .ToListAsync();
    }

    public async Task<List<GroupRequest>> GetSubmittedAsync()
    {
        return await context.GroupRequests
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.User)
            .Where(r => r.SubmittedAt != null)
            .OrderBy(r => r.Date)
            .ToListAsync();
    }

    // A piszkozatot módosítja, vagy ha még nincs, elkezdi.
    public async Task SaveAsync(string userId, Action<GroupRequest> change)
    {
        try
        {
            await TrySaveAsync(userId, change);
        }
        catch (DbUpdateException)
        {
            // Dupla kattintás: a másik kérés megelőzött. Az ő eredményéből indulunk újra.
            context.ChangeTracker.Clear();
            await TrySaveAsync(userId, change);
        }
    }

    private async Task TrySaveAsync(string userId, Action<GroupRequest> change)
    {
        GroupRequest? draft = await FindDraftAsync(userId);
        if (draft is null)
        {
            draft = new GroupRequest { UserId = userId };
            context.GroupRequests.Add(draft);
        }
        change(draft);
        draft.UpdatedAt = DateTime.Now;
        await context.SaveChangesAsync();
    }

    // false, ha a piszkozat megváltozott, mióta a felhasználó átnézte.
    public async Task<bool> SubmitAsync(GroupRequest draft, byte[] version)
    {
        draft.SubmittedAt = DateTime.Now;
        context.Entry(draft).Property(r => r.Version).OriginalValue = version;
        outbox.Add(draft.User.Email!, "Megkaptuk a kérésedet",
            $"""
            Kedves {draft.User.FullName}!

            Megkaptuk a csoportos kérést: {draft.Category!.Name}, {draft.Headcount} fő,
            {draft.Date:yyyy. MMMM d.} Két munkanapon belül hívunk ezen a számon: {draft.Phone}.
            """);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        return true;
    }
}
