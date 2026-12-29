namespace WorkshopWeb.Shop;

// 25.2: a kosár tárolójának felülete.
// Hol van a kosár? A látogatóé sütiben, a bejelentkezett vevőé az adatbázisban.
public interface ICartStore
{
    // Kulcs: a termék azonosítója, érték: a darabszám.
    Task<Dictionary<int, int>> GetAsync();

    // A nulla darab kiveszi a terméket.
    Task SetAsync(int productId, int quantity);
}
