namespace WorkshopWeb.Queries;

// 30.4: a grafikon egy oszlopa.
// Egy hónap bevétele forintban, két forrásból.
public record IncomeMonth(DateOnly Month, int Workshops, int Shop)
{
    public int Total => Workshops + Shop;
}
