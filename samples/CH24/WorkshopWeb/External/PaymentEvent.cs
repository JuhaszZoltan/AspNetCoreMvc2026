namespace WorkshopWeb.External;

// 21.5: az értesítés törzse.
// A fizetési szolgáltató értesítése.
public record PaymentEvent(string Type, int BookingId, int Amount, DateTime CreatedAt);
