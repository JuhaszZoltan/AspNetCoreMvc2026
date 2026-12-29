using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Repositories;

// 13.2: ami csak a foglalkozásoknál kell. IQueryable nem jön ki belőle, így a lekérdezés
// formája az osztály belügye.
public interface IWorkshopRepository : IRepository<Workshop>
{
    Task<WorkshopPage> SearchAsync(WorkshopFilter filter, int pageSize,
        CancellationToken cancellationToken = default);
    Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay);
    Task<List<WorkshopListItem>> GetUpcomingAsync();
    Task<List<Workshop>> GetForBeginnersAsync(int count);
    Task<List<string>> GetTitlesAsync(string term, int count,
        CancellationToken cancellationToken = default);
    Task<Workshop?> FindWithCategoryAsync(int id);
    Task<Workshop?> FindNextAsync();
    Task<int> CountUpcomingAsync();
    Task<int?> GetCheapestPriceAsync();
    Task<int> CountBookedSeatsAsync(int id);
    Task<List<Workshop>> GetDeletedAsync();
    Task<Workshop?> FindDeletedAsync(int id);

    // A tranzakció végéig más nem jelentkezhet rá, és nem törölheti.
    Task LockAsync(int id);

    // A mentés ütközést jelez, ha a sor már nem ez a változat.
    void ExpectVersion(Workshop workshop, byte[] version);
}
