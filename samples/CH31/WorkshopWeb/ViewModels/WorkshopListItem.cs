namespace WorkshopWeb.ViewModels;

// 12.1: a lista egy sora. A szabad helyeket az adatbázis számolja ki, nem soronként egy
// lekérdezés.
public class WorkshopListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? EnglishTitle { get; set; }
    public string CategoryName { get; set; } = "";
    public string? EnglishCategoryName { get; set; }
    public DateTime StartsAt { get; set; }
    public decimal DurationHours { get; set; }
    public int Price { get; set; }
    public bool IsForBeginners { get; set; }
    public int FreeSeats { get; set; }
}
