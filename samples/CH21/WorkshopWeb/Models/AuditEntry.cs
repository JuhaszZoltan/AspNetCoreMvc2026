using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 17.4: a napló egy sora.
// Egy tulajdonság egy átírása.
[Index(nameof(EntityName), nameof(EntityId))]
public class AuditEntry
{
    public long Id { get; set; }

    [MaxLength(100)]
    public string EntityName { get; set; } = "";
    public int EntityId { get; set; }

    [MaxLength(100)]
    public string PropertyName { get; set; } = "";
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    // null, ha nem bejelentkezett felhasználó módosította.
    [MaxLength(450)]
    public string? UserId { get; set; }
    public DateTime ChangedAt { get; set; }
}
