using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Archive;

// 28.2–28.3: archiválás és visszatöltés.
public class ArchiveService(ApplicationDbContext context, ILogger<ArchiveService> logger)
{
    private static readonly JsonSerializerOptions json = new()
    {
        // A tétel visszamutat a rendelésre: ott álljon meg.
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        // Olvasható ékezetek. HTML-be ezt a szöveget nem írjuk ki.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public async Task<List<ArchiveRow>> SearchAsync(string? text)
    {
        return await context.ArchiveEntries
            .Where(e => string.IsNullOrEmpty(text) || e.Title.Contains(text))
            .OrderByDescending(e => e.Id)
            .Take(50)
            .Select(e => new ArchiveRow(e.Id, e.EntityName, e.EntityId, e.Title, e.ArchivedAt))
            .ToListAsync();
    }

    // A régen törölt termékek, ha már egyetlen rendelés sem hivatkozik rájuk.
    public async Task<int> ArchiveProductsAsync(DateTime deletedBefore)
    {
        List<int> ids = await context.Products
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Where(p => p.DeletedAt < deletedBefore
                && !context.OrderItems.Any(i => i.ProductId == p.Id))
            .Select(p => p.Id)
            .ToListAsync();
        return await MoveAsync(ids, MoveProductAsync);
    }

    // A régi, lezárt rendelések a tételeikkel és a fizetéseikkel együtt.
    public async Task<int> ArchiveOrdersAsync(DateTime createdBefore)
    {
        List<int> ids = await context.Orders
            .Where(o => o.CreatedAt < createdBefore
                && (o.PaidAt != null || o.CancelledAt != null))
            .Select(o => o.Id)
            .ToListAsync();
        return await MoveAsync(ids, MoveOrderAsync);
    }

    // A visszaállított adat neve. RestoreRejectedException, ha nem lehet.
    public async Task<string> RestoreAsync(int id)
    {
        string title = await context.InTransactionAsync(() => TryRestoreAsync(id));
        logger.LogInformation("Visszaállítva az archívumból: {Title}", title);
        return title;
    }

    // Egyenként, külön tranzakcióban: egy hibás sor ne tartsa vissza a többit.
    private async Task<int> MoveAsync(List<int> ids, Func<int, Task<bool>> moveAsync)
    {
        int count = 0;
        foreach (int id in ids)
        {
            context.ChangeTracker.Clear();
            try
            {
                count += await context.InTransactionAsync(() => moveAsync(id)) ? 1 : 0;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Nem archiválható: {Id}", id);
            }
        }
        return count;
    }

    private async Task<bool> MoveProductAsync(int id)
    {
        IQueryable<Product> row = context.Products
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Where(p => p.Id == id && p.DeletedAt != null);
        Product? product = await row.AsNoTracking().FirstOrDefaultAsync();
        // Az ExecuteDelete megkerüli a jelölést: ez itt valódi törlés.
        if (product is null || await row.ExecuteDeleteAsync() == 0)
        {
            // Közben visszaállították.
            return false;
        }
        await SaveEntryAsync(product, id, product.Name);
        return true;
    }

    private async Task<bool> MoveOrderAsync(int id)
    {
        Order order = await context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.Payments)
            .SingleAsync(o => o.Id == id);
        // A tételek és a fizetések a rendeléssel együtt törlődnek.
        await context.Orders.Where(o => o.Id == id).ExecuteDeleteAsync();
        await SaveEntryAsync(order, id, $"{id}. rendelés, {order.Name}");
        return true;
    }

    private async Task SaveEntryAsync<T>(T entity, int id, string title)
    {
        context.ArchiveEntries.Add(new ArchiveEntry
        {
            EntityName = typeof(T).Name,
            EntityId = id,
            Title = title,
            Data = JsonSerializer.Serialize(entity, json),
            ArchivedAt = DateTime.Now
        });
        await context.SaveChangesAsync();
    }

    private async Task<string> TryRestoreAsync(int id)
    {
        IQueryable<ArchiveEntry> row = context.ArchiveEntries.Where(e => e.Id == id);
        ArchiveEntry? entry = await row.AsNoTracking().FirstOrDefaultAsync();
        // A törlés az első lépés: a kétszer elküldött kérés itt akad el.
        if (entry is null || await row.ExecuteDeleteAsync() == 0)
        {
            throw new RestoreRejectedException("Ezt már visszaállították.");
        }
        switch (entry.EntityName)
        {
            case nameof(Product):
                await RestoreProductAsync(Read<Product>(entry));
                break;
            case nameof(Order):
                await RestoreOrderAsync(Read<Order>(entry));
                break;
            default:
                throw new InvalidOperationException($"Ismeretlen típus: {entry.EntityName}");
        }
        return entry.Title;
    }

    private static T Read<T>(ArchiveEntry entry)
    {
        return JsonSerializer.Deserialize<T>(entry.Data, json)!;
    }

    // Az eredeti azonosítójával jön vissza, hogy a régi hivatkozások is jók legyenek.
    private async Task RestoreProductAsync(Product product)
    {
        product.DeletedAt = null;
        context.Products.Add(product);
        await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Products ON");
        await context.SaveChangesAsync();
        await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Products OFF");
    }

    private async Task RestoreOrderAsync(Order order)
    {
        if (!await context.Users.AnyAsync(u => u.Id == order.UserId))
        {
            throw new RestoreRejectedException("A vevő fiókja már nincs meg.");
        }
        foreach (OrderItem item in order.Items)
        {
            if (!await context.Products
                .IgnoreQueryFilters([QueryFilters.SoftDelete])
                .AnyAsync(p => p.Id == item.ProductId))
            {
                throw new RestoreRejectedException(
                    $"Előbb ezt a terméket állítsd vissza: {item.ProductName}.");
            }
        }

        // Csak egy táblára lehet bekapcsolni, ezért a rendelés egyedül megy be,
        // a tételek és a fizetések pedig utána, új azonosítóval.
        List<OrderItem> items = order.Items;
        List<Payment> payments = order.Payments;
        order.Items = [];
        order.Payments = [];
        context.Orders.Add(order);
        await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Orders ON");
        await context.SaveChangesAsync();
        await context.Database.ExecuteSqlAsync($"SET IDENTITY_INSERT Orders OFF");
        items.ForEach(i => i.Id = 0);
        payments.ForEach(p => p.Id = 0);
        order.Items.AddRange(items);
        order.Payments.AddRange(payments);
        await context.SaveChangesAsync();
    }
}
