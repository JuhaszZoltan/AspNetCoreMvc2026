using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WorkshopWeb.Data;

namespace WorkshopWeb.Repositories;

// 13.3: a repositorykkal közös context menti el, ami összegyűlt.
public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public async Task SaveAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new SaveConflictException(exception);
        }
    }

    public async Task<TResult> InTransactionAsync<TResult>(Func<Task<TResult>> action)
    {
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync();
        TResult result = await action();
        await transaction.CommitAsync();
        return result;
    }
}
