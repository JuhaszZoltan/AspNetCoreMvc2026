using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 3.4: a kategória, és a másik irányból a hozzá tartozó foglalkozások.
public class Category : IAudited
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = "";

    [MaxLength(50)]
    public string? EnglishName { get; set; }

    public List<Workshop> Workshops { get; set; } = [];
}
