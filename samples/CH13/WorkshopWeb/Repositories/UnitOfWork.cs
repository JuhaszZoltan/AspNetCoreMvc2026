using Microsoft.EntityFrameworkCore;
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
}
