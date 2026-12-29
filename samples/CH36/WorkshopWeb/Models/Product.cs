using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 25.1: egy termék a boltban.
public class Product : ISoftDelete, IAudited
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(500)]
    public string Description { get; set; } = "";

    public int Price { get; set; }

    // Ennyi adható el még belőle.
    public int Stock { get; set; }

    public List<Tag> Tags { get; set; } = [];

    public DateTime? DeletedAt { get; set; }
}
