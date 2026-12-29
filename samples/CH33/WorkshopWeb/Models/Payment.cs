using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 26.2: a fizetés mint adat.
// Egy fizetési kísérlet. Egy rendeléshez több is tartozhat, de nyitott csak egy.
public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    // Újrahívásnál ebből tudja a szolgáltató, hogy ez ugyanaz a fizetés.
    public Guid Key { get; set; } = Guid.NewGuid();

    public int Amount { get; set; }
    public PaymentState State { get; set; }
    public DateTime StartedAt { get; set; }

    // A szolgáltató azonosítója és oldala. null, amíg nem válaszolt.
    [MaxLength(100)]
    public string? ProviderId { get; set; }

    [MaxLength(500)]
    public string? PageUrl { get; set; }
}
