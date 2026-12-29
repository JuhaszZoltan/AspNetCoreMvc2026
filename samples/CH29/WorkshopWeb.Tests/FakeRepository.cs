using System.Linq.Expressions;
using WorkshopWeb.Repositories;

namespace WorkshopWeb.Tests;

// 13.4: a hamis repository.
// Adatbázis helyett egy lista. A getId mondja meg, melyik az azonosító.
public class FakeRepository<T>(Func<T, int> getId, params T[] items) : IRepository<T>
    where T : class
{
    public List<T> Items { get; } = [.. items];

    public Task<List<T>> GetAllAsync()
    {
        return Task.FromResult(Items.ToList());
    }

    public Task<List<T>> GetWhereAsync(
        Expression<Func<T, bool>> condition, bool includeDeleted = false)
    {
        return Task.FromResult(Items.Where(condition.Compile()).ToList());
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> condition)
    {
        return Task.FromResult(Items.Any(condition.Compile()));
    }

    public Task<T?> FindAsync(int id)
    {
        return Task.FromResult(Items.FirstOrDefault(item => getId(item) == id));
    }

    public void Add(T entity)
    {
        Items.Add(entity);
    }

    public void Remove(T entity)
    {
        Items.Remove(entity);
    }
}
