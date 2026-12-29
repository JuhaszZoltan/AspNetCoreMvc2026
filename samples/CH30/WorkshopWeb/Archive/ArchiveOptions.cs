using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Archive;

// 28.2: mennyi idő után kerül valami az archívumba?
// Az appsettings.json „Archive” szakasza.
public class ArchiveOptions
{
    // Ennyi napig egy kattintás a visszaállítás, utána az archívumból jön vissza.
    [Range(1, 3650)]
    public int DeletedProductDays { get; set; } = 30;

    [Range(1, 3650)]
    public int ClosedOrderDays { get; set; } = 365;
}
