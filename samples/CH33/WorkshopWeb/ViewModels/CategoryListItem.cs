namespace WorkshopWeb.ViewModels;

// 3.5: a kategórialista egy sora, a megszámolt foglalkozásokkal.
public class CategoryListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? EnglishName { get; set; }
    public int WorkshopCount { get; set; }
    public int? CheapestPrice { get; set; }
}
