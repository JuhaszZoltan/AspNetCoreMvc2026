namespace WorkshopWeb.Models;

// 1.2: egy foglalkozás. A 3. fejezettől ez az osztály a tábla is; a MaxLength és a Precision az
// oszlop típusát adja.
public class Workshop
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public decimal DurationHours { get; set; }
    public int Capacity { get; set; }
    public int Price { get; set; }
    public bool IsForBeginners { get; set; }
}
