using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 30.3: egy feltöltött árlista.
// Egy beszállítói árlista a feltöltés és az átvétel között.
public class PriceImport
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public string UploadedById { get; set; } = "";
    public AppUser UploadedBy { get; set; } = null!;
    public DateTime UploadedAt { get; set; }

    [MaxLength(200)]
    public string FileName { get; set; } = "";

    // null, amíg senki nem vette át. Két egyszerre jövő átvételből csak egy sikerül.
    [ConcurrencyCheck]
    public DateTime? AppliedAt { get; set; }

    public List<PriceImportRow> Rows { get; set; } = [];

    public int Count(ImportKind kind) => Rows.Count(r => r.Kind == kind);
}
