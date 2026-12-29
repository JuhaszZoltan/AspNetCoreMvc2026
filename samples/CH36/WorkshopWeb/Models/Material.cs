using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 29.1: egy rendelhető anyag.
// Egy tétel a beszállító árlistáján.
[Index(nameof(SupplierId), nameof(Code), IsUnique = true)]
public class Material
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    // A beszállító cikkszáma.
    [MaxLength(30)]
    public string Code { get; set; } = "";

    [MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(20)]
    public string Unit { get; set; } = "";

    public int Price { get; set; }
}
