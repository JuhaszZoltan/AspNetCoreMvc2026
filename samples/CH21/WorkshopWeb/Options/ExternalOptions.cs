using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Options;

// 21.1 és 21.5: a külső szolgáltatások beállításai.
// Az appsettings.json „External” szakasza.
public class ExternalOptions
{
    [Required]
    public Uri RatesUrl { get; set; } = new("https://api.frankfurter.dev/v2/");

    // Üresen minden fizetési értesítést elutasítunk.
    public string? PaymentSecret { get; set; }
}
