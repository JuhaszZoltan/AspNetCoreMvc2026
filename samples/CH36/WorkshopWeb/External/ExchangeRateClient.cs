namespace WorkshopWeb.External;

// 21.1: a hívás maga; a türelmet és az újrapróbálást a Program.cs adja hozzá.
public class ExchangeRateClient(HttpClient http)
{
    // Egy euró ára forintban. Kivétellel jelzi, ha nem sikerült.
    public async Task<ExchangeRate> GetEuroAsync(CancellationToken cancellationToken)
    {
        ExchangeRate? rate = await http.GetFromJsonAsync<ExchangeRate>(
            "rate/eur/huf", cancellationToken);
        // Idegen adat: a jó alakú válaszban is lehet értelmetlen szám.
        return rate is { Rate: > 0 }
            ? rate
            : throw new InvalidDataException("Hibás árfolyam a válaszban.");
    }
}
