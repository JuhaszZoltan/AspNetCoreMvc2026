using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using WorkshopWeb.Data;

namespace WorkshopWeb.Repositories;

// 13.3: a repositorykkal közös context menti el, ami összegyűlt.
public class UnitOfWork(ApplicationDbContext context, HybridCache cache) : IUnitOfWork
{
    public async Task SaveAsync()
    {
        try
        {
            await context.SaveChangesAsync();
            // Tranzakcióban még nem: a véglegesítésig mások a régi adatot látják.
            if (context.Database.CurrentTransaction is null)
            {
                await cache.RemoveByTagAsync(CacheTags.Workshops);
            }
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new SaveConflictException(exception);
        }
    }

    public async Task<TResult> InTransactionAsync<TResult>(Func<Task<TResult>> action)
    {
        TResult result = await context.InTransactionAsync(action);
        await cache.RemoveByTagAsync(CacheTags.Workshops);
        return result;
    }
}
