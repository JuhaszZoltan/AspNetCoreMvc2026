using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 29.1: beszállító; az árlistája a Materials.
public class Supplier
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(256)]
    public string Email { get; set; } = "";

    public List<Material> Materials { get; set; } = [];
}
