using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Options;

// 21.1 és 21.5: a külső szolgáltatások beállításai.
// Az appsettings.json „External” szakasza.
public class ExternalOptions
{
    [Required]
    public Uri RatesUrl { get; set; } = new("https://api.frankfurter.dev/v2/");

    // Nélküle minden fizetési értesítést elutasítunk. Az üres vagy rövid titok
    // rosszabb, mint a hiányzó: azzal bárki aláírhatna, ezért el sem indulunk.
    [MinLength(16)]
    public string? PaymentSecret { get; set; }
}
