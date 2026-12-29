namespace WorkshopWeb.Queries;

// 17.2: egy lap a kulcs szerinti lapozáshoz.
// Next: innen folytatódik a következő lap. null, ha nincs több.
public record BookingPage(List<BookingRow> Items, BookingRow? Next);

public record BookingRow(int Id, DateTime CreatedAt, int Seats,
    int WorkshopId, string WorkshopTitle, string UserName);
