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

    // A levelekbe írt hivatkozások eleje. Nem a kérésből vesszük!
    [Url]
    public string BaseUrl { get; set; } = "https://localhost:7170";

    // Egy címről ennyi belépési kísérlet percenként.
    [Range(1, 10_000)]
    public int LoginsPerMinute { get; set; } = 10;

    // Ide jönnek a honlapon írt üzenetek.
    [EmailAddress]
    public string ContactEmail { get; set; } = "korong@example.com";

    // Egy címről ennyi üzenet óránként.
    [Range(1, 10_000)]
    public int ContactsPerHour { get; set; } = 5;

    // 33.3: egy felhasználótól ennyi üzenet percenként.
    [Range(1, 10_000)]
    public int MessagesPerMinute { get; set; } = 30;

    // Élesben az alkalmazás mappáján kívül legyen.
    [Required]
    public string UploadFolder { get; set; } = "App_Data/uploads";

    public bool MaintenanceMode { get; set; }
}
