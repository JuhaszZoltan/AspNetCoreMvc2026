using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Shop;

// 25.2: a kosár műveletei; hogy hol van a kosár, azt nem tudja.
public class CartService(ICartStore store, ApplicationDbContext context)
{
    // Egy termékből legfeljebb ennyi rendelhető egyszerre.
    public const int MaxQuantity = 10;

    public async Task<int> CountAsync()
    {
        // Nem a tárolóból: abban a közben törölt termék is benne van.
        return (await GetLinesAsync()).Sum(line => line.Quantity);
    }

    // Az ár és a név mindig az adatbázisból jön, sosem a kosárból.
    public async Task<List<CartLine>> GetLinesAsync()
    {
        Dictionary<int, int> items = await store.GetAsync();
        if (items.Count == 0)
        {
            return [];
        }
        List<int> ids = items.Keys.ToList();
        List<Product> products = await context.Products
            .Where(p => ids.Contains(p.Id))
            .OrderBy(p => p.Name)
            .ToListAsync();
        return products
            .Select(p => new CartLine(p.Id, p.Name, p.Price, items[p.Id], p.Stock))
            .ToList();
    }

    // A termék neve, vagy null, ha nincs ilyen.
    public async Task<string?> AddAsync(int productId, int quantity)
    {
        string? name = await context.Products
            .Where(p => p.Id == productId)
            .Select(p => p.Name)
            .FirstOrDefaultAsync();
        if (name is null)
        {
            return null;
        }
        Dictionary<int, int> items = await store.GetAsync();
        int total = items.GetValueOrDefault(productId) + quantity;
        await store.SetAsync(productId, Math.Min(total, MaxQuantity));
        return name;
    }

    public async Task SetAsync(int productId, int quantity)
    {
        await store.SetAsync(productId, Math.Clamp(quantity, 0, MaxQuantity));
    }
}
