using HousesWeb.Models;
using HousesWeb.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HousesWeb.Data;

// 35.4: a mentés őre.
// Új sor: a mostani házé lesz. Más ház sorát nem engedi menteni.
public class TenantInterceptor(CurrentTenant tenant) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Check(eventData.Context!);
        return ValueTask.FromResult(result);
    }

    // A SaveChanges() ide jön, nem az előzőbe.
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Check(eventData.Context!);
        return result;
    }

    private void Check(DbContext context)
    {
        foreach (EntityEntry<ITenantOwned> entry
            in context.ChangeTracker.Entries<ITenantOwned>())
        {
            if (entry.State == EntityState.Added && entry.Entity.TenantId == 0)
            {
                entry.Entity.TenantId = tenant.Id;
            }
            else if (entry.State != EntityState.Unchanged && entry.Entity.TenantId != tenant.Id)
            {
                throw new InvalidOperationException(
                    $"Másik ház sora: {entry.Metadata.ClrType.Name}.");
            }
        }
    }
}
