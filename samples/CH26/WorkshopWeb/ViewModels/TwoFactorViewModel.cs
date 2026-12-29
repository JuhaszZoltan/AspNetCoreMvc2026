using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 19.3: a bekapcsolás oldala: kulcs, QR-kód, ellenőrző kód.
public class TwoFactorViewModel
{
    public bool IsEnabled { get; set; }
    public string Key { get; set; } = "";
    public string QrCode { get; set; } = "";

    [Required(ErrorMessage = "Írd be a hatjegyű kódot.")]
    [Display(Name = "Kód az alkalmazásból")]
    public string? Code { get; set; }
}
