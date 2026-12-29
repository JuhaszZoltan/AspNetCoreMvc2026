namespace WorkshopWeb.ViewModels;

// 25.2: a kosár egy sora, a mai árral.
public record CartLine(int ProductId, string Name, int Price, int Quantity, int Stock)
{
    public int Total => Price * Quantity;
}
