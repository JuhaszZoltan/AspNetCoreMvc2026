using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 28.2: az archívum egy sora.
// Egy archivált adat, mindenestül. Az eredeti táblájából már kikerült.
[Index(nameof(EntityName), nameof(EntityId), IsUnique = true)]
public class ArchiveEntry
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string EntityName { get; set; } = "";
    public int EntityId { get; set; }

    // Erről ismeri fel a listában a munkatárs.
    [MaxLength(200)]
    public string Title { get; set; } = "";

    // Az adat JSON-ban, a hozzá tartozó sorokkal együtt.
    public string Data { get; set; } = "";
    public DateTime ArchivedAt { get; set; }
}
