using WorkshopWeb.Repositories;

namespace WorkshopWeb.Tests;

// 13.4: nem ment sehová, csak megszámolja, hányszor kérték.
public class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public bool HasConflict { get; set; }

    public Task SaveAsync()
    {
        if (HasConflict)
        {
            throw new SaveConflictException(new Exception());
        }
        SaveCount++;
        return Task.CompletedTask;
    }

    public async Task<TResult> InTransactionAsync<TResult>(Func<Task<TResult>> action)
    {
        return await action();
    }
}
