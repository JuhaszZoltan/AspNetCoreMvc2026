using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Shop;

// 25.3: a bejelentkezett vevő kosara.
public class DatabaseCartStore(ApplicationDbContext context, string userId) : ICartStore
{
    public async Task<Dictionary<int, int>> GetAsync()
    {
        return await context.CartItems
            .Where(i => i.UserId == userId)
            .ToDictionaryAsync(i => i.ProductId, i => i.Quantity);
    }

    public async Task SetAsync(int productId, int quantity)
    {
        IQueryable<CartItem> row = context.CartItems
            .Where(i => i.UserId == userId && i.ProductId == productId);
        if (quantity <= 0)
        {
            await row.ExecuteDeleteAsync();
            return;
        }
        if (await UpdateAsync(row, quantity))
        {
            return;
        }
        context.CartItems.Add(new CartItem
        {
            UserId = userId,
            ProductId = productId,
            Quantity = quantity
        });
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Dupla kattintás: a másik kérés közben már beszúrta ezt a sort.
            context.ChangeTracker.Clear();
            await UpdateAsync(row, quantity);
        }
    }

    // Belépéskor: ami mindkét kosárban benne van, abból a nagyobb darabszám marad.
    public async Task MergeAsync(Dictionary<int, int> guestItems)
    {
        Dictionary<int, int> ownItems = await GetAsync();
        List<int> guestIds = guestItems.Keys.ToList();
        List<int> existingIds = await context.Products
            .Where(p => guestIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync();
        foreach (int id in existingIds)
        {
            await SetAsync(id, Math.Max(guestItems[id], ownItems.GetValueOrDefault(id)));
        }
    }

    private static async Task<bool> UpdateAsync(IQueryable<CartItem> row, int quantity)
    {
        return await row.ExecuteUpdateAsync(
            set => set.SetProperty(i => i.Quantity, quantity)) > 0;
    }
}
