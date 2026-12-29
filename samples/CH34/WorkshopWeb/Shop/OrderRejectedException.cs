namespace WorkshopWeb.Shop;

// 25.5: az elutasított rendelés.
// A rendelés nem teljesíthető. Az üzenetet a vevő is látja.
public class OrderRejectedException(string message) : Exception(message);
