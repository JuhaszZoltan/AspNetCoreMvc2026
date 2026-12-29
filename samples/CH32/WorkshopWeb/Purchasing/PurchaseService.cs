using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Purchasing;

// 29.1: a rendelés és a tételei egy mentésben változnak.
public class PurchaseService(ApplicationDbContext context)
{
    public async Task<List<Purchase>> GetAllAsync()
    {
        return await context.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.CreatedBy)
            .Include(p => p.Items)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
    }

    public async Task<Purchase?> FindAsync(int id)
    {
        return await context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.CreatedBy)
            .Include(p => p.Items.OrderBy(i => i.Id))
            .ThenInclude(i => i.Material)
            .Include(p => p.Events.OrderBy(e => e.Id))
            .ThenInclude(e => e.User)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<SelectListItem>> GetSupplierItemsAsync()
    {
        return await context.Suppliers
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem(s.Name, s.Id.ToString()))
            .ToListAsync();
    }

    // Üres, ha még nincs kiválasztva beszállító.
    public async Task<List<MaterialItem>> GetMaterialsAsync(int? supplierId)
    {
        return await context.Materials
            .Where(m => m.SupplierId == supplierId)
            .OrderBy(m => m.Name)
            .Select(m => new MaterialItem(m.Id, m.Name, m.Unit, m.Price))
            .ToListAsync();
    }

    // Amit egyetlen mező nem tud eldönteni: összetartoznak-e a sorok?
    public async Task<List<FormError>> CheckAsync(PurchaseFormViewModel form)
    {
        List<FormError> errors = [];
        List<MaterialItem> materials = await GetMaterialsAsync(form.SupplierId);
        for (int i = 0; i < form.Items.Count; i++)
        {
            int? materialId = form.Items[i].MaterialId;
            if (materialId is null)
            {
                continue;
            }
            string field = $"Items[{i}].MaterialId";
            if (materials.All(m => m.Id != materialId))
            {
                errors.Add(new FormError(field, "Ezt nem ez a beszállító árulja."));
            }
            else if (form.Items.Take(i).Any(item => item.MaterialId == materialId))
            {
                errors.Add(new FormError(field, "Ez az anyag már szerepel feljebb."));
            }
        }
        return errors;
    }

    public async Task<Purchase> CreateAsync(PurchaseFormViewModel form, string userId)
    {
        Purchase purchase = new() { CreatedById = userId };
        await CopyFormAsync(form, purchase);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }

    // false, ha az űrlap megnyitása óta valaki más már módosította.
    public async Task<bool> UpdateAsync(Purchase purchase, PurchaseFormViewModel form)
    {
        await CopyFormAsync(form, purchase);
        context.Entry(purchase).Property(p => p.Version).OriginalValue =
            form.Version ?? [];
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        return true;
    }

    private async Task CopyFormAsync(PurchaseFormViewModel form, Purchase purchase)
    {
        purchase.SupplierId = form.SupplierId!.Value;
        purchase.NeededBy = form.NeededBy!.Value;
        purchase.Note = form.Note;
        // Ettől a fej is módosul, így a verziója a tételek változását is jelzi.
        purchase.ModifiedAt = DateTime.Now;

        Dictionary<int, int> prices = await context.Materials
            .Where(m => m.SupplierId == form.SupplierId)
            .ToDictionaryAsync(m => m.Id, m => m.Price);

        // Ami nem jött vissza az űrlappal, azt a felhasználó kitörölte.
        purchase.Items.RemoveAll(item => form.Items.All(row => row.Id != item.Id));
        List<PurchaseItem> saved = purchase.Items.ToList();
        foreach (PurchaseRowViewModel row in form.Items)
        {
            PurchaseItem? item = saved.Find(i => i.Id == row.Id);
            if (item is null)
            {
                item = new PurchaseItem();
                purchase.Items.Add(item);
            }
            item.MaterialId = row.MaterialId!.Value;
            item.Quantity = row.Quantity!.Value;
            // Az ár soha nem az űrlapból jön.
            item.UnitPrice = prices[item.MaterialId];
        }
    }
}
