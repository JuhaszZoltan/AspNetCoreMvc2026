using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace WorkshopWeb.Data;

// 21.6: tranzakció, amelyet átmeneti hibánál az elejétől újra lehet kezdeni.
public static class TransactionExtensions
{
    // Vagy minden lépés megtörténik, vagy egyik sem. Átmeneti adatbázishibánál
    // az egész elölről kezdődik, ezért az action mindent maga töltsön be.
    public static async Task<TResult> InTransactionAsync<TResult>(
        this ApplicationDbContext context, Func<Task<TResult>> action)
    {
        int round = 0;
        IExecutionStrategy strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            if (round++ > 0)
            {
                // Ami az előző körből itt maradt, másodszor is bekerülne.
                context.ChangeTracker.Clear();
            }
            await using IDbContextTransaction transaction =
                await context.Database.BeginTransactionAsync();
            TResult result = await action();
            await transaction.CommitAsync();
            return result;
        });
    }
}
