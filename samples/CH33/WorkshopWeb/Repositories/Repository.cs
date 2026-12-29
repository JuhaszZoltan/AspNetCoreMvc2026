using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;

namespace WorkshopWeb.Repositories;

// 13.1: bármelyik entitáshoz jó; a Program.cs egyetlen sorral jegyzi be mindet.
public class Repository<T>(ApplicationDbContext context) : IRepository<T>
    where T : class
{
    // A leszármazott osztályok is ezt használják.
    protected ApplicationDbContext Context { get; } = context;

    public async Task<List<T>> GetAllAsync()
    {
        return await Context.Set<T>().ToListAsync();
    }

    public async Task<List<T>> GetWhereAsync(
        Expression<Func<T, bool>> condition, bool includeDeleted = false)
    {
        IQueryable<T> query = Context.Set<T>();
        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilters.SoftDelete]);
        }
        return await query.Where(condition).ToListAsync();
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> condition)
    {
        return await Context.Set<T>().AnyAsync(condition);
    }

    public async Task<T?> FindAsync(int id)
    {
        return await Context.Set<T>().FindAsync(id);
    }

    public void Add(T entity)
    {
        Context.Set<T>().Add(entity);
    }

    public void Remove(T entity)
    {
        Context.Set<T>().Remove(entity);
    }
}
