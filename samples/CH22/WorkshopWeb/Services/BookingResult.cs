namespace WorkshopWeb.Services;

// 10.3: a jelentkezés lehetséges kimenetelei. Ezek várható esetek, nem kivételek.
public enum BookingResult
{
    Success,
    NotFound,
    AlreadyStarted,
    AlreadyBooked,
    NotEnoughSeats
}
