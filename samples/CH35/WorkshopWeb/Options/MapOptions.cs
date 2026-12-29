using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Options;

// 27.3: a térkép beállításai.
// Az appsettings.json „Map” szakasza.
public class MapOptions
{
    [Required]
    public string Place { get; set; } = "Salgótarján, Fő tér";

    // Az oldalba kerül, tehát nem titok. A Google oldalán kell a címünkhöz kötni.
    public string? GoogleKey { get; set; }

    [Required]
    public string TileUrl { get; set; } =
        "https://tile.openstreetmap.org/{z}/{x}/{y}.png";
}
