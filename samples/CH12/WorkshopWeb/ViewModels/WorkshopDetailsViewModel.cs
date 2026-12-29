using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 10.3: az adatlap; ki nézi, attól függ, mi van kitöltve benne.
public class WorkshopDetailsViewModel
{
    public required Workshop Workshop { get; set; }
    public int FreeSeats { get; set; }

    // A belépett felhasználó jelentkezése, ha van.
    public Booking? OwnBooking { get; set; }

    // Csak munkatársnak: az összes jelentkezés.
    public List<Booking> Bookings { get; set; } = [];

    public bool IsOpen => Workshop.StartsAt > DateTime.Now && FreeSeats > 0;
}
