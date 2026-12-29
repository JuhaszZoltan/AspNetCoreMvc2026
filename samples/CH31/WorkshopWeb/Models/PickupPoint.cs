using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 27.4: átvevőpont a térképen.
// Ahol a vevő átveheti a csomagját.
public class PickupPoint
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string Name { get; set; } = "";

    [MaxLength(100)]
    public string Address { get; set; } = "";

    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
