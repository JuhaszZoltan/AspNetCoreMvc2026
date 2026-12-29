using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Models;

namespace WorkshopWeb.Purchasing;

// 30.2: egy lépés kérése.
// Amit a gomb küld: mit, melyik változaton, és ha kell, miért.
public class PurchaseStep
{
    public PurchaseAction Kind { get; set; }
    public byte[] Version { get; set; } = [];

    [StringLength(500)]
    public string? Reason { get; set; }
}
