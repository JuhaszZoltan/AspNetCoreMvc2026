using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 29.3: címke; egy termékhez több is tartozhat, és fordítva.
[Index(nameof(Name), IsUnique = true)]
public class Tag
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = [];
}
