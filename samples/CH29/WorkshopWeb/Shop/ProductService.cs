using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Shop;

// 25.1: a termékek; a készlet mindig egyetlen UPDATE-tel változik.
public class ProductService(ApplicationDbContext context)
{
    public async Task<List<Product>> GetAllAsync(int? tagId = null)
    {
        return await context.Products
            .Include(p => p.Tags)
            .Where(p => tagId == null || p.Tags.Any(t => t.Id == tagId))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<List<Tag>> GetTagsAsync()
    {
        return await context.Tags.OrderBy(t => t.Name).ToListAsync();
    }

    public async Task<Product?> FindAsync(int id)
    {
        // A címkék nélkül a módosítás nem tudná, mi van már bejelölve.
        return await context.Products
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task CreateAsync(ProductFormViewModel form)
    {
        Product product = new();
        await CopyFormAsync(form, product);
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, ProductFormViewModel form)
    {
        await CopyFormAsync(form, product);
        await context.SaveChangesAsync();
    }

    // Szállítmány jött, vagy selejt ment ki. false, ha mínuszba menne.
    public async Task<bool> ChangeStockAsync(int id, int change)
    {
        return await context.Products
            .Where(p => p.Id == id && p.Stock + change >= 0)
            .ExecuteUpdateAsync(set => set.SetProperty(
                p => p.Stock, p => p.Stock + change)) > 0;
    }

    // Az interceptor miatt csak megjelöli. false, ha nincs ilyen.
    public async Task<bool> DeleteAsync(int id)
    {
        Product? product = await FindAsync(id);
        if (product is null)
        {
            return false;
        }
        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Product>> GetDeletedAsync()
    {
        return await Deleted.OrderByDescending(p => p.DeletedAt).ToListAsync();
    }

    public async Task<bool> RestoreAsync(int id)
    {
        Product? product = await Deleted.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return false;
        }
        product.DeletedAt = null;
        await context.SaveChangesAsync();
        return true;
    }

    // A legfrissebb állapot van elöl.
    public async Task<List<ProductVersion>> GetVersionsAsync(int id)
    {
        return await context.Products
            .TemporalAll()
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Where(p => p.Id == id)
            .OrderByDescending(p => EF.Property<DateTime>(p, "PeriodStart"))
            .Select(p => new ProductVersion(
                EF.Property<DateTime>(p, "PeriodStart"),
                EF.Property<DateTime>(p, "PeriodEnd"),
                p.Name, p.Price, p.Stock, p.DeletedAt != null))
            .Take(50)
            .ToListAsync();
    }

    // Név, leírás, ár. A készlet nem: az azóta eladott darabok nem jönnek vissza.
    public async Task<bool> RevertAsync(int id, DateTime time)
    {
        Product? old = await context.Products
            .TemporalAsOf(time)
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        Product? product = await FindAsync(id);
        if (old is null || product is null)
        {
            return false;
        }
        product.Name = old.Name;
        product.Description = old.Description;
        product.Price = old.Price;
        await context.SaveChangesAsync();
        return true;
    }

    private IQueryable<Product> Deleted => context.Products
        .IgnoreQueryFilters([QueryFilters.SoftDelete])
        .Where(p => p.DeletedAt != null);

    private async Task CopyFormAsync(ProductFormViewModel form, Product product)
    {
        product.Name = form.Name!;
        product.Description = form.Description!;
        product.Price = form.Price!.Value;

        List<Tag> tags = await context.Tags
            .Where(t => form.TagIds.Contains(t.Id))
            .ToListAsync();
        product.Tags.Clear();
        product.Tags.AddRange(tags);
    }
}
