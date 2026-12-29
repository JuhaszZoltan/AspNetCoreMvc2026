using System.ComponentModel.DataAnnotations;

namespace HousesWeb.Models;

// 35.4: jelentkezés; a külső kulcsában a ház is benne van.
public class Booking : ITenantOwned
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    public int WorkshopId { get; set; }
    public Workshop Workshop { get; set; } = null!;

    [StringLength(256)]
    public required string Email { get; set; }
}
