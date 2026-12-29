using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 20.2: a postaláda egy sora.
// Egy elküldendő levél. Azzal együtt mentjük, amiről szól.
[Index(nameof(UniqueKey), IsUnique = true)]
public class OutboxMessage
{
    public int Id { get; set; }

    [MaxLength(256)]
    public string Recipient { get; set; } = "";

    // Kinek menjen a válasz, ha nem a feladónak.
    [MaxLength(256)]
    public string? ReplyTo { get; set; }

    [MaxLength(300)]
    public string Subject { get; set; } = "";

    // null, ha már elment: a levélben jelszócsere-hivatkozás is lehet.
    public string? Body { get; set; }

    // Amiből csak egy lehet (például emlékeztető), annak a neve.
    [MaxLength(100)]
    public string? UniqueKey { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime NextAttemptAt { get; set; }
    public DateTime? SentAt { get; set; }
    public int Attempts { get; set; }

    [MaxLength(500)]
    public string? LastError { get; set; }
}
