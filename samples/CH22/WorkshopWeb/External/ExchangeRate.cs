namespace WorkshopWeb.External;

// 21.1: az árfolyam.
// A szolgáltatás válaszából csak az, ami kell. A többi mezőt eldobjuk.
public record ExchangeRate(DateOnly Date, decimal Rate);
