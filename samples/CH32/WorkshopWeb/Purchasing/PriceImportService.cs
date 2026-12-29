using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Files;
using WorkshopWeb.Models;

namespace WorkshopWeb.Purchasing;

// 30.3: az előnézet és az átvétel.
public class PriceImportService(ApplicationDbContext context)
{
    public async Task<PriceImport?> FindAsync(int id)
    {
        return await context.PriceImports
            .Include(i => i.Supplier)
            .Include(i => i.UploadedBy)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    // Csak elteszi, amit talált. Az árlista ettől még nem változik.
    public async Task<PriceImport> CreateAsync(
        int supplierId, string fileName, byte[] content, string userId)
    {
        List<PriceImportRow> rows = PriceList.Parse(TableReader.Read(content, fileName));
        PriceImport import = new()
        {
            SupplierId = supplierId, UploadedById = userId, UploadedAt = DateTime.Now,
            FileName = Path.GetFileName(fileName), Rows = await CompareAsync(supplierId, rows)
        };
        context.PriceImports.Add(import);
        await context.SaveChangesAsync();
        return import;
    }

    public async Task<ImportResult> ApplyAsync(PriceImport import)
    {
        if (import.AppliedAt is not null)
        {
            return ImportResult.AlreadyDone;
        }
        if (import.Count(ImportKind.Error) > 0)
        {
            return ImportResult.HasErrors;
        }

        // Ugyanaz történne most is, mint amit az előnézet mutatott?
        List<PriceImportRow> fresh = await CompareAsync(import.SupplierId, import.Rows);
        if (!fresh.SequenceEqual(import.Rows))
        {
            import.Rows = fresh;
            await context.SaveChangesAsync();
            return ImportResult.Changed;
        }
        await CopyRowsAsync(import);
        import.AppliedAt = DateTime.Now;
        try
        {
            await context.SaveChangesAsync();
            return ImportResult.Done;
        }
        catch (DbUpdateException)
        {
            // Valaki ugyanebben a pillanatban átvette.
            return ImportResult.AlreadyDone;
        }
    }

    private async Task CopyRowsAsync(PriceImport import)
    {
        Dictionary<string, Material> materials = await LoadMaterialsAsync(import.SupplierId);
        foreach (PriceImportRow row in import.Rows.Where(r => r.Kind != ImportKind.Same))
        {
            if (!materials.TryGetValue(row.Code, out Material? material))
            {
                material = new Material { SupplierId = import.SupplierId, Code = row.Code };
                context.Materials.Add(material);
            }
            material.Name = row.Name;
            material.Unit = row.Unit;
            material.Price = row.Price;
        }
    }

    private async Task<List<PriceImportRow>> CompareAsync(
        int supplierId, List<PriceImportRow> rows)
    {
        Dictionary<string, Material> materials = await LoadMaterialsAsync(supplierId);
        return rows.Select(row =>
        {
            if (row.Error is not null)
            {
                return row with { Kind = ImportKind.Error };
            }
            if (!materials.TryGetValue(row.Code, out Material? material))
            {
                return row with { Kind = ImportKind.New, OldPrice = null };
            }
            bool isSame = material.Name == row.Name && material.Unit == row.Unit
                && material.Price == row.Price;
            return row with
            {
                Kind = isSame ? ImportKind.Same : ImportKind.Changed,
                OldPrice = material.Price
            };
        }).ToList();
    }

    // Az adatbázisnak az ag-10 és az AG-10 ugyanaz, legyen itt is az.
    private async Task<Dictionary<string, Material>> LoadMaterialsAsync(int supplierId)
    {
        return await context.Materials
            .Where(m => m.SupplierId == supplierId)
            .ToDictionaryAsync(m => m.Code, StringComparer.OrdinalIgnoreCase);
    }
}
