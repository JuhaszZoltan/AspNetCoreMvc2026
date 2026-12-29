using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Data;

// 17.3–17.4: a mentésbe ékelt kód; a service-ek nem tudnak róla.
// Mentés előtt: a törlésből megjelölés lesz, a módosításokról napló készül.
public class AuditInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Prepare(eventData.Context!);
        return ValueTask.FromResult(result);
    }

    // A SaveChanges() ide jön, nem az előzőbe.
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Prepare(eventData.Context!);
        return result;
    }

    private void Prepare(DbContext context)
    {
        MarkDeleted(context);
        LogChanges(context);
    }

    private static void MarkDeleted(DbContext context)
    {
        foreach (EntityEntry<ISoftDelete> entry
            in context.ChangeTracker.Entries<ISoftDelete>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Unchanged;
                entry.Entity.DeletedAt = DateTime.Now;
            }
        }
    }

    private void LogChanges(DbContext context)
    {
        List<AuditEntry> log = [];
        foreach (EntityEntry<IAudited> entry in context.ChangeTracker.Entries<IAudited>())
        {
            if (entry.State != EntityState.Modified)
            {
                continue;
            }
            foreach (PropertyEntry property in entry.Properties)
            {
                if (!property.IsModified)
                {
                    continue;
                }
                log.Add(new AuditEntry
                {
                    EntityName = entry.Metadata.ClrType.Name,
                    EntityId = entry.Entity.Id,
                    PropertyName = property.Metadata.Name,
                    OldValue = property.OriginalValue?.ToString(),
                    NewValue = property.CurrentValue?.ToString(),
                    UserId = currentUser.Id,
                    ChangedAt = DateTime.Now
                });
            }
        }
        context.AddRange(log);
    }
}
