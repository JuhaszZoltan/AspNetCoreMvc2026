using System.Linq.Expressions;

namespace WorkshopWeb.Repositories;

// 13.1: az általános repository felülete.
// Úgy viselkedik, mint egy gyűjtemény. Menteni az IUnitOfWork tud.
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetWhereAsync(
        Expression<Func<T, bool>> condition, bool includeDeleted = false);
    Task<bool> AnyAsync(Expression<Func<T, bool>> condition);
    Task<T?> FindAsync(int id);
    void Add(T entity);
    void Remove(T entity);
}
