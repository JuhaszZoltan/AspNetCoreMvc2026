using System.ComponentModel.DataAnnotations;

namespace HousesWeb.Models;

// 33.4: egy ház foglalkozása.
public class Workshop : ITenantOwned
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    // A ház saját jelölése. Két háznál lehet ugyanaz.
    [StringLength(20)]
    public required string Code { get; set; }

    [StringLength(100)]
    public required string Title { get; set; }

    public DateTime StartsAt { get; set; }

    public List<Booking> Bookings { get; set; } = [];
}
