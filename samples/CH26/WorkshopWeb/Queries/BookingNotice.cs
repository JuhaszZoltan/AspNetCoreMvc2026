namespace WorkshopWeb.Queries;

// 22.4: az értesítés tartalma.
// Ennyit lát a munkatárs egy friss jelentkezésből.
public record BookingNotice(int WorkshopId, string WorkshopTitle, string FullName, int Seats);
