using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Payments;

// 26.2: a fizetés beállításai; a kulcs User Secretsből jön.
// Az appsettings.json „Payments” szakasza.
public class PaymentOptions
{
    [Required]
    public Uri ApiUrl { get; set; } = new("http://localhost:5300/");

    // Ide viszi a vevőt az átirányítás. A CSP-be is ez kerül.
    [Required]
    public Uri PageOrigin { get; set; } = new("http://localhost:5300");

    // A User Secretsben van. Nélküle az oldal megy, fizetni nem lehet.
    public string? ApiKey { get; set; }

    // Ennyi idő után mondjuk le, amit nem fizettek ki. Legyen hosszabb,
    // mint ameddig a szolgáltató fizetőoldala él.
    [Range(1, 1440)]
    public int PatienceMinutes { get; set; } = 30;
}
