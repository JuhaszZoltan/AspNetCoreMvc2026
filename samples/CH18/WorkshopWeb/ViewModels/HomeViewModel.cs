using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 2.4: pontosan az, amit a kezdőlap megmutat. Nem tábla, csak a nézetnek szól.
public class HomeViewModel
{
    public Workshop? NextWorkshop { get; set; }
    public int WorkshopCount { get; set; }
    // 3.3: üres listának nincs legkisebb ára, ezért int?.
    public int? CheapestPrice { get; set; }
    public List<Workshop> ForBeginners { get; set; } = [];
}
