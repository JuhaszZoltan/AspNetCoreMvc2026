namespace WorkshopWeb.ViewModels;

// 6.1: a keresőűrlap és a cím közös alakja. GET-tel megy, ezért a szűrt lista címe elküldhető
// másnak.
public class WorkshopFilter
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? MaxPrice { get; set; }
    public bool Beginners { get; set; }
    public string? Sort { get; set; }
    public int PageNumber { get; set; } = 1;

    // A mostani szűrés a linkekhez, egy-két értéket kicserélve.
    public Dictionary<string, string?> ToRoute(string? sort, int pageNumber)
    {
        return new Dictionary<string, string?>
        {
            ["search"] = Search,
            ["categoryId"] = CategoryId?.ToString(),
            ["maxPrice"] = MaxPrice?.ToString(),
            ["beginners"] = Beginners ? "true" : null,
            ["sort"] = sort,
            ["pageNumber"] = pageNumber == 1 ? null : pageNumber.ToString()
        };
    }
}
