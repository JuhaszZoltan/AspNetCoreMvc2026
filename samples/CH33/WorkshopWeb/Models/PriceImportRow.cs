namespace WorkshopWeb.Models;

// 30.3: az árlista egy sora, a megállapított teendővel.
// A feltöltött árlista egy sora, és hogy mi lesz vele. Nem külön tábla:
// a sorok egy JSON-oszlopban vannak.
public record PriceImportRow(int Line, string Code, string Name, string Unit, int Price)
{
    public ImportKind Kind { get; init; }
    public int? OldPrice { get; init; }
    public string? Error { get; init; }
}
