using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Options;

// 15.2: beállítások típussal és szabályokkal.
// Az appsettings.json „Site” szakasza.
public class SiteOptions
{
    [Range(1, 50)]
    public int PageSize { get; set; } = 5;

    [Range(1, 60_000)]
    public int SlowRequestMs { get; set; } = 500;

    // Élesben az alkalmazás mappáján kívül legyen.
    [Required]
    public string UploadFolder { get; set; } = "App_Data/uploads";

    public bool MaintenanceMode { get; set; }
}
