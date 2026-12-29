namespace WorkshopWeb.ViewModels;

// 28.4: egy régi állapot.
// A termék állapota két időpont között. Az idők UTC-ben vannak.
public record ProductVersion(DateTime From, DateTime To,
    string Name, int Price, int Stock, bool IsDeleted)
{
    // Az élő sor vége a távoli jövő.
    public bool IsCurrent => To.Year == 9999;
}
