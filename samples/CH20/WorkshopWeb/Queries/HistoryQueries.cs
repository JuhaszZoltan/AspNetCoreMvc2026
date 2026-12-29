using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;

namespace WorkshopWeb.Queries;

// 17.4: ki, mikor, mit írt át egy adott soron.
public class HistoryQueries(ApplicationDbContext context)
{
    public async Task<List<HistoryRow>> GetAsync(string entityName, int entityId)
    {
        return await context.AuditEntries
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderByDescending(a => a.Id)
            .Take(20)
            .LeftJoin(context.Users, a => a.UserId, u => u.Id,
                (a, u) => new HistoryRow(a.ChangedAt, u!.FullName ?? "ismeretlen",
                    a.PropertyName, a.OldValue, a.NewValue))
            .ToListAsync();
    }
}
