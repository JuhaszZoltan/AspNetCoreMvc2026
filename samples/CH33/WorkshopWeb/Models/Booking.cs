using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 10.2: egy jelentkezés. Az egyedi index miatt egy ember egy foglalkozásra csak egyszer
// szerepelhet.
[Index(nameof(WorkshopId), nameof(UserId), IsUnique = true)]
public class Booking
{
    public int Id { get; set; }

    public int WorkshopId { get; set; }
    public Workshop Workshop { get; set; } = null!;

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public int Seats { get; set; }
    public DateTime CreatedAt { get; set; }

    // null, amíg a fizetési szolgáltató nem jelzett vissza.
    public DateTime? PaidAt { get; set; }
}
