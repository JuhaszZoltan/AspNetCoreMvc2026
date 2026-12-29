namespace WorkshopWeb.ViewModels;

// 29.2: a legördülő egy eleme.
// Egy választható anyag a tétel legördülőjében.
public record MaterialItem(int Id, string Name, string Unit, int Price);
