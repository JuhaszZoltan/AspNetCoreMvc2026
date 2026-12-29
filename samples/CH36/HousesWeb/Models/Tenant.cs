using System.ComponentModel.DataAnnotations;

namespace HousesWeb.Models;

// 35.3: a bérlő.
// Egy ház, amely az alkalmazást használja.
public class Tenant
{
    public int Id { get; set; }

    [StringLength(100)]
    public required string Name { get; set; }

    // Ezen a címen érhető el, például korong.example.com
    [StringLength(100)]
    public required string Host { get; set; }
}
